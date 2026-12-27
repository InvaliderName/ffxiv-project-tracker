// Adapted from ImGuiLab Preview.Body, InstanceList, Editor, Row, Badge and Entry.
// Inputs are presentation values. The host owns identifiers, state and actions.
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal static partial class Lab
{
    // ImGuiLab Refinement.cs, a308297
    internal static bool Tab(string id,string name,float w,bool active)
    {
        bool hit=Hit(id,w,27,out var pos,out bool hot);
        if(hot||active) Box(pos,w,26,hot?Hover:Raised,0,3);
        if(active) Line(pos,0,26,w,26,Violet,2);
        Text(pos,Math.Max(3,(w-ImGui.CalcTextSize(name).X/Scale)/2),6,name,active?Violet:hot?White:Muted,14,w-5,active);
        return hit;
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
        Row(pos,w,Size.PhaseHeight,false,hot,true,open,name,"","",w);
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

    internal static bool InstanceItem(string id,float w,string name,string sub,bool sel,string progress)
    {
        bool hit=Hit(id,w,Size.Item,out var at,out var hot);
        Box(at,w,Size.Item,sel?Active:hot?Hover:0x151925,sel?Purple:0);
        float right=progress.Length==0?0:ImGui.CalcTextSize(progress).X/Scale+10;
        Text(at,9,(Size.Item-36)/2f,name,White,14,w-15-right,true);
        if(right>0) Text(at,w-right,(Size.Item-36)/2f,progress,sel?Violet:Muted,14,right);
        Text(at,9,Size.Item/2f-2,sub,Muted,14,w-16);
        return hit;
    }

    internal static void Badge(Vector2 at,float width,string label,int count)
    {
        Box(at,width,Size.Badge,count==0?Card:0x2c2343,0x534172);
        Text(at,9,(Size.Badge-14)/2f,label,Violet,13,count==0?width-14:width-42);
        if(count==0)return;
        Line(at,width-32,4,width-32,Size.Badge-4,0x56496a);
        Text(at,width-25,(Size.Badge-14)/2f,count.ToString(),0xcbbadc,13);
    }

    internal static void Row(Vector2 at,float w,float h,bool sel,bool hot,bool head,bool open,
        string name,string number,string meta,float end)
    {
        Box(at,w,h,sel?Active:hot?Hover:head?Raised:Card,0,head?5:3);
        if(head||sel)Box(at,3,h,0x9974e3);
        if(head)
        {
            float d=4,cy=h/2;
            if(open)
            {
                Line(at,13,cy-d/2,18,cy+d/2,Violet,1.6f);
                Line(at,18,cy+d/2,23,cy-d/2,Violet,1.6f);
            }
            else
            {
                Line(at,16,cy-4,20,cy,Violet,1.6f);
                Line(at,20,cy,16,cy+4,Violet,1.6f);
            }
            float extra=meta.Length>0 && end>260?ImGui.CalcTextSize(meta).X/Scale+14:0;
            Text(at,33,cy-7.5f,name,White,15,end-extra-38,true);
            if(extra>0) Text(at,end-extra,cy-7,meta,Muted,12,extra);
        }
        else
        {
            Line(at,9,h-1,w-5,h-1,0x232737);
            Text(at,10,h/2-7,number,Violet,12);
            Text(at,37,h/2-7,name,White,14,end-41);
        }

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
