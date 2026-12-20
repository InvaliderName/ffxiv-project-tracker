using System.Text.Json;

namespace ProjectTracker.Core;

// Target is the owning foreign key. In schema 2 there are no shared phase rows.
public sealed class Structure(Preset draft)
{
    public static Preset Empty(string name) => new() { Schema = 2, Name = name, Instances = [new() { Name = "Default" }] };
    public IEnumerable<Node> Nodes => draft.Instances.Cast<Node>().Concat(draft.Phases).Concat(draft.Phases.SelectMany(p => p.Steps));
    public IEnumerable<Node> Children(Node n) => n switch
    {
        Instance => draft.Phases.Where(p => p.Target == n.Id),
        Phase p => p.Steps,
        _ => []
    };
    public Phase Owner(Step s) => draft.Phases.Single(p => p.Steps.Any(x => x.Id == s.Id));
    public IEnumerable<Node> Peers(Node n) => Nodes.Where(x => x.Id == n.Id || n.Group != null && x.Group == n.Group && n.GetType() == x.GetType());
    // The node group owns the text. Parent-child links only control structure.
    public void EditText(Node node, string? name = null, string? description = null)
    {
        IEnumerable<Node> targets = node is Instance ? [node] : Peers(node);
        foreach (var target in targets)
        {
            if (name != null) target.Name = name;
            if (description != null) target.Description = description;
        }
    }

    public static IEnumerable<string> Validate(Preset d)
    {
        var tree = new Structure(d);
        if (d.Instances.Count == 0) yield return "Add an instance.";
        foreach (var p in d.Phases)
            if (p.Once || p.Target == null) yield return p.Name + ": missing owner";
        foreach (var g in tree.Nodes.Where(n => n.Group != null).GroupBy(n => n.Group))
            if (g.Key == Guid.Empty || g.Select(n => n.GetType()).Distinct().Count() > 1)
                yield return "Invalid synchronization group";
        foreach (var n in tree.Nodes)
            if (tree.Children(n).Where(c => c.Link.HasValue).GroupBy(x => x.Link).Any(g => g.Count() > 1))
                yield return n.Name + ": ambiguous mapping";
    }

    public static void RenumberGroups(Preset d)
    {
        Dictionary<Guid, Guid> map = [];
        Guid? Fresh(Guid? id) => id is Guid key ? map.TryGetValue(key, out var value) ? value : map[key] = Guid.NewGuid() : null;
        foreach (var n in new Structure(d).Nodes.Concat(d.Phases.SelectMany(x=>x.Goals)))
        {
            n.Group = Fresh(n.Group);
            n.Link = Fresh(n.Link);
        }
    }

    public void Join(Node n, Guid? group, bool move = false)
    {
        if (n.Group == group) return;
        if (n.Group != null && group != null && !move) throw new InvalidOperationException("Confirm move first.");
        if (group.HasValue && Nodes.Any(x => x.Group == group && x.GetType() != n.GetType()))
            throw new InvalidOperationException("Wrong group type.");
        n.Group = group;
        foreach (var child in Children(n)) child.Link = null;
        if (!group.HasValue) return;
        var parents = Peers(n).ToArray();
        foreach (var byName in parents.SelectMany(Children).GroupBy(x => x.Name.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            if (byName.Count() < 2 || parents.Any(p => Children(p).IntersectBy(byName.Select(x => x.Id), x => x.Id).Count() > 1)) continue;
            var links = byName.Where(x => x.Link.HasValue).Select(x => x.Link).Distinct().ToArray();
            if (links.Length > 1) continue;
            var link = links.FirstOrDefault() ?? Guid.NewGuid();
            if (parents.Any(p => Children(p).Any(x => x.Link == link) && Children(p).Any(x => byName.Contains(x) && x.Link != link))) continue;
            foreach (var child in byName) child.Link = link;
        }
    }

    public Node Add(Node parent, string name, Node? template = null)
    {
        var peers = Peers(parent).ToArray();
        Guid? group = parent.Group.HasValue ? Guid.NewGuid() : null;
        Guid? link = parent.Group.HasValue ? Guid.NewGuid() : null;
        Node? first = null;
        foreach (var peer in peers)
        {
            Node added;
            if (peer is Instance i)
            {
                var p = new Phase { Name = name, Target = i.Id };
                draft.Phases.Add(p);
                added = p;
            }
            else
            {
                var s = new Step { Name = name };
                ((Phase)peer).Steps.Add(s);
                added = s;
            }
            added.Link = link;
            added.Group = group;
            if (peer.Id == parent.Id) first = added;
        }
        if (template != null) CopyInto(template, first!, true);
        return first!;
    }

    public Instance Duplicate(Instance source)
    {
        var copy = new Instance { Name = source.Name + " (copy)", Description = source.Description, Automatic = source.Automatic };
        draft.Instances.Add(copy);
        foreach (var child in Children(source).ToArray()) Add(copy, child.Name, child);
        return copy;
    }

    public void Remove(Node parent, Node child)
    {
        foreach (var peer in Peers(parent).ToArray())
        {
            var match = Children(peer).SingleOrDefault(x => x.Id == child.Id || child.Link.HasValue && x.Link == child.Link);
            if (match is Phase p) draft.Phases.Remove(p);
            if (match is Step s && peer is Phase phase)
            {
                phase.Steps.Remove(s);
                phase.Goals.RemoveAll(g => g.Step == s.Id);
            }
        }
    }
    public void DeleteInstance(Instance i)
    {
        draft.Phases.RemoveAll(p => p.Target == i.Id);
        draft.Instances.Remove(i);
    }

    public void Move(Node parent, Node child, int offset)
    {
        var ordered = Children(parent).ToList();
        var index = ordered.FindIndex(x => x.Id == child.Id);
        if (index + offset < 0 || index + offset >= ordered.Count) return;
        ordered.RemoveAt(index);
        ordered.Insert(index + offset, child);
        foreach (var peer in Peers(parent).ToArray())
        {
            var list = Children(peer).ToList();
            if (parent.Id == peer.Id) list = ordered;
            else
            {
                var matches = ordered.Where(a => a.Link.HasValue)
                    .SelectMany(a => list.Where(b => b.Link == a.Link)).ToArray();
                var queue = new Queue<Node>(matches);
                for (int j = 0; j < list.Count; j++)
                    if (matches.Any(x => x.Id == list[j].Id)) list[j] = queue.Dequeue();
            }
            if (peer is Phase phase) { phase.Steps.Clear(); phase.Steps.AddRange(list.Cast<Step>()); }
            else
            {
                int j = 0;
                for (int k = 0; k < draft.Phases.Count; k++)
                    if (draft.Phases[k].Target == peer.Id) draft.Phases[k] = (Phase)list[j++];
            }
        }
    }

    public List<Requirement> Goals(Node n) => n is Phase p ? p.Goals.Where(g => g.Step == null).ToList()
        : Owner((Step)n).Goals.Where(g => g.Step == n.Id).ToList();
    public static List<Material> Lines(Node n) => n is Phase p ? p.Materials : ((Step)n).Materials;

    public void MaterialChange(Node n, MaterialKey key, Material? value)
    {
        foreach (var peer in Peers(n).ToArray())
        {
            var list = Lines(peer);
            var index = list.FindIndex(x => x.Key == key);
            if (value == null) { if (index >= 0) list.RemoveAt(index); continue; }
            if (index >= 0) list[index] = value;
            else list.Add(value);
            if (peer is Step s && !Owner(s).Materials.Any(m => m.Key == value.Key))
                foreach (var target in Peers(Owner(s)).Cast<Phase>())
                    if (!target.Materials.Any(m => m.Key == value.Key)) target.Materials.Add(value);
        }
    }

    public void GoalChange(Node n, Requirement? old, Requirement? value)
    {
        var peers = Peers(n).ToArray();
        var link = old?.Link ?? Guid.NewGuid();
        var matches = peers.Select(peer =>
        {
            var found = old == null ? null : Goals(peer).SingleOrDefault(g => g.Id == old.Id || old.Link != null && g.Link == old.Link);
            if (old != null && found == null)
            {
                var candidates = Goals(peer).Where(g => g.Target == old.Target).ToArray();
                if (candidates.Length > 1) throw new InvalidOperationException("Ambiguous target");
                found = candidates.SingleOrDefault();
            }
            return (peer, found);
        }).ToArray();
        foreach (var (peer, found) in matches)
        {
            var phase = peer as Phase ?? Owner((Step)peer);
            if (found != null) phase.Goals.Remove(found);
            if (value != null) phase.Goals.Add(value with { Id = found?.Id ?? Guid.NewGuid(), Link = link, Step = peer is Step ? peer.Id : null });
        }
    }

    private void CopyInto(Node source, Node target, bool recursive)
    {
        foreach (var dest in Peers(target).ToArray())
        {
            dest.Description = source.Description;
            dest.Automatic = source.Automatic;
            if (dest is Step step) step.Manual = ((Step)source).Manual;
            Lines(dest).Clear();
            Lines(dest).AddRange(Lines(source));
            var phase = dest as Phase ?? Owner((Step)dest);
            var prior = Goals(dest);
            phase.Goals.RemoveAll(g => prior.Contains(g));
            foreach (var goal in Goals(source))
            {
                var same = prior.Find(g => g.Target == goal.Target);
                if (same != null) prior.Remove(same);
                phase.Goals.Add(goal with { Id = same?.Id ?? Guid.NewGuid(), Step = dest is Step ? dest.Id : null });
            }
            if (dest is Step)
                foreach (var m in Lines(dest))
                    if (!phase.Materials.Any(x => x.Key == m.Key)) phase.Materials.Add(m);
        }
        if (target is Step)
            foreach (var peer in Peers(target).Cast<Step>())
                foreach (var item in peer.Materials)
                    foreach (var owner in Peers(Owner(peer)).Cast<Phase>())
                        if (!owner.Materials.Any(x=>x.Key==item.Key)) owner.Materials.Add(item);
        if (recursive)
            foreach (var child in Children(source).ToArray()) Add(target, child.Name, child);
    }

    private string Content(Node node) => JsonSerializer.Serialize(new
    {
        node.Automatic, node.Description, Manual = (node as Step)?.Manual,
        Materials = Lines(node), Targets = Goals(node).Select(g => new { g.Target, g.Name, g.Description, g.Automatic })
    });

    public Fusion Preview(Guid member, IReadOnlyDictionary<Guid, Guid>? resolutions = null)
    {
        var copy = Copies.Of(draft);
        var tree = new Structure(copy);
        var result = new Fusion(copy, [], []);
        var root = tree.Nodes.Single(n => n.Id == member);
        if (root.Group == null) throw new InvalidOperationException("Choose a group");
        void Combine(Node[] items, string path)
        {
            if (items[0] is not Instance)
            {
                if (items.Any(x => x.Group != null && tree.Peers(x).Any(y => !items.Any(i => i.Id == y.Id))))
                    throw new InvalidOperationException("Detach overlapping child groups before merging.");
                var group = items[0].Group ?? Guid.NewGuid();
                foreach (var x in items) x.Group = group;
                if (items.Select(tree.Content).Distinct().Count() > 1)
                {
                    var winner = resolutions != null && resolutions.TryGetValue(items[0].Id, out var key)
                        ? items.SingleOrDefault(x => x.Id == key) : null;
                    if (winner == null) result.Conflicts.Add(new(path, items.Select(x => (x.Id, tree.Content(x))).ToArray()));
                    else
                    {
                        foreach (var item in items) item.Group = null;
                        foreach (var x in items.Where(x => x != winner)) tree.CopyInto(winner, x, false);
                        foreach (var item in items) item.Group = group;
                    }
                }
            }
            var children = items.SelectMany(tree.Children).ToArray();
            // Prefer a stable correspondence over names. A new child can join only
            // if its name identifies one existing correspondence without ambiguity.
            var known = children.Where(c=>c.Link.HasValue)
                .ToLookup(c=>c.Name.Trim(),StringComparer.OrdinalIgnoreCase);
            Guid? Correspondence(Node child)
            {
                if(child.Link.HasValue) return child.Link;
                var links = known[child.Name.Trim()].Select(c=>c.Link).Distinct().ToArray();
                if(links.Length>1) throw new InvalidOperationException("Ambiguous mapping: "+child.Name);
                return links.SingleOrDefault();
            }
            foreach (var set in children.GroupBy(x => Correspondence(x)?.ToString("N") ?? "name:"+x.Name.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                var linked = new List<Node>();
                var link = set.Select(c=>c.Link).FirstOrDefault(id=>id.HasValue) ?? Guid.NewGuid();
                var label = set.First().Name;
                foreach (var item in items)
                {
                    var matches = tree.Children(item).Where(x => set.Any(y => y.Id == x.Id)).ToList();
                    if (matches.Count > 1) throw new InvalidOperationException("Ambiguous name: " + label);
                    var child = matches.SingleOrDefault();
                    if (child == null)
                    {
                        result.Changes.Add($"{path} / {item.Name}: + {label}");
                        var old = item.Group;
                        item.Group = null;
                        child = tree.Add(item, label, set.First());
                        item.Group = old;
                    }
                    child.Link = link;
                    linked.Add(child);
                }
                result.Changes.Add($"{path} / {label}: link {linked.Count}");
                Combine(linked.ToArray(), path + "/" + label);
            }
        }
        Combine(tree.Peers(root).ToArray(), root.Name);
        return result;
    }

    public static bool Equivalent(Preset a, Preset b)
    {
        string Canonical(Preset d)
        {
            var ids = new Dictionary<Guid,int>();
            int? Map(Guid? id) => id is Guid key ? ids.TryGetValue(key, out var v) ? v : ids[key] = ids.Count : null;
            object Fields(Node n) => new { n.Name, n.Description, n.Automatic, Group = Map(n.Group), Link = Map(n.Link) };
            var tree = new Structure(d);
            object Requirements(Node n) => new { Materials = Lines(n), Goals = tree.Goals(n).Select(g =>
                new { g.Name, g.Description, g.Automatic, g.Target.Kind, g.Target.Row, g.Target.Minimum, Role = Map(g.Target.Role) }) };
            return JsonSerializer.Serialize(new { d.Description, d.Automatic,
                Roles = d.Roles.Select(r => new { Id = Map(r.Id), r.Name, r.Description }),
                Instances = d.Instances.Select(i => new { Instance = Fields(i),
                    Phases = tree.Children(i).Cast<Phase>().Select(p => new { Phase = Fields(p), Lines = Requirements(p),
                        Steps = p.Steps.Select(s => new { Step = Fields(s), s.Manual, Lines = Requirements(s) }) }) }) });
        }
        return Canonical(a) == Canonical(b);
    }
}
public record Fusion(Preset Draft, List<string> Changes, List<FusionConflict> Conflicts);
public record FusionConflict(string Path, (Guid Id, string Summary)[] Options);
