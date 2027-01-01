using System.Numerics;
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
        public DraftStamp? Initial;
        public DraftExit? ConfirmClose,SaveRequested;
        public MainNavigation PreviousNavigation;
        public DraftStamp Snapshot()=>DraftStamp.Capture(Name,Data,Inventory);
    }
    private Draft? editor;
    private Action? deferred;
    private Action? resume;
    private bool Editing(WindowId id)=>editor!=null && editorOwner==id;
    private void Change(Action next)
    {
        var owner=drawing;
        Leave(()=>
        {
            var previous=drawing;
            drawing=owner;
            try { next(); }
            finally { drawing=previous; }
        });
    }
    private void Leave(Action? next=null)
    {
        if(editor is not {} e){next?.Invoke();return;}
        var exit=new DraftExit(next);
        if(EditWorkspace.NeedsDecision(e.Initial,e.Snapshot()))e.ConfirmClose=exit;
        else Finish(e,exit);
    }
    private void Finish(Draft e,DraftExit? exit=null,bool saved=false)
    {
        if(editor!=e)return;
        if(!saved && editorOwner.Kind==WindowKind.Main && e.Project==null && (!e.Template || !presets.ContainsKey(e.Data.Id)))
            navigation=e.PreviousNavigation;
        var id=e.Project?.Id??e.Data.Id;
        if(e.Project!=null || e.Template && presets.ContainsKey(id))
        {
            var state=e.Template?catalog:layout;
            var data=e.Template?presets[id]:projects[id].Definition;
            if(selection.TryGetValue(Guid.Empty,out var instance) && data.Instances.Any(x=>x.Id==instance))
                selection[id]=instance;
            if(layout.Expanded.TryGetValue(Guid.Empty,out var expanded))
            {
                var valid=new Structure(data).Nodes.Select(x=>x.Id).ToHashSet();
                state.Expanded[id]=expanded.Where(x=>valid.Contains(x.Key)).ToDictionary();
                dirty|=settings.Remember;
            }
        }
        layout.Expanded.Remove(Guid.Empty);
        selection.Remove(Guid.Empty);
        editor=null;
        ResetLinks();
        dragging=null;
        resume=exit?.Complete();
        if(resume==null && (!saved || e.Template || e.Project!=null))ReturnFocus(editorOwner);
    }
    private void Start(Draft draft)
    {
        if(editor!=null)throw new InvalidOperationException(Word("Save or cancel the open draft first."));
        draft.PreviousNavigation=navigation;
        var id=draft.Project?.Id??draft.Data.Id;
        editorOwner=EditWorkspace.Owner(draft.Project?.Id,detached.Contains(id));
        if(editorOwner.Kind==WindowKind.Main)
        {
            Open=true;
            navigation=navigation.Select(draft.Template,id);
            if(draft.Template && presets.ContainsKey(id))libraryTemplate=id;
        }
        if(draft.Project!=null)libraryProject=id;
        if(!settings.KeepLibraryOpen)libraryOpen=false;
        var state=draft.Template?catalog:layout;
        layout.Expanded[Guid.Empty]=new(state.Expanded.GetValueOrDefault(id)??[]);
        selection[Guid.Empty]=selection.GetValueOrDefault(id);
        ResetLinks(); structureSearch="";
        draft.Initial=draft.Snapshot();
        editor=draft;
        flow.Close(true);
        flow.Focus(editorOwner);
    }
    partial void ClearSession()
    {
        editor=null; resume=null; deferred=null; selection.Clear(); filters.Clear(); comparison.Clear();
        groupOrder.Clear();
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
        if (p.Status==ProjectStatus.Archived) { notice=Word("Restore the archived project to edit settings."); return; }
        EditProject(p);
        SettingsDialog(editor!);
    }
    partial void NewDocument(bool preset)
    {
        if (preset) { Start(new(Structure.Empty(Word("New preset")),Word("New preset"),true,null,null)); return; }
        ShowDialog(WindowKind.CreateProject,Word("Create project"),()=>
        {
            if (Btn(Word("Empty Project"))) { Start(new(Structure.Empty(Word("New project")),Word("New project"),false,null,null)); return; }
            ImGui.Separator(); Text(Word("From Preset"));
            foreach(var d in presets.Values.OrderBy(x=>x.Name))
                if (Btn(d.Name+"##"+d.Id)) { FromPreset(d); return; }
            if (Cancel()) flow.Close();
        });
    }
    private static bool Cancel() => Btn(Word("Cancel")) || KeyPressed(ImGuiKey.Escape);
    private void SavePreset(Preset d)
    {
        var result=library.Save(d);
        if(result.Saved is not { } saved) throw new InvalidOperationException(string.Join("\n",result.Errors));
        presets[saved.Id]=saved;
        libraryTemplate=saved.Id;
    }
    partial void Actions(Guid id,bool preset)
    {
        if(preset)
        {
            void PresetAction(string label,Action<Preset> apply)
            {
                if(ImGui.MenuItem(Word(label)))Change(()=>apply(presets[id]));
            }
            PresetAction("Create Project",FromPreset);
            PresetAction("Edit",EditPreset);
            PresetAction("Rename",d=>Ask(WindowKind.RenamePreset,Word("Preset name"),d.Name,name=>SavePreset(d with { Name=name })));
            PresetAction("Duplicate",d=>EditPreset(d.Duplicate(d.Name+Word(" (copy)"))));
            ExportEntry(presets[id]);
            PresetAction("Delete",d=>Ask(WindowKind.DeletePreset,Word("Delete preset ")+d.Name+Word("? Existing projects will remain available."),null,_=>
            {
                library.Delete(id,d.Version); presets.Remove(id); catalog.Forget(id); dirty=true;
            }));
            return;
        }
        void ProjectAction(string label,Action<Project> apply)
        {
            if(ImGui.MenuItem(Word(label)))Change(()=>apply(projects[id]));
        }
        var current=projects[id];
        if(current.Status!=ProjectStatus.Archived)
        {
            ProjectAction("Edit Project",EditProject);
            ProjectAction("Rename",p=>Ask(WindowKind.RenameProject,Word("Project name"),p.Name,name=>Keep(store.Save(p with { Name=name }))));
            ProjectAction("Project Settings",ProjectSettings);
            ProjectAction("Reset Project",p=>Ask(WindowKind.ResetProject,Word("Reset all progress and overrides for ")+p.Name+Word("? Current goals may complete again."),null,_=>Keep(store.Reset(p))));
        }
        ProjectAction("Duplicate Project",p=>{var copy=store.Duplicate(p); Keep(copy); OpenProject(copy.Id);});
        ProjectAction("Save as Preset",p=>EditPreset(p.Definition.Duplicate(p.Name)));
        if(ImGui.BeginMenu(Word("Set Status")))
        {
            try
            {
                foreach(var status in Enum.GetValues<ProjectStatus>())
                    if(status!=current.Status)ProjectAction(status.ToString(),p=>Keep(store.ChangeStatus(p,status)));
            }
            finally { ImGui.EndMenu(); }
        }
        ProjectAction("Delete Project",p=>Ask(WindowKind.DeleteProject,Word("Delete project ")+p.Name+Word(" and its progress?"),null,_=>
        {
            store.Delete(p); goals.Forget(id); projects.Remove(id); detached.Remove(id);
            layout.Forget(id); dirty=true;
        }));
    }

    private bool CanCloseEditor()=>dialog==null && !showLinks && !ImGui.IsAnyItemActive()
        && !ImGui.IsPopupOpen("",ImGuiPopupFlags.AnyPopup);

    private void ConfirmDraftClose(Draft e,DraftExit exit)
    {
        ShowDialog(WindowKind.UnsavedDraft,Word("Unsaved changes"),()=>
        {
            ImGui.TextWrapped(e.Name);
            ImGui.TextWrapped(Word("Save changes before closing?"));
            // Resume on the editor frame so nested backup questions have the editor as owner.
            if(Primary(Word("Save"))) { e.SaveRequested=exit; flow.Close(); return; }
            Flow(11);
            if(Btn(Word("Discard"))) { flow.Close(); Finish(e,exit); return; }
            Flow(11);
            if(Cancel()) flow.Close();
        },editorOwner);
    }

    private void DrawEditor(Draft e)
    {
        if(e.SaveRequested is {} exit && dialog==null)
        {
            e.SaveRequested=null;
            SaveDraft(e,exit);
            return;
        }
        ImGui.PushID("editMode");
        try
        {
            string summary=StructureSummary(e.Data);
            float actions=ButtonWidth(Word("Save"))+ButtonWidth(Word("Cancel"))+Gap;
            var at=ImGui.GetCursorScreenPos();
            bool inline=ImGui.GetContentRegionAvail().X>actions+Unit*15;
            Lab.Title(Word(e.Template?"Preset editor":"Project editor").ToUpperInvariant(),e.Name,summary,inline?actions/Lab.Scale+22:0);
            float actionsX=ImGui.GetContentRegionAvail().X-actions-Space*2;
            bool onTitle=!inline || ImGui.GetMousePos().X<at.X+actionsX;
            if(onTitle) Tip(e.Name+"\n"+summary+"\n"+e.Data.Description);
            var below=ImGui.GetCursorScreenPos();
            if(inline) ImGui.SetCursorScreenPos(at+new Vector2(actionsX,
                ((Lab.Width<=850?68:76)*Lab.Scale-ImGui.GetFrameHeight())/2));
            if(Primary(Word("Save"))) { SaveDraft(e); return; }
            Same(); if(Btn(Word("Cancel")) || CanCloseEditor() && KeyPressed(ImGuiKey.Escape)) { Leave(); return; }
            if(inline) ImGui.SetCursorScreenPos(below); else Flow(16);
            Automation(e.Data,null);
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##title",Word("Name"),ref e.Name,140);
            var desc=e.Data.Description;
            ImGui.SetNextItemWidth(-1);
            if(ImGui.InputTextWithHint("##desc",Word("Description"),ref desc,1024)) e.Data.Description=desc;
            if(!e.Template) { Flow(15); if(Btn(Word("Project Settings"))) SettingsDialog(e); }
            Flow(11); if(Btn(Word("+ Instance"))) Ask(WindowKind.NewInstance,Word("New instance"),"",name=>e.Data.Instances.Add(new(){Name=name}));
            Flow(9); if(Btn(Word("Groups")) && e.Data.Instances.Count>0)
                Inspect(e.Data.Instances.FirstOrDefault(x=>x.Id==selection.GetValueOrDefault(Guid.Empty))??e.Data.Instances[0]);
            e.Errors=Issues(e);
            foreach(var error in e.Errors) Warning(error);
            ImGui.Separator();
            deferred=null;
            LinkWorkspace(e);
            deferred?.Invoke(); deferred=null;
            if(!ImGui.IsMouseDown(ImGuiMouseButton.Left)) dragging=null;
        }
        finally { ImGui.PopID(); }
    }

    private void Warning(string error)
    {
        ImGui.PushStyleColor(ImGuiCol.Text,Red);
        try { ImGui.TextWrapped(error); } finally { ImGui.PopStyleColor(); }
    }
    private List<string> Issues(Draft e)
    {
        var definition=e.Template || e.Project?.Standalone==true || e.Project==null && e.Source==null ? e.Data with { Name=e.Name } : e.Data;
        var issues=Validation.Errors(definition,id=>Names.ContainsKey(id)).Select(x=>Presentation.Issue(x,ItemName,german)).ToList();
        if(string.IsNullOrWhiteSpace(e.Name)) issues.Add(Word("Name required"));
        return issues;
    }
    private void SaveDraft(Draft e,DraftExit? exit=null)
    {
        e.Errors=Issues(e);
        if(e.Errors.Count>0) return;
        if(e.Template || e.Project?.Standalone==true || e.Project==null && e.Source==null) e.Data.Name=e.Name;
        if(e.Template) SavePreset(e.Data);
        else if(e.Project is {} p)
        {
            var latest=projects[p.Id];
            if(latest.Revision!=p.Revision && (!Structure.Equivalent(p.Definition,latest.Definition) ||
                latest.Name!=p.Name || latest.Status!=p.Status || latest.Definition.Version!=p.Definition.Version))
                throw new InvalidOperationException(Word("Project changed. Reopen editor."));
            var migration=store.PreviewEdit(latest,e.Data);
            void Commit()
            {
                Keep(store.Edit(latest,e.Data,e.Name,inventory:e.Inventory));
                Finish(e,exit,true);
            }
            if(migration.Changes.Any(x=>x.Type==ChangeType.Structure || x.Type==ChangeType.Materials))
            {
                Ask(WindowKind.SaveChanges,string.Join("\n",Differences(latest,migration))+Word("\nSave with backup?"),null,_=>Commit());
                return;
            }
            Commit();
            return;
        }
        else
        {
            var added=store.Start(e.Data,e.Name,e.Source,e.Inventory);
            Keep(added);
            navigation=e.PreviousNavigation;
            OpenProject(added.Id);
        }
        Finish(e,exit,true);
    }

    private void SettingsDialog(Draft e)
    {

        var original=e;
        e=new Draft(e.Data,e.Name,e.Template,e.Project,e.Source) { Inventory=e.Inventory with { Sources=e.Inventory.Sources.ToHashSet() } };

        bool inventoryOpen=true;
        ShowDialog(e.Template?WindowKind.PresetSettings:WindowKind.ProjectSettings,Word(e.Template?"Preset settings":"Project settings"),()=>
        {
            if(!e.Template && Lab.Fold("sources",Word("General · Inventory sources"),ref inventoryOpen))
            {

                if(ImGui.RadioButton(Word("Stock source"),!e.Inventory.ManualStock))
                    e.Inventory=e.Inventory with {ManualStock=false};
                if(ImGui.RadioButton(Word("Manual inventory"),e.Inventory.ManualStock))
                    e.Inventory=e.Inventory with {ManualStock=true};
                if(e.Inventory.ManualStock)ImGui.TextWrapped(Word("Stock hint"));
                else
                {
                    bool first=true;
                    foreach(var source in Enum.GetValues<Source>())
                    {
                        bool use=e.Inventory.Sources.Contains(source);
                        string name=source switch { Source.Company=>Word("FC Chest"),Source.Bags=>Word("Character Inventory"),Source.Premium=>Word("Premium Saddlebags"),_=>Word(source.ToString()) };
                        if(!first) Flow(LabelWidth(name)/Unit+3);
                        first=false;
                        if(Lab.Option(name,ref use)) { if(use)e.Inventory.Sources.Add(source);else e.Inventory.Sources.Remove(source); }
                    }
                }
            }
            if(Primary(Word("Apply to draft"))) { original.Inventory=e.Inventory; flow.Close();}
            Same(); if(Cancel()) flow.Close();
        },editorOwner);
    }
    private void FusionDialog(Draft e,Guid member,string groupName)
    {
        Dictionary<Guid,Guid> choices=[];
        var tree=new Structure(e.Data);
        var plan=tree.Preview(member);
        bool membersOpen=false;
        var members=tree.Peers(tree.Nodes.First(x=>x.Id==member)).Select(x=>PathFor(e.Data,x)).ToArray();
        Dictionary<Guid,Fusion> options=[];
        ShowDialog(WindowKind.Merge,Word("Merge preview")+" · "+groupName,()=>
        {
            ImGui.TextWrapped(Word("Individual requirements stay with their owners."));
            Text(Word("Open decisions")+" · "+plan.Conflicts.Count);
            if(Lab.Fold("members",Word("Members")+" · "+members.Length,ref membersOpen))
                foreach(var path in members) ImGui.TextWrapped(path);
            foreach(var msg in plan.Changes)
            {
                var idx=msg.LastIndexOf(": link ",StringComparison.Ordinal);
                if(idx>=0) ImGui.TextWrapped(Word("Link · ")+msg[..idx]+" × "+msg[(idx+7)..]);
                else ImGui.TextWrapped(Word("Add · ")+msg);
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
                        choose=Primary(Word("Use this version")+"##"+item.Id);
                    });
                    if(choose){ choices[key]=item.Id; plan=candidate; options.Clear(); return; }
                }
            }
            else
            {
                foreach(var error in Validation.Errors(plan.Draft)) Warning(Presentation.Issue(error,ItemName,german));
                if(Primary(Word("Apply to draft"))) { e.Data=plan.Draft; flow.Close(); }
            }
            if(Cancel()) flow.Close();
        });
    }

    partial void ComparePreset(Project p,Preset current)
    {
        Dictionary<string,Choice> answers=[];
        bool newer=current.Version>p.Definition.Version;
        Migration Preview()=>newer ? store.Preview(p,current.Version,choices:answers) : store.PreviewEdit(p,current);
        var plan=Preview();
        bool localOpen=false;
        var localChanges=LocalChanges(p.Basis??p.Definition,p.Definition).ToArray();
        ShowDialog(WindowKind.Compare,Word("Compare with ")+current.Name,()=>
        {
            Text($"{p.Name} · v{p.Definition.Version} → v{current.Version}");
            if(localChanges.Length>0 && Lab.Fold("local",Word("Local project")+" · "+localChanges.Length,ref localOpen))
                foreach(var line in localChanges) ImGui.TextWrapped(line);
            if(plan.Conflicts.FirstOrDefault() is {} conflict)
            {
                ImGui.TextColored(Gold,Word("Open decisions")+" · "+plan.Conflicts.Count);
                var basis=p.Basis??p.Definition;
                ImGui.TextWrapped(ConflictTitle(conflict.Path,p.Definition,current,basis));
                if(conflict.Fields is {} values)
                    ImGui.TextWrapped(Word("Base · ")+ValueText(values.Base,basis));
                foreach(var option in Enum.GetValues<Choice>())
                {
                    bool local=option==Choice.Local,choose=false;
                    Card(local?Word("Local project"):Word("Incoming preset"),()=>
                    {
                        if(conflict.Fields is {} f)
                            ImGui.TextWrapped(local?ValueText(f.Local,p.Definition):ValueText(f.Incoming,current));
                        else
                        {
                            ImGui.TextWrapped(local?Word("Keep the full local structure"):Word("Discard local structural changes"));
                            foreach(var issue in Validation.Errors(plan.Result.Definition)) Warning(Presentation.Issue(issue,ItemName,german));
                        }
                        choose=Primary(local?Word("Keep local"):Word("Use preset"));
                    });
                    if(choose){answers[conflict.Path]=option;plan=Preview();return;}
                }
            }
            else
            {
                ImGui.TextColored(Violet,Word("Progress after update"));
                foreach(var change in Differences(p,plan)) ImGui.TextWrapped(change);
                if(plan.Changes.Count==0) Text(Word("No structural changes to apply."));
                if(p.Status!=ProjectStatus.Archived && (newer || plan.Changes.Count>0) &&
                    Primary(newer?Word("Apply update with backup"):Word("Replace local definition with preset")))
                    Ask(WindowKind.ApplyPreset,Word("Apply these changes with a backup?"),null,_=>
                    {
                        Keep(newer?store.Upgrade(p,current.Version,choices:answers):store.Edit(p,current,p.Name));
                        flow.Close(true);
                    });
            }
            if(Cancel()) flow.Close();
        });
    }
}
