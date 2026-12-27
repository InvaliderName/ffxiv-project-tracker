namespace ProjectTracker.Core;

public record MatrixRow(Node Element, string Parent)
{
    public string? InstanceName { get; init; }
    public string Path => Parent.Length == 0 ? Element.Name : Parent + " › " + Element.Name;
}

// Dialog-local column order. No display number is persisted into a project.
public sealed class MatrixModel
{
    // One session-wide creation order. Independent matrices still number only their own columns.
    private readonly Dictionary<Guid,int> order;
    public MatrixModel(Dictionary<Guid,int>? order = null) => this.order=order??[];
    private void Register(Guid id)
    {
        if(order.TryAdd(id,order.Count) || groups.Count==0 || order[groups[^1]]<order[id]) groups.Add(id);
        else groups.Insert(groups.FindIndex(x=>order[x]>order[id]),id);
    }
    private readonly List<Guid> groups = [];
    public IReadOnlyList<Guid> Groups => groups;
    public string Label(Guid id) => "G" + (groups.IndexOf(id) + 1);
    public Guid Add()
    {
        Guid id = Guid.NewGuid();
        Register(id);
        return id;
    }
    public void Delete(Structure tree, IEnumerable<MatrixRow> rows, Guid id)
    {
        foreach (var row in rows.Where(r => r.Element.Group == id))
            tree.Join(row.Element,null);
        groups.Remove(id);
    }
    public MatrixRow[] Rows<T>(Preset data, bool byGroup) where T:Node
    {
        var rows = StructureRows<T>(data).ToArray();
        foreach (var row in rows)
            if (row.Element.Group is Guid id && !groups.Contains(id)) Register(id);
        if (!byGroup) return rows;
        var order = groups.Select((id,i)=>(id,i)).ToDictionary(x=>x.id,x=>x.i);
        return rows.OrderBy(r=>r.Element.Group is Guid id ? order[id] : int.MaxValue).ToArray();
    }
    public static IEnumerable<MatrixRow> StructureRows<T>(Preset data) where T:Node
    {
        var phases = data.Phases.ToLookup(x=>x.Target);
        foreach (var i in data.Instances)
        {
            if (typeof(T)==typeof(Instance)) { yield return new(i,""); continue; }
            foreach (var p in phases[i.Id])
            {
                if (typeof(T)==typeof(Phase)) yield return new(p,i.Name){InstanceName=i.Name};
                else foreach (var s in p.Steps) yield return new(s,i.Name+" › "+p.Name){InstanceName=i.Name};
            }
        }
    }

    public static Dictionary<Guid,string> Labels(Preset data, Dictionary<Guid,int>? order=null)
    {
        Dictionary<Guid,string> result=[];
        void Append<T>() where T:Node
        {
            var model=new MatrixModel(order);
            model.Rows<T>(data,false);
            foreach(var id in model.Groups) result[id]=model.Label(id);
        }
        Append<Instance>();
        Append<Phase>();
        Append<Step>();
        return result;
    }

    public static float NameWidth(float available,float unit) => Math.Min(30*unit,available*.55f);
    public static float ColumnWidth(float unit) => 4*unit;

    // Share space among expanded tables, returning unused height from short tables.
    public static float[] Heights(float[] desired, float available, float minimum)
    {
        float[] result = new float[desired.Length];
        int left = desired.Count(x=>x>0);
        foreach (int i in Enumerable.Range(0,desired.Length).Where(i=>desired[i]>0).OrderBy(i=>desired[i]))
        {
            result[i] = Math.Min(desired[i],Math.Max(minimum,available/left));
            available-=result[i];
            left--;
        }
        return result;
    }
}
