namespace ProjectTracker.Core;

public static class Coverage
{
    public static int? Percent(Demand d) => d.CoveragePercent is decimal value
        ? (int)decimal.Round(value,0,MidpointRounding.AwayFromZero) : null;

    public static string CountText(long? value) => value?.ToString() ?? "?";
    public static string PercentText(Demand d) => CountText(Percent(d))+" %";
    public static string Quantity(Demand d) => $"{CountText(d.Covered)} ({d.Completed}) / {d.Total}";
    public static string Caption(Demand d) => $"{Quantity(d)} · {PercentText(d)}";

    public static MaterialOrigin[] Trace(Balance balance, Project project, MaterialKey key) =>
        balance.Origins(project,key).GroupBy(o=>o.Phase.Instance)
            .SelectMany(group=>group).ToArray();
}
