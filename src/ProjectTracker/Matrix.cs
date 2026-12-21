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
        Ask(Describe(source)+"\n"+Describe(n)+"\n→ "+action+"\n"+Word("Only the link changes. Use Merge structures to align existing content."),null,_=>
        {
            LinkPicker.Connect(tree,source,n);
            ResetLinks();
        });
    }

    private void LinkBadge(Node node,string label,int count,Draft draft)
    {
        var at=ImGui.GetCursorScreenPos();
        var size=new Vector2(Unit*6.8f,ImGui.GetFrameHeight());
        if(ImGui.InvisibleButton("##link",size)) PickLink(draft,node);
        bool hot=ImGui.IsItemHovered();
        var draw=ImGui.GetWindowDrawList();
        bool selected=node.Id==directSource || showLinks && node.Id==linkFocus;
        draw.AddRectFilled(at,at+size,Ink(Hex(selected?0x564178:hot?0x403556:count==0?0x191d2b:0x2c2343)),Space);
        draw.AddRect(at,at+size,Ink(selected?Violet:Hex(0x534172)),Space);
        var center=at+new Vector2(Unit,size.Y/2);
        var offset=new Vector2(.19f,-.19f)*Unit;
        draw.AddCircle(center-offset,.31f*Unit,Ink(Violet),14);
        draw.AddCircle(center+offset,.31f*Unit,Ink(Violet),14);
        draw.AddLine(center-offset,center+offset,Ink(Violet));
        Caption(at+new Vector2(Unit*1.95f,0),Unit*(count==0?4.7f:2.8f),size.Y,label,Violet);
        if(count>0)
        {
            draw.AddLine(at+new Vector2(Unit*4.85f,3),at+new Vector2(Unit*4.85f,size.Y-3),Ink(Violet,.35f));
            Caption(at+new Vector2(Unit*5.15f,0),Unit*1.64f,size.Y,count.ToString(),Gray);
        }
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
        if(dialog==null && ImGui.IsKeyPressed(ImGuiKey.Escape) && !ImGui.IsAnyItemActive()) ResetLinks();
        var room=ImGui.GetContentRegionAvail();
        bool side=settings.Links==LinkMode.Sidebar && room.X>=53*Unit;
        bool split=side && showLinks && Focus()!=null;
        float panel=Unit*Presentation.PaneWidth(settings.GroupWidth,room.X/Unit,true);
        bool visible=ImGui.BeginChild("editorBody",new Vector2(split?room.X-panel-Unit:0,0),false);
        try { if(visible) Hierarchy(draft.Data,null,null,true); }
        finally { ImGui.EndChild(); }
        if(!showLinks || Focus() is not {} focus) { showLinks=false; return; }
        if(side)
        {
            wasSide=true;
            requestPicker=false;
            if(!split)return;
            Divider(true,panel,room.X);
            bool draw=ImGui.BeginChild("links",new Vector2(0,0),true);
            try { if(draw) LinkPanel(draft,focus); }
            finally { ImGui.EndChild(); }
            return;
        }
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

    private static bool LinkEntry(string key,string name,string path,string code,bool selected)
    {
        var pos=ImGui.GetCursorScreenPos();
        var size=new Vector2(Math.Max(1,ImGui.GetContentRegionAvail().X),Unit*(path.Length==0?2:3.3f));
        bool hit=ImGui.InvisibleButton(key,size);
        var draw=ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos,pos+size,Ink(Hex(selected?0x382c54:ImGui.IsItemHovered()?0x302b46:0x202435)),Space);
        float right=LabelWidth(code)+Unit;
        Caption(pos+new Vector2(Space,0),size.X-right-Space,Unit*2,name,Vector4.One);
        Caption(pos+new Vector2(size.X-right+Space,0),right,Unit*2,code,Violet);
        if(path.Length>0) Caption(pos+new Vector2(Space,Unit*1.75f),size.X-2*Space,Unit*1.25f,path,Gray);
        Tip(name+"\n"+path);
        return hit;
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
                Ask(PathFor(draft.Data,n)+" · "+current+" → "+model.Label(id)+"? "+Word("The current membership will end."),null,_=>tree.Join(n,id,true));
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
            if(Btn(Word("Delete group"))) Ask(model.Label(group)+Word(" · Remove all memberships? Elements are kept."),null,_=>{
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
                    if(LinkEntry("##"+row.Element.Id,row.Element.Name,row.Parent,Word("Choose an element"),row.Element==n))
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
                if(LinkEntry("##"+id,code+" · "+first.Element.Name,first.Parent,members.Count().ToString(),n.Group==id) ||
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
