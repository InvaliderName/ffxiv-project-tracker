using System.Numerics;
using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private Guid? linkFocus, directSource;
    private bool wasSide, requestPicker, showLinks, showFree;
    private string linkSearch="", structureSearch="";
    private Guid? inspectGroup;
    private Vector2 anchor;
    private static string LinkTitle(LinkMode mode)=>Word(mode switch
    {
        LinkMode.Direct=>"Direct selection", LinkMode.Sidebar=>"Sidebar", _=>"Popover"
    });
    private void ResetLinks()
    {
        requestPicker=showLinks=showFree=false;
        linkFocus=directSource=inspectGroup=null;
        linkSearch="";
    }
    private void Inspect(Node node)
    {
        ResetLinks();
        linkFocus=node.Id;
        showLinks=requestPicker=true;
    }
    private void PickLink(Draft draft,Node n)
    {
        if(settings.Links!=LinkMode.Direct) { Inspect(n); return; }
        var tree=new Structure(draft.Data);
        var source=tree.Nodes.FirstOrDefault(x=>x.Id==directSource);
        ResetLinks();
        if(source==null) { directSource=n.Id; return; }
        if(source.Id==n.Id) return;
        directSource=source.Id;
        if(source.GetType()!=n.GetType()) { notice=Word("Pick a target at the same level"); return; }
        var labels=MatrixModel.Labels(draft.Data,groupOrder);
        string Describe(Node node)=>PathFor(draft.Data,node)+" · "+(node.Group is Guid id?labels[id]:Word("Free"));
        var result=n.Group??source.Group;
        string action=result is Guid group?labels[group]:Word("New shared group");
        Ask(WindowKind.Connect,Describe(source)+"\n"+Describe(n)+"\n→ "+action+"\n"+Word("Only the link changes. Use Merge structures to align existing content."),null,_=>
        {
            LinkPicker.Connect(tree,source,n);
            ResetLinks();
        });
    }

    private void LinkBadge(Node node,string label,int count,Draft draft)
    {
        float height=Lab.Size.Row(node);
        if(Lab.Hit("##link",99,height,out var at,out var hot)) PickLink(draft,node);
        Lab.Badge(at+Lab.V(0,(height-Lab.Size.Badge)/2),91,label,count);
        if(hot) ImGui.GetWindowDrawList().AddRect(at+Lab.V(0,(height-Lab.Size.Badge)/2),at+Lab.V(91,(height+Lab.Size.Badge)/2),Ink(Violet),Space);
        if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) Inspect(node);
        if(hot) Tip(PathFor(draft.Data,node)+"\n"+label+" · "+LinkTitle(settings.Links)+"\n"+Word("Manage group"));
    }

    private void LinkWorkspace(Draft draft)
    {
        var nodes=new Structure(draft.Data).Nodes.ToArray();
        Node? Focus()=>nodes.FirstOrDefault(x=>x.Id==linkFocus);
        if(nodes.FirstOrDefault(x=>x.Id==directSource) is {} src)
        {
            ImGui.TextWrapped(PathFor(draft.Data,src)+" · "+Word("Pick a target at the same level"));
            if(Btn(Word("Cancel"))) ResetLinks();
            if(src.Group!=null) { Same(); if(Btn(Word("Unlink"))) { new Structure(draft.Data).Join(src,null); ResetLinks(); } }
            Same(); if(Btn(Word("Groups"))) Inspect(src);
        }
        else directSource=null;
        if(dialog==null && KeyPressed(ImGuiKey.Escape) && !ImGui.IsAnyItemActive()) ResetLinks();
        var room=ImGui.GetContentRegionAvail();
        bool side=settings.Links==LinkMode.Sidebar && room.X>=53*Unit;
        bool split=side && showLinks && Focus()!=null;
        float panel=Unit*Presentation.PaneWidth(settings.GroupWidth,room.X/Unit,true);
        float height=WindowPlacement.BodyHeight(room.Y,Unit,16);
        bool visible=ImGui.BeginChild("editorBody",new Vector2(split?room.X-panel-Unit:0,height),false,ImGuiWindowFlags.HorizontalScrollbar);
        try { if(visible) Hierarchy(draft.Data,null,null,true); }
        finally { ImGui.EndChild(); }
        if(!showLinks || Focus() is not {} focus) { showLinks=false; return; }
        if(side)
        {
            wasSide=true;
            requestPicker=false;
            if(!split)return;
            Divider(true,panel,room.X);
            bool draw=ImGui.BeginChild("links",new Vector2(0,height),true);
            try { if(draw) LinkPanel(draft,focus); }
            finally { ImGui.EndChild(); }
            return;
        }
        if(dialog!=null) return;
        if(requestPicker || wasSide)
        {
            wasSide=false;
            anchor=ImGui.GetMousePos()-ImGui.GetWindowPos();
            ImGui.OpenPopup("linkPicker");
            requestPicker=false;
        }
        var size=Vector2.Min(new Vector2(29,40)*Unit,Vector2.Max(new Vector2(13,10)*Unit,ImGui.GetWindowSize()-new Vector2(2,4)*Unit));
        var min=new Vector2(.5f,2)*Unit;
        var max=Vector2.Max(min,ImGui.GetWindowSize()-size-min);
        ImGui.SetNextWindowPos(ImGui.GetWindowPos()+Vector2.Clamp(anchor,min,max));
        ImGui.SetNextWindowSize(size);
        if(ImGui.BeginPopup("linkPicker"))
        {
            try { LinkPanel(draft,focus); if(dialog!=null || !showLinks) ImGui.CloseCurrentPopup(); }
            finally { ImGui.EndPopup(); }
        }
        else showLinks=false;
    }

    private void LinkPanel(Draft draft,Node n)
    {
        var tree=new Structure(draft.Data);
        var model=new MatrixModel(groupOrder);
        var rows=n switch
        {
            Instance=>model.Rows<Instance>(draft.Data,false),
            Phase=>model.Rows<Phase>(draft.Data,false),
            _=>model.Rows<Step>(draft.Data,false)
        };
        var groups=rows.ToLookup(x=>x.Element.Group);
        var title=Word(n is Instance?"Instance groups":n is Phase?"Phase groups":"Step groups");
        if(Btn("×",Word("Close"))) { ResetLinks(); return; }
        Same(); ImGui.TextColored(Violet,title);
        ImGui.TextWrapped(PathFor(draft.Data,n));
        var current=n.Group is Guid g?model.Label(g):Word("Free");
        void Assign(Guid? key)
        {
            if(n.Group==key) return;
            if(key is Guid id && n.Group.HasValue)
                Ask(WindowKind.SwitchGroup,PathFor(draft.Data,n)+" · "+current+" → "+model.Label(id)+"? "+Word("The current membership will end."),null,_=>tree.Join(n,id,true));
            else tree.Join(n,key);
        }
        if(n.Group is Guid key)
        {
            if(Primary(current+" · "+Word("Members"))) { inspectGroup=key; showFree=false; }
            Same(); if(Btn(Word("Unlink"))) { Assign(null); inspectGroup=null;return; }
        }
        if(Btn(Word("+ Group")))
        {
            Assign(model.Add());
            linkSearch="";showFree=false;inspectGroup=null;
            return;
        }
        Same(); if(Btn(Word("Free")+" · "+groups[null].Count())) { showFree=true;inspectGroup=null;linkSearch=""; }
        if(inspectGroup is Guid chosen && !model.Groups.Contains(chosen)) inspectGroup=null;
        ImGui.Separator();
        if(inspectGroup.HasValue || showFree)
        {
            if(Btn("‹ "+Word("Groups"))) { inspectGroup=null;showFree=false;linkSearch="";return; }
            Same(); ImGui.TextColored(Violet,inspectGroup is Guid selected?model.Label(selected):Word("Free"));
        }
        if(inspectGroup is Guid group)
        {
            var members=groups[group].ToArray();
            if(n.Group!=group && Primary(Word("Assign")+" · "+model.Label(group))) { Assign(group); return; }
            if(members.Length>1 && Btn(Word("Merge structures"))) FusionDialog(draft,members[0].Element.Id,model.Label(group));
            if(Btn(Word("Delete group"))) Ask(WindowKind.DeleteGroup,model.Label(group)+Word(" · Remove all memberships? Elements are kept."),null,_=>{
                model.Delete(tree,rows,group);inspectGroup=null;
            });
        }
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##findLink",Word("Search name, path or G number"),ref linkSearch,128);
        bool list=ImGui.BeginChild("results"+n.Id+inspectGroup+showFree,new Vector2(0,Math.Max(Unit*5,ImGui.GetContentRegionAvail().Y)),false);
        try
        {
            if(!list)return;
            bool found=false;
            if(showFree || inspectGroup.HasValue)
            {
                foreach(var row in groups[inspectGroup])
                {
                    if(!LinkPicker.Matches(linkSearch,inspectGroup is Guid id?model.Label(id):"",[row]))continue;
                    found=true;
                    if(Lab.Entry("##"+row.Element.Id,"",row.Element.Name,row.Parent,row.Element==n))
                    { linkFocus=row.Element.Id;inspectGroup=null;showFree=false;linkSearch="";break; }
                }
            }
            else foreach(var id in model.Groups)
            {
                var members=groups[id];
                string code=model.Label(id);
                if(!LinkPicker.Matches(linkSearch,code,members))continue;
                found=true;
                var first=members.First();
                if(Lab.Entry("##"+id,code,first.Element.Name,first.Parent+" · "+members.Count(),n.Group==id) ||
                    ImGui.IsItemClicked(ImGuiMouseButton.Right))
                { inspectGroup=id;linkSearch="";break; }
            }
            if(!found) ImGui.TextColored(Gray,Word("No matches"));
        }
        finally { ImGui.EndChild(); }
    }
    private readonly Dictionary<Guid,int> groupOrder=[];
    private static string PathFor(Preset d,Node node)
    {
        var phase=node is Step s?new Structure(d).Owner(s):node as Phase;
        var owner=d.Instances.Find(i=>i.Id==phase?.Target);
        return string.Join(" › ",new[]{owner?.Name,node is Step?phase?.Name:null,node.Name}.OfType<string>());
    }
}
