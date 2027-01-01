using System.Security.Cryptography;
using System.Text.Json;

namespace ProjectTracker.Core;

// No implicit rollback: a damaged record must not silently become an older or empty project.
internal static class Storage
{
    private static readonly JsonSerializerOptions Strict = new()
    {
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };
    private sealed record Envelope(int Schema, string Hash, JsonElement Data);

    public static IEnumerable<Guid> Ids(string directory)
    {
        if (!Directory.Exists(directory)) return [];
        return Directory.EnumerateFiles(directory, "*.json").Concat(Directory.EnumerateFiles(directory, "*.json.bak"))
            .Select(f => Path.GetFileName(f).Split('.')[0])
            .Select(s => Guid.TryParseExact(s, "N", out var id) ? id : Guid.Empty)
            .Where(id => id != Guid.Empty).Distinct().Order().ToArray();
    }

    public static T Read<T>(string path, Action<T> validate)
    {
        try
        {
            var envelope = JsonSerializer.Deserialize<Envelope>(File.ReadAllBytes(path), Strict);
            if (envelope == null || envelope.Schema is not (1 or 2)) throw new InvalidDataException("Unbekanntes Speicherformat.");
            var hash = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(envelope.Data.GetRawText())));
            if (hash != envelope.Hash) throw new InvalidDataException("Prüfsumme ungültig.");
            var result = envelope.Data.Deserialize<T>(Strict) ?? throw new InvalidDataException("Leere Daten.");
            validate(result);
            return result;
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or InvalidOperationException or
            ArgumentException or NullReferenceException or OverflowException or FileNotFoundException)
        {
            throw new InvalidDataException($"Datei {Path.GetFileName(path)} nicht lesbar. Sicherung prüfen. Original bleibt erhalten.", ex);
        }
    }

    public static void Write<T>(string path, T data, Action<T> validate, string? backup = null)
    {
        validate(data);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var element = JsonSerializer.SerializeToElement(data);
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(element)));
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, new Envelope(2, hash, element));
                stream.Flush(true);
            }
            Read(temp, validate);
            if (File.Exists(path))
            {
                Read(path, validate);
                using var source = JsonDocument.Parse(File.ReadAllBytes(path));
                if (source.RootElement.GetProperty("Schema").GetInt32() == 1)
                    backup ??= "schema1";
            }
            if (backup != null)
            {
                var copy = path + "." + backup + "." + Guid.NewGuid().ToString("N") + ".bak";
                File.Copy(path, copy);
                Read(copy, validate);
            }
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
        }
        finally { File.Delete(temp); }
    }
}

public record SaveResult(Preset? Saved, IReadOnlyList<string> Errors);

public sealed class PresetStore(string root, Func<uint, bool>? knownItem = null)
{
    private readonly string directory = Path.Combine(root, "presets");
    private string FileFor(Guid id) => Path.Combine(directory, $"{id:N}.json");
    public IEnumerable<Guid> Ids => Storage.Ids(directory);

    private static void ValidateHistory(Guid id, List<Preset> history)
    {
        if (history.Count == 0) throw new InvalidDataException("Leere Versionsliste.");
        int version = 0;
        foreach (var p in history)
            if (p.Id != id || p.Version != ++version || p.Created == default || p.Modified == default ||
                Validation.Errors(p).Count != 0) throw new InvalidDataException("Ungültige Preset-Version.");
    }

    private List<Preset> History(Guid id) =>
        Storage.Read<List<Preset>>(FileFor(id), items => ValidateHistory(id, items));

    public Preset Load(Guid id, int? version = null)
    {
        var items = History(id);
        return version == null ? items[^1] : items.Single(x => x.Version == version);
    }

    public Preset Import(string text, Func<GoalTarget,bool>? knownGoal=null)
    {
        var source=PresetExchange.Decode(text);
        if(knownGoal!=null && source.Phases.SelectMany(p=>p.Goals).Any(g=>!g.IsTask && !knownGoal(g.Target)))
            throw new InvalidDataException("Unsupported requirement");
        var names=Ids.Select(id=>Load(id).Name.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        string name=source.Name;
        for(int suffix=2;names.Contains(name.Trim());suffix++)
        {
            var tail=$" ({suffix})";
            int length=Math.Min(source.Name.Length,1024-tail.Length);
            if(char.IsHighSurrogate(source.Name[length-1]))length--;
            name=source.Name[..length]+tail;
        }
        // Never save any identity supplied by the clipboard, even for an export from this installation.
        var result=Save(source.Duplicate(name));
        return result.Saved ?? throw new InvalidDataException("Invalid preset items");
    }

    public SaveResult Save(Preset draft)
    {
        var errors = Validation.Errors(draft, knownItem);
        if (errors.Count != 0) return new(null, errors);
        var path = FileFor(draft.Id);
        List<Preset> history = File.Exists(path) || File.Exists(path + ".bak") ? History(draft.Id) : [];
        if (draft.Version != history.Count) return new(null, ["Versionskonflikt. Preset erneut laden."]);
        var now = DateTimeOffset.UtcNow;
        var saved = Copies.Of(draft) with
        {
            Version = checked(draft.Version + 1), Created = history.FirstOrDefault()?.Created ?? now, Modified = now
        };
        history.Add(saved);
        Storage.Write(path, history, items => ValidateHistory(saved.Id, items), draft.Schema == 2 && history.Count > 1 ? "edit" : null);
        return new(saved, []);
    }

    public void Delete(Guid id, int expectedVersion)
    {
        if (Load(id).Version != expectedVersion) throw new InvalidOperationException("Versionskonflikt.");
        var file = FileFor(id);
        string folder = Path.Combine(directory, "deleted", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        if (File.Exists(file + ".bak")) File.Move(file + ".bak", Path.Combine(folder, $"{id:N}.bak"));
        File.Move(file, Path.Combine(folder, $"{id:N}.json"));
    }
}

public sealed class ProjectStore
{
    private readonly ulong character;
    private readonly string directory;
    private readonly PresetStore presets;
    public ProjectStore(string root, ulong character)
    {
        if (character == 0) throw new ArgumentOutOfRangeException(nameof(character));
        this.character = character;
        directory = Path.Combine(root, "projects", character.ToString(System.Globalization.CultureInfo.InvariantCulture));
        presets = new(root);
    }

    private string FileFor(Guid id) => Path.Combine(directory, $"{id:N}.json");
    public IEnumerable<Guid> Ids => Storage.Ids(directory);
    private void Validate(Project project, Guid id)
    {
        if (id != project.Id) throw new InvalidDataException("Projekt-ID passt nicht zur Datei.");
        project.Validate(character);
    }
    public Project Load(Guid id) => Storage.Read<Project>(FileFor(id), p => Validate(p, id));

    public Project Create(Guid preset, string name, IEnumerable<Guid>? selected = null)
    {
        var definition = presets.Load(preset);
        var selection = selected?.ToList() ?? definition.Instances.Select(i => i.Id).DefaultIfEmpty(Guid.Empty).ToList();
        return Commit(new Project { Character = character, Name = name, Definition = definition, Selected = selection });
    }

    public Project Start(Preset draft, string name, Preset? source = null, InventoryOptions? inventory = null)
    {
        var now = DateTimeOffset.UtcNow;
        if (source != null && (source.Id != draft.Id || source.Version != draft.Version))
            throw new InvalidOperationException("Preset mismatch");
        var definition = Copies.Of(draft) with { Version = source?.Version ?? 1, Created = source?.Created ?? now, Modified = now };
        return Commit(new Project { Character = character, Name = name, Definition = definition,
            Selected = definition.Instances.Select(i => i.Id).ToList(), Standalone = source == null,
            Basis = source == null ? null : Copies.Of(source), Inventory = Copies.Of(inventory ?? new()) });
    }

    public Project Duplicate(Project input)
    {
        var p = Latest(input);
        return Commit(p with { Id = Guid.NewGuid(), Name = p.Name + " (copy)", Revision = 0,
            Created = DateTimeOffset.UtcNow, Done = [], Rules = [], Status = ProjectStatus.Active });
    }

    public void Delete(Project input)
    {
        var p = Latest(input);
        var file = FileFor(p.Id);
        var dest = Path.Combine(directory, "deleted", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dest);
        if (File.Exists(file + ".bak")) File.Move(file + ".bak", Path.Combine(dest, "previous.bak"));
        File.Move(file, Path.Combine(dest, Path.GetFileName(file)));
    }

    private Project Commit(Project project, string? backup = null)
    {
        var saved = project with { Modified = DateTimeOffset.UtcNow, Revision = checked(project.Revision + 1) };
        Storage.Write(FileFor(saved.Id), saved, p => Validate(p, saved.Id), backup);
        return saved;
    }

    // Only copy editable fields onto a freshly read, character-bound record.
    private Project Latest(Project input)
    {
        if (input.Character != character) throw new InvalidOperationException("Falscher Charakter.");
        var current = Load(input.Id);
        if (input.Revision != current.Revision) throw new InvalidOperationException("Projekt wurde geändert. Neu laden.");
        return current;
    }

    public Project Save(Project input)
    {
        var stored = Latest(input);
        stored.Editable();
        if (input.Status != stored.Status) throw new InvalidOperationException("Status separat ändern.");
        return Commit(stored with { Name = input.Name, Inventory = Copies.Of(input.Inventory), Done = Copies.Of(input.Done), Rules = Copies.Of(input.Rules) });
    }

    // Persist the pair atomically. An absent pair is unknown, even when other items are known.
    public Project SetStock(Project input,uint item,StockPair? pair)
    {
        var stored=Latest(input);
        stored.Editable();
        if(!stored.Inventory.ManualStock || !stored.Definition.Phases.Any(p=>p.Materials.Any(m=>m.Item==item)))
            throw new InvalidOperationException("Manual stock unavailable");
        if(pair is {Nq:<0} or {Hq:<0})throw new ArgumentOutOfRangeException(nameof(pair));
        var counts=stored.Counts??[];
        if(pair==null)counts.Remove(item); else counts[item]=pair;
        return Commit(stored with {Counts=counts.Count==0?null:counts});
    }

    public Project ChangeStatus(Project input, ProjectStatus status) => Commit(Latest(input) with { Status = status });

    public Project Reset(Project input)
    {
        var project = Latest(input);
        project.Editable();
        return Commit(project with { Done = [], Rules = [] }, "reset");
    }

    public Migration PreviewEdit(Project input, Preset draft, List<Binding>? bindings = null, IEnumerable<Guid>? selected = null)
    {
        var current = Latest(input);
        current.Editable();
        return Migration.Plan(current, draft, selected, localBindings: bindings ?? current.Bindings);
    }

    public Project Edit(Project input, Preset draft, string name, List<Binding>? bindings = null, IEnumerable<Guid>? selected = null, InventoryOptions? inventory = null)
    {
        var plan = PreviewEdit(input, draft, bindings, selected);
        return Commit(plan.Result with { Name = name, Inventory = Copies.Of(inventory ?? plan.Result.Inventory) }, "edit");
    }

    public Migration Preview(Project input, int version, IEnumerable<Guid>? selected = null,
        IReadOnlyDictionary<string, Choice>? choices = null)
    {
        var project = Latest(input);
        if (project.Standalone) throw new InvalidOperationException("No preset");
        return Migration.Plan(project, presets.Load(project.Definition.Id, version), selected, choices);
    }

    public Project Upgrade(Project input, int version, IEnumerable<Guid>? selected = null,
        IReadOnlyDictionary<string, Choice>? choices = null)
    {
        var project = Latest(input);
        project.Editable();
        if (project.Standalone) throw new InvalidOperationException("No preset");
        var plan = Migration.Plan(project, presets.Load(project.Definition.Id, version), selected, choices);
        if (plan.Conflicts.Count != 0) throw new InvalidOperationException("Konflikte zuerst lösen.");
        return Commit(plan.Result, "migration");
    }
}
