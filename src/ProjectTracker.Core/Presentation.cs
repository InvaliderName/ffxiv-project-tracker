namespace ProjectTracker.Core;

public enum ViewMode { Hybrid, Hierarchy, Sections }

public static class Presentation
{
    public static bool German(string client) => client == "German";
    public static string Local(bool german, string english, string deutsch) => german ? deutsch : english;
    public static ViewMode LayoutOrDefault(ViewMode mode) => Enum.IsDefined(mode) ? mode : ViewMode.Hybrid;
}
