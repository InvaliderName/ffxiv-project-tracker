using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private static void Card(string title,Action content)
    {
        if(LabelWidth(title)+Unit<ImGui.GetContentRegionAvail().X) Lab.Band(title);
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text,Violet);
            try { ImGui.TextWrapped(title); } finally { ImGui.PopStyleColor(); }
        }
        ImGui.Indent(Unit);
        try { content(); } finally { ImGui.Unindent(Unit); }
    }

    private static string Q(Quality q)=>Presentation.QualityName(q,german);
    private readonly Dictionary<GoalKind,Dictionary<uint,string>> goalNames=[];
    private string GoalName(GoalTarget t)
    {
        if(!goalNames.TryGetValue(t.Kind,out var items)) goalNames[t.Kind]=items=goals.Catalog(t.Kind).ToDictionary(x=>x.Id,x=>x.Name);
        return items.GetValueOrDefault(t.Row,Word("Unknown goal"));
    }
    private string GoalInfo(GoalTarget t)=>t.Kind==GoalKind.CustomTask?Word("Task")+" × "+t.Minimum:GoalName(t)+(t.Minimum is {} value?" · "+Word("Level")+" " +value:"");
    private string Line(Material m)=>$"{ItemName(m.Item)} · {Q(m.Quality)} × {m.Quantity} · {Scope(m.Individual)} {m.Acquisition} {m.Notes}";
    private IEnumerable<Node> Members(Preset d)=>new Structure(d).Nodes.Append(d).Concat(d.Phases.SelectMany(x=>x.Goals)).Concat(d.Roles);
    private string Summary(Node n)
    {
        var lines=new List<string>{n.Name,n.Description,n.Automatic?Word("Automatic"):Word("Manual")};
        if(n is Step {Manual:true})lines.Add(Word("Manual task"));
        if(n is Phase or Step) lines.AddRange(Structure.Lines(n).Select(Line));
        if(n is Requirement g)lines.Add(GoalInfo(g.Target)+" · "+Scope(g.Individual));
        return string.Join(" · ",lines.Where(x=>!string.IsNullOrWhiteSpace(x)));
    }
    private string ValueText(object? value, Preset d) => value switch
    {
        null=>Word("Absent"),
        bool flag=>flag?Word("Yes"):Word("No"),
        Guid key=>Members(d).FirstOrDefault(x=>x.Id==key)?.Name ??
            string.Join(", ",Members(d).Where(x=>x.Group==key||x.Link==key).Select(x=>x.Name)),
        Node node=>Summary(node),
        Material m=>Line(m),
        MaterialKey mk=>ItemName(mk.Item)+" · "+Q(mk.Quality),
        GoalTarget t=>GoalInfo(t),
        Array a=>string.Join(" → ",a.Cast<object>().Select(x=>ValueText(x,d))),
        _=>value.ToString()??""
    };
    private string ConflictTitle(string path,params Preset[] versions)
    {
        return string.Join(" › ",path.Split('/').Select(part=>
        {
            if(Guid.TryParse(part,out var id)) return versions.SelectMany(Members).FirstOrDefault(x=>x.Id==id)?.Name??Word("Entry");
            if(part.StartsWith("MaterialKey"))
                foreach(var m in versions.SelectMany(x=>new Structure(x).Nodes).Where(n=>n is Phase or Step).SelectMany(Structure.Lines))
                    if(m.Key.ToString()==part)return ValueText(m.Key,versions[0]);
            return Word(part);
        }));
    }
    private IEnumerable<string> LocalChanges(Preset basis,Preset local)
    {
        var old=Members(basis).ToDictionary(n=>n.Id);
        foreach(var n in Members(local))
        {
            if(!old.Remove(n.Id,out var prior)) { yield return "+ "+PathFor(local,n); continue; }
            var before=Summary(prior);
            var after=Summary(n);
            if(before!=after) yield return before+" → "+after;
            if(n.Group!=prior.Group||n.Link!=prior.Link)
                yield return PathFor(local,n)+" · "+Word("Assignment changed");
        }
        foreach(var deleted in old.Values) yield return "− "+PathFor(basis,deleted);
    }

    private IEnumerable<string> Differences(Project p,Migration plan)
    {
        var d=plan.Result.Definition;
        foreach(var c in plan.Changes)
        {
            var a=Members(p.Definition).FirstOrDefault(n=>n.Id==c.Id);
            var b=Members(d).FirstOrDefault(n=>n.Id==c.Id);
            string label=b==null?a==null?p.Name:PathFor(p.Definition,a):PathFor(d,b);
            var msg=c.Message;
            if(a is Requirement {IsTask:true} before && b is Requirement {IsTask:true} after && before.TaskLimit>after.TaskLimit && c.Type==ChangeType.Structure)
                yield return $"{label} · {before.TaskLimit} → {after.TaskLimit} · "+Word("Lower target");
            else if(msg=="Scope" && a is Requirement previous && b is Requirement current)
                yield return label+" · "+Scope(previous.Individual)+" → "+Scope(current.Individual);
            else if(c.Type==ChangeType.Description && !msg.Contains("Hinweise für") && a!=null && b!=null)
                yield return $"{a.Name} {a.Description} → {b.Name} {b.Description}";
            else if(c.Type==ChangeType.Materials && a!=null && b!=null)
            {
                foreach(var key in Structure.Lines(a).Concat(Structure.Lines(b)).Select(x=>x.Key).Distinct())
                {
                    var x=Structure.Lines(a).Find(m=>m.Key==key);
                    var y=Structure.Lines(b).Find(m=>m.Key==key);
                    if(x!=y && msg.Contains($", {key.Item} ({key.Quality})"))yield return $"{label} · {ItemName(key.Item)} ({Q(key.Quality)}) · {x?.Quantity??0} → {y?.Quantity??0}";
                }
            }
            else if(msg.Contains("Hinweise für") && a!=null && b!=null)
                yield return label+" · "+Summary(a)+" → "+Summary(b);
            else if(msg.Contains("Step-Abschlüsse"))
                yield return label+" · "+Word("Completed steps")+" "+p.Done.Where(x=>x.Key.Phase==c.Id).Sum(x=>x.Steps.Count)+" → "+plan.Result.Done.Where(x=>x.Key.Phase==c.Id).Sum(x=>x.Steps.Count)+" · "+(plan.Result.Done.Any(x=>x.Key.Phase==c.Id&&x.Closed)?Word("Closed"):Word("Open"));
            else if(msg.Contains("ergänzt:"))yield return "+ "+label;
            else if(msg.Contains("entfernt:")&&!msg.StartsWith("Bindung"))yield return "− "+label;
            else if(msg.Contains("Betroffener Fortschritt"))yield return label+" · "+(a is Requirement g?GoalInfo(g.Target):"—")+" → "+(b is Requirement h?GoalInfo(h.Target):"—")+Word(" · Progress reopened");
            else yield return label+" · "+(msg.Contains("automation")?Word("Automation or links changed"):
                msg.Contains("Ausnahme")?Word("Override removed"):
                msg.Contains("Reihenfolge")?Word("Order changed"):
                msg.Contains("Aufgabe")?Word("Task changed, progress reopened"):Word("Assignment changed"));
        }
    }
}
