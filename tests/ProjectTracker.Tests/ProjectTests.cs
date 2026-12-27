using ProjectTracker.Core;

internal static class ProjectTests
{
    private static Snapshot Stock(long nq, long hq, params Stock[] extra)
    {
        Location bags = new(1, Source.Bags);
        return new(1, 1, DateTimeOffset.UtcNow, [bags, ..extra.Select(x => x.Place)],
            [new(bags, 42, nq, hq), ..extra]);
    }

    public static void Run(string root, Action<bool, string> check)
    {
        void Throws<T>(Action action, string label) where T : Exception
        {
            try { action(); }
            catch (T) { check(true, label); return; }
            throw new Exception("Expected error: " + label);
        }

        {
            var definition=Structure.Empty("Board");
            var job=definition.Instances.Single();
            var step=new Step{Name="Part",Materials=[new(42,100)]};
            var stage=new Phase{Name="Supply",Target=job.Id,Materials=[new(42,120)],Steps=[step]};
            definition.Phases.Add(stage);
            var sampleProject=new Project{Character=1,Name="Sample",Selected=[job.Id],Definition=definition};
            var run=sampleProject.Runs().Single();
            var progress=sampleProject.State(run.Key);
            var balance=Balance.Calculate(sampleProject,Stock(60,0),true);
            var parts=balance.Portions(run,progress).ToArray();
            check(parts.Length==2 && parts[0].Step==Guid.Empty && parts[0].Quantity==20 && parts[1].Step==step.Id && parts[1].Quantity==100,"free phase share precedes step");
            check(parts[0].Credit==20 && parts[1].Credit==40 && balance.Total().Single().Total==120,"board and stock count credit once");
            check(!progress.Closed && parts.All(x=>!x.Completed),"stock does not close consumption");
            check(Balance.Calculate(sampleProject,null,false).Portions(run,progress).All(x=>x.Credit==null),"unknown credit survives projection");
            stage.Materials[0]=new(42,100);
            check(Balance.Calculate(sampleProject,Stock(100,0),true).Portions(run,progress).Single().Step==step.Id,"no duplicate fully assigned phase line");
        }

        var presets = new PresetStore(root, id => id is 42 or 43);
        var projects = new ProjectStore(root, 1);
        var phase = new Phase { Name = "Phase A" };
        var blank = new Phase { Name = "Leer" };
        var todo = new Step { Name = "Prüfen" };
        var manual = new Phase { Name = "Aufgabe", Steps = [todo] };
        var draft = new Preset { Name = "Test & Übung", Phases = [phase, blank, manual] };
        check(Validation.Errors(draft).Count == 0, "empty phase, no steps and itemless task");
        var first = new Step { Name = "Eins" };
        var second = new Step { Name = "Zwei" };
        var third = new Step { Name = "Drei" };
        phase.Steps.AddRange([first, second, third]);
        phase.Assign(first.Id, new(42, 30));
        check(phase.Materials.Single().Quantity == 30, "first assignment inserts phase requirement");
        phase.Assign(second.Id, new(42, 30));
        check(phase.Materials.Single().Quantity == 30, "new step cannot increase phase total");
        PhaseDistribution Analyze() => PhaseDistribution.Calculate(phase);
        check(Analyze().Status == Allocation.Overallocated && Analyze().Items.Single().Excess == 30, "excess");
        phase.Materials[0] = new(42, 90);
        check(Analyze().Status == Allocation.PartiallyAllocated && Analyze().Items.Single().Unassigned == 30, "partial");
        phase.Assign(third.Id, new(42, 30));
        check(Analyze().Status == Allocation.FullyAllocated && Analyze().Items.Single().Steps.Length == 3, "full allocation");
        phase.Materials.Add(new(43, 2));
        check(Analyze().Status == Allocation.PartiallyAllocated && Analyze().Items[1].Status == Allocation.Unallocated, "mixed allocation");
        phase.Materials.RemoveAt(1);
        var one = presets.Save(draft).Saved!;
        check(one.Version == 1 && presets.Load(one.Id).Name == draft.Name, "preset roundtrip");
        var edit = presets.Load(one.Id);
        edit.Phases[0].Materials[0] = new(42, 10);
        edit.Phases[1].Materials.Add(new(999, -5, (Quality)77));
        edit.Phases[1].Target = Guid.NewGuid();
        edit.Phases.Add(new Phase { Name = "", Id = phase.Id });
        var failed = presets.Save(edit);
        check(failed.Saved == null && failed.Errors.Count >= 7 && failed.Errors.Any(x => x.Contains("80")), "all validation errors returned");
        check(edit.Phases.Count == 4 && edit.Phases[0].Materials[0].Quantity == 10, "invalid draft retained");
        check(presets.Load(one.Id).Phases[0].Materials.Single().Quantity == 90, "invalid save leaves prior version intact");
        edit.Phases.RemoveAt(3);
        edit.Phases[1].Target = null;
        edit.Phases[1].Materials.Clear();
        edit.Phases[0].Materials[0] = new(42, 90);
        var two = presets.Save(edit).Saved!;
        check(two.Version == 2 && presets.Load(one.Id, 1).Version == 1, "corrected draft, version history");
        check(presets.Save(edit).Saved == null, "stale draft rejected");
        var copy = two.Duplicate("Teil");
        check(copy.Id != two.Id && copy.Phases[0].Steps[0].Id != first.Id, "duplicate has independent identity");
        copy.Phases[0].Steps.RemoveAt(2);
        check(copy.Phases[0].Materials.Single().Quantity == 90, "remove step keeps original need");
        var partial = presets.Save(copy).Saved!;
        var part = projects.Create(partial.Id, "Teil");
        var pk = part.Runs().First().Key;
        foreach (var s in partial.Phases[0].Steps) part.SetProgress(pk, true, s.Id);
        check(!part.State(pk).Closed && Balance.Calculate(part, null, false).Total().Single().Remaining == 30, "unassigned amount remains");
        part.SetProgress(pk, true);
        check(Balance.Calculate(part, null, false).Total().Single().Remaining == 0, "manual closure clears residual");
        part.SetProgress(pk, false);
        check(Balance.Calculate(part, null, false).Total().Single().Remaining == 30, "reopen restores only residual");
        copy.Phases[0].Steps[0].Materials[0] = new(42, 1, Quality.HqOnly);
        check(Validation.Errors(copy).Count > 0, "step cannot borrow another quality");

        var project = projects.Create(two.Id, "Projekt");
        var key = project.Runs().First().Key;
        check(project.Status == ProjectStatus.Active && part.Status == ProjectStatus.Active, "concurrent active projects");
        project.SetProgress(key, true, first.Id);
        var snap = Stock(45, 0);
        Balance Calc(Snapshot? inventory = null, bool current = true) => Balance.Calculate(project, inventory, current);
        var need = Calc(snap).ByPhase(key).Single();
        check(need is { Total:90, Completed:30, Remaining:60, Credited:45, Missing:15 }, "90 - 30 - 45 = 15");
        check(Calc().Total().Single() is { Remaining:60, Credited:null, Missing:null }, "unknown stock");
        check(Calc(snap with { Character = 2 }).Total().Single().Missing == null, "wrong character stock ignored");
        check(Calc(snap).Freshness == "Current" && Calc(snap, false).Freshness == "Cached" &&
            Calc(snap, false).Total().Single().Missing == 15, "freshness independent of allocation");
        check(Calc(Stock(100, 0)).Total().Single().Completed == 30 && !project.State(key).Closed, "inventory cannot advance project");
        project.SetProgress(key, true, second.Id);
        project.SetProgress(key, true, third.Id);
        check(project.State(key).Closed && Calc().Total().Single().Remaining == 0, "auto-complete");
        project.SetProgress(key, false, second.Id);
        check(!project.State(key).Closed && Calc().Total().Single().Remaining == 30, "reopen step keeps siblings");
        project.SetProgress(key, true);
        check(project.State(key).Steps.Count == 3, "manual finish marks all steps");
        project.SetProgress(key, false);
        check(!project.State(key).Closed && project.State(key).Steps.Count == 3, "manual reopen keeps steps");
        project.SetProgress(new(Guid.Empty, blank.Id), true);
        check(project.State(new(Guid.Empty, blank.Id)).Closed, "manual phase without steps");
        project.SetProgress(new(Guid.Empty, manual.Id), true, todo.Id);
        check(project.State(new(Guid.Empty, manual.Id)).Closed, "task-only phase auto-completes");

        var mixed = new Preset { Name = "Mix", Phases = [
            new() { Name = "Frei", Materials = [new(42, 20)] },
            new() { Name = "Exklusiv", Materials = [new(42, 10, Quality.HqOnly), new(42, 5, Quality.NqOnly)] }
        ] };
        var mix = projects.Create(presets.Save(mixed).Saved!.Id, "Mix");
        var lines = Balance.Calculate(mix, Stock(20, 15), true).Lines;
        check(lines[0].Demand is { Nq:15, Hq:5, Missing:0 }, "any gets leftovers after exclusive");
        check(lines[1].Demand is { Nq:0, Hq:10 } && lines[2].Demand is { Nq:5, Hq:0 }, "exclusive quality");
        var scarce = Balance.Calculate(mix, Stock(1, 9), true).Total();
        check(scarce.Sum(x => x.Credited) == 10 && scarce.Single(x => x.Key.Quality == Quality.Any).Missing == 20, "scarcity across phases");
        check(Balance.Calculate(mix, Stock(40, 0), true).Lines[1].Demand.Missing == 10, "NQ cannot cover HQ");
        check(Balance.Calculate(mix, Stock(0, 40), true).Lines[2].Demand.Missing == 5, "HQ cannot cover NQ");

        var a = new Instance { Name = "A" };
        var b = new Instance { Name = "B" };
        var each = new Phase { Name = "Je", Steps = [new() { Name = "Fortschritt" }] };
        each.Assign(each.Steps[0].Id, new(42, 5));
        var once = new Phase { Name = "Einmal", Once = true, Materials = [new(42, 2)] };
        var special = new Phase { Name = "Nur B", Target = b.Id, Materials = [new(42, 3)] };
        var many = presets.Save(new() { Name = "Mehrfach", Instances = [a,b], Phases = [each, once, special] }).Saved!;
        var multi = projects.Create(many.Id, "Zwei");
        var allocation = Balance.Calculate(multi, Stock(7, 0), true);
        check(allocation.Total().Single() is { Total:15, Credited:7, Missing:8 }, "multiple instances and once per project");
        check(allocation.ByInstance(a.Id).Single().Credited == 5 && allocation.ByInstance(b.Id).Single() is { Total:8, Credited:2 } &&
            allocation.ByInstance(null).Single().Total == 2, "subtotals share deterministic pool");
        check(projects.Create(many.Id, "A", [a.Id]).Runs().Count() == 2, "selected subset excludes B");
        var aKey = new PhaseKey(a.Id, each.Id);
        multi.SetProgress(aKey, true);
        check(!multi.State(new(b.Id, each.Id)).Closed, "separate progress");
        var sources = Stock(1, 0, new(new(2, Source.Retainer),42,2,0), new(new(3, Source.Company),42,4,0),
            new(new(1, Source.Saddlebag),42,1,0), new(new(1, Source.Premium),42,1,0), new(new(2, Source.Crystals),42,1,0));
        long? Used() => Balance.Calculate(multi, sources, true).Total().Single().Credited;
        check(Used() == 6, "personal sources by default");
        multi.Inventory.Sources.Add(Source.Company);
        check(Used() == 10, "FC opt-in");
        multi.Inventory.ExcludedOwners.Add(2);
        check(Used() == 7, "exclude owner including crystals");
        multi.Inventory.Sources.Remove(Source.Premium);
        check(Used() == 6, "exclude premium");
        multi = projects.Save(multi);
        var restarted = new ProjectStore(root, 1);
        multi = restarted.Load(multi.Id);
        check(Used() == 6 && multi.State(aKey).Closed, "sources and progress survive restart");
        check(!new ProjectStore(root, 2).Ids.Any(), "separate character files");
        Throws<InvalidOperationException>(() => new ProjectStore(root, 2).Save(multi), "cross-character save rejected");
        var stale = multi;
        multi = projects.ChangeStatus(multi, ProjectStatus.Inactive);
        Throws<InvalidOperationException>(() => projects.Save(stale), "stale project revision");
        multi.SetProgress(new(b.Id, each.Id), true);
        multi = projects.Save(multi);
        multi = projects.ChangeStatus(multi, ProjectStatus.Archived);
        Throws<InvalidOperationException>(() => multi.SetProgress(aKey, false), "archive read-only");
        Throws<InvalidOperationException>(() => projects.Reset(multi), "no reset while archived");
        multi = projects.ChangeStatus(multi, ProjectStatus.Inactive);
        var oldId = multi.Id;
        var path = Path.Combine(root, "projects", "1", $"{multi.Id:N}.json");
        var bytes = File.ReadAllBytes(path);
        multi = projects.Reset(multi);
        check(multi.Id == oldId && multi.Status == ProjectStatus.Inactive && multi.Name == "Zwei" &&
            multi.Selected.SequenceEqual([a.Id,b.Id]) && multi.Inventory.ExcludedOwners.Contains(2) &&
            multi.Definition.Version == many.Version && multi.Done.Count == 0, "reset preserves identity and settings");
        check(Balance.Calculate(multi, null, false).Total().Single().Remaining == 15, "reset restores full need");
        byte[] Backup(string operation) => File.ReadAllBytes(Directory.GetFiles(Path.GetDirectoryName(path)!, $"*.{operation}.*.bak").Single());
        check(Backup("reset").SequenceEqual(bytes), "exact pre-reset backup");

        multi.SetProgress(aKey, true);
        multi = projects.Save(multi);
        var newer = presets.Load(many.Id);
        newer.Description = "Neu";
        newer.Phases[0].Materials[0] = new(42, 9);
        newer.Phases[0].Steps.Add(new() { Name = "Zusatz" });
        newer.Phases.RemoveAt(2);
        newer.Phases.Add(new() { Name = "Weitere" });
        newer = presets.Save(newer).Saved!;
        var preview = projects.Preview(multi, newer.Version);
        check(preview.Changes.Select(x => x.Type).Distinct().Count() == 3 &&
            projects.Load(oldId).Definition.Version == 1, "preview detects changes without mutation");
        bytes = File.ReadAllBytes(path);
        multi = projects.Upgrade(multi, newer.Version);
        var originalBackup = Backup("migration");
        check(originalBackup.SequenceEqual(bytes), "exact pre-migration backup");
        check(!multi.State(aKey).Closed && multi.State(aKey).Steps.Contains(each.Steps[0].Id) &&
            Balance.Calculate(multi,null,false).ByPhase(aKey).Single().Remaining == 4, "preserve step and reopen changed phase");
        newer.Phases[0].Steps.RemoveAt(0);
        newer = presets.Save(newer).Saved!;
        multi = projects.Upgrade(multi, newer.Version);
        check(multi.State(aKey).Steps.Count == 0, "removed step pruned");
        presets.Delete(newer.Id, newer.Version);
        check(!presets.Ids.Contains(newer.Id) && projects.Load(oldId).Runs().Count() == 5, "orphan project keeps structure");
        var restored = Path.Combine(root, "restore");
        Directory.CreateDirectory(Path.Combine(restored, "projects", "1"));
        var recovery = new ProjectStore(restored, 1);
        var recoveredFile = Path.Combine(restored, "projects", "1", Path.GetFileName(path));
        File.WriteAllBytes(recoveredFile, Backup("reset"));
        check(recovery.Load(oldId).Done.Count == 2, "reset backup reload restores both instances");
        File.WriteAllBytes(recoveredFile, originalBackup);
        check(recovery.Load(oldId).Definition.Version == 1 && recovery.Load(oldId).State(aKey).Closed,
            "migration backup restores old definition and progress");

        var variant = many.Duplicate("Varianten");
        check(variant.Phases.Last().Target == variant.Instances[1].Id, "duplicate remaps variant reference");
        var v1 = presets.Save(variant).Saved!;
        var vProject = projects.Create(v1.Id, "Varianten");
        var instanceKey = vProject.Runs().First().Key;
        vProject.SetProgress(instanceKey, true);
        vProject = projects.Save(vProject);
        v1.Description = "Geändert";
        var v2 = presets.Save(v1).Saved!;
        check(projects.Preview(vProject, 2).Changes.Single().Type == ChangeType.Description, "detect metadata-only edit");
        vProject = projects.Upgrade(vProject, 2);
        check(vProject.State(instanceKey).Closed, "description-only update retains closure");
        v2.Instances.RemoveAt(1);
        v2.Phases.RemoveAt(2);
        var v3 = presets.Save(v2).Saved!;
        Throws<InvalidOperationException>(() => projects.Upgrade(vProject, 3), "removed selected instance needs confirmation");
        vProject = projects.Upgrade(vProject, 3, [v3.Instances[0].Id]);
        check(vProject.Selected.Count == 1 && vProject.State(instanceKey).Closed, "explicit reselection keeps matching run");
        vProject.Done.Add(new(new(Guid.NewGuid(), Guid.NewGuid()), true, []));
        Throws<InvalidDataException>(() => projects.Save(vProject), "invalid progress cannot be persisted");
        check(projects.Load(vProject.Id).Done.Count == 1, "failed project save preserves progress");

        mix.Inventory.Sources.Clear();
        mix.Inventory.Sources.Add(Source.Company);
        check(Balance.Calculate(mix, snap, true).Total().All(x => x.Missing == null), "no recorded selected source is unknown");
        mix.Inventory.Sources.Clear();
        check(Balance.Calculate(mix, snap, true).Total().All(x => x.Credited == 0), "explicitly excluding all stock");
        mix.Inventory.Sources.Add(Source.Crystals);
        var companyCrystals = Stock(1, 0, new(new(3, Source.Company),42,1,0),
            new(new(3, Source.Crystals),42,2,0), new(new(1, Source.Crystals),42,5,0));
        check(Balance.Calculate(mix, companyCrystals, true).Total().Sum(x => x.Credited) == 5,
            "identified company owner cannot contribute via crystal source by default");
        var file = Path.Combine(root, "presets", $"{two.Id:N}.json");
        File.WriteAllText(file, "{");
        Throws<InvalidDataException>(() => presets.Load(two.Id), "corrupted preset protected");
        Throws<InvalidDataException>(() => presets.Save(two), "corrupted history cannot be overwritten");
        File.WriteAllText(path, File.ReadAllText(path).Replace("Zwei", "Drei"));
        Throws<InvalidDataException>(() => projects.Load(oldId), "checksum catches valid JSON tampering");
        Throws<InvalidDataException>(() => projects.Save(multi), "damaged project not overwritten");
    }
}
