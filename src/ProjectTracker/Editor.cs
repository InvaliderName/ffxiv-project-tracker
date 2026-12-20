using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private sealed class Draft(Preset definition,string name,bool preset,Project? project,Preset? source)
    {
        public Preset Data = definition;
        public string Name = name;
        public bool Template = preset;
        public Project? Project = project;
        public Preset? Source = source;
        public InventoryOptions Inventory = project?.SnapshotCopy().Inventory ?? new();
        public List<string> Errors = [];
    }
    private Draft? editor;
    private Action? deferred;
    private void Start(Draft draft)
    {
        if (editor != null) throw new InvalidOperationException("Save or cancel the open draft first.");
        layout.Expanded.Remove(Guid.Empty);
        editor=draft;
        dialog=null;
    }
    partial void ClearSession()
    {
        editor=null; deferred=null; selection.Clear(); filters.Clear(); comparison.Clear();
        ClearReport();
    }
    partial void ClearReport();
    partial void EditPreset(Preset d) => Start(new(System.Text.Json.JsonSerializer.Deserialize<Preset>(System.Text.Json.JsonSerializer.Serialize(d))!,d.Name,true,null,null));
    partial void FromPreset(Preset d)
    {
        var copy=System.Text.Json.JsonSerializer.Deserialize<Preset>(System.Text.Json.JsonSerializer.Serialize(d))!;
        Start(new(copy,d.Name,false,null,d));
    }
    partial void EditProject(Project p)
    {
        if (p.Status==ProjectStatus.Archived) return;
        Start(new(p.Draft(),p.Name,false,p,null));
    }
    partial void ProjectSettings(Project p)
    {
        if (p.Status==ProjectStatus.Archived) { notice="Restore the archived project to edit settings."; return; }
        EditProject(p);
        SettingsDialog(editor!);
    }
    partial void NewDocument(bool preset)
    {
        if (preset) { Start(new(Structure.Empty("New preset"),"New preset",true,null,null)); return; }
        caption="Create project";
        dialog=()=>
        {
            if (Btn("Empty Project")) Start(new(Structure.Empty("New project"),"New project",false,null,null));
            ImGui.Separator(); Text("From Preset");
            foreach(var d in presets.Values.OrderBy(x=>x.Name))
                if (Btn(d.Name+"##"+d.Id)) FromPreset(d);
            if (Cancel()) dialog=null;
        };
    }
    private static bool Cancel() => Btn("Cancel") || ImGui.IsKeyPressed(ImGuiKey.Escape);
    private void SavePreset(Preset d)
    {
        var result=library.Save(d);
        if(result.Saved is not { } saved) throw new InvalidOperationException(string.Join("\n",result.Errors));
        presets[saved.Id]=saved;
        template=saved.Id;
    }
    partial void Actions(Guid id,bool preset)
    {
        if (preset)
        {
            var d=presets[id];
            if (ImGui.MenuItem("Create Project")) FromPreset(d);
            if (ImGui.MenuItem("Edit")) EditPreset(d);
            if (ImGui.MenuItem("Rename")) Ask("Preset name",d.Name,name=>SavePreset(d with { Name=name }));
            if (ImGui.MenuItem("Duplicate")) EditPreset(d.Duplicate(d.Name+" (copy)"));
            if (ImGui.MenuItem("Delete")) Ask("Delete preset "+d.Name+"? Existing projects will remain available.",null,_=>
            {
                library.Delete(id,d.Version); presets.Remove(id); catalog.InFolder.Remove(id); dirty=true;
            });
            return;
        }
        var p=projects[id];
        if(p.Status!=ProjectStatus.Archived)
        {
            if(ImGui.MenuItem("Edit Project")) EditProject(p);
            if(ImGui.MenuItem("Rename")) Ask("Project name",p.Name,name=>Keep(store.Save(p with { Name=name })));
            if(ImGui.MenuItem("Project Settings")) ProjectSettings(p);
            if(ImGui.MenuItem("Reset Project")) Ask("Reset all progress and overrides for "+p.Name+"? Current goals may complete again.",null,_=>Keep(store.Reset(p)));
        }
        if(ImGui.MenuItem("Duplicate Project")) { var copy=store.Duplicate(p); Keep(copy); OpenProject(copy.Id); }
        if(ImGui.MenuItem("Save as Preset")) EditPreset(p.Definition.Duplicate(p.Name));
        if(ImGui.BeginMenu("Set Status"))
        {
            try
            {
                foreach(var status in Enum.GetValues<ProjectStatus>())
                    if(status!=p.Status && ImGui.MenuItem(status.ToString())) Keep(store.ChangeStatus(p,status));
            }
            finally { ImGui.EndMenu(); }
        }
        if(ImGui.MenuItem("Delete Project")) Ask("Delete project "+p.Name+" and its progress?",null,_=>
        {
            store.Delete(p); goals.Forget(id); projects.Remove(id); detached.Remove(id);
            layout.InFolder.Remove(id); layout.Expanded.Remove(id); dirty=true;
        });
    }

    partial void DrawEditor()
    {
        if(editor is not {} e) return;
        bool show=true;
        Window((e.Template?"Preset":"Project")+" editor###PTeditor",ref show,()=>
        {
            ImGui.SetNextItemWidth(Math.Max(110,ImGui.GetContentRegionAvail().X-310));
            ImGui.InputText("##title",ref e.Name,140); if(ImGui.GetContentRegionAvail().X>32*Unit) Same();
            if(Primary("Save")) { SaveDraft(e); return; }
            Same(); if(Btn("Cancel") || dialog==null && ImGui.IsKeyPressed(ImGuiKey.Escape)) { editor=null; return; }
            Same(); if(Btn(e.Template?"Preset Settings":"Project Settings")) SettingsDialog(e);
            Same(); if(Btn("+ Instance")) Ask("New instance","",name=>e.Data.Instances.Add(new(){Name=name}));
            var desc=e.Data.Description;
            if(ImGui.InputText("Description",ref desc,1024)) e.Data.Description=desc;
            Automation(e.Data,null);
            e.Errors=Issues(e);
            foreach(var error in e.Errors) Warning(error);
            ImGui.Separator();
            deferred=null;
            Hierarchy(e.Data,null,null,true);
            deferred?.Invoke(); deferred=null;
            if(!ImGui.IsMouseDown(ImGuiMouseButton.Left)) dragging=null;
        },980);
        if(!show) { editor=null; dialog=null; }
    }

    private void Warning(string error)
    {
        ImGui.PushStyleColor(ImGuiCol.Text,Red);
        try { ImGui.TextWrapped(error); } finally { ImGui.PopStyleColor(); }
    }
    private List<string> Issues(Draft e)
    {
        var issues=Validation.Errors(e.Data,id=>Names.ContainsKey(id)).Select(x=>Presentation.Issue(x,ItemName,german)).ToList();
        if(string.IsNullOrWhiteSpace(e.Name)) issues.Add(L("Name required","Name fehlt"));
        return issues;
    }
    private void SaveDraft(Draft e)
    {
        if(e.Template || e.Project?.Standalone==true || e.Project==null && e.Source==null) e.Data.Name=e.Name;
        e.Errors=Issues(e);
        if(e.Errors.Count>0) return;
        if(e.Template) SavePreset(e.Data);
        else if(e.Project is {} p)
        {
            var latest=projects[p.Id];
            if(latest.Revision!=p.Revision && (!Structure.Equivalent(p.Definition,latest.Definition) ||
                latest.Name!=p.Name || latest.Status!=p.Status || latest.Definition.Version!=p.Definition.Version))
                throw new InvalidOperationException("Project changed. Reopen editor.");
            var migration=store.PreviewEdit(latest,e.Data);
            void Commit()
            {
                Keep(store.Edit(latest,e.Data,e.Name,inventory:e.Inventory));
                editor=null;
            }
            if(migration.Changes.Any(x=>x.Type==ChangeType.Structure || x.Type==ChangeType.Materials))
            {
                Ask(string.Join("\n",Differences(latest,migration))+L("\nSave with backup?","\nMit Sicherung speichern?"),null,_=>Commit());
                return;
            }
            Commit();
        }
        else
        {
            var added=store.Start(e.Data,e.Name,e.Source,e.Inventory);
            Keep(added); OpenProject(added.Id);
        }
        editor=null;
    }

    private void SettingsDialog(Draft e)
    {
        caption=e.Template?"Preset settings":"Project settings";
        var original=e;
        e=new Draft(System.Text.Json.JsonSerializer.Deserialize<Preset>(System.Text.Json.JsonSerializer.Serialize(e.Data))!,e.Name,e.Template,e.Project,e.Source) { Inventory=e.Inventory with { Sources=e.Inventory.Sources.ToHashSet() } };

        List<Guid> instances=[],phases=[],steps=[];
        matrixPages.Clear();
        dialog=()=>
        {
            if(!e.Template && ImGui.CollapsingHeader(L("General · Inventory sources","Allgemein · Inventarquellen"),ImGuiTreeNodeFlags.DefaultOpen))
            {

                foreach(var source in Enum.GetValues<Source>())
                {
                    bool use=e.Inventory.Sources.Contains(source);
                    string name=source switch { Source.Company=>"FC Chest",Source.Bags=>"Character Inventory",Source.Premium=>"Premium Saddlebags",_=>source.ToString() };
                    if(ImGui.Checkbox(name,ref use)) { if(use)e.Inventory.Sources.Add(source);else e.Inventory.Sources.Remove(source); }
                }
            }
            Matrix<Instance>(e,instances,L("Instance groups","Instanzgruppen"));
            Matrix<Phase>(e,phases,L("Phase groups","Phasengruppen"));
            Matrix<Step>(e,steps,L("Step groups","Schrittgruppen"));
            if(Primary("Apply to draft")) {original.Data=e.Data; original.Inventory=e.Inventory; dialog=null;}
            Same(); if(Cancel()) dialog=null;
        };
    }
    private void FusionDialog(Draft e,Guid member)
    {
        var previous=dialog;
        Dictionary<Guid,Guid> choices=[];
        var tree=new Structure(e.Data);
        var plan=tree.Preview(member);
        var priorTitle=caption;
        caption=L("Merge preview","Fusionsvorschau");
        void Back(){ dialog=previous;caption=priorTitle; }
        Dictionary<Guid,Fusion> options=[];
        dialog=()=>
        {
            Text(L("Open decisions","Offene Entscheidungen")+" · "+plan.Conflicts.Count);
            var members=tree.Peers(tree.Nodes.First(x=>x.Id==member)).Select(x=>PathFor(e.Data,x));
            ImGui.TextWrapped(string.Join(" ↔ ",members));
            foreach(var msg in plan.Changes)
            {
                var idx=msg.LastIndexOf(": link ",StringComparison.Ordinal);
                if(idx>=0) ImGui.TextWrapped(L("Link · ","Verknüpfen · ")+msg[..idx]+" × "+msg[(idx+7)..]);
                else ImGui.TextWrapped(L("Add · ","Ergänzen · ")+msg);
            }
            if(plan.Conflicts.FirstOrDefault() is {} conflict)
            {
                ImGui.TextColored(Gold,conflict.Path);
                foreach(var item in conflict.Options)
                {
                    var n=tree.Nodes.Single(x=>x.Id==item.Id);
                    var key=conflict.Options[0].Id;
                    if(!options.TryGetValue(item.Id,out var candidate))
                        options[item.Id]=candidate=tree.Preview(member,new Dictionary<Guid,Guid>(choices){[key]=item.Id});
                    bool choose=false;
                    Card(PathFor(e.Data,n),()=>
                    {
                        ImGui.TextWrapped(Summary(n));
                        foreach(var g in tree.Goals(n)) ImGui.TextWrapped(Summary(g));
                        var ph=candidate.Draft.Phases.FirstOrDefault(x=>x.Id==n.Id||x.Steps.Any(y=>y.Id==n.Id));
                        if(ph!=null)foreach(var row in PhaseDistribution.Calculate(ph).Items)
                            ImGui.TextColored(AllocationColor(row.Status),Presentation.DistributionNote(row,ItemName(row.Key.Item),german));
                        foreach(var issue in Validation.Errors(candidate.Draft)) Warning(Presentation.Issue(issue,ItemName,german));
                        choose=Primary(L("Use this version","Diese Variante verwenden")+"##"+item.Id);
                    });
                    if(choose){ choices[key]=item.Id; plan=candidate; options.Clear(); return; }
                }
            }
            else
            {
                foreach(var error in Validation.Errors(plan.Draft)) Warning(Presentation.Issue(error,ItemName,german));
                if(Primary("Apply to draft")) { e.Data=plan.Draft; Back(); }
            }
            if(Cancel()) Back();
        };
    }

    partial void ComparePreset(Project p,Preset current)
    {
        caption="Compare with "+current.Name;
        Dictionary<string,Choice> answers=[];
        bool newer=current.Version>p.Definition.Version;
        Migration Preview()=>newer ? store.Preview(p,current.Version,choices:answers) : store.PreviewEdit(p,current);
        var plan=Preview();
        dialog=()=>
        {
            Text($"{p.Name} · v{p.Definition.Version} to v{current.Version}");
            if(plan.Conflicts.FirstOrDefault() is {} conflict)
            {
                ImGui.TextColored(Gold,L("Open decisions","Offene Entscheidungen")+" · "+plan.Conflicts.Count);
                var basis=p.Basis??p.Definition;
                ImGui.TextWrapped(ConflictTitle(conflict.Path,p.Definition,current,basis));
                if(conflict.Fields is {} values)
                    ImGui.TextWrapped(L("Base · ","Basis · ")+ValueText(values.Base,basis));
                foreach(var option in Enum.GetValues<Choice>())
                {
                    bool local=option==Choice.Local,choose=false;
                    Card(local?L("Local project","Lokales Projekt"):L("Incoming preset","Neue Vorlage"),()=>
                    {
                        if(conflict.Fields is {} f)
                            ImGui.TextWrapped(local?ValueText(f.Local,p.Definition):ValueText(f.Incoming,current));
                        else
                        {
                            ImGui.TextWrapped(local?L("Keep the full local structure","Gesamte lokale Struktur behalten"):L("Discard local structural changes","Lokale Strukturänderungen verwerfen"));
                            foreach(var issue in Validation.Errors(plan.Result.Definition)) Warning(Presentation.Issue(issue,ItemName,german));
                        }
                        choose=Primary(local?"Keep local":"Use preset");
                    });
                    if(choose){answers[conflict.Path]=option;plan=Preview();return;}
                }
            }
            else
            {
                foreach(var change in Differences(p,plan)) ImGui.TextWrapped(change);
                if(plan.Changes.Count==0) Text("No structural changes to apply.");
                if(p.Status!=ProjectStatus.Archived && (newer || plan.Changes.Count>0) &&
                    Btn(newer?"Apply update with backup":"Replace local definition with preset"))
                    Ask("Apply these changes with a backup?",null,_=>
                    {
                        Keep(newer?store.Upgrade(p,current.Version,choices:answers):store.Edit(p,current,p.Name));
                        dialog=null;
                    });
            }
            if(Cancel()) dialog=null;
        };
    }
}
