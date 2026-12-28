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
    private Guid selected, template;
    private int mainPage;
    private bool geometryChanged,loadWarning;
    private bool navigator, initialized, dirty;
    private string notice = "";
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
    private void Ask(WindowKind kind,string title,string? initial,Action<string> accept,bool allowEmpty=false)
    {
        var input=initial??"";
        ShowDialog(kind,initial==null?Word("Confirm action"):title,()=>
        {
            ImGui.TextWrapped(title);
            if(initial!=null)
            {
                if(ImGui.IsWindowAppearing()) ImGui.SetKeyboardFocusHere();
                ImGui.SetNextItemWidth(-1);
            }
            bool enter=initial!=null && ImGui.InputText("##input",ref input,180,ImGuiInputTextFlags.EnterReturnsTrue);
            if((Primary(initial==null?Word("Confirm"):Word("Save"))||enter) &&
               (initial==null||allowEmpty||!string.IsNullOrWhiteSpace(input)))
            {
                var current=dialog;
                accept(input.Trim());
                if(dialog==current)flow.Close();
                return;
            }
            Same();
            if(Cancel())flow.Close();
        });
    }

    private void OpenProject(Guid id, bool pop = false)
    {
        if (detached.Contains(id)) { flow.Focus(new(WindowKind.Project,id)); return; }
        if (pop || settings.Separate && settings.Always)
        {
            detached.Add(id);
            if (selected == id) selected = default;
            flow.Focus(new(WindowKind.Project,id));
            dirty = true;
        }
        else { selected = id; ShowMain(); mainPage=0; }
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
        boardQueries.Clear(); totalEdits.Clear(); hoverId=0;
        selected = template = default; mainPage=0;
        flow.Clear(); lastFrame.Clear(); running.Clear(); geometryChanged=false;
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
        ReadScreens();
        if(screens.Count==0)return;
        if (session.Character == 0)
        {
            if (Open) Window(new(WindowKind.Main),"Project Tracker",ref Open, () => Text(Word("Log in to open projects.")));
            return;
        }
        if (!initialized) Load();
        if (!Open && !settings.Remember && selected!=Guid.Empty) layout.Expanded.Remove(selected);
        var main=new WindowId(WindowKind.Main);
        if (Open) Window(main,"Project Tracker",ref Open, () =>
            Switcher("main",
                (Word("Projects"), () =>
                {
                    if (settings.Separate)
                    {
                        if (Btn(Word("Open navigation"))) ShowNavigation();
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
        if(!Open && Editing(main))
        {
            Open=true;
            Leave(()=>Open=false);
        }
        if (settings.Separate && navigator)
            Window(new(WindowKind.Navigation),Word("Project navigation"),ref navigator, () => Navigation(false,true));
        foreach (var id in detached.ToArray())
        {
            if (!projects.TryGetValue(id,out var p)) continue;
            bool show = true;
            var window=new WindowId(WindowKind.Project,id);
            Window(window,p.Name,ref show,()=>
            {
                if(Editing(window))DrawEditor(editor!);
                else ProjectView(p,true);
            });
            if(!show)
            {
                void CloseProject(){detached.Remove(id);dirty=true;}
                if(Editing(window))Leave(CloseProject);
                else CloseProject();
            }
        }
        if(dialog is {} active)DrawDialog(active);
        // Open on the next frame so the original Escape cannot cancel this prompt.
        if(dialog==null && editor is { ConfirmClose: {} decision } draft)
        {
            draft.ConfirmClose=null;
            ConfirmDraftClose(draft,decision);
        }
        if(dialog==null && resume is {} continuation)
        {
            resume=null;
            try { continuation(); }
            catch(Exception ex){notice=ex.Message;}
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

    private void Appearance()
    {
        Lab.Band(Word("Appearance"));
        int view=(int)Presentation.LayoutOrDefault(settings.View);
        Lab.SelectLine(Word("Project layout"),ref view,"Hybrid",Word("Hierarchy"),Word("Sections"));
        if(view!=(int)Presentation.LayoutOrDefault(settings.View)) { settings.View=(ViewMode)view;save(); }
        DisplayDensity[] choices=[DisplayDensity.Comfortable,DisplayDensity.Compact,DisplayDensity.Dense];
        int density=Array.IndexOf(choices,settings.Density);
        Lab.SelectLine(Word("Density"),ref density,Word("Comfortable"),Word("Compact"),Word("Dense"));
        if(density>=0 && choices[density]!=settings.Density) { settings.Density=choices[density];save(); }
        int links=(int)settings.Links;
        Lab.SelectLine(Word("Editor links"),ref links,LinkTitle(LinkMode.Popover),LinkTitle(LinkMode.Sidebar));
        if(links!=(int)settings.Links) { settings.Links=(LinkMode)links; ResetLinks(); save(); }

        bool Option(string label,ref bool value,bool enabled=true)
        {
            if(!Lab.Option(Word(label),ref value,enabled)) return false;
            dirty=true; save(); return true;
        }
        Lab.Band(Word("Navigation and windows"));
        if(Option("Separate navigation window",ref settings.Separate))
        {
            if(settings.Separate) ShowNavigation(); else navigator=false;
        }
        float indent=15*Lab.Scale;
        ImGui.Indent(indent);
        Option("Always open projects in separate windows",ref settings.Always,settings.Separate);
        Option("Restore open project windows on startup",ref settings.Restore,settings.Separate&&settings.Always);
        ImGui.Unindent(indent);
        ImGui.TextWrapped(Word(!settings.Separate?"Needs navigation":!settings.Always?"Needs windows":"Restore hint"));
        if(settings.Separate && Btn(Word("Open navigation"))) ShowNavigation();
        Option("Remember expanded/collapsed states",ref settings.Remember);

        Lab.Band(Word("Progress and icons"));
        int bar=settings.Gradient?0:1;
        Lab.SelectLine(Word("Progress bar style"),ref bar,Word("Gradient"),Word("Solid"));
        if(settings.Gradient!=(bar==0)) { settings.Gradient=bar==0; save(); }
        Option("Show icons",ref settings.Icons);
        ImGui.Indent(indent);
        Option("In project view",ref settings.ProjectIcons,settings.Icons);
        Option("In materials view",ref settings.MaterialIcons,settings.Icons);
        Option("In editors",ref settings.EditorIcons,settings.Icons);
        Option("In tooltips",ref settings.TipIcons,settings.Icons);
        ImGui.Unindent(indent);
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
                var title=Name(id);
                float natural=Canvas.Here().Length(title)+20;
                float span=Math.Min(natural,vertical?Lab.Width:260);
                var c=Canvas.Here();
                bool chosen=(preset?template:selected)==id;
                bool click=c.Hit("pick",0,0,span,ImGui.GetFrameHeight()/Lab.Scale,out bool over);
                float h=ImGui.GetFrameHeight()/Lab.Scale;
                if(chosen||over)c.Box(0,0,span,h,chosen?Lab.Active:Lab.Hover,4);
                c.Label(8,h/2,title,chosen?Lab.White:Lab.Muted,13,span-16,chosen);
                if(natural>span)Tip(title);
                if(click)
                {
                    Leave(()=>{if (preset) template=id; else OpenProject(id);});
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
            if (Btn(preset ? Word("+ Preset") : Word("+ Project"))) Leave(()=>NewDocument(preset));
            if (!vertical) Same();
            if (Btn(Word("+ Folder"))) Ask(WindowKind.NewFolder,Word("Folder name"),"",name => { map.Folders.Add(new(Guid.NewGuid(),name)); dirty=true; });
            foreach (var f in map.Folders.ToArray())
            {
                if (!vertical) Same();
                if (Btn(f.Name+" >##"+f.Id)) ImGui.OpenPopup("dir"+f.Id);
                if (!ImGui.BeginPopup("dir"+f.Id)) continue;
                try
                {
                    if (Btn(Word("Rename"))) Ask(WindowKind.RenameFolder,Word("Rename folder"),f.Name,name=>{ map.Folders[map.Folders.IndexOf(f)] = f with { Name=name }; dirty=true; });
                    Same(); if (Btn(Word("Up"))) { map.Move(f,-1); dirty=true; }
                    Same(); if (Btn(Word("Down"))) { map.Move(f,1); dirty=true; }
                    Same(); if (Btn(Word("Delete"))) Ask(WindowKind.DeleteFolder,Word("Remove folder and keep all entries?"),null,_=>{map.Remove(f);dirty=true;});
                    if(dialog!=null) ImGui.CloseCurrentPopup();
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
    partial void Report();
}
