namespace ProjectTracker.Core;

public record ScopeChange(Node Owner, IScopedRequirement? Before, IScopedRequirement? After, bool Excluded);

// A plan is short-lived and belongs to a single, blocked editor draft.
public sealed class RequirementPlan
{
    private readonly List<Action> writes = [];
    public List<ScopeChange> Changes { get; } = [];
    public bool NeedsConfirmation => Changes.Count != 0;
    internal void Write(Action write) => writes.Add(write);
    public void Apply(bool confirmed = false)
    {
        if (NeedsConfirmation && !confirmed) throw new InvalidOperationException("Review group changes");
        foreach (var write in writes) write();
        writes.Clear();
    }
}

public sealed partial class Structure
{
    public void MaterialChange(Node n, MaterialKey key, Material? value) =>
        PlanMaterial(n,key,value).Apply();

    public RequirementPlan PlanMaterial(Node n, MaterialKey key, Material? value)
    {
        var plan = new RequirementPlan();
        var original = Lines(n).Find(x=>x.Key==key);
        bool individual = value?.Individual ?? original?.Individual ?? false;
        bool reconnect = original?.Individual == true && !individual && value != null;
        IEnumerable<Node> targets = individual ? [n] : Peers(n);
        HashSet<Guid> excluded = [];
        HashSet<Guid> addTo = [];
        foreach (var peer in targets)
        {
            var list = Lines(peer);
            var prior = list.Find(x=>x.Key==key);
            var collision = value != null && value.Key != key ? list.Find(x=>x.Key==value.Key) : null;
            if (peer.Id==n.Id && collision!=null) throw new InvalidOperationException("Quality already present");
            if (peer.Id!=n.Id && (prior?.Individual==true || collision!=null))
            {
                if (peer is Step skip) excluded.Add(Owner(skip).Id);
                if (original==null || reconnect || collision!=null)
                    plan.Changes.Add(new(peer,collision??prior,value,true));
                continue;
            }
            if (peer.Id!=n.Id && (reconnect || original==null && prior!=null) && prior!=value)
                plan.Changes.Add(new(peer,prior,value,false));
            plan.Write(()=>
            {
                int i=list.FindIndex(x=>x.Key==key);
                if (value==null) { if(i>=0) list.RemoveAt(i); }
                else if (i<0) list.Add(value);
                else list[i]=value;
            });
            if (value==null || peer is not Step step) continue;
            var phase=Owner(step);
            if (phase.Materials.Any(x=>x.Key==value.Key)) continue;
            if (individual) addTo.Add(phase.Id);
            else foreach (var owner in Peers(phase)) addTo.Add(owner.Id);
        }
        // Never update an existing phase quantity. Validation owns oversubscription.
        if (value!=null)
            foreach (var phase in draft.Phases.Where(p=>addTo.Contains(p.Id) && !excluded.Contains(p.Id)))
                plan.Write(()=> { if(!phase.Materials.Any(x=>x.Key==value.Key)) phase.Materials.Add(value); });
        return plan;
    }

    private static bool SameGoal(Requirement a, Requirement b) =>
        a.Target.Kind==b.Target.Kind && a.Target.Row==b.Target.Row && a.Target.Role==b.Target.Role;

    public void GoalChange(Node n, Requirement? old, Requirement? value) => PlanGoal(n,old,value).Apply();

    public RequirementPlan PlanGoal(Node n, Requirement? old, Requirement? value)
    {
        var plan = new RequirementPlan();
        bool individual = value?.Individual ?? old?.Individual ?? false;
        bool reconnect = old?.Individual==true && !individual && value!=null;
        var link = old?.Link ?? Guid.NewGuid();
        IEnumerable<Node> targets = individual ? [n] : Peers(n);
        foreach (var peer in targets)
        {
            var goals=Goals(peer);
            var prior=peer.Id==n.Id ? old : goals.SingleOrDefault(g=>g.Link==link);
            if (peer.Id!=n.Id && prior==null && old!=null)
            {
                var candidates=goals.Where(g=>g.Target==old.Target ||
                    reconnect && SameGoal(g,old)).ToArray();
                if (candidates.Length>1) throw new InvalidOperationException("Ambiguous target");
                prior=candidates.SingleOrDefault();
            }
            var local=peer.Id==n.Id ? null : goals.Find(g=>g.Individual &&
                (g==prior || value!=null && SameGoal(g,value)));
            if (local!=null)
            {
                if (old==null || reconnect || prior!=local) plan.Changes.Add(new(peer,local,value,true));
                continue;
            }
            var next=value==null ? null : value with { Id=prior?.Id??Guid.NewGuid(), Link=link, Step=(peer as Step)?.Id };
            if (peer.Id!=n.Id && reconnect && prior!=next) plan.Changes.Add(new(peer,prior,next,false));
            var owner=peer as Phase ?? Owner((Step)peer);
            plan.Write(()=>
            {
                int index=owner.Goals.FindIndex(g=>g.Id==prior?.Id);
                if (next==null) { if(index>=0) owner.Goals.RemoveAt(index); }
                else if(index>=0) owner.Goals[index]=next;
                else owner.Goals.Add(next);
            });
        }
        return plan;
    }
}
