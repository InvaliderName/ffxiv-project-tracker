using Dalamud.Bindings.ImGui;
namespace ProjectTracker;

internal sealed partial class Tracker
{
    private string? report;
    private bool lookupOpen;
    private string lookup="";
    private uint[] results=[];
    partial void ClearReport() { report=null; lookup=""; results=[]; }

    partial void Report()
    {
        if (ImGui.Button(Word("Refresh")) || report==null)
            report=Core.Report.Create(typeof(Plugin).Assembly.GetName().Version!.ToString(),session,
                Connected,projects.Values,goals.Values,presets.Count,loadWarning,goals.Warning.Length>0);
        Flow(16);
        if(ImGui.Button(Word("Copy to Clipboard"))) ImGui.SetClipboardText(report);
        Flow(12);
        if(ImGui.Button(Word("Export file")))
        {
            var path=Path.Combine(root,"diagnostics.txt");
            File.WriteAllText(path,report);
            notice=Word("Exported ")+path;
        }
        if(Lab.Fold("inventoryLookup",Word("Inventory lookup"),ref lookupOpen))
        {
            if(Btn(Word("Refresh inventory"))) Request=true;
            Same(); Text(Word(session.Status));
            ImGui.SetNextItemWidth(-1);
            if(ImGui.InputTextWithHint("##lookup",Word("Item or ID"),ref lookup,120))
                results=Names.Where(x=>x.Key.ToString()==lookup || Core.Search.Match(x.Value,lookup)).Take(12).Select(x=>x.Key).ToArray();
            foreach(var id in results)
                if(Btn(ItemName(id)+"##"+id)) {settings.SelectedItem=id;save();results=[];}
            if(settings.SelectedItem!=0)
            {
                Text(ItemName(settings.SelectedItem));
                if(session.Data is {} inv)
                {
                    var stock=inv.Rows.Where(x=>x.Item==settings.SelectedItem).ToList();
                    Text($"{Word("Total")} {stock.Sum(x=>x.Nq+x.Hq)} · NQ {stock.Sum(x=>x.Nq)} · HQ {stock.Sum(x=>x.Hq)}");
                    int i=0;
                    foreach(var place in inv.Places)
                    {
                        var rows=stock.Where(x=>x.Place==place);
                        string source=place.Source switch { Core.Source.Company=>Word("FC Chest"),Core.Source.Bags=>Word("Character Inventory"),Core.Source.Premium=>Word("Premium Saddlebags"),_=>Word(place.Source.ToString()) };
                        Text($"{++i} · {source} · NQ {rows.Sum(x=>x.Nq)} · HQ {rows.Sum(x=>x.Hq)}");
                    }
                }
                else Text(Word("Unknown"));
            }
        }
        ImGui.BeginChild("report",new System.Numerics.Vector2(0,Core.WindowPlacement.BodyHeight(ImGui.GetContentRegionAvail().Y,Unit,5)),true,ImGuiWindowFlags.HorizontalScrollbar);
        try { ImGui.TextUnformatted(report); } finally { ImGui.EndChild(); }
    }
}
