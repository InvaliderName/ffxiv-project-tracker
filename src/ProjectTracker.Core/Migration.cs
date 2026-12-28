namespace ProjectTracker.Core;

public enum ChangeType { Description, Materials, Structure, Order }
public record Difference(ChangeType Type, Guid Id, string Message);
public record Migration(Project Result, List<Difference> Changes)
{
    public List<Conflict> Conflicts { get; init; } = [];

    internal static Migration Plan(Project old, Preset next, IEnumerable<Guid>? selected,
        IReadOnlyDictionary<string, Choice>? choices = null, List<Binding>? localBindings = null)
    {
        var before = old.Definition;
        bool local = localBindings != null;
        if (next.Id != before.Id || (local ? next.Version != before.Version : next.Version <= before.Version))
            throw new InvalidOperationException("Eine neuere Version desselben Presets ist erforderlich.");

        var basis = local ? old.Basis ?? before : next;
        var merge = new Merge(choices);
        if (!local) next = merge.Apply(old, next);
        if (merge.Conflicts.Count > 0)
            return new(old with { Definition = Copies.Of(next) }, []) { Conflicts = merge.Conflicts };
        var errors = Validation.Errors(next);
        if (errors.Count != 0)
        {
            if (local) throw new InvalidOperationException(string.Join("\n", errors));
            // Independent, valid edits can break a cross-reference or allocation together.
            // Never silently remove a local node to make the merged graph valid.
            const string graph = "Gesamtstruktur";
            if (choices == null || !choices.TryGetValue(graph, out var answer) || !Enum.IsDefined(answer))
                return new(old with { Definition = next }, [])
                {
                    Conflicts = [new(graph, "Gesamte lokale Struktur behalten: " + string.Join(" ", errors),
                        "Gesamte Vorlage übernehmen, lokale Strukturänderungen verwerfen")]
                };
            next = answer == Choice.Incoming ? basis : before with
            {
                Version = basis.Version, Modified = basis.Modified
            };
        }
        var bindings = localBindings ?? old.Bindings.Where(x => next.Roles.Any(r => r.Id == x.Role)).ToList();
        var changedRoles = old.Bindings.Except(bindings).Concat(bindings.Except(old.Bindings)).Select(b => b.Role).ToHashSet();
        List<Difference> changes = [];
        foreach (var id in changedRoles) changes.Add(new(ChangeType.Structure, id, $"Bindung geändert oder entfernt: {id}"));
        HashSet<Guid> reset = [];
        Compare(before.Roles, next.Roles, "Rolle", (_, _) => { });
        void Describe(Node a, Node b)
        {
            if (a is Requirement previous && b is Requirement current && previous.Individual != current.Individual)
                changes.Add(new(ChangeType.Description,b.Id,"Scope"));
            if (a.Automatic != b.Automatic || a.Group != b.Group || a.Link != b.Link)
                changes.Add(new(ChangeType.Structure, b.Id, $"{b.Name}: automation or grouping changed"));
            if (a.Name != b.Name || a.Description != b.Description)
                changes.Add(new(ChangeType.Description, b.Id, $"Text geändert: {a.Name} → {b.Name}"));
        }
        void Compare<T>(List<T> a, List<T> b, string label, Action<T,T> match) where T : Node
        {
            var previous = a.ToDictionary(x => x.Id);
            var current = b.ToDictionary(x => x.Id);
            foreach (var removed in a.Where(x => !current.ContainsKey(x.Id)))
                changes.Add(new(ChangeType.Structure, removed.Id, $"{label} entfernt: {removed.Name}"));
            foreach (var node in b)
            {
                if (previous.TryGetValue(node.Id, out var original))
                {
                    Describe(original, node);
                    match(original, node);
                }
                else changes.Add(new(ChangeType.Structure, node.Id, $"{label} ergänzt: {node.Name}"));
            }
            if (!previous.Keys.Where(current.ContainsKey).SequenceEqual(current.Keys.Where(previous.ContainsKey)))
                changes.Add(new(ChangeType.Order, next.Id, $"{label}: Reihenfolge geändert"));
        }

        HashSet<Guid> reopen = [];
        void Materials(Guid phase, Node node, List<Material> a, List<Material> b)
        {
            var left = a.ToDictionary(x => x.Key);
            var right = b.ToDictionary(x => x.Key);
            foreach (var key in left.Keys.Union(right.Keys))
            {
                var x = left.GetValueOrDefault(key);
                var y = right.GetValueOrDefault(key);
                if (x == y) continue;
                if (x?.Quantity == y?.Quantity)
                    changes.Add(new(ChangeType.Description, node.Id, $"{node.Name}: Hinweise für {key.Item} geändert"));
                else
                {
                    changes.Add(new(ChangeType.Materials, node.Id,
                        $"{node.Name}, {key.Item} ({key.Quality}): {x?.Quantity ?? 0} → {y?.Quantity ?? 0}"));
                    reopen.Add(phase);
                }
            }
        }

        Describe(before, next);
        Compare(before.Instances, next.Instances, "Instanz", (_, _) => { });
        Compare(before.Phases, next.Phases, "Phase", (a, b) =>
        {
            if (a.Once != b.Once || a.Target != b.Target)
            {
                changes.Add(new(ChangeType.Structure, b.Id, $"{b.Name}: Geltungsbereich geändert"));
                reopen.Add(b.Id);
            }
            Compare(a.Goals, b.Goals, $"Ziel in {b.Name}", (_, _) => { });
            foreach (var g in a.Goals.Concat(b.Goals).DistinctBy(x => x.Id))
            {
                var left = a.Goals.Find(x => x.Id == g.Id);
                var right = b.Goals.Find(x => x.Id == g.Id);
                if (left?.Target == right?.Target && left?.Step == right?.Step &&
                    !(g.Target.Role is Guid role && changedRoles.Contains(role))) continue;
                if(left is {IsTask:true} && right is {IsTask:true} && left.Step==right.Step && right.TaskLimit<left.TaskLimit)
                {
                    changes.Add(new(ChangeType.Structure,g.Id,$"{right.Name}: {left.TaskLimit} → {right.TaskLimit}"));
                    continue;
                }
                reopen.Add(b.Id);
                reset.Add(g.Id);
                if (left?.Step is Guid x) reset.Add(x);
                if (right?.Step is Guid y) reset.Add(y);
                changes.Add(new(ChangeType.Structure, g.Id,
                    $"{g.Name}: {left?.Target} → {right?.Target}. Betroffener Fortschritt wird geöffnet."));
            }
            Materials(b.Id, b, a.Materials, b.Materials);
            if (!a.Steps.Select(x => x.Id).ToHashSet().SetEquals(b.Steps.Select(x => x.Id))) reopen.Add(b.Id);
            Compare(a.Steps, b.Steps, $"Step in {b.Name}", (x, y) =>
            {
                Materials(b.Id, y, x.Materials, y.Materials);
                if (x.Manual != y.Manual || !x.Materials.Select(m => m.Key).ToHashSet().SetEquals(y.Materials.Select(m => m.Key)))
                {
                    reset.Add(y.Id);
                    reopen.Add(b.Id);
                    changes.Add(new(ChangeType.Structure, y.Id, $"{y.Name}: Aufgabe geändert, Fortschritt öffnen"));
                }
            });
        });

        var selection = selected?.ToList() ?? (next.Schema == 2 ? next.Instances.Select(i => i.Id).ToList() : old.Selected.ToList());
        if (selection.Except(next.Instances.Select(i => i.Id).DefaultIfEmpty(Guid.Empty)).Any())
            throw new InvalidOperationException("Eine gewählte Instanz entfällt. Neue Auswahl ausdrücklich angeben.");
        if (!selection.SequenceEqual(old.Selected))
            changes.Add(new(ChangeType.Structure, next.Id, "Instanzauswahl geändert"));
        var result = old with { Definition = Copies.Of(next), Selected = selection, Done = [], Rules = [], Basis = old.Standalone ? null : Copies.Of(basis), Bindings = Copies.Of(bindings) };
        result.Validate(old.Character);
        foreach (var run in result.Runs())
        {
            var state = old.State(run.Key);
            var kept = state.Steps.Intersect(run.Definition.Steps.Select(x => x.Id)).ToHashSet();
            kept.ExceptWith(reset);
            foreach (var rule in old.Rules.Where(x => x.Key == run.Key && !reset.Contains(x.Node)))
                if (rule.Node == run.Key.Phase || run.Definition.Steps.Any(s => s.Id == rule.Node) ||
                    run.Definition.Goals.Any(g => g.Id == rule.Node)) result.Rules.Add(rule);
            bool closed = state.Closed && !reopen.Contains(run.Key.Phase);
            var counts=run.Definition.Goals.Where(g=>g.IsTask && state.Tasks?.ContainsKey(g.Id)==true)
                .ToDictionary(g=>g.Id,g=>Math.Min(g.TaskLimit,state.Tasks![g.Id]));
            if (closed || kept.Count != 0 || counts.Count!=0)
                result.Done.Add(new(run.Key, closed, kept){Tasks=counts.Count==0?null:counts});
        }
        result.Validate(old.Character);
        foreach (var prior in old.Done)
        {
            var after = result.State(prior.Key);
            if (prior.Closed != after.Closed || !prior.Steps.SetEquals(after.Steps))
                changes.Add(new(ChangeType.Structure, prior.Key.Phase,
                    $"{prior.Key}: {prior.Steps.Count - after.Steps.Count} Step-Abschlüsse entfallen, Phase geschlossen: {after.Closed}"));
        }
        foreach (var rule in old.Rules.Except(result.Rules))
            changes.Add(new(ChangeType.Structure, rule.Node, $"Ausnahme entfällt: {rule.Node}"));
        return new(result, changes);
    }
}
