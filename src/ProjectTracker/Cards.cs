using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private static void Card(string title,Action content)
    {
        ImGui.Separator();
        ImGui.TextColored(Violet,title);
        ImGui.Indent(Unit);
        try { content(); } finally { ImGui.Unindent(Unit); }
    }

    private static string Q(Quality q)=>Presentation.QualityName(q,german);
    private string GoalName(GoalTarget t)=>goals.Catalog(t.Kind).FirstOrDefault(x=>x.Id==t.Row).Name??L("Unknown goal","Unbekanntes Ziel");
    private string GoalInfo(GoalTarget t)=>GoalName(t)+(t.Minimum is {} value?" · Level "+value:"");
    private string Line(Material m)=>$"{ItemName(m.Item)} · {Q(m.Quality)} × {m.Quantity} {m.Acquisition} {m.Notes}";
    private IEnumerable<Node> Members(Preset d)=>new Structure(d).Nodes.Append(d).Concat(d.Phases.SelectMany(x=>x.Goals)).Concat(d.Roles);
    private string Summary(Node n)
    {
        var lines=new List<string>{n.Name,n.Description,n.Automatic?L("Automatic","Automatisch"):L("Manual","Manuell")};
        if(n is Step {Manual:true})lines.Add(L("Manual task","Manuelle Aufgabe"));
        if(n is Phase or Step) lines.AddRange(Structure.Lines(n).Select(Line));
        if(n is Requirement g)lines.Add(GoalInfo(g.Target));
        return string.Join(" · ",lines.Where(x=>!string.IsNullOrWhiteSpace(x)));
    }
    private string ValueText(object? value, Preset d) => value switch
    {
        null=>L("Absent","Nicht vorhanden"),
        bool flag=>flag?L("Yes","Ja"):L("No","Nein"),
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
            if(Guid.TryParse(part,out var id)) return versions.SelectMany(Members).FirstOrDefault(x=>x.Id==id)?.Name??L("Entry","Eintrag");
            if(part.StartsWith("MaterialKey"))
                foreach(var m in versions.SelectMany(x=>new Structure(x).Nodes).Where(n=>n is Phase or Step).SelectMany(Structure.Lines))
                    if(m.Key.ToString()==part)return ValueText(m.Key,versions[0]);
            return Word(part);
        }));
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
            if(c.Type==ChangeType.Description && !msg.Contains("Hinweise für") && a!=null && b!=null)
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
                yield return label+" · "+L("Completed steps","Erledigte Schritte")+" "+p.Done.Where(x=>x.Key.Phase==c.Id).Sum(x=>x.Steps.Count)+" → "+plan.Result.Done.Where(x=>x.Key.Phase==c.Id).Sum(x=>x.Steps.Count)+" · "+(plan.Result.Done.Any(x=>x.Key.Phase==c.Id&&x.Closed)?L("Closed","Abgeschlossen"):L("Open","Offen"));
            else if(msg.Contains("ergänzt:"))yield return "+ "+label;
            else if(msg.Contains("entfernt:")&&!msg.StartsWith("Bindung"))yield return "− "+label;
            else if(msg.Contains("Betroffener Fortschritt"))yield return label+" · "+(a is Requirement g?GoalInfo(g.Target):"—")+" → "+(b is Requirement h?GoalInfo(h.Target):"—")+L(" · Progress reopened"," · Fortschritt wird geöffnet");
            else yield return label+" · "+(msg.Contains("automation")?L("Automation or links changed","Automatik oder Verknüpfung geändert"):
                msg.Contains("Ausnahme")?L("Override removed","Ausnahme entfällt"):
                msg.Contains("Reihenfolge")?L("Order changed","Reihenfolge geändert"):
                msg.Contains("Aufgabe")?L("Task changed, progress reopened","Aufgabe geändert, Fortschritt geöffnet"):L("Assignment changed","Zuordnung geändert"));
        }
    }
}
