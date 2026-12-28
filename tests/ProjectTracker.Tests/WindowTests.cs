using ProjectTracker.Core;

internal static class WindowTests
{
    public static void Run(string root,Action<bool,string> check)
    {
        foreach(float line in new[]{13f,17f,28f})
        {
            check(WindowPlacement.BodyHeight(-80,line,5)==5*line,"tree survives overflowing strip "+line);
            check(WindowPlacement.BodyHeight(0,line,16)==16*line,"editor below header remains scrollable "+line);
            check(WindowPlacement.BodyHeight(700,line)==700,"large pane uses available space "+line);
        }
        check(Presentation.DescriptionWidth(500,100,180,"Note")==304,"summary reserves header space");
        check(Presentation.DescriptionWidth(500,220,180,new string('X',1024))==264,"long note respects title and status");
        check(Presentation.DescriptionWidth(240,220,180,"Note")==0,"narrow header prefers controls");
        check(Presentation.DescriptionWidth(500,100,180,"  ")==0,"no placeholder for empty description");
        static string[] Lines(string s,int w)=>Presentation.DescriptionLines(s,w,t=>t.Length);
        check(Lines("Kurz",4).SequenceEqual(["Kurz"]),"exact header fit");
        check(Lines("Name und Text",8).SequenceEqual(["Name und","Text"]),"wrap at word boundary");
        check(Lines("AA BBB CCCC",4).SequenceEqual(["AA","BBB","CCCC"]),"three lines without truncation");
        check(Lines(new string('L',1024),6).SequenceEqual(["LLLLLL","LLLLLL","LLL..."]),"bound unbroken text to three lines");
        check(Lines("abc😀def",4).SequenceEqual(["abc","😀de","f"]),"keep surrogate pairs intact");
        check(Lines("abce\u0301fg",4).SequenceEqual(["abc","e\u0301fg"]),"keep combining accents intact");
        check(Lines("A\r\nB",3).SequenceEqual(["A B"]),"normalize line endings for display only");
        check(Lines("  ",10).Length==0 && Lines("note",0).Length==0,"empty or hidden description");
        check(Presentation.DescriptionLines("WW ii",5,t=>t.Sum(ch=>ch=='W'?2:1)).SequenceEqual(["WW","ii"]),"respect glyph widths");
        var def=MatrixTests.Large();
        var inventory=new InventoryOptions();
        DraftStamp Capture()=>DraftStamp.Capture("Demo",def,inventory);
        var baseline=Capture();
        check(Capture()==baseline,"opening a large editor is clean");
        check(DraftStamp.Capture("Other",def,inventory)!=baseline,"unsaved project name");
        var original=def.Description;
        def.Description+=" extra";
        check(Capture()!=baseline,"description alone needs discard confirmation");
        def.Description=original;
        check(Capture()==baseline,"restored description leaves draft clean");
        inventory.Sources.Add(Source.Company);
        check(Capture()!=baseline,"inventory source changes need confirmation");
        inventory.Sources.Remove(Source.Company);
        inventory=inventory with { Sources=inventory.Sources.Reverse().ToHashSet() };
        check(Capture()==baseline,"restored choices are clean");
        var oldName=def.Phases.Last().Steps.Last().Name;
        def.Phases.Last().Steps.Last().Name="Uncommitted";
        check(Capture()!=baseline,"deep step edit needs confirmation");
        def.Phases.Last().Steps.Last().Name=oldName;
        check(Capture()==baseline,"reverting nested change avoids prompt");
        check(Words.Get("Discard",true)=="Verwerfen" && Words.Get("Discard",false)=="Discard","localized discard");
        var one=new WindowId(WindowKind.Project,Guid.NewGuid());
        var two=new WindowId(WindowKind.Project,Guid.NewGuid());
        var ids=Enum.GetValues<WindowKind>().Select(k=>new WindowId(k,one.Project).Key).ToArray();
        check(ids.Distinct().Count()==ids.Length,"unique window keys across roles");
        check(one.Key=="PT"+one.Project.ToString("N") && one.Key!=two.Key && new WindowId(WindowKind.Navigation).Key=="PTnav","legacy popout and navigation keys");
        var editor=new WindowId(WindowKind.ProjectEditor);
        var preset=new WindowId(WindowKind.PresetEditor);
        var picker=new WindowId(WindowKind.Materials);
        check(!editor.Size.Compact && !picker.Size.Compact && new WindowId(WindowKind.EditMaterial).Size.Compact && new WindowId(WindowKind.NewInstance).Size.Compact,"compact dialogs vs workspaces");
        foreach(var owner in new[]{editor,preset,one})
        {
            var route=new WindowFlow();
            route.Open(WindowKind.Merge,"Merge",()=>{},owner);
            var merge=route.Current!;
            check(route.Take(merge.Id)&&!route.Take(owner),"initial child focus "+owner.Kind);
            route.ObserveOwner(two,true);
            route.ObserveOwner(owner,false);
            check(!route.Take(merge.Id),"game or unrelated window retains focus "+owner.Kind);
            route.ObserveOwner(owner,true);
            check(route.Take(merge.Id),"blocked owner redirects to dialog "+owner.Kind);
            route.ObserveOwner(owner,true);
            check(!route.Take(merge.Id),"no continuous focus forcing "+owner.Kind);
            route.ObserveOwner(owner,false);
            route.ObserveOwner(owner,true);
            check(route.Take(merge.Id),"later owner click reactivates dialog "+owner.Kind);
            route.Open(WindowKind.ReviewRequirements,"Review",()=>{},merge.Id);
            var review=route.Current!;
            route.ObserveOwner(owner,true);
            check(route.Take(review.Id)&&!route.Take(merge.Id),"deepest child wins "+owner.Kind);
            route.Cancel(review);
            route.Cancel(review);
            check(route.Current==merge && route.Take(merge.Id),"single Escape returns to parent dialog "+owner.Kind);
            route.Cancel(merge);
            route.ObserveOwner(owner,true);
            check(route.Current==null && route.Take(owner)&&!route.Take(owner),"return once and stop interception "+owner.Kind);
        }
        var nested=new WindowFlow();
        int applied=0;
        nested.Open(picker.Kind,"Picker",()=>applied++,editor);
        var parent=nested.Current!;
        nested.Open(WindowKind.EditMaterial,"HQ",()=>applied++,picker);
        var child=nested.Current!;
        nested.Cancel(child);
        nested.Cancel(child);
        check(nested.Current==parent && nested.Take(picker) && applied==0,"double close event preserves parent and cancels without apply");
        nested.Cancel(parent);
        check(nested.Current==null && nested.Take(editor) && applied==0,"cancel restores editor only");
        nested.Open(picker.Kind,"Picker",parent.Body,editor);
        nested.Cancel(parent);
        check(nested.Current!=null,"stale close cannot cancel reopened dialog with same identity");
        var flow=new WindowFlow();
        flow.Focus(one);flow.Focus(two);
        check(!flow.Take(one)&&flow.Take(two)&&!flow.Take(two),"last focus request consumed once");
        flow.Open(picker.Kind,"Material",()=>{},editor);
        var first=flow.Current;
        flow.Open(picker.Kind,"Materials",()=>throw new Exception(),editor);
        check(ReferenceEquals(flow.Current,first)&&flow.Take(picker),"reopen retains dialog and refocuses");
        flow.Open(WindowKind.ReviewRequirements,"Review",()=>{},picker);
        flow.Focus(one);
        check(flow.Take(new(WindowKind.ReviewRequirements))&&!flow.Take(one),"top dialog takes priority");
        flow.Close();
        check(ReferenceEquals(first,flow.Current)&&flow.Take(picker),"cancel restores exact parent draft");
        flow.Close();
        check(flow.Current==null&&flow.Take(editor)&&!flow.Take(editor),"return to owner once");
        flow.Open(picker.Kind,"Materials",()=>{},editor);
        flow.Open(WindowKind.ReviewRequirements,"Review",()=>{},picker);
        flow.Close(true);
        check(flow.Current==null&&flow.Take(editor),"accept closes picker chain");
        Bounds main=new(0,0,1280,720),second=new(-1920,0,1920,1080),valid=new(-1550,70,900,520);
        check(WindowPlacement.Screen(valid,[main,second])==second && WindowPlacement.Fit(valid,editor.Size,1,second)==valid,"negative monitor coordinates preserved");
        check(WindowPlacement.Fit(valid,editor.Size,1,main).X==0,"removed monitor");
        check(WindowPlacement.Fit(new(5,5,1,1),editor.Size,2,main)==new Bounds(5,5,1080,680),"scaled minimum");
        check(WindowPlacement.Fit(null,editor.Size,2,new(0,0,400,240))==new Bounds(0,0,400,240),"small display limits");
        check(!WindowPlacement.Valid(new(float.NaN,2,4,5))&&!WindowPlacement.Valid(new(1,2,-1,10)),"invalid bounds ignored");
        var l=new Layout();
        l.Geometry[one.Key]=valid;l.Geometry["PTnav"]=new(3,5,300,600);
        l.Windows.Add(one.Project);l.Expanded[one.Project]=new(){{two.Project,true}};
        l.Save(root,42);
        var restored=Layout.Load(root,42);
        restored.Geometry[two.Key]=main;restored.Geometry[editor.Key]=valid;restored.Geometry[preset.Key]=second;
        restored.Save(root,42);
        var next=Layout.Load(root,42);
        check(next.Geometry[one.Key]==valid&&next.Geometry[two.Key]==main&&next.Geometry["PTnav"].Width==300,"preserve existing geometry when adding keys");
        check(next.Geometry[editor.Key]!=next.Geometry[preset.Key] && next.Windows.Single()==one.Project && next.Expanded[one.Project][two.Project],"independent editors and preserved UI state");
        check(File.Exists(Path.Combine(root,"layout-42.json.bak")),"verified layout write retains backup");
    }
}
