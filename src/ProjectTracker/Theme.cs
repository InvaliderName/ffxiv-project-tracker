using System.Numerics;
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private static bool german; public static void SetLanguage(string language) => german=Presentation.German(language);
    internal static string Word(string key)=>Words.Get(key,german);
    private static Vector4 Hex(int rgb) => new((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,1);
    private static readonly Vector4 Gold=Hex(Canvas.Warn), Green=Hex(Canvas.Good), Red=Hex(Canvas.Bad),
        Gray=Hex(Canvas.Dim), Violet=Hex(Canvas.Violet), Surface=Hex(Lab.Card), Raised=Hex(Lab.Raised);
    private static float Unit => ImGui.GetTextLineHeight();
    private static float Space => Unit*.4f;
    private sealed class Theme : IDisposable
    {
        private int colors;
        private void Set(ImGuiCol id,int rgb) { ImGui.PushStyleColor(id,Hex(rgb)); colors++; }
        public Theme(DisplayDensity density=DisplayDensity.Compact)
        {
            Lab.Size=LayoutMetrics.For(density);
            foreach(var (id,color) in Lab.Colors) Set(id,color);
            Set(ImGuiCol.TableHeaderBg,Lab.Raised); Set(ImGuiCol.CheckMark,Lab.Violet);
            Set(ImGuiCol.Separator,Lab.Edge); Set(ImGuiCol.SliderGrab,Lab.Purple);
            Set(ImGuiCol.FrameBgHovered,Lab.Hover); Set(ImGuiCol.FrameBgActive,Lab.Active);
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding,Lab.V(12,10));
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,Lab.V(9,Lab.Size.Padding));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,Lab.V(5,Lab.Size.Spacing));
            ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding,10*Lab.Scale);
            ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,5*Lab.Scale);
            ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize,9*Lab.Scale);
            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1f);
            ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding,8*Lab.Scale);
            ImGui.PushStyleVar(ImGuiStyleVar.CellPadding,new Vector2(Space*1.6f,Space));
        }
        public void Dispose() { ImGui.PopStyleVar(9); ImGui.PopStyleColor(colors); }
    }
    private static bool Primary(string label)
    {
        ImGui.PushStyleColor(ImGuiCol.Button,Hex(Canvas.Accent));
        try { return Btn(label); } finally { ImGui.PopStyleColor(); }
    }
}
