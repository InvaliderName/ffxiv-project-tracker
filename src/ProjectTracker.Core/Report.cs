using System.Text;
namespace ProjectTracker.Core;

public static class Report
{
    // Allow-listed fields only. Do not copy user text, IDs, paths or exceptions.
    public static string Create(string version,InventorySession session, bool connected,
        IEnumerable<Project> projects, Observations values, int presetCount,bool loadWarning,bool goalWarning)
    {
        var sb=new StringBuilder();
        sb.AppendLine($"Project Tracker {version} · {DateTimeOffset.UtcNow:u}");
        sb.AppendLine($"Runtime {Environment.Version} · API 15 · Definition 2 · Envelope 2");
        sb.AppendLine($"Allagan Tools connected={connected} · {session.Status} · last success {session.Data?.Success:u}");
        sb.AppendLine($"Presets {presetCount} · load warning={loadWarning} · state provider warning={goalWarning}");
        if(session.Data is {} snapshot)
        {
            foreach(var group in snapshot.Places.GroupBy(x=>x.Source))
            {
                var rows=snapshot.Rows.Where(x=>x.Place.Source==group.Key).ToList();
                sb.AppendLine($"{group.Key} · {group.Count()} locations · {rows.Count} rows · NQ {rows.Sum(x=>x.Nq)} HQ {rows.Sum(x=>x.Hq)}");
            }
        }
        int index=0;
        foreach(var p in projects.Where(p=>p.Character==session.Character).OrderBy(p=>p.Id))
        {
            var b=Balance.Calculate(p,session.Data,session.Current);
            sb.AppendLine($"\nProject {++index} · {p.Status} · revision {p.Revision} · linked={!p.Standalone} · version {p.Definition.Version}");
            sb.AppendLine($"Instances {p.Selected.Count} · phases {p.Done.Count(x=>x.Closed)}/{p.Runs().Count()} · rules {p.Rules.Count} · groups {new Structure(p.Definition).Nodes.Where(x=>x.Group!=null).Select(x=>x.Group).Distinct().Count()}");
            if(p.Inventory.ManualStock)sb.AppendLine("Sources Manual");
            else sb.AppendLine($"Sources {string.Join(", ",p.Inventory.Sources)} · {b.Freshness}");
            foreach(var d in b.Total())
                sb.AppendLine($"Item {d.Key.Item} {d.Key.Quality} · need {d.Total} · done {d.Completed} · credit {d.Credited?.ToString()??"?"} · missing {d.Missing?.ToString()??"?"}");
            int phase=0;
            foreach(var r in p.Runs())
            {
                var state=p.State(r.Key);
                sb.AppendLine($"Phase {++phase} · closed={state.Closed} · steps {state.Steps.Count}/{r.Definition.Steps.Count}");
                foreach(var g in r.Definition.Goals)
                {
                    if(g.IsTask){sb.AppendLine($"  Task {p.TaskCount(r.Key,g.Id)}/{g.TaskLimit}");continue;}
                    var o=values.Get(p,g);
                    sb.AppendLine($"  {g.Target.Kind} {g.Target.Row} · threshold {g.Target.Minimum} · {o.Status} · {o.Compare(g.Target.Minimum)} · auto={p.AutomationSource(r.Key,g)!=null} · {p.Mode(r.Key,g.Id)}");
                }
            }
        }
        return sb.ToString();
    }
}
