// Material renderer adapted from ImGuiLab ac79beb, Materials.cs.
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private (Guid Project,MaterialKey Key)? hoveredMaterial;
    private int tracePage;

    private void CoverageBar(Canvas c, float cy, Demand item)
    {
        float x=0, w=c.width, scale=c.scale;
        float green=w*item.Completed/item.Total;
        float filled=item.Covered is long n?w*n/item.Total:green;
        var draw=ImGui.GetWindowDrawList();
        void Segment(float left,float right,int color)
        {
            if(right<=left)return;
            draw.PushClipRect(c.At(x+left,cy-10),c.At(x+right,cy+10),true);
            draw.AddRectFilled(c.At(x,cy-10),c.At(x+w,cy+10),Canvas.Ink(color,.46f),4*scale);
            if(settings.Gradient && right-left>40)
            {
                var shade=Canvas.Ink(Canvas.Bg,.26f);
                draw.AddRectFilledMultiColor(c.At(left+4,cy-10),c.At(right-4,cy+10),shade,0,0,shade);
            }
            draw.PopClipRect();
        }
        Segment(0,green,Canvas.Good);
        Segment(green,filled,Canvas.Warn);
        Segment(filled,w,item.Allocated.HasValue?Canvas.Bad:Canvas.Dim);
        string label=Coverage.Caption(item);
        if(c.Length(label)+10>w)label=Coverage.Quantity(item);
        if(c.Length(label)+10>w)label=Coverage.PercentText(item);
        c.Label(x,cy+1,label,Canvas.Bg,13,w,true,.5f);
        c.Label(x,cy,label,0xffffff,13,w,true,.5f);
    }

    private void TraceTooltip(Project p, Balance balance, Demand item, string title)
    {
        var rows=Coverage.Trace(balance,p,item.Key);
        var screen=ImGui.GetWindowViewport().WorkSize/Lab.Scale;
        float w=Math.Min(Math.Max(448,240+4*Canvas.Here().Length(item.Total.ToString(),12)),screen.X-38);
        int perPage=Math.Clamp((int)((screen.Y*.74f-144)/60),1,6);
        int pages=(rows.Length+perPage-1)/perPage;
        if(ImGui.IsKeyPressed(ImGuiKey.PageDown,false))tracePage++;
        if(ImGui.IsKeyPressed(ImGuiKey.PageUp,false))tracePage--;
        tracePage=Math.Clamp(tracePage,0,pages-1);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding,System.Numerics.Vector2.Zero);
        ImGui.BeginTooltip();
        try
        {
            var c=new Canvas(ImGui.GetCursorScreenPos(),w);
            const int White=Canvas.White, Dim=Canvas.Dim, Good=Canvas.Good, Bad=Canvas.Bad,
                Warn=Canvas.Warn, Violet=Canvas.Violet, Edge=Canvas.Edge;
            c.Move(12,8);
            Icon(item.Key.Item,settings.TipIcons,null,18);
            float left=(ImGui.GetCursorScreenPos().X-c.origin.X)/c.scale;
            c.Label(left,17,title,Violet,14,w-left-12,true);
            c.Label(12,39,Coverage.Caption(item),White,13,w-24,true);
            void Columns(float cy,string label,string total,string done,string assigned,string lack)
            {
                float cell=Math.Min(Math.Max(60,c.Length(item.Total.ToString(),12)+8),(w-128)/4);
                c.Label(12,cy,label,White,12,w-30-4*cell);
                c.Label(w-12-4*cell,cy,total,White,12,cell,false,1);
                c.Label(w-12-3*cell,cy,done,Good,12,cell,false,1);
                c.Label(w-12-2*cell,cy,assigned,assigned=="?"?Dim:Warn,12,cell,false,1);
                c.Label(w-12-cell,cy,lack,lack is "?" or "0"?Dim:Bad,12,cell,false,1);
            }
            Columns(64,Word("Origin"),Word("Required"),Word("Done"),Word("Stock share"),Word("Shortfall"));
            Columns(84,Word("Total"),item.Total.ToString(),item.Completed.ToString(),Coverage.CountText(item.Allocated),Coverage.CountText(item.Shortfall));
            c.Stroke(12,98,w-12,98,Edge);
            float y=113;
            PhaseKey? previous=null;
            var def=p.Definition;
            foreach(var row in rows.Skip(tracePage*perPage).Take(perPage))
            {
                var key=row.Phase;
                if(previous==null || previous.Value.Instance!=key.Instance)
                {
                    var i=def.Instances.FindIndex(x=>x.Id==key.Instance);
                    string instance=i<0 ? Word(key.Instance==null?"Project":"Instance") : def.Instances[i].Name;
                    if(i>=0 && (c.Length(instance)>w-24 || def.Instances.Count(x=>x.Name==instance)>1))
                        instance=$"{i+1} · {instance}";
                    c.Label(12,y,instance,Violet,13,w-24,true);
                    y+=20;
                }
                var phase=def.Phases.First(x=>x.Id==key.Phase);
                if(previous!=key)
                {
                    c.Label(22,y,phase.Name,Dim,12,w-34);
                    y+=19;
                }
                previous=key;
                var part=row.Part;
                string step=part.Step==Guid.Empty ? Word("Unassigned phase demand")
                    : phase.Steps.First(x=>x.Id==part.Step).Name;
                Columns(y,"      "+step,part.Quantity.ToString(),row.Completed.ToString(),
                    Coverage.CountText(part.Credit),Coverage.CountText(row.Missing));
                y+=21;
            }
            if(pages>1){c.Label(12,y+4,$"{Word("Trace pages")}   ·   {tracePage+1} / {pages}",Violet,12,w-24);y+=24;}
            else if(item.Allocated==null){c.Label(12,y+4,"?  "+Word("Unknown stock"),Dim,12,w-24);y+=24;}
            c.End(y+4);
        }
        finally { ImGui.EndTooltip();ImGui.PopStyleVar(); }
    }
}
