using ProjectTracker.Core;

internal static class MatrixTests
{
    public static Preset Large()
    {
        var d=Structure.Empty("Synthetic");
        var t=new Structure(d);
        d.Instances.Clear();
        var group=Guid.NewGuid();
        foreach(var job in new[]{"Paladin","Warrior","Dragoon","Monk","Bard","Ninja","White Mage","Black Mage","Summoner","Scholar"})
        {
            var n=new Instance {Name=job};
            d.Instances.Add(n);
            t.Join(n,group);
        }
        for(int i=0;i<8;i++)
        {
            var p=(Phase)t.Add(d.Instances[0],i==0?"Zodiac":"Phase "+(i+1));
            for(int j=0;j<7;j++)
                t.Add(p,j==0?"Weapon + Materia":j==1?new string('A',100):"Step "+j);
        }
        return d;
    }

    public static void Run(Action<bool,string> check)
    {
        check(Presentation.NoteSpace(133,100,false)==0 && Presentation.NoteSpace(134,100,false)==20,"notes never displace names");
        check(Presentation.NoteSpace(200,100,true)==91 && Presentation.NoteSpace(90,115,false)==0,"heading gap and clipped name");
        check(Words.Get("Phase totals",true)=="Phasenbedarf bearbeiten" && Words.Get("Phase or step",false)=="Search phase or step","Lab control translations");
        var single=Presentation.RowMeter(570,382,78);
        var two=Presentation.RowMeter(570,382,92);
        check(single==two && single.Track>=110,"stable instance and phase tracks at screenshot width");
        check(Presentation.RowMeter(660,472,90).Track<=Presentation.RowMeter(661,473,90).Track,"no narrow breakpoint collapse");
        check(Presentation.RowMeter(340,152,90)==(90,0),"narrow rows keep numbers instead of a sliver");
        var large=Presentation.RowMeter(740,245,162);
        check(large.Width<=245 && large.Width-large.Track>=170 && large.Track>=48,"long quantities have priority");
        var d=Large();
        var tree=new Structure(d);
        var original=System.Text.Json.JsonSerializer.Serialize(d);
        check(Presentation.SectionColumns(879,10)==1 && Presentation.SectionColumns(880,10)==2,"sections switch at Lab logical width");
        check(Presentation.SectionColumns(1400,1)==1 && Presentation.SectionColumns(2400,9)==2,"no empty or extra section columns");
        Dictionary<Guid,int> order=[];
        var steps=new MatrixModel(order);
        var rows=steps.Rows<Step>(d,false);
        var phases=new MatrixModel();
        check(new MatrixModel().Rows<Instance>(d,false).Length==10 && phases.Rows<Phase>(d,false).Length==80 &&
              rows.Length==560 && steps.Groups.Count==56,"10 instances, 80 phases, 560 steps, 56 groups");
        check(rows[56].Parent=="Warrior › Zodiac" && rows[0].Parent=="Paladin › Zodiac" && rows[1].Element.Name.Length==100,"structural order and repeated long names");
        var sorted=steps.Rows<Step>(d,true);
        check(sorted.Take(10).All(x=>x.Element.Group==steps.Groups[0]) && sorted[10].Element.Group==steps.Groups[1],"stable group sort");
        check(original==System.Text.Json.JsonSerializer.Serialize(d),"matrix sorting preserves graph");
        var id=steps.Groups[2];
        var old=steps.Groups[1];
        steps.Delete(tree,rows,old);
        check(steps.Label(id)=="G2" && rows[2].Element.Group==id && phases.Label(phases.Groups[0])=="G1","dense labels preserve identities by level");
        check(steps.Rows<Step>(d,true).TakeLast(10).All(x=>x.Element.Group==null),"ungrouped rows last");
        var fresh=steps.Add();
        check(steps.Label(fresh)=="G56" && steps.Rows<Step>(d,false).Length==560,"append empty column");
        tree.Join(rows[0].Element,fresh,true);
        check(MatrixModel.Labels(d,order)[fresh]=="G56","new membership in first row preserves appended column");
        foreach(var key in steps.Groups.ToArray()) steps.Delete(tree,rows,key);
        check(steps.Groups.Count==0 && rows.All(x=>x.Element.Group==null) && steps.Label(steps.Add())=="G1","remove all groups and restart");
        var a=rows[0].Element;
        var b=rows[1].Element;
        var shared=Guid.NewGuid();
        tree.Join(a,shared,true);
        tree.Join(b,shared);
        check(a.Group==shared && a.Group==b.Group,"explicit group assignment");
        var c=rows[2].Element;
        tree.Join(c,shared);
        check(c.Group==a.Group,"third member joins selected group");
        var target=Guid.NewGuid();
        tree.Join(c,target,true);
        tree.Join(b,target,true);
        check(b.Group==target && a.Group!=target,"explicit group switch preserves other members");
        var parents=LinkPicker.Parents([new(a,"A › X › one"){InstanceName="A › X"},new(b,"B › one"){InstanceName="B"},new(c,"B › two"){InstanceName="B"}]);
        check(parents[a.Id]=="A › X" && parents[b.Id]=="B › one" && parents[c.Id]=="B › two","compact parent paths disambiguate repeated instances");
        check(Enum.GetValues<LinkMode>().SequenceEqual([LinkMode.Popover,LinkMode.Sidebar]),"supported editor modes");
        foreach(int legacy in new[]{0,1,2,42})
        {
            var oldSettings=System.Text.Json.JsonSerializer.Deserialize<AppearanceSettings>("{\"Links\":"+legacy+",\"GroupWidth\":20}")!;
            check(oldSettings.Links==(legacy==0?LinkMode.Popover:LinkMode.Sidebar) && oldSettings.GroupWidth==20,"retain widths and normalize link preference "+legacy);
        }
        check(LinkPicker.Matches("g2","G2",rows) && !LinkPicker.Matches("G2","G20",rows) &&
            LinkPicker.Matches(rows[1].Parent,"G2",rows),"exact group and parent search");
        check(new AppearanceSettings().Links==LinkMode.Sidebar && Words.Get("Unlink",true)=="Lösen","default and localization");
        check(MatrixModel.Heights([80,800,900],680,60).SequenceEqual([80f,300f,300f]),"redistribute short table space");
        check(MatrixModel.Heights([0,0,900],680,60)[2]==680,"collapsed sections free height");
        var metrics=LayoutMetrics.For(DisplayDensity.Compact);
        check(metrics.PhaseHeight==36 && metrics.StepHeight==32 && metrics.Item==57 && metrics.Title==76,"compact metrics");
        check(LayoutMetrics.For((DisplayDensity)999)==metrics,"unknown density falls back to compact");
        check(System.Text.Json.JsonSerializer.Deserialize<AppearanceSettings>("{}")!.Density==DisplayDensity.Compact,"legacy settings default density");
        foreach(var density in Enum.GetValues<DisplayDensity>())
        {
            var sizes=LayoutMetrics.For(density);
            check(sizes.StepHeight>=14+2*sizes.Padding && sizes.Badge<=sizes.StepHeight && sizes.Title>=2*(14+2*sizes.Padding),"density control fit "+density);
            var saved=new AppearanceSettings{Density=density,InstanceWidth=17,GroupWidth=19,View=ViewMode.Sections,Links=LinkMode.Popover};
            var copy=System.Text.Json.JsonSerializer.Deserialize<AppearanceSettings>(System.Text.Json.JsonSerializer.Serialize(saved))!;
            check(copy.Density==density && copy.InstanceWidth==17 && copy.GroupWidth==19 && copy.View==saved.View && copy.Links==saved.Links,"density and divider persistence "+density);
        }
        check(Presentation.InstanceLabel("Paladin (Excalibur + Aegis)","8")==("Paladin","Excalibur + Aegis"),"split optional instance subtitle");
        check(Presentation.InstanceLabel("Lot 5","8")==("Lot 5","8"),"arbitrary name stays intact");
        check(Presentation.StepLabel("1 - Weapon",1)=="Weapon" && Presentation.StepLabel("02 - Oil",2)=="Oil","avoid duplicate ordinal");
        check(Presentation.StepLabel("50 - Oil",2)=="50 - Oil" && Presentation.StepLabel("1 - ",1)=="1 - ","keep nonordinal text");
        check(Presentation.PaneWidth(0,120,false)==222f/14 && Presentation.PaneWidth(0,120,true)==28,"adaptive pane defaults");
        check(Presentation.PaneWidth(24,120,false)==24 && Presentation.PaneWidth(36,120,true)==36,"independent custom widths");
        check(Presentation.PaneWidth(100,48,false)==13 && Presentation.PaneWidth(100,53,true)==21,"protect content on resize");
        check(Presentation.PaneWidth(1,120,false)==10 && Presentation.PaneWidth(1,120,true)==19,"side pane minima");
        check(MatrixModel.Heights([30,40,0],700,60).Sum()==70,"short tables stay short");
        check(MatrixModel.NameWidth(1050,15)==450 && MatrixModel.ColumnWidth(15)==60 && MatrixModel.NameWidth(300,15)==165,"horizontal metrics independent of group count");
    }
}
