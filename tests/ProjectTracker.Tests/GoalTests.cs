using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ProjectTracker.Core;

internal static class GoalTests
{
    public static void Run(string root, Action<bool, string> check)
    {
        void Reject(Action action, string test)
        {
            try { action(); }
            catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException)
            { check(true, test); return; }
            throw new Exception(test);
        }
        PresetStore presets = new(root);
        ProjectStore projects = new(root, 1);
        var step = new Step { Name = "auto" };
        var mount = new Requirement { Name = "M", Target = new(GoalKind.Mount, 2), Step = step.Id };
        var job = new Requirement { Name = "J", Target = new(GoalKind.JobLevel, 3, 80) };
        var phase = new Phase { Name = "P", Goals = [mount, job], Steps = [step] };
        var key = new PhaseKey(Guid.Empty, phase.Id);
        var template = new Preset { Name = "Test", Phases = [phase] };
        bool Invalid(Requirement g) => Validation.Errors(template with { Phases = [phase with { Goals = [g] }] }).Count > 0;
        check(Invalid(job with { Step = Guid.NewGuid() }), "bad step");
        check(Invalid(job with { Id = step.Id }), "duplicate goal ID");
        check(Invalid(job with { Target = new(GoalKind.JobLevel, 1, 0) }), "level positive");
        check(Invalid(job with { Target = new(GoalKind.JobLevel, 1, 1.1m) }), "job integer");
        check(Invalid(job with { Target = new((GoalKind)80, 1) }), "future target");
        check(Invalid(job with { Target = new(GoalKind.Mount, 0) }), "missing mount");
        var copy = template.Duplicate("copy");
        check(copy.Phases[0].Goals[0].Step == copy.Phases[0].Steps.Single().Id &&
            copy.Phases[0].Goals[0].Id != mount.Id, "duplicate remaps goal and step");
        var v1 = presets.Save(template).Saved!;
        Project New() => projects.Create(v1.Id, "local");
        var p = New();
        check(p.Definition.Phases.Single().Goals.First().Id == mount.Id, "goal ID persisted");
        var obs = new Observations(1);
        var queries = phase.Goals.Select(g => p.Resolve(g)!).ToArray();
        void Poll(bool? flag, decimal? number, bool? access = true, ulong owner = 1)
        {
            int calls = 0;
            obs.Refresh(queries.Concat(queries), q =>
            {
                calls++;
                return q.Kind == GoalKind.Mount ? new(owner, q, DateTimeOffset.UtcNow, "test", Unlocked: flag) :
                    new(owner, q, DateTimeOffset.UtcNow, "test", Number: number, Access: access);
            });
            if (calls != 2) throw new Exception("queries not deduplicated");
        }
        check(obs.Get(p, mount).Compare(null) == Verdict.Unknown && !p.Evaluate(obs), "unknown mount");
        Poll(null, null);
        check(obs.Get(p, job).Value == null && !p.Evaluate(obs), "unavailable job");
        Poll(false, 79);
        check(!p.Evaluate(obs) && obs.Get(p, mount).Compare(null) == Verdict.Unmet, "locked mount");
        check(obs.Get(p, job).Compare(80) == Verdict.Unmet, "below");
        Reject(() => p.SetProgress(key, true), "manual closure requires confirmation");
        var explicitDone = New();
        explicitDone.SetProgress(key, true, confirmed: true);
        check(explicitDone.State(key).Closed, "explicit closure");
        Poll(true, 80, false);
        check(p.Evaluate(obs) && p.State(key).Steps.Contains(step.Id) && !p.State(key).Closed, "shared level without job");
        check(AccessPolicy.Job(true, 90, null) == null && AccessPolicy.Job(true, 90, false) == false &&
            AccessPolicy.Job(false, 90, null) == true, "shared index requires proof");
        Poll(true, 80);
        check(p.Evaluate(obs) && p.State(key).Closed, "exact threshold and existing mount");
        var other = New();
        check(other.Evaluate(obs) && other.State(key).Closed, "same readings another project");
        var disk = new ReadingStore(root, 1);
        disk.Save(obs.Export());
        var offline = new Observations(1);
        offline.Restore(disk.Load());
        check(offline.Get(p, mount).Status == "Cached" && !New().Evaluate(offline), "cached no automatic close");
        Poll(false, 1);
        check(!p.Evaluate(obs) && p.State(key).Closed && obs.Get(p, job).Compare(80) == Verdict.Unmet, "historical closure");
        Poll(true, 90);
        p.SetProgress(key, false);
        p = projects.Load(projects.Save(p).Id);
        check(!p.Evaluate(obs) && !p.State(key).Closed, "phase hold persisted");
        p.Override(key, phase.Id, Rule.Automatic);
        check(p.Evaluate(obs), "release phase hold");
        p.SetProgress(key, false, step.Id);
        check(!p.Evaluate(obs) && !p.State(key).Closed, "step hold");
        p.Override(key, step.Id, Rule.Automatic);
        p.Override(key, job.Id, Rule.Hold);
        check(p.Evaluate(obs) && !p.State(key).Closed, "hold one goal");
        p.Override(key, job.Id, Rule.Automatic);
        check(p.Evaluate(obs) && p.State(key).Closed, "above threshold");
        Poll(true, 12);
        p.SetProgress(key, false);
        p.Override(key, phase.Id, Rule.Automatic);
        p.Override(key, job.Id, Rule.Confirmed);
        check(p.Evaluate(obs) && obs.Get(p, job).Value!.Number == 12, "manual correction preserves measurement");
        p = projects.Save(p);
        check(projects.Load(p.Id).Mode(key, job.Id) == Rule.Confirmed, "persist manual correction");
        p = projects.Reset(p);
        check(p.Done.Count == 0 && p.Rules.Count == 0 && !p.Evaluate(offline), "reset clears exceptions");
        Poll(true, 100);
        check(p.Evaluate(obs), "fresh after reset");
        var stale = New();
        Poll(true, 100, true, 2);
        check(!stale.Evaluate(obs) && !obs.Get(stale, job).Current, "reject another character");
        var switched = new Observations(2);
        switched.Restore(disk.Load());
        check(switched.Export().Length == 0 && !stale.Evaluate(switched), "switch owner");
        obs.Refresh(queries, q => q.Kind == GoalKind.Mount ? throw new IOException() :
            new(1, q, DateTimeOffset.UtcNow, "test", Number: 487.25m, Access: true));
        check(!obs.Get(p, mount).Current && obs.Get(p, job).Current &&
            obs.Get(p, job).Compare(487.25m) == Verdict.Met && obs.Get(p, job).Compare(487.26m) == Verdict.Unmet,
            "provider isolation and decimal precision");
        Poll(true, 100);
        stale = projects.ChangeStatus(stale, ProjectStatus.Inactive);
        check(!stale.Evaluate(obs), "inactive");
        stale = projects.ChangeStatus(stale, ProjectStatus.Archived);
        check(!stale.Evaluate(obs), "archived");
        Reject(() => stale.Override(key, job.Id, Rule.Hold), "archive rules locked");
        stale = projects.ChangeStatus(stale, ProjectStatus.Active);
        check(stale.Evaluate(obs), "reactivation");

        var mixed = New();
        var draft = mixed.Draft();
        var m = draft.Phases[0];
        m.Assign(step.Id, new(42, 30));
        var task = new Step { Name = "manual", Manual = true };
        m.Steps.Add(task);
        mixed = projects.Edit(mixed, draft, "independent");
        check(presets.Load(v1.Id).Phases[0].Materials.Count == 0 && mixed.Name == "independent", "isolated draft");
        check(!mixed.Evaluate(obs), "no automatic consumption");
        Poll(true, 40);
        mixed.SetProgress(key, true, step.Id, obs);
        mixed.SetProgress(key, true, task.Id, obs);
        check(!mixed.Evaluate(obs) && !mixed.State(key).Closed && Balance.Calculate(mixed, null, false).Total().Single().Remaining == 0,
            "covered materials cannot skip goal");
        Poll(true, 100);
        check(mixed.Evaluate(obs) && mixed.State(key).Closed, "all mixed conditions");
        mixed = projects.Save(mixed);
        var modified = mixed.Draft();
        modified.Phases[0].Goals[0] = mount with { Target = new(GoalKind.Mount, 44) };
        mixed = projects.Edit(mixed, modified, "renamed");
        check(!mixed.State(key).Closed && mixed.State(key).Steps.SetEquals([task.Id]), "new target invalidates only relevant progress");
        var role = new Role { Name = "object" };
        modified.Roles.Add(role);
        modified.Phases[0].Goals[0] = mount with { Target = mount.Target with { Role = role.Id } };
        mixed = projects.Edit(mixed, modified, "role");
        check(mixed.Resolve(modified.Phases[0].Goals[0]) == null, "missing binding");
        var link = new Binding(role.Id, 1, "123");
        mixed = projects.Edit(mixed, modified, "role", [link]);
        check(mixed.Resolve(modified.Phases[0].Goals[0])?.Binding == link, "stable binding");
        mixed = projects.Reset(mixed);
        check(mixed.Bindings.Single() == link && mixed.Definition.Roles.Count == 1, "binding and edit survive reset");
        mixed = projects.Edit(mixed, modified, "role", [link with { Orphaned = true }]);
        check(mixed.Resolve(modified.Phases[0].Goals[0]) == null, "orphan binding unknown");

        var actual = New();
        var actualDraft = actual.Draft();
        actualDraft.Phases[0].Goals.RemoveAt(1);
        actualDraft.Phases[0].Steps.Clear();
        actualDraft.Phases[0].Goals[0].Step = null;
        actual = projects.Edit(actual, actualDraft, "pure");
        check(actual.Evaluate(obs) && actual.State(key).Closed, "automatic phase without steps");
        var manualOnly = New();
        var manualDraft = manualOnly.Draft();
        manualDraft.Phases[0].Steps[0].Manual = true;
        manualOnly = projects.Edit(manualOnly, manualDraft, "explicit manual");
        check(!manualOnly.Evaluate(obs), "manual flag prevents automatic step");
        manualOnly.SetProgress(key, true, step.Id, obs);
        check(manualOnly.Evaluate(obs), "manual plus automatic step");
        var roleProject = New();
        var bindDraft = roleProject.Draft();
        bindDraft.Roles.Add(role);
        bindDraft.Phases[0].Goals[0] = mount with { Target = mount.Target with { Role = role.Id } };
        roleProject = projects.Edit(roleProject, bindDraft, "bound", [link]);
        roleProject.Override(key, mount.Id, Rule.Confirmed);
        roleProject.SetProgress(key, true, confirmed: true);
        roleProject = projects.Save(roleProject);
        roleProject = projects.Edit(roleProject, bindDraft, "bound", [link with { ObjectKey = "456" }]);
        check(!roleProject.State(key).Closed && roleProject.Rules.Count == 0 &&
            !roleProject.State(key).Steps.Contains(step.Id), "binding change invalidates prior confirmation");
        var fork = New();
        var forkDraft = fork.Draft();
        forkDraft.Phases[0].Goals[0] = mount with { Target = new(GoalKind.JobLevel, 3, 10) };
        fork = projects.Edit(fork, forkDraft, "fork");
        var forkVersion = presets.Load(v1.Id);
        forkVersion.Phases[0].Goals[0] = mount with { Target = new(GoalKind.Mount, 7) };
        presets.Save(forkVersion);
        check(projects.Preview(fork, 2).Conflicts.Single().Path.EndsWith("/Zielobjekt"), "atomic target conflict");
        var crossTemplate = presets.Save(new Preset { Name = "cross", Phases =
            [new Phase { Name = "P", Materials = [new(42, 100)] }] }).Saved!;
        var cross = projects.Create(crossTemplate.Id, "conflict");
        var crossLocal = cross.Draft();
        crossLocal.Phases[0].Steps.Add(new() { Name = "new", Materials = [new(42, 90)] });
        cross = projects.Edit(cross, crossLocal, cross.Name);
        crossTemplate.Phases[0].Materials[0] = new(42, 80);
        presets.Save(crossTemplate);
        var conflict = projects.Preview(cross, 2).Conflicts.Single();
        check(conflict.Path == "Gesamtstruktur", "merged allocation conflict");
        cross = projects.Upgrade(cross, 2, choices: new Dictionary<string, Choice> { [conflict.Path] = Choice.Local });
        check(cross.Definition.Phases[0].Steps.Count == 1 && cross.Basis!.Phases[0].Materials[0].Quantity == 80,
            "explicit graph resolution preserves base");
        MergeTests(root, check, Reject);
        Legacy(root, check, Reject);
    }

    private static void MergeTests(string root, Action<bool,string> check, Action<Action,string> reject)
    {
        PresetStore presets = new(root);
        ProjectStore projects = new(root, 1);
        var step = new Step { Name = "A" };
        var role = new Role { Name = "future" };
        var phase = new Phase { Name = "P", Materials = [new(42, 100)], Steps = [step] };
        var v = presets.Save(new Preset { Name = "V", Phases = [phase], Roles = [role] }).Saved!;
        var p = projects.Create(v.Id, "mine");
        var key = new PhaseKey(Guid.Empty, phase.Id);
        p.SetProgress(key, true, step.Id);
        p = projects.Save(p);
        var d = p.Draft();
        d.Phases[0].Steps.Add(new() { Name = "C" });
        p = projects.Edit(p, d, "mine", [new(role.Id, 1, "key")]);
        v.Phases[0].Materials[0] = new(42, 150);
        v.Phases[0].Steps.Add(new() { Name = "D" });
        v = presets.Save(v).Saved!;
        p = projects.Upgrade(p, 2);
        check(p.Definition.Phases[0].Steps.Select(x => x.Name).ToHashSet().SetEquals(["A", "C", "D"]) &&
            p.Definition.Phases[0].Materials.Single().Quantity == 150 && p.State(key).Steps.Contains(step.Id), "combine independent changes");
        d = p.Draft();
        d.Phases[0].Materials[0] = new(42, 160);
        d.Phases[0].Steps[0].Name = "edited";
        p = projects.Edit(p, d, "mine");
        v.Phases[0].Materials[0] = new(42, 180);
        v.Phases[0].Steps.RemoveAt(0);
        v.Roles.Clear();
        v = presets.Save(v).Saved!;
        var preview = projects.Preview(p, 3);
        check(preview.Conflicts.Count == 3, "amount, delete vs edit, bound role removal");
        reject(() => projects.Upgrade(p, 3), "unresolved blocked");
        check(projects.Load(p.Id).Definition.Version == 2, "conflict preserves file");
        check(preview.Conflicts.Single(c=>c.Path.EndsWith("/Menge")).Fields is {Base:int,Local:int,Incoming:int},"three-way view has typed quantities");
        var choices = preview.Conflicts.ToDictionary(c => c.Path, c => c.Path.EndsWith("/Menge") ? Choice.Incoming : Choice.Local);
        p = projects.Upgrade(p, 3, choices: choices);
        check(p.Bindings.Count == 1 && p.State(key).Steps.Contains(step.Id) &&
            p.Definition.Phases[0].Materials[0].Quantity == 180 && p.Basis!.Roles.Count == 0, "explicit conflict choices");
        presets.Delete(v.Id, 3);
        var edit = p.Draft();
        edit.Phases[0].Goals.Add(new() { Name = "M", Target = new(GoalKind.Mount, 2) });
        p = projects.Edit(p, edit, "orphan");
        check(projects.Load(p.Id).Definition.Phases[0].Goals.Count == 1, "add after original removed");
        edit.Phases[0].Goals.Clear();
        check(projects.Edit(p, edit, "orphan").Definition.Phases[0].Goals.Count == 0, "remove local goal");
    }

    private static void Legacy(string root, Action<bool,string> check, Action<Action,string> reject)
    {
        string Envelope(JsonNode data, int schema)
        {
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(data.ToJsonString())));
            return JsonSerializer.Serialize(new { Schema = schema, Hash = hash, Data = data });
        }
        JsonNode LegacyData(object data)
        {
            var node = JsonSerializer.SerializeToNode(data)!;
            void Strip(JsonNode? n)
            {
                if (n is JsonObject obj)
                {
                    foreach (var k in new[] { "Rules", "Bindings", "Basis", "Goals", "Manual", "Roles" }) obj.Remove(k);
                    foreach (var pair in obj) Strip(pair.Value);
                }
                if (n is JsonArray array) foreach (var child in array) Strip(child);
            }
            Strip(node);
            return node;
        }
        var dir = Path.Combine(root, "legacy");
        PresetStore presets = new(dir);
        ProjectStore projects = new(dir, 1);
        var ph = new Phase { Name = "legacy", Steps = [new() { Name = "first" }] };
        var v = presets.Save(new Preset { Name = "old", Phases = [ph] }).Saved!;
        var p = projects.Create(v.Id, "old");
        p.SetProgress(new(Guid.Empty, ph.Id), true);
        p.Inventory.Sources.Add(Source.Company);
        p = projects.Save(p);
        p = projects.ChangeStatus(p, ProjectStatus.Archived);
        var history = Path.Combine(dir, "presets", $"{v.Id:N}.json");
        var file = Path.Combine(dir, "projects", "1", $"{p.Id:N}.json");
        var original = Envelope(LegacyData(p), 1);
        File.WriteAllText(history, Envelope(LegacyData(new[] { v }), 1));
        File.WriteAllText(file, original);
        File.WriteAllText(file + ".stale.tmp", "interrupted");
        var loaded = projects.Load(p.Id);
        reject(() => projects.ChangeStatus(loaded, (ProjectStatus)50), "invalid migration is rejected");
        check(File.ReadAllText(file) == original, "failed migration leaves original bytes");
        check(loaded.Status == ProjectStatus.Archived && loaded.Done.Single().Closed && File.ReadAllText(file) == original,
            "lazy legacy read, archived, ignores interrupted write");
        check(presets.Load(v.Id).Version == 1, "legacy history");
        var latest = presets.Save(presets.Load(v.Id)).Saved!;
        check(latest.Version == 2 && presets.Load(v.Id, 1).Phases.Single().Id == ph.Id &&
            Directory.GetFiles(Path.GetDirectoryName(history)!, "*.schema1.*.bak").Length == 1, "history migration");
        presets.Delete(v.Id, 2);
        p = projects.ChangeStatus(loaded, ProjectStatus.Active);
        check(p.Definition.Version == 1 && p.Done.Single().Steps.Contains(ph.Steps[0].Id) &&
            p.Inventory.Sources.Contains(Source.Company) && p.Selected.SequenceEqual(loaded.Selected) &&
            File.ReadAllText(Directory.GetFiles(Path.GetDirectoryName(file)!, "*.schema1.*.bak").Single()) == original,
            "orphan migration keeps snapshot, progress, sources and exact backup");
        var unknown = JsonSerializer.SerializeToNode(p)!;
        unknown["FutureType"] = 42;
        var future = Envelope(unknown, 2);
        File.WriteAllText(file, future);
        reject(() => projects.Save(p), "unknown fields rejected");
        check(File.ReadAllText(file) == future, "future data untouched");
        File.WriteAllText(file, Envelope(LegacyData(p), 3));
        reject(() => projects.Load(p.Id), "future schema blocked");
    }
}
