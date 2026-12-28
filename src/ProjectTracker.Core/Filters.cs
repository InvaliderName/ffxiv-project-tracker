namespace ProjectTracker.Core;

public sealed class NumericFilter
{
    public int Mode, Value;
    public bool Matches(long? number) => Mode == 0 || number.HasValue && (Mode switch
    {
        1 => number == 0, 2 => number > 0, 3 => number == Value,
        4 => number < Value, 5 => number > Value, _ => false
    });
}
public sealed class Filters
{
    public string Name = "";
    public NumericFilter[] Numbers = [new(),new(),new(),new(),new(),new()];
    public bool Active => Name.Length > 0 || Numbers.Any(n => n.Mode != 0);
    public int Column;
    public bool Descending;
    public IEnumerable<Demand> Apply(Balance b,Func<uint,string> names)
    {
        // Keep the existing remaining / stock / missing criteria and add total and coverage.
        var rows = b.Total().Where(d => Search.Match(names(d.Key.Item),Name) &&
            Numbers[0].Matches(d.Remaining) && Numbers[1].Matches(b.Amount(d)) &&
            Numbers[2].Matches(d.Shortfall) && Numbers[3].Matches(d.Total) &&
            Numbers[4].Matches(d.Covered) && Numbers[5].Matches(Coverage.Percent(d)));
        IComparable? Value(Demand d) => Column switch
        {
            1 => d.Remaining, 2 => b.Amount(d), 3 => d.Shortfall, 4 => d.Total,
            5 => d.Covered, 6 => d.CoveragePercent, _ => names(d.Key.Item)
        };
        return Descending ? rows.OrderByDescending(Value) : rows.OrderBy(Value);
    }
}

public static class Search
{
    public static bool Match(string name,string pattern)
    {
        if (!pattern.Contains('*')) return name.Contains(pattern,StringComparison.OrdinalIgnoreCase);
        int start=0;
        var tokens=pattern.Split('*');
        for (int i=0;i<tokens.Length;i++)
        {
            var token=tokens[i];
            if (token.Length==0) continue;
            if (i==tokens.Length-1) return name.Length-token.Length>=start && name.EndsWith(token,StringComparison.OrdinalIgnoreCase);
            int found=name.IndexOf(token,start,StringComparison.OrdinalIgnoreCase);
            if (found<0 || i==0 && found!=0) return false;
            start=found+token.Length;
        }
        return true;
    }
}
