// ImGuiLab a8fd5ac · Canvas and Mix. A value per region keeps nested popups independent.
using static ProjectTracker.Canvas;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal readonly struct Canvas
{

    internal const int White=0xf1f0fc,Dim=0xa6abc2,Violet=0xc8afff,Good=0x63d5b9,Warn=0xf1c779,
        Bad=0xf290a2,Bg=0x10131e,Edge=0x303346,Hover=0x302945,Soft=0x212438,Accent=0x6849a0;
    internal readonly float scale;
    internal readonly float width;
    internal readonly Vector2 origin;
    internal Canvas(Vector2 pos,float w) {origin=pos;width=w;scale=Lab.Scale;}
    internal static Canvas Here()=>new(ImGui.GetCursorScreenPos(),Lab.Width);
    internal void End(float h){ Move(0,0); ImGui.Dummy(Size(Math.Max(1,width),h)); }
    internal bool Narrow=>width<=660;
    internal bool Medium=>width<=850;
    internal int Gap=>Narrow?5:Medium?7:10;
    internal static Vector4 Color(int c,float a=1)=>new((c>>16)/255f,((c>>8)&255)/255f,(c&255)/255f,a);
    internal static uint Ink(int c,float a=1)=>ImGui.GetColorU32(Color(c,a));
    internal Vector2 Size(float w,float h)=>new(w*scale,h*scale);
    internal Vector2 At(float x,float y)=>origin+Size(x,y);
    internal void Move(float x,float y)=>ImGui.SetCursorScreenPos(At(x,y));
    internal void Box(float x,float y,float w,float h,int c,float radius=0,int border=0)
    {
        if(w<=0||h<=0)return;
        var d=ImGui.GetWindowDrawList();
        d.AddRectFilled(At(x,y),At(x+w,y+h),Ink(c),radius*scale);
        if(border!=0)d.AddRect(At(x,y),At(x+w,y+h),Ink(border),radius*scale);
    }
    internal void Stroke(float x,float y,float u,float v,int color,float weight=1,float alpha=1)
        =>ImGui.GetWindowDrawList().AddLine(At(x,y),At(u,v),Ink(color,alpha),scale*weight);
    internal float Length(string text,float font=13)=>ImGui.CalcTextSize(text).X*font/ImGui.GetFontSize();
    internal void Label(float x,float cy,string text,int color=White,float font=13,float max=2000,bool bold=false,float align=0)
    {
        text=text.Replace('\n',' ').Replace('\r',' ');
        if(max<3||text.Length==0)return;
        if(Length(text,font)>max)
        {
            int lo=0,hi=text.Length;
            while(lo<hi)
            {
                int m=(lo+hi+1)/2;
                if(Length(text[..m]+"...",font)<=max)lo=m;else hi=m-1;
            }
            if(lo>0&&char.IsHighSurrogate(text[lo-1]))lo--;
            if(lo==0)return;
            text=text[..lo]+"...";
        }
        if(align>0)x+=(max-Length(text,font))*align;
        var pos=At(x,cy-font/2);
        var d=ImGui.GetWindowDrawList();
        d.AddText(ImGui.GetFont(),font*scale,pos,Ink(color),text);
        if(bold)d.AddText(ImGui.GetFont(),font*scale,pos+Size(.52f,0),Ink(color),text);
    }
    internal bool Hit(string id,float x,float y,float w,float h,out bool hot)
    {
        Move(x,y);
        bool click=ImGui.InvisibleButton("##"+id,Size(Math.Max(1,w),Math.Max(1,h)));
        hot=ImGui.IsItemHovered();
        if(hot)ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        return click;
    }
    internal bool Button(string title,float x,float y,float w,int fill=0,float h=29,int color=White,float font=13)
    {
        bool click=Hit(title,x,y,w,h,out var hot);
        if(hot||fill!=0)Box(x,y,w,h,hot?(fill==Accent?0x8060b7:Hover):fill,5,fill==Accent?0x8866be:fill==Soft?0x37384f:0);
        Label(x,y+h/2,title,color,font,w,fill==Accent,.5f);
        return click;
    }
    internal bool Tab(string title,float x,float y,float w,float h,bool active)
    {
        bool click=Hit(title,x,y,w,h,out var hot);
        if(hot)Box(x,y,w,h,Hover);
        if(active)
        {
            var a=Ink(0x302743,0); var b=Ink(0x302743);
            ImGui.GetWindowDrawList().AddRectFilledMultiColor(At(x,y),At(x+w,y+h),a,a,b,b);
            Box(x,y+h-2,w,2,0xb594ff);
        }
        Label(x,y+h/2,title,active?0xe3d6ff:hot?White:Dim,13,w,active,.5f);
        return click;
    }
    internal void Tick(float x,float cy,bool on)
    {
        Box(x,cy-8.5f,17,17,on?Good:0x111520,4,on?Good:0x505168);
        if(!on)return;
        Stroke(x+4,cy,x+7,cy+3,0x102621,1.45f);
        Stroke(x+7,cy+3,x+13,cy-4,0x102621,1.45f);
    }
    internal void Chevron(float x,float cy,bool down)
    {
        if(down){Stroke(x+2,cy-2,x+6,cy+2,Violet,1.25f);Stroke(x+6,cy+2,x+10,cy-2,Violet,1.25f);}
        else {Stroke(x+4,cy-4,x+8,cy,Violet,1.25f);Stroke(x+8,cy,x+4,cy+4,Violet,1.25f);}
    }
    internal static int Tone(long a,long b)=>a==b&&b>0?Good:a>0?Warn:Bad;
    internal static int Percent(long a,long b)=>b>0?(int)Math.Floor(100d*a/b+.5):0;
    internal void Track(float x,float y,float w,float h,long a,long b)
    {
        Box(x,y,w,h,0x34374b,4);
        Box(x,y,w*Percent(a,b)/100f,h,Tone(a,b),4);
    }
    internal void Sky(float w,float y,float h)
    {
        if(width<=930)return;
        float z=Math.Max(w/1040,h/80),cx=width/2,cy=y+h/2;
        var canvas=this;
        Vector2 P(float x,float t)=>canvas.At(cx+(x-520)*z,cy+(t-40)*z);
        var d=ImGui.GetWindowDrawList();
        ImGui.PushClipRect(At(14,y+1),At(width-14,y+h-1),true);
        try
        {
            (int x,int t)[] path=[(259,63),(335,34),(397,50),(455,16),(514,43),(590,27),(640,60),(675,29),(423,91),(553,84),(496,-10)];
            var pts=path.Select(a=>P(a.x,a.t)).ToArray();
            for(int i=1;i<11;i++)d.AddLine(pts[i<8?i-1:i==8?2:i==9?4:3],pts[i],Ink(0xbea0fc,i==1||i>=6?.12f:.27f),scale);
            for(int i=1;i<=7;i++)d.AddCircleFilled(pts[i],2*scale,Ink(Violet,i<6?.68f:.2f));
            for(int i=0;i<60;i++)d.AddCircleFilled(P(250+i*137%430,i*i*3%79),.7f*scale,Ink(White,.32f));
        }
        finally {ImGui.PopClipRect();}
    }
}

internal static partial class Lab
{
    internal static Core.LayoutMetrics Size=Core.LayoutMetrics.For(Core.DisplayDensity.Compact);
    internal const int White=Canvas.White,Violet=Canvas.Violet,Edge=Canvas.Edge,Hover=Canvas.Hover,Muted=Dim, Card=0x181c2a, Raised=0x24243a, Active=0x31294c, Purple=Accent, Mint=Good;
    internal static readonly (ImGuiCol,int)[] Colors=[
        (ImGuiCol.WindowBg,Bg),(ImGuiCol.ChildBg,0x141824),(ImGuiCol.PopupBg,0x191c2b),
        (ImGuiCol.Text,White),(ImGuiCol.TextDisabled,Dim),(ImGuiCol.Border,Edge),
        (ImGuiCol.TitleBg,0x151824),(ImGuiCol.TitleBgActive,0x24243a),
        (ImGuiCol.FrameBg,0x0d101b),(ImGuiCol.FrameBgHovered,Hover),(ImGuiCol.FrameBgActive,0x212236),
        (ImGuiCol.Header,0x31294c),(ImGuiCol.HeaderHovered,Hover),(ImGuiCol.HeaderActive,Accent),
        (ImGuiCol.Button,0x0d101b),(ImGuiCol.ButtonHovered,Hover),(ImGuiCol.ButtonActive,Accent),
        (ImGuiCol.ScrollbarBg,Bg),(ImGuiCol.ScrollbarGrab,0x464158),(ImGuiCol.ScrollbarGrabHovered,0x70529b)];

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
    internal static void Text(Vector2 p,float x,float y,string text,int color=White,float size=13,float width=1000,bool bold=false)
        =>new Canvas(p,width).Label(x,y+size/2,text,color,size,width,bold);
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
        ImGui.PushID(id);
        try { return Canvas.Here().Button(name,0,0,w,active?Accent:Soft,26,color); }
        finally { ImGui.PopID(); }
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
