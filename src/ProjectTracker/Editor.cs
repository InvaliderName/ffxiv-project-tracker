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
    }
    private Draft? editor;
    private Action? deferred;
    private void Start(Draft draft)
    {
        if (editor != null) throw new InvalidOperationException(Word("Save or cancel the open draft first."));
        layout.Expanded.Remove(Guid.Empty);
        editor=draft; focusEditor=true;
        dialog=null;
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
        caption=Word("Create project");
        dialog=()=>
        {
            if (Btn(Word("Empty Project"))) Start(new(Structure.Empty(Word("New project")),Word("New project"),false,null,null));
            ImGui.Separator(); Text(Word("From Preset"));
            foreach(var d in presets.Values.OrderBy(x=>x.Name))
                if (Btn(d.Name+"##"+d.Id)) FromPreset(d);
            if (Cancel()) dialog=null;
        };
    }
    private static bool Cancel() => Btn(Word("Cancel")) || ImGui.IsKeyPressed(ImGuiKey.Escape);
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
            if (ImGui.MenuItem(Word("Rename"))) Ask(Word("Preset name"),d.Name,name=>SavePreset(d with { Name=name }));
            if (ImGui.MenuItem(Word("Duplicate"))) EditPreset(d.Duplicate(d.Name+Word(" (copy)")));
            if (ImGui.MenuItem(Word("Delete"))) Ask(Word("Delete preset ")+d.Name+Word("? Existing projects will remain available."),null,_=>
            {
                library.Delete(id,d.Version); presets.Remove(id); catalog.InFolder.Remove(id); dirty=true;
            });
            return;
        }
        var p=projects[id];
        if(p.Status!=ProjectStatus.Archived)
        {
            if(ImGui.MenuItem(Word("Edit Project"))) EditProject(p);
            if(ImGui.MenuItem(Word("Rename"))) Ask(Word("Project name"),p.Name,name=>Keep(store.Save(p with { Name=name })));
            if(ImGui.MenuItem(Word("Project Settings"))) ProjectSettings(p);
            if(ImGui.MenuItem(Word("Reset Project"))) Ask(Word("Reset all progress and overrides for ")+p.Name+Word("? Current goals may complete again."),null,_=>Keep(store.Reset(p)));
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
        if(ImGui.MenuItem(Word("Delete Project"))) Ask(Word("Delete project ")+p.Name+Word(" and its progress?"),null,_=>
        {
            store.Delete(p); goals.Forget(id); projects.Remove(id); detached.Remove(id);
            layout.InFolder.Remove(id); layout.Expanded.Remove(id); dirty=true;
        });
    }

    partial void DrawEditor()
    {
        if(editor is not {} e) return;
        bool show=true;
        Window((e.Template?Word("Preset editor"):Word("Project editor"))+"###PTeditor",ref show,()=>
        {
            var at=ImGui.GetCursorScreenPos();
            float width=ImGui.GetContentRegionAvail().X;
            float line=ImGui.GetFrameHeightWithSpacing();
            float inner=Math.Max(1,width-2*Unit);
            string saveLabel=Word("Save"), cancelLabel=Word("Cancel");
            string options=e.Template?Word("Preset Settings"):Word("Project Settings");
            float buttons=ButtonWidth(saveLabel)+ButtonWidth(cancelLabel)+Gap;
            bool stack=inner<ButtonWidth(options)+ButtonWidth(Word("+ Instance"))+ButtonWidth(Word("Automatic Completion"))+4*Gap;
            Panel(at,new Vector2(width,line*(stack?5:4)+Unit*1.65f));
            FoldSpace(Unit*.8f); Inset(Unit);
            Caption(ImGui.GetCursorScreenPos(),inner-buttons-Gap,ImGui.GetFrameHeight(),e.Name,Vector4.One,1.42f);
            ImGui.Dummy(new Vector2(Math.Max(1,inner-buttons-Gap),ImGui.GetFrameHeight()));
            Tip(e.Name);
            Same();
            if(Primary(saveLabel)) { SaveDraft(e); return; }
            Same(); if(Btn(cancelLabel) || dialog==null && ImGui.IsKeyPressed(ImGuiKey.Escape)) { editor=null; return; }
            Inset(Unit);
            ImGui.SetNextItemWidth(inner);
            ImGui.InputText("##title",ref e.Name,140);
            Tip(Word("Name"));
            var desc=e.Data.Description;
            Inset(Unit);
            ImGui.SetNextItemWidth(inner);
            if(ImGui.InputTextWithHint("##desc",Word("Description"),ref desc,1024)) e.Data.Description=desc;
            Inset(Unit);
            Automation(e.Data,null);
            if(stack) Inset(Unit); else Same();
            if(Btn(options)) SettingsDialog(e);
            Same(); if(Btn(Word("+ Instance"))) Ask(Word("New instance"),"",name=>e.Data.Instances.Add(new(){Name=name}));
            ImGui.Dummy(new Vector2(1,Unit));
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
        var definition=e.Template || e.Project?.Standalone==true || e.Project==null && e.Source==null ? e.Data with { Name=e.Name } : e.Data;
        var issues=Validation.Errors(definition,id=>Names.ContainsKey(id)).Select(x=>Presentation.Issue(x,ItemName,german)).ToList();
        if(string.IsNullOrWhiteSpace(e.Name)) issues.Add(Word("Name required"));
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
                throw new InvalidOperationException(Word("Project changed. Reopen editor."));
            var migration=store.PreviewEdit(latest,e.Data);
            void Commit()
            {
                Keep(store.Edit(latest,e.Data,e.Name,inventory:e.Inventory));
                editor=null;
            }
            if(migration.Changes.Any(x=>x.Type==ChangeType.Structure || x.Type==ChangeType.Materials))
            {
                Ask(string.Join("\n",Differences(latest,migration))+Word("\nSave with backup?"),null,_=>Commit());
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
        caption=e.Template?Word("Preset settings"):Word("Project settings");
        var original=e;
        e=new Draft(System.Text.Json.JsonSerializer.Deserialize<Preset>(System.Text.Json.JsonSerializer.Serialize(e.Data))!,e.Name,e.Template,e.Project,e.Source) { Inventory=e.Inventory with { Sources=e.Inventory.Sources.ToHashSet() } };

        MatrixModel instances=new(groupOrder),phases=new(groupOrder),steps=new(groupOrder);
        bool[] expanded=[true,true,true];
        bool byGroup=false;
        matrixPages.Clear();
        dialog=()=>
        {
            if(!e.Template && ImGui.CollapsingHeader(Word("General · Inventory sources"),ImGuiTreeNodeFlags.DefaultOpen))
            {

                bool first=true;
                foreach(var source in Enum.GetValues<Source>())
                {
                    bool use=e.Inventory.Sources.Contains(source);
                    string name=source switch { Source.Company=>Word("FC Chest"),Source.Bags=>Word("Character Inventory"),Source.Premium=>Word("Premium Saddlebags"),_=>Word(source.ToString()) };
                    if(!first) Flow(LabelWidth(name)/Unit+3);
                    first=false;
                    if(ImGui.Checkbox(name,ref use)) { if(use)e.Inventory.Sources.Add(source);else e.Inventory.Sources.Remove(source); }
                }
            }
            if(ImGui.RadioButton(Word("Structure order"),!byGroup)) byGroup=false;
            Same(); if(ImGui.RadioButton(Word("Synchronization group"),byGroup)) byGroup=true;
            var a=instances.Rows<Instance>(e.Data,byGroup);
            var b=phases.Rows<Phase>(e.Data,byGroup);
            var c=steps.Rows<Step>(e.Data,byGroup);
            var room=ImGui.GetContentRegionAvail();
            var line=ImGui.GetFrameHeightWithSpacing();
            float[] requested=[MatrixHeight(a,instances.Groups.Count,room.X),
                MatrixHeight(b,phases.Groups.Count,room.X), MatrixHeight(c,steps.Groups.Count,room.X)];
            for(int i=0;i<3;i++) if(!expanded[i]) requested[i]=0;
            float fixedSpace=(4+expanded.Count(x=>x))*line+3*ImGui.GetStyle().ItemSpacing.Y;
            var heights=MatrixModel.Heights(requested,room.Y-fixedSpace,line*3.5f);
            Matrix<Instance>(e,instances,a,Word("Instance groups"),heights[0],expanded,0);
            Matrix<Phase>(e,phases,b,Word("Phase groups"),heights[1],expanded,1);
            Matrix<Step>(e,steps,c,Word("Step groups"),heights[2],expanded,2);
            if(Primary(Word("Apply to draft"))) {original.Data=e.Data; original.Inventory=e.Inventory; dialog=null;}
            Same(); if(Cancel()) dialog=null;
        };
    }
    private void FusionDialog(Draft e,Guid member,string groupName)
    {
        var previous=dialog;
        Dictionary<Guid,Guid> choices=[];
        var tree=new Structure(e.Data);
        var plan=tree.Preview(member);
        var priorTitle=caption;
        caption=Word("Merge preview")+" · "+groupName;
        void Back(){ dialog=previous;caption=priorTitle; }
        Dictionary<Guid,Fusion> options=[];
        dialog=()=>
        {
            ImGui.TextWrapped(Word("Individual requirements stay with their owners."));
            Text(Word("Open decisions")+" · "+plan.Conflicts.Count);
            var members=tree.Peers(tree.Nodes.First(x=>x.Id==member)).Select(x=>PathFor(e.Data,x));
            ImGui.TextWrapped(string.Join(" ↔ ",members));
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
                if(Primary(Word("Apply to draft"))) { e.Data=plan.Draft; Back(); }
            }
            if(Cancel()) Back();
        };
    }

    partial void ComparePreset(Project p,Preset current)
    {
        caption=Word("Compare with ")+current.Name;
        Dictionary<string,Choice> answers=[];
        bool newer=current.Version>p.Definition.Version;
        Migration Preview()=>newer ? store.Preview(p,current.Version,choices:answers) : store.PreviewEdit(p,current);
        var plan=Preview();
        var localChanges=LocalChanges(p.Basis??p.Definition,p.Definition).ToArray();
        dialog=()=>
        {
            Text($"{p.Name} · v{p.Definition.Version} → v{current.Version}");
            if(localChanges.Length>0 && ImGui.CollapsingHeader(Word("Local project")+" · "+localChanges.Length))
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
                    Ask(Word("Apply these changes with a backup?"),null,_=>
                    {
                        Keep(newer?store.Upgrade(p,current.Version,choices:answers):store.Edit(p,current,p.Name));
                        dialog=null;
                    });
            }
            if(Cancel()) dialog=null;
        };
    }
}
