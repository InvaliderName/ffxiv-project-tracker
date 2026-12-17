namespace ProjectTracker.Core;

public record Bounds(float X,float Y,float Width,float Height);
public record Folder(Guid Id,string Name);
public sealed class Layout
{
    public Dictionary<string,Bounds> Geometry { get; set; } = [];
    public List<Folder> Folders { get; set; } = [];
    public Dictionary<Guid,Guid> InFolder { get; set; } = [];
    public List<Guid> Windows { get; set; } = [];
    public Dictionary<Guid,Dictionary<Guid,bool>> Expanded { get; set; } = [];
    public void Move(Folder folder,int offset)
    {
        int i = Folders.IndexOf(folder);
        if (i < 0 || i+offset < 0 || i+offset >= Folders.Count) return;
        Folders.RemoveAt(i);
        Folders.Insert(i+offset,folder);
    }
    public void Remove(Folder folder)
    {
        foreach (var id in InFolder.Where(x=>x.Value==folder.Id).Select(x=>x.Key).ToArray()) InFolder.Remove(id);
        Folders.Remove(folder);
    }
    public IEnumerable<Guid> Restore(IEnumerable<Guid> ids,bool enabled) => enabled ? Windows.Intersect(ids) : [];
    private static void Validate(Layout l)
    {
        if (l.Folders.DistinctBy(f=>f.Id).Count()!=l.Folders.Count ||
            l.InFolder.Values.Any(id=>!l.Folders.Any(f=>f.Id==id))) throw new InvalidDataException("Invalid folders");
    }
    private static string FileFor(string root,ulong id) => Path.Combine(root,$"layout-{id}.json");
    public static Layout Load(string root,ulong id) => File.Exists(FileFor(root,id)) ? Storage.Read<Layout>(FileFor(root,id),Validate) : new();
    public void Save(string root,ulong id) => Storage.Write(FileFor(root,id),this,Validate);
}
