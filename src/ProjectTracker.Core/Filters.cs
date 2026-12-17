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
    public NumericFilter[] Numbers = [new(),new(),new()];
    public bool Active => Name.Length > 0 || Numbers.Any(n => n.Mode != 0);
    public int Column;
    public bool Descending;
    public IEnumerable<Demand> Apply(Balance b,Func<uint,string> names)
    {
        var rows = b.Total().Where(d => names(d.Key.Item).Contains(Name,StringComparison.OrdinalIgnoreCase) &&
            Numbers[0].Matches(d.Remaining) && Numbers[1].Matches(b.Amount(d)) && Numbers[2].Matches(d.Missing));
        IComparable? Value(Demand d) => Column switch { 1=>d.Remaining,2=>b.Amount(d),3=>d.Missing,_=>names(d.Key.Item) };
        return Descending ? rows.OrderByDescending(Value) : rows.OrderBy(Value);
    }
}
