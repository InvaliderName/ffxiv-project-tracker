using ProjectTracker.Core;

internal static class CoverageTests
{
    public static void Run(string root, Action<bool,string> check)
    {
        FiltersAndLabels(check);
        LargeTrace(check);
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
        check(Coverage.Trace(current,p,key).SequenceEqual(parts),"trace grouped by stable instance");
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

    private static void LargeTrace(Action<bool,string> check)
    {
        // Older shared phases enumerate by phase, while the tooltip groups by instance.
        var preset=new Preset { Name="Trace", Instances=Enumerable.Range(1,10)
            .Select(i=>new Instance{Name="Instance "+i}).ToList() };
        for(int i=1;i<=8;i++)
            preset.Phases.Add(new Phase { Name="Phase "+i, Materials=[new(42,8)],
                Steps=Enumerable.Range(1,7).Select(j=>new Step {Name="Step "+j,Materials=[new(42,1)]}).ToList() });
        var p=new Project {Character=55,Name="Large",Definition=preset,
            Selected=preset.Instances.Select(i=>i.Id).ToList(),Inventory=new(){ManualStock=true},
            Counts=new(){[42]=new(11,6)}};
        var runs=p.Runs().ToArray();
        p.SetProgress(runs[0].Key,true,runs[0].Definition.Steps[0].Id);
        var b=Balance.Calculate(p,null,false);
        var key=new MaterialKey(42,Quality.Any);
        var rows=Coverage.Trace(b,p,key);
        check(rows.Length==640 && rows.Count(x=>x.Part.Step==Guid.Empty)==80,"560 step and 80 free portions");
        check(rows.Chunk(64).Select((chunk,i)=>chunk.All(x=>x.Phase.Instance==p.Selected[i])).All(x=>x),
            "stable groups even with identical labels");
        check(rows.Sum(x=>x.Completed)==1 && rows.Sum(x=>x.Part.Credit)==17 &&
            rows.Sum(x=>x.Missing)==622 && b.Total().Single().Shortfall==622,"large trace agrees with allocation");
        check(runs.All(run=>rows.Where(x=>x.Phase==run.Key).Select(x=>x.Part)
            .SequenceEqual(b.Portions(run,p.State(run.Key)))),"regrouping retains all progress credits");
        check(rows.Where(x=>x.Phase==runs[1].Key).Sum(x=>x.Part.Credit)==8 &&
            rows.Where(x=>x.Phase==runs[10].Key).Sum(x=>x.Part.Credit)==0,"display grouping never reprioritizes inventory");
    }

    private static void FiltersAndLabels(Action<bool,string> check)
    {
        Demand Row(uint id,long total,long done,long? assigned) =>
            new(new(id,Quality.Any),total,done,assigned,assigned.HasValue?0:null);
        Demand[] examples=[Row(1,300,100,14),Row(2,90,30,40),Row(3,120,0,120),Row(4,60,60,null),
            Row(5,300,100,null),Row(6,10,0,null),Row(7,2,0,0)];
        string[] labels=["114 (100) / 300 · 38 %","70 (30) / 90 · 78 %","120 (0) / 120 · 100 %",
            "60 (60) / 60 · 100 %","? (100) / 300 · ? %","? (0) / 10 · ? %","0 (0) / 2 · 0 %"];
        for(int i=0;i<examples.Length;i++)
            check(Coverage.Caption(examples[i])==labels[i],"Lab caption "+i);
        var b=new Balance("Manual",examples.Select(d=>new Line(new(null,Guid.NewGuid()),d)).ToArray());
        var filter=new Filters();
        string Names(uint id) => id switch {1=>"Onyx",2=>"Cobalt Ingot",3=>"Silver Ingot",4=>"Darksteel Ingot",_=>"Other "+id};
        uint[] Result()=>filter.Apply(b,Names).Select(t=>t.Key.Item).ToArray();
        check(Result().Length==7,"all includes closed and unknown");
        filter.Numbers[2].Mode=2;
        check(Result().Order().SequenceEqual(new uint[]{1,2,7}),"missing positive excludes unknown and closed");
        filter.Name="* iNGot";
        filter.Numbers[3]=new(){Mode=3,Value=90};
        filter.Numbers[4]=new(){Mode=5,Value=69};
        filter.Numbers[5]=new(){Mode=3,Value=78};
        check(Result().Single()==2,"combined wildcard and rounded percent");
        filter.Numbers[5]=new(){Mode=4,Value=78};
        check(Result().Length==0,"percent strictly below");
        foreach(int n in new[]{4,5})
        {
            filter=new();
            filter.Numbers[n].Mode=1;
            check(Result().Single()==7,"unknown excluded from zero "+n);
        }
        filter=new();
        filter.Numbers[2].Mode=1;
        check(Result().Order().SequenceEqual(new uint[]{3,4}),"closed without provider has no shortfall");
        uint[][] expected=[[2,4,1,5,6,7,3],[5,6,3,4,7,2,1],[7,6,4,2,3,1,5],
            [5,6,7,4,2,1,3],[5,6,7,1,2,3,4]];
        int[] columns=[0,3,4,5,6];
        for(int i=0;i<columns.Length;i++)
        {
            filter=new(){Column=columns[i]};
            check(Result().SequenceEqual(expected[i]),"ascending "+columns[i]);
            filter.Descending=true;
            uint[][] reversed=[[3,7,6,5,1,4,2],[1,2,7,3,4,5,6],[1,5,3,2,4,6,7],
                [3,1,2,4,7,5,6],[3,4,2,1,7,5,6]];
            check(Result().SequenceEqual(reversed[i]),"descending "+columns[i]);
        }
    }
}
