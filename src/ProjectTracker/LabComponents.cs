// ImGuiLab a8fd5ac · Board, Dialogs and navigation
using static ProjectTracker.Canvas;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal static partial class Lab
{
    internal static int RowHeight=>Size.Spacing switch {3=>38,1=>26,_=>32};
    internal static bool Tab(string id,string name,float w,bool active,float height=32)
    {
        ImGui.PushID(id);
        try { return Canvas.Here().Tab(name,0,0,w,height,active); }
        finally { ImGui.PopID(); }
    }

    internal static void Band(string text)
    {
        Gap(5);
        var at=ImGui.GetCursorScreenPos();
        Box(at,Width,26,Raised,0,3);
        Box(at,3,26,Purple);
        Text(at,10,6,text,Violet,14,Width-14,true);
        Gap(26);
    }
    internal static void SelectLine(string caption,ref int value,params string[] options)
    {
        Label(caption);
        for(int i=0;i<options.Length;i++)
        {
            float w=ImGui.CalcTextSize(options[i]).X/Scale+24;
            if(i>0 && ImGui.GetItemRectMax().X+w*Scale+8*Scale<ImGui.GetWindowPos().X+ImGui.GetWindowWidth()-22*Scale) Same(4);
            if(Tab(caption+i,options[i],w,i==value))value=i;
        }
    }
    internal static bool Option(string caption,ref bool value,bool enabled=true)
    {
        ImGui.BeginDisabled(!enabled);
        try
        {
            if(ImGui.CalcTextSize(caption).X+ImGui.GetFrameHeightWithSpacing()+8*Scale<=ImGui.GetContentRegionAvail().X)
                return ImGui.Checkbox(caption,ref value);
            bool changed=ImGui.Checkbox("##"+caption,ref value);
            Same();
            ImGui.TextWrapped(caption);
            return changed;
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

    internal static void Title(string section,string name,string summary,float reserved=0)
    {
        var pos=ImGui.GetCursorScreenPos();
        float w=Width,h=Math.Min(56,Size.Title);
        Box(pos,w,h,0x242039,0x403556,5);
        float right=reserved>0?reserved:ImGui.CalcTextSize(summary).X/Scale+24;
        if(w-right<245)right=reserved;
        Text(pos,12,h/2-19,section,Violet,14,w-right-20);
        Text(pos,12,h/2-3,name,White,19,w-right-20,true);
        if(right>reserved)Text(pos,w-right,h/2-7,summary,Muted,14,right-8);
        Gap(h);
    }

    internal static bool Rail(string id,float w,string name,string note,bool selected,int? count,int total)
    {
        var c=Canvas.Here();
        float h=count.HasValue?57:54;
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
        float w=Width;
        bool hit=Hit(id,w,Size.Item,out var at,out var hot);
        Box(at,w,Size.Item,sel?Active:hot?Hover:0x1e2231,sel?Purple:Edge);
        float start=code.Length==0?12:50;
        if(code.Length!=0)Text(at,10,Size.Item/2f-7,code,Violet,13);
        Text(at,start,(Size.Item-34)/2f,name,White,14,w-start-28,true);
        Text(at,start,Size.Item/2f+1,sub,Muted,12,w-start-8);
        if(hot)ImGui.SetTooltip(name+" / "+sub);
        if(sel){float y=Size.Item/2f; Line(at,w-23,y-3,w-19,y+1,Mint,2);Line(at,w-19,y+1,w-12,y-7,Mint,2);}
        return hit;
    }
}
