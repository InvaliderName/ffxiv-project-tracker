namespace ProjectTracker.Core;

public enum DisplayDensity { Compact, Comfortable, Dense }

public readonly record struct LayoutMetrics(int Tab,int Title,int Item,int InstanceHeight,int PhaseHeight,int StepHeight,int Badge,int Padding,int Spacing)
{
    public static LayoutMetrics For(DisplayDensity density)=>density switch
    {
        DisplayDensity.Comfortable=>new(46,76,57,39,42,38,22,7,3),
        DisplayDensity.Dense=>new(46,76,57,39,30,26,22,2,1),
        _=>new(46,76,57,39,36,32,22,4,2)
    };
    public int Row(Node n)=>n is Instance?InstanceHeight:n is Phase?PhaseHeight:StepHeight;
}

public enum ViewMode { Hybrid, Hierarchy, Sections }

public enum LinkMode { Popover=0, Sidebar=1 }

public static class LinkPicker
{
    public static bool Matches(string query, string label, IEnumerable<MatrixRow> members)
    {
        query=query.Trim();
        if(query.Length==0) return true;
        if(query.Length>1 && char.ToUpperInvariant(query[0])=='G' && query.Skip(1).All(char.IsDigit))
            return label.Equals(query,StringComparison.OrdinalIgnoreCase);
        return members.Any(x=>x.Path.Contains(query,StringComparison.OrdinalIgnoreCase));
    }

    public static Dictionary<Guid,string> Parents(IEnumerable<MatrixRow> members)
    {
        var result=new Dictionary<Guid,string>();
        foreach(var group in members.GroupBy(r=>r.InstanceName??r.Parent,StringComparer.OrdinalIgnoreCase))
        {
            bool unique=group.Count()==1;
            foreach(var row in group) result[row.Element.Id]=unique?group.Key:row.Parent;
        }
        return result;
    }
}

[Serializable]
public class AppearanceSettings
{
    public bool KeepLibraryOpen, Always, Restore, Remember;
    public DisplayDensity Density { get; set; } = DisplayDensity.Compact;
    public float InstanceWidth { get; set; }
    public float GroupWidth { get; set; }
    private LinkMode links=LinkMode.Sidebar;
    public LinkMode Links
    {
        get=>links;
        set=>links=value==LinkMode.Popover?value:LinkMode.Sidebar;
    }
    public ViewMode View { get; set; } = ViewMode.Hybrid;
}

public static class Presentation
{
    // Logical pixels after reserving the title, summary and right-hand controls.
    public static float DescriptionWidth(float available,float title,float summary,string description)
    {
        float remaining=available-Math.Max(title,summary)-16;
        return remaining>=48 && !string.IsNullOrWhiteSpace(description)?remaining:0;
    }

    // Measure rendered text, keeping grapheme clusters intact even in unbroken names.
    public static string[] DescriptionLines(string text,float width,Func<string,float> measure)
    {
        if(width<=0 || string.IsNullOrWhiteSpace(text))return [];
        text=text.ReplaceLineEndings(" ").Trim();
        if(measure(text)<=width)return [text];
        var lines=new List<string>(3);
        while(text.Length>0)
        {
            if(measure(text)<=width){lines.Add(text);break;}
            string suffix=lines.Count==2?"...":"";
            var starts=System.Globalization.StringInfo.ParseCombiningCharacters(text);
            int lo=0,hi=starts.Length-1;
            while(lo<hi)
            {
                int mid=(lo+hi+1)/2;
                if(measure(text[..starts[mid]]+suffix)<=width)lo=mid;
                else hi=mid-1;
            }
            if(lo==0)
            {
                if(measure("...")<=width)lines.Add("...");
                break;
            }
            int cut=starts[lo];
            if(lines.Count==2){lines.Add(text[..cut].TrimEnd()+suffix);break;}
            for(int i=lo;i>0;i--)
                if(char.IsWhiteSpace(text[starts[i]])){cut=starts[i];break;}
            lines.Add(text[..cut].TrimEnd());
            text=text[cut..].TrimStart();
        }
        return lines.ToArray();
    }

    public static int SectionColumns(float logicalWidth,int count)=>count>=2 && logicalWidth>=880 ? 2 : 1;

    public static (string Title,string Detail) InstanceLabel(string name,string fallback)
    {
        int split=name.LastIndexOf(" (",StringComparison.Ordinal);
        return split>0 && name.EndsWith(')') && split+3<name.Length
            ? (name[..split],name[(split+2)..^1]) : (name,fallback);
    }

    public static string StepLabel(string name,int index)
    {
        int dash=name.IndexOf(" - ",StringComparison.Ordinal);
        return dash>0 && dash+3<name.Length && int.TryParse(name[..dash],out int prefix) && prefix==index
            ? name[(dash+3)..] : name;
    }

    // Preferences are in text lines. Zero restores the adaptive default.
    public static float PaneWidth(float requested,float available,bool groups)
    {
        float standard=groups?Math.Clamp(available*.31f,21,28):Math.Min(available*.26f,222f/14);
        float min=groups?19:10;
        float reserve=groups?31:34;
        return Math.Clamp(float.IsFinite(requested) && requested>0?requested:standard,min,Math.Max(min,available-reserve-1));
    }

    // Reserve a common numeric column so one- and two-digit counts share a track.
    public static (float Width,float Track) RowMeter(float width,float available,float digits)
    {
        float column=Math.Max(100,digits);
        var (_,preferred)=MeterSpace(width,14,column,false);
        float track=Math.Min(preferred,available-column-8);
        return track<48 ? (digits,0) : (column+8+track,track);
    }

    // Reserve room for the numeric result first. Drop the track on narrow rows.
    public static (float Label,float Track) MeterSpace(float width,float unit,float digits,bool standalone)
    {
        float free=Math.Max(0,width-digits);
        float track=standalone?free-.7f*unit:Math.Min(Math.Min(width*.20f,13*unit),free-9*unit);
        if(track<3*unit) track=0;
        return (standalone?0:Math.Max(0,free-track-(track>0?1.5f:.5f)*unit),track);
    }
    // The title takes priority. The note can disappear entirely without moving the actions.
    public static float NoteSpace(float room,float name,bool instance)
    {
        float remaining=room-name-(instance?9:14);
        return remaining>=20?remaining:0;
    }

    public static bool German(string client) => client == "German";
    public static string Local(bool german, string english, string deutsch) => german ? deutsch : english;
    public static ViewMode LayoutOrDefault(ViewMode mode) => Enum.IsDefined(mode) ? mode : ViewMode.Hybrid;
    public static (string Quantity,string Missing,double? Ratio) Stock(Demand d)
    {
        if(d.Credited==null) return ($"?/{d.Remaining}","(?)",null);
        return ($"{d.Credited}/{d.Remaining}",$"({d.Missing})",d.Remaining==0?1:Math.Clamp((double)d.Credited.Value/d.Remaining,0,1));
    }
    public static string QualityName(Quality q,bool de) => q switch
    {
        Quality.HqOnly=>"HQ",Quality.NqOnly=>"NQ",_=>Local(de,"Any","Beliebig")
    };

    public static string Issue(string message,Func<uint,string> name,bool de)
    {
        // Only translate the validator's generated suffix. User-supplied names are opaque.
        string T(string en,string german)=>Local(de,en,german);
        var match=System.Text.RegularExpressions.Regex.Match(message,
            @", Item (\d+) \((\w+)\)(, Menge -?\d+)?: (.+)$");
        if(match.Success && uint.TryParse(match.Groups[1].Value,out var id))
        {
            var reason=match.Groups[4].Value;
            if(!de) reason=reason.Replace("Bedarf ","Required ").Replace(", verteilt ",", assigned ").Replace(", Überschuss ",", excess ")
                .Replace("unbekannte Item-ID.","Unknown item.").Replace("ungültige Qualität.","Invalid quality.")
                .Replace("Menge muss positiv sein.","Quantity must be positive.").Replace("doppelte Materialzeile.","Duplicate material.");
            if(de && reason.Contains(". Steps: "))reason=reason.Replace(". Steps: ",". Schritte: ");
            var quality=Enum.TryParse<Quality>(match.Groups[2].Value,out var q)?QualityName(q,de):"?";
            var prefix=message[..match.Index];
            return PathLabel(prefix,de)+" · "+name(id)+" ("+quality+")"+match.Groups[3].Value.Replace("Menge",T("quantity","Menge"))+" · "+reason;
        }
        if(message.Contains("ID fehlt oder ist doppelt")||message.Contains("ungültige Instanzreferenz"))
            return message.Split(':')[0]+T(" · Check duplicate entries and ownership."," · Doppelte Einträge und Zuordnung prüfen.");
        if(message.EndsWith(": Name fehlt."))return PathLabel(message[..^13],de)+T(" · Enter a name."," · Name fehlt.");
        if(message.EndsWith("Typ, Wert oder Verknüpfung ungültig."))return PathLabel(message[..message.LastIndexOf(':')],de)+T(" · Invalid target or link."," · Ziel oder Zuordnung ungültig.");
        return message switch
        {
            "Add an instance."=>T(message,"Instanz hinzufügen."),
            "Invalid synchronization group"=>T(message,"Ungültige Synchronisierungsgruppe."),
            "Ungültige Schema- oder Inhaltsversion."=>T("Unsupported version.",message),
            "Mindestens eine Phase erforderlich."=>T("Add a phase.",message),
            _=>message
        };
    }

    private static string PathLabel(string path,bool de) =>
        de?path.Replace(", Step ",", Schritt "):path.StartsWith("Instanz ")? "Instance "+path[8..]:path;

    public static string DistributionNote(Distribution line,string item,bool de)
    {
        var summary=$"{item} · {line.Assigned}/{line.Total}";
        if(line.Excess>0)return summary+Local(de,$" · {line.Excess} {item} overallocated",$" · {line.Excess} {item} zu viel verteilt");
        if(line.Unassigned>0)return summary+Local(de,$" · {line.Unassigned} unassigned",$" · {line.Unassigned} frei");
        return summary+Local(de," · Fully assigned"," · Vollständig verteilt");
    }
}
