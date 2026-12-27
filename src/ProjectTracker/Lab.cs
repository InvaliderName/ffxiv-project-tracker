// Source: InvaliderName/ImGuiLab 6722894, Preview.cs. See UI_LAB_PROGRESS.md.
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal static partial class Lab
{
    internal static Core.LayoutMetrics Size=Core.LayoutMetrics.For(Core.DisplayDensity.Compact);
    internal const int White=0xedf0f7, Muted=0xa6aec1, Violet=0xc5afff, Edge=0x343448,
        Bg=0x111520, Card=0x171b28, Raised=0x222337, Active=0x342950, Hover=0x332c4b,
        Purple=0x76569f, Mint=0x65dab0, Rose=0xff99aa;
    internal static readonly (ImGuiCol,int)[] Colors=new (ImGuiCol,int)[]{(ImGuiCol.WindowBg,Bg),(ImGuiCol.ChildBg,Bg),(ImGuiCol.Border,Edge),
            (ImGuiCol.TitleBg,0x191927),(ImGuiCol.TitleBgActive,0x241e36),(ImGuiCol.Text,White),
            (ImGuiCol.TextDisabled,Muted),(ImGuiCol.FrameBg,0x0d111b),(ImGuiCol.ScrollbarBg,Bg),
            (ImGuiCol.Button,Active),(ImGuiCol.ButtonHovered,Hover),(ImGuiCol.ButtonActive,Purple),
            (ImGuiCol.Header,Active),(ImGuiCol.HeaderHovered,Hover),(ImGuiCol.HeaderActive,Purple),
            (ImGuiCol.PopupBg,Card),(ImGuiCol.ScrollbarGrab,0x464158),(ImGuiCol.ScrollbarGrabHovered,Purple)};
    internal static float Scale => ImGui.GetTextLineHeight()/14f;
    internal static Vector2 V(float x,float y) => new Vector2(x,y)*Scale;
    internal static Vector4 Color(int c) => new((c>>16)/255f,((c>>8)&255)/255f,(c&255)/255f,1);
    internal static uint Ink(int c) => ImGui.GetColorU32(Color(c));
    internal static float Width => ImGui.GetContentRegionAvail().X/Scale;
    internal static float Height => ImGui.GetContentRegionAvail().Y/Scale;
    internal static void Box(Vector2 pos,float w,float h,int fill,int border=0,float r=6)
    {
        var draw=ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos,pos+V(w,h),Ink(fill),r*Scale);
        if(border!=0) draw.AddRect(pos,pos+V(w,h),Ink(border),r*Scale);
    }
    internal static void Line(Vector2 p,float x,float y,float a,float b,int color,float weight=1)
        => ImGui.GetWindowDrawList().AddLine(p+V(x,y),p+V(a,b),Ink(color),weight*Scale);
    internal static void Text(Vector2 p,float x,float y,string text,int color=White,float size=14,float width=1000,bool bold=false)
    {
        if(width<=1)return;
        size=Math.Max(14,size);
        float Measure(string s)=>ImGui.CalcTextSize(s).X/Scale*size/14;
        if(Measure(text)>width)
        {
            int low=0,high=text.Length;
            while(low<high)
            {
                int middle=(low+high+1)/2;
                if(Measure(text[..middle]+"...")<=width) low=middle;
                else high=middle-1;
            }
            if(low>0 && char.IsHighSurrogate(text[low-1]))low--;
            if(low==0)return;
            text=text[..low]+"...";
        }
        var d=ImGui.GetWindowDrawList();
        d.AddText(ImGui.GetFont(),size*Scale,p+V(x,y),Ink(color),text);
        if(bold)d.AddText(ImGui.GetFont(),size*Scale,p+V(x+.55f,y),Ink(color),text);
    }
    internal static bool Hit(string id,float w,float h,out Vector2 pos,out bool hot)
    {
        pos=ImGui.GetCursorScreenPos();
        bool hit=ImGui.InvisibleButton(id,V(Math.Max(1,w),h));
        hot=ImGui.IsItemHovered();
        if(hot)ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        return hit;
    }
    internal static bool Button(string id,string name,float w,bool active=false,int color=White)
    {
        bool hit=Hit(id,w,Size.Tab,out var pos,out bool hot);
        Box(pos,w,Size.Tab,hot?Hover:active?Active:Raised,active?Purple:Edge);
        Text(pos,Math.Max(5,(w-ImGui.CalcTextSize(name).X/Scale)/2),(Size.Tab-14)/2f,name,active?Violet:color,14,w-8);
        return hit;
    }
    internal static void Child(string id,float w,float h,Action draw)
    {
        bool show=ImGui.BeginChild(id,V(w,h),false);
        try { if(show) draw(); } finally { ImGui.EndChild(); }
    }
    internal static void Same(float gap=6)=>ImGui.SameLine(0,gap*Scale);
    internal static void Gap(float height=4)=>ImGui.Dummy(V(1,height));
    internal static void Label(string s,int color=Muted,float size=13)
    {
        Text(ImGui.GetCursorScreenPos(),5,3,s,color,size,Width-8);
        Gap(size+6);
    }
}
