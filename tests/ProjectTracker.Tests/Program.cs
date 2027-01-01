using ProjectTracker.Core;

var root = Directory.CreateTempSubdirectory("TrackerTests-");
var checks = 0;
void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    Console.WriteLine("OK " + name);
    checks++;
}
void Reject(Action action, string test)
{
    try { action(); }
    catch (InvalidDataException) { Check(true, test); return; }
    throw new Exception("Accepted invalid input: " + test);
}
static ulong[] Row(ulong owner, ulong slot, ulong amount, ulong category = 1, ulong flags = 0)
{
    var a = new ulong[25];
    a[2] = amount == 0 ? 0UL : 42;
    a[3] = amount;
    a[6] = flags;
    a[20] = category * 10;
    a[21] = category;
    a[22] = slot;
    a[23] = owner;
    return a;
}
static Snapshot Read(params ulong[][] rows) => Decoder.Read(1, [1], _ => rows, null);

try
{
    var cache = new Cache(root.FullName);
    var session = new InventorySession(cache);
    session.Switch(1);
    Check(session.Data == null && session.Status == "—", "cold start");
    var main = Row(1, 0, 7);
    var padding = Row(0, 0, 0, 3);
    var padded = Read(main, padding, Row(0, 0, 0));
    Check(padded.Places.Length == 1 && padded.Rows.Single().Nq == 7, "ignore unowned padding without inventing sources");
    Reject(() => Read(padding), "padding alone cannot establish stock");
    Reject(() => Read(main, Row(0, 1, 3)), "unowned occupied slot");
    Reject(() => Read(main, Row(2, 1, 0)), "foreign empty slot");
    var malformed = Row(0, 1, 0);
    malformed[3] = 1;
    Reject(() => Read(main, malformed), "unowned amount without item");
    var data = Decoder.Read(1, [1, 2, 2, 3], id => id switch
    {
        1 => [main, main.ToArray(), Row(1, 1, 2, 1, 1), Row(1, 0, 1, 2), Row(1, 0, 1, 3)],
        2 => [Row(2, 0, 3, 4), Row(2, 0, 80, 9)],
        _ => [Row(3, 0, 4, 8)]
    }, null);
    Check(data.Places.Length == 5, "distinct sources and owners");
    Check(data.Rows.Sum(r => r.Nq) == 16 && data.Rows.Sum(r => r.Hq) == 2, "HQ/NQ, duplicate slot, market excluded");
    Check(data.Breakdown(99).All(r => r.Nq + r.Hq == 0), "absent item on known sources");
    Check(Read(main, Row(1, 1, 7)).Rows.Single().Nq == 14, "identical stacks in different slots");
    Check(Read(Row(1, 0, uint.MaxValue), Row(1, 1, 2)).Rows.Single().Nq > uint.MaxValue, "64-bit sum");
    Reject(() => Read(), "empty IPC");
    Reject(() => Read(Row(1, 0, 0)), "empty snapshot");
    Reject(() => Read(new ulong[24]), "short IPC");
    Reject(() => Read(Row(2, 0, 1)), "owner mismatch");
    Reject(() => Read(main, Row(1, 0, 9)), "slot conflict");
    Reject(() => Read(Row(1, 0, 1, 77)), "category mismatch");
    Reject(() => Read(Row(1, 0, 1UL << 32)), "invalid quantity");
    var crystal = Row(1, 0, 1, 13);
    crystal[3] = 0;
    Check(Read(main, crystal).Rows.Length == 1, "empty crystal counter");
    Reject(() => Read(main, Row(1, 1, 3, 4)), "retainer assigned to player");
    Reject(() => Decoder.Read(1, [1,2], id => id == 1 ? [main] : [], null), "empty secondary owner");
    session.Refresh(_ => data);
    Check(session.Status == "Current", "connected");
    session.Disconnect();
    Check(session.Status == "Cached", "disconnect");
    session = new InventorySession(new Cache(root.FullName));
    session.Switch(1);
    Check(session.Status == "Cached" && data.Rows.SequenceEqual(session.Data!.Rows), "restart and reload");
    Reject(() => session.Refresh(last => Decoder.Read(1, [1], _ => [main], last)), "missing source");
    Reject(() => session.Refresh(last => Decoder.Read(1, [1,2,3], id => id switch {
        1 => [main, Row(1, 0, 1, 2), padding],
        2 => [Row(2, 0, 3, 4)], _ => [Row(3, 0, 4, 8)] }, last)), "padding cannot replace known source");
    Reject(() => session.Refresh(_ => Read()), "failed refresh");
    Check(session.Status == "Cached" && cache.Load(1)!.Success == data.Success, "cache unchanged");
    session.Switch(2);
    Check(session.Data == null, "character isolated");
    Reject(() => session.Refresh(_ => data), "cross-character write");
    session.Switch(1);
    session.Refresh(last => Decoder.Read(1, [1,2,3], id => id switch {
        1 => [Row(1, 0, 0), Row(1, 0, 1, 2), Row(1, 0, 1, 3)],
        2 => [Row(2, 0, 10, 4), Row(2, 1, 2, 4, 1)],
        _ => [Row(3, 0, 4, 8)] }, last));
    Check(session.Current && cache.Load(1)!.Rows.Sum(r => r.Nq + r.Hq) == 18, "reconnect and move stacks");
    Check(root.GetFiles("*.bak").Length == 1, "backup retained");
    Reject(() => cache.Save(1, data with { Schema = 2 }), "unknown schema");
    Reject(() => Decoder.Read(1, null!, _ => [main], null), "missing owner list");
    Reject(() => Decoder.Read(1, [1], _ => null!, null), "missing inventory");
    Reject(() => cache.Save(1, data with { Rows = null! }), "missing rows");
    Reject(() => cache.Save(1, data with { Places = null! }), "missing places");
    Reject(() => cache.Save(1, data with { Rows = [null!] }), "missing row");
    var file = Path.Combine(root.FullName, "inventory-1.json");
    File.WriteAllText(file, "{");
    session.Switch(1);
    Check(session.Status == "Cached" && session.Data!.Success == data.Success, "restore valid backup");
    Check(cache.Load(1)!.Success == data.Success, "recovered cache persists");
    File.Delete(file);
    Check(cache.Load(1)!.Success == data.Success, "recover missing primary");
    session.Switch(0);
    Check(session.Data == null, "logout clears view");
    CoverageTests.Run(Path.Combine(root.FullName,"coverage"),Check);
    ExchangeTests.Run(Path.Combine(root.FullName,"exchange"),Check);
    FunctionTests.Run(Path.Combine(root.FullName,"functions"),Check);
    ProjectTests.Run(root.FullName, Check);
    GoalTests.Run(Path.Combine(root.FullName, "goals"), Check);
    WindowTests.Run(Path.Combine(root.FullName,"windows"),Check);
    MatrixTests.Run(Check);
    SyncTests.Run(Path.Combine(root.FullName,"sync"), Check);
    StructureTests.Run(Path.Combine(root.FullName, "v3"), Check);
    var layout = new Layout();
    var folder = new Folder(Guid.NewGuid(),"One");
    layout.Folders.Add(folder);
    layout.Folders.Add(new(Guid.NewGuid(),"Two"));
    layout.Move(folder,1);
    Check(layout.Folders.Last()==folder,"folder order");
    var id = Guid.NewGuid();
    layout.Windows=[id,id,Guid.NewGuid()];
    layout.InFolder[id]=folder.Id;
    layout.Expanded[id]=new(){{id,false}};
    layout.Geometry["PTnav"]=new(3,5,300,600);
    layout.Save(root.FullName,1);
    var restored = Layout.Load(root.FullName,1);
    Check(restored.Restore([id],true).Single()==id && !restored.Restore([id],false).Any(),"window restore");
    Check(!restored.Expanded[id][id] && Layout.Load(root.FullName,2).Folders.Count==0,"character layout");
    Check(restored.Geometry["PTnav"].Height==600,"window geometry");
    restored.Remove(folder);
    Check(restored.InFolder.Count==0 && restored.Windows.Count==3,"folder removal");
    Filters filters=new();
    Balance view=new("Current",[new(new(null,id),new(new(1,Quality.Any),10,0,4,0)),
        new(new(null,id),new(new(2,Quality.Any),15,0,null,null))]);
    filters.Numbers[2].Mode=2;
    filters.Numbers[1].Mode=2;
    Check(filters.Apply(view,x=>"Test").Single().Key.Item==1,"unknown excluded in AND");
    filters.Numbers[1].Mode=1;
    Check(!filters.Apply(view,x=>"Test").Any(),"unknown not zero");
    filters=new(){Column=1,Descending=true,Name="es"};
    Check(filters.Apply(view,x=>"TEST").First().Key.Item==2,"descending substring");
    string Gear(uint item)=>item==1?"Ring of Fending":"Band of Fending";
    foreach(string pattern in new[]{"* of Fending","rINg*","B* OF Fending","of fen","* of Casting"})
    {
        var result=new Filters{Name=pattern}.Apply(view,Gear).Select(d=>d.Key.Item);
        Check(result.SequenceEqual(new uint[]{1,2}.Where(i=>Search.Match(Gear(i),pattern)).OrderBy(Gear)),"material list matches picker "+pattern);
    }
    var gearFilter=new Filters{Name="* of Fending",Column=1,Descending=true};
    Check(gearFilter.Apply(view,Gear).Select(d=>d.Key.Item).SequenceEqual(new uint[]{2,1}),"wildcard keeps descending demand");
    gearFilter.Numbers[2].Mode=2;
    Check(gearFilter.Apply(view,Gear).Single().Key.Item==1,"wildcard retains numeric filter and unknown handling");
    var phase3 = new Phase { Id=id, Name="p", Materials=[new(1,10)], Steps=[new(){Name="s",Materials=[new(1,8)]}] };
    var portions=view.Portions(new(new(null,id),phase3),new(new(null,id),false,[])).ToList();
    Check(portions.Count==2 && portions.Sum(x=>x.Quantity)==10 && portions.Sum(x=>x.Credit)==4,"phase shares without reuse");
    Check(Search.Match("Book of Ice","book OF *") && Search.Match("Iron Ingot","* Ingot"),"prefix and suffix");
    Check(Search.Match("Lump of Soft Wood","Lump of * Wood") && Search.Match("Royal Kukuru","*kukuru*"),"wildcard");
    Check(!Search.Match("Book of Ice","*Book") && Search.Match("Iron","RO"),"partial text");
    session.Switch(1);
    var privateProject=new ProjectStore(Path.Combine(root.FullName,"v3"),1);
    var sample=privateProject.Load(privateProject.Ids.First());
    sample.Name="PRIVATE-NAME";
    var before=System.Text.Json.JsonSerializer.Serialize(sample);
    var report=Report.Create("0.3",session,false,[sample],new Observations(1),0,false,false);
    Check(!report.Contains(sample.Name) && !report.Contains(sample.Id.ToString()) && report.Contains("Project 1"),"diagnostics privacy");
    Check(before==System.Text.Json.JsonSerializer.Serialize(sample),"diagnostics read only");
    Check(Presentation.German("German") && !Presentation.German("English") && !Presentation.German("Japanese"),"UI client fallback");
    Check(Presentation.Local(true,"Open","Öffnen")=="Öffnen" && Presentation.Local(false,"Open","Öffnen")=="Open","UI language");
    var displaySettings=System.Text.Json.JsonSerializer.Deserialize<AppearanceSettings>("{}")!;
    Check(displaySettings.View==ViewMode.Hybrid,"missing layout in legacy settings");
    Check(default(ViewMode)==ViewMode.Hybrid && Presentation.LayoutOrDefault((ViewMode)99)==ViewMode.Hybrid,"existing settings default");
    foreach(var layoutMode in Enum.GetValues<ViewMode>())
    {
        displaySettings.View=layoutMode;
        var settingsText=System.Text.Json.JsonSerializer.Serialize(displaySettings);
        Check(System.Text.Json.JsonSerializer.Deserialize<AppearanceSettings>(settingsText)!.View==layoutMode,"layout round trip "+layoutMode);
    }
    Check(before==System.Text.Json.JsonSerializer.Serialize(sample),"presentation independent from project");
    Demand stock=new(new(1,Quality.Any),140,100,16,0);
    Check(Presentation.Stock(stock)==("16/40","(24)",.4),"remaining stock presentation");
    Check(Presentation.Stock(stock with {Nq=null}).Ratio==null,"unknown percentage");
    Check(Presentation.Stock(stock with {Nq=0}).Ratio==0,"known zero");
    Check(Presentation.Stock(stock with {Completed=140,Nq=0}).Ratio==1,"completed material");
    foreach(int column in Enumerable.Range(0,4))
        Check(new Filters{Column=column}.Apply(view,x=>x.ToString()).Count()==2,"sort available "+column);
    var draft31=Structure.Empty("Test");
    var tree31=new Structure(draft31);
    var ph31=(Phase)tree31.Add(draft31.Instances[0],"Verarbeitung");
    ph31.Materials.Add(new(27725,120));
    ph31.Steps.Add(new(){Name="Herstellung",Materials=[new(27725,150)]});
    var warning31=Presentation.Issue(Validation.Errors(draft31).Single(),_=>"Onyx",false);
    Check(warning31.Contains("Onyx (Any)") && !warning31.Contains("27725") && warning31.Contains("excess 30"),"friendly Onyx issue");
    Check(Presentation.DistributionNote(PhaseDistribution.Calculate(ph31).Items.Single(),"Onyx",true).Contains("30 Onyx"),"fusion consequence");
    ph31.Materials[0]=new(27725,150);
    Check(Validation.Errors(draft31).Count==0,"fixed allocation clears immediately");
    var group31=Guid.NewGuid();
    tree31.Join(ph31,group31);tree31.Join(ph31,null);
    Check(ph31.Group==null && ph31.Steps[0].Group==null && ph31.Materials[0].Quantity==150,"matrix toggles membership only");
    Check(Words.Get("Settings",true)=="Einstellungen" && Words.Get("Settings",Presentation.German("French"))=="Settings","German labels and English fallback");
    Check(Words.Error("Ambiguous name: Custom ABC",true).EndsWith("Custom ABC"),"preserve user name");
    string originalName="High Mythril Ore";
    Check(Search.Match(originalName,"hIGh*ORE") && originalName=="High Mythril Ore","wildcard leaves display casing intact");
    Check(Presentation.QualityName(Quality.HqOnly,true)=="HQ" && Presentation.QualityName(Quality.Any,false)=="Any","quality labels");
    var localKeys=new[]{"Projects","Presets","Settings","Diagnostics","Progress after update","Save","Cancel"};
    Check(localKeys.All(key=>Words.Get(key,true)!=Words.Get(key,false)),"localized workspace actions");
    foreach(int column in Enumerable.Range(0,4))
    {
        var sort=new Filters{Column=column};
        var forward=sort.Apply(view,n=>n.ToString()).Select(x=>x.Key).ToList();
        sort.Descending=true;
        Check(forward.AsEnumerable().Reverse().SequenceEqual(sort.Apply(view,n=>n.ToString()).Select(x=>x.Key)),"sort direction "+column);
    }
    foreach(float scale in new[] { 1f, 1.5f, 2f })
    {
        float unit=13*scale, digits=unit*7;
        foreach(float width in new[] { 155f, 325f, 650f, 1050f, 1450f })
        {
            var (name,track)=Presentation.MeterSpace(width,unit,digits,false);
            Check(name>=0 && track>=0 && name+track+Math.Min(width,digits)<=width &&
                (track==0 || track>=3*unit && track<=13*unit && name>=7*unit),
                $"separate name, track and quantity at {width} x {scale}");
        }
    }
    Console.WriteLine($"{checks} checks passed");
}
finally { root.Delete(true); }
