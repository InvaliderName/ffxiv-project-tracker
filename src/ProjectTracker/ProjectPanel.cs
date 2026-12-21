using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using ProjectTracker.Core;
using Item = Lumina.Excel.Sheets.Item;
using Mount = Lumina.Excel.Sheets.Mount;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private readonly Dictionary<Guid, Filters> filters = [];
    private readonly Dictionary<uint,ISharedImmediateTexture?> icons = [];
    private readonly Dictionary<Guid,(Preset Local,Preset Current,bool Different)> comparison = [];
    private void Icon(uint row,bool enabled,GoalKind? kind = null)
    {
        if (!settings.Icons || !enabled) return;
        try
        {
            uint icon = kind switch
            {
                GoalKind.Mount => data.GetExcelSheet<Mount>().TryGetRow(row,out var mount) ? (uint)mount.Icon : 0u,
                GoalKind.JobLevel => 62100u + row,
                _ => data.GetExcelSheet<Item>().TryGetRow(row,out var item) ? (uint)item.Icon : 0u
            };
            if (icon == 0) return;
            if (!icons.TryGetValue(icon,out var texture))
            {
                icons[icon] = null;
                icons[icon] = texture = Textures.GetFromGameIcon(new GameIconLookup(icon));
            }
            if (texture != null && texture.TryGetWrap(out var wrap,out _))
            {
                ImGui.Image(wrap.Handle,new Vector2(ImGui.GetTextLineHeight()));
                Same();
            }
        }
        catch (Exception) { /* Text remains usable if an optional icon cannot load. */ }
    }

    private static Vector4 Color(double? ratio) => ratio == null ? Gray : ratio <= 0 ? Red : ratio >= 1 ? Green : Gold;
    private void Bar(string name,long? amount,long total,bool? closed=null,float width=-1,Vector4? accent=null,float scale=1)
    {
        double? ratio = total > 0 ? (double?)amount / total : closed == true ? 1 : 0;
        if (closed == false && ratio >= 1) ratio = .99;
        var pos=ImGui.GetCursorScreenPos();
        float w=Math.Max(1,width<0?ImGui.GetContentRegionAvail().X:width);
        float h=ImGui.GetFrameHeight();
        var tone=Color(ratio);
        var suffix = closed == true ? $"{Word("Done")} · {total}" : amount == null ? $"? / {total}" :
            $"{amount} / {total}  {(closed == false && amount == total ? Word("Open") : $"{Math.Min(1,ratio ?? 0)*100:0}%")}";
        float digits=LabelWidth(suffix);
        var (label,track)=Presentation.MeterSpace(w,Unit,digits,name.Length==0);
        float x=Math.Max(0,w-digits);
        Caption(pos,label,h,name,accent??Vector4.One,scale);
        Caption(pos+new Vector2(x,0),w-x,h,suffix,tone);
        if(track>0) Gauge(pos+new Vector2(x-Unit*.7f-track,h/2-Unit*.2f),track,Unit*.4f,ratio,tone);
        ImGui.Dummy(new Vector2(w,h));
        if(LabelWidth(name)*scale>label || digits>w) Tip(name+" · "+suffix);
    }

    private void ProjectHeader(Project p,bool pop)
    {
        var d=p.Definition;
        var at=ImGui.GetCursorScreenPos();
        float width=ImGui.GetContentRegionAvail().X, pad=Unit, inner=Math.Max(1,width-2*pad);
        float h=ImGui.GetFrameHeight(), line=h+ImGui.GetStyle().ItemSpacing.Y;
        string status=Word(p.Status.ToString());
        bool editable=p.Status!=ProjectStatus.Archived;
        float actions=ButtonWidth(Word("Settings"))+(pop?0:Gap+ButtonWidth(Word("Pop out")))+(editable?Gap+ButtonWidth(Word("Edit")):0);
        float badge=LabelWidth(status)+Unit*1.9f;
        bool stack=inner-actions-badge<Math.Min(LabelWidth(p.Name)*1.48f,Unit*17)+3*Gap;
        float height=2*pad+line*(stack?3:2)+h;
        Panel(at,new Vector2(width,height));
        float offset=inner>actions+badge+Unit*21?Unit*4.6f:0;
        if(offset>0) Compass(at+new Vector2(Unit*2.7f,pad+line));
        FoldSpace(pad);
        Inset(pad+offset);
        var title=ImGui.GetCursorScreenPos();
        float titleW=Math.Max(1,Math.Min(LabelWidth(p.Name)*1.48f+Space,inner-offset-badge-Gap-(stack?0:actions+Gap)));
        Caption(title,titleW,h,p.Name,Vector4.One,1.48f);
        ImGui.InvisibleButton("##projectName",new Vector2(titleW,h));
        Tip(p.Name+"\n"+d.Description);
        if (ImGui.BeginPopupContextItem("project")) { try { Actions(p.Id,false); } finally { ImGui.EndPopup(); } }
        Same(); Chip(status,p.Status==ProjectStatus.Active?Green:Gray,true);
        if(!stack) Same();
        ImGui.SetCursorPosX(at.X-ImGui.GetWindowPos().X+pad+Math.Max(0,inner-actions));
        if(!pop) { if(Btn(Word("Pop out"))) OpenProject(p.Id,true); Same(); }
        if(Btn(Word("Settings"))) ProjectSettings(p);
        if(editable) { Same(); if(Primary(Word("Edit"))) EditProject(p); }
        Inset(pad+offset);
        var has=session.Data!=null;
        Chip(has?Word(session.Status):Word("No inventory"),!has?Red:session.Current?Green:Gold,true);
        Tip($"Allagan Tools · {(Connected ? Word("connected") : Word("offline"))}\n{Word("Last success")}: {session.Data?.Success.LocalDateTime:G}\n{Error}\n{Word("Click to refresh")}");
        if(ImGui.IsItemClicked()) Request=true;
        Same();
        if(!p.Standalone)
        {
            var current=presets.GetValueOrDefault(d.Id);
            var basis=current??p.Basis??d;
            if(!comparison.TryGetValue(p.Id,out var prior)||!ReferenceEquals(d,prior.Local)||!ReferenceEquals(basis,prior.Current))
                comparison[p.Id]=prior=(d,basis,!Structure.Equivalent(d,basis));
            string link=Word("Preset")+" · "+basis.Name;
            ImGui.PushStyleColor(ImGuiCol.Text,prior.Different?Gold:Violet);
            bool compare;
            try { compare=ImGui.Button(link+"###linked",new Vector2(Math.Max(1,Math.Min(ButtonWidth(link),ImGui.GetContentRegionAvail().X-pad)),h)); }
            finally { ImGui.PopStyleColor(); }
            Tip(link+"\n"+(current==null?Word("Preset unavailable"):Word("Compare project and preset")));
            if(compare && current!=null) ComparePreset(p,current);
        }
        else
        {
            var desc=ImGui.GetCursorScreenPos();
            float room=Math.Max(1,ImGui.GetContentRegionAvail().X-pad);
            Caption(desc,room,h,d.Description,Gray);
            ImGui.Dummy(new Vector2(room,h));
            if(d.Description.Length>0) Tip(d.Description);
        }
        Inset(pad);
        Bar(Word("Project · phases"),p.Done.Count(x=>x.Closed),p.Runs().Count(),width:inner,accent:Violet);
        ImGui.Dummy(new Vector2(1,pad));
    }

    partial void ProjectView(Project p,bool pop)
    {
        ImGui.PushID(p.Id.ToString());
        try
        {
            ProjectHeader(p,pop);
            var balance=Balance.Calculate(p,session.Data,session.Current);
            Switcher("project",(Word("Progress"),()=>Hierarchy(p.Definition,p,balance)),
                (Word("Materials"),()=>Materials(p,balance)));
        }
        finally { ImGui.PopID(); }
    }

    partial void PresetView(Preset d)
    {
        Text(d.Name);
        Same(); if (Btn(Word("Edit"))) EditPreset(d);
        Same(); if (Btn(Word("Create Project"))) FromPreset(d);
        Hierarchy(d,null,null);
    }

    partial void EditPreset(Preset d);
    partial void FromPreset(Preset d);
    partial void EditProject(Project p);
    partial void ProjectSettings(Project p);
    partial void ComparePreset(Project p,Preset current);

    private void Mark(Project p, PhaseKey key, Guid? step,bool complete)
    {
        void Apply()
        {
            var next=p.SnapshotCopy();
            next.SetProgress(key,complete,step,goals.Values,true);
            Keep(store.Save(next));
        }
        if (complete && p.NeedsConfirmation(key,step,goals.Values)) Ask(Word("Complete despite open goals?"),null,_=>Apply());
        else Apply();
    }

    private readonly Dictionary<Guid,Guid> selection = [];
    private void Hierarchy(Preset d,Project? p,Balance? balance,bool edit=false)
    {
        var tree = new Structure(d);
        var labels=MatrixModel.Labels(d,groupOrder);
        Guid owner = edit ? Guid.Empty : p?.Id ?? d.Id;
        var state = p == null && !edit ? catalog : layout;
        if (!state.Expanded.TryGetValue(owner,out var expanded)) state.Expanded[owner]=expanded=[];
        var nodes = tree.Nodes.ToArray();
        var counts=nodes.Where(x=>x.Group.HasValue).ToLookup(x=>x.Group);
        var query=edit?structureSearch.Trim():"";
        bool Match(Node n)=>LinkPicker.Matches(query,n.Group is Guid id?labels[id]:"",[new(n,"")]);
        void Toggle(IEnumerable<Node> subset,bool value)
        {
            foreach(var node in subset) expanded[node.Id]=value;
            dirty |= settings.Remember && !edit;
        }
        var mode=Presentation.LayoutOrDefault(settings.View);
        if (Btn("»",Word("Expand all"))) Toggle(nodes,true);
        Same(); if (Btn("«",Word("Collapse all"))) Toggle(nodes,false);
        if(edit)
        {
            Same();
            ImGui.SetNextItemWidth(Math.Max(1,ImGui.GetContentRegionAvail().X-ButtonWidth(Word("Groups"))-Gap));
            ImGui.InputTextWithHint("##filterStructure",Word("Phase, step or group"),ref structureSearch,120);
            Same();
            if(Btn(Word("Groups")) && d.Instances.Count>0)
                Inspect(d.Instances.FirstOrDefault(x=>x.Id==selection.GetValueOrDefault(owner))??d.Instances[0]);
        }
        if (p!=null)
        {
            Flow(8); if (Btn(Word("- Steps"),Word("Collapse completed steps"))) Toggle(nodes.OfType<Step>().Where(s=>p.Done.Any(x=>x.Steps.Contains(s.Id))),false);
            Flow(8); if (Btn(Word("- Phases"),Word("Collapse completed phases"))) Toggle(d.Phases.Where(ph=>p.Done.Any(x=>x.Key.Phase==ph.Id && x.Closed)),false);
            Flow(12); if (Btn(Word("Refresh goals"))) goals.Requested=true;
        }
        if (!edit && (p==null || !p.Standalone) && d.Description.Length>0) ImGui.TextWrapped(d.Description);
        int room = Math.Max(0,(int)(ImGui.GetContentRegionAvail().Y/ImGui.GetFrameHeightWithSpacing())-2);
        bool Row(Node n,Node parent,PhaseKey? key,bool? done,long count,long total,bool initial)
        {
            if (!expanded.TryGetValue(n.Id,out var open)) expanded[n.Id]=open=initial;
            if(query.Length>0 && n is not Step) open=true;
            bool compact=mode==ViewMode.Hierarchy;
            if(!compact && n is Phase) FoldSpace(Unit*.44f);
            float margin=compact?Unit*.1f:n is Instance?Unit*.45f:n is Phase?Unit*.5f:Unit*.36f;
            float rowWidth=Math.Max(1,ImGui.GetContentRegionAvail().X);
            var origin=ImGui.GetCursorScreenPos();
            var end=origin+new Vector2(rowWidth,ImGui.GetFrameHeight()+2*margin);
            var draw=ImGui.GetWindowDrawList();
            var bg=edit && (n.Id==directSource || showLinks && n.Id==linkFocus)?Hex(0x392c55):
                n is Instance?Hex(0x242039):n is Phase?Raised:Surface;
            draw.AddRectFilled(origin,end,Ink(ImGui.IsMouseHoveringRect(origin,end)?Hex(0x302b46):bg),Space);
            if(n is Phase && !compact)
                draw.AddRectFilled(origin,new Vector2(origin.X+Unit*.22f,end.Y),Ink(Hex(0x9974e3)),Unit*.1f);
            if(n is Instance) draw.AddRect(origin,end,Ink(Hex(0x463c61)),Space);
            FoldSpace(margin); Inset(compact?Space:Unit*.65f);
            ImGui.PushStyleColor(ImGuiCol.Button,Ink(Violet,.055f));
            var toggle=ImGui.ArrowButton("##fold",open?ImGuiDir.Down:ImGuiDir.Right);
            ImGui.PopStyleColor();
            if(toggle) { expanded[n.Id]=open=!open; dirty |= settings.Remember && !edit; }
            Same();
            if (key.HasValue && p!=null && done.HasValue)
            {
                var flag=done.Value;
                ImGui.BeginDisabled(p.Status==ProjectStatus.Archived);
                if (ImGui.Checkbox("##done",ref flag)) Mark(p,key.Value,n is Step ? n.Id : null,flag);
                ImGui.EndDisabled(); Same();
                if (p.Mode(key.Value,n.Id)==Rule.Hold)
                {
                    if (Btn(Word("Release hold"))) SetMode(p,key.Value,n.Id,Rule.Automatic);
                    Same();
                }
            }
            if (n is Step { Manual:true }) { Text(Word("Manual")); Same(); }
            if(n is Step ordered && parent is Phase section)
            {
                Caption(ImGui.GetCursorScreenPos(),2*Unit,ImGui.GetFrameHeight(),(section.Steps.IndexOf(ordered)+1).ToString("00"),Violet);
                ImGui.Dummy(new Vector2(2*Unit,ImGui.GetFrameHeight())); Same();
            }
            if (!edit && n.Group.HasValue && counts[n.Group].Skip(1).Any()) { ImGui.TextColored(Gold,labels[n.Group.Value]); if(ImGui.IsItemHovered()) Tip(labels[n.Group.Value]+" · "+Word("Linked with")+" · "+string.Join(", ",tree.Peers(n).Where(x=>x!=n).Select(x=>PathFor(d,x)))); Same(); }
            var accent=n is Instance?Hex(0xe4d8ff):n is Phase?Hex(0xeeeefb):Hex(0xdcdfea);
            float scale=n is Instance?1.13f:n is Phase?1.04f:1;
            var at=ImGui.GetCursorScreenPos();
            float available=Math.Max(1,ImGui.GetContentRegionAvail().X-Unit*.75f);
            var height=ImGui.GetFrameHeight();
            if(p==null)
            {
                float actions=edit?EditorToolsWidth(n):0;
                bool wrap=available-actions<10*Unit;
                float label=wrap?available:available-actions;
                Caption(at,label-Space,height,n.Name,accent,scale);
                ImGui.Dummy(new Vector2(Math.Max(1,label-Space),height));
                Tip(n.Name+"\n"+n.Description);
                if(ImGui.IsItemClicked()) { expanded[n.Id]=open=!open;dirty|=settings.Remember&&!edit; }
                if(edit)
                {
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) Inspect(n);
                    if(!wrap) Same();
                    LinkBadge(n,n.Group is Guid group?labels[group]:Word("Free"),n.Group.HasValue?counts[n.Group].Count():0,editor!);
                    Same();
                    EditNode(tree,n,parent);
                    if(n is Phase ph && HasAllocation(ph))
                    {
                        var status=PhaseDistribution.Calculate(ph).Status;
                        var labelText=AllocationText(status);
                        Flow(LabelWidth(labelText)/Unit+1.6f); Chip(labelText,AllocationColor(status));
                    }
                }
            }
            else
            {
                Bar(n.Name,count,total,done,available,accent,scale);
                Tip(n.Name+"\n"+n.Description);
                if(ImGui.IsItemClicked()) { expanded[n.Id]=open=!open; dirty|=settings.Remember; }
            }
            if(!compact && n is not Step) ImGui.Dummy(new Vector2(1,margin));
            return open;
        }
        void Section(Node node,Func<bool> header,Action content)
        {
            ImGui.PushID(node.Id.ToString());
            try
            {
                if (!header()) return;
                float pad=mode==ViewMode.Hierarchy?Unit*.82f:node is Step?Unit*2:node is Instance?0:Unit*.8f;
                var start=ImGui.GetCursorScreenPos()+new Vector2(pad*.35f,0);
                if(pad>0) ImGui.Indent(pad);
                try { content(); } finally { if(pad>0) ImGui.Unindent(pad); }
                if(mode==ViewMode.Hierarchy)
                    ImGui.GetWindowDrawList().AddLine(start,new Vector2(start.X,ImGui.GetCursorScreenPos().Y),ImGui.GetColorU32(Hex(0x453c59)));
            }
            finally { ImGui.PopID(); }
        }
        void RenderInstance(Instance i)
        {
            var phases = tree.Children(i).Cast<Phase>().ToArray();
            Section(i,()=>Row(i,d,null,null,p?.Done.Count(x=>x.Key.Instance==i.Id && x.Closed)??0,phases.Length,mode!=ViewMode.Hierarchy || d.Instances.Count==1),()=>
            {
                foreach(var phase in phases)
                {
                    if(query.Length>0 && !Match(phase) && !phase.Steps.Any(Match)) continue;
                    var key = new PhaseKey(i.Id,phase.Id);
                    var progress = p?.State(key) ?? new Progress(key,false,[]);
                    var shares = balance?.Portions(new(key,phase),progress).ToArray();
                    var dist=PhaseDistribution.Calculate(phase);
                    bool initial = (mode==ViewMode.Hybrid || d.Instances.Count==1) && room>0;
                    room-=1+phase.Steps.Count+phase.Materials.Count+phase.Goals.Count;
                    Section(phase,()=>Row(phase,i,key,progress.Closed,progress.Steps.Count,phase.Steps.Count,initial),()=>
                    {
                        void Requirements(Node n,Guid? step)
                        {
                            if (edit) EditLines(tree,n,phase,dist);
                            else if (shares!=null)
                            {
                                foreach(var share in shares.Where(s=>s.Step==(step??Guid.Empty)))
                                {
                                    Inset(Space);
                                    Icon(share.Key.Item,settings.ProjectIcons);
                                    var name=ItemName(share.Key.Item)+" · "+Q(share.Key.Quality);
                                    Bar(name,share.Completed ? share.Quantity : share.Credit,share.Quantity,share.Completed ? true : null);
                                    Tip($"{name}\n{Word("Assigned")} {share.Quantity} · {(share.Completed ? Word("Completed") : $"{Word("Available")} {share.Credit?.ToString()??"?"}")}");
                                }
                            }
                            else foreach(var m in Structure.Lines(n))
                            {
                                long qty=step==null ? dist.Items.First(x=>x.Key==m.Key).Unassigned : m.Quantity;
                                if(qty>0) Text($"{ItemName(m.Item)} · {Q(m.Quality)} × {qty}");
                            }
                            if (!edit)
                                foreach(var g in tree.Goals(n)) GoalRow(p,key,g);
                        }
                        Requirements(phase,null);
                        foreach(var step in phase.Steps.Where(x=>query.Length==0 || Match(phase) || Match(x)).ToArray())
                            Section(step,()=>Row(step,phase,key,progress.Steps.Contains(step.Id),progress.Steps.Contains(step.Id)?1:0,1,false),()=>Requirements(step,step.Id));
                    });
                }
            });
        }

        var list=d.Instances.ToArray();
        if(list.Length==0)return;
        float width=ImGui.GetContentRegionAvail().X;
        if(mode==ViewMode.Hybrid && list.Length>1)
        {
            var current=list.FirstOrDefault(x=>x.Id==selection.GetValueOrDefault(owner))??list[0];
            bool rail=width>=Unit*(edit?48:46);
            void SelectInstance(bool horizontal)
            {
                int index=0;
                foreach(var item in list)
                {
                    index++;
                    if(horizontal && index>1) Same();
                    var phases=tree.Children(item).Count();
                    var completed=p?.Done.Count(x=>x.Key.Instance==item.Id&&x.Closed);
                    var pos=ImGui.GetCursorScreenPos();
                    var size=new Vector2(horizontal?Unit*12:Math.Max(1,ImGui.GetContentRegionAvail().X),Unit*(completed.HasValue?4.5f:3.7f));
                    if(ImGui.InvisibleButton("##pick"+item.Id,size)) current=item;
                    bool chosen=current==item;
                    var draw=ImGui.GetWindowDrawList();
                    draw.AddRectFilled(pos,pos+size,Ink(chosen?Hex(0x302748):ImGui.IsItemHovered()?Hex(0x26263b):Surface),Space*1.5f);
                    draw.AddRect(pos,pos+size,Ink(chosen?Violet:Hex(0x36374a)),Space*1.5f);
                    var inset=pos+new Vector2(Unit*.68f,Unit*.49f);
                    float w=size.X-Unit*1.36f;
                    var count=(completed.HasValue?completed+"/":"")+phases;
                    Caption(inset,w-LabelWidth(count)-Space,Unit*1.2f,Word("Instance")+" "+index,Violet);
                    Caption(inset+new Vector2(w-LabelWidth(count),0),LabelWidth(count)+1,Unit*1.2f,count,Gray);
                    Caption(inset+new Vector2(0,Unit*1.27f),w,Unit*1.5f,item.Name,Vector4.One,1.1f);
                    if(completed.HasValue)
                    {
                        double ratio=phases==0?0:(double)completed.Value/phases;
                        Gauge(inset+new Vector2(0,Unit*3.25f),w,Unit*.36f,ratio,Color(ratio));
                    }
                    Tip(item.Name+"\n"+item.Description);
                }
                selection[owner]=current.Id;
            }
            if(rail)
            {
                float railWidth=Unit*Presentation.PaneWidth(settings.InstanceWidth,width/Unit,false);
                bool showRail=ImGui.BeginChild("rail",new Vector2(railWidth,0),true);
                try { if(showRail) SelectInstance(false); } finally { ImGui.EndChild(); }
                Divider(false,railWidth,width);
            }
            else
            {
                float stripHeight=Unit*(p==null?3.7f:4.5f)+ImGui.GetStyle().ScrollbarSize+Space;
                bool showStrip=ImGui.BeginChild("railTop",new Vector2(0,stripHeight),false,ImGuiWindowFlags.HorizontalScrollbar);
                try { if(showStrip) SelectInstance(true); } finally { ImGui.EndChild(); }
            }
            bool visible=ImGui.BeginChild("detail"+current.Id,new Vector2(0,0),false);
            try { if(visible) RenderInstance(current); } finally { ImGui.EndChild(); }
            return;
        }
        if(mode==ViewMode.Sections && ImGui.BeginTable("cards",Math.Clamp((int)(width/((edit?53:34)*Unit)),1,Math.Min(2,list.Length)),ImGuiTableFlags.BordersInnerV|ImGuiTableFlags.PadOuterX))
        {
            try
            {
                foreach(var item in list)
                {
                    ImGui.TableNextColumn();
                    ImGui.TableSetBgColor(ImGuiTableBgTarget.CellBg,ImGui.GetColorU32(Hex(0x151925)));
                    ImGui.Spacing(); RenderInstance(item); ImGui.Spacing();
                }
            }
            finally { ImGui.EndTable(); }
        }
        else foreach(var item in list) RenderInstance(item);
    }

    private static string AllocationText(Allocation a) => a switch
    {
        Allocation.Overallocated=>Word("Overallocated"),
        Allocation.PartiallyAllocated=>Word("Partly assigned"),
        Allocation.FullyAllocated=>Word("Fully assigned"),
        _=>Word("Unassigned")
    };

    private static Vector4 AllocationColor(Allocation a) => a switch
    {
        Allocation.Overallocated=>Red, Allocation.PartiallyAllocated=>Gold, Allocation.FullyAllocated=>Green, _=>Vector4.One
    };
    partial void EditNode(Structure tree,Node n,Node parent);
    partial void EditLines(Structure tree,Node n,Phase phase,PhaseDistribution dist);
    private void SetMode(Project p,PhaseKey key,Guid node,Rule mode)
    {
        var next=p.SnapshotCopy();
        next.Override(key,node,mode);
        Keep(store.Save(next));
    }
    private void GoalRow(Project? p, PhaseKey key, Requirement g)
    {
        Inset(Space);
        Icon(g.Target.Row,settings.ProjectIcons,g.Target.Kind);
        if (p==null) { Text($"{GoalName(g.Target)} · {g.Target.Minimum?.ToString()??Word("Unlock")}"); return; }
        var o=goals.Values.Get(p,g);
        var mode=p.Mode(key,g.Id);
        var status=mode==Rule.Automatic && p.AutomationSource(key,g)==null ? Word("Manual") : Word(mode.ToString());
        var label=GoalName(g.Target);
        var details=$"{label} · {Word(o.Status)} · {Word(o.Compare(g.Target.Minimum).ToString())} · {status}";
        if(Word(o.Status)!=Word("Current")) label+=" · "+Word(o.Status);
        label+=" · "+status;
        if(g.Target.Minimum is decimal target) Bar(label,o.Value?.Access==false?0:(long?)o.Value?.Number,(long)target);
        else Bar(label,o.Value==null?null:o.Value.Unlocked==true?1:0,1,o.Value?.Unlocked==true?true:null);
        Tip(details+"\n"+Word("Right-click to override. The actual reading remains unchanged."));
        if(p.Status!=ProjectStatus.Archived && ImGui.BeginPopupContextItem("rule"+g.Id))
        {
            try
            {
                if (ImGui.MenuItem(Word("Confirm manually"))) SetMode(p,key,g.Id,Rule.Confirmed);
                if (ImGui.MenuItem(Word("Hold open"))) SetMode(p,key,g.Id,Rule.Hold);
                if (ImGui.MenuItem(Word("Use definition"))) SetMode(p,key,g.Id,Rule.Automatic);
            }
            finally { ImGui.EndPopup(); }
        }
    }

    private void Materials(Project p,Balance b)
    {
        if (!filters.TryGetValue(p.Id,out var f)) filters[p.Id]=f=new();
        var labels=new[]{"Name",Word("Required"),Word("Amount"),Word("Missing")};
        var wide=ImGui.GetContentRegionAvail().X>Unit*43;
        ImGui.SetNextItemWidth(wide?ImGui.GetContentRegionAvail().X-Unit*31:-1);
        ImGui.InputTextWithHint("##search",Word("Search materials"),ref f.Name,100);
        if(wide) Same();
        ImGui.SetNextItemWidth(Unit*9);
        if(ImGui.BeginCombo("##sort",labels[f.Column]))
        {
            try { for(int i=0;i<4;i++) if(ImGui.Selectable(labels[i],i==f.Column)) f.Column=i; }
            finally { ImGui.EndCombo(); }
        }
        Same();
        if(ImGui.ArrowButton("##direction",f.Descending?ImGuiDir.Down:ImGuiDir.Up)) f.Descending=!f.Descending;
        Tip(Word("Reverse order"));
        Same();
        if(Btn(f.Numbers.Any(x=>x.Mode!=0)?"Filter •":"Filter")) ImGui.OpenPopup("filters");
        if(ImGui.BeginPopup("filters"))
        {
            try
            {
                string[] options=[Word("All"),"= 0","> 0","= X","< X","> X"];
                for(int i=0;i<3;i++)
                {
                    ImGui.PushID(i);
                    var n=f.Numbers[i];
                    Text(labels[i+1]);
                    ImGui.SetNextItemWidth(Unit*7);
                    if(ImGui.BeginCombo("##op",options[n.Mode]))
                    {
                        for(int j=0;j<options.Length;j++) if(ImGui.Selectable(options[j],j==n.Mode)) n.Mode=j;
                        ImGui.EndCombo();
                    }
                    if(n.Mode>=3) { Same(); ImGui.SetNextItemWidth(Unit*9); ImGui.InputInt("##X",ref n.Value); n.Value=Math.Max(0,n.Value); }
                    ImGui.PopID();
                }
            }
            finally { ImGui.EndPopup(); }
        }
        Flow(9); if(Btn(Word("Reset"))) { f.Name=""; foreach(var n in f.Numbers) n.Mode=n.Value=0; }
        if (!ImGui.BeginTable("stock",2,ImGuiTableFlags.Resizable|ImGuiTableFlags.RowBg|ImGuiTableFlags.ScrollY)) return;
        try
        {
            ImGui.TableSetupColumn("Material",ImGuiTableColumnFlags.WidthStretch,1);
            ImGui.TableSetupColumn(Word("Progress"),ImGuiTableColumnFlags.WidthStretch,1.2f);
            ImGui.TableSetupScrollFreeze(0,1);
            ImGui.TableHeadersRow();
            foreach(var d in f.Apply(b,ItemName))
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                Icon(d.Key.Item,settings.MaterialIcons);
                var name=ItemName(d.Key.Item)+" · "+Q(d.Key.Quality);
                ImGui.AlignTextToFramePadding(); Text(name); Tip(name);
                var amount=b.Amount(d);
                ImGui.TableSetColumnIndex(1);
                var (quantity,missing,progress)=Presentation.Stock(d);
                const float scale=1.15f;
                void AmountText(string value,Vector4 tone)
                {
                    float w=LabelWidth(value)*scale+2;
                    Caption(ImGui.GetCursorScreenPos(),w,ImGui.GetFrameHeight(),value,tone,scale);
                    ImGui.Dummy(new(w,ImGui.GetFrameHeight()));
                }
                AmountText(quantity,Vector4.One); Same();
                AmountText(missing,d.Missing==null?Gray:d.Missing==0?Green:Red);
                Flow(7);
                var start=ImGui.GetCursorScreenPos();
                var size=new Vector2(Math.Max(1,ImGui.GetContentRegionAvail().X),ImGui.GetFrameHeight());
                var draw=ImGui.GetWindowDrawList();
                draw.AddRectFilled(start,start+size,ImGui.GetColorU32(Hex(0x272d3c)),Space);
                var tone=Color(progress);
                if(progress>0)
                {
                    var color=ImGui.GetColorU32(tone*.55f+new Vector4(0,0,0,.45f));
                    var left=settings.Gradient?ImGui.GetColorU32(tone*.28f+new Vector4(0,0,0,.72f)):color;
                    draw.AddRectFilledMultiColor(start,start+new Vector2(size.X*(float)progress.Value,size.Y),left,color,color,left);
                }
                string percent=progress==null?Word("Unknown"):$"{progress*100:0} %";
                float textScale=Math.Min(scale,size.X/Math.Max(1,LabelWidth(percent)));
                var center=start+(size-ImGui.CalcTextSize(percent)*textScale)*.5f;
                draw.AddText(ImGui.GetFont(),Unit*textScale,center+Vector2.One,0xff000000,percent);
                draw.AddText(ImGui.GetFont(),Unit*textScale,center,0xffffffff,percent);
                ImGui.Dummy(size);
                if (ImGui.IsItemHovered())
                {
                    ImGui.BeginTooltip();
                    Icon(d.Key.Item,settings.TipIcons);
                    Text(name);
                    Text($"{Word("Total")} {d.Total} · {Word("Done")} {d.Completed} · {Word("Remaining")} {d.Remaining} · {Word("Surplus")} {(amount==null?"?":b.Surplus.GetValueOrDefault(d.Key))}");
                    foreach(var line in b.Lines.Where(l=>l.Demand.Key==d.Key))
                    {
                        var def=p.Definition;
                        Text($"{def.Instances.Find(x=>x.Id==line.Phase.Instance)?.Name} / {def.Phases.Find(x=>x.Id==line.Phase.Phase)?.Name} · {line.Demand.Remaining}");
                    }
                    ImGui.EndTooltip();
                }
            }
        }
        finally { ImGui.EndTable(); }
    }
}
