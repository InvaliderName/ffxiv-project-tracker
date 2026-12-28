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
}
