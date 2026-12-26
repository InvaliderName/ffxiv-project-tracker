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
        float inner=ImGui.GetContentRegionAvail().X,h=ImGui.GetFrameHeight();
        bool editable=p.Status!=ProjectStatus.Archived;
        var origin=ImGui.GetCursorScreenPos();
        float s=Lab.Scale;
        var has=session.Data!=null;
        string status=Word(p.Status.ToString()),stock=has?Word(session.Status):Word("No inventory");
        float buttons=ButtonWidth(Word("Settings"))+(pop?0:Gap+ButtonWidth(Word("Pop out")))+
            (editable?Gap+ButtonWidth(Word("Edit")):0);
        float actions=Math.Max(196*s,buttons);
        float chips=LabelWidth(status)+LabelWidth(stock)+3.74f*Unit+2*Gap;
        float center=chips+145*s;
        bool inline=inner>=actions+chips+435*s;
        float right=inner-actions-10*s;
        float middle=Math.Max(205*s,right-center-14*s);
        float reserved=inline?inner-middle+8*s:actions+26*s;
        bool stack=inner-reserved<250*s;
        Lab.Title(!stack && inner-reserved>355*s?StructureSummary(d):Word("Projects").ToUpperInvariant(),p.Name,StructureSummary(d),stack?0:reserved/s);
        Tip(p.Name+"\n"+StructureSummary(d)+"\n"+d.Description);
        if (ImGui.BeginPopupContextItem("project")) { try { Actions(p.Id,false); } finally { ImGui.EndPopup(); } }
        var below=ImGui.GetCursorScreenPos();
        float y=(Lab.Size.Title*s-2*h)/3;
        if(!stack) ImGui.SetCursorScreenPos(origin+new Vector2(right+actions-buttons,y));
        if(!pop) { if(Btn(Word("Pop out"))) OpenProject(p.Id,true); Same(); }
        if(Btn(Word("Settings"))) ProjectSettings(p);
        if(editable) { Same(); if(Primary(Word("Edit"))) EditProject(p); }
        if(!stack) ImGui.SetCursorScreenPos(origin+new Vector2(right,2*y+h));
        Bar("",p.Done.Count(x=>x.Closed),p.Runs().Count(),width:stack?inner:actions);
        Tip(Word("Project · phases"));
        if(!stack) ImGui.SetCursorScreenPos(inline?origin+new Vector2(middle,y):below);
        Chip(status,p.Status==ProjectStatus.Active?Green:Gray,true);
        Same();
        Chip(stock,!has?Red:session.Current?Green:Gold,true);
        Tip($"Allagan Tools · {(Connected ? Word("connected") : Word("offline"))}\n{Word("Last success")}: {session.Data?.Success.LocalDateTime:G}\n{Error}\n{Word("Click to refresh")}");
        if(ImGui.IsItemClicked()) Request=true;
        if(inline) ImGui.SetCursorScreenPos(origin+new Vector2(middle,2*y+h));
        else Flow(10);
        float remaining=inline?right-middle-8*s:ImGui.GetContentRegionAvail().X;
        if(!p.Standalone)
        {
            var current=presets.GetValueOrDefault(d.Id);
            var basis=current??p.Basis??d;
            if(!comparison.TryGetValue(p.Id,out var prior)||!ReferenceEquals(d,prior.Local)||!ReferenceEquals(basis,prior.Current))
                comparison[p.Id]=prior=(d,basis,!Structure.Equivalent(d,basis));
            string link=Word("Preset")+" · "+basis.Name;
            ImGui.PushStyleColor(ImGuiCol.Text,prior.Different?Gold:Violet);
            bool compare;
            try { compare=ImGui.Button(link+"###linked",new Vector2(Math.Max(1,Math.Min(ButtonWidth(link),remaining)),h)); }
            finally { ImGui.PopStyleColor(); }
            Tip(link+"\n"+(current==null?Word("Preset unavailable"):Word("Compare project and preset")));
            if(compare && current!=null) ComparePreset(p,current);
        }
        else
        {
            var desc=ImGui.GetCursorScreenPos();
            float room=Math.Max(1,remaining);
            Caption(desc,room,h,d.Description,Gray);
            ImGui.Dummy(new Vector2(room,h));
            if(d.Description.Length>0) Tip(d.Description);
        }
        if(inline) ImGui.SetCursorScreenPos(below);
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

    private static string StructureSummary(Preset d)=>
        $"{d.Instances.Count} {Word("Instances")}   /   {d.Phases.Count} {Word("Phases")}   /   {d.Phases.Sum(x=>x.Steps.Count)} {Word("Steps")}";

    partial void PresetView(Preset d)
    {
        Lab.Title(Word("Presets").ToUpperInvariant(),d.Name,StructureSummary(d));
        Tip(d.Name);
        if (Btn(Word("Edit"))) EditPreset(d);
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
        if (complete && p.NeedsConfirmation(key,step,goals.Values)) Ask(WindowKind.Complete,Word("Complete despite open goals?"),null,_=>Apply());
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
        void Search()
        {
            ImGui.SetNextItemWidth(Math.Max(1,ImGui.GetContentRegionAvail().X-42*Lab.Scale));
            ImGui.InputTextWithHint("##filterStructure",Word("Phase, step or group"),ref structureSearch,120);
            Lab.Same();
            bool all=nodes.All(x=>expanded.GetValueOrDefault(x.Id));
            if(Lab.Button("##foldAll",all?"-":"+",36)) Toggle(nodes,!all);
            Tip(Word(all?"Collapse all":"Expand all"));
        }
        if(edit && mode!=ViewMode.Hybrid) Search();
        if(!edit)
        {
            if (Btn("»",Word("Expand all"))) Toggle(nodes,true);
            Same(); if (Btn("«",Word("Collapse all"))) Toggle(nodes,false);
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
            float h=Lab.Size.Row(n);
            if(n is Phase && Lab.Size.Spacing>1) Lab.Gap(Lab.Size.Spacing==3?4:1);
            if (key.HasValue && p!=null && done.HasValue)
            {
                var start=ImGui.GetCursorScreenPos();
                float box=(h*Lab.Scale-ImGui.GetFrameHeight())/2;
                Lab.Box(start,Lab.Width,h,n is Phase?Lab.Raised:Lab.Card);
                ImGui.SetCursorScreenPos(start+new Vector2(4*Lab.Scale,box));
                var flag=done.Value;
                ImGui.BeginDisabled(p.Status==ProjectStatus.Archived);
                if (ImGui.Checkbox("##done",ref flag)) Mark(p,key.Value,n is Step ? n.Id : null,flag);
                ImGui.EndDisabled(); Same();
                ImGui.SetCursorScreenPos(ImGui.GetCursorScreenPos()-new Vector2(0,box));
                if (p.Mode(key.Value,n.Id)==Rule.Hold)
                {
                    if (Btn(Word("Release hold"))) SetMode(p,key.Value,n.Id,Rule.Automatic);
                    Same();
                }
            }
            float w=Lab.Width;
            int index=n is Step step && parent is Phase phase ? phase.Steps.IndexOf(step)+1 : 0;
            string name=index==0?n.Name:Presentation.StepLabel(n.Name,index);
            if(n is Step {Manual:true}) name+=" · "+Word("Manual");
            bool selected=edit && (n.Id==directSource || showLinks && n.Id==linkFocus);
            bool badge=edit || n.Group.HasValue && w>360;
            float reserve=edit?129:badge?99:0;
            float meter=p==null?0:Math.Clamp(w-reserve-110,0,180);
            if(meter>=90 && n is Instance)
                meter=Math.Clamp(w-reserve-LabelWidth(name)/Lab.Scale*16/14-12,90,meter);
            float end=w-reserve-meter;
            bool hit=Lab.Hit("##row",w-(edit?129:0),h,out var at,out var hot);
            if(hit && dragging==null) { expanded[n.Id]=open=!open;dirty|=settings.Remember&&!edit; }
            if(n is Instance)
            {
                if(selected||hot) Lab.Box(at,w,h,selected?Lab.Active:Lab.Hover);
                Lab.Text(at,4,h/2-17,Word("Instance").ToUpperInvariant(),Lab.Violet,11.5f,end-8);
                Lab.Text(at,4,h/2-1,name,Lab.White,16,end-8,true);
            }
            else
                Lab.Row(at,w,h,selected,hot,n is Phase,open,name,index.ToString("00"),
                    n is Phase ph?$"{ph.Steps.Count} {Word(ph.Steps.Count==1?"Step":"Steps")}":"",end);
            if(hot)
            {
                string info=n.Name+"\n"+n.Description;
                if(edit) info+="\n"+Word("Drag to another row in this section");
                if(n.Group is Guid id) info+="\n"+labels[id]+" · "+string.Join(", ",counts[id].Where(x=>x!=n).Select(x=>PathFor(d,x)));
                Tip(info);
            }
            if(edit)
            {
                EditNode(tree,n,parent);
                Lab.Same(0);
                LinkBadge(n,n.Group is Guid group?labels[group]:Word("Free"),n.Group.HasValue?counts[n.Group].Count():0,editor!);
                if(n is Phase ownerPhase && HasAllocation(ownerPhase))
                {
                    var status=PhaseDistribution.Calculate(ownerPhase).Status;
                    Chip(AllocationText(status),AllocationColor(status));
                }
            }
            else
            {
                if(badge && n.Group is Guid group)
                    Lab.Badge(at+Lab.V(w-99,(h-Lab.Size.Badge)/2),91,labels[group],counts[group].Count());
                if(p!=null)
                {
                    if(meter<90) Bar("",count,total,done);
                    else
                    {
                        var next=ImGui.GetCursorScreenPos();
                        ImGui.SetCursorScreenPos(at+Lab.V(end,(h-ImGui.GetFrameHeight()/Lab.Scale)/2));
                        Bar("",count,total,done,meter*Lab.Scale-Space);
                        ImGui.SetCursorScreenPos(next);
                    }
                }
            }
            if(n is Instance && edit && mode==ViewMode.Hybrid) { Search(); Lab.Gap(); }
            return open;
        }
        void Section(Node node,Func<bool> header,Action content)
        {
            ImGui.PushID(node.Id.ToString());
            try
            {
                if (!header()) return;
                if(node is Instance && mode==ViewMode.Hybrid)
                {
                    Lab.Child("tree",0,WindowPlacement.BodyHeight(Lab.Height,14,5),content);
                    return;
                }
                float pad=mode==ViewMode.Hierarchy?Unit*.82f:node is Step?Unit*2:0;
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
                    float w=horizontal?168:Lab.Width;
                    var (title,detail)=Presentation.InstanceLabel(item.Name,$"{phases} {Word("Phases")}");
                    var pos=ImGui.GetCursorScreenPos();
                    if(Lab.InstanceItem("##pick"+item.Id,w,title,detail,current==item)) current=item;
                    if(completed.HasValue)
                    {
                        double ratio=phases==0?0:(double)completed.Value/phases;
                        Gauge(pos+Lab.V(9,Lab.Size.Item-5),(w-18)*Lab.Scale,3*Lab.Scale,ratio,Color(ratio));
                    }
                    Tip(item.Name+"\n"+item.Description+(completed.HasValue?$"\n{completed}/{phases} {Word("Phases")}":""));
                }
                selection[owner]=current.Id;
            }
            float paneHeight=WindowPlacement.BodyHeight(ImGui.GetContentRegionAvail().Y,Unit);
            if(rail)
            {
                float railWidth=Unit*Presentation.PaneWidth(settings.InstanceWidth,width/Unit,false);
                bool showRail=ImGui.BeginChild("rail",new Vector2(railWidth,paneHeight),false);
                try { if(showRail) { Lab.Label(Word("Instances").ToUpperInvariant(),Lab.Violet,12); SelectInstance(false); } } finally { ImGui.EndChild(); }
                Divider(false,railWidth,width);
            }
            else
            {
                float stripHeight=Lab.Scale*Lab.Size.Item+ImGui.GetStyle().ScrollbarSize+Space;
                bool showStrip=ImGui.BeginChild("railTop",new Vector2(0,stripHeight),false,ImGuiWindowFlags.HorizontalScrollbar);
                try { if(showStrip) SelectInstance(true); } finally { ImGui.EndChild(); }
                // The parent scrolls the strip and heading together on narrow screens.
                RenderInstance(current);
                return;
            }
            bool visible=ImGui.BeginChild("detail"+current.Id,new Vector2(0,paneHeight),false);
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
        if (!ImGui.BeginTable("stock",2,ImGuiTableFlags.Resizable|ImGuiTableFlags.RowBg|ImGuiTableFlags.ScrollY,
            new Vector2(0,WindowPlacement.BodyHeight(ImGui.GetContentRegionAvail().Y,Unit,5)))) return;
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
