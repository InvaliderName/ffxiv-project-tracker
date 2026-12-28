using Dalamud.Bindings.ImGui;
using ProjectTracker.Core;

namespace ProjectTracker;

internal sealed partial class Tracker
{
    private void TaskDialog(Structure tree,Node node,Requirement? old=null)
    {
        var name=old?.Name??"";
        var description=old?.Description??"";
        var target=old?.TaskLimit.ToString()??"1";
        bool individual=old?.Individual??false;
        ShowDialog(WindowKind.CustomTask,Word("Task"),()=>
        {
            if(old==null)ScopeChoice(ref individual);
            if(ImGui.IsWindowAppearing())ImGui.SetKeyboardFocusHere();
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##task",Word("Name"),ref name,140);
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##details",Word("Description"),ref description,1024);
            ImGui.SetNextItemWidth(Unit*9);
            ImGui.InputText(Word("Target count"),ref target,16,ImGuiInputTextFlags.CharsDecimal);
            bool valid=int.TryParse(target,out int limit) && limit>0 && !string.IsNullOrWhiteSpace(name);
            if(!valid)Warning(Word("Task validation"));
            else if(old!=null && limit<old.TaskLimit)ImGui.TextWrapped(Word("Lower target"));
            ImGui.BeginDisabled(!valid);
            bool submit=Primary(Word("Save")) || KeyPressed(ImGuiKey.Enter);
            ImGui.EndDisabled();
            if(valid && submit)
            {
                Review([tree.PlanGoal(node,old,new Requirement {Name=name.Trim(),Description=description,
                    Individual=individual,Target=new(GoalKind.CustomTask,0,limit)})],true);
                return;
            }
            Same(); if(Cancel())flow.Close();
        });
    }

    private void TaskRow(Project? p,PhaseKey key,Requirement task,bool step)
    {
        var c=Canvas.Here();
        float h=Math.Max(26,Lab.RowHeight),cy=h/2,x=step?(c.Narrow?39:62):14;
        int limit=task.TaskLimit;
        string info=task.Name+" × "+limit+"\n"+task.Description;
        ImGui.PushID(task.Id.ToString());
        ImGui.BeginDisabled(p?.Status==ProjectStatus.Archived);
        try
        {
            float input=Math.Max(35,c.Length(limit.ToString())+22);
            string suffix="/ "+limit;
            float suffixWidth=c.Length(suffix)+6;
            bool stack=p!=null && limit>1 && c.width<x+150+input+suffixWidth;
            if(stack)h+=Math.Max(26,ImGui.GetFrameHeight()/Lab.Scale);
            c.Box(0,0,c.width,h,0x131724);
            float right=c.width-6;
            if(p==null)
            {
                string text="× "+limit;
                right-=c.Length(text)+6;
                c.Label(right,cy,text,Canvas.Dim,13,c.width-right);
            }
            else
            {
                int value=p.TaskCount(key,task.Id),next=value;
                if(c.Hit("task",x,cy-8.5f,17,17,out _))next=value==limit?0:limit;
                Tip(Word("Toggle task"));
                c.Tick(x,cy,value==limit);
                x+=22;
                if(limit>1)
                {
                    float my=stack?h-cy:cy;
                    float start=right-50-input-suffixWidth;
                    if(c.Button("-",start,my-11,21,Lab.Raised,22) && value>0)next=value-1;
                    c.Move(start+24,my-ImGui.GetFrameHeight()/(2*Lab.Scale));
                    ImGui.SetNextItemWidth(input*Lab.Scale);
                    string count=value.ToString();
                    if(ImGui.InputText("##count",ref count,16,ImGuiInputTextFlags.CharsDecimal|ImGuiInputTextFlags.EnterReturnsTrue)
                        && int.TryParse(count,out var entered))next=Math.Clamp(entered,0,limit);
                    Tip(Word("Enter count"));
                    c.Label(start+input+28,my,suffix,Canvas.Dim,13,suffixWidth);
                    if(c.Button("+",right-21,my-11,21,Lab.Raised,22) && value<limit)next=value+1;
                    float track=Math.Clamp(stack?start-14:start-x-95,0,110);
                    if(track>=42)Gauge(c.At(start-track-6,my-2),track*Lab.Scale,4*Lab.Scale,(double)value/limit,Color((double)value/limit));
                    if(!stack)right=start-(track>=42?track+6:0);
                    if(track<42)Gauge(c.At(x,2*cy-3),Math.Max(1,right-x-4)*Lab.Scale,2*Lab.Scale,(double)value/limit,Color((double)value/limit));
                }
                if(next!=value && p.Status!=ProjectStatus.Archived)
                {
                    var copy=p.SnapshotCopy();
                    copy.SetTask(key,task.Id,next);
                    Keep(store.Save(copy));
                }
            }
            c.Label(x,cy,task.Name,Canvas.White,13,Math.Max(0,right-x-5));
            c.End(h);
            Tip(info);
        }
        finally { ImGui.EndDisabled(); ImGui.PopID(); }
    }
}
