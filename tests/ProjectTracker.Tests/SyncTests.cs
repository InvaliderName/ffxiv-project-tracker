using ProjectTracker.Core;

internal static class SyncTests
{
    public static void Run(string root, Action<bool,string> check)
    {
        var d = Structure.Empty("Relics");
        var t = new Structure(d);
        var a = d.Instances[0];
        var b = new Instance { Name = "WAR" };
        d.Instances.Add(b);
        var group = Guid.NewGuid();
        t.Join(a, group);
        t.Join(b, group);
        t.EditText(a, "PLD", "Shield");
        check(b.Name == "WAR" && b.Description == "", "instance text stays local");
        var p = (Phase)t.Add(a, "Z");
        var q = d.Phases.Last();
        var s = (Step)t.Add(p, "W");
        var u = q.Steps.Single();
        var identity = (q.Id,q.Link,q.Group,u.Id,u.Link,u.Group);
        t.EditText(p, "Zodiac");
        t.EditText(p, description:"First");
        t.EditText(s, "Weapon + Materia", "Base");
        check(q.Name == "Zodiac" && q.Description == "First", "phase text follows group");
        check(u.Name == s.Name && u.Description == "Base", "step text follows group");
        check(identity == (q.Id,q.Link,q.Group,u.Id,u.Link,u.Group), "rename retains mapping");
        t.Join(u,null);
        t.EditText(u,"Other");
        t.Join(u,s.Group);
        check(s.Name != u.Name, "joining has no retroactive text edit");
        t.EditText(s,description:"Next");
        check(u.Name == "Other" && u.Description == "Next", "only edited field propagates");
    }
}
