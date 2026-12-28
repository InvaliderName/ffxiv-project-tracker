namespace ProjectTracker.Core;

public enum GoalKind { Mount, JobLevel, CustomTask }
public enum Rule { Automatic, Confirmed, Hold }
public enum Verdict { Unknown, Unmet, Met }

public sealed record Role : Node;
public record Binding(Guid Role, ulong Owner, string ObjectKey, bool Orphaned = false);
public record GoalTarget(GoalKind Kind, uint Row, decimal? Minimum = null, Guid? Role = null)
{
    internal bool Valid => Kind switch
    {
        GoalKind.CustomTask => Row==0 && Role==null && Minimum is >=1 and <=int.MaxValue &&
            decimal.Truncate(Minimum.Value)==Minimum,
        GoalKind.Mount => Row>0 && Minimum == null,
        GoalKind.JobLevel => Row>0 && Minimum is decimal n && n > 0 && decimal.Truncate(n) == n,
        _ => false
    };
}
public sealed record Requirement : Node, IScopedRequirement
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Individual { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsTask => Target.Kind==GoalKind.CustomTask;
    [System.Text.Json.Serialization.JsonIgnore]
    public int TaskLimit => IsTask && Target.Valid ? (int)Target.Minimum!.Value : throw new InvalidOperationException();
    public required GoalTarget Target { get; init; }
    public Guid? Step { get; set; }
}
public record ExceptionRule(PhaseKey Key, Guid Node, Rule Mode);
public record Query(GoalKind Kind, uint Row, Binding? Binding = null);
public record Reading(ulong Character, Query Query, DateTimeOffset Time, string Provider,
    bool? Unlocked = null, decimal? Number = null, bool? Access = null)
{
    public bool Valid => Character != 0 && Time != default && Query.Row > 0 &&
        !string.IsNullOrWhiteSpace(Provider) && (Query.Kind switch
        {
            GoalKind.Mount => Unlocked.HasValue && Number == null,
            GoalKind.JobLevel => Number is >= 0 && Access.HasValue && Unlocked == null,
            _ => false
        });
}
public record Observation(Reading? Value, bool Current, string? Error = null)
{
    public string Status => Value == null ? "Unbekannt" : Current ? "Current" : "Cached";
    public Verdict Compare(decimal? target) => Value switch
    {
        { Unlocked: bool flag } when target == null => flag ? Verdict.Met : Verdict.Unmet,
        { Number: decimal n, Access: bool access } when target.HasValue =>
            access && n >= target.Value ? Verdict.Met : Verdict.Unmet,
        _ => Verdict.Unknown
    };
}

// A refresh replaces the live set. Only successfully observed values enter the cache.
public sealed class Observations(ulong character)
{
    private readonly Dictionary<Query, Reading> cache = [];
    private readonly HashSet<Query> current = [];
    private readonly Dictionary<Query, string> errors = [];
    public Reading[] Export() => cache.Values.ToArray();
    public void Restore(IEnumerable<Reading> rows)
    {
        foreach (var row in rows)
            if (row.Valid && row.Character == character) cache[row.Query] = row;
    }
    public void Refresh(IEnumerable<Query> queries, Func<Query, Reading?> read)
    {
        current.Clear();
        errors.Clear();
        foreach (var q in queries.Distinct())
        {
            try
            {
                if (read(q) is { Valid: true } value && value.Character == character && value.Query == q)
                {
                    cache[q] = value;
                    current.Add(q);
                }
                else errors[q] = "Kein sicherer Nachweis";
            }
            catch (Exception ex) { errors[q] = ex.Message; }
        }
    }

    public Observation Get(Project p, Requirement goal)
    {
        if (p.Character != character || p.Resolve(goal) is not Query q)
            return new(null, false, "Charakter oder Bindung fehlt");
        return new(cache.GetValueOrDefault(q), current.Contains(q), errors.GetValueOrDefault(q));
    }
}

public sealed partial record Project
{
    public Preset? Basis { get; init; }
    public List<Binding> Bindings { get; init; } = [];
    public List<ExceptionRule> Rules { get; init; } = [];
    public Project SnapshotCopy() => Copies.Of(this);
    public Preset Draft() => Copies.Of(Definition);
    public Query? Resolve(Requirement goal)
    {
        if(goal.IsTask)return null;
        var t = goal.Target;
        var binding = Bindings.SingleOrDefault(x => x.Role == t.Role);
        if (t.Role != null && (binding == null || binding.Orphaned)) return null;
        return new(t.Kind, t.Row, binding);
    }

    public Rule Mode(PhaseKey key, Guid node) =>
        Rules.SingleOrDefault(r => r.Key == key && r.Node == node)?.Mode ?? Rule.Automatic;

    public void Override(PhaseKey key, Guid node, Rule mode)
    {
        Editable();
        var phase = Runs().Single(x => x.Key == key).Definition;
        if (!Enum.IsDefined(mode) || !(phase.Goals.Any(g => !g.IsTask && g.Id == node) ||
            mode != Rule.Confirmed && (phase.Id == node || phase.Steps.Any(s => s.Id == node))))
            throw new ArgumentException("Ungültige Ausnahme.");
        Rules.RemoveAll(r => r.Key == key && r.Node == node);
        if (mode != Rule.Automatic) Rules.Add(new(key, node, mode));
    }

    public Node? AutomationSource(PhaseKey key, Requirement goal)
    {
        if(goal.IsTask)return null;
        var phase = Definition.Phases.Single(x => x.Id == key.Phase);
        Node?[] chain = [Definition, Definition.Instances.Find(i => i.Id == key.Instance), phase,
            phase.Steps.Find(s => s.Id == goal.Step), goal];
        return chain.FirstOrDefault(x => x?.Automatic == true);
    }

    private bool Ready(PhaseKey key, Requirement goal, Observations? values) => goal.IsTask
        ? TaskCount(key,goal.Id)==goal.TaskLimit
        : Mode(key, goal.Id) switch
    {
        Rule.Confirmed => true,
        Rule.Hold => false,
        _ => (Definition.Schema == 1 || AutomationSource(key, goal) != null) && values?.Get(this, goal) is { Current: true } observation &&
             observation.Compare(goal.Target.Minimum) == Verdict.Met
    };

    public bool NeedsConfirmation(PhaseKey key, Guid? step, Observations? values) =>
        Runs().Single(r => r.Key == key).Definition.Goals.Any(g =>
            (step == null || g.Step == step) && !Ready(key, g, values));

    // No implicit material consumption. Historic closures survive later sensor changes.
    public bool Evaluate(Observations values)
    {
        if (Status != ProjectStatus.Active) return false;
        bool changed = false;
        foreach (var (key, phase) in Runs())
        {
            var state = State(key);
            if (state.Closed || phase.Goals.Count == 0) continue;
            var completed = state.Steps.ToHashSet();
            foreach (var step in phase.Steps)
            {
                if (step.Manual || step.Materials.Count != 0 || Mode(key, step.Id) == Rule.Hold) continue;
                var goals = phase.Goals.Where(g => g.Step == step.Id).ToArray();
                if (goals.Length > 0 && goals.All(g => Ready(key, g, values))) completed.Add(step.Id);
            }
            bool close = Mode(key, phase.Id) != Rule.Hold && completed.Count == phase.Steps.Count &&
                PhaseDistribution.Calculate(phase).Items.All(x => x.Unassigned == 0) &&
                phase.Goals.All(g => Ready(key, g, values));
            if (!close && completed.SetEquals(state.Steps)) continue;
            Done.RemoveAll(x => x.Key == key);
            Done.Add(state with { Closed=close, Steps=completed });
            changed = true;
        }
        return changed;
    }
}

public static class AccessPolicy
{
    // A non-zero shared level does not prove that the job has been unlocked.
    public static bool? Job(bool needsProof, int level, bool? quest) =>
        level < 0 ? null : level == 0 ? false : needsProof ? quest : true;
}

public sealed class ReadingStore(string root, ulong character)
{
    private readonly string path = Path.Combine(root, $"observations-{character}.json");
    private void Validate(Reading[] rows)
    {
        if (rows.Any(r => !r.Valid || r.Character != character) || rows.DistinctBy(r => r.Query).Count() != rows.Length)
            throw new InvalidDataException("Ungültige Zustandsdaten.");
    }
    public Reading[] Load() => File.Exists(path) ? Storage.Read<Reading[]>(path, Validate) : [];
    public void Save(Reading[] rows)
    {
        if (File.Exists(path)) Load();
        Storage.Write(path, rows, Validate);
    }
}
