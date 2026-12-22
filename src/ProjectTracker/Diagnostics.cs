using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Services;
using ProjectTracker.Core;
using Item = Lumina.Excel.Sheets.Item;

namespace ProjectTracker;

internal sealed partial class Tracker(InventorySession session, IDataManager data, Settings settings, Action save, string root, GameGoals goals, ITextureProvider textures)
{
    public bool Open, Request, Connected;
    public string Error = "";
    private ITextureProvider Textures => textures;
    private readonly Dictionary<Guid,Project> projects = [];
    private readonly Dictionary<Guid,Preset> presets = [];
    private ProjectStore store = null!;
    private PresetStore library = null!;
    private Layout layout = null!, catalog = null!;
    private readonly HashSet<Guid> detached = [];
    private Guid selected, template, focus;
    private bool selectProjects,geometryChanged,loadWarning;
    private readonly HashSet<string> shownWindows = [];
    private bool navigator, initialized, dirty;
    private string notice = "";
    public bool FocusMain;
    private bool focusEditor,focusNav,focusDialog;
    private Action? activeDialog;
    private Action? dialog
    {
        get=>activeDialog;
        set
        {
            if(value!=null && value!=activeDialog) focusDialog=true;
            activeDialog=value;
        }
    }
    private string caption = "";
    private Dictionary<uint,string>? names;
    private Dictionary<uint,string> Names => names ??= data.GetExcelSheet<Item>().Where(x => x.RowId != 0 && !x.Name.IsEmpty)
        .ToDictionary(x => x.RowId, x => x.Name.ExtractText());
    private readonly Dictionary<uint,string> displayNames=[];
    private string ItemName(uint id)
    {
        if(displayNames.TryGetValue(id,out var cached)) return cached;
        if(!Names.TryGetValue(id,out var raw)) return Word("Unknown item");
        var name=Dalamud.Utility.ItemUtil.GetItemName(id,false).ExtractText();
        return displayNames[id]=string.IsNullOrWhiteSpace(name)?raw:name;
    }
    private static void Text(string s) => ImGui.TextUnformatted(s);
    private static void Tip(string s) { if (ImGui.IsItemHovered()) ImGui.SetTooltip(s); }
    private static void Flow(float units)
    {
        if(ImGui.GetWindowPos().X+ImGui.GetWindowContentRegionMax().X-ImGui.GetItemRectMax().X>units*Unit) ImGui.SameLine();
    }
    private static void Same() => ImGui.SameLine();
    private static bool Btn(string label, string hint = "")
    {
        bool hit = ImGui.Button(label);
        if (hint.Length > 0) Tip(hint);
        return hit;
    }
    private void Ask(string title, string? initial, Action<string> accept,bool allowEmpty=false)
    {
        var input = initial ?? "";
        var previous = dialog;
        var priorCaption=caption;
        dialog = () =>
        {
            ImGui.TextWrapped(title);
            bool enter = initial != null && ImGui.InputText("##input",ref input,180,ImGuiInputTextFlags.EnterReturnsTrue);
            if ((Primary(initial == null ? Word("Confirm") : Word("Save")) || enter) && (initial == null || allowEmpty || !string.IsNullOrWhiteSpace(input)))
            {
                accept(input.Trim());
                if(dialog!=null){dialog=previous;caption=priorCaption;}
            }
            Same();
            if (Btn(Word("Cancel")) || ImGui.IsKeyPressed(ImGuiKey.Escape)) {dialog = previous;caption=priorCaption;}
        };
        caption = initial==null?Word("Confirm action"):title;
    }

    private void OpenProject(Guid id, bool pop = false)
    {
        if (detached.Contains(id)) { focus = id; return; }
        if (pop || settings.Separate && settings.Always)
        {
            detached.Add(id);
            if (selected == id) selected = default;
            focus = id;
            dirty = true;
        }
        else { selected = id; Open = FocusMain = true; selectProjects=true; }
        if (!settings.Remember) layout.Expanded.Remove(id);
    }

    public void Updated(Project p)
    {
        if (initialized && p.Character == session.Character) projects[p.Id] = p;
    }
    private void Keep(Project p) { Updated(p); goals.Track(p); }
    public void ClearProjects()
    {
        projects.Clear(); presets.Clear(); detached.Clear();
        selected = template = focus = default;
        dialog = null; shownWindows.Clear(); geometryChanged=false;
        initialized = dirty = navigator = false;
        notice = "";
        ClearSession();
    }
    partial void ClearSession();

    private void Load()
    {
        store = new(root,session.Character);
        library = new(root,id => Names.ContainsKey(id));
        layout = Layout.Load(root,session.Character);
        catalog = Layout.Load(root,0);
        loadWarning=false;
        foreach (var id in store.Ids)
            try { projects[id] = store.Load(id); } catch (Exception e) { loadWarning=true; notice = e.Message; }
        foreach (var id in library.Ids)
            try { presets[id] = library.Load(id); } catch (Exception e) { loadWarning=true; notice = e.Message; }
        navigator = settings.Separate;
        detached.UnionWith(layout.Restore(projects.Keys,settings.Separate && settings.Always && settings.Restore));
        if (!settings.Remember) layout.Expanded.Clear();
        initialized = true;
    }

    public void Draw()
    {
        if(Open || navigator || detached.Count>0 || editor!=null || dialog!=null)
        {
            using var theme = new Theme(settings.Density);
            DrawWorkspace();
        }
        else DrawWorkspace();
    }

    private void DrawWorkspace()
    {
        if (session.Character == 0)
        {
            if (Open) Window("Project Tracker###ProjectTracker",ref Open, () => Text(Word("Log in to open projects.")));
            return;
        }
        if (!initialized) Load();
        if (!Open && !settings.Remember && selected!=Guid.Empty) layout.Expanded.Remove(selected);
        if (Open) Window("Project Tracker###ProjectTracker",ref Open, () =>
            Switcher("main",
                (Word("Projects"), () =>
                {
                    if (settings.Separate)
                    {
                        if (Btn(Word("Open navigation"))) navigator = focusNav = true;
                    }
                    else Navigation(false,false);
                    if (projects.TryGetValue(selected,out var p) && !detached.Contains(selected)) ProjectView(p,false);
                    else Text(Word("Select a project or create one from the navigation."));
                 }),
                (Word("Presets"), () => Switcher("catalog",
                    (Word("Custom"), () =>
                    {
                        Navigation(true,false);
                        if (presets.TryGetValue(template,out var d)) PresetView(d);
                    }),
                    (Word("Built-in"), () => Text(Word("No built-in presets in this version."))))),
                (Word("Settings"), Appearance),
                (Word("Diagnostics"), () => Report())));
        if (settings.Separate && navigator)
            Window(Word("Project navigation###PTnav"),ref navigator, () => Navigation(false,true), 290);
        foreach (var id in detached.ToArray())
        {
            if (!projects.TryGetValue(id,out var p)) continue;
            bool show = true;
            if (focus == id) { ImGui.SetNextWindowFocus(); focus = default; }
            Window($"{p.Name}###PT{id:N}", ref show, () => ProjectView(p,true));
            if (!show) { detached.Remove(id); dirty = true; }
        }
        DrawEditor();
        if (dialog != null)
        {
            bool show = true;
            Window(caption+"###PTdialog", ref show, dialog,900);
            if (!show) dialog = null;
        }
        if(geometryChanged && !ImGui.IsMouseDown(ImGuiMouseButton.Left)) { dirty=true; geometryChanged=false; }
        if (dirty)
        {
            layout.Windows = settings.Separate && settings.Always && settings.Restore ? detached.ToList() : [];
            var transient=layout.Expanded;
            try
            {
                layout.Expanded=settings.Remember ? transient.Where(k=>k.Key!=Guid.Empty).ToDictionary() : [];
                layout.Save(root,session.Character);
            }
            finally { layout.Expanded=transient; }
            catalog.Save(root,0);
            dirty = false;
        }
    }

    private void Window(string title,ref bool show,Action body,float width=830)
    {
        var key = title.Split("###").Last();
        bool remember = initialized && (key=="PTnav" || key.StartsWith("PT") && key.Length==34);
        if(remember && shownWindows.Add(key) && layout.Geometry.TryGetValue(key,out var box))
        {
            ImGui.SetNextWindowPos(new Vector2(box.X,box.Y));
            ImGui.SetNextWindowSize(new Vector2(box.Width,box.Height));
        }
        else ImGui.SetNextWindowSize(new Vector2(width,540),ImGuiCond.FirstUseEver);
        if(key=="PTeditor"&&focusEditor){ImGui.SetNextWindowFocus();focusEditor=false;}
        if(key=="PTdialog"&&focusDialog){ImGui.SetNextWindowFocus();focusDialog=false;}
        if(key=="PTnav"&&focusNav){ImGui.SetNextWindowFocus();focusNav=false;}
        if(key=="ProjectTracker"&&FocusMain){ImGui.SetNextWindowFocus();FocusMain=false;}
        var visible = ImGui.Begin(title,ref show);
        try
        {
            if(!show) shownWindows.Remove(key);
            if (!visible) return;
            if(remember)
            {
                var pos=ImGui.GetWindowPos();
                var size=ImGui.GetWindowSize();
                var bounds=new Bounds(pos.X,pos.Y,size.X,size.Y);
                if(layout.Geometry.GetValueOrDefault(key)!=bounds) { layout.Geometry[key]=bounds; geometryChanged=true; }
            }
            if (notice.Length > 0)
            {
                if (Btn(Word("Dismiss"))) notice = "";
                Same(); ImGui.TextWrapped(Words.Error(notice,german));
            }
            bool blocked = dialog != null && !title.EndsWith("###PTdialog",StringComparison.Ordinal);
            ImGui.BeginDisabled(blocked);
            try { body(); } finally { ImGui.EndDisabled(); }
        }
        catch (Exception ex) { notice = ex.Message; }
        finally { ImGui.End(); }
    }

    private void Appearance()
    {
        Text(Word("Appearance"));
        foreach(var mode in Enum.GetValues<ViewMode>())
        {
            var label=mode switch { ViewMode.Hierarchy=>Word("Hierarchy"),ViewMode.Sections=>Word("Sections"),_=>"Hybrid" };
            if(mode!=ViewMode.Hybrid) Same();
            if(ImGui.RadioButton(label,Presentation.LayoutOrDefault(settings.View)==mode)) { settings.View=mode;save(); }
        }
        ImGui.TextColored(Violet,Word("Density"));
        foreach(var density in new[]{DisplayDensity.Comfortable,DisplayDensity.Compact,DisplayDensity.Dense})
        {
            if(density!=DisplayDensity.Comfortable) Flow(9);
            if(ImGui.RadioButton(Word(density.ToString()),settings.Density==density))
            {
                settings.Density=density;
                save();
            }
        }
        ImGui.TextColored(Violet,Word("Editor links"));
        foreach(var style in Enum.GetValues<LinkMode>())
        {
            if(style!=LinkMode.Popover) Flow(12);
            if(ImGui.RadioButton(LinkTitle(style),settings.Links==style))
            {
                settings.Links=style;
                ResetLinks();
                save();
            }
        }
        ImGui.Separator();
        bool Option(string label,ref bool value)
        {
            if (!ImGui.Checkbox(label,ref value)) return false;
            dirty = true; save(); return true;
        }
        if (Option(Word("Separate navigation window"),ref settings.Separate)) navigator = settings.Separate;
        if (settings.Separate)
        {
            Option(Word("Always open projects in separate windows"),ref settings.Always);
            if (settings.Always) Option(Word("Restore open project windows on startup"),ref settings.Restore);
            if (Btn(Word("Open navigation"))) navigator = focusNav = true;
        }
        Option(Word("Remember expanded/collapsed states"),ref settings.Remember);
        Text(Word("Progress bar style")); Same();
        if (ImGui.RadioButton(Word("Gradient"),settings.Gradient)) { settings.Gradient=true; save(); }
        Same(); if (ImGui.RadioButton(Word("Solid"),!settings.Gradient)) { settings.Gradient=false; save(); }
        Option(Word("Show icons"),ref settings.Icons);
        if (settings.Icons)
        {
            ImGui.Indent();
            Option(Word("In project view"),ref settings.ProjectIcons);
            Option(Word("In materials view"),ref settings.MaterialIcons);
            Option(Word("In editors"),ref settings.EditorIcons);
            Option(Word("In tooltips"),ref settings.TipIcons);
            ImGui.Unindent();
        }
    }
    private void Navigation(bool preset,bool vertical)
    {
        var map = preset ? catalog : layout;
        var ids = (preset ? presets.Keys.AsEnumerable() : projects.Keys.AsEnumerable()).ToArray();
        string Name(Guid id) => preset ? presets[id].Name : projects[id].Name;
        void Entry(Guid id)
        {
            ImGui.PushID(id.ToString());
            try
            {
                if ((preset?template:selected)==id ? Primary(Name(id)) : Btn(Name(id)))
                {
                    if (preset) template=id; else OpenProject(id);
                    if (map.InFolder.ContainsKey(id)) ImGui.CloseCurrentPopup();
                }
                if (!ImGui.BeginPopupContextItem("operations")) return;
                try
                {
                    if (ImGui.BeginMenu(Word("Move to folder")))
                    {
                        if (ImGui.MenuItem(Word("No folder"))) { map.InFolder.Remove(id); dirty=true; }
                        foreach (var f in map.Folders)
                            if (ImGui.MenuItem(f.Name+"##"+f.Id)) { map.InFolder[id]=f.Id; dirty=true; }
                        ImGui.EndMenu();
                    }
                    Actions(id,preset);
                }
                finally { ImGui.EndPopup(); }
            }
            finally { ImGui.PopID(); }
        }
        if (!vertical) ImGui.BeginChild("strip",new Vector2(0,ImGui.GetFrameHeightWithSpacing()+ImGui.GetStyle().ScrollbarSize),false,ImGuiWindowFlags.HorizontalScrollbar);
        try
        {
            if (Btn(preset ? Word("+ Preset") : Word("+ Project"))) NewDocument(preset);
            if (!vertical) Same();
            if (Btn(Word("+ Folder"))) Ask(Word("Folder name"),"",name => { map.Folders.Add(new(Guid.NewGuid(),name)); dirty=true; });
            foreach (var f in map.Folders.ToArray())
            {
                if (!vertical) Same();
                if (Btn(f.Name+" >##"+f.Id)) ImGui.OpenPopup("dir"+f.Id);
                if (!ImGui.BeginPopup("dir"+f.Id)) continue;
                try
                {
                    if (Btn(Word("Rename"))) Ask(Word("Rename folder"),f.Name,name=>{ map.Folders[map.Folders.IndexOf(f)] = f with { Name=name }; dirty=true; });
                    Same(); if (Btn(Word("Up"))) { map.Move(f,-1); dirty=true; }
                    Same(); if (Btn(Word("Down"))) { map.Move(f,1); dirty=true; }
                    Same(); if (Btn(Word("Delete"))) Ask(Word("Remove folder and keep all entries?"),null,_=>{map.Remove(f);dirty=true;});
                    ImGui.Separator();
                    foreach (var id in ids.Where(id=>map.InFolder.GetValueOrDefault(id)==f.Id).OrderBy(Name)) Entry(id);
                }
                finally { ImGui.EndPopup(); }
            }
            foreach (var id in ids.Where(id=>!map.InFolder.ContainsKey(id)).OrderBy(Name))
            {
                if (!vertical) Same();
                Entry(id);
            }
        }
        finally { if (!vertical) ImGui.EndChild(); }
    }
    partial void NewDocument(bool preset);
    partial void Actions(Guid id,bool preset);
    partial void ProjectView(Project p,bool pop);
    partial void PresetView(Preset d);
    partial void DrawEditor();
    partial void Report();
}
