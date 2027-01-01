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
    private void Icon(uint row,bool enabled,GoalKind? kind = null,float size=14)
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
                ImGui.Image(wrap.Handle,Lab.V(size,size));
                Same();
            }
        }
        catch (Exception) { /* Text remains usable if an optional icon cannot load. */ }
    }

    private static Vector4 Color(double? ratio) => ratio == null ? Gray : ratio <= 0 ? Red : ratio >= 1 ? Green : Gold;
    private void RequirementRow(uint item,string name,string quality,bool step,long? amount,long total,bool preview,GoalKind? kind=null,bool? showIcon=null)
    {
        var c=Canvas.Here();
        float h=Math.Max(24,Lab.RowHeight-4),cy=h/2;
        float left=3+(step?(c.Narrow?10:c.Medium?16:30):10)+(preview?0:17+c.Gap);
        if(step)left+=c.Narrow?21:26;
        float right=c.width-(c.Medium?6:11);
        c.Box(0,0,c.width,h,0x131724);
        if(preview || amount==null || kind==GoalKind.Mount)
        {
            string text=preview?(kind==GoalKind.Mount?Word("Unlock"):"× "+total):
                amount==null?"? / "+total:Word(amount>0?"Done":"Open");
            float size=c.Length(text)+3;
            c.Label(right-size,cy,text,preview?Canvas.White:amount==1?Canvas.Good:Canvas.Dim,13,size,true,1);
            right-=size+c.Gap;
        }
        else right-=Meter(c,right,cy,amount,total,right-left-176)+c.Gap;
        c.Move(left,cy-9);
        Icon(item,showIcon??settings.ProjectIcons,kind,18);
        left=Math.Max(left,(ImGui.GetCursorScreenPos().X-c.origin.X)/Lab.Scale);
        float room=right-left-(quality.Length==0?0:c.Length(quality,12)+10);
        c.Label(left,cy,name,Canvas.White,13,room);
        if(room>0)c.Label(left+Math.Min(room,c.Length(name))+8,cy,quality,Canvas.Dim,12);
        c.End(h);
    }

    private uint hoverId;
    private long hoverSince;
    private bool Delayed()
    {
        uint id=ImGui.GetID("toggle");
        if(!ImGui.IsItemHovered()){if(hoverId==id)hoverId=0;return false;}
        if(hoverId!=id){hoverId=id;hoverSince=Environment.TickCount64;}
        return Environment.TickCount64-hoverSince>=450;
    }

    private void ProjectHeader(Project p,bool pop)
    {
        var d=p.Definition;
        var c=Canvas.Here();
        bool editable=p.Status!=ProjectStatus.Archived,has=session.Data!=null;
        string status=Word(p.Status.ToString()),stock=p.Inventory.ManualStock?Word("Manual inventory"):has?Word(session.Status):Word("Unavailable");
        float w=c.width,h=c.Narrow?96:c.Medium?68:76,x=c.Medium?9:17,cy=c.Narrow?27:h/2;
        c.Box(0,0,w,h,0x241f3b,7,0x40375c);
        c.Sky(w,0,h);
        float actionHeight=ImGui.GetFrameHeight()/Lab.Scale;
        float end=w-x,by=(c.Narrow?h-23:cy-13)-actionHeight/2;
        if(editable)
        {
            float ew=c.Length(Word("Edit"))+28;
            if(c.Button(Word("Edit"),end-ew,by,ew,Canvas.Accent,actionHeight))Change(()=>EditProject(projects[p.Id]));
            end-=ew+5;
        }
        float sw=c.Length(Word("Settings"))+24;
        if(c.Button(Word("Settings"),end-sw,by,sw,Canvas.Soft,actionHeight))Change(()=>ProjectSettings(projects[p.Id]));
        end-=sw+5;
        if(!pop)
        {
            c.Move(end-actionHeight,by);
            if(Lab.PopOut(actionHeight))Change(()=>OpenProject(p.Id,true));
            Tip(Word("Pop out"));
            end-=actionHeight+5;
        }
        float bar=c.Narrow?125:Math.Clamp(w*.21f,148,240);
        float tx=(c.Narrow?w-x:end-10)-bar;
        int a=p.Done.Count(k=>k.Closed),b=p.Runs().Count();
        c.Label(tx,cy,$"{a} / {b} {Word("Phases")}",Canvas.Dim,12,bar-42);
        c.Label(tx,cy,Canvas.Percent(a,b)+" %",Canvas.Tone(a,b),13,bar,true,1);
        c.Move(tx,cy); ImGui.Dummy(Lab.V(bar,17));
        Tip($"{Word("Project · phases")} {a} / {b}");
        Gauge(c.At(tx,cy+13),bar*Lab.Scale,6*Lab.Scale,b>0?(double)a/b:0,Hex(Canvas.Tone(a,b)));
        int tone=p.Inventory.ManualStock?Canvas.Violet:!has?Canvas.Bad:session.Current?Canvas.Good:Canvas.Warn;
        if(c.Hit("inventory",tx,cy-24,bar,18,out bool over) && !p.Inventory.ManualStock)Request=true;
        ImGui.GetWindowDrawList().AddCircleFilled(c.At(tx+3,cy-15),2.5f*Lab.Scale,Canvas.Ink(tone));
        c.Label(tx+11,cy-15,stock,over?Canvas.White:tone,12,bar-11);
        Tip(p.Inventory.ManualStock?Word("Stock hint"):$"Allagan Tools · {(Connected ? Word("connected") : Word("offline"))}\n{Word("Last success")}: {session.Data?.Success.LocalDateTime:G}\n{Error}\n{Word("Click to refresh")}");
        int font=c.Narrow?17:21;
        float tw=c.Length(status,11)+16,room=tx-x-10;
        float nameWidth=Math.Max(15,room-tw-10);
        c.Label(x,cy-9,p.Name,Canvas.White,font,nameWidth,true);
        float tag=x+Math.Min(nameWidth,c.Length(p.Name,font))+10;
        c.Box(tag,cy-18,tw,19,0x1f363a,9,0x315054);
        c.Label(tag,cy-9,status,p.Status==ProjectStatus.Active?Canvas.Good:Canvas.Dim,11,tw,false,.5f);
        string summary=StructureSummary(d);
        c.Label(x,cy+14,summary,0xc3bbdc,12,room);
        Lab.HeaderDescription(c,x,cy,room,tag+tw-x,c.Length(summary,12),d.Description);
        c.Move(x,cy-22);ImGui.Dummy(Lab.V(room,46));
        Lab.HeaderTip(p.Name+"\n"+summary,d.Description);
        if(ImGui.BeginPopupContextItem("project")) { try { Actions(p.Id,false); } finally { ImGui.EndPopup(); } }
        if(!p.Standalone)
        {
            var current=presets.GetValueOrDefault(d.Id);
            var basis=current??p.Basis??d;
            if(!comparison.TryGetValue(p.Id,out var prior)||!ReferenceEquals(d,prior.Local)||!ReferenceEquals(basis,prior.Current))
                comparison[p.Id]=prior=(d,basis,!Structure.Equivalent(d,basis));
            string link=Word("Preset")+" · "+basis.Name;
            float left=c.Narrow?x:end;
            float span=Math.Max(1,(c.Narrow?end:w-x)-left);
            bool compare=c.Hit("linked",left,c.Narrow?by:cy+4,span,25,out var hot);
            c.Label(left,c.Narrow?by+13:cy+16,link,prior.Different?Canvas.Warn:hot?Canvas.White:Canvas.Dim,12,span,false,c.Narrow?0:1);
            Tip(link+"\n"+(current==null?Word("Preset unavailable"):Word("Compare project and preset")));
            if(compare && current!=null) ComparePreset(p,current);
        }
        c.End(h);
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
        Lab.Title(Word("Presets").ToUpperInvariant(),d.Name,StructureSummary(d),description:d.Description);
        Lab.HeaderTip(d.Name,d.Description);
        if (Btn(Word("Edit"))) Change(()=>EditPreset(presets[d.Id]));
        Same(); if (Btn(Word("Create Project"))) Change(()=>FromPreset(presets[d.Id]));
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
        if (complete && p.NeedsConfirmation(key,step,goals.Values))
        {
            bool fills=p.Definition.Phases.Single(x=>x.Id==key.Phase).Goals.Any(g=>
                g.IsTask && (step==null || g.Step==step) && p.TaskCount(key,g.Id)<g.TaskLimit);
            Ask(WindowKind.Complete,Word(fills?"Finish tasks":"Complete despite open goals?"),null,_=>Apply());
        }
        else Apply();
    }

    private readonly Dictionary<Guid,string> boardQueries=[];
    private readonly Dictionary<Guid,Guid> selection = [];
    private float Meter(Canvas c,float right,float cy,long? amount,long total,float available,bool? closed=null)
    {
        double? ratio=total>0?(double?)amount/total:closed==true?1:0;
        bool pending=closed==false&&ratio>=1;
        string percent=pending?Word("Open"):$"{Math.Min(1,ratio??0)*100:0} %";
        string text=amount==null?$"? / {total}":$"{amount} / {total} · {percent}";
        float digits=c.Length(text,12)+3;
        var (w,track)=Presentation.RowMeter(c.width,available,digits);
        if(pending)ratio=.99;
        if(track>0)Gauge(c.At(right-w,cy-2),track*Lab.Scale,4*Lab.Scale,ratio,Color(ratio));
        c.Label(right-digits,cy,text,ratio==null?Canvas.Dim:ratio>=1?Canvas.Good:ratio>0?Canvas.Warn:Canvas.Bad,12,digits,false,1);
        return w;
    }

    private void Hierarchy(Preset d,Project? p,Balance? balance,bool edit=false)
    {
        var tree = new Structure(d);
        var labels=MatrixModel.Labels(d,groupOrder);
        Guid owner = edit ? Guid.Empty : p?.Id ?? d.Id;
        var state = p == null && !edit ? catalog : layout;
        if (!state.Expanded.TryGetValue(owner,out var expanded)) state.Expanded[owner]=expanded=[];
        var nodes = tree.Nodes.ToArray();
        var counts=nodes.Where(x=>x.Group.HasValue).ToLookup(x=>x.Group);
        var search=edit?structureSearch:boardQueries.GetValueOrDefault(owner,"");
        var query=search.Trim();
        bool Match(Node n)=>LinkPicker.Matches(query,edit&&n.Group is Guid id?labels[id]:"",[new(n,"")]);
        void Toggle(IEnumerable<Node> subset,bool value)
        {
            foreach(var node in subset) expanded[node.Id]=value;
            dirty |= settings.Remember && !edit;
        }
        var mode=Presentation.LayoutOrDefault(settings.View);
        float available=Lab.Width;
        bool refresh=p!=null;
        float refreshWidth=refresh?ButtonWidth(Word("Refresh goals"))/Lab.Scale+6:0;
        if(available<258+refreshWidth && ImGui.GetCursorPosX()>2*Unit){ImGui.NewLine();available=Lab.Width;}
        bool wrap=available<258+refreshWidth;
        float combo=Math.Clamp(available*.23f,94,150);
        float input=Math.Clamp(available-combo-7-(wrap?0:refreshWidth),60,260);
        Inset(Math.Max(0,available-combo-input-7-(wrap?0:refreshWidth))*Lab.Scale);
        ImGui.SetNextItemWidth(input*Lab.Scale);
        if(ImGui.InputTextWithHint("##find",Word(edit?"Phase, step or group":"Phase or step"),ref search,120))
        {
            if(edit)structureSearch=search;else boardQueries[owner]=search;
            query=search.Trim();
        }
        Lab.Same(7);
        ImGui.SetNextItemWidth(combo*Lab.Scale);
        if(ImGui.BeginCombo("##view",Word("View")))
        {
            try
            {
                if(ImGui.Selectable(Word("Expand all")))Toggle(nodes,true);
                if(ImGui.Selectable(Word("Collapse all")))Toggle(nodes,false);
                if(p!=null)
                {
                    if(ImGui.Selectable(Word("Collapse completed steps")))Toggle(nodes.OfType<Step>().Where(s=>p.Done.Any(x=>x.Steps.Contains(s.Id))),false);
                    if(ImGui.Selectable(Word("Collapse completed phases")))Toggle(d.Phases.Where(ph=>p.Done.Any(x=>x.Key.Phase==ph.Id&&x.Closed)),false);
                }
            }
            finally { ImGui.EndCombo(); }
        }
        if(refresh)
        {
            if(!wrap)Same();
            if(Btn(Word("Refresh goals")))goals.Requested=true;
        }
        ImGui.Separator();
        int room = Math.Max(0,(int)(ImGui.GetContentRegionAvail().Y/ImGui.GetFrameHeightWithSpacing())-2);
        bool Row(Node n,Node parent,PhaseKey? key,bool? done,long count,long total,bool initial)
        {
            if (!expanded.TryGetValue(n.Id,out var open)) expanded[n.Id]=open=initial;
            if(query.Length>0 && n is not Step) open=true;
            bool instance=n is Instance,phaseRow=n is Phase;
            if(phaseRow)Lab.Gap(4);
            var c=Canvas.Here();
            float w=c.width,h=Lab.Size.Row(n),cy=h/2;
            bool collapse=!instance||mode!=ViewMode.Hybrid;
            if(!edit && !ImGui.IsRectVisible(c.origin,c.At(w,h)))
            {
                c.End(h);
                return !collapse||open;
            }
            bool hot=ImGui.IsWindowHovered()&&ImGui.IsMouseHoveringRect(c.origin,c.At(w,h));
            bool selected=edit && showLinks && n.Id==linkFocus;
            if(!instance||collapse||hot||selected)
                c.Box(0,0,w,h,selected?Lab.Active:hot?0x2c2942:instance?0x141824:phaseRow?Lab.Raised:Lab.Card,phaseRow||instance?4:0);
            if(phaseRow)c.Box(0,0,3,h,0x9c7ee0,1);
            float l=instance?12:3+(phaseRow||c.Narrow?10:c.Medium?16:30),r=w-(c.Medium?6:11);
            if(p!=null)
            {
                if(key is PhaseKey k && done is bool flag)
                {
                    ImGui.BeginDisabled(p.Status==ProjectStatus.Archived);
                    if(c.Hit("check",l,cy-8.5f,17,17,out _))Mark(p,k,n is Step?n.Id:null,!flag);
                    c.Tick(l,cy,flag);
                    l+=17+c.Gap;
                    if(p.Mode(k,n.Id)==Rule.Hold)
                    {
                        if(c.Button("!",l,cy-11,19,Lab.Raised,22,Canvas.Warn))SetMode(p,k,n.Id,Rule.Automatic);
                        Tip(Word("Release hold")); l+=22;
                    }
                    ImGui.EndDisabled();
                }
                if(n is Step || (phaseRow && total==0))
                {
                    string status=Word(done==true?"Done":"Open");
                    float size=Math.Max(54,c.Length(status,12)+3);
                    c.Label(r-size,cy,status,done==true?Canvas.Good:Canvas.Dim,12,size,false,1);
                    r-=size+c.Gap;
                }
                else r-=Meter(c,r,cy,count,total,w-188,done)+c.Gap;
            }
            float edge=r;
            if(edit)r-=106+2*c.Gap;
            if(n is Phase ph&&!c.Narrow&&r-l>205)
            {
                var info=$"{ph.Steps.Count} {Word(ph.Steps.Count==1?"Step":"Steps")}";
                float span=c.Length(info,12)+4;
                c.Label(r-span,cy,info,Canvas.Dim,12,span,false,1); r-=span+c.Gap;
            }
            bool hit=c.Hit("toggle",l,0,r-l,h,out bool over);
            if(!collapse)open=true;
            else
            {
                if(hit&&dragging==null){expanded[n.Id]=open=!open;dirty|=settings.Remember&&!edit;}
                c.Chevron(l,cy,open); l+=c.Narrow?18:23;
            }
            int index=n is Step step && parent is Phase phase ? phase.Steps.IndexOf(step)+1 : 0;
            string name=index==0?n.Name:Presentation.StepLabel(n.Name,index);
            if(n is Step {Manual:true}) name+=" · "+Word("Manual");
            if(index>0)
            {
                c.Label(l,cy,index.ToString("00"),0xa397c2,11);
                l+=c.Narrow?21:26;
            }
            float font=instance?16:13;
            c.Label(l,cy,name,over?0xdfcafa:Lab.White,font,r-l,instance||phaseRow);
            float start=l+c.Length(name,font)+(instance?9:14);
            float noteWidth=Presentation.NoteSpace(r-l,c.Length(name,font),instance);
            if(noteWidth>0)c.Label(start,cy,n.Description,Canvas.Dim,instance?13:12,noteWidth);
            if(Delayed())
            {
                ImGui.BeginTooltip();
                ImGui.PushTextWrapPos(270*Lab.Scale);
                Text(n.Name+(n.Description.Length>0?"\n"+n.Description:"")+(edit?"\n"+Word("Drag to another row in this section"):""));
                ImGui.PopTextWrapPos();ImGui.EndTooltip();
            }
            if(edit)
            {
                EditNode(tree,n,parent,c,edge-40,cy);
                LinkBadge(n,n.Group is Guid group?labels[group]:Word("Free"),n.Group.HasValue?counts[n.Group].Count():0,c,edge-106-c.Gap,cy);
            }
            c.End(h);
            if(open && edit && n is Phase ownerPhase && HasAllocation(ownerPhase))
            {
                var status=PhaseDistribution.Calculate(ownerPhase).Status;
                Chip(AllocationText(status),AllocationColor(status));
            }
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
                content();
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
                                    var name=ItemName(share.Key.Item)+" · "+Q(share.Key.Quality);
                                    RequirementRow(share.Key.Item,ItemName(share.Key.Item),Q(share.Key.Quality),step!=null,share.Completed?share.Quantity:share.Credit,share.Quantity,false);
                                    Tip($"{name}\n{Word("Assigned")} {share.Quantity} · {(share.Completed ? Word("Completed") : $"{Word("Available")} {share.Credit?.ToString()??"?"}")}");
                                }
                            }
                            else foreach(var m in Structure.Lines(n))
                            {
                                long qty=step==null ? dist.Items.First(x=>x.Key==m.Key).Unassigned : m.Quantity;
                                if(qty>0) { RequirementRow(m.Item,ItemName(m.Item),Q(m.Quality),step!=null,null,qty,true); Tip(ItemName(m.Item)+" × "+qty); }
                            }
                            if (!edit)
                                foreach(var g in tree.Goals(n)) GoalRow(p,key,g,step!=null);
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
            bool rail=width/Lab.Scale>660;
            void SelectInstance(bool horizontal)
            {
                int index=0;
                foreach(var item in list)
                {
                    index++;
                    if(horizontal && index>1) Lab.Same(0);
                    var phases=tree.Children(item).Count();
                    var completed=p?.Done.Count(x=>x.Key.Instance==item.Id&&x.Closed);
                    float w=horizontal?148:Lab.Width;
                    var (title,detail)=Presentation.InstanceLabel(item.Name,$"{phases} {Word("Phases")}");
                    if(Lab.Rail("pick"+item.Id,w,title,detail,current==item,completed,phases)) current=item;
                    Tip(item.Name+"\n"+item.Description+(completed.HasValue?$"\n{completed}/{phases} {Word("Phases")}":""));
                }
                selection[owner]=current.Id;
            }
            float paneHeight=WindowPlacement.BodyHeight(ImGui.GetContentRegionAvail().Y,Unit);
            if(rail)
            {
                float railWidth=Unit*Presentation.PaneWidth(settings.InstanceWidth,width/Unit,false);
                bool showRail=ImGui.BeginChild("rail",new Vector2(railWidth,paneHeight),false);
                try { if(showRail) { Lab.Label(Word("Instances").ToUpperInvariant()+" · "+list.Length,0xbba8e6,11); SelectInstance(false); } } finally { ImGui.EndChild(); }
                Divider(false,railWidth,width);
            }
            else
            {
                float stripHeight=Lab.Scale*57+ImGui.GetStyle().ScrollbarSize+Space;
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
        int columns=Presentation.SectionColumns(width/Lab.Scale,list.Length);
        if(mode==ViewMode.Sections && ImGui.BeginTable("cards",columns,ImGuiTableFlags.PadOuterX))
        {
            try
            {
                // A single table row lets each column stack independently in the same scroll region.
                for(int col=0;col<columns;col++)
                {
                    ImGui.TableNextColumn();
                    for(int i=col;i<list.Length;i+=columns)
                    {
                        ImGui.Spacing(); RenderInstance(list[i]); ImGui.Spacing();
                    }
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
    partial void EditNode(Structure tree,Node n,Node parent,Canvas canvas,float x,float cy);
    partial void EditLines(Structure tree,Node n,Phase phase,PhaseDistribution dist);
    private void SetMode(Project p,PhaseKey key,Guid node,Rule mode)
    {
        var next=p.SnapshotCopy();
        next.Override(key,node,mode);
        Keep(store.Save(next));
    }
    private void GoalRow(Project? p, PhaseKey key, Requirement g,bool step)
    {
        if(g.IsTask){TaskRow(p,key,g,step);return;}
        if(p==null){RequirementRow(g.Target.Row,GoalName(g.Target),"",step,null,(long)(g.Target.Minimum??1),true,g.Target.Kind);Tip(GoalName(g.Target));return;}
        var o=goals.Values.Get(p,g);
        var mode=p.Mode(key,g.Id);
        var status=mode==Rule.Automatic && p.AutomationSource(key,g)==null ? Word("Manual") : Word(mode.ToString());
        var label=GoalName(g.Target);
        var details=$"{label} · {Word(o.Status)} · {Word(o.Compare(g.Target.Minimum).ToString())} · {status}";
        if(Word(o.Status)!=Word("Current")) label+=" · "+Word(o.Status);
        label+=" · "+status;
        long? value=g.Target.Minimum!=null?(o.Value?.Access==false?0:(long?)o.Value?.Number):o.Value==null?null:o.Value.Unlocked==true?1:0;
        RequirementRow(g.Target.Row,label,"",step,value,(long)(g.Target.Minimum??1),false,g.Target.Kind);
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

    private void StockDialog(Project project,uint item)
    {
        var prior=project.Counts?.GetValueOrDefault(item);
        string nq=prior?.Nq.ToString()??"0",hq=prior?.Hq.ToString()??"0";
        ShowDialog(WindowKind.ManualStock,Word("Manual inventory"),()=>
        {
            ImGui.TextWrapped(ItemName(item));
            ImGui.TextWrapped(Word("Stock entry"));
            ImGui.SetNextItemWidth(Unit*9);
            ImGui.InputText("NQ",ref nq,16,ImGuiInputTextFlags.CharsDecimal);
            ImGui.SetNextItemWidth(Unit*9);
            ImGui.InputText("HQ",ref hq,16,ImGuiInputTextFlags.CharsDecimal);
            bool nqValid=int.TryParse(nq,out int normal) && normal>=0;
            bool valid=int.TryParse(hq,out int high) && high>=0 && nqValid;
            void Apply(StockPair? pair)
            {
                Keep(store.SetStock(projects[project.Id],item,pair));
                flow.Close();
            }
            if(!valid)Warning(Word("Stock input"));
            ImGui.BeginDisabled(!valid);
            bool submit=Primary(Word("Save")) || KeyPressed(ImGuiKey.Enter);
            ImGui.EndDisabled();
            if(valid && submit){Apply(new(normal,high));return;}
            Same(); if(Cancel()){flow.Close();return;}
            if(prior!=null && Btn(Word("Forget stock")))Apply(null);
        });
    }

    private void Materials(Project p,Balance b)
    {
        if (!filters.TryGetValue(p.Id,out var f)) filters[p.Id]=f=new();
        var labels=new[]{"Name",Word("Remaining"),Word("Amount"),Word("Missing"),Word("Total demand"),Word("Coverage"),Word("Coverage %")};
        var wide=ImGui.GetContentRegionAvail().X>Unit*43;
        ImGui.SetNextItemWidth(wide?ImGui.GetContentRegionAvail().X-Unit*31:-1);
        ImGui.InputTextWithHint("##search",Word("Search materials"),ref f.Name,100);
        if(wide) Same();
        ImGui.SetNextItemWidth(Unit*9);
        if(ImGui.BeginCombo("##sort",labels[f.Column]))
        {
            try { for(int i=0;i<labels.Length;i++) if(ImGui.Selectable(labels[i],i==f.Column)) f.Column=i; }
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
                for(int i=0;i<f.Numbers.Length;i++)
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
        bool traceVisible=false;
        if (!ImGui.BeginTable("stock-coverage",3,ImGuiTableFlags.Resizable|ImGuiTableFlags.ScrollY,
            new Vector2(0,WindowPlacement.BodyHeight(ImGui.GetContentRegionAvail().Y,Unit,5)))) return;
        try
        {
            ImGui.TableSetupColumn("Material",ImGuiTableColumnFlags.WidthStretch,p.Inventory.ManualStock?1.1f:.75f);
            ImGui.TableSetupColumn(Word("Progress"),ImGuiTableColumnFlags.WidthStretch,1);
            // WidthFixed sets the starting width. Blocking resize here redirects the second divider to Material.
            ImGui.TableSetupColumn(Word("Missing column"),ImGuiTableColumnFlags.WidthFixed,
                Math.Max(62*Lab.Scale,ImGui.CalcTextSize(Word("Missing column")).X+8*Lab.Scale));
            ImGui.TableSetupScrollFreeze(0,1);
            ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
            for(int col=0;col<3;col++)
            {
                ImGui.TableSetColumnIndex(col);
                var header=Canvas.Here();
                header.Label(0,17,col==0?"Material":Word(col==1?"Progress":"Missing column"),Canvas.White,13,header.width,true,.5f);
                header.End(34);
            }
            foreach(var d in f.Apply(b,ItemName))
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0,Canvas.Ink(Lab.Card));
                var material=Canvas.Here();
                float cy=Lab.RowHeight/2f;
                material.Move(6,cy-9);
                Icon(d.Key.Item,settings.MaterialIcons,null,18);
                var name=ItemName(d.Key.Item)+" · "+Q(d.Key.Quality);
                float left=(ImGui.GetCursorScreenPos().X-material.origin.X)/Lab.Scale;
                float room=material.width-left;
                if(p.Inventory.ManualStock)
                {
                    var pair=p.Counts?.GetValueOrDefault(d.Key.Item);
                    name+="\n"+Word("Manual inventory")+" · NQ "+(pair?.Nq.ToString()??"?")+" / HQ "+(pair?.Hq.ToString()??"?");
                    if(p.Status!=ProjectStatus.Archived)
                    {
                        ImGui.PushID($"{d.Key.Item}-{d.Key.Quality}");
                        try
                        {
                            string edit=Word("Edit");
                            if(room<material.Length(edit)+64)edit="…";
                            float w=material.Length(edit)+16;
                            room-=w+6;
                            if(material.Button(edit,Math.Max(0,material.width-w-2),cy-11,w,Lab.Raised,22))
                                StockDialog(p,d.Key.Item);
                            Tip(Word("Edit")+" · "+name);
                        }
                        finally { ImGui.PopID(); }
                    }
                }
                material.Label(left,cy,ItemName(d.Key.Item)+" · "+Q(d.Key.Quality),Canvas.White,13,Math.Max(0,room));
                material.End(Lab.RowHeight);
                if(ImGui.IsItemHovered())
                    Tip(name+"\n"+Word("Remaining")+" "+d.Remaining+" · "+Word("Surplus")+" "+
                        (b.Amount(d)==null?"?":b.Surplus.GetValueOrDefault(d.Key).ToString()));
                ImGui.TableSetColumnIndex(1);
                var c=Canvas.Here();
                CoverageBar(c,cy,d);
                c.Move(0,cy-10);
                ImGui.Dummy(c.Size(Math.Max(1,c.width),20));
                if(ImGui.IsItemHovered())
                {
                    traceVisible=true;
                    if(hoveredMaterial!=(p.Id,d.Key))tracePage=0;
                    hoveredMaterial=(p.Id,d.Key);
                    TraceTooltip(p,b,d,ItemName(d.Key.Item)+" · "+Q(d.Key.Quality));
                }
                c.End(Lab.RowHeight);
                ImGui.TableSetColumnIndex(2);
                var lack=Canvas.Here();
                lack.Label(0,cy,Coverage.CountText(d.Shortfall),d.Shortfall switch
                    {null=>Canvas.Dim,0=>Canvas.Good,_=>Canvas.Bad},13,lack.width,true,.5f);
                lack.End(Lab.RowHeight);
            }
            if(!traceVisible && hoveredMaterial?.Project==p.Id)hoveredMaterial=null;
        }
        finally { ImGui.EndTable(); }
    }
}
