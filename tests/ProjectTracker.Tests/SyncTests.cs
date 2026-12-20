using ProjectTracker.Core;

internal static class SyncTests
{
    public static void Run(string root, Action<bool,string> check)
    {
        var triple = Structure.Empty("Three");
        var tri = new Structure(triple);
        triple.Instances.Add(new Instance { Name="WAR" });
        triple.Instances.Add(new Instance { Name="DRG" });
        var left = (Phase)tri.Add(triple.Instances[1],"Z");
        var right = (Phase)tri.Add(triple.Instances[2],"Z");
        left.Materials.Add(new Material(100,120));
        right.Materials.Add(new Material(100,150));
        var all = Guid.NewGuid();
        foreach(var i in triple.Instances) tri.Join(i,all);
        var master = triple.Instances[0].Id;
        var choices = tri.Preview(master).Conflicts.Single().Options;
        check(choices.Length==2 && choices.All(x=>x.Id==left.Id || x.Id==right.Id),"only real fusion choices");
        var selected = tri.Preview(master,new Dictionary<Guid,Guid>{{choices[0].Id,right.Id}});
        check(selected.Conflicts.Count==0 && selected.Draft.Phases.Count==3 &&
            selected.Draft.Phases.All(x=>x.Materials.Single().Quantity==150),"stable conflict despite missing first phase");

        var d = Structure.Empty("Relics");
        var t = new Structure(d);
        var a = d.Instances[0];
        var b = new Instance { Name = "WAR" };
        d.Instances.Add(b);
        var group = Guid.NewGuid();
        t.Join(a, group);
        t.Join(b, group);
        t.EditText(a, "PLD", "Shield");
        check(b.Name == "WAR" && b.Description == "", "instance text stays local");
        var p = (Phase)t.Add(a, "Z");
        var q = d.Phases.Last();
        var s = (Step)t.Add(p, "W");
        var u = q.Steps.Single();
        var identity = (q.Id,q.Link,q.Group,u.Id,u.Link,u.Group);
        t.EditText(p, "Zodiac");
        t.EditText(p, description:"First");
        t.EditText(s, "Weapon + Materia", "Base");
        check(q.Name == "Zodiac" && q.Description == "First", "phase text follows group");
        check(u.Name == s.Name && u.Description == "Base", "step text follows group");
        check(identity == (q.Id,q.Link,q.Group,u.Id,u.Link,u.Group), "rename retains mapping");
        t.Join(u,null);
        t.EditText(u,"Other");
        t.Join(u,s.Group);
        check(s.Name != u.Name, "joining has no retroactive text edit");
        t.EditText(s,description:"Next");
        check(u.Name == "Other" && u.Description == "Next", "only edited field propagates");

        var key=new MaterialKey(100,Quality.Any);
        var shared=new Material(100,4);
        var local=shared with {Individual=true};
        t.MaterialChange(s,key,local);
        check(p.Materials.Single()==local && q.Materials.Count==0 && !u.Materials.Any(),"local auto-fill only own phase");
        t.MaterialChange(s,key,local with {Quantity=5});
        check(Validation.Errors(d).Count>0 && PhaseDistribution.Calculate(p).Items.Single().Excess==1,"local excess uses central validation");
        var hq=local with {Quality=Quality.HqOnly};
        t.MaterialChange(s,key,hq);
        check(PhaseDistribution.Calculate(p).Items.Single(x=>x.Key==key).Unassigned==4 && !q.Materials.Any(),"quality leaves old phase demand");
        t.MaterialChange(s,hq.Key,null);
        check(s.Materials.Count==0 && p.Materials.Count==2,"local deletion retains phase totals");
        t.MaterialChange(p,hq.Key,null);
        t.MaterialChange(p,key,null);
        t.MaterialChange(u,key,local with {Quantity=7});
        var create=t.PlanMaterial(s,key,shared);
        check(create.Changes.Single().Excluded && !s.Materials.Any(),"create asks before excluding peer");
        try { create.Apply(); check(false,"unconfirmed change"); } catch(InvalidOperationException) {}
        check(!s.Materials.Any(),"cancel has no writes");
        create.Apply(true);
        check(u.Materials.Single().Quantity==7 && q.Materials.Single().Individual,"local peer not overwritten");
        t.MaterialChange(s,key,shared with {Quantity=2});
        t.MaterialChange(s,key,null);
        check(u.Materials.Single().Quantity==7,"local peer survives shared edit and removal");
        t.MaterialChange(s,key,local);
        var reconnect=t.PlanMaterial(s,key,shared);
        check(reconnect.Changes.Single().Excluded,"material reconnect shows exceptions");
        reconnect.Apply(true);
        var replace=t.PlanMaterial(u,key,shared with {Quantity=3});
        check(replace.Changes.Single() is {Excluded:false,Before:Material {Quantity:4}} && s.Materials.Single()==shared,"preview different quantity before write");
        replace.Apply(true);
        check(s.Materials.Single()==u.Materials.Single() && !u.Materials.Single().Individual,"confirmed material reconnect");
        t.MaterialChange(s,key,local);
        t.MaterialChange(u,key,shared with {Quantity=2});
        check(s.Materials.Single()==local,"detached step keeps quantity");
        var goal=new Requirement{Name="Job",Target=new(GoalKind.JobLevel,1,50)};
        t.GoalChange(s,null,goal);
        var first=t.Goals(s).Single();
        var second=t.Goals(u).Single();
        check(first.Link==second.Link && first.Id!=second.Id,"shared goals preserve independent ids");
        t.GoalChange(u,second,second with {Individual=true});
        t.GoalChange(s,first,first with {Target=new(GoalKind.JobLevel,1,60)});
        check(t.Goals(u).Single().Target.Minimum==50,"detached goal protected");
        var back=t.PlanGoal(u,t.Goals(u).Single(),second);
        check(back.NeedsConfirmation && back.Changes.Single().Owner==s,"goal reconnect preview");
        back.Apply(true);
        check(t.Goals(s).Single().Id==first.Id && t.Goals(s).Single().Target.Minimum==50,"reconnect keeps goal id");
        t.GoalChange(s,t.Goals(s).Single(),null);
        check(!p.Goals.Any() && !q.Goals.Any(),"shared goal deletion");
        var mount=new Requirement{Name="Mount",Target=new(GoalKind.Mount,1),Individual=true};
        t.GoalChange(p,null,mount);
        check(p.Goals.Single().Individual && !q.Goals.Any(),"phase goal local");
        t.GoalChange(p,p.Goals.Single(),null);
        t.GoalChange(s,null,mount);
        t.EditText(s,"Updated");
        check(t.Goals(s).Single().Individual && !q.Goals.Any(),"local mount survives rename");
        var instanceCopy=t.Duplicate(a);
        check(t.Children(instanceCopy).Cast<Phase>().Single().Goals.Single().Individual,"explicit duplicate retains local data");
        t.DeleteInstance(instanceCopy);
        var plan=t.Preview(s.Id);
        var conflict=plan.Conflicts.Single();
        var resolved=t.Preview(s.Id,new Dictionary<Guid,Guid>{{conflict.Options[0].Id,u.Id}});
        var merged=resolved.Draft.Phases.First();
        check(merged.Steps.Single().Materials.Single()==local && merged.Goals.Single().Individual,"fusion preserves local rows");
        check(!resolved.Draft.Phases.Last().Goals.Any(),"fusion does not copy local goals");
        var presets=new PresetStore(root);
        var projects=new ProjectStore(root,1);
        var saved=presets.Save(d).Saved!;
        var project=projects.Create(saved.Id,"Jobs");
        var pk=new PhaseKey(a.Id,p.Id);
        project.SetProgress(pk,true,s.Id,confirmed:true);
        project=projects.Save(project);
        var draft=project.Draft();
        var step=draft.Phases.First().Steps.Single();
        new Structure(draft).EditText(step,"New name");
        project=projects.Edit(project,draft,"Jobs");
        check(project.State(pk).Steps.Contains(s.Id) && !project.State(new(b.Id,q.Id)).Steps.Any(),"individual progress after rename");
        check(projects.Duplicate(project).Definition.Phases.First().Goals.Single().Individual,"project duplication preserves scope");
        var v2=presets.Load(saved.Id);
        v2.Phases.Last().Description="Remote";
        v2=presets.Save(v2).Saved!;
        project=projects.Upgrade(project,v2.Version);
        check(project.Definition.Phases.First().Steps.Single().Materials.Single()==local && project.Definition.Phases.Last().Description=="Remote","preset sync preserves independent content");
        check(projects.Reset(project).Definition.Phases.First().Goals.Single().Individual,"reset keeps local definition");
        var duplicate=project.Definition.Duplicate("New");
        check(Structure.Equivalent(project.Definition,presets.Save(duplicate).Saved!), "save as preset retains scopes");
        check(Directory.GetFiles(root,"*.bak",SearchOption.AllDirectories).Length>0,"edit backups exist");

        Compatibility(root,check);
        LargeProject(root,check);
    }

    private static void Compatibility(string root,Action<bool,string> check)
    {
        var d=Structure.Empty("Old");
        var t=new Structure(d);
        var p=(Phase)t.Add(d.Instances.Single(),"Phase");
        var s=(Step)t.Add(p,"Step");
        var m=new Material(70,1);
        t.MaterialChange(s,m.Key,m);
        t.GoalChange(s,null,new Requirement{Name="Unlock",Target=new(GoalKind.Mount,2)});
        var library=new PresetStore(root);
        var store=new ProjectStore(root,2);
        var v1=library.Save(d).Saved!;
        var before=store.Start(v1,"Upgrade",v1);
        var file=Path.Combine(root,"projects","2",before.Id.ToString("N")+".json");
        var bytes=File.ReadAllBytes(file);
        check(!System.Text.Encoding.UTF8.GetString(bytes).Contains("Individual"),"pre-3.2 format has no scope field");
        var project=store.Load(before.Id);
        var edit=project.Draft();
        var ph=edit.Phases.Single();
        var st=ph.Steps.Single();
        check(!ph.Goals.Single().Individual && !st.Materials.Single().Individual && bytes.SequenceEqual(File.ReadAllBytes(file)),"old records default shared without writes");
        project.SetProgress(new(d.Instances[0].Id,p.Id),true,s.Id,confirmed:true);
        project=store.Save(project);
        bytes=File.ReadAllBytes(file);
        var own=new Structure(edit);
        own.MaterialChange(st,m.Key,m with {Individual=true});
        own.GoalChange(st,ph.Goals.Single(),ph.Goals.Single() with {Individual=true});
        project=store.Edit(project,edit,"Local");
        check(Directory.GetFiles(Path.GetDirectoryName(file)!,"*.edit.*.bak").Any(x=>File.ReadAllBytes(x).SequenceEqual(bytes)),"exact backup before first local opt-out");
        check(project.Done.Single().Steps.Contains(s.Id),"scope alone preserves completion");
        var remote=v1.Phases.Single();
        remote.Materials[0]=m with {Quantity=5};
        remote.Steps[0].Materials[0]=m with {Quantity=5};
        remote.Goals[0]=remote.Goals[0] with {Name="Changed"};
        var v2=library.Save(v1).Saved!;
        var preview=store.Preview(project,v2.Version);
        check(preview.Conflicts.Count>=2 && store.Load(project.Id).Definition.Version==1,"three-way scope and content conflicts do not write");
        var decisions=preview.Conflicts.ToDictionary(x=>x.Path,_=>Choice.Local);
        var kept=store.Upgrade(project,v2.Version,choices:decisions);
        check(kept.Definition.Phases.Single().Goals.Single().Individual &&
            kept.Definition.Phases.Single().Steps.Single().Materials.Single()==(m with {Individual=true}),"local decision retains opt-outs");
        check(library.Load(v2.Id,1).Phases.Single().Id==p.Id,"prior preset version still readable");
    }

    private static void LargeProject(string root,Action<bool,string> check)
    {
        var d=MatrixTests.Large();
        var tree=new Structure(d);
        var phases=d.Phases.Where(p=>p.Name=="Zodiac").ToArray();
        var common=new Material(27725,100);
        tree.MaterialChange(phases[0].Steps[0],common.Key,common);
        for(int i=0;i<10;i++)
        {
            var step=phases[i].Steps[0];
            var weapon=new Material((uint)(9000+i),1){Individual=true};
            var materia=new Material((uint)(8000+i%3),i+1,Quality.NqOnly){Individual=true};
            tree.MaterialChange(step,weapon.Key,weapon);
            tree.MaterialChange(step,materia.Key,materia);
            tree.GoalChange(step,null,new Requirement{Name="Job",Target=new(GoalKind.JobLevel,(uint)i+1,50),Individual=true});
        }
        check(Validation.Errors(d).Count==0 && phases.All(p=>p.Materials.Count==3 && p.Steps[0].Materials.Count==3),"large fixture has exact job requirements");
        var project=new ProjectStore(root,3).Start(d,"Large");
        var balance=Balance.Calculate(project,null,false);
        check(balance.Total().Single(x=>x.Key==common.Key).Total==1000 && balance.Total().Sum(x=>x.Total)==1065,"large project totals count each job once");
        var merged=tree.Preview(d.Instances[0].Id);
        check(merged.Conflicts.Count==0 && Structure.Equivalent(merged.Draft,d),"ten-way fusion skips local differences");
        var first=phases[0].Steps[0];
        var goal=new Requirement{Name="Job",Target=new(GoalKind.JobLevel,2,60)};
        var plan=tree.PlanGoal(first,null,goal);
        check(plan.Changes.Count==1 && plan.Changes[0].Excluded,"individual job goal blocks different threshold");
        plan.Apply(true);
        check(phases[1].Goals.Count==1 && phases[1].Goals[0].Target.Minimum==50 && phases[2].Goals.Count==2,"confirmed group edit skips local job");
        var groups=new MatrixModel();
        var rows=groups.Rows<Step>(d,false);
        groups.Delete(tree,rows,first.Group!.Value);
        check(phases.All(p=>p.Steps[0].Group==null && p.Steps[0].Materials.Count==3),"unlink whole group leaves materials");
        var terms=new[]{"Individual","Shared","Review group changes","Keep unchanged","Structure order","Synchronization group","Optional information"};
        check(terms.All(x=>Words.Get(x,true)!=Words.Get(x,false)),"localized scope and matrix actions");
    }
}
