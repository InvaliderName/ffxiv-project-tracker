using System.Numerics;
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private readonly WindowFlow flow=new();
    private WindowDialog? dialog=>flow.Current;
    private WindowId drawing,editorOwner;
    private readonly Dictionary<WindowId,int> lastFrame=[];
    private readonly List<Bounds> screens=[];
    private readonly Dictionary<WindowId,Bounds> running=[];
    private void ShowDialog(WindowKind kind,string title,Action body,WindowId? owner=null)
        =>flow.Open(kind,title,body,owner??drawing);
    public void ShowMain(){Open=true;flow.Focus(new(WindowKind.Main));}

    private void ReturnFocus(WindowId owner)
    {
        if(OpenWindow(owner)) flow.Focus(owner);
        else if(Open) flow.Focus(new(WindowKind.Main));
        else if(libraryOpen)flow.Focus(new(WindowKind.Library));
    }

    private bool OpenWindow(WindowId id)=>id.Kind switch
    {
        WindowKind.Main=>Open,
        WindowKind.Project=>detached.Contains(id.Project),
        WindowKind.Library=>libraryOpen,
        _=>false
    };

    private static bool KeyPressed(ImGuiKey key)=>ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows)
        && !ImGui.IsPopupOpen("",ImGuiPopupFlags.AnyPopup) && ImGui.IsKeyPressed(key,false);

    private void ReadScreens()
    {
        screens.Clear();
        var viewport=ImGui.GetMainViewport();
        var pos=viewport.WorkPos;
        var size=viewport.WorkSize;
        if(size.X<1 || size.Y<1)return;
        screens.Add(new(pos.X,pos.Y,size.X,size.Y));
        if((ImGui.GetIO().ConfigFlags&ImGuiConfigFlags.ViewportsEnable)==0)return;
        var monitors=ImGui.GetPlatformIO().Monitors;
        for(int i=0;i<monitors.Size;i++)
        {
            var m=monitors[i];
            if(m.WorkSize.X>0 && m.WorkSize.Y>0)
                screens.Add(new(m.WorkPos.X,m.WorkPos.Y,m.WorkSize.X,m.WorkSize.Y));
        }
    }

    // The editing workspace and dialogs participate in close-hotkey arbitration.
    private sealed class DialogHost() : Dalamud.Interface.Windowing.Window("Project Tracker")
    {
        public Action? Content;
        public override void Draw()=>Content?.Invoke();
    }

    private readonly Dalamud.Interface.Windowing.WindowSystem dialogSystem=new(),workspaceSystem=new();
    private DialogHost? workspaceHost;
    private static DialogHost CreateHost(Dalamud.Interface.Windowing.WindowSystem system)
    {
        var window=new DialogHost { DisableWindowSounds=true, DisableFadeInFadeOut=true,
            AllowPinning=false, AllowClickthrough=false, AllowBackgroundBlur=false };
        system.AddWindow(window);
        return window;
    }
    private DialogHost? host;
    private float materialHeight;
    private void DrawDialog(WindowDialog active)
    {
        host??=CreateHost(dialogSystem);
        bool show=true;
        Window(active.Id,active.Title,ref show,active.Body,host);
        if(!show) flow.Cancel(active);
    }

    private void Window(WindowId id,string title,ref bool show,Action body,DialogHost? managed=null)
    {
        string key=id.Key;
        int frame=ImGui.GetFrameCount();
        bool first=!lastFrame.TryGetValue(id,out var prior)||prior!=frame-1;
        lastFrame[id]=frame;
        var size=id.Size;
        float scale=Lab.Scale;
        var flags=ImGuiWindowFlags.NoFocusOnAppearing|ImGuiWindowFlags.HorizontalScrollbar;
        var saved=initialized && !size.Compact?layout.Geometry.GetValueOrDefault(key):null;
        var box=first?saved:running.GetValueOrDefault(id);
        var parent=dialog is {} d && d.Id==id?d.Parent?.Id??d.Owner:default;
        var anchor=dialog?.Id==id?running.GetValueOrDefault(parent):null;
        var screen=WindowPlacement.Screen(box??anchor,screens);
        var max=new Vector2(screen.Width,screen.Height);
        bool request=flow.Take(id);
        if(size.Compact)
        {
            flags|=ImGuiWindowFlags.NoSavedSettings|ImGuiWindowFlags.AlwaysAutoResize;
            float width=Math.Min(max.X,size.Width*scale);
            float minimum=id.Kind==WindowKind.EditMaterial && !first?Math.Min(materialHeight,max.Y):0;
            ImGui.SetNextWindowSizeConstraints(new(width,minimum),new(width,max.Y));
            if(first)
            {
                var center=anchor==null?new Vector2(screen.X,screen.Y)+max/2:
                    new Vector2(anchor.X+anchor.Width/2,anchor.Y+anchor.Height/2);
                center=Vector2.Clamp(center,new Vector2(screen.X+width/2,screen.Y),
                    new Vector2(screen.X+max.X-width/2,screen.Y+max.Y));
                ImGui.SetNextWindowPos(center,ImGuiCond.Always,new Vector2(.5f,.5f));
            }
        }
        else
        {
            ImGui.SetNextWindowSizeConstraints(Vector2.Min(max,new Vector2(size.MinWidth,size.MinHeight)*scale),max);
            var fit=WindowPlacement.Fit(box,size,scale,screen);
            if(first && WindowPlacement.Valid(saved))
            {
                ImGui.SetNextWindowPos(new(fit.X,fit.Y));
                ImGui.SetNextWindowSize(new(fit.Width,fit.Height));
            }
            else if(first) ImGui.SetNextWindowSize(new Vector2(fit.Width,fit.Height),ImGuiCond.FirstUseEver);
        }
        bool blocked=dialog!=null && dialog.Id!=id;
        bool isEditor=!blocked && Editing(id);
        if(isEditor)managed=workspaceHost??=CreateHost(workspaceSystem);
        if(request)
        {
            ImGui.SetNextWindowCollapsed(false);
            if(managed==null) ImGui.SetNextWindowFocus();
            else flags&=~ImGuiWindowFlags.NoFocusOnAppearing;
        }
        if(blocked) flags|=ImGuiWindowFlags.NoBringToFrontOnFocus;
        string label=title.Replace("##","#\u200b#")+"###"+key;
        // gc-imgui 33d28f5 positions the two right-hand buttons one font size
        // apart, but adds twice FramePadding.X to both hit rectangles.
        var padding=ImGui.GetStyle().FramePadding;
        bool adjacent=!blocked && ImGui.GetStyle().WindowMenuButtonPosition==ImGuiDir.Right;
        if(adjacent)ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(0,padding.Y));
        try
        {
            if(managed!=null)
            {
                managed.WindowName=label;
                managed.Flags=flags;
                managed.IsOpen=true;
                // Let the host submit focus immediately before its own Begin.
                if(request) managed.BringToFront();
                managed.Content=()=>
                {
                    // Recover a missed handoff before processing input and before
                    // Dalamud samples IsFocused for close-hotkey arbitration.
                    if(request && !ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
                        ImGui.SetWindowFocus();
                    bool allowClose=!isEditor || CanCloseEditor();
                    Render(true);
                    managed.RespectCloseHotkey=allowClose && (!isEditor || CanCloseEditor());
                };
                try { (isEditor?workspaceSystem:dialogSystem).Draw(); }
                finally { managed.Content=null; }
                show=managed.IsOpen;
                if(isEditor && !show && ImGui.IsKeyPressed(ImGuiKey.Escape,false))
                {
                    // Escape exits edit mode only. X may also close the workspace.
                    show=true;
                    if(Editing(id) && dialog==null && editor!.ConfirmClose==null && CanCloseEditor())Leave();
                }
                if(!show){lastFrame.Remove(id);running.Remove(id);}
                return;
            }
            var visible=blocked?ImGui.Begin(label,flags):ImGui.Begin(label,ref show,flags);
            try
            {
                if(!show){lastFrame.Remove(id);running.Remove(id);return;}
                Render(visible);
            }
            finally { ImGui.End(); }
        }
        finally
        {
            if(adjacent)ImGui.PopStyleVar();
            drawing=default;
        }

        void Render(bool visible)
        {
            if(adjacent)ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,padding);
            drawing=id;
            try
            {
                if(blocked)flow.ObserveOwner(id,ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows));
                var pos=ImGui.GetWindowPos();
                var extent=ImGui.GetWindowSize();
                var actual=new Bounds(pos.X,pos.Y,extent.X,extent.Y);
                if(!ImGui.IsMouseDown(ImGuiMouseButton.Left))
                {
                    var area=WindowPlacement.Screen(actual,screens);
                    // Keep a spanning window in place if its title is reachable.
                    if(actual.Y<area.Y || actual.Y+24>area.Y+area.Height ||
                        actual.X+extent.X<area.X+80 || actual.X>area.X+area.Width-80 ||
                        (screens.Count==1 || size.Compact) && (actual.X<area.X || actual.X+extent.X>area.X+area.Width ||
                        actual.Y+extent.Y>area.Y+area.Height))
                    {
                        var fit=WindowPlacement.Fit(actual,size,scale,area);
                        ImGui.SetWindowPos(new Vector2(fit.X,fit.Y));
                        actual=actual with { X=fit.X,Y=fit.Y };
                    }
                }
                running[id]=actual;
                if(!visible)return;
                if(first && size.Compact) ImGui.SetScrollY(0);
                if(initialized && !size.Compact && actual!=saved && WindowPlacement.Valid(actual))
                {
                    layout.Geometry[key]=actual;
                    geometryChanged=true;
                }
                ImGui.BeginDisabled(blocked);
                try
                {
                    if(!blocked && notice.Length>0)
                    {
                        if(Btn(Word("Dismiss"))) notice="";
                        Same(); ImGui.TextWrapped(Words.Error(notice,german));
                    }
                    body();
                    if(id.Kind==WindowKind.EditMaterial)
                    {
                        // Auto-fit truncates fractional pixels. Round up the content including bottom padding.
                        var style=ImGui.GetStyle();
                        materialHeight=MathF.Ceiling(ImGui.GetCursorPosY()-style.ItemSpacing.Y+style.WindowPadding.Y)+1;
                    }
                }
                finally { ImGui.EndDisabled(); }
            }
            catch(Exception ex){notice=ex.Message;}
            finally { if(adjacent)ImGui.PopStyleVar(); }
        }
    }
}
