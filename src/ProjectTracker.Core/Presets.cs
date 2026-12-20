using System.Text.Json;

namespace ProjectTracker.Core;

public enum Quality { Any, NqOnly, HqOnly }
public enum Allocation { Unallocated, PartiallyAllocated, FullyAllocated, Overallocated }

public readonly record struct MaterialKey(uint Item, Quality Quality);
// Missing on pre-3.2 records. Default scope keeps their original JSON and semantics.
public interface IScopedRequirement { bool Individual { get; } }

public sealed record Material(uint Item, int Quantity, Quality Quality = Quality.Any,
    string? Acquisition = null, string? Notes = null) : IScopedRequirement
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Individual { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public MaterialKey Key => new(Item, Quality);
}

public abstract record Node
{
    public bool Automatic { get; set; }
    public Guid? Group { get; set; }
    public Guid? Link { get; set; }
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed record Instance : Node;
public sealed record Step : Node
{
    public bool Manual { get; set; }
    public List<Material> Materials { get; init; } = [];
}

public sealed record Phase : Node
{
    // List position is the ordering key. A targeted phase applies to one variant.
    public bool Once { get; set; }
    public Guid? Target { get; set; }
    public List<Material> Materials { get; init; } = [];
    public List<Requirement> Goals { get; init; } = [];
    public List<Step> Steps { get; init; } = [];

    public void Assign(Guid stepId, Material value)
    {
        var step = Steps.Single(s => s.Id == stepId);
        if (!Materials.Any(x => x.Key == value.Key)) Materials.Add(value);
        int index = step.Materials.FindIndex(x => x.Key == value.Key);
        if (index < 0) step.Materials.Add(value);
        else step.Materials[index] = value;
    }
}

public sealed record Preset : Node
{
    public int Schema { get; init; } = 1;
    public int Version { get; init; }
    public DateTimeOffset Created { get; init; }
    public DateTimeOffset Modified { get; init; }
    public List<Role> Roles { get; init; } = [];
    public List<Instance> Instances { get; init; } = [];
    public List<Phase> Phases { get; init; } = [];

    public Preset Duplicate(string name)
    {
        var copy = Copies.Of(this);
        var ids = Instances.Cast<Node>().Concat(Roles).Concat(Phases.SelectMany(p => p.Steps)).ToDictionary(x => x.Id, _ => Guid.NewGuid());
        Structure.RenumberGroups(copy);
        return copy with
        {
            Id = Guid.NewGuid(), Name = name, Version = 0, Created = default, Modified = default,
            Roles = copy.Roles.Select(r => r with { Id = ids[r.Id] }).ToList(),
            Instances = copy.Instances.Select(i => i with { Id = ids[i.Id] }).ToList(),
            Phases = copy.Phases.Select(p => p with
            {
                Id = Guid.NewGuid(), Target = p.Target is Guid t ? ids[t] : null,
                Steps = p.Steps.Select(s => s with { Id = ids[s.Id] }).ToList(),
                Goals = p.Goals.Select(g => g with
                {
                    Id = Guid.NewGuid(), Step = g.Step is Guid step ? ids[step] : null,
                    Target = g.Target with { Role = g.Target.Role is Guid role ? ids[role] : null }
                }).ToList()
            }).ToList()
        };
    }
}

internal static class Copies
{
    public static T Of<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value))!;
}

public record Portion(Guid Step, string Name, long Quantity);
public record Distribution(MaterialKey Key, long Total, long Assigned, Portion[] Steps)
{
    public long Unassigned => Math.Max(0, Total - Assigned);
    public long Excess => Math.Max(0, Assigned - Total);
    public Allocation Status => Excess > 0 ? Allocation.Overallocated :
        Assigned == 0 ? Allocation.Unallocated :
        Unassigned == 0 ? Allocation.FullyAllocated : Allocation.PartiallyAllocated;
}

public record PhaseDistribution(Distribution[] Items)
{
    public Allocation Status => Items.Any(x => x.Status == Allocation.Overallocated) ? Allocation.Overallocated :
        Items.All(x => x.Status == Allocation.Unallocated) ? Allocation.Unallocated :
        Items.All(x => x.Status == Allocation.FullyAllocated) ? Allocation.FullyAllocated :
        Allocation.PartiallyAllocated;

    public static PhaseDistribution Calculate(Phase phase)
    {
        var totals = phase.Materials.GroupBy(x => x.Key).ToDictionary(g => g.Key, g => g.Sum(x => (long)x.Quantity));
        var shares = phase.Steps.SelectMany(step => step.Materials.GroupBy(m => m.Key)
            .Select(g => (g.Key, Part: new Portion(step.Id, step.Name, g.Sum(m => (long)m.Quantity)))))
            .ToLookup(x => x.Key, x => x.Part);
        return new(totals.Keys.Union(shares.Select(g => g.Key)).Select(key =>
            new Distribution(key, totals.GetValueOrDefault(key), shares[key].Sum(s => s.Quantity), shares[key].ToArray())).ToArray());
    }
}

public static class Validation
{
    public static List<string> Errors(Preset draft, Func<uint, bool>? knownItem = null)
    {
        List<string> errors = [];
        HashSet<Guid> ids = [];
        void CheckNode(Node node, string path)
        {
            if (node.Id == Guid.Empty || !ids.Add(node.Id)) errors.Add($"{path}: ID fehlt oder ist doppelt ({node.Id}).");
            if (string.IsNullOrWhiteSpace(node.Name)) errors.Add($"{path}: Name fehlt.");
        }

        void CheckLines(List<Material> lines, string path)
        {
            HashSet<MaterialKey> keys = [];
            foreach (var m in lines)
            {
                var label = $"{path}, Item {m.Item} ({m.Quality}), Menge {m.Quantity}";
                if (m.Item == 0 || knownItem?.Invoke(m.Item) == false) errors.Add($"{label}: unbekannte Item-ID.");
                if (!Enum.IsDefined(m.Quality)) errors.Add($"{label}: ungültige Qualität.");
                if (m.Quantity <= 0) errors.Add($"{label}: Menge muss positiv sein.");
                if (!keys.Add(m.Key)) errors.Add($"{label}: doppelte Materialzeile.");
            }
        }

        if (draft.Schema is not (1 or 2) || draft.Version < 0) errors.Add("Ungültige Schema- oder Inhaltsversion.");
        if (draft.Schema == 2) errors.AddRange(Structure.Validate(draft));
        CheckNode(draft, "Preset");
        if (draft.Schema == 1 && draft.Phases.Count == 0) errors.Add("Mindestens eine Phase erforderlich.");
        foreach (var role in draft.Roles) CheckNode(role, $"Rolle {role.Name}");
        foreach (var i in draft.Instances) CheckNode(i, $"Instanz {i.Name}");
        foreach (var p in draft.Phases)
        {
            var path = $"Instanz {draft.Instances.Find(i => i.Id == p.Target)?.Name} / Phase {p.Name}";
            CheckNode(p, path);
            if (p.Target is Guid t && (p.Once || !draft.Instances.Any(i => i.Id == t)))
                errors.Add($"{path}: ungültige Instanzreferenz {t}.");
            CheckLines(p.Materials, path);
            foreach (var g in p.Goals)
            {
                CheckNode(g, $"{path}, Ziel {g.Name}");
                if (!g.Target.Valid || g.Step is Guid id && !p.Steps.Any(s => s.Id == id) ||
                    g.Target.Role is Guid role && !draft.Roles.Any(r => r.Id == role))
                    errors.Add($"{path}, Ziel {g.Name}: Typ, Wert oder Verknüpfung ungültig.");
            }
            foreach (var s in p.Steps)
            {
                var step = $"{path}, Step {s.Name}";
                CheckNode(s, step);
                CheckLines(s.Materials, step);
            }
            foreach (var row in PhaseDistribution.Calculate(p).Items)
                if (row.Excess > 0 || !p.Materials.Any(m => m.Key == row.Key))
                    errors.Add($"{path}, Item {row.Key.Item} ({row.Key.Quality}): Bedarf {row.Total}, verteilt {row.Assigned}, Überschuss {row.Excess}. Steps: {string.Join(", ", row.Steps.Select(s => s.Name))}");
        }
        return errors;
    }
}
