using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    // Empty groups exist only for the lifetime of the draft dialog.
    private void Matrix<T>(Draft draft, MatrixModel model, MatrixRow[] rows,string title,float height, bool[] expanded,int index) where T:Node
    {
        var tree=new Structure(draft.Data);
        var groups=model.Groups;
        ImGui.PushID(typeof(T).Name);
        try
        {
            expanded[index]=ImGui.CollapsingHeader($"{title}  ·  {rows.Length}###section",ImGuiTreeNodeFlags.DefaultOpen);
            if(!expanded[index]) return;
            bool created=Primary(Word("+ Group"));
            if(created) model.Add();
            Same(); ImGui.TextColored(Gray,$"{rows.Count(x=>x.Element.Group==null)} "+Word("independent"));
            if(rows.Length==0 || height<=0)return;
            int page=matrixPages.GetValueOrDefault(typeof(T));
            const int batch=48;
            if(created)page=(groups.Count-1)/batch;
            page=Math.Clamp(page,0,(Math.Max(1,groups.Count)-1)/batch);
            if(groups.Count>batch)
            {
                Same(); if(Btn("<") && page>0) page--;
                Same(); Text($"{page+1}/{(groups.Count+batch-1)/batch}");
                Same(); if(Btn(">") && (page+1)*batch<groups.Count) page++;
                matrixPages[typeof(T)]=page;
            }
            var columns=groups.Skip(page*batch).Take(batch).ToArray();
            float col=MatrixModel.ColumnWidth(Unit);
            float w=ImGui.GetContentRegionAvail().X;
            float label=MatrixModel.NameWidth(w,Unit);
            var flags=ImGuiTableFlags.RowBg|ImGuiTableFlags.ScrollX|ImGuiTableFlags.ScrollY|
                      ImGuiTableFlags.SizingFixedFit|ImGuiTableFlags.BordersInnerV|ImGuiTableFlags.NoSavedSettings|ImGuiTableFlags.NoKeepColumnsVisible;
            if(!ImGui.BeginTable("members"+columns.Length,columns.Length+1,flags,new System.Numerics.Vector2(0,height),label+col*columns.Length+2*ImGui.GetStyle().CellPadding.X*(columns.Length+1)))return;
            try
            {
                ImGui.TableSetupColumn("Name",ImGuiTableColumnFlags.WidthFixed,label);
                foreach(var id in columns) ImGui.TableSetupColumn(model.Label(id),ImGuiTableColumnFlags.WidthFixed,col);
                ImGui.TableSetupScrollFreeze(1,1);
                ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
                ImGui.TableSetColumnIndex(0); Text("Name");
                int j=0;
                foreach(var id in columns)
                {
                    ImGui.TableSetColumnIndex(++j);
                    string name=model.Label(id);
                    ImGui.SetCursorPosX(ImGui.GetCursorPosX()+Math.Max(0,(col-ButtonWidth(name))/2));
                    ImGui.PushID(id.ToString());
                    try
                    {
                        if(Btn(name,Word("Manage group"))||ImGui.IsItemClicked(ImGuiMouseButton.Right)) ImGui.OpenPopup("manage");
                        if(created && id==groups[^1]) ImGui.SetScrollHereX(1);
                        if(ImGui.BeginPopup("manage"))
                        {
                            try
                            {
                                var members=rows.Where(x=>x.Element.Group==id).ToArray();
                                Text(name+" · "+members.Length);
                                foreach(var m in members) ImGui.TextWrapped(m.Path);
                                if(members.Length>1 && ImGui.MenuItem(Word("Merge structures"))) FusionDialog(draft,members[0].Element.Id,name);
                                if(ImGui.MenuItem(Word("Delete group")))
                                    Ask(name+Word(" · Remove all memberships? Elements are kept."),null,_=>{
                                        model.Delete(tree,rows,id);
                                    });
                            }
                            finally { ImGui.EndPopup(); }
                        }
                    }
                    finally { ImGui.PopID(); }
                }
                foreach(var row in rows)
                {
                    var n=row.Element;
                    bool sub=row.Parent.Length!=0;
                    float line=sub?Unit*2.15f:ImGui.GetFrameHeight();
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    if(!ImGui.IsRectVisible(new System.Numerics.Vector2(label,line)))
                    {
                        ImGui.Dummy(new(label,line));
                        continue;
                    }
                    var path=row.Path;
                    {
                        var at=ImGui.GetCursorScreenPos();
                        var membership=n.Group is Guid assigned?model.Label(assigned):"–";
                        float badge=LabelWidth(membership);
                        Caption(at,label-badge-Gap,sub?Unit:line,n.Name,System.Numerics.Vector4.One);
                        Caption(at+new System.Numerics.Vector2(label-badge,0),badge+1,sub?Unit:line,membership,n.Group.HasValue?Violet:Gray);
                        if(sub) Caption(at+new System.Numerics.Vector2(0,Unit*1.14f),label,Unit,row.Parent,Gray);
                        ImGui.Dummy(new(label,line));
                        Tip(path+" · "+(n.Group is Guid key?model.Label(key):Word("independent")));
                    }
                    j=0;
                    foreach(var id in columns)
                    {
                        if(!ImGui.TableSetColumnIndex(++j)) continue;
                        var name=model.Label(id);
                        ImGui.SetCursorPosX(ImGui.GetCursorPosX()+(col-ImGui.GetFrameHeight())/2);
                        ImGui.SetCursorPosY(ImGui.GetCursorPosY()+(line-ImGui.GetFrameHeight())/2);
                        if(ImGui.RadioButton($"##{n.Id}{id}",n.Group==id))
                        {
                            if(n.Group==null||n.Group==id) tree.Join(n,n.Group==null?id:null);
                            else Ask(path+" · "+model.Label(n.Group.Value)+" → "+name+"? "+Word("The current membership will end."),null,_=>tree.Join(n,id,true));
                        }
                        Tip(path+" · "+name);
                    }
                }
            }
            finally { ImGui.EndTable(); }
        }
        finally { ImGui.PopID(); }
    }
    private static float MatrixHeight(MatrixRow[] rows,int columns,float width)
    {
        if(rows.Length==0) return 0;
        var style=ImGui.GetStyle();
        float row=rows[0].Parent.Length==0?ImGui.GetFrameHeight():Unit*2.15f;
        float content=MatrixModel.NameWidth(width,Unit)+Math.Min(48,columns)*(MatrixModel.ColumnWidth(Unit)+2*style.CellPadding.X);
        return (row+2*style.CellPadding.Y)*rows.Length+ImGui.GetFrameHeight()+2*style.CellPadding.Y+
            (content+2*style.CellPadding.X>width?style.ScrollbarSize:0)+2;
    }
    private readonly Dictionary<Guid,int> groupOrder=[];
    private readonly Dictionary<Type,int> matrixPages=[];
    private static string PathFor(Preset d,Node node)
    {
        var phase=node is Step s?new Structure(d).Owner(s):node as Phase;
        var owner=d.Instances.Find(i=>i.Id==phase?.Target);
        return string.Join(" › ",new[]{owner?.Name,node is Step?phase?.Name:null,node.Name}.OfType<string>());
    }
}
