using System.Text.Json;

namespace ProjectTracker.Core;

public sealed class Cache(string folder)
{
    private string PathFor(ulong id) => Path.Combine(folder, $"inventory-{id}.json");

    public Snapshot? Load(ulong id)
    {
        var path = PathFor(id);
        if (!File.Exists(path) && !File.Exists(path + ".bak")) return null;
        try { return Read(path, id); }
        catch (Exception ex) when (ex is InvalidDataException or JsonException or OverflowException or FileNotFoundException)
        {
            if (!File.Exists(path + ".bak")) throw;
            var recovered = Read(path + ".bak", id);
            if (File.Exists(path)) File.Move(path, path + "." + Guid.NewGuid().ToString("N") + ".bak");
            File.Copy(path + ".bak", path);
            return recovered;
        }
    }

    private static Snapshot Read(string path, ulong id)
    {
        var data = JsonSerializer.Deserialize<Snapshot>(File.ReadAllBytes(path))
            ?? throw new InvalidDataException("Leere Cache-Datei.");
        data.Validate(id);
        return data;
    }

    public void Save(ulong id, Snapshot data)
    {
        data.Validate(id);
        Directory.CreateDirectory(folder);
        var path = PathFor(id);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temp, JsonSerializer.SerializeToUtf8Bytes(data));
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
        }
        finally { File.Delete(temp); }
    }
}

public sealed class InventorySession(Cache cache)
{
    public ulong Character { get; private set; }
    public Snapshot? Data { get; private set; }
    public bool Current { get; private set; }
    public string Status => Data == null ? "—" : Current ? "Current" : "Cached";

    public void Switch(ulong id)
    {
        Current = false;
        Data = null;
        Character = id;
        if (id != 0) Data = cache.Load(id);
    }

    public void Disconnect() => Current = false;

    public void Refresh(Func<Snapshot?, Snapshot> query)
    {
        Current = false;
        var next = query(Data);
        cache.Save(Character, next);
        Data = next;
        Current = true;
    }
}
