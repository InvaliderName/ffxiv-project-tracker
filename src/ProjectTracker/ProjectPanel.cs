using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;
namespace ProjectTracker;

internal sealed partial class Tracker
{
    partial void ProjectView(Project p,bool pop)
    {
        Text(p.Name);
        if (!pop) { Same(); if (Btn("Pop out")) OpenProject(p.Id,true); }
        DrawProgress(p.Definition,p);
    }
    partial void PresetView(Preset d) => DrawProgress(d,null);
    partial void DrawProgress(Preset d,Project? p);
}
