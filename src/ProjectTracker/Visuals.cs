using System.Numerics;
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private static uint Ink(Vector4 c,float alpha=1) => ImGui.GetColorU32(new Vector4(c.X,c.Y,c.Z,alpha));
    private static float LabelWidth(string text)=>ImGui.CalcTextSize(text).X;
    private static float ButtonWidth(string label)=>LabelWidth(label)+ImGui.GetStyle().FramePadding.X*2;
    private static float Gap=>ImGui.GetStyle().ItemSpacing.X;

    private float dragStartWidth;
    private bool dividerChanged;
    private void Divider(bool groups,float width,float available)
    {
        float h=Math.Max(1,ImGui.GetItemRectSize().Y);
        ImGui.SameLine(0,0);
        var pos=ImGui.GetCursorScreenPos();
        ImGui.InvisibleButton(groups?"##groupDivider":"##instanceDivider",new Vector2(Unit,h));
        bool active=ImGui.IsItemActive(), hot=ImGui.IsItemHovered();
        if(active || hot) ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEw);
        var draw=ImGui.GetWindowDrawList();
        var top=pos+new Vector2(Unit*.5f,0);
        var center=top+new Vector2(0,h*.5f);
        var grip=new Vector2(0,Math.Min(1.6f*Unit,h*.45f));
        draw.AddLine(top,top+new Vector2(0,h),Ink(Violet,active||hot?.84f:.18f));
        draw.AddLine(center-grip,center+grip,Ink(Violet,active||hot?1:.55f),Unit*.2f);
        if(hot && !active) Tip(Word("Drag to resize · Double-click to reset"));
        if(ImGui.IsItemActivated()) dragStartWidth=width/Unit;
        bool reset=hot && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left);
        if(reset || active && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
        {
            float delta=ImGui.GetMouseDragDelta(ImGuiMouseButton.Left).X/Unit;
            float value=reset?0:Presentation.PaneWidth(dragStartWidth+(groups?-delta:delta),available/Unit,groups);
            if(groups) settings.GroupWidth=value; else settings.InstanceWidth=value;
            dividerChanged=true;
        }
        if(ImGui.IsItemDeactivated() && dividerChanged) { save(); dividerChanged=false; }
        ImGui.SameLine(0,0);
    }

    // Draw only within the assigned label column, including at non-default game scales.
    private static void Caption(Vector2 at,float width,float height,string text,Vector4 color,float scale=1)
    {
        if(width<=0) return;
        var draw=ImGui.GetWindowDrawList();
        var pos=at+new Vector2(0,MathF.Floor((height-Unit*scale)/2));
        ImGui.PushClipRect(at,at+new Vector2(width,height),true);
        try
        {
            if(scale==1) draw.AddText(pos,Ink(color),text);
            else draw.AddText(ImGui.GetFont(),Unit*scale,pos,Ink(color),text);
        }
        finally { ImGui.PopClipRect(); }
    }

    private static void ClippedLabel(string value)
    {
        float w=Math.Max(1,ImGui.GetContentRegionAvail().X),h=ImGui.GetFrameHeight();
        Caption(ImGui.GetCursorScreenPos(),w,h,value,Lab.Color(Lab.White));
        ImGui.Dummy(new(w,h));
        if(LabelWidth(value)>w) Tip(value);
    }

    private static void Chip(string label,Vector4 tone,bool dot=false)
    {
        var pos=ImGui.GetCursorScreenPos();
        float pad=Unit*.52f, mark=dot?Unit*.83f:0;
        var size=new Vector2(LabelWidth(label)+2*pad+mark,ImGui.GetFrameHeight());
        var draw=ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos,pos+size,Ink(tone,.105f),Space);
        if(dot) draw.AddCircleFilled(pos+new Vector2(pad+Unit*.21f,size.Y/2),Unit*.21f,Ink(tone));
        Caption(pos+new Vector2(pad+mark,0),size.X-pad-mark,size.Y,label,tone);
        ImGui.Dummy(size);
    }

    private void Gauge(Vector2 pos,float width,float height,double? ratio,Vector4 tone)
    {
        if(width<height) return;
        var draw=ImGui.GetWindowDrawList();
        float r=Math.Min(height*.5f,4*Lab.Scale);
        draw.AddRectFilled(pos,pos+new Vector2(width,height),Ink(Hex(0x34394b)),r);
        if(!(ratio>0)) return;
        float filled=Math.Max(1,width*(float)Math.Min(1,ratio.Value));
        r=Math.Min(r,filled*.5f);
        var end=pos+new Vector2(filled,height);
        draw.AddRectFilled(pos,end,Ink(tone),r);
        if(settings.Gradient && filled>height*2)
        {
            var dark=Ink(Hex(0x10141e),.42f);
            draw.AddRectFilledMultiColor(pos+new Vector2(r,0),end-new Vector2(r,0),dark,0,0,dark);
        }
    }

    private static void FoldSpace(float amount)=>ImGui.SetCursorPosY(ImGui.GetCursorPosY()+amount);
    private static void Inset(float amount)=>ImGui.SetCursorPosX(ImGui.GetCursorPosX()+amount);

    private readonly Dictionary<uint,int> activeTabs=new();
    private void Switcher(string id,params (string Name,Action Body)[] items)
    {
        uint key=ImGui.GetID(id);
        int selected=id=="main"?(int)navigation.View:activeTabs.GetValueOrDefault(key);
        ImGui.PushID(id);
        try
        {
            float left=ImGui.GetCursorPosX(), width=ImGui.GetContentRegionAvail().X;
            float used=0;
            for(int i=id=="main"?-1:0;i<items.Length;i++)
            {
                string name=i<0?Word("Library"):items[i].Name;
                float w=(Canvas.Here().Length(name)+(width<=850*Lab.Scale?18:30))*Lab.Scale;
                if(used>0 && used+w+Gap<=width) {Same(); used+=Gap;} else used=0;
                if(Lab.Tab("tab"+i,name,w/Lab.Scale,i==selected,id=="main"?Lab.Size.Tab:32))
                {
                    if(id=="main")
                    {
                        if(i<0)ShowLibrary();
                        else if(i!=selected)
                        {
                            var target=(MainView)i;
                            Leave(()=>navigation=navigation.Visit(target));
                        }
                        selected=(int)navigation.View;
                    }
                    else selected=i;
                }
                used+=w;
            }
            if(id!="main")activeTabs[key]=selected;
            ImGui.SetCursorPosX(left);
            if(id=="project" && selected==0 && width-used>Unit*34) Lab.Same(10);
            else if(id=="main"||Lab.Size.Spacing==3) Lab.Gap();
            if(id=="main" && Editing(drawing))DrawEditor(editor!);
            else items[selected].Body();
        }
        finally { ImGui.PopID(); }
    }
}
