using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed class GameGoals(string root, IPlayerState player, IUnlockState unlock, IDataManager data, IPluginLog log)
{
    private ulong owner;
    private long due;
    private readonly Dictionary<Guid, Project> tracked = [];
    private HashSet<uint>? shared;
    private ReadingStore? store;
    private Reading[] persisted = [];
    public Observations Values { get; private set; } = new(0);
    public string Warning { get; private set; } = "";
    public bool Requested { get; set; }
    public event System.Action<Project>? Saved;

    public IEnumerable<(uint Id, string Name)> Catalog(GoalKind kind)
    {
        if (kind == GoalKind.Mount)
            return data.GetExcelSheet<Mount>().Where(x => x.RowId != 0 && x.Order != -1 && !x.Singular.IsEmpty)
                .Select(x => (x.RowId, x.Singular.ExtractText()));
        return data.GetExcelSheet<ClassJob>().Where(x => x.RowId != 0 && x.ExpArrayIndex >= 0 &&
            x.ClassJobCategory.RowId != 0 && !x.Name.IsEmpty).Select(x => (x.RowId, x.Name.ExtractText()));
    }

    private Reading? Read(Query q)
    {
        if (!player.IsLoaded || player.ContentId != owner || q.Binding != null) return null;
        var now = DateTimeOffset.UtcNow;
        if (q.Kind == GoalKind.Mount)
        {
            if (!data.GetExcelSheet<Mount>().TryGetRow(q.Row, out var mount) || mount.Singular.IsEmpty) return null;
            return new(owner, q, now, "IUnlockState", Unlocked: unlock.IsMountUnlocked(mount));
        }
        var jobs = data.GetExcelSheet<ClassJob>();
        if (q.Kind != GoalKind.JobLevel || !jobs.TryGetRow(q.Row, out var job) ||
            job.ExpArrayIndex < 0 || job.ClassJobCategory.RowId == 0) return null;
        shared ??= jobs.Where(j => j.ExpArrayIndex >= 0 && j.ClassJobCategory.RowId != 0)
            .GroupBy(j => j.ExpArrayIndex).Where(g => g.Count() > 1)
            .SelectMany(g => g.Select(x => x.RowId)).ToHashSet();
        var level = player.GetClassJobLevel(job);
        bool needsProof = shared.Contains(q.Row) && (job.JobIndex > 0 ||
            job.ClassJobParent.RowId != 0 && job.ClassJobParent.RowId != job.RowId);
        bool? quest = null;
        if (needsProof && job.UnlockQuest.RowId != 0 && job.UnlockQuest.IsValid)
            quest = unlock.IsQuestCompleted(job.UnlockQuest.Value);
        if (AccessPolicy.Job(needsProof, level, quest) is not bool access) return null;
        return new(owner, q, now, "IPlayerState", Number: level, Access: access);
    }

    public void Forget(Guid id) => tracked.Remove(id);

    public void Track(Project p)
    {
        if (p.Character != owner) return;
        if (p.Status == ProjectStatus.Archived || !p.Definition.Phases.Any(x => x.Goals.Count != 0))
            tracked.Remove(p.Id);
        else tracked[p.Id] = p.SnapshotCopy();
        Requested = true;
    }

    public void Tick(ulong id, long now, bool manual)
    {
        if (id == owner && !manual && !Requested && (tracked.Count == 0 || now < due)) return;
        due = now + 3000;
        Requested = false;
        try
        {
            var projects = id == 0 ? null : new ProjectStore(root, id);
            if (owner != id)
            {
                owner = id;
                tracked.Clear();
                Values = new(id);
                Warning = "";
                persisted = [];
                store = null;
                if (projects == null) return;
                try
                {
                    var disk = new ReadingStore(root, id);
                    persisted = disk.Load();
                    Values.Restore(persisted);
                    store = disk;
                }
                catch (Exception ex) { Warn(ex); }
                foreach (var key in projects.Ids)
                    try { Track(projects.Load(key)); }
                    catch (Exception ex) { Warn(ex); }
            }
            if (projects == null) return;
            var queries = tracked.Values.SelectMany(p => p.Runs().SelectMany(r => r.Definition.Goals)
                .Select(p.Resolve).OfType<Query>()).ToArray();
            Values.Refresh(queries, Read);
            if (!player.IsLoaded || player.ContentId != owner)
            {
                Values.Refresh([], Read);
                return;
            }
            foreach (var p in tracked.Values.ToArray())
            {
                try
                {
                    if (!p.Evaluate(Values)) continue;
                    var saved = projects.Save(p);
                    tracked[p.Id] = saved;
                    Saved?.Invoke(saved.SnapshotCopy());
                }
                catch (Exception ex)
                {
                    tracked.Remove(p.Id);
                    Warn(ex);
                }
            }
            var latest = Values.Export();
            // Avoid rewriting identical readings on every timer tick.
            if (store != null && latest.Any(r => !persisted.Any(old => old with { Time = r.Time } == r)))
            {
                store.Save(latest);
                persisted = latest;
            }
        }
        catch (Exception ex) { Warn(ex); }
    }

    private void Warn(Exception ex)
    {
        if (Warning.Length == 0) log.Warning(ex, "Projektzustände konnten nicht vollständig geladen oder gespeichert werden.");
        Warning = "Projektzustände unvollständig. Dateien und Log prüfen.";
    }
}
