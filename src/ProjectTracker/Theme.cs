using System.Numerics;
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private static bool german; public static void SetLanguage(string language) => german=Presentation.German(language);
    internal static string Word(string key)=>Words.Get(key,german);
    private static string L(string en,string de) => Presentation.Local(german,en,de);
    private static Vector4 Hex(int rgb) => new((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,1);
    private static readonly Vector4 Gold=Hex(0xf5c46e), Green=Hex(0x65dab0), Red=Hex(0xff8796),
        Gray=Hex(0xa6aec1), Violet=Hex(0xc5afff), Surface=Hex(0x141923), Raised=Hex(0x222038);
    private static float Unit => ImGui.GetTextLineHeight();
    private static float Space => Unit*.4f;
    private sealed class Theme : IDisposable
    {
        private int colors;
        private void Set(ImGuiCol id,int rgb) { ImGui.PushStyleColor(id,Hex(rgb)); colors++; }
        public Theme()
        {
            Set(ImGuiCol.WindowBg,0x10141e); Set(ImGuiCol.ChildBg,0x141923); Set(ImGuiCol.PopupBg,0x191d2b);
            Set(ImGuiCol.Text,0xedf0f7); Set(ImGuiCol.TextDisabled,0xa6aec1); Set(ImGuiCol.Border,0x343346);
            Set(ImGuiCol.Separator,0x343346); Set(ImGuiCol.FrameBg,0x222739);
            Set(ImGuiCol.TitleBg,0x141923); Set(ImGuiCol.TitleBgActive,0x302647);
            Set(ImGuiCol.TableHeaderBg,0x222038); Set(ImGuiCol.CheckMark,0xc5afff);
            Set(ImGuiCol.Button,0x29283d); Set(ImGuiCol.Tab,0x191d2b); Set(ImGuiCol.Header,0x332b49);
            Set(ImGuiCol.TabActive,0x49386b); Set(ImGuiCol.SliderGrab,0xa589e4);
            foreach(var id in new[]{ImGuiCol.ButtonHovered,ImGuiCol.FrameBgHovered,ImGuiCol.TabHovered,ImGuiCol.HeaderHovered}) Set(id,0x493b67);
            foreach(var id in new[]{ImGuiCol.ButtonActive,ImGuiCol.FrameBgActive,ImGuiCol.HeaderActive}) Set(id,0x604994);
            foreach(var v in new[]{ImGuiStyleVar.WindowRounding,ImGuiStyleVar.ChildRounding,ImGuiStyleVar.FrameRounding,ImGuiStyleVar.TabRounding,ImGuiStyleVar.PopupRounding})
                ImGui.PushStyleVar(v,Space);
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,new Vector2(Space,Space*.65f));
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(Space,Space*.5f));
        }
        public void Dispose() { ImGui.PopStyleVar(7); ImGui.PopStyleColor(colors); }
    }
    private static bool Primary(string label)
    {
        ImGui.PushStyleColor(ImGuiCol.Button,Hex(0x614597));
        try { return Btn(label); } finally { ImGui.PopStyleColor(); }
    }
}
