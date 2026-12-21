using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed class Preview
{
    internal bool Visible = true;
    private static readonly string[] Jobs = ["Paladin","Warrior","Dragoon","Monk","Ninja","Bard","Black Mage","Summoner","White Mage","Scholar"];

    private static readonly string[] Relics = ["Excalibur + Aegis","Ragnarok","Longinus","Kaiser Knuckles","Sasuke's Blades","Yoichi Bow","Lilith Rod","Apocalypse","Nirvana","Last Resort"];
    private static readonly string[] Phases = ["Zodiac","Zenith","Atma","Animus","Novus","Nexus","Zodiac Braves","Zodiac Zeta"];
    private static readonly string[][] Steps = [
        ["Weapon + Materia","Chimera","Amdapor Keep","Beastmen Hunt","Hydra","Ifrit Hard","Garuda Hard","Titan Hard","Oil"],
        ["Thavnairian Mist"],
        new[]{"Maiden","Scorpion","Water-bearer","Goat","Bull","Ram","Twins","Lion","Fish","Archer","Scales","Crab"}.Select(x=>"Atma · "+x).ToArray(),
        ["Skyfire I","Skyfire II","Netherfire I","Skyfall I","Skyfall II","Netherfall I","Skywind I","Skywind II","Skyearth I"],
        ["Sphere Scroll","Alexandrite","Materia"], ["Soulglazing","Light"],
        ["A Ponze of Flesh","Labor of Love","Method in His Malice","A Treasured Mother","Zodiac Weapon"],
        ["Ram","Bull","Twins","Crab","Lion","Maiden","Scales","Scorpion","Archer","Goat","Water-bearer","Fish"]
    ];
    private static readonly (int Phase,int Step)[] Index = Steps.SelectMany((list,p)=>list.Select((_,s)=>(p,s))).ToArray();
    private const int White=0xedf0f7, Muted=0xa6aec1, Violet=0xc5afff, Edge=0x343448,
        Bg=0x111520, Card=0x171b28, Raised=0x222337, Active=0x342950, Hover=0x332c4b,
        Purple=0x76569f, Mint=0x65dab0, Rose=0xff99aa;
    private static float Scale => ImGui.GetTextLineHeight()/14f;
    private static Vector2 V(float x,float y) => new Vector2(x,y)*Scale;
    private static Vector4 Color(int c) => new((c>>16)/255f,((c>>8)&255)/255f,(c&255)/255f,1);
    private static uint Ink(int c) => ImGui.GetColorU32(Color(c));
    private static float Width => ImGui.GetContentRegionAvail().X/Scale;
    private static float Height => ImGui.GetContentRegionAvail().Y/Scale;
    private static void Box(Vector2 pos,float w,float h,int fill,int border=0,float r=6)
    {
        var draw=ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos,pos+V(w,h),Ink(fill),r*Scale);
        if(border!=0) draw.AddRect(pos,pos+V(w,h),Ink(border),r*Scale);
    }
    private static void Line(Vector2 p,float x,float y,float a,float b,int color,float weight=1)
        => ImGui.GetWindowDrawList().AddLine(p+V(x,y),p+V(a,b),Ink(color),weight*Scale);
    private static void Text(Vector2 p,float x,float y,string text,int color=White,float size=14,float width=1000,bool bold=false)
    {
        if(width<=1)return;
        size=Math.Max(14,size);
        float Measure(string s)=>ImGui.CalcTextSize(s).X/Scale*size/14;
        if(Measure(text)>width)
        {
            while(text.Length>0 && Measure(text+"...")>width) text=text[..^1];
            if(text.Length==0)return;
            text+="...";
        }
        var d=ImGui.GetWindowDrawList();
        d.AddText(ImGui.GetFont(),size*Scale,p+V(x,y),Ink(color),text);
        if(bold)d.AddText(ImGui.GetFont(),size*Scale,p+V(x+.55f,y),Ink(color),text);
    }
    private static bool Hit(string id,float w,float h,out Vector2 pos,out bool hot)
    {
        pos=ImGui.GetCursorScreenPos();
        bool hit=ImGui.InvisibleButton(id,V(Math.Max(1,w),h));
        hot=ImGui.IsItemHovered();
        if(hot)ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        return hit;
    }
    private static bool Button(string id,string name,float w,bool active=false,int color=White)
    {
        bool hit=Hit(id,w,31,out var pos,out bool hot);
        Box(pos,w,31,hot?Hover:active?Active:Raised,active?Purple:Edge);
        Text(pos,Math.Max(5,(w-ImGui.CalcTextSize(name).X/Scale)/2),8,name,active?Violet:color,14,w-8);
        return hit;
    }
    private static void Child(string id,float w,float h,Action draw)
    {
        bool show=ImGui.BeginChild(id,V(w,h),false);
        try { if(show) draw(); } finally { ImGui.EndChild(); }
    }
    private static void Same(float gap=6)=>ImGui.SameLine(0,gap*Scale);
    private static void Gap(float height=4)=>ImGui.Dummy(V(1,height));
    private static void Label(string s,int color=Muted,float size=13)
    {
        Text(ImGui.GetCursorScreenPos(),5,3,s,color,size,Width-8);
        Gap(size+6);
    }
    private int page=1, job, phase, step=2;
    private readonly int[] extra=new int[3];
    private int Level=>phase<0?0:step<0?1:2;
    private bool panel=true, members, german=true, links=true;
    private string search="",filter="";
    private readonly HashSet<int> expanded=[0];
    private readonly Dictionary<(int Job,int Phase,int Step),int> assigned=[];
    private readonly Stack<((int,int,int) Key,int Previous,int Level)> undo=[];
    private string T(string de,string en)=>german?de:en;
    private static int Initial(int p,int s)=>p<0?1:s<0?p+1:Array.IndexOf(Index,(p,s))+1;
    private int Group(int j,int p,int s)=>assigned.GetValueOrDefault((j,p,s),Initial(p,s));
    private int Current=>Group(job,phase,step);
    private static string G(int id)=>id==0?"—":"G"+id;
    private static string Name(int p,int s)=>s<0?Phases[p]:$"{s+1} - {Steps[p][s]}";
    private string Source=>phase<0?Jobs[job]:Name(phase,step);
    private int Count(int g,int p,int s)=>g==0?0:10+assigned.Sum(a=>
        (a.Key.Phase<0)==(p<0)&&(a.Key.Step<0)==(s<0)?
        (a.Value==g?1:0)-(Initial(a.Key.Phase,a.Key.Step)==g?1:0):0);
    private void Set(int g,bool created=false)
    {
        if(g==Current)return;
        undo.Push(((job,phase,step),Current,created?Level:-1));
        assigned[(job,phase,step)]=g;
        members=false;
    }
    private void Select(int p,int s)
    {
        phase=p;step=s;panel=true;members=false;filter="";
    }

    public void Draw()
    {
        if(!Visible)return;
        var colors=new (ImGuiCol,int)[]{(ImGuiCol.WindowBg,Bg),(ImGuiCol.ChildBg,Bg),(ImGuiCol.Border,Edge),
            (ImGuiCol.TitleBg,0x191927),(ImGuiCol.TitleBgActive,0x241e36),(ImGuiCol.Text,White),
            (ImGuiCol.TextDisabled,Muted),(ImGuiCol.FrameBg,0x0d111b),(ImGuiCol.ScrollbarBg,Bg),
            (ImGuiCol.Button,Active),(ImGuiCol.ButtonHovered,Hover),(ImGuiCol.ButtonActive,Purple),
            (ImGuiCol.Header,Active),(ImGuiCol.HeaderHovered,Hover),(ImGuiCol.HeaderActive,Purple),
            (ImGuiCol.PopupBg,Card),(ImGuiCol.ScrollbarGrab,0x464158),(ImGuiCol.ScrollbarGrabHovered,Purple)};
        foreach(var (key,c) in colors)ImGui.PushStyleColor(key,Color(c));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding,V(12,10));
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,V(8,7));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,V(5,3));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding,10*Scale);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,6*Scale);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize,8*Scale);
        try
        {
            ImGui.SetNextWindowSize(V(1170,790),ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowSizeConstraints(V(690,490),new Vector2(10000));
            bool show=ImGui.Begin("Project Tracker UI Lab###PTUILab",ref Visible,ImGuiWindowFlags.NoScrollbar|ImGuiWindowFlags.NoSavedSettings);
            try { if(show) Body(); } finally { ImGui.End(); }
        }
        finally { ImGui.PopStyleVar(6);ImGui.PopStyleColor(colors.Length); }
    }

    private void Body()
    {
        string[] tabs=["Projects","Presets","Settings","Diagnostics"];
        for(int i=0;i<tabs.Length;i++)
        {
            if(i>0)Same();
            if(Button("tab"+i,tabs[i],i==3?107:85,i==page))page=i;
        }
        Same(14); Label("UI LAB   /   "+T("Beispieldaten","Sample data"),Violet,12);
        Gap();
        var pos=ImGui.GetCursorScreenPos();float w=Width;
        Box(pos,w,76,0x242039,0x403556,10);
        Vector2 center=pos+V(40,38);
        ImGui.GetWindowDrawList().AddCircle(center,21*Scale,Ink(Purple),32);
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
        {
            Line(center,0,23*y,6*x,6*y,Violet);
            Line(center,6*x,6*y,17*x,0,Violet);
            Line(center,4*x,4*y,14*x,14*y,Purple);
        }
        Text(pos,79,14,page switch{0=>"PROJECTS",1=>T("VORLAGENEDITOR","PRESET EDITOR"),_=>"PROJECT TRACKER"},Violet,12);
        Text(pos,78,33,page<2?"Zodiac Relic":tabs[page],White,22,240,true);
        if(w>1000)
        {
            float[] points=[50,23,41,12,43,29,60];
            for(int i=0;i<points.Length;i++)
            {
                float x=w*.44f+i*30;
                if(i>0)Line(pos,x-30,points[i-1],x,points[i],0x43385d);
                Box(pos+V(x-2,points[i]-2),4,4,0x81699e);
            }
        }
        if(page<2) Text(pos,w-321,31,T("10 Instanzen  /  80 Phasen  /  530 Steps","10 instances  /  80 phases  /  530 steps"),Muted,13,316);
        Gap(76);Gap();
        if(page>=2){Info();return;}
        bool side=page==1&&panel;
        float rail=w>1040?164:w>890?125:0;
        float right=side?Math.Clamp(w*.31f,282,382):0;
        float h=Height-43;
        if(rail>0)
        {
            Child("instances",rail,h,InstanceList);
            Same(10);
        }
        Child("content",w-(rail>0?rail+10:0)-(side?right+10:0),h,()=>Editor(rail==0));
        if(side){Same(10);Child("groups",right,h,Panel);}
        Gap();
        if(Button("side",page==0?T("Bearbeiten","Edit"):panel?T("Leiste schließen","Close panel"):T("Gruppen öffnen","Show groups"),152,true))
        {if(page==0)page=1;else panel=!panel;}
        Same();
        if(Button("undo",T("Rückgängig","Undo"),110)&&undo.TryPop(out var entry)){
            assigned[entry.Key]=entry.Previous;
            if(entry.Level>=0)extra[entry.Level]--;
        }
        Same();if(Button("reset","Reset",70)){assigned.Clear();undo.Clear();Array.Clear(extra);}
        Same(12);Label(T("Nur Vorschau   /   keine Speicherung","Preview only   /   changes are temporary"));
    }

    private static string FullName(int i)=>Jobs[i]+" ("+Relics[i]+")";

    private void InstanceList()
    {
        Label(T("INSTANZEN","INSTANCES"),Violet,12);
        for(int i=0;i<Jobs.Length;i++)
        {
            float w=Width;
            if(Hit("instance"+i,w,54,out var at,out bool hot))job=i;
            bool sel=i==job;
            Box(at,w,54,sel?Active:hot?Hover:0x151925,sel?Purple:0);
            Text(at,10,9,Jobs[i],White,14,w-18,true);
            Text(at,10,29,Relics[i],Muted,14,w-18);
            if(hot)ImGui.SetTooltip(FullName(i));
        }
    }

    private void Badge(Vector2 at,float width,int p,int s)
    {
        int g=Group(job,p,s);
        Box(at,width,25,g==0?Card:0x2c2343,0x534172);
        if(links)
        {
            for(int i=0;i<2;i++)
                ImGui.GetWindowDrawList().AddCircle(at+V(11+i*6,15-i*6),4.5f*Scale,Ink(Violet),14,1.3f*Scale);
            Line(at,11,15,17,9,Violet,1.4f);
        }
        Text(at,links?29:9,5,g==0?T("Frei","Free"):G(g),Violet,13);
        if(g==0)return;
        Line(at,width-32,5,width-32,20,0x56496a);
        Text(at,width-25,5,Count(g,p,s).ToString(),0xcbbadc,13);
    }
    private void Editor(bool compact)
    {
        float w=Width;
        bool edit=page==1;
        if(compact)
        {
            ImGui.SetNextItemWidth((w-(edit?103:0))*Scale);
            if(ImGui.BeginCombo("##instance",FullName(job)))
            {
                try
                {
                    for(int i=0;i<Jobs.Length;i++)
                        if(ImGui.Selectable(FullName(i),i==job))job=i;
                }
                finally { ImGui.EndCombo(); }
            }
            if(edit)
            {
                Same();
                if(Hit("instanceGroup",95,28,out var badge,out _))Select(-1,-1);
                Badge(badge,94,-1,-1);
            }
        }
        else
        {
            if(Hit("jobhead",w,45,out var pos,out bool hot)&&edit)Select(-1,-1);
            Text(pos,4,0,T("INSTANZ","INSTANCE"),Violet,11.5f);
            Text(pos,4,18,FullName(job),White,16,w-(edit?110:8),true);
            if(edit)Badge(pos+V(w-96,7),94,-1,-1);
            if(hot)ImGui.SetTooltip(FullName(job));
        }
        ImGui.SetNextItemWidth((w-43)*Scale);
        ImGui.InputTextWithHint("##find",T("Phase, Step oder G-Nr.","Phase, step or group"),ref search,80);
        Same();
        if(Button("fold",expanded.Count==8?"-":"+",36))
        {
            bool open=expanded.Count!=8;expanded.Clear();
            if(open)for(int i=0;i<8;i++)expanded.Add(i);
        }
        Gap();
        Child("tree",0,0,()=>{
            bool found=false;
            for(int p=0;p<8;p++)
            {
                bool Match(int s)=>search.Length==0||Phases[p].Contains(search,StringComparison.OrdinalIgnoreCase)||
                    Name(p,s).Contains(search,StringComparison.OrdinalIgnoreCase)||G(Group(job,p,s)).Equals(search,StringComparison.OrdinalIgnoreCase);
                bool open=expanded.Contains(p)||search.Length!=0;
                if(!Match(-1)&&!Enumerable.Range(0,Steps[p].Length).Any(Match))continue;
                found=true;Gap();
                Row(p,-1,open);
                if(open)for(int s=0;s<Steps[p].Length;s++)if(Match(s))Row(p,s,false);
            }
            if(!found)Label(T("Keine Treffer","No matches"));
        });
    }
    private void Row(int p,int s,bool open)
    {
        bool head=s<0,edit=page==1,sel=edit&&panel&&phase==p&&step==s;
        float w=Width,h=head?41:36;
        bool hit=Hit($"node{p}/{s}",w,h,out var at,out var hot);
        if(edit&&(ImGui.IsItemClicked(ImGuiMouseButton.Right)||(hit&&(!head||ImGui.GetMousePos().X>=at.X+(w-105)*Scale))))Select(p,s);
        else if(hit&&head&&!expanded.Remove(p))expanded.Add(p);
        Box(at,w,h,sel?Active:hot?Hover:head?Raised:Card,0,head?5:3);
        if(head||sel)Box(at,3,h,0x9974e3);
        if(head)
        {
            float d=4;
            if(open)
            {
                Line(at,13,20-d/2,18,20+d/2,Violet,1.6f);
                Line(at,18,20+d/2,23,20-d/2,Violet,1.6f);
            }
            else
            {
                Line(at,16,16,20,20,Violet,1.6f);
                Line(at,20,20,16,24,Violet,1.6f);
            }
            Text(at,33,12,Phases[p],White,15,w-(w>400?215:140),true);
            if(w>400)Text(at,w-174,14,Steps[p].Length+" Steps",Muted,12);
        }
        else
        {
            Text(at,17,12,(s+1).ToString("00"),Violet,12);
            Text(at,47,10,Steps[p][s],White,14,w-150);
        }
        if(edit)Badge(at+V(w-99,(h-25)/2),91,p,s);
        else
        {
            float progress=p==0?(s<0?.33f:s<3?1:0):0;
            Box(at+V(w-92,h/2-2),48,5,Edge);
            if(progress>0)Box(at+V(w-92,h/2-2),48*progress,5,progress==1?Mint:0xf5c46e);
            Text(at,w-39,h/2-7,$"{progress*100:0}%",progress==0?Rose:Mint,12);
        }
        if(hot)ImGui.SetTooltip(Jobs[job]+" / "+Phases[p]+(head?"":" / "+Steps[p][s]));
    }

    private void Panel()
    {
        float w=Width;
        var pos=ImGui.GetCursorScreenPos();
        Box(pos,w,91,0x232139,0x42395a);
        Text(pos,12,11,T("VERKNÜPFUNG","LINK GROUP")+"   /   "+G(Current),Violet,12);
        Text(pos,12,34,Source,White,17,w-23,true);
        Text(pos,12,64,phase<0?T("Instanz","Instance"):Jobs[job]+(step<0?"":"  /  "+Phases[phase]),Muted,13,w-23);
        Gap(91); Gap();
        int max=phase<0?1:step<0?8:Index.Length;
        int baseCount=max;
        max+=extra[Level];
        int n=Count(Current,phase,step);
        if(Button("groups",T("Gruppen","Groups")+" · "+max,(w-6)/2,!members))members=false;
        Same();if(Button("members",T("Mitglieder","Members")+" · "+n,(w-6)/2,members))members=true;
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##filter",members?T("Instanz suchen","Find instance"):T("Gruppe oder Name suchen","Find group or name"),ref filter,80);
        Gap();
        Child($"list{phase}/{step}/{members}",0,Math.Max(40,Height-40),()=>{
            bool found=false;
            if(members)
            {
                for(int j=0;j<Jobs.Length;j++)
                {
                    if(!FullName(j).Contains(filter,StringComparison.OrdinalIgnoreCase))continue;
                    for(int i=1;i<=baseCount;i++)
                    {
                        var (p,s)=Pair(i);
                        if(Current==0||Group(j,p,s)!=Current)continue;
                        found=true;
                        if(Entry($"member{j}/{i}","",Jobs[j],p<0?Relics[j]:Name(p,s),j==job&&p==phase&&s==step))
                        {job=j;phase=p;step=s;if(p>=0)expanded.Add(p);search="";return;}
                    }
                }
            }
            else for(int i=1;i<=max;i++)
            {
                var (p,s)=i<=baseCount?Pair(i):(phase,step);
                string name=i>baseCount?T("Neue Gruppe","New group"):p<0?T("Alle Instanzen","All instances"):Name(p,s);
                string sub=(s<0||i>baseCount?"":Phases[p]+" · ")+Count(i,p,s)+T(" Mitglieder"," members");
                if(!(G(i)+" "+name+" "+sub).Contains(filter,StringComparison.OrdinalIgnoreCase))continue;
                found=true;
                if(Entry("g"+i,G(i),name,sub,Current==i))
                {
                    if(Current==i)members=true;else Set(i);
                    filter="";return;
                }
            }
            if(!found)Label(T("Keine Treffer","No matches"));
        });
        if(Button("detach",T("Lösen","Unlink"),(w-6)/2,false,Rose))Set(0);
        Same();if(Button("create",T("+ Gruppe","+ Group"),(w-6)/2))
        {
            extra[Level]++;
            Set(max+1,true);
            filter="";
            members=true;
        }
    }
    private (int,int) Pair(int i)=>phase<0?(-1,-1):step<0?(i-1,-1):Index[i-1];
    private static bool Entry(string id,string code,string name,string sub,bool sel)
    {
        float w=Width;
        bool hit=Hit(id,w,54,out var at,out var hot);
        Box(at,w,54,sel?Active:hot?Hover:0x1e2231,sel?Purple:Edge);
        float start=code.Length==0?12:50;
        if(code.Length!=0)Text(at,10,20,code,Violet,13);
        Text(at,start,8,name,White,14,w-start-28,true);
        Text(at,start,29,sub,Muted,12,w-start-8);
        if(hot)ImGui.SetTooltip(name+" / "+sub);
        if(sel){Line(at,w-23,24,w-19,28,Mint,2);Line(at,w-19,28,w-12,20,Mint,2);}
        return hit;
    }
    private void Info()
    {
        Label(page==2?"APPEARANCE":"UI LAB   /   0.1.0.0",Violet);
        if(page==2)
        {
            if(Button("lang","Deutsch",120,german))german=true;
            Same();if(Button("english","English",120,!german))german=false;
            if(Button("chain",T("Kettensymbol","Link icon"),246,links))links=!links;
        }
        else
        {
            Label(T("Eigenständige ImGui-Vorschau · keine Verbindung zu Projekten oder Inventar","Standalone ImGui preview · no project or inventory connection"));
            Label($"10 instances  /  80 phases  /  {Index.Length*10} steps  /  {Scale:0.00}x");
        }
    }
}
