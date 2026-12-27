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
        public bool ConfirmClose,SaveRequested;
        public DraftStamp Snapshot()=>DraftStamp.Capture(Name,Data,Inventory);
    }
    private Draft? editor;
    private bool details;
    private Action? deferred;
    private void Start(Draft draft)
    {
        if(editor!=null)
        {
            flow.Focus(EditorId(editor));
            if(draft.Project?.Id==editor.Project?.Id && draft.Template==editor.Template &&
                (draft.Project!=null || draft.Data.Id==editor.Data.Id)) return;
            throw new InvalidOperationException(Word("Save or cancel the open draft first."));
        }
        layout.Expanded.Remove(Guid.Empty);
        ResetLinks(); structureSearch=""; details=draft.Name.Length==0;
        editorOwner=dialog?.Owner??drawing;
        draft.Initial=draft.Snapshot();
        editor=draft;
        flow.Close(true);
        flow.Focus(EditorId(draft));
    }
    partial void ClearSession()
    {
        editor=null; deferred=null; selection.Clear(); filters.Clear(); comparison.Clear();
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
        template=saved.Id;
    }
    partial void Actions(Guid id,bool preset)
    {
        if (preset)
        {
            var d=presets[id];
            if (ImGui.MenuItem(Word("Create Project"))) FromPreset(d);
            if (ImGui.MenuItem(Word("Edit"))) EditPreset(d);
            if (ImGui.MenuItem(Word("Rename"))) Ask(WindowKind.RenamePreset,Word("Preset name"),d.Name,name=>SavePreset(d with { Name=name }));
            if (ImGui.MenuItem(Word("Duplicate"))) EditPreset(d.Duplicate(d.Name+Word(" (copy)")));
            if (ImGui.MenuItem(Word("Delete"))) Ask(WindowKind.DeletePreset,Word("Delete preset ")+d.Name+Word("? Existing projects will remain available."),null,_=>
            {
                library.Delete(id,d.Version); presets.Remove(id); catalog.InFolder.Remove(id); dirty=true;
            });
            return;
        }
        var p=projects[id];
        if(p.Status!=ProjectStatus.Archived)
        {
            if(ImGui.MenuItem(Word("Edit Project"))) EditProject(p);
            if(ImGui.MenuItem(Word("Rename"))) Ask(WindowKind.RenameProject,Word("Project name"),p.Name,name=>Keep(store.Save(p with { Name=name })));
            if(ImGui.MenuItem(Word("Project Settings"))) ProjectSettings(p);
            if(ImGui.MenuItem(Word("Reset Project"))) Ask(WindowKind.ResetProject,Word("Reset all progress and overrides for ")+p.Name+Word("? Current goals may complete again."),null,_=>Keep(store.Reset(p)));
        }
        if(ImGui.MenuItem(Word("Duplicate Project"))) { var copy=store.Duplicate(p); Keep(copy); OpenProject(copy.Id); }
        if(ImGui.MenuItem(Word("Save as Preset"))) EditPreset(p.Definition.Duplicate(p.Name));
        if(ImGui.BeginMenu(Word("Set Status")))
        {
            try
            {
                foreach(var status in Enum.GetValues<ProjectStatus>())
                    if(status!=p.Status && ImGui.MenuItem(Word(status.ToString()))) Keep(store.ChangeStatus(p,status));
            }
            finally { ImGui.EndMenu(); }
        }
        if(ImGui.MenuItem(Word("Delete Project"))) Ask(WindowKind.DeleteProject,Word("Delete project ")+p.Name+Word(" and its progress?"),null,_=>
        {
            store.Delete(p); goals.Forget(id); projects.Remove(id); detached.Remove(id);
            layout.InFolder.Remove(id); layout.Expanded.Remove(id); dirty=true;
        });
    }

    private bool CanCloseEditor()=>dialog==null && !showLinks && !ImGui.IsAnyItemActive()
        && !ImGui.IsPopupOpen("",ImGuiPopupFlags.AnyPopup);

    private void ConfirmDraftClose(Draft e)
    {
        ShowDialog(WindowKind.UnsavedDraft,Word("Unsaved changes"),()=>
        {
            ImGui.TextWrapped(e.Name);
            ImGui.TextWrapped(Word("Save changes before closing?"));
            // Resume on the editor frame so nested backup questions have the editor as owner.
            if(Primary(Word("Save"))) { e.SaveRequested=true; flow.Close(); return; }
            Flow(11);
            if(Btn(Word("Discard"))) { editor=null; ResetLinks(); flow.Close(); return; }
            Flow(11);
            if(Cancel()) flow.Close();
        },EditorId(e));
    }

    partial void DrawEditor()
    {
        if(editor is not {} e) return;
        // Never feed the initiating Escape into the confirmation drawn later this frame.
        if(e.ConfirmClose && dialog==null)
        {
            e.ConfirmClose=false;
            ConfirmDraftClose(e);
        }
        bool show=true;
        bool cancelled=false;
        Window(EditorId(e),e.Template?Word("Preset editor"):Word("Project editor"),ref show,()=>
        {
            if(e.SaveRequested) { e.SaveRequested=false; SaveDraft(e); return; }
            string summary=StructureSummary(e.Data);
            float actions=ButtonWidth(Word("Save"))+ButtonWidth(Word("Cancel"))+ButtonWidth(Word("Edit"))+2*Gap;
            var at=ImGui.GetCursorScreenPos();
            bool inline=ImGui.GetContentRegionAvail().X>actions+Unit*15;
            Lab.Title(Word(e.Template?"Preset editor":"Project editor").ToUpperInvariant(),e.Name,summary,inline?actions/Lab.Scale+22:0);
            // Title reserves the full card. Exclude the inline actions from its press target.
            float actionsX=ImGui.GetContentRegionAvail().X-actions-Space*2;
            bool onTitle=!inline || ImGui.GetMousePos().X<at.X+actionsX;
            bool titlePressed=onTitle && ImGui.IsItemClicked();
            if(onTitle) Tip(e.Name+"\n"+summary+"\n"+e.Data.Description);
            var below=ImGui.GetCursorScreenPos();
            if(inline) ImGui.SetCursorScreenPos(at+new Vector2(actionsX,
                ((Lab.Width<=850?68:76)*Lab.Scale-ImGui.GetFrameHeight())/2));
            if(Primary(Word("Save"))) { SaveDraft(e); return; }
            Same(); if(Btn(Word("Cancel")) || CanCloseEditor() && KeyPressed(ImGuiKey.Escape)) { cancelled=true; return; }
            Same();
            bool editClicked=Btn(Word("Edit"));
            details=Presentation.EditorDetails(details,titlePressed,editClicked);
            if(inline) ImGui.SetCursorScreenPos(below); else Flow(16);
            Automation(e.Data,null);
            if(details)
            {
                ImGui.SetNextItemWidth(-1);
                ImGui.InputTextWithHint("##title",Word("Name"),ref e.Name,140);
                var desc=e.Data.Description;
                ImGui.SetNextItemWidth(-1);
                if(ImGui.InputTextWithHint("##desc",Word("Description"),ref desc,1024)) e.Data.Description=desc;
            }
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
        });
        if((!show || cancelled) && editor==e && dialog==null)
        {
            if(e.Snapshot()!=e.Initial) e.ConfirmClose=true;
            else editor=null;
        }
        if(editor==null && dialog==null && (!show || cancelled || e.Template || e.Project!=null))ReturnFocus(editorOwner);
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
    private void SaveDraft(Draft e)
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
                editor=null;
            }
            if(migration.Changes.Any(x=>x.Type==ChangeType.Structure || x.Type==ChangeType.Materials))
            {
                Ask(WindowKind.SaveChanges,string.Join("\n",Differences(latest,migration))+Word("\nSave with backup?"),null,_=>Commit());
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

        var original=e;
        e=new Draft(e.Data,e.Name,e.Template,e.Project,e.Source) { Inventory=e.Inventory with { Sources=e.Inventory.Sources.ToHashSet() } };

        bool inventoryOpen=true;
        ShowDialog(e.Template?WindowKind.PresetSettings:WindowKind.ProjectSettings,Word(e.Template?"Preset settings":"Project settings"),()=>
        {
            if(!e.Template && Lab.Fold("sources",Word("General · Inventory sources"),ref inventoryOpen))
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
            if(Primary(Word("Apply to draft"))) { original.Inventory=e.Inventory; flow.Close();}
            Same(); if(Cancel()) flow.Close();
        },EditorId(original));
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
