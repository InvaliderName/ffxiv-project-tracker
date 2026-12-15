namespace ProjectTracker.Core;

public enum ChangeType { Description, Materials, Structure, Order }
public record Difference(ChangeType Type, Guid Id, string Message);
public record Migration(Project Result, List<Difference> Changes)
{
    internal static Migration Plan(Project old, Preset next, IEnumerable<Guid>? selected)
    {
        var before = old.Definition;
        if (next.Id != before.Id || next.Version <= before.Version)
            throw new InvalidOperationException("Eine neuere Version desselben Presets ist erforderlich.");

        List<Difference> changes = [];
        void Describe(Node a, Node b)
        {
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
            Materials(b.Id, b, a.Materials, b.Materials);
            if (!a.Steps.Select(x => x.Id).ToHashSet().SetEquals(b.Steps.Select(x => x.Id))) reopen.Add(b.Id);
            Compare(a.Steps, b.Steps, $"Step in {b.Name}", (x, y) => Materials(b.Id, y, x.Materials, y.Materials));
        });

        var selection = selected?.ToList() ?? old.Selected.ToList();
        if (selection.Except(next.Instances.Select(i => i.Id).DefaultIfEmpty(Guid.Empty)).Any())
            throw new InvalidOperationException("Eine gewählte Instanz entfällt. Neue Auswahl ausdrücklich angeben.");
        if (!selection.SequenceEqual(old.Selected))
            changes.Add(new(ChangeType.Structure, next.Id, "Instanzauswahl geändert"));
        var result = old with { Definition = Copies.Of(next), Selected = selection, Done = [] };
        result.Validate(old.Character);
        foreach (var run in result.Runs())
        {
            var state = old.State(run.Key);
            var kept = state.Steps.Intersect(run.Definition.Steps.Select(x => x.Id)).ToHashSet();
            bool closed = state.Closed && !reopen.Contains(run.Key.Phase);
            if (closed || kept.Count != 0) result.Done.Add(new(run.Key, closed, kept));
        }
        result.Validate(old.Character);
        return new(result, changes);
    }
}
