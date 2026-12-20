using System.Text.Json;

namespace ProjectTracker.Core;

public enum Choice { Local, Incoming }
public record Conflict(string Path, string Local, string Incoming)
{
    // Transient view data only. Keep the existing serialised comparison and choice keys.
    [System.Text.Json.Serialization.JsonIgnore]
    public (object? Base,object? Local,object? Incoming)? Fields { get; init; }
}

// Properties merge independently. The typed target is atomic: a new object must never
// inherit the threshold or role of a competing local edit.
internal sealed class Merge(IReadOnlyDictionary<string, Choice>? choices)
{
    internal List<Conflict> Conflicts { get; } = [];
    private static string Show<T>(T value) => JsonSerializer.Serialize(value);
    private static bool Same<T>(T a, T b) => Show(a) == Show(b);

    private T Pick<T>(string path, T original, T local, T incoming, bool force = false)
    {
        if (!force)
        {
            if (Same(local, original)) return incoming;
            if (Same(incoming, original) || Same(local, incoming)) return local;
        }
        if (choices != null && choices.TryGetValue(path, out var answer) && Enum.IsDefined(answer))
            return answer == Choice.Local ? local : incoming;
        Conflicts.Add(new(path, Show(local), Show(incoming)){Fields=(original,local,incoming)});
        return local;
    }

    private delegate T Combine<T>(string path, T a, T l, T r);
    private List<T> ListOf<T,K>(string path, List<T> a, List<T> l, List<T> r, Func<T,K> key,
        Combine<T> combine, Func<T,bool>? protectedNode = null) where T : class where K : notnull
    {
        var before = a.ToDictionary(key);
        var left = l.ToDictionary(key);
        var right = r.ToDictionary(key);
        var common = before.Keys.Where(k => left.ContainsKey(k) && right.ContainsKey(k)).ToHashSet();
        var order = Pick(path + "/Reihenfolge", before.Keys.Where(common.Contains).ToArray(),
            left.Keys.Where(common.Contains).ToArray(), right.Keys.Where(common.Contains).ToArray());
        var keys = order.ToList();
        // Insert additions after their nearest surviving predecessor, with deterministic ties.
        foreach (var sequence in new[] { right.Keys, left.Keys })
        {
            int cursor = 0;
            foreach (var k in sequence)
            {
                var index = keys.IndexOf(k);
                if (index < 0) keys.Insert(cursor++, k);
                else cursor = index + 1;
            }
        }
        List<T> result = [];
        foreach (var k in keys)
        {
            var b = before.GetValueOrDefault(k);
            var x = left.GetValueOrDefault(k);
            var y = right.GetValueOrDefault(k);
            var label = $"{path}/{k}";
            // A local opt-out and an incoming content edit require a deliberate whole-row choice.
            bool scopeConflict = x is IScopedRequirement lx && y is IScopedRequirement ry &&
                lx.Individual != ry.Individual && !Same(b,x) && !Same(b,y);
            var value = scopeConflict ? Pick(label,b,x,y,true)
                : b != null && x != null && y != null ? combine(label, b, x, y)
                : Pick(label, b, x, y, b != null && x != null && y == null && protectedNode?.Invoke(x) == true);
            if (value != null) result.Add(value);
        }
        return result;
    }

    private T Text<T>(string p, T a, T l, T r) where T : Node
    {
        r.Group = Pick(p + "/Group", a.Group, l.Group, r.Group);
        r.Link = Pick(p + "/Mapping", a.Link, l.Link, r.Link);
        r.Automatic = Pick(p + "/Automatic", a.Automatic, l.Automatic, r.Automatic);
        r.Name = Pick(p + "/Name", a.Name, l.Name, r.Name);
        r.Description = Pick(p + "/Beschreibung", a.Description, l.Description, r.Description);
        return r;
    }

    private List<Material> Lines(string p, List<Material> a, List<Material> l, List<Material> r) =>
        ListOf(p + "/Material", a, l, r, m => m.Key, (path, b, x, y) => y with
        {
            Individual = Pick(path + "/Individual", b.Individual, x.Individual, y.Individual),
            Quantity = Pick(path + "/Menge", b.Quantity, x.Quantity, y.Quantity),
            Acquisition = Pick(path + "/Beschaffung", b.Acquisition, x.Acquisition, y.Acquisition),
            Notes = Pick(path + "/Hinweis", b.Notes, x.Notes, y.Notes)
        });

    private Step StepFields(string p, Step a, Step l, Step r) => Text(p, a, l, r) with
    {
        Materials = Lines(p, a.Materials, l.Materials, r.Materials),
        Manual = Pick(p + "/Manuell", a.Manual, l.Manual, r.Manual)
    };

    private Phase PhaseFields(string p, Phase a, Phase l, Phase r) => Text(p, a, l, r) with
    {
        Once = Pick(p + "/Einmal", a.Once, l.Once, r.Once),
        Target = Pick(p + "/Instanz", a.Target, l.Target, r.Target),
        Materials = Lines(p, a.Materials, l.Materials, r.Materials),
        Steps = ListOf(p + "/Step", a.Steps, l.Steps, r.Steps, s => s.Id, StepFields),
        Goals = ListOf(p + "/Ziel", a.Goals, l.Goals, r.Goals, g => g.Id, (path, b, x, y) =>
            Text(path, b, x, y) with
            {
                Individual = Pick(path + "/Individual", b.Individual, x.Individual, y.Individual),
                Step = Pick(path + "/Step", b.Step, x.Step, y.Step),
                Target = Pick(path + "/Zielobjekt", b.Target, x.Target, y.Target)
            })
    };

    internal Preset Apply(Project project, Preset incoming)
    {
        var a = project.Basis ?? project.Definition;
        var l = project.Definition;
        var r = Copies.Of(incoming);
        return Text("Vorlage", a, l, r) with
        {
            Instances = ListOf("Instanz", a.Instances, l.Instances, r.Instances, i => i.Id, Text),
            Roles = ListOf("Rolle", a.Roles, l.Roles, r.Roles, i => i.Id, Text,
                role => project.Bindings.Any(b => b.Role == role.Id)),
            Phases = ListOf("Phase", a.Phases, l.Phases, r.Phases, i => i.Id, PhaseFields)
        };
    }
}
