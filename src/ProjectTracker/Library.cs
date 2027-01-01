// Native Library renderer from ImGuiLab ee84ef9, bound to the existing catalog and character layout.
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ImGuiNotification;
using ProjectTracker.Core;
using static ProjectTracker.Canvas;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private bool libraryOpen,libraryPresets,builtIn;
    private Guid libraryProject,libraryTemplate;
    private sealed record DragEntry(Guid Id,bool Folder,string Name);
    private DragEntry? moving;

    private void ShowLibrary(bool? preset=null)
    {
        libraryOpen=true;
        if(preset is bool area && area!=libraryPresets)
        {
            libraryPresets=area;
            builtIn=false;
        }
        moving=null;
        flow.Focus(new(WindowKind.Library));
    }

    private void PickEntry(bool preset,Guid id)
    {
        if(editor is {} e && EditWorkspace.SameDraft(preset,id,e.Project?.Id,e.Template?e.Data.Id:null))
        {
            flow.Focus(editorOwner);
            libraryOpen=settings.KeepLibraryOpen;
            return;
        }
        Change(()=>
        {
            if(preset){libraryTemplate=id; navigation=navigation.Select(true,id); ShowMain();}
            else OpenProject(id);
            libraryOpen=settings.KeepLibraryOpen;
        });
    }

    // The catalog currently ships empty. A built-in is only ever edited as a copy.
    private static readonly Preset[] builtIns=[];
    // Submit once per clipboard action, outside the per-window notice renderer.
    private static Notification ExchangeNotification(string key) => new()
    {
        Content=Word(key),
        Type=key is "Preset exported" or "Preset imported" ? NotificationType.Success : NotificationType.Error,
        InitialDuration=TimeSpan.FromSeconds(10),
        ExtensionDurationSinceLastInterest=TimeSpan.Zero,
        UserDismissable=true
    };

    private void ExportEntry(Preset entry)
    {
        if(!ImGui.MenuItem(Word("Export to Clipboard")))return;
        string result;
        try
        {
            var text=PresetExchange.Export(entry);
            ImGui.SetClipboardText(text);
            result=ImGui.GetClipboardText()==text?"Preset exported":"Clipboard failed";
        }
        catch(InvalidDataException ex){result=ex.Message;}
        catch(Exception){result="Clipboard failed";}
        notifications.AddNotification(ExchangeNotification(result));
    }

    private void ImportEntry() => notifications.AddNotification(ExchangeNotification(ImportClipboard()));

    private string ImportClipboard()
    {
        try
        {
            var bytes=ImGui.GetClipboardTextU8();
            if(bytes.Length>PresetExchange.MaxText)return "Preset too large";
            var catalogs=new Dictionary<GoalKind,HashSet<uint>>();
            bool Known(GoalTarget target)
            {
                if(!catalogs.TryGetValue(target.Kind,out var rows))
                    catalogs[target.Kind]=rows=goals.Catalog(target.Kind).Select(x=>x.Id).ToHashSet();
                return rows.Contains(target.Row);
            }
            var saved=library.Import(System.Text.Encoding.UTF8.GetString(bytes),Known);
            presets[saved.Id]=saved;
            return "Preset imported";
        }
        catch(InvalidDataException ex)
        {
            return ex.Message is "Preset too large" or "Unsupported requirement" or "Empty clipboard"
                or "Not a preset" or "Unsupported exchange version" or "Invalid preset data" or "Invalid preset items"
                ?ex.Message:"Import failed";
        }
        catch(Exception){return "Import failed";}
    }

    private void BuiltInRows()
    {
        if(builtIns.Length==0){ImGui.TextWrapped(Word("No built-in presets in this version."));return;}
        foreach(var entry in builtIns)
        {
            ImGui.PushID(entry.Id.ToString());
            try
            {
                void Copy()=>Change(()=>EditPreset(entry.Duplicate(entry.Name)));
                if(ImGui.Selectable(entry.Name))Copy();
                if(!ImGui.BeginPopupContextItem("operations"))continue;
                try
                {
                    if(ImGui.MenuItem(Word("Copy as custom preset")))Copy();
                    ExportEntry(entry);
                }
                finally { ImGui.EndPopup(); }
            }
            finally { ImGui.PopID(); }
        }
    }

    private void DrawLibrary()
    {
        var c=Canvas.Here();
        float width=c.width,height=Math.Max(187,Lab.Height);
        if(!ImGui.IsMouseDown(ImGuiMouseButton.Left) && !ImGui.IsMouseReleased(ImGuiMouseButton.Left))moving=null;
        float w=width-20,y=40;
        if(c.Tab(Word("Projects"),10,2,w/2,32,!libraryPresets))ShowLibrary(false);
        if(c.Tab(Word("Presets"),10+w/2,2,w/2,32,libraryPresets))ShowLibrary(true);
        if(libraryPresets)
        {
            if(c.Tab(Word("Custom"),10,y,w/2,28,!builtIn))builtIn=false;
            if(c.Tab(Word("Built-in"),10+w/2,y,w/2,28,builtIn))builtIn=true;
            y+=34;
        }
        bool preset=libraryPresets;
        var map=preset?catalog:layout;
        if(!builtIn)
        {
            if(c.Button(Word(preset?"+ Preset":"+ Project"),10,y,w/2-3,Soft,26,Canvas.Violet))
                Change(()=>NewDocument(preset));
            if(c.Button(Word("+ Folder"),13+w/2,y,w/2-3,Soft,26))
                Ask(WindowKind.NewFolder,Word("Folder name"),"",name=>{map.Folders.Add(new(Guid.NewGuid(),name));dirty=true;});
            y+=33;
            if(preset)
            {
                if(c.Button(Word("Import from Clipboard"),10,y,w,Soft,26,Canvas.Violet))ImportEntry();
                y+=33;
                height=Math.Max(height,y+80);
            }
        }
        c.Box(10,y,w,1,Edge);
        c.Move(8,y+5);
        ImGui.PushStyleColor(ImGuiCol.ChildBg,Canvas.Color(Bg));
        bool visible=ImGui.BeginChild(builtIn?"builtin":preset?"templates":"projects",Lab.V(width-16,height-y-46),false);
        try
        {
            if(visible)
            {
                if(builtIn)BuiltInRows();
                else PaintTree(map,preset);
            }
        }
        finally { ImGui.EndChild(); ImGui.PopStyleColor(); }
        c.Box(10,height-36,w,1,Edge);
        if(c.Hit("keep",10,height-34,w,32,out var hover))
        {
            settings.KeepLibraryOpen=!settings.KeepLibraryOpen;
            save();
        }
        c.Tick(11,height-18,settings.KeepLibraryOpen);
        c.Label(36,height-18,Word("Keep Library Open"),hover?White:Dim,13,w-26);
        if(!ImGui.IsMouseDown(ImGuiMouseButton.Left))moving=null;
    }

    private void PaintTree(Layout map,bool preset)
    {
        var c=Canvas.Here();
        float w=c.width,y=0;
        string Name(Guid id)=>preset?presets[id].Name:projects[id].Name;
        var ids=map.Ordered(preset?presets.Keys:projects.Keys,Name);
        var children=ids.ToLookup(id=>map.InFolder.GetValueOrDefault(id));
        void Row(Guid id,string title,Folder? group=null,bool child=false)
        {
            bool folder=group!=null,root=id==Guid.Empty;
            bool active=!root && !folder && (preset?libraryTemplate:libraryProject)==id;
            int count=folder?children[id].Count():0;
            float h=folder?31:27,indent=child?29:9;
            ImGui.PushID(id.ToString());
            try
            {
                bool clicked=c.Hit("entry",0,y,w,h,out var hover);
                bool dragHover=moving!=null && moving.Id!=id && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem)
                    && (!moving.Folder || folder);
                if(!root && moving==null && ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
                    moving=new(id,folder,title);
                if(active||hover||folder||root||dragHover)
                    c.Box(0,y,w,h-1,active?0x34294f:hover||dragHover?Hover:0x1e2032,4);
                if(active)c.Box(0,y,3,h-1,Canvas.Violet,2);
                float cy=y+h/2;
                if(folder)
                {
                    c.Chevron(7,cy,!map.Collapsed.Contains(id));
                    c.Label(w-37,cy,count.ToString(),Dim,12,28,false,1);
                    indent=26;
                }
                if(child)c.Stroke(13,y,13,y+h,0x413953);
                float room=w-indent-(folder?42:9);
                c.Label(indent,cy,title,folder||root?Canvas.Violet:active||hover?White:0xd6d7e7,root?12:13,room,active||folder);
                if(hover && moving==null && c.Length(title)>room)Tip(title);
                if(dragHover && moving is {} source)
                {
                    bool after=ImGui.GetMousePos().Y>c.At(0,cy).Y;
                    bool into=!source.Folder && (folder||root);
                    float line=after?y+h-2:y;
                    if(into)c.Box(0,y,3,h-1,Canvas.Violet);
                    else c.Stroke(0,line,w,line,Canvas.Violet,2);
                    if(ImGui.IsMouseReleased(ImGuiMouseButton.Left))
                    {
                        dirty|=into?map.Place(source.Id,id):source.Folder
                            ?map.ReorderFolder(source.Id,id,after):map.Reorder(source.Id,id,after,ids);
                        moving=null;
                    }
                }
                if(clicked && moving==null && !root)
                {
                    if(folder)
                    {
                        if(!map.Collapsed.Remove(id))map.Collapsed.Add(id);
                        dirty=true;
                    }
                    else PickEntry(preset,id);
                }
                if(!root && ImGui.BeginPopupContextItem("operations"))
                {
                    try
                    {
                        if(group!=null)FolderActions(map,group);
                        else
                        {
                            if(ImGui.BeginMenu(Word("Move to folder")))
                            {
                                try
                                {
                                    if(ImGui.MenuItem(Word("No folder")))dirty|=map.Place(id,Guid.Empty);
                                    foreach(var f in map.Folders)
                                        if(ImGui.MenuItem(f.Name+"##"+f.Id))dirty|=map.Place(id,f.Id);
                                }
                                finally { ImGui.EndMenu(); }
                            }
                            Actions(id,preset);
                        }
                    }
                    finally {ImGui.EndPopup();}
                }
            }
            finally {ImGui.PopID();}
            y+=h;
        }
        foreach(var folder in map.Folders.ToArray())
        {
            Row(folder.Id,folder.Name,folder);
            if(!map.Collapsed.Contains(folder.Id))
                foreach(var id in children[folder.Id])Row(id,Name(id),child:true);
        }
        Row(Guid.Empty,Word("Unfiled"));
        foreach(var id in children[Guid.Empty])Row(id,Name(id));
        c.Move(0,y);
        ImGui.Dummy(Lab.V(1,1));
        if(moving!=null)ImGui.SetTooltip(moving.Name);
    }

    private void FolderActions(Layout map,Folder folder)
    {
        if(ImGui.MenuItem(Word("Rename")))Ask(WindowKind.RenameFolder,Word("Rename folder"),folder.Name,
            name=>{map.Folders[map.Folders.IndexOf(folder)]=folder with {Name=name};dirty=true;});
        if(ImGui.MenuItem(Word("Up"))){map.Move(folder,-1);dirty=true;}
        if(ImGui.MenuItem(Word("Down"))){map.Move(folder,1);dirty=true;}
        if(ImGui.MenuItem(Word("Delete")))Ask(WindowKind.DeleteFolder,Word("Remove folder and keep all entries?"),null,
            _=>{map.Remove(folder);dirty=true;});
    }
}
