namespace ProjectTracker.Core;

public enum ProjectStatus { Active, Inactive, Archived }

public sealed record StockPair(int Nq,int Hq);

public sealed record InventoryOptions
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool ManualStock { get; init; }
    public HashSet<Source> Sources { get; init; } = [Source.Bags, Source.Crystals, Source.Retainer,
        Source.Saddlebag, Source.Premium];
    public HashSet<ulong> ExcludedOwners { get; init; } = [];
    public bool Includes(Location location) => Sources.Contains(location.Source) && !ExcludedOwners.Contains(location.Owner);
}

// null means project-wide. Guid.Empty denotes the default instance of an unparameterised preset.
public readonly record struct PhaseKey(Guid? Instance, Guid Phase);
public sealed record PhaseRun(PhaseKey Key, Phase Definition);
public sealed record Progress(PhaseKey Key, bool Closed, HashSet<Guid> Steps)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<Guid,int>? Tasks { get; init; }
}

public sealed partial record Project
{
    public bool Standalone { get; init; }
    public Guid Id { get; init; } = Guid.NewGuid();
    public required ulong Character { get; init; }
    public required string Name { get; set; }
    public required Preset Definition { get; init; }
    public required List<Guid> Selected { get; init; }
    public ProjectStatus Status { get; set; }
    public InventoryOptions Inventory { get; init; } = new();
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<uint,StockPair>? Counts { get; init; }
    public List<Progress> Done { get; init; } = [];
    public DateTimeOffset Created { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset Modified { get; init; } = DateTimeOffset.UtcNow;
    public int Revision { get; init; }

    public IEnumerable<PhaseRun> Runs()
    {
        if (Definition.Schema == 2)
        {
            foreach (var i in Definition.Instances.Where(i => Selected.Contains(i.Id)))
                foreach (var p in Definition.Phases.Where(p => p.Target == i.Id))
                    yield return new(new(i.Id, p.Id), p);
            yield break;
        }
        foreach (var phase in Definition.Phases)
        {
            if (phase.Once) yield return new(new(null, phase.Id), phase);
            else foreach (var id in Selected)
                if (phase.Target == null || phase.Target == id) yield return new(new(id, phase.Id), phase);
        }
    }

    public Progress State(PhaseKey key) => Done.SingleOrDefault(x => x.Key == key) ?? new(key, false, []);

    internal void Editable()
    {
        if (Status == ProjectStatus.Archived) throw new InvalidOperationException("Archiviertes Projekt zuerst wiederherstellen.");
    }

    public int TaskCount(PhaseKey key,Guid id)=>State(key).Tasks?.GetValueOrDefault(id)??0;

    public void SetTask(PhaseKey key,Guid id,int amount)
    {
        Editable();
        var task=Runs().Single(r=>r.Key==key).Definition.Goals.Single(g=>g.Id==id && g.IsTask);
        if(amount<0 || amount>task.TaskLimit)throw new ArgumentOutOfRangeException(nameof(amount));
        var state=State(key);
        if(amount==TaskCount(key,id))return;
        var counts=new Dictionary<Guid,int>(state.Tasks??[]);
        if(amount==0)counts.Remove(id); else counts[id]=amount;
        var steps=state.Steps.ToHashSet();
        if(amount<task.TaskLimit && task.Step is Guid step)steps.Remove(step);
        Done.RemoveAll(x=>x.Key==key);
        if(counts.Count>0 || steps.Count>0)
            Done.Add(new(key,state.Closed && amount==task.TaskLimit,steps){Tasks=counts.Count==0?null:counts});
    }

    public void SetProgress(PhaseKey key, bool complete, Guid? step = null, Observations? values = null, bool confirmed = false)
    {
        Editable();
        var phase = Runs().Single(x => x.Key == key).Definition;
        if (step.HasValue && !phase.Steps.Any(s => s.Id == step.Value))
            throw new ArgumentException("Unbekannter Step.");
        if (complete && !confirmed && NeedsConfirmation(key, step, values))
            throw new InvalidOperationException("Offene Ziele ausdrücklich bestätigen.");
        if (phase.Goals.Count > 0)
            Override(key, step ?? phase.Id, complete ? Rule.Automatic : Rule.Hold);
        var completed = State(key).Steps.ToHashSet();
        bool closed;
        if (step is Guid id)
        {
            if (completed.Contains(id) == complete) return;
            if (complete) completed.Add(id);
            else completed.Remove(id);
            closed = complete && Status == ProjectStatus.Active && phase.Goals.Count == 0 && completed.Count == phase.Steps.Count &&
                PhaseDistribution.Calculate(phase).Items.All(x => x.Unassigned == 0);
        }
        else
        {
            closed = complete;
            if (closed) completed.UnionWith(phase.Steps.Select(s => s.Id));
            // An explicit reopen keeps all steps. Only a subsequent step transition can auto-close.
        }
        var tasks=State(key).Tasks;
        if(complete)
            foreach(var task in phase.Goals.Where(g=>g.IsTask && (step==null || g.Step==step)))
                (tasks??=[])[task.Id]=task.TaskLimit;
        Done.RemoveAll(x => x.Key == key);
        if (closed || completed.Count > 0 || tasks!=null) Done.Add(new(key, closed, completed){Tasks=tasks});
    }

    internal void Validate(ulong owner)
    {
        if (owner == 0 || Character != owner || Id == Guid.Empty || Revision < 1 || string.IsNullOrWhiteSpace(Name) ||
            !Enum.IsDefined(Status) || Created == default || Modified == default ||
            Definition.Version < 1 || Definition.Created == default || Definition.Modified == default ||
            Validation.Errors(Definition).Count != 0 || Inventory.Sources.Any(x => !Enum.IsDefined(x)) ||
            Inventory.ExcludedOwners.Contains(0) || Counts?.Any(x=>x.Key==0 || x.Value is not {Nq:>=0,Hq:>=0})==true)
            throw new InvalidDataException("Ungültiges Projekt oder falscher Charakter.");
        var allowed = Definition.Instances.Select(i => i.Id).DefaultIfEmpty(Guid.Empty);
        if (Selected.Count == 0 || Selected.Distinct().Count() != Selected.Count || Selected.Except(allowed).Any())
            throw new InvalidDataException("Ungültige Instanzauswahl.");
        var runs = Runs().ToDictionary(x => x.Key, x => x.Definition);
        if ((Definition.Schema == 1 && runs.Count == 0) || Done.DistinctBy(x => x.Key).Count() != Done.Count)
            throw new InvalidDataException("Keine passende Phase oder doppelter Fortschritt.");
        if (Basis != null && (Basis.Id != Definition.Id || Basis.Version != Definition.Version || Validation.Errors(Basis).Count != 0))
            throw new InvalidDataException("Ungültige Vorlagenbasis.");
        if (Bindings.DistinctBy(b => b.Role).Count() != Bindings.Count ||
            Bindings.Any(b => b.Owner == 0 || string.IsNullOrWhiteSpace(b.ObjectKey) || !Definition.Roles.Any(r => r.Id == b.Role)))
            throw new InvalidDataException("Ungültige Bindung.");
        if (Rules.DistinctBy(r => (r.Key, r.Node)).Count() != Rules.Count ||
            Rules.Any(r => !runs.TryGetValue(r.Key, out var ph) || !Enum.IsDefined(r.Mode) ||
                !(ph.Goals.Any(g => !g.IsTask && g.Id == r.Node) || r.Mode == Rule.Hold &&
                  (ph.Id == r.Node || ph.Steps.Any(s => s.Id == r.Node)))))
            throw new InvalidDataException("Ungültige Ausnahme.");
        foreach (var p in Done)
            if (!runs.TryGetValue(p.Key, out var phase) || p.Steps.Except(phase.Steps.Select(s => s.Id)).Any() ||
                (p.Closed && p.Steps.Count != phase.Steps.Count) ||
                p.Tasks?.Any(t=>t.Value<=0 || !phase.Goals.Any(g=>g.IsTask && g.Id==t.Key && t.Value<=g.TaskLimit))==true ||
                phase.Goals.Any(g=>g.IsTask && (p.Closed || g.Step is Guid id && p.Steps.Contains(id)) &&
                    p.Tasks?.GetValueOrDefault(g.Id)!=g.TaskLimit))
                throw new InvalidDataException("Ungültige Fortschrittsreferenz.");
    }
}

public record Demand(MaterialKey Key, long Total, long Completed, long? Nq, long? Hq)
{
    public long Remaining => Total - Completed;
    public long? Credited => Nq + Hq;
    public long? Missing => Remaining - Credited;

    // A closed requirement needs no stock observation. Preserve the raw nullable inventory fields.
    public long? Allocated => Remaining == 0 ? 0 : Credited;
    public long? Covered => Completed + Allocated;
    public long? Shortfall => Remaining - Allocated;
    public decimal? CoveragePercent => Total > 0 ? Covered * 100m / Total : null;
}

public sealed record MaterialOrigin(PhaseKey Phase, Share Part)
{
    public long Completed => Part.Completed ? Part.Quantity : 0;
    public long? Missing => Part.Quantity - Completed - Part.Credit;
}

public record Line(PhaseKey Phase, Demand Demand);
public record Balance(string Freshness, Line[] Lines)
{
    public Dictionary<MaterialKey,long> Surplus { get; init; } = [];
    public long? Amount(Demand d) => d.Credited + Surplus.GetValueOrDefault(d.Key);

    // Divide a single phase credit once, in display order. Closed rows no longer compete.
    public IEnumerable<Share> Portions(PhaseRun run, Progress state)
    {
        return Divide(run, state, ByPhase(run.Key).ToDictionary(d => d.Key));
    }

    // Expand only the hovered material from the same project revision used for Calculate.
    public IEnumerable<MaterialOrigin> Origins(Project project, MaterialKey key)
    {
        var credits = Lines.Where(l => l.Demand.Key == key).ToDictionary(l => l.Phase, l => l.Demand);
        foreach (var run in project.Runs())
        {
            if (!credits.TryGetValue(run.Key, out var demand)) continue;
            foreach (var part in Divide(run, project.State(run.Key), new() { [key] = demand }))
                yield return new(run.Key, part);
        }
    }

    private static IEnumerable<Share> Divide(PhaseRun run, Progress state, Dictionary<MaterialKey,Demand> balances)
    {
        foreach (var item in PhaseDistribution.Calculate(run.Definition).Items)
        {
            if (!balances.TryGetValue(item.Key, out var demand)) continue;
            long? pool = demand.Credited;
            IEnumerable<Portion> parts = item.Steps;
            if (item.Unassigned > 0) parts = parts.Prepend(new(Guid.Empty,run.Definition.Name,item.Unassigned));
            foreach (var part in parts)
            {
                bool closed = state.Closed || state.Steps.Contains(part.Step);
                long? credit = closed ? 0 : pool is long n ? Math.Min(n,part.Quantity) : null;
                pool -= credit;
                yield return new(part.Step,item.Key,part.Quantity,credit,closed);
            }
        }
    }

    // All views project the same allocation. Never spend the inventory again for a subtotal.
    public Demand[] ByPhase(PhaseKey key) => Sum(Lines.Where(l => l.Phase == key));
    public Demand[] ByInstance(Guid? id) => Sum(Lines.Where(l => l.Phase.Instance == id));
    public Demand[] Total() => Sum(Lines);

    private static Demand[] Sum(IEnumerable<Line> lines) =>
        lines.Select(l => l.Demand).GroupBy(x => x.Key).Select(g =>
            new Demand(g.Key, g.Sum(x => x.Total), g.Sum(x => x.Completed),
                g.Any(x => x.Nq == null) ? null : g.Sum(x => x.Nq),
                g.Any(x => x.Hq == null) ? null : g.Sum(x => x.Hq))).ToArray();

    public static Balance Calculate(Project project, Snapshot? snapshot, bool current)
    {
        bool manual=project.Inventory.ManualStock;
        if (manual || snapshot?.Character != project.Character) snapshot = null;
        snapshot?.Validate(project.Character);
        var known = snapshot != null && (project.Inventory.Sources.Count == 0 ||
            snapshot.Places.Any(project.Inventory.Includes));
        var companyOwners = (snapshot?.Places ?? []).Where(x => x.Source == Source.Company)
            .Select(x => x.Owner).ToHashSet();
        var pool = (snapshot?.Rows ?? []).Where(x => project.Inventory.Includes(x.Place) &&
                (project.Inventory.Sources.Contains(Source.Company) || !companyOwners.Contains(x.Place.Owner)))
            .GroupBy(x => x.Item).ToDictionary(g => g.Key, g => (Nq: g.Sum(x => x.Nq), Hq: g.Sum(x => x.Hq)));
        if(manual && project.Counts!=null)
            foreach(var (id,pair) in project.Counts)pool[id]=((long)pair.Nq,(long)pair.Hq);
        List<Line> lines = [];
        foreach (var run in project.Runs())
        {
            var progress = project.State(run.Key);
            foreach (var item in PhaseDistribution.Calculate(run.Definition).Items)
            {
                var done = progress.Closed ? item.Total :
                    item.Steps.Where(s => progress.Steps.Contains(s.Step)).Sum(s => s.Quantity);
                lines.Add(new(run.Key, new(item.Key, item.Total, done, null, null)));
            }
        }
        if (manual || known)
        {
            // Stable ordering retains phase and selected-instance order within both priority groups.
            foreach (var index in Enumerable.Range(0, lines.Count).OrderBy(i => lines[i].Demand.Key.Quality == Quality.Any))
            {
                var line = lines[index];
                var d = line.Demand;
                if(!pool.TryGetValue(d.Key.Item,out var available) && manual)continue;
                long nq = d.Key.Quality == Quality.HqOnly ? 0 : Math.Min(available.Nq, d.Remaining);
                long hq = d.Key.Quality == Quality.NqOnly ? 0 : Math.Min(available.Hq, d.Remaining - nq);
                pool[d.Key.Item] = (available.Nq - nq, available.Hq - hq);
                lines[index] = line with { Demand = d with { Nq = nq, Hq = hq } };
            }
        }
        var result = new Balance(manual ? "Manual" : !known ? "—" : current ? "Current" : "Cached", lines.ToArray());
        if (manual || known)
            foreach (var g in result.Total().GroupBy(x => x.Key.Item))
            {
                if(!pool.TryGetValue(g.Key,out var left) && manual)continue;
                foreach (var d in g.OrderByDescending(x => x.Key.Quality == Quality.Any))
                {
                    long nq = d.Key.Quality == Quality.HqOnly ? 0 : left.Nq;
                    long hq = d.Key.Quality == Quality.NqOnly ? 0 : left.Hq;
                    result.Surplus[d.Key] = nq + hq;
                    left = (left.Nq - nq, left.Hq - hq);
                }
            }
        return result;
    }
}

public record Share(Guid Step, MaterialKey Key, long Quantity, long? Credit, bool Completed);
