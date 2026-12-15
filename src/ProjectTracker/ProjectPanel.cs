using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

// Small acceptance harness. Presets are created only on explicit request.
internal sealed class ProjectPanel(string root, ulong character, Dictionary<uint, string> names)
{
    private readonly PresetStore presets = new(root, names.ContainsKey);
    private readonly ProjectStore projects = new(root, character);
    private readonly Dictionary<Guid, string> presetNames = [];
    private readonly Dictionary<Guid, string> projectNames = [];
    private readonly HashSet<Guid> selection = [];
    private readonly List<string> warnings = [];
    private string[] messages = [];
    private Preset? draft;
    private Project? project;
    private Migration? preview;
    private string projectName = "";
    private bool loaded, editing, confirmingReset, confirmingDelete;
    private Balance? balance;
    private Snapshot? snapshot;
    private bool lastCurrent;

    private void RefreshLists()
    {
        warnings.Clear();
        presetNames.Clear();
        projectNames.Clear();
        foreach (var id in presets.Ids)
        {
            try { presetNames[id] = presets.Load(id).Name; }
            catch (InvalidDataException ex) { warnings.Add(ex.Message); }
        }
        foreach (var id in projects.Ids)
        {
            try { var p = projects.Load(id); projectNames[id] = $"{p.Name} ({p.Status})"; }
            catch (InvalidDataException ex) { warnings.Add(ex.Message); }
        }
        loaded = true;
    }

    private void Edit(Preset? value)
    {
        draft = value;
        confirmingDelete = false;
        selection.Clear();
        if (value != null)
        {
            selection.UnionWith(value.Instances.Select(x => x.Id).DefaultIfEmpty(Guid.Empty));
            projectName = value.Name;
        }
        messages = [];
        editing = true;
    }

    private void Show(Project value)
    {
        project = value;
        projectNames[value.Id] = $"{value.Name} ({value.Status})";
        confirmingReset = editing = false;
        preview = null;
        messages = [];
        balance = null;
    }

    public void Draw(InventorySession session, uint selected)
    {
        if (session.Character != character) return;
        try
        {
            if (ImGui.Button("Listen aktualisieren") || !loaded) RefreshLists();
            ImGui.SameLine();
            if (ImGui.Button("Presets")) { editing = true; confirmingReset = false; messages = []; }
            ImGui.SameLine();
            if (ImGui.Button("Projekte")) { editing = false; confirmingDelete = false; messages = []; }
            foreach (var w in warnings) ImGui.TextWrapped(w);
            foreach (var m in messages) ImGui.TextWrapped(m);
            if (editing) DrawDraft(selected);
            else DrawProjects(session);
        }
        catch (Exception ex)
        {
            // Keep a rejected preset draft. Discard any unsaved progress in the view on write failure.
            if (!editing) { project = null; preview = null; }
            messages = [ex is InvalidDataException or InvalidOperationException or ArgumentException
                ? ex.Message : "Speicherzugriff fehlgeschlagen. Dateien und Schreibrechte prüfen."];
        }
    }

    private static Preset Sample(uint item)
    {
        var phase = new Phase { Name = "Material" };
        phase.Materials.Add(new(item, 90));
        for (int i = 1; i <= 3; i++)
        {
            var step = new Step { Name = $"Step {i}" };
            phase.Steps.Add(step);
            phase.Assign(step.Id, new(item, 30));
        }
        return new Preset
        {
            Name = "Testprojekt",
            Instances = [new() { Name = "A" }, new() { Name = "B" }],
            Phases = [phase, new() { Name = "Projektweit", Once = true,
                Materials = [new(item, 5, Quality.NqOnly), new(item, 10, Quality.HqOnly)] },
                new() { Name = "Aufgabe", Steps = [new() { Name = "Prüfen" }] }]
        };
    }

    private static bool Confirm(string label, ref bool pending)
    {
        if (!pending)
        {
            if (ImGui.Button(label)) pending = true;
            return false;
        }
        if (ImGui.Button("Abbrechen##" + label)) pending = false;
        ImGui.SameLine();
        if (!ImGui.Button("Bestätigen: " + label)) return false;
        pending = false;
        return true;
    }

    private void DrawDraft(uint selected)
    {
        ImGui.TextUnformatted("Vorlagenwechsel verwirft den ungespeicherten Entwurf.");
        if (names.ContainsKey(selected) && ImGui.Button("Test-Preset aus gewähltem Item")) Edit(Sample(selected));
        foreach (var (id, label) in presetNames)
            if (ImGui.Button($"{label}##{id}")) Edit(presets.Load(id));
        if (draft is not { } d) return;
        ImGui.Separator();
        var name = d.Name;
        if (ImGui.InputText("Preset", ref name, 100)) d.Name = name;
        ImGui.TextUnformatted($"Entwurf auf Basis von Version {d.Version}");
        foreach (var p in d.Phases)
        {
            ImGui.Separator();
            ImGui.TextUnformatted($"{p.Name} · {(p.Once ? "einmal" : "je Instanz")} · {PhaseDistribution.Calculate(p).Status}");
            Amounts(p.Materials, p.Id);
            foreach (var step in p.Steps.ToArray())
            {
                ImGui.TextUnformatted(step.Name);
                ImGui.SameLine();
                if (ImGui.Button($"Entfernen##{step.Id}")) p.Steps.Remove(step);
                Amounts(step.Materials, step.Id);
            }
            if (ImGui.Button($"Step ergänzen##{p.Id}"))
            {
                var added = new Step { Name = $"Step {p.Steps.Count + 1}" };
                p.Steps.Add(added);
                if (p.Materials.FirstOrDefault() is { } m) p.Assign(added.Id, m with { Quantity = 1 });
            }
        }
        if (ImGui.Button("Preset speichern"))
        {
            var result = presets.Save(d);
            if (result.Saved is { } saved)
            {
                Edit(saved);
                presetNames[saved.Id] = saved.Name;
                messages = [$"Version {saved.Version} gespeichert."];
            }
            else messages = result.Errors.ToArray();
            return;
        }
        if (d.Version == 0) return;
        ImGui.SameLine();
        if (ImGui.Button("Duplizieren")) { Edit(d.Duplicate(d.Name + " Kopie")); return; }
        if (Confirm("Preset löschen", ref confirmingDelete))
        {
            presets.Delete(d.Id, d.Version);
            presetNames.Remove(d.Id);
            Edit(null);
            return;
        }
        ImGui.Separator();
        ImGui.TextUnformatted("Neues Projekt aus der zuletzt gespeicherten Version");
        ImGui.InputText("Projektname", ref projectName, 100);
        foreach (var i in d.Instances)
        {
            bool enabled = selection.Contains(i.Id);
            if (ImGui.Checkbox($"Instanz {i.Name}##{i.Id}", ref enabled))
            {
                if (enabled) selection.Add(i.Id);
                else selection.Remove(i.Id);
            }
        }
        if (ImGui.Button("Projekt erzeugen"))
        {
            if (selection.Count == 0) { messages = ["Mindestens eine Instanz wählen."]; return; }
            Show(projects.Create(d.Id, projectName,
                d.Instances.Select(i => i.Id).DefaultIfEmpty(Guid.Empty).Where(selection.Contains)));
        }
    }

    private void Amounts(List<Material> lines, Guid scope)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            var m = lines[i];
            int value = m.Quantity;
            ImGui.SetNextItemWidth(130);
            if (ImGui.InputInt($"{names.GetValueOrDefault(m.Item)} · {m.Quality}##{scope}-{i}", ref value))
                lines[i] = m with { Quantity = value };
        }
    }

    private void DrawProjects(InventorySession session)
    {
        foreach (var (id, label) in projectNames)
            if (ImGui.Button($"{label}##{id}")) Show(projects.Load(id));
        if (project is not { } p)
        {
            ImGui.TextUnformatted("Projekt wählen oder unter Presets ein Test-Preset anlegen.");
            return;
        }
        ImGui.Separator();
        ImGui.TextUnformatted($"{p.Name} · {p.Status} · {p.Definition.Name} v{p.Definition.Version}");
        foreach (var status in Enum.GetValues<ProjectStatus>())
        {
            if (status == p.Status) continue;
            if (ImGui.Button(status.ToString())) { Show(projects.ChangeStatus(p, status)); return; }
            ImGui.SameLine();
        }
        ImGui.NewLine();
        bool editable = p.Status != ProjectStatus.Archived;
        if (editable)
        {
            ImGui.TextUnformatted("Quellen · Company = FC-Truhe · nur erfasste Lager zählen");
            foreach (var source in Enum.GetValues<Source>())
            {
                bool enabled = p.Inventory.Sources.Contains(source);
                if (ImGui.Checkbox(source.ToString(), ref enabled))
                {
                    if (enabled) p.Inventory.Sources.Add(source);
                    else p.Inventory.Sources.Remove(source);
                    Show(projects.Save(p));
                    return;
                }
                if (source is not (Source.Premium or Source.Crystals)) ImGui.SameLine();
            }
        }
        if (balance == null || !ReferenceEquals(snapshot, session.Data) || lastCurrent != session.Current)
        {
            snapshot = session.Data;
            lastCurrent = session.Current;
            balance = Balance.Calculate(p, snapshot, lastCurrent);
        }
        ImGui.TextUnformatted($"Gesamt · Bestand {balance.Freshness}");
        Totals(balance.Total());
        foreach (var group in p.Runs().GroupBy(x => x.Key.Instance))
        {
            ImGui.Separator();
            var label = group.Key == null ? "Projektweit" :
                p.Definition.Instances.FirstOrDefault(x => x.Id == group.Key)?.Name ?? "Standard";
            ImGui.TextUnformatted(label);
            Totals(balance.ByInstance(group.Key));
            foreach (var run in group)
            {
                var state = p.State(run.Key);
                bool closed = state.Closed;
                if (editable && ImGui.Checkbox($"{run.Definition.Name}##{run.Key}", ref closed))
                {
                    p.SetProgress(run.Key, closed);
                    Show(projects.Save(p));
                    return;
                }
                if (!editable) ImGui.TextUnformatted($"{run.Definition.Name} · {(closed ? "erledigt" : "offen")}");
                Totals(balance.ByPhase(run.Key));
                foreach (var step in run.Definition.Steps)
                {
                    bool done = state.Steps.Contains(step.Id);
                    if (editable && ImGui.Checkbox($"    {step.Name}##{run.Key}-{step.Id}", ref done))
                    {
                        p.SetProgress(run.Key, done, step.Id);
                        Show(projects.Save(p));
                        return;
                    }
                    if (!editable) ImGui.TextUnformatted($"    {step.Name} · {(done ? "erledigt" : "offen")}");
                }
            }
        }
        if (!editable) return;
        ImGui.Separator();
        if (Confirm("Gesamten Fortschritt zurücksetzen", ref confirmingReset))
        {
            Show(projects.Reset(p));
            return;
        }
        if (presetNames.ContainsKey(p.Definition.Id) && ImGui.Button("Preset-Update prüfen"))
        {
            var latest = presets.Load(p.Definition.Id);
            preview = latest.Version > p.Definition.Version ? projects.Preview(p, latest.Version) : null;
            messages = preview == null ? ["Keine neuere Version."] : [];
        }
        if (preview is not { } plan) return;
        foreach (var change in plan.Changes) ImGui.TextWrapped(change.Message);
        if (ImGui.Button($"Version {plan.Result.Definition.Version} mit Sicherung übernehmen"))
            Show(projects.Upgrade(p, plan.Result.Definition.Version));
    }

    private void Totals(Demand[] entries)
    {
        foreach (var d in entries)
            ImGui.TextUnformatted($"{names.GetValueOrDefault(d.Key.Item, d.Key.Item.ToString())} ({d.Key.Quality}) · Soll {d.Total} · erledigt {d.Completed} · Rest {d.Remaining} · angerechnet {d.Credited?.ToString() ?? "—"} · fehlt {d.Missing?.ToString() ?? "—"}");
    }
}
