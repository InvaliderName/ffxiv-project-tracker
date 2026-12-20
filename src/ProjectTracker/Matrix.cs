using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    // Empty groups exist only for the lifetime of the draft dialog.
    private void Matrix<T>(Draft draft, List<Guid> groups,string title) where T:Node
    {
        var tree=new Structure(draft.Data);
        var entries=tree.Nodes.OfType<T>().ToArray();
        foreach(var entry in entries)
            if(entry.Group is Guid group && !groups.Contains(group)) groups.Add(group);
        ImGui.PushID(typeof(T).Name);
        try
        {
            if(!ImGui.CollapsingHeader($"{title}  ·  {entries.Length}###section",ImGuiTreeNodeFlags.DefaultOpen))return;
            if(Primary(L("+ Group","+ Gruppe"))) groups.Add(Guid.NewGuid());
            Same(); ImGui.TextColored(Gray,$"{entries.Count(x=>x.Group==null)} "+L("independent","unabhängig"));
            if(entries.Length==0)return;
            int page=matrixPages.GetValueOrDefault(typeof(T));
            const int batch=48;
            page=Math.Clamp(page,0,(Math.Max(1,groups.Count)-1)/batch);
            if(groups.Count>batch)
            {
                Same(); if(Btn("<") && page>0) page--;
                Same(); Text($"{page+1}/{(groups.Count+batch-1)/batch}");
                Same(); if(Btn(">") && (page+1)*batch<groups.Count) page++;
                matrixPages[typeof(T)]=page;
            }
            var columns=groups.Skip(page*batch).Take(batch).ToArray();
            float col=Unit*3.6f;
            float w=ImGui.GetContentRegionAvail().X;
            float label=Math.Max(Math.Min(18*Unit,w*.46f),w-col*columns.Length-Space*4);
            var flags=ImGuiTableFlags.RowBg|ImGuiTableFlags.ScrollX|ImGuiTableFlags.ScrollY|
                      ImGuiTableFlags.SizingFixedFit|ImGuiTableFlags.BordersInnerV;
            var height=Math.Min(19*Unit,(entries.Length+1.6f)*ImGui.GetFrameHeightWithSpacing()+Unit);
            if(!ImGui.BeginTable("members"+columns.Length,columns.Length+1,flags,new System.Numerics.Vector2(0,height)))return;
            try
            {
                ImGui.TableSetupColumn("Name",ImGuiTableColumnFlags.WidthFixed,label);
                foreach(var id in columns) ImGui.TableSetupColumn("G"+(1+groups.IndexOf(id)),ImGuiTableColumnFlags.WidthFixed,col-Space*2);
                ImGui.TableSetupScrollFreeze(1,1);
                ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
                ImGui.TableSetColumnIndex(0); Text("Name");
                int j=0;
                foreach(var id in columns)
                {
                    ImGui.TableSetColumnIndex(++j);
                    string name="G"+(1+groups.IndexOf(id));
                    var members=entries.Where(x=>x.Group==id).ToArray();
                    ImGui.PushID(id.ToString());
                    if(Btn(name,L("Manage group","Gruppe verwalten"))||ImGui.IsItemClicked(ImGuiMouseButton.Right)) ImGui.OpenPopup("manage");
                    if(ImGui.BeginPopup("manage"))
                    {
                        try
                        {
                            Text(name+" · "+members.Length);
                            foreach(var m in members) Text(PathFor(draft.Data,m));
                            if(members.Length>1 && ImGui.MenuItem(L("Merge structures","Strukturen zusammenführen"))) FusionDialog(draft,members[0].Id);
                            if(ImGui.MenuItem(L("Delete group","Gruppe auflösen")))
                                Ask(name+L(" · Remove all memberships? Elements are kept."," · Alle Zuordnungen lösen? Elemente bleiben erhalten."),null,_=>{
                                    foreach(var m in members) tree.Join(m,null);
                                    groups.Remove(id);
                                });
                        }
                        finally { ImGui.EndPopup(); }
                    }
                    ImGui.PopID();
                }
                Guid? last=null;
                foreach(var n in entries)
                {
                    Node? parent=n switch { Step st=>tree.Owner(st),Phase ph=>draft.Data.Instances.Find(x=>x.Id==ph.Target),_=>null };
                    if(parent!=null && last!=parent.Id)
                    {
                        ImGui.TableNextRow(); ImGui.TableSetColumnIndex(0);
                        ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0,ImGui.GetColorU32(Raised));
                        var owner=PathFor(draft.Data,parent);
                        ImGui.TextColored(Violet,owner); Tip(owner); last=parent.Id;
                    }
                    ImGui.TableNextRow(); ImGui.TableSetColumnIndex(0);
                    var path=PathFor(draft.Data,n);
                    Text(n.Name+(n.Group==null?L("  ·  independent","  ·  frei"):"")); Tip(path);
                    j=0;
                    foreach(var id in columns)
                    {
                        if(!ImGui.TableSetColumnIndex(++j)) continue;
                        var name="G"+(groups.IndexOf(id)+1);
                        if(ImGui.RadioButton($"##{n.Id}{id}",n.Group==id))
                        {
                            if(n.Group==null||n.Group==id) tree.Join(n,n.Group==null?id:null);
                            else Ask(path+" · G"+(groups.IndexOf(n.Group.Value)+1)+" → "+name+"? "+L("The current membership will end.","Die bisherige Zuordnung endet."),null,_=>tree.Join(n,id,true));
                        }
                        Tip(path+" · "+name);
                    }
                }
            }
            finally { ImGui.EndTable(); }
        }
        finally { ImGui.PopID(); }
    }
    private readonly Dictionary<Type,int> matrixPages=[];
    private static string PathFor(Preset d,Node node)
    {
        var phase=node is Step s?new Structure(d).Owner(s):node as Phase;
        var owner=d.Instances.Find(i=>i.Id==phase?.Target);
        return string.Join(" › ",new[]{owner?.Name,node is Step?phase?.Name:null,node.Name}.OfType<string>());
    }
}
