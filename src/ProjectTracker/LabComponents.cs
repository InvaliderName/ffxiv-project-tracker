// Adapted from ImGuiLab Preview.Body, InstanceList, Editor, Row, Badge and Entry.
// Inputs are presentation values. The host owns identifiers, state and actions.
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTracker;

internal static partial class Lab
{
    internal static void Title(string section,string name,string summary,float reserved=0)
    {
        var pos=ImGui.GetCursorScreenPos();float w=Width;
        Box(pos,w,76,0x242039,0x403556,10);
        Vector2 center=pos+V(40,38);
        ImGui.GetWindowDrawList().AddCircle(center,21*Scale,Ink(Purple),32);
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
        {
            Line(center,0,23*y,6*x,6*y,Violet);
            Line(center,6*x,6*y,17*x,0,Violet);
            Line(center,4*x,4*y,14*x,14*y,Purple);
        }
        float right=Math.Max(reserved,ImGui.CalcTextSize(summary).X/Scale+24);
        if(w-right<250) right=reserved;
        float limit=Math.Min(w-right,w>1000?w*.44f:w);
        Text(pos,79,14,section,Violet,12,limit-86);
        Text(pos,78,33,name,White,22,limit-86,true);
        if(w>1000 && w-right>w*.44f+190)
        {
            float[] points=[50,23,41,12,43,29,60];
            for(int i=0;i<points.Length;i++)
            {
                float x=w*.44f+i*30;
                if(i>0)Line(pos,x-30,points[i-1],x,points[i],0x43385d);
                Box(pos+V(x-2,points[i]-2),4,4,0x81699e);
            }
        }
        if(w-right>=250 && right>reserved) Text(pos,w-right,31,summary,Muted,13,right-8);
        Gap(76);
    }

    internal static bool InstanceItem(string id,float w,string name,string sub,bool sel)
    {
        bool hit=Hit(id,w,54,out var at,out var hot);
        Box(at,w,54,sel?Active:hot?Hover:0x151925,sel?Purple:0);
        Text(at,10,9,name,White,14,w-18,true);
        Text(at,10,29,sub,Muted,14,w-18);
        return hit;
    }

    internal static void Badge(Vector2 at,float width,string label,int count)
    {
        Box(at,width,25,count==0?Card:0x2c2343,0x534172);
        Text(at,9,5,label,Violet,13,count==0?width-14:width-42);
        if(count==0)return;
        Line(at,width-32,5,width-32,20,0x56496a);
        Text(at,width-25,5,count.ToString(),0xcbbadc,13);
    }

    internal static void Row(Vector2 at,float w,float h,bool sel,bool hot,bool head,bool open,
        string name,string number,string meta,float end)
    {
        Box(at,w,h,sel?Active:hot?Hover:head?Raised:Card,0,head?5:3);
        if(head||sel)Box(at,3,h,0x9974e3);
        if(head)
        {
            float d=4;
            if(open)
            {
                Line(at,13,20-d/2,18,20+d/2,Violet,1.6f);
                Line(at,18,20+d/2,23,20-d/2,Violet,1.6f);
            }
            else
            {
                Line(at,16,16,20,20,Violet,1.6f);
                Line(at,20,20,16,24,Violet,1.6f);
            }
            float extra=meta.Length>0 && end>260?ImGui.CalcTextSize(meta).X/Scale+14:0;
            Text(at,33,12,name,White,15,end-extra-38,true);
            if(extra>0) Text(at,end-extra,14,meta,Muted,12,extra);
        }
        else
        {
            Text(at,17,12,number,Violet,12);
            Text(at,47,10,name,White,14,end-51);
        }

    }

    internal static bool Entry(string id,string code,string name,string sub,bool sel)
    {
        float w=Width;
        bool hit=Hit(id,w,54,out var at,out var hot);
        Box(at,w,54,sel?Active:hot?Hover:0x1e2231,sel?Purple:Edge);
        float start=code.Length==0?12:50;
        if(code.Length!=0)Text(at,10,20,code,Violet,13);
        Text(at,start,8,name,White,14,w-start-28,true);
        Text(at,start,29,sub,Muted,12,w-start-8);
        if(hot)ImGui.SetTooltip(name+" / "+sub);
        if(sel){Line(at,w-23,24,w-19,28,Mint,2);Line(at,w-19,28,w-12,20,Mint,2);}
        return hit;
    }
}
