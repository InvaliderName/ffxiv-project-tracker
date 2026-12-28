namespace ProjectTracker.Core;

public record Bounds(float X,float Y,float Width,float Height);
public record Folder(Guid Id,string Name);
public sealed class Layout
{
    public Dictionary<string,Bounds> Geometry { get; set; } = [];
    public List<Folder> Folders { get; set; } = [];
    public Dictionary<Guid,Guid> InFolder { get; set; } = [];
    // Missing in older layouts. Only explicit reordering overrides alphabetical order.
    public List<Guid> EntryOrder { get; set; } = [];
    public HashSet<Guid> Collapsed { get; set; } = [];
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
        Collapsed.Remove(folder.Id);
    }
    public Guid[] Ordered(IEnumerable<Guid> entries,Func<Guid,string> name)
    {
        if(EntryOrder.Count==0)return entries.OrderBy(name).ToArray();
        var remaining=entries.ToHashSet();
        return EntryOrder.Where(remaining.Remove).ToArray().Concat(remaining.OrderBy(name)).ToArray();
    }
    public bool Place(Guid id,Guid folder)
    {
        if(id==Guid.Empty)return false;
        if(folder==Guid.Empty)return InFolder.Remove(id);
        if(!Folders.Any(f=>f.Id==folder))return false;
        InFolder[id]=folder;
        Collapsed.Remove(folder);
        return true;
    }
    public bool Reorder(Guid id,Guid target,bool after,IReadOnlyList<Guid> visible)
    {
        if(id==target||!visible.Contains(id)||!visible.Contains(target))return false;
        var order=visible.Concat(EntryOrder).Distinct().ToList();
        order.Remove(id);
        order.Insert(order.IndexOf(target)+(after?1:0),id);
        Place(id,InFolder.GetValueOrDefault(target));
        EntryOrder=order;
        return true;
    }
    public bool ReorderFolder(Guid id,Guid target,bool after)
    {
        var source=Folders.Find(f=>f.Id==id);
        if(source==null || id==target || !Folders.Any(f=>f.Id==target))return false;
        Folders.Remove(source);
        Folders.Insert(Folders.FindIndex(f=>f.Id==target)+(after?1:0),source);
        return true;
    }
    public void Forget(Guid id)
    {
        EntryOrder.Remove(id);
        InFolder.Remove(id);
        Expanded.Remove(id);
    }
    public IEnumerable<Guid> Restore(IEnumerable<Guid> ids,bool enabled) => enabled ? Windows.Intersect(ids) : [];
    private static void Validate(Layout l)
    {
        if (l.EntryOrder==null || l.Collapsed==null || l.Folders.DistinctBy(f=>f.Id).Count()!=l.Folders.Count ||
            l.InFolder.Values.Any(id=>!l.Folders.Any(f=>f.Id==id))) throw new InvalidDataException("Invalid folders");
    }
    private static string FileFor(string root,ulong id) => Path.Combine(root,$"layout-{id}.json");
    public static Layout Load(string root,ulong id) => File.Exists(FileFor(root,id)) ? Storage.Read<Layout>(FileFor(root,id),Validate) : new();
    public void Save(string root,ulong id) => Storage.Write(FileFor(root,id),this,Validate);
}
