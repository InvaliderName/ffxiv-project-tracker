using ProjectTracker.Core;

internal static class FunctionTests
{
    static Requirement Task(string name,int limit=1)=>new(){Name=name,Description="Note",Target=new(GoalKind.CustomTask,0,limit)};
    static bool Throws<T>(Action action) where T:Exception
    {
        try {action();return false;}catch(T){return true;}
    }

    public static void Run(string root,Action<bool,string> check)
    {
        Inventory(Path.Combine(root,"inventory"),check);
        Combined(Path.Combine(root,"combined"),check);
        var templates=new PresetStore(root);
        var store=new ProjectStore(root,55);
        var d=Structure.Empty("Example");
        var tree=new Structure(d);
        var i=d.Instances.Single();
        var j=tree.Duplicate(i);
        tree.Join(i,Guid.NewGuid());tree.Join(j,i.Group);
        var a=(Phase)tree.Add(i,"Phase");
        var b=d.Phases.Single(x=>x!=a);
        var step=(Step)tree.Add(a,"Run");
        var other=b.Steps.Single();
        d.Automatic=true;
        tree.GoalChange(a,null,Task("Talk"));
        tree.GoalChange(step,null,Task("Repeat",7));
        tree.GoalChange(step,null,Task("Repeat",7));
        var target=tree.Goals(step)[0];
        var peer=tree.Goals(other)[0];
        check(target.Link==peer.Link && target.Id!=peer.Id && tree.Goals(other).Count==2,"shared task identities independent of text");
        tree.MoveTask(step,target,1);
        check(tree.Goals(step)[1]==target && tree.Goals(other)[1]==peer,"move mapped task");
        tree.GoalChange(step,target,target with {Name="Runs"});
        check(tree.Goals(other)[1].Name=="Runs" && tree.Goals(other)[1].Id==peer.Id,"rename by stable link");
        tree.GoalChange(other,peer,peer with {Individual=true,Name="Local"});
        tree.GoalChange(step,target,null);
        check(tree.Goals(other)[1].Name=="Local" && tree.Goals(step).Count==1,"delete respects local exception");
        tree.GoalChange(step,null,Task("Local") with {Individual=true});
        check(tree.Goals(other).Count==2 && tree.Goals(step)[1].Individual,"create local task");
        tree.GoalChange(step,tree.Goals(step)[1],null);
        var count=tree.Goals(step).Single();
        var binary=tree.Goals(a).Single();
        var key=new PhaseKey(i.Id,a.Id);
        var second=new PhaseKey(j.Id,b.Id);
        foreach(int limit in new[]{0,-1})
        {
            tree.GoalChange(a,null,Task("bad",limit));
            check(Validation.Errors(d).Count>0,"invalid target "+limit);
            tree.GoalChange(a,tree.Goals(a).Last(),null);
        }
        var copy=tree.Duplicate(i);
        check(tree.Goals(tree.Children(tree.Children(copy).Single()).Single()).Single().Id!=count.Id,"duplicate structure fresh task");
        var v=templates.Save(d).Saved!;
        var p=store.Create(v.Id,"Test");
        var obs=new Observations(55);
        check(p.Resolve(count)==null && !p.Evaluate(obs) && p.TaskCount(key,count.Id)==0,"automatic never fills manual task");
        check(Balance.Calculate(p,null,false).Lines.Length==0,"no task materials");
        check(Throws<ArgumentOutOfRangeException>(()=>p.SetTask(key,count.Id,-1)) &&
              Throws<ArgumentOutOfRangeException>(()=>p.SetTask(key,count.Id,8)),"progress bounds");
        p.SetTask(key,count.Id,3);
        p.SetTask(key,count.Id,p.TaskCount(key,count.Id)+1);
        check(p.TaskCount(key,count.Id)==4,"increment");
        p.SetTask(key,count.Id,p.TaskCount(key,count.Id)-1);
        p=store.Load(store.Save(p).Id);
        check(p.TaskCount(key,count.Id)==3 && p.TaskCount(second,tree.Goals(other)[0].Id)==0,"reload independent counters");
        check(p.NeedsConfirmation(key,step.Id,obs) && !p.Evaluate(obs),"partial blocks automatic completion");
        p.SetProgress(key,true,step.Id,obs,true);
        check(p.TaskCount(key,count.Id)==7 && !p.State(key).Closed && !p.Evaluate(obs),"step fills only its tasks");
        p.SetTask(key,binary.Id,1);
        check(p.Evaluate(obs) && p.State(key).Closed,"binary completes parent");
        p.SetTask(key,binary.Id,0);
        check(!p.State(key).Closed && p.State(key).Steps.Contains(step.Id),"reopen phase task");
        p.SetProgress(key,true,confirmed:true);
        check(p.TaskCount(key,binary.Id)==1,"parent fills task");
        p.SetTask(key,count.Id,5);
        check(!p.State(key).Closed && !p.State(key).Steps.Contains(step.Id),"correction reopens parents");
        p=store.Save(p);
        var local=p.Draft();
        local.Phases.Single(x=>x.Id==a.Id).Goals.Single(x=>x.Id==count.Id).Description="personal";
        p=store.Edit(p,local,p.Name);
        var edited=new Structure(v);
        var s=v.Phases.Single(x=>x.Id==a.Id).Steps.Single();
        var g=edited.Goals(s).Single();
        edited.GoalChange(s,g,g with {Target=new(GoalKind.CustomTask,0,4)});
        v=templates.Save(v).Saved!;
        p=store.Upgrade(p,v.Version);
        check(p.TaskCount(key,count.Id)==4 && p.Definition.Phases.Single(x=>x.Id==a.Id).Goals.Single(x=>x.Id==count.Id).Description=="personal","three-way merge clips progress and keeps local text");
        p.SetProgress(key,true,confirmed:true);
        p=store.Save(p);
        var larger=p.Draft();
        var phase=larger.Phases.Single(x=>x.Id==a.Id);
        int index=phase.Goals.FindIndex(x=>x.Id==count.Id);
        phase.Goals[index]=phase.Goals[index] with {Target=new(GoalKind.CustomTask,0,9)};
        p=store.Edit(p,larger,p.Name);
        check(!p.State(key).Closed && p.TaskCount(key,count.Id)==4,"higher target keeps count but reopens");
        check(store.Duplicate(p).Done.Count==0 && store.Reset(p).Done.Count==0,"duplicate and reset clear counts");
        p=store.ChangeStatus(store.Load(p.Id),ProjectStatus.Inactive);
        p.SetTask(key,count.Id,9);
        check(!p.Evaluate(obs) && store.Save(p).TaskCount(key,count.Id)==9,"inactive manual only");
        p=store.ChangeStatus(store.Load(p.Id),ProjectStatus.Archived);
        check(Throws<InvalidOperationException>(()=>p.SetTask(key,count.Id,0)),"archived task is read-only");
        var legacy=Structure.Empty("Legacy");
        var ph=(Phase)new Structure(legacy).Add(legacy.Instances[0],"Phase");
        ph.Steps.Add(new(){Name="Keep",Manual=true,Description="Original"});
        ph.Steps.Add(new(){Name="Open",Manual=true});
        var old=store.Start(legacy,"Legacy");
        var run=old.Runs().Single();
        old.SetProgress(run.Key,true,ph.Steps[0].Id);
        var loaded=store.Load(store.Save(old).Id);
        check(loaded.State(run.Key).Steps.SetEquals([ph.Steps[0].Id]) && loaded.Runs().Single().Definition.Steps.All(x=>x.Manual) &&
            loaded.Definition.Phases[0].Steps[0].Description=="Original" && !loaded.State(run.Key).Closed,"legacy gate and both states survive");
    }

    private static void Inventory(string root,Action<bool,string> check)
    {
        var templates=new PresetStore(root);
        var store=new ProjectStore(root,55);
        var d=Structure.Empty("Inventory");
        var tree=new Structure(d);
        var a=(Phase)tree.Add(d.Instances[0],"First");
        var step=(Step)tree.Add(a,"Batch");
        a.Materials.Add(new(42,60));
        step.Materials.Add(new(42,25));
        var second=new Instance{Name="Second"};
        d.Instances.Add(second);
        var b=(Phase)tree.Add(second,"Second");
        b.Materials.Add(new(42,30));
        b.Materials.AddRange([new(99,5),new(99,4,Quality.HqOnly),new(99,2,Quality.NqOnly)]);
        var version=templates.Save(d).Saved!;
        var p=store.Create(version.Id,"Inventory check");
        var place=new Location(55,Source.Bags);
        var snapshot=new Snapshot(1,55,DateTimeOffset.UtcNow,[place],[new(place,42,12,3)]);
        var cacheBytes=System.Text.Json.JsonSerializer.Serialize(snapshot);
        var key=p.Runs().First().Key;
        Balance Calc(Snapshot? snap=null,bool current=false)=>Balance.Calculate(p,snap,current);
        Demand Iron()=>Calc().Total().Single(x=>x.Key.Item==42);
        void Mode(bool manual)=>p=store.Edit(p,p.Draft(),p.Name,inventory:p.Inventory with {ManualStock=manual});
        check(!p.Inventory.ManualStock && p.Counts==null && Iron().Missing==null,"automatic without provider remains unknown");
        check(Throws<InvalidOperationException>(()=>store.SetStock(p,42,new(1,0))),"automatic rejects manual writes");
        check(EditWorkspace.NeedsDecision(DraftStamp.Capture(p.Name,d,p.Inventory),DraftStamp.Capture(p.Name,d,p.Inventory with {ManualStock=true})),"mode included in draft guard");
        Mode(true);
        check(Calc(snapshot,true).Freshness=="Manual" && Calc(snapshot,true).Total().All(x=>x.Credited==null),"unknown manual ignores active provider");
        p=store.SetStock(p,42,new(0,0));
        check(Iron() is {Credited:0,Missing:90} && Calc().Total().Where(x=>x.Key.Item==99).All(x=>x.Missing==null),"confirmed zero is per item");
        p=store.SetStock(p,42,new(35,5));
        check(Iron() is {Total:90,Credited:40,Missing:50} && Calc(snapshot,true).Total().Single(x=>x.Key.Item==42).Credited==40,"60 plus 30 shares forty without mixing");
        check(Calc().Portions(p.Runs().First(),p.State(key)).Sum(x=>x.Credit)==40 && Calc().ByInstance(b.Target).First().Credited==0,"phase and step shares not counted twice");
        p=store.SetStock(p,99,new(3,5));
        var quality=Calc().Total().Where(x=>x.Key.Item==99).ToDictionary(x=>x.Key.Quality);
        check(quality[Quality.HqOnly].Credited==4 && quality[Quality.NqOnly].Credited==2 &&
              quality[Quality.Any] is {Nq:1,Hq:1,Missing:3},"quality priority in manual pool");
        check(Throws<ArgumentOutOfRangeException>(()=>store.SetStock(p,42,new(-1,0))),"negative input rejected");
        p=store.SetStock(p,42,new(95,0));
        check(!p.Evaluate(new(55)) && p.Done.Count==0 && Iron().Missing==0 && Calc().Amount(Iron())==95,"full coverage is not completion");
        p.SetProgress(key,true,step.Id);
        p=store.Save(p);
        check(Iron().Remaining==65 && p.Counts![42].Nq==95,"manual closure never debits stock");
        Mode(false);
        check(Calc(snapshot).Freshness=="Cached" && Calc(snapshot,true).Freshness=="Current" &&
            Calc(snapshot).Total().Single(x=>x.Key.Item==42).Credited==15 && Iron().Missing==null,"switch back uses automatic only");
        check(p.State(key).Steps.Contains(step.Id) && System.Text.Json.JsonSerializer.Serialize(snapshot)==cacheBytes,"mode switch preserves completion and cache");
        Mode(true);
        p=new ProjectStore(root,55).Load(p.Id);
        check(p.Inventory.ManualStock && p.Counts![42].Nq==95 && Iron().Completed==25,"manual mode survives reload");
        var clone=store.Duplicate(p);
        check(clone.Counts![42].Nq==95 && clone.Done.Count==0 && !ReferenceEquals(clone.Counts,p.Counts),"copy takes independent snapshot");
        store.SetStock(clone,42,new(0,1));
        check(store.Load(p.Id).Counts![42].Nq==95,"editing copy leaves original intact");
        var exported=templates.Save(p.Definition.Duplicate("Copy")).Saved!;
        check(store.Create(exported.Id,"New from preset").Counts==null,"preset carries no quantities");
        version.Description="Revision";
        version=templates.Save(version).Saved!;
        p=store.Upgrade(p,version.Version);
        check(p.Inventory.ManualStock && p.Counts![99].Hq==5 && Iron().Completed==25,"upgrade retains stock and compatible progress");
        p=store.Reset(p);
        check(p.Done.Count==0 && p.Counts![42].Nq==95 && Iron().Remaining==90,"reset preserves stock");
        p=store.SetStock(p,42,null);
        check(Iron().Missing==null && p.Counts![99].Hq==5,"forget just one item");
        p=store.ChangeStatus(p,ProjectStatus.Archived);
        check(Throws<InvalidOperationException>(()=>store.SetStock(p,99,null)) && store.Load(p.Id).Counts![99].Hq==5,"archived is read-only");
    }

    private static void Combined(string root,Action<bool,string> check)
    {
        var templates=new PresetStore(root);
        var store=new ProjectStore(root,55);
        var d=Structure.Empty("Mixed");
        d.Automatic=true;
        var tree=new Structure(d);
        var phase=(Phase)tree.Add(d.Instances.Single(),"Phase");
        var step=(Step)tree.Add(phase,"Deliver");
        tree.MaterialChange(step,new MaterialKey(42,Quality.Any),new Material(42,60));
        tree.GoalChange(step,null,Task("Repeat",7));
        tree.GoalChange(phase,null,Task("Talk"));
        var run=tree.Goals(step).Single();
        var talk=tree.Goals(phase).Single();
        var version=templates.Save(d).Saved!;
        var p=store.Create(version.Id,"Working");
        var key=p.Runs().Single().Key;
        p=store.Edit(p,p.Draft(),p.Name,inventory:p.Inventory with {ManualStock=true});
        p=store.SetStock(p,42,new(60,0));
        p.SetTask(key,run.Id,3);
        p.SetTask(key,talk.Id,1);
        p=store.Save(p);
        var obs=new Observations(55);
        check(!p.Evaluate(obs) && p.TaskCount(key,run.Id)==3 && Balance.Calculate(p,null,false).Total().Single().Missing==0,"full stock never advances mixed task");
        check(Throws<InvalidOperationException>(()=>p.SetProgress(key,true)) && p.TaskCount(key,run.Id)==3,"open tasks require confirmation");
        p.SetTask(key,run.Id,7);
        check(!p.Evaluate(obs) && !p.State(key).Steps.Contains(step.Id),"material step stays manual with complete tasks");
        p.SetProgress(key,true,step.Id);
        check(p.Evaluate(obs) && p.State(key).Closed && p.Counts![42].Nq==60,"completed mixed project keeps stock");
        p=store.Save(p);
        var draft=p.Draft();
        var local=draft.Phases[0];
        local.Goals[0]=local.Goals[0] with {Target=new(GoalKind.CustomTask,0,6)};
        p=store.Edit(p,draft,p.Name);
        check(p.State(key).Closed && p.TaskCount(key,run.Id)==6,"smaller target keeps compatible closure");
        version.Phases[0].Goals[0]=version.Phases[0].Goals[0] with {Target=new(GoalKind.CustomTask,0,10)};
        version=templates.Save(version).Saved!;
        var plan=store.Preview(p,version.Version);
        check(plan.Conflicts.Count==1 && store.Load(p.Id).TaskCount(key,run.Id)==6,"three-way target conflict is not silently applied");
        p=store.Upgrade(p,version.Version,choices:new Dictionary<string,Choice>{{plan.Conflicts.Single().Path,Choice.Incoming}});
        check(!p.State(key).Closed && p.TaskCount(key,run.Id)==6 && p.Counts![42].Nq==60 && p.TaskCount(key,talk.Id)==1,"chosen larger target preserves compatible counters and stock");
        p.SetProgress(key,true,confirmed:true);
        p=store.Save(p);
        p.SetTask(key,run.Id,0);
        check(!p.State(key).Closed && !p.State(key).Steps.Contains(step.Id) && p.TaskCount(key,talk.Id)==1,"zero reopens only affected ancestors");
        p=store.Reset(store.Save(p));
        check(p.Counts![42].Nq==60 && p.Inventory.ManualStock && p.TaskCount(key,talk.Id)==0 && !p.Evaluate(obs),"combined reset and automatic evaluation");
        check(new[]{"Task","Target count","Manual inventory","Stock source","Forget stock","Finish tasks"}.All(x=>Words.Get(x,false)!=Words.Get(x,true)),"localized task and inventory controls");
    }
}
