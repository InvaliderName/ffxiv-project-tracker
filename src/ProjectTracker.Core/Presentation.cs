namespace ProjectTracker.Core;

public enum ViewMode { Hybrid, Hierarchy, Sections }

public static class Presentation
{
    public static bool German(string client) => client == "German";
    public static string Local(bool german, string english, string deutsch) => german ? deutsch : english;
    public static ViewMode LayoutOrDefault(ViewMode mode) => Enum.IsDefined(mode) ? mode : ViewMode.Hybrid;
    public static (string Quantity,string Missing,double? Ratio) Stock(Demand d,bool german)
    {
        if(d.Credited==null) return ($"?/{d.Remaining}","(?)",null);
        return ($"{d.Credited}/{d.Remaining}",$"({d.Missing})",d.Remaining==0?1:Math.Clamp((double)d.Credited.Value/d.Remaining,0,1));
    }
}
