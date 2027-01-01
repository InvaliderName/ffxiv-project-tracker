using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using ProjectTracker.Core;

internal static class ExchangeTests
{
    // Build intentionally invalid but correctly checksummed inputs independently of the exporter.
    static string Pack(string json)
    {
        using var buffer=new MemoryStream();
        using(var compressor=new BrotliStream(buffer,CompressionLevel.Fastest,true))
            compressor.Write(Encoding.UTF8.GetBytes(json));
        var payload=buffer.ToArray();
        return PresetExchange.Prefix+Convert.ToBase64String([..SHA256.HashData(payload),..payload]);
    }

    static string Unpack(string text)
    {
        var packed=Convert.FromBase64String(text[PresetExchange.Prefix.Length..]);
        using var stream=new BrotliStream(new MemoryStream(packed[32..]),CompressionMode.Decompress);
        using var reader=new StreamReader(stream);
        return reader.ReadToEnd();
    }

    static Preset Large()
    {
        var d=Structure.Empty("Übertragung 日本語") with {Description="Zeile 1\nZeile 2", Automatic=true};
        var tree=new Structure(d);
        var first=d.Instances[0];
        var group=Guid.NewGuid();
        var role=new Role{Name="Job"};
        d.Roles.Add(role);
        for(int i=1;i<10;i++)d.Instances.Add(new(){Name="Unit "+i,Description="Note"});
        foreach(var instance in d.Instances)tree.Join(instance,group);
        for(int i=0;i<8;i++)
        {
            var a=(Phase)tree.Add(first,"Phase "+i);
            for(int j=0;j<7;j++)tree.Add(a,"Step "+j);
            tree.GoalChange(a,null,new(){Name="Mount",Target=new(GoalKind.Mount,1)});
            tree.GoalChange(a.Steps[0],null,new(){Name="Level",Target=new(GoalKind.JobLevel,2,70,role.Id)});
            tree.GoalChange(a.Steps[1],null,new(){Name="Runs",Description="Repeat",Target=new(GoalKind.CustomTask,0,7)});
        }
        foreach(var p in d.Phases)
        {
            p.Automatic=true;
            p.Steps[2].Manual=true;
            p.Steps[1].Automatic=true;
            p.Materials.Add(new(42,120,Quality.HqOnly,"Shop","Note"));
            p.Steps[0].Materials.Add(new(42,100,Quality.HqOnly));
            p.Materials.Add(new(42,5,Quality.NqOnly));
            var item=new Material((uint)(50+d.Instances.FindIndex(x=>x.Id==p.Target)),2){Individual=true};
            p.Materials.Add(item);
            p.Steps[1].Materials.Add(item);
            tree.GoalChange(p,null,new(){Name="Local",Individual=true,Target=new(GoalKind.CustomTask,0,1)});
        }
        return d;
    }

    static IEnumerable<Guid> Ids(Preset d)
    {
        foreach(var n in new Structure(d).Nodes.Append(d).Concat(d.Roles).Concat(d.Phases.SelectMany(p=>p.Goals)))
        {
            yield return n.Id;
            if(n.Group is Guid g)yield return g;
            if(n.Link is Guid l)yield return l;
        }
    }

    public static void Run(string root,Action<bool,string> check)
    {
        var store=new PresetStore(root);
        var simple=Structure.Empty("Example");
        var one=store.Import(PresetExchange.Export(simple));
        check(one.Id!=simple.Id && one.Name==simple.Name && one.Version==1,"simple custom import");
        var legacy=new Preset{Name="Legacy",Phases=[new(){Name="Once",Once=true}]};
        check(store.Import(PresetExchange.Export(legacy)).Phases.Single().Once,"schema one retained");
        var source=store.Save(Large()).Saved!;
        source=store.Save(source).Saved!;
        var text=PresetExchange.Export(source);
        var json=Unpack(text);
        check(text.StartsWith("ProjectTrackerPreset:1:") && text.Length<json.Length,"compact versioned text");
        check(!Ids(source).Any(id=>json.Contains(id.ToString())),"no local identities");
        check(new[]{"Created","Modified","Version","Bindings","Owner","Character","Inventory","Counts","Done","Tasks","Folders","Cache","Settings","Windows","Basis","Project"}.All(k=>!json.Contains("\""+k+"\":")),"wire excludes local metadata");
        var imported=store.Import(" \n"+text+"\r\n");
        var another=store.Import(text);
        check(imported.Name==source.Name+" (2)" && another.Name==source.Name+" (3)","unique collision suffixes");
        check(!Ids(source).Intersect(Ids(imported)).Any() && !Ids(imported).Intersect(Ids(another)).Any(),"fresh node and group identities");
        check(imported.Version==1 && store.Load(source.Id).Version==2,"local version one");
        check(Structure.Equivalent(source,imported) && imported.Description==source.Description,"large round trip equivalent");
        check(imported.Phases.Count==80 && imported.Phases.Sum(p=>p.Steps.Count)==560,"complete structure");
        check(imported.Phases.All(p=>p.Steps[2].Manual && p.Automatic && p.Steps[1].Automatic && p.Goals[2].TaskLimit==7 && p.Goals[3].Individual),"manual automatic and custom");
        check(imported.Phases.All(p=>p.Goals[1].Target.Role==imported.Roles.Single().Id && p.Goals[1].Step==p.Steps[0].Id),"role and step references");
        check(imported.Phases.All(p=>p.Materials[2].Individual && p.Steps[1].Materials.Single().Individual &&
            PhaseDistribution.Calculate(p).Items.Single(i=>i.Key.Quality==Quality.HqOnly).Unassigned==20),"individual material and distribution");
        check(imported.Phases.Select(p=>p.Goals[2].Link).Distinct().Count()==8,"shared requirement links");
        var loaded=new PresetStore(root).Load(imported.Id);
        check(Structure.Equivalent(source,loaded) && Ids(imported).SequenceEqual(Ids(loaded)),"persistent import");
        var projects=new ProjectStore(root,55);
        var project=projects.Create(imported.Id,"Independent");
        check(project.Done.Count==0 && project.Counts==null && project.Bindings.Count==0,"new project without personal state");
        var tree=new Structure(loaded);
        tree.EditText(loaded.Phases.First(),"Changed");
        var saved=store.Save(loaded with {Name="Changed"}).Saved!;
        check(saved.Phases.Count(p=>p.Name=="Changed")==10 && store.Load(source.Id).Phases.All(p=>p.Name!="Changed"),"independent working groups");
        check(Structure.Equivalent(saved,store.Import(PresetExchange.Export(saved))),"re-export");
        check(store.Save(saved.Duplicate("Duplicate")).Saved!=null,"duplicate imported");
        store.Delete(another.Id,1);
        check(!store.Ids.Contains(another.Id) && projects.Load(project.Id).Definition.Id==imported.Id,"delete independent");
        var files=Directory.GetFiles(root,"*",SearchOption.AllDirectories).ToDictionary(x=>x,File.ReadAllBytes);
        void Reject(string value,string label,PresetStore? destination=null,Func<GoalTarget,bool>? known=null)
        {
            try{(destination??store).Import(value,known);}
            catch(InvalidDataException){check(true,label);return;}
            throw new Exception("Accepted "+label);
        }
        Reject("","empty");
        Reject("{}","wrong marker");
        Reject(text.Replace(":1:",":2:"),"unsupported version");
        Reject(text[..^8],"truncated");
        Reject(text[..^5]+"!AAAA","invalid base64");
        Reject(text[..^12]+(text[^12]=='Z'?'Y':'Z')+text[^11..],"checksum");
        Reject(new string('x',PresetExchange.MaxText+1),"text limit");
        Reject(Pack(new string(' ',PresetExchange.MaxJson+1)),"decompression limit");
        Reject(Pack("{"),"malformed JSON");
        Reject(Pack("{}"),"incomplete JSON");
        Reject(Pack("{\"Schema\":2,"+json[1..]),"duplicate property");
        Reject(Pack("{\"Character\":123,"+json[1..]),"unexpected property");
        var small=Structure.Empty("Malformed");
        var phase=(Phase)new Structure(small).Add(small.Instances[0],"Phase");
        phase.Materials.Add(new(42,12));
        phase.Steps.Add(new(){Name="Step",Materials=[new(42,8)]});
        phase.Goals.Add(new(){Name="Task",Target=new(GoalKind.CustomTask,0,3)});
        var valid=PresetExchange.Export(small);
        void Invalid(Action<JsonNode> edit,string label)
        {
            var node=JsonNode.Parse(Unpack(valid))!;
            edit(node);
            Reject(Pack(node.ToJsonString()),label);
        }
        JsonNode PhaseOf(JsonNode n)=>n["Phases"]![0]!;
        Invalid(n=>n["Instances"]![0]=null,"null instance");
        Invalid(n=>n["Instances"]=null,"null collection");
        Invalid(n=>PhaseOf(n)["Target"]=Guid.NewGuid(),"bad phase reference");
        Invalid(n=>PhaseOf(n)["Id"]=n["Id"]!.GetValue<string>(),"duplicate identity");
        Invalid(n=>PhaseOf(n)["Group"]=Guid.Empty,"empty group");
        Invalid(n=>{var g=Guid.NewGuid();PhaseOf(n)["Group"]=g;n["Instances"]![0]!["Group"]=g;},"mixed group");
        Invalid(n=>PhaseOf(n)["Materials"]![0]!["Quantity"]=0,"zero material");
        Invalid(n=>PhaseOf(n)["Materials"]![0]!["Quality"]=99,"unknown quality");
        Invalid(n=>PhaseOf(n)["Steps"]![0]!["Materials"]![0]!["Quantity"]=13,"overallocation");
        Invalid(n=>PhaseOf(n)["Goals"]![0]!["Target"]!["Kind"]=99,"unknown requirement");
        Invalid(n=>PhaseOf(n)["Goals"]![0]!["Target"]!["Minimum"]=0,"invalid task limit");
        Invalid(n=>PhaseOf(n)["Goals"]![0]!["Step"]=Guid.NewGuid(),"dangling step");
        Invalid(n=>PhaseOf(n)["Goals"]![0]!["Target"]=null,"null goal");
        Reject(valid,"unknown item",new PresetStore(root,_=>false));
        Reject(text,"unknown catalog entry",known:_=>false);
        check(files.Count==Directory.GetFiles(root,"*",SearchOption.AllDirectories).Length &&
            files.All(pair=>File.ReadAllBytes(pair.Key).SequenceEqual(pair.Value)),"rejected imports leave files unchanged");
    }
}
