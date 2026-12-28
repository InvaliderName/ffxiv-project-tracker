// ImGuiLab a8fd5ac · Board, Dialogs and navigation
using static ProjectTracker.Canvas;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal static partial class Lab
{
    internal static int RowHeight=>Size.StepHeight;
    internal static bool Tab(string id,string name,float w,bool active,float height=32)
    {
        ImGui.PushID(id);
        try { return Canvas.Here().Tab(name,0,0,w,height,active); }
        finally { ImGui.PopID(); }
    }

    internal static void Band(string text)
    {
        var c=Canvas.Here();
        c.Box(0,5,c.width,1,Edge);
        c.Label(0,24,text,Violet,14,c.width,true);
        c.End(39);
    }

    internal static void SelectLine(string caption,ref int value,params string[] options)
    {
        var c=Canvas.Here();
        c.Label(0,12,caption);
        c.Move(0,26);
        ImGui.SetNextItemWidth(Math.Min(420,c.width)*Scale);
        if(ImGui.BeginCombo("##"+caption,options[Math.Clamp(value,0,options.Length-1)]))
        {
            try
            {
                for(int i=0;i<options.Length;i++)
                {
                    if(ImGui.Selectable(options[i]+"##"+i,i==value))value=i;
                    if(i==value)ImGui.SetItemDefaultFocus();
                }
            }
            finally { ImGui.EndCombo(); }
        }
        Gap(3);
    }

    internal static bool Option(string caption,ref bool value,bool enabled=true)
    {
        ImGui.BeginDisabled(!enabled);
        try
        {
            var c=Canvas.Here();
            var label=caption.Split("##")[0];
            float width=Math.Min(c.width,Math.Max(17,26+c.Length(label)));
            bool hit=c.Hit(caption,0,0,width,26,out bool hot);
            if(hit)value=!value;
            c.Tick(0,13,value);
            c.Label(26,13,label,hot?Violet:White,13,width-25);
            if(hot&&c.Length(label)>width-25)ImGui.SetTooltip(label);
            return hit;
        }
        finally { ImGui.EndDisabled(); }
    }

    internal static bool Fold(string id,string name,ref bool open)
    {
        float w=Math.Max(1,Width);
        if(Hit(id,w,Size.PhaseHeight,out var pos,out var hot)) open=!open;
        var c=new Canvas(pos,w);
        c.Box(0,0,w,Size.PhaseHeight,hot?Hover:Raised,4);
        c.Chevron(9,Size.PhaseHeight/2,open);
        c.Label(30,Size.PhaseHeight/2,name,White,13,w-36,true);
        return open;
    }

    internal static bool PopOut(float h)
    {
        bool hit=Hit("##detach",h,h,out var p,out var hot);
        Box(p,h,h,hot?Hover:Raised,Edge,4);
        float a=h*.26f,b=h-a,m=h*.5f;
        Line(p,a,a,m,a,Violet); Line(p,a,a,a,b,Violet);
        Line(p,a,b,b,b,Violet); Line(p,b,b,b,m,Violet);
        Line(p,m,m,b,a,White,1.5f); Line(p,b,a,b,a+4,White); Line(p,b,a,b-4,a,White);
        return hit;
    }

    // Each live description keeps only its latest layout, including during resizing.
    private sealed class HeaderLayout
    {
        public float Width,FontSize,Probe;
        public string[] Lines=[];
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<string,HeaderLayout> headerLayouts=new();

    internal static void HeaderDescription(Canvas c,float x,float cy,float available,float title,float summary,string description)
    {
        float width=Core.Presentation.DescriptionWidth(available,title,summary,description);
        if(width<=0)return;
        var layout=headerLayouts.GetValue(description,static _=>new HeaderLayout());
        float fontSize=ImGui.GetFontSize(),probe=c.Length("MWil 0123");
        if(layout.Width!=width || layout.FontSize!=fontSize || layout.Probe!=probe)
        {
            layout.Lines=Core.Presentation.DescriptionLines(description,width,t=>c.Length(t,13));
            layout.Width=width;
            layout.FontSize=fontSize;
            layout.Probe=probe;
        }
        var lines=layout.Lines;
        const float spacing=16;
        float first=cy-(lines.Length-1)*spacing/2;
        for(int i=0;i<lines.Length;i++)
            c.Label(x+available-width,first+i*spacing,lines[i],Dim,13,width,false,.5f);
    }

    internal static void HeaderTip(string info,string description)
    {
        if(!ImGui.IsItemHovered())return;
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(360*Scale);
        ImGui.TextUnformatted(info);
        if(!string.IsNullOrWhiteSpace(description))ImGui.TextUnformatted(description);
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    internal static void Title(string section,string name,string summary,float reserved=0,string description="")
    {
        var c=Canvas.Here();
        float h=c.Medium?68:Size.Title;
        c.Box(0,0,c.width,h,0x241f3b,7,0x40375c);
        c.Sky(c.width,0,h);
        float end=c.width-reserved-25;
        c.Label(12,h/2-9,name,White,c.Narrow?17:21,end,true);
        c.Label(12,h/2+14,section+" · "+summary,0xc3bbdc,12,end);
        if(!string.IsNullOrWhiteSpace(description))
            HeaderDescription(c,12,h/2,end,c.Length(name,c.Narrow?17:21),c.Length(section+" · "+summary,12),description);
        c.End(h);
    }

    internal static bool Rail(string id,float w,string name,string note,bool selected,int? count,int total)
    {
        var c=Canvas.Here();
        float h=count.HasValue?Size.Item:54;
        bool click=c.Hit(id,0,0,w,h,out var hot);
        if(selected||hot)c.Box(0,0,w,h,selected?Active:Hover,4);
        if(selected)c.Box(0,0,3,h,0xb89aff,1);
        float l=c.Medium?9:14,r=w-12;
        c.Label(l,14,name,White,c.Medium?12:13,r-l-(count.HasValue?36:0),true);
        c.Label(l,34,note,Dim,12,r-l);
        if(count is int a)
        {
            c.Label(r-35,14,$"{a}/{total}",Tone(a,total),11,35,false,1);
            c.Track(l,47,r-l,3,a,total);
        }
        return click;
    }

    internal static bool Entry(string id,string code,string name,string sub,bool sel)
    {
        var c=Canvas.Here();
        bool hit=c.Hit(id,0,0,c.width,28,out bool hot);
        if(sel||hot)c.Box(0,0,c.width,28,sel?Active:Hover,4);
        float start=code.Length==0?4:43;
        if(code.Length!=0)c.Label(5,14,code,Violet,12,36,true);
        float space=c.width-start-7, left=sub.Length==0?space:space*.48f;
        c.Label(start,14,name,White,13,left,true);
        c.Label(start+left+4,14,sub,Dim,12,space-left-4,false,1);
        if(hot)ImGui.SetTooltip(name+" / "+sub);
        return hit;
    }
}
