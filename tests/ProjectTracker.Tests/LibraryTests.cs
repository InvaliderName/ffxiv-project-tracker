using System.Text.Json;
using ProjectTracker.Core;

internal static class LibraryTests
{
    public static void Run(string root,Action<bool,string> check)
    {
        CheckWorkspace(Path.Combine(root,"workspace"),check);
        var path=Path.Combine(root,"library");
        Directory.CreateDirectory(path);
        var a=Guid.NewGuid();var b=Guid.NewGuid();var c=Guid.NewGuid();
        var first=new Folder(Guid.NewGuid(),"A");var second=new Folder(Guid.NewGuid(),"A");
        var geometry=new Bounds(30,40,300,600);
        var legacy=new {
            Geometry=new Dictionary<string,Bounds>{{"PTnav",geometry}},
            Folders=new[]{first,second},InFolder=new Dictionary<Guid,Guid>{{a,first.Id}},
            Windows=new[]{b},Expanded=new Dictionary<Guid,Dictionary<Guid,bool>>{{b,new(){{c,true}}}}
        };
        var body=JsonSerializer.SerializeToUtf8Bytes(legacy);
        var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(body));
        File.WriteAllBytes(Path.Combine(path,"layout-123.json"),JsonSerializer.SerializeToUtf8Bytes(new {Schema=2,Hash=hash,Data=legacy}));
        var map=Layout.Load(path,123);
        check(map.EntryOrder.Count==0 && map.Collapsed.Count==0 && map.InFolder[a]==first.Id,"old library layout loads without migration");
        var names=new Dictionary<Guid,string>{{b,"Z"},{a,"A"},{c,"L"}};
        Guid[] Order()=>map.Ordered(names.Keys,id=>names[id]);
        check(Order().SequenceEqual([a,c,b]),"old alphabetical ordering");
        check(map.Geometry[new WindowId(WindowKind.Library).Key]==geometry,"stored window geometry reused");
        check(map.Restore([a,b],true).SequenceEqual([b])&&!map.Restore([a,b],false).Any(),"restore only requested pop-outs");
        map.Collapsed.Add(second.Id);
        check(map.Place(a,second.Id)&&map.InFolder[a]==second.Id&&!map.Collapsed.Contains(second.Id),"move into closed folder expands target");
        check(!map.Place(a,Guid.NewGuid())&&map.InFolder[a]==second.Id,"reject missing target");
        check(!map.ReorderFolder(first.Id,b,false)&&!map.ReorderFolder(first.Id,first.Id,true),"no folder nesting or self drop");
        check(map.ReorderFolder(first.Id,second.Id,true)&&map.Folders[0]==second,"folder order uses identity");
        check(map.Reorder(b,a,false,Order())&&map.InFolder[b]==second.Id&&Order().SequenceEqual([b,a,c]),"drop before sibling");
        check(map.Reorder(b,c,true,Order())&&!map.InFolder.ContainsKey(b)&&Order().SequenceEqual([a,c,b]),"drop after unfiled entry");
        check(!map.Reorder(b,b,true,Order())&&!map.Reorder(b,first.Id,false,Order()),"reject invalid item targets");
        check(map.Place(a,Guid.Empty)&&!map.InFolder.ContainsKey(a),"unfile entry");
        map.Place(c,first.Id);
        map.Collapsed.Add(first.Id);
        map.Save(path,123);
        var restored=Layout.Load(path,123);
        check(restored.EntryOrder.SequenceEqual(Order())&&restored.Collapsed.Contains(first.Id)&&restored.InFolder[c]==first.Id,"layout reload");
        check(restored.Expanded[b][c]&&restored.Windows.Single()==b && restored.Geometry["PTnav"]==geometry,"unrelated layout state intact");
        check(File.Exists(Path.Combine(path,"layout-123.json.bak")),"prior layout retained");
        check(!Layout.Load(path,0).Folders.Any()&&!Layout.Load(path,124).InFolder.Any(),"catalog and characters isolated");
        restored.Remove(first);
        check(!restored.InFolder.ContainsKey(c)&&restored.EntryOrder.Contains(c)&&!restored.Collapsed.Contains(first.Id),"folder deletion retains entry");
        restored.Forget(c);
        check(!restored.EntryOrder.Contains(c)&&restored.EntryOrder.Count==2,"entry deletion prunes only its own key");
        var opts=new JsonSerializerOptions{IncludeFields=true};
        var settings=JsonSerializer.Deserialize<AppearanceSettings>("""{"Separate":true,"Always":true,"Restore":true,"Remember":true,"InstanceWidth":17}""",opts)!;
        check(!settings.KeepLibraryOpen&&settings.Always&&settings.Restore&&settings.Remember&&settings.InstanceWidth==17,"old settings and new default");
        settings.KeepLibraryOpen=true;
        var json=JsonSerializer.Serialize(settings,opts);
        check(!json.Contains("Separate")&&JsonSerializer.Deserialize<AppearanceSettings>(json,opts)!.KeepLibraryOpen,"keep library open round trip");
        check(EditWorkspace.ProjectTarget(a,false,false,false).Kind==WindowKind.Main,"main by default");
        check(EditWorkspace.ProjectTarget(a,true,false,false)==new WindowId(WindowKind.Project,a),"reuse detached");
        check(EditWorkspace.ProjectTarget(a,false,true,false)==EditWorkspace.ProjectTarget(a,false,false,true),"manual and automatic pop-outs share ID");
        check(EditWorkspace.SameDraft(true,a,null,a)&&EditWorkspace.SameDraft(false,b,b,null),"reactivate same draft");
        check(!EditWorkspace.SameDraft(false,a,null,a)&&!EditWorkspace.SameDraft(true,a,b,null),"guard different selection");
        check(new[]{"Library","Keep Library Open","Open Library","Unfiled","Copy as custom preset"}.All(k=>Words.Get(k,true)!=Words.Get(k,false)),"localized library actions");
    }

    private static void CheckWorkspace(string root,Action<bool,string> check)
    {
        var presetStore=new PresetStore(root);
        var projects=new ProjectStore(root,55);
        var definition=Structure.Empty("Library sample");
        var instance=definition.Instances.Single();
        definition.Phases.Add(new Phase{Name="Scope",Target=instance.Id,Steps=[new(){Name="Check"}]});
        var preset=presetStore.Save(definition).Saved!;
        var project=projects.Start(preset,"Working copy",preset);
        var draft=project.Draft();
        var initial=DraftStamp.Capture(project.Name,draft,project.Inventory);
        draft.Description="local";
        check(EditWorkspace.NeedsDecision(initial,DraftStamp.Capture(project.Name,draft,project.Inventory)) &&
            projects.Load(project.Id).Definition.Description!="local","changes isolated before library switch");

        var flow=new WindowFlow();
        var owner=EditWorkspace.Owner(project.Id,true);
        var library=new WindowId(WindowKind.Library);
        flow.Focus(library);
        check(flow.Take(library)&&flow.Current==null,"library focus is not a close decision");
        flow.Open(WindowKind.UnsavedDraft,"decision",()=>{},owner);
        flow.Cancel(flow.Current!);
        check(flow.Take(owner)&&draft.Description=="local","dismiss prompt returns to detached draft");
        int navigations=0;
        var request=new DraftExit(()=>navigations++);
        draft.Phases[0].Name="";
        check(Validation.Errors(draft).Count>0 && navigations==0,"invalid draft has no automatic continuation");
        draft.Phases[0].Name="Revised";
        var preview=projects.PreviewEdit(project,draft);
        check(preview.Changes.Count>0 && projects.Load(project.Id).Definition.Phases[0].Name=="Scope","preview does not mutate prior state");
        var saved=projects.Edit(project,draft,project.Name);
        request.Complete()?.Invoke();
        check(navigations==1 && saved.Definition.Description=="local","release switch after store commit");
        var extra=saved.Draft();
        extra.Description="discard";
        var reload=new ProjectStore(root,55).Load(project.Id);
        check(reload.Definition.Description=="local" && reload.Definition.Phases.Single().Name=="Revised","discard leaves saved state intact");
        check(presetStore.Load(preset.Id).Phases.Single().Name=="Scope" && reload.Basis?.Id==preset.Id,"linked source unaffected");
    }
}
