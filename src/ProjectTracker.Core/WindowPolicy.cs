namespace ProjectTracker.Core;

// Stable names are storage keys. Do not derive identity from translated labels.
public enum WindowKind
{
    Main, Library, Project, Materials, Goals, Merge, Compare,
    CreateProject, ProjectSettings, PresetSettings, EditMaterial, NewInstance, NewPhase, NewStep,
    Rename, Description, NewFolder, RenameFolder, DeleteFolder, RenamePreset, DeletePreset,
    RenameProject, ResetProject, DeleteProject, DeleteNode, ReviewRequirements, SaveChanges,
    ApplyPreset, Complete, SwitchGroup, DeleteGroup, UnsavedDraft, CustomTask, ManualStock
}

public readonly record struct WindowId(WindowKind Kind, Guid Project=default)
{
    public string Key=>Kind switch
    {
        WindowKind.Main=>"ProjectTracker",
        WindowKind.Library=>"PTnav",
        WindowKind.Project when Project!=Guid.Empty=>$"PT{Project:N}",
        WindowKind.Project=>throw new ArgumentException("Missing project"),
        _=>"PT."+Kind
    };

    public WindowSize Size=>Kind switch
    {
        WindowKind.Main or WindowKind.Project=>new(960,640,440,290),
        WindowKind.Library=>new(320,530,236,245),
        WindowKind.Materials=>new(680,560,420,310),
        WindowKind.Goals=>new(560,550,360,260),
        WindowKind.Compare or WindowKind.Merge=>new(790,560,430,270),
        WindowKind.EditMaterial or WindowKind.ProjectSettings or WindowKind.PresetSettings=>new(470,0),
        WindowKind.ReviewRequirements or WindowKind.SaveChanges=>new(590,0),
        _=>new(370,0)
    };
}

public readonly record struct WindowSize(int Width,int Height,int MinWidth=0,int MinHeight=0)
{
    public bool Compact=>Height==0;
}

public static class WindowPlacement
{
    // A zero-sized ImGui child consumes only the remainder, even after the header overflows.
    public static float BodyHeight(float remaining,float lineHeight,int lines=10)
        => Math.Max(remaining,lines*lineHeight);

    public static bool Valid(Bounds? b)=>b!=null && float.IsFinite(b.X) && float.IsFinite(b.Y)
        && float.IsFinite(b.Width) && float.IsFinite(b.Height) && b.Width>0 && b.Height>0;

    // Coordinates may be negative. Allow spanning monitors while the title remains reachable.
    public static Bounds Screen(Bounds? b,IReadOnlyList<Bounds> screens)
    {
        if(Valid(b))
            foreach(var s in screens)
                if(b!.X<s.X+s.Width && b.X+b.Width>s.X && b.Y>=s.Y && b.Y+24<=s.Y+s.Height &&
                    Math.Min(b.X+b.Width,s.X+s.Width)-Math.Max(b.X,s.X)>=Math.Min(96,b.Width)) return s;
        return screens[0];
    }

    public static Bounds Fit(Bounds? b,WindowSize size,float scale,Bounds screen)
    {
        if(!Valid(b)) b=null;
        float w=Math.Clamp(b?.Width??size.Width*scale,Math.Min(size.MinWidth*scale,screen.Width),screen.Width);
        float h=Math.Clamp(b?.Height??size.Height*scale,Math.Min(size.MinHeight*scale,screen.Height),screen.Height);
        float x=b?.X??screen.X+(screen.Width-w)/2, y=b?.Y??screen.Y+(screen.Height-h)/2;
        return new(Math.Clamp(x,screen.X,screen.X+screen.Width-w),Math.Clamp(y,screen.Y,screen.Y+screen.Height-h),w,h);
    }
}

public sealed record WindowDialog(WindowId Id,string Title,Action Body,WindowId Owner,WindowDialog? Parent);

public sealed class WindowFlow
{
    public WindowDialog? Current {get;private set;}
    private WindowId? pending;
    private WindowDialog? focusedOwnerOf;

    // Disabled widgets do not prevent ImGui from focusing their top-level window.
    // Redirect only on entry into the blocked owner, never on loss to the game.
    public void ObserveOwner(WindowId id,bool focused)
    {
        if(Current is not {} child || child.Owner!=id)return;
        if(!focused){focusedOwnerOf=null;return;}
        if(ReferenceEquals(focusedOwnerOf,child))return;
        focusedOwnerOf=child;
        Focus(child.Id);
    }
    public void Focus(WindowId id)=>pending=Current?.Id??id;
    public bool Take(WindowId id)
    {
        if(pending!=id)return false;
        pending=null;
        return true;
    }
    public void Open(WindowKind kind,string title,Action body,WindowId owner)
    {
        var id=new WindowId(kind);
        if(Current?.Id!=id) Current=new(id,title,body,Current?.Owner??owner,Current);
        Focus(id);
    }
    // A close hotkey and the ImGui Cancel button can arrive in the same frame.
    public void Cancel(WindowDialog rendered)
    {
        if(ReferenceEquals(Current,rendered)) Close();
    }
    public void Close(bool all=false)
    {
        if(Current is not {} old)return;
        focusedOwnerOf=null;
        Current=all?null:old.Parent;
        Focus(old.Owner);
    }
    public void Clear(){Current=null;pending=null;focusedOwnerOf=null;}
}

// Library is an action. Only real pages can become the active main view.
public enum MainView { Workspace, Settings, Diagnostics }

public readonly record struct MainNavigation(MainView View,bool Preset,Guid Document)
{
    public MainNavigation Visit(MainView view)=>this with { View=view };
    public MainNavigation Select(bool preset,Guid id)=>new(MainView.Workspace,preset,id);
    public MainNavigation ShowProject(WindowId target,Guid id)=>
        target.Kind==WindowKind.Main ? Select(false,id) :
        !Preset && Document==id ? this with { Document=Guid.Empty } : this;
}

public static class EditWorkspace
{
    public static WindowId Owner(Guid? project,bool detached) =>
        detached && project is Guid id ? new(WindowKind.Project,id) : new(WindowKind.Main);

    public static WindowId ProjectTarget(Guid id,bool detached,bool always,bool pop)=>
        detached || always || pop ? new(WindowKind.Project,id) : new(WindowKind.Main);

    public static bool SameDraft(bool preset,Guid id,Guid? project,Guid? template)=>
        id!=Guid.Empty && (preset?template:project)==id;

    public static bool NeedsDecision(DraftStamp? initial,DraftStamp current)=>initial!=current;
}

// Capture the requested navigation in the decision, never in the saved document.
// Only an actual commit (including backup) or discard can release it.
public sealed class DraftExit(Action? next)
{
    private Action? pending=next;
    public Action? Complete()
    {
        var result=pending;
        pending=null;
        return result;
    }
}

public sealed record DraftStamp(string Name,string Definition,string Inventory)
{
    // Take snapshots only on open and attempted close. Set iteration order is not a user change.
    public static DraftStamp Capture(string name,Preset data,InventoryOptions inventory)
        =>new(name,System.Text.Json.JsonSerializer.Serialize(data),
            System.Text.Json.JsonSerializer.Serialize(new { inventory.ManualStock, Sources=inventory.Sources.Order(), Owners=inventory.ExcludedOwners.Order() }));
}
