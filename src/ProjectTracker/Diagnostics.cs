using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Services;
using Item = Lumina.Excel.Sheets.Item;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed class Diagnostics(InventorySession session, IDataManager data, Settings settings, Action save, string root, GameGoals goals)
{
    public bool Open, Request, Connected;
    public string Error = "";
    private string search = "";
    private Dictionary<uint, string>? names;
    private KeyValuePair<uint, string>[] hits = [];
    private Snapshot? shown;
    private uint selected;
    private Stock[] rows = [];
    private static readonly Vector4 Gold = new(1, .78f, .27f, 1);
    private static readonly Vector4 Green = new(.43f, .91f, .72f, 1);

    private ProjectPanel? panel;
    private bool projects;
    public void Updated(Project p) => panel?.Updated(p);
    public void ClearProjects() => panel = null;

    public void Draw()
    {
        ImGui.SetNextWindowSize(new Vector2(700, 520), ImGuiCond.FirstUseEver);
        var visible = ImGui.Begin("Project Tracker###ProjectTracker", ref Open);
        try
        {
            if (!visible) return;
            ImGui.TextUnformatted($"Version {typeof(Plugin).Assembly.GetName().Version}");
            ImGui.SameLine();
            if (ImGui.Button("Aktualisieren")) Request = true;
            if (session.Character == 0) { ImGui.TextUnformatted("Bitte einen Charakter einloggen."); return; }
            ImGui.TextUnformatted($"Charakter {session.Character}   |   Allagan Tools: {(Connected ? "verbunden" : "nicht bereit")}");
            ImGui.TextColored(session.Current ? Green : Gold, session.Status);
            ImGui.SameLine();
            ImGui.TextUnformatted(session.Data is { } s ? $"Letzte Abfrage: {s.Success.LocalDateTime:G}" : "Noch kein erfolgreicher Abruf");
            if (goals.Warning.Length > 0) ImGui.TextWrapped(goals.Warning);
            if (Error.Length > 0) ImGui.TextColored(Gold, Error);
            ImGui.Separator();
            names ??= data.GetExcelSheet<Item>().Where(x => x.RowId != 0 && !x.Name.IsEmpty)
                .ToDictionary(x => x.RowId, x => x.Name.ExtractText());
            if (ImGui.InputTextWithHint("##item", "Itemname oder ID", ref search, 100))
            {
                var term = search.Trim();
                hits = term.Length == 0 ? [] : names.Where(x => x.Key.ToString() == term ||
                    x.Value.Contains(term, StringComparison.OrdinalIgnoreCase)).Take(12).ToArray();
            }
            foreach (var hit in hits)
            {
                if (!ImGui.Selectable($"{hit.Value}  #{hit.Key}")) continue;
                settings.SelectedItem = hit.Key;
                hits = [];
                search = "";
                save();
                break;
            }
            if (ImGui.Button(projects ? "Zur Inventardiagnose" : "Projekte (Test)")) { projects = !projects; goals.Requested = true; }
            if (projects)
            {
                ImGui.SameLine();
                ImGui.TextUnformatted(names.GetValueOrDefault(settings.SelectedItem, "Oben ein Item wählen"));
                panel ??= new ProjectPanel(root, session.Character, names, goals);
                panel.Draw(session, settings.SelectedItem);
                return;
            }
            if (session.Data == null) { ImGui.TextUnformatted("Bestand: —"); return; }
            if (shown != session.Data || selected != settings.SelectedItem)
            {
                selected = settings.SelectedItem;
                shown = session.Data;
                rows = shown.Breakdown(selected).ToArray();
            }
            var nq = rows.Sum(x => x.Nq);
            var hq = rows.Sum(x => x.Hq);
            ImGui.TextUnformatted(selected == 0 ? "Item auswählen" :
                $"{names.GetValueOrDefault(selected, $"#{selected}")}   |   Gesamt {nq+hq}   |   NQ {nq}   |   HQ {hq}");
            if (!ImGui.BeginTable("Quellen", 5, ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.BordersInnerV)) return;
            try
            {
                foreach (var label in new[] { "Owner", "Quelle", "NQ", "HQ", "Gesamt" })
                    ImGui.TableSetupColumn(label);
                ImGui.TableHeadersRow();
                foreach (var row in rows)
                {
                    ImGui.TableNextRow();
                    Cell(row.Place.Owner.ToString());
                    Cell(row.Place.Source switch {
                        Source.Bags => "Inventar", Source.Company => "FC Chest",
                        Source.Premium => "Premium Saddlebag", _ => row.Place.Source.ToString() });
                    Cell(selected == 0 ? "—" : row.Nq.ToString());
                    Cell(selected == 0 ? "—" : row.Hq.ToString());
                    Cell(selected == 0 ? "—" : (row.Nq + row.Hq).ToString());
                }
            }
            finally { ImGui.EndTable(); }
        }
        finally { ImGui.End(); }
    }

    private static void Cell(string text)
    {
        ImGui.TableNextColumn();
        ImGui.TextUnformatted(text);
    }
}
