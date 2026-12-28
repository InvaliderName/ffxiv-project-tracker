using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private (Guid Owner,Guid Node)? dragging;
    private static string Scope(bool individual)=>individual?Word("Individual"):Word("Shared");

    private static void ScopeChoice(ref bool individual)
    {
        if(ImGui.RadioButton("[=] "+Scope(false),!individual)) individual=false;
        Tip(Word("Apply changes to your group"));
        Same();
        if(ImGui.RadioButton("[•] "+Scope(true),individual)) individual=true;
        Tip(Word("Keep this requirement here only"));
    }

    private void ScopeButton(IScopedRequirement line,Func<RequirementPlan> toggle)
    {
        bool local=line.Individual;
        bool wide=ImGui.GetContentRegionAvail().X>43*Unit;
        var label=(local?"[•]":"[=]")+(wide?" "+Scope(local):"");
        ImGui.PushStyleColor(ImGuiCol.Text,local?Gold:Violet);
        bool clicked;
        try { clicked=Btn(label,Scope(local)+" · "+(local?Word("Share with group"):Word("Detach this requirement"))); }
        finally { ImGui.PopStyleColor(); }
        if(clicked) Review([toggle()],false);
        Same();
    }

    private void Review(List<RequirementPlan> plans,bool closePicker)
    {
        void Apply()
        {
            foreach(var plan in plans) plan.Apply(true);
            if(closePicker) flow.Close(true);
        }
        if(!plans.Any(p=>p.NeedsConfirmation)) { Apply(); return; }
        string Detail(IScopedRequirement? x)=>x switch
        {
            Material m=>Line(m),
            Requirement g=>Summary(g),
            _=>Word("Absent")
        };
        var rows=plans.SelectMany(p=>p.Changes).Select(change=>
            PathFor(editor!.Data,change.Owner)+" · "+(change.Excluded
                ? Word("Keep unchanged")+" · "+Detail(change.Before)
                : Detail(change.Before)+" → "+Detail(change.After)));
        Ask(WindowKind.ReviewRequirements,Word("Review group changes")+"\n"+string.Join("\n",rows)+"\n"+Word("Apply only to compatible members?"),null,_=>Apply());
    }

    private void Automation(Node node, Node? parent)
    {
        var d=editor!.Data;
        var tree=new Structure(d);
        Node? Above(Node n) => n switch
        {
            Step s=>tree.Owner(s),
            Phase ph=>d.Instances.Single(i=>i.Id==ph.Target),
            Instance=>d,
            _=>null
        };
        Node? inherited=null;
        for(var a=parent;a!=null;a=Above(a)) if(a.Automatic) inherited=a;
        var value=inherited!=null || node.Automatic;
        if(inherited!=null)
        {
            Chip("Auto",Green);
            Tip(Word("Automatic completion inherited from ")+inherited.Name);
        }
        else
        {
            if(Lab.Option(parent==null?Word("Automatic Completion"):"Auto##"+node.Id,ref value))
            {
                if(node is Requirement g && parent!=null) Review([tree.PlanGoal(parent,g,g with { Automatic=value })],false);
                else node.Automatic=value;
            }
            Tip(Word("Automatic completion · supported goals only. Consumption stays manual."));
        }
    }

    private static bool HasAllocation(Node n) => n is Phase ph && (ph.Materials.Any() || ph.Steps.Any(s=>s.Materials.Any()));

    partial void EditNode(Structure tree,Node n,Node parent,Canvas canvas,float x,float cy)
    {
        var d=editor!.Data;
        void Move(int offset)
        {
            if(n is Instance i)
            {
                int index=d.Instances.IndexOf(i);
                if(index+offset<0 || index+offset>=d.Instances.Count) return;
                d.Instances.RemoveAt(index); d.Instances.Insert(index+offset,i);
            }
            else tree.Move(parent,n,offset);
        }
        if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) ImGui.OpenPopup("node");
        if(ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left)) dragging=(parent.Id,n.Id);
        if(dragging is {} from && from.Owner==parent.Id && from.Node!=n.Id &&
            ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem) && ImGui.IsMouseReleased(ImGuiMouseButton.Left))
        {
            var order=(parent is Preset ? d.Instances.Cast<Node>() : tree.Children(parent)).Select(x=>x.Id).ToList();
            int origin=order.IndexOf(from.Node), dest=order.IndexOf(n.Id);
            if(origin>=0 && dest>=0) deferred=()=>
            {
                if(parent is Preset)
                {
                    var item=d.Instances[origin];
                    d.Instances.RemoveAt(origin);
                    d.Instances.Insert(dest,item);
                }
                else tree.Move(parent,tree.Children(parent).ElementAt(origin),dest-origin);
            };
        }
        if(canvas.Button("•••",x,cy-13,40,0,26)) ImGui.OpenPopup("node");
        Tip(Word("Edit, move, duplicate or delete"));
        if(ImGui.BeginPopup("node"))
        {
            try
            {
                if(n is not Step && ImGui.MenuItem("+ "+(n is Instance?"Phase":Word("Step"))))
                    Ask(n is Instance?WindowKind.NewPhase:WindowKind.NewStep,Word(n is Instance?"New phase":"New step"),"",name=>tree.Add(n,name));
                if(n is not Instance)
                {
                    if(ImGui.MenuItem(Word("+ Item"))) ItemPicker(tree,n);
                    if(ImGui.MenuItem(Word("+ Goal"))) GoalPicker(tree,n);
                    if(ImGui.MenuItem(Word("+ Task"))) TaskDialog(tree,n);
                }
                ImGui.Separator();
                if(ImGui.MenuItem(Word("Manage group"))) Inspect(n);
                Automation(n,parent);
                if(ImGui.MenuItem(Word("Rename"))) Ask(WindowKind.Rename,"Name",n.Name,name=>tree.EditText(n,name));
                if(ImGui.MenuItem(Word("Description"))) Ask(WindowKind.Description,Word("Description"),n.Description,description=>tree.EditText(n,description:description),true);
                if(n is Step step && ImGui.MenuItem(step.Manual?Word("Remove manual task"):Word("Require manual task"))) step.Manual=!step.Manual;
                if(n is Step { Manual:true }) Tip(Word("Completion needs a deliberate action."));
                if(ImGui.MenuItem(Word("Move up"))) deferred=()=>Move(-1);
                if(ImGui.MenuItem(Word("Move down"))) deferred=()=>Move(1);
                if(ImGui.MenuItem(Word("Duplicate"))) deferred=()=>
                {
                    if(n is Instance inst) tree.Duplicate(inst);
                    else tree.Add(parent,n.Name+Word(" (copy)"),n);
                };
                if(ImGui.MenuItem(Word("Delete"))) Ask(WindowKind.DeleteNode,Word("Remove ")+n.Name+Word(" and its mapped copies from the draft?"),null,_=>
                {
                    if(n is Instance inst) tree.DeleteInstance(inst); else tree.Remove(parent,n);
                });
            }
            finally { ImGui.EndPopup(); }
        }
    }

    private readonly HashSet<Guid> totalEdits=[];
    partial void EditLines(Structure tree,Node n,Phase phase,PhaseDistribution dist)
    {
        bool totals=false;
        if(n is Phase && HasAllocation(n))
        {
            totals=totalEdits.Contains(n.Id);
            if(Lab.Fold("##editTotal",Word("Phase totals"),ref totals))
            {
                ImGui.PushID("sums");
                try { MaterialFields(); }
                finally { ImGui.PopID(); }
            }
            if(totals)totalEdits.Add(n.Id);else totalEdits.Remove(n.Id);
            if(!totals)
                foreach(var m in Structure.Lines(n))
                {
                    var free=dist.Items.Single(r=>r.Key==m.Key).Unassigned;
                    if(free<=0)continue;
                    RequirementRow(m.Item,ItemName(m.Item),Q(m.Quality),false,null,free,true,null,settings.EditorIcons);
                    Tip($"{ItemName(m.Item)} · {Word("Unassigned")} {free} / {m.Quantity} · {Word("Phase totals")}");
                }
        }
        else MaterialFields();
        void MaterialFields()
        {
            foreach(var m in Structure.Lines(n).ToArray())
            {
                var row=dist.Items.Single(r=>r.Key==m.Key);
                ImGui.PushID(m.Key.ToString());
                try
                {
                    int qty=m.Quantity;
                    Inset(Space);
                    ScopeButton(m,()=>tree.PlanMaterial(n,m.Key,m with { Individual=!m.Individual }));
                    Icon(m.Item,settings.EditorIcons);
                    var title=ItemName(m.Item)+" · "+Q(m.Quality);
                    float space=ImGui.GetContentRegionAvail().X;
                    bool wrap=space<24*Unit;
                    float nameWidth=Math.Max(1,wrap?space:space-18*Unit);
                    Caption(ImGui.GetCursorScreenPos(),nameWidth,ImGui.GetFrameHeight(),title,System.Numerics.Vector4.One);
                    ImGui.Dummy(new System.Numerics.Vector2(nameWidth,ImGui.GetFrameHeight()));
                    Tip(title);
                    if(!wrap) Same();
                    ImGui.SetNextItemWidth(Unit*7);
                    if(ImGui.InputInt("##quantity",ref qty)) tree.MaterialChange(n,m.Key,m with {Quantity=qty});
                    Same();
                    if(Btn("•••",Word("Edit")+" / "+Word("Remove from draft"))) ImGui.OpenPopup("itemMenu");
                    if(ImGui.BeginPopup("itemMenu"))
                    {
                        try
                        {
                            if(ImGui.MenuItem(Word("Quality, acquisition and notes"))) EditMaterial(tree,n,m);
                            if(ImGui.MenuItem(Word("Remove from draft"))) tree.MaterialChange(n,m.Key,null);
                        }
                        finally { ImGui.EndPopup(); }
                    }
                    Same();
                    Chip($"{row.Assigned}/{row.Total}",AllocationColor(row.Status));
                    Tip($"Phase {row.Total} · {Word("Assigned")} {row.Assigned} · {Word("Free")} {row.Unassigned} · {Word("Excess")} {row.Excess}\n"+
                        string.Join("\n",row.Steps.Select(x=>$"{x.Name} × {x.Quantity}")));
                }
                finally { ImGui.PopID(); }
            }
        }
        foreach(var g in tree.Goals(n))
        {
            ImGui.PushID(g.Id.ToString());
            try
            {
                ScopeButton(g,()=>tree.PlanGoal(n,g,g with { Individual=!g.Individual }));
                if(!g.IsTask){Automation(g,n); Same();}
                if(Btn("•••",Word("Edit")+" / "+Word("Remove from draft"))) ImGui.OpenPopup("goalMenu");
                if(ImGui.BeginPopup("goalMenu"))
                {
                    try
                    {
                        if(g.IsTask)
                        {
                            if(ImGui.MenuItem(Word("Edit")))TaskDialog(tree,n,g);
                            if(ImGui.MenuItem(Word("Duplicate")))Review([tree.PlanGoal(n,null,g with {Name=g.Name+Word(" (copy)")})],false);
                            if(ImGui.MenuItem(Word("Move up")))tree.MoveTask(n,g,-1);
                            if(ImGui.MenuItem(Word("Move down")))tree.MoveTask(n,g,1);
                        }
                        else if(ImGui.MenuItem(Word("Edit"))) GoalPicker(tree,n,g);
                        if(ImGui.MenuItem(Word("Remove from draft"))) tree.GoalChange(n,g,null);
                    }
                    finally { ImGui.EndPopup(); }
                }
                Same();
                if(g.IsTask)
                {
                    ClippedLabel($"{g.Name} × {g.TaskLimit}");
                    Tip(Summary(g));
                    continue;
                }
                Icon(g.Target.Row,settings.EditorIcons,g.Target.Kind);
                ClippedLabel($"{GoalName(g.Target)} · {g.Target.Minimum?.ToString()??Word("Unlock")}");
            }
            finally { ImGui.PopID(); }
        }
    }

    private static Quality QualityChoice(Quality value)
    {
        foreach(var q in Enum.GetValues<Quality>())
        {
            if(q!=Quality.Any) Same();
            if(ImGui.RadioButton(Q(q),q==value)) value=q;
        }
        return value;
    }
    private void EditMaterial(Structure tree,Node n,Material m)
    {
        string notes=m.Notes??"", source=m.Acquisition??"";
        var quality=m.Quality;
        ShowDialog(WindowKind.EditMaterial,Word("Edit material"),()=>
        {
            ImGui.TextWrapped(ItemName(m.Item));
            quality=QualityChoice(quality);
            ImGui.Separator();
            ImGui.TextColored(Gray,Word("Optional information"));
            ImGui.InputTextWithHint(Word("Acquisition"),Word("Market Board, vendor, crafting"),ref source,256);
            ImGui.InputTextWithHint(Word("Notes"),Word("Personal notes"),ref notes,512);
            bool duplicate=quality!=m.Quality && Structure.Lines(n).Any(x=>x.Key==new MaterialKey(m.Item,quality));
            if(duplicate) Warning(Word("Quality already present"));
            if(!duplicate && (Btn(Word("Save")) || KeyPressed(ImGuiKey.Enter)))
            {
                var next=m with { Quality=quality,Acquisition=source,Notes=notes };
                Review([tree.PlanMaterial(n,m.Key,next)],true);
            }
            Same(); if(Cancel()) flow.Close();
        });
    }

    private void ItemPicker(Structure tree,Node node)
    {
        var phase=node as Phase ?? tree.Owner((Step)node);
        bool restricted=node is Step, perStep=false, individual=false;
        var quality=Quality.Any;
        int quantity=1;
        string search="";
        Dictionary<MaterialKey,int> chosen=[];
        List<(MaterialKey Key,string Name)> hits=[];
        void Refresh()
        {
            IEnumerable<(MaterialKey Key,string Name)> options=restricted
                ? phase.Materials.Select(m=>(m.Key,ItemName(m.Item)))
                : Names.Select(x=>(new MaterialKey(x.Key,quality),x.Value));
            hits=options.Where(x=>Search.Match(x.Name,search)||x.Key.Item.ToString()==search).OrderBy(x=>x.Name).ToList();
        }
        Refresh();
        bool resetResults=true;
        ShowDialog(WindowKind.Materials,Word("Add materials"),()=>
        {
            if(resetResults) ImGui.SetScrollY(0);
            ScopeChoice(ref individual);
            if(node is Step)
            {
                if(ImGui.RadioButton(Word("Phase items"),restricted)) { restricted=true; Refresh(); }
                Same(); if(ImGui.RadioButton(Word("All items"),!restricted)) { restricted=false; Refresh(); }
            }
            else Lab.Option(Word("Create a step for each item"),ref perStep);
            if(!restricted)
            {
                var prior=quality;
                quality=QualityChoice(quality);
                if(prior!=quality) Refresh();
            }
            ImGui.SetNextItemWidth(-1);
            if(ImGui.InputTextWithHint("##find",Word("Item name, * or ID"),ref search,120)) Refresh();
            ImGui.SetNextItemWidth(9*Unit);
            ImGui.InputInt(Word("Quantity"),ref quantity);
            Flow(10); if(Btn(Word("Set all"))) foreach(var key in chosen.Keys.ToArray()) chosen[key]=quantity;
            ImGui.BeginChild("results",new System.Numerics.Vector2(0,Math.Max(9*Unit,ImGui.GetContentRegionAvail().Y-(2+chosen.Count)*ImGui.GetFrameHeightWithSpacing())),true);
            try
            {
                if(resetResults) { ImGui.SetScrollY(0); resetResults=false; }
                float height=ImGui.GetFrameHeightWithSpacing();
                int start=Math.Clamp((int)(ImGui.GetScrollY()/height)-2,0,hits.Count);
                int end=Math.Min(start+Math.Max(32,(int)(ImGui.GetWindowHeight()/height)+5),hits.Count);
                if(start>0) ImGui.Dummy(new(1,start*height));
                for(int i=start;i<end;i++)
                {
                    var (key,name)=hits[i];
                    bool picked=chosen.ContainsKey(key);
                    if(Lab.Option("##"+key,ref picked))
                    {
                        if(picked) chosen[key]=quantity; else chosen.Remove(key);
                    }
                    Same(); Icon(key.Item,settings.EditorIcons); ClippedLabel($"{ItemName(key.Item)} · {Q(key.Quality)}");
                }
                if(end<hits.Count) ImGui.Dummy(new(1,(hits.Count-end)*height));
            }
            finally { ImGui.EndChild(); }
            foreach(var key in chosen.Keys.ToArray())
            {
                int count=chosen[key];
                ImGui.SetNextItemWidth(115);
                if(ImGui.InputInt($"{ItemName(key.Item)} · {Q(key.Quality)}##{key}",ref count)) chosen[key]=count;
            }
            bool mixed=!perStep && chosen.Keys.Any(key=>Structure.Lines(node).Any(x=>x.Key==key && x.Individual!=individual));
            if(mixed) Warning(Word("Change the existing row's scope first"));
            if(!mixed && (Btn($"{Word("Add selected")} ({chosen.Count})") || KeyPressed(ImGuiKey.Enter)) && chosen.Count>0 && chosen.Values.All(q=>q>0))
            {
                if(!perStep && chosen.Any(x=>(long)(Structure.Lines(node).Find(m=>m.Key==x.Key)?.Quantity??0)+x.Value>int.MaxValue)) throw new InvalidOperationException(Word("Quantity too large"));
                List<RequirementPlan> plans=[];
                foreach(var (key,count) in chosen)
                {
                    var target=perStep ? tree.Add(phase,ItemName(key.Item)) : node;
                    var prior=Structure.Lines(target).Find(m=>m.Key==key);
                    var material=prior==null?new Material(key.Item,count,key.Quality){Individual=individual}:prior with { Quantity=checked(prior.Quantity+count) };
                    plans.Add(tree.PlanMaterial(target,key,material));
                }
                Review(plans,true);
            }
            Same(); if(Cancel()) flow.Close();
        });
    }

    private void GoalPicker(Structure tree,Node node,Requirement? old=null)
    {
        bool individual=old?.Individual??false;
        var kind=old?.Target.Kind??GoalKind.Mount;
        int level=(int)(old?.Target.Minimum??1);
        string search="";
        uint row=old?.Target.Row??0;
        string name=old?.Name??"";
        var all=goals.Catalog(kind).ToArray();
        ShowDialog(WindowKind.Goals,Word("Requirement"),()=>
        {
            if(old==null) ScopeChoice(ref individual);
            foreach(var type in new[]{GoalKind.Mount,GoalKind.JobLevel})
                if(ImGui.RadioButton(Word(type.ToString()),type==kind) && kind!=type)
                {
                    kind=type; row=0; name=""; all=goals.Catalog(kind).ToArray();
                }
            if(kind==GoalKind.JobLevel) ImGui.InputInt(Word("Level"),ref level);
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##goal",Word("Search by name or ID"),ref search,100);
            ImGui.BeginChild("targets",new System.Numerics.Vector2(0,Math.Max(9*Unit,ImGui.GetContentRegionAvail().Y-2*ImGui.GetFrameHeightWithSpacing())),true);
            try
            {
                foreach(var hit in all.Where(x=>Search.Match(x.Name,search)||x.Id.ToString()==search))
                {
                    Icon(hit.Id,settings.EditorIcons,kind);
                    if(ImGui.Selectable(hit.Name+"##"+hit.Id,hit.Id==row)) { row=hit.Id;name=hit.Name; }
                    if(LabelWidth(hit.Name)>ImGui.GetItemRectSize().X) Tip(hit.Name);
                }
            }
            finally { ImGui.EndChild(); }
            if((Btn(Word("Save")) || KeyPressed(ImGuiKey.Enter)) && row>0 && (kind==GoalKind.Mount || level>0))
            {
                Review([tree.PlanGoal(node,old,new Requirement { Individual=individual, Name=name, Target=new(kind,row,kind==GoalKind.JobLevel?level:null), Automatic=old?.Automatic??false })],true);
            }
            Same(); if(Cancel()) flow.Close();
        });
    }
}
