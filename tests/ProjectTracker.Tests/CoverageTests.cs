using ProjectTracker.Core;

internal static class CoverageTests
{
    public static void Run(string root, Action<bool,string> check)
    {
        var d = Structure.Empty("Coverage");
        var tree = new Structure(d);
        var i = d.Instances.Single();
        var j = tree.Duplicate(i);
        tree.Join(i, Guid.NewGuid());
        tree.Join(j, i.Group);
        var a = (Phase)tree.Add(i,"Same");
        var b = d.Phases.Single(x => x != a);
        var first = (Step)tree.Add(a,"First");
        var second = (Step)tree.Add(a,"Second");
        a.Materials.Add(new(42,200));
        first.Materials.Add(new(42,100));
        second.Materials.Add(new(42,100));
        b.Materials.Add(new(42,100));
        b.Materials.AddRange([new(99,5),new(99,4,Quality.HqOnly),new(99,2,Quality.NqOnly)]);
        var version = new PresetStore(root).Save(d).Saved!;
        var store = new ProjectStore(root,55);
        var p = store.Create(version.Id,"Trace");
        var key = new MaterialKey(42,Quality.Any);
        var phase = new PhaseKey(i.Id,a.Id);
        var other = new PhaseKey(j.Id,b.Id);
        var bag = new Location(55,Source.Bags);
        Balance Read(long n, bool current=true) => Balance.Calculate(p,
            new Snapshot(1,55,DateTimeOffset.UtcNow,[bag],
                n==0 ? [new(bag,99,3,5)] : [new(bag,42,n,0),new(bag,99,3,5)]),current);
        Demand Total(Balance x) => x.Total().Single(t => t.Key == key);
        Balance Unknown() => Balance.Calculate(p,null,false);
        void Reconcile(Balance balance,string label)
        {
            foreach (var t in balance.Total())
            {
                var origins = balance.Origins(p,t.Key).ToArray();
                check(origins.Sum(o=>o.Part.Quantity)==t.Total && origins.Sum(o=>o.Completed)==t.Completed &&
                    (t.Allocated.HasValue
                        ? origins.All(o=>o.Part.Credit.HasValue) && origins.Sum(o=>o.Part.Credit)==t.Allocated &&
                          origins.Sum(o=>o.Missing)==t.Shortfall
                        : origins.Any(o=>o.Missing==null) && t.Shortfall==null),label+" "+t.Key);
            }
        }
        check(Total(Unknown()) is {Total:300,Completed:0,Covered:null,Shortfall:null,CoveragePercent:null},"unobserved");
        check(Total(Read(0)) is {Covered:0,Shortfall:300,CoveragePercent:0},"zero");
        check(Total(Read(900)) is {Completed:0,Covered:300,Shortfall:0,CoveragePercent:100},"surplus not completion");
        p.SetProgress(phase,true,first.Id);
        var current = Read(14);
        var parts = current.Origins(p,key).ToArray();
        check(current.Freshness=="Current" && Total(current) is {Total:300,Completed:100,Remaining:200,
            Allocated:14,Covered:114,Shortfall:186,CoveragePercent:38},"Onyx");
        check(parts.Length==3 && parts[0].Part.Step==first.Id && parts[0].Part.Credit==0 &&
            parts[1].Part.Step==second.Id && parts[1].Part.Credit==14 && parts[1].Missing==86 &&
            parts[2].Phase==other && parts[2].Part.Step==Guid.Empty && parts[2].Missing==100,"actual origins");
        check(parts.Take(2).Select(o=>o.Part).SequenceEqual(current.Portions(p.Runs().First(),p.State(phase))),"progress parity");
        check(Read(14,false).Freshness=="Cached" && Total(Read(14,false))==Total(current),"cache parity");
        check(Total(Unknown()) is {Completed:100,Covered:null,Shortfall:null},"partial unknown");
        Reconcile(Unknown(),"unknown");
        Reconcile(current,"current");
        check(current.Total().Where(t=>t.Key.Item==99).Sum(t=>t.Allocated)==8 &&
            current.Total().Single(t=>t.Key.Item==99 && t.Key.Quality==Quality.Any).Shortfall==3,"quality priority");
        p.SetProgress(phase,true);
        p.SetProgress(other,true);
        check(Total(Unknown()) is {Completed:300,Allocated:0,Covered:300,CoveragePercent:100,Shortfall:0},"closed without stock");
        Reconcile(Unknown(),"closed");
        p.SetProgress(phase,false);
        check(Total(Unknown()).Completed==300,"reopened phase preserves steps");
        p.SetProgress(phase,false,first.Id);
        check(Total(Read(14)) is {Completed:200,Covered:214,Shortfall:86},"reopened step");
        p=store.Save(p);
        p=store.Edit(p,p.Draft(),p.Name,inventory:p.Inventory with {ManualStock=true});
        p=store.SetStock(p,42,new(10,4));
        check(Read(900).Freshness=="Manual" && Total(Read(900)).Allocated==14,"manual isolated");
        p=store.Reset(p);
        check(Total(Unknown()) is {Completed:0,Covered:14,Shortfall:286},"reset retains stock");
        Reconcile(Unknown(),"manual after reset");
    }
}
