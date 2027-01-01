# Run in a fresh pwsh process with DALAMUD_HOME set to the API 15 distribution.
# Standalone native ImGui frames, no game, plugin state, or ImGui settings file.
param([string]$DalamudHome = $env:DALAMUD_HOME)
$ErrorActionPreference = 'Stop'
$env:PATH = "$DalamudHome;$env:PATH"
$binding = Join-Path $DalamudHome 'Dalamud.Bindings.ImGui.dll'
[Reflection.Assembly]::LoadFrom($binding) | Out-Null
$panel = Get-Content "$PSScriptRoot/../src/ProjectTracker/ProjectPanel.cs" -Raw
$table = $panel.Substring($panel.IndexOf('private void Materials('))
$setup = [regex]::Match($table,'(?s)ImGui\.TableSetupColumn\("Material".*?TableSetupScrollFreeze\(0,1\);').Value
if (!$setup -or !$table.Contains('header.width,true,.5f)') -or !$table.Contains('lack.width,true,.5f)') -or
    $table -notmatch 'material\.Label\(left,cy,.*Math\.Max\(0,room\)\);') { throw 'Check column setup and cell alignment' }

$source = @'
using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

public static class MaterialTableTest
{
    static string Word(string key) => key=="Missing column" ? "Missing" : key;
    public static unsafe void Run()
    {
        var ctx=ImGui.CreateContext();
        try
        {
            var io=ImGui.GetIO();
            io.IniFilename=null;
            io.DeltaTime=.06f; // Independent drag trials must not trigger divider double-click auto-fit.
            io.DisplaySize=new Vector2(1920,1080);
            io.Fonts.Build();
            int checks=0;
            foreach(int width in new[]{400,800,1400})
            foreach(bool manual in new[]{false,true})
            foreach(int index in new[]{1,0})
            foreach(int delta in new[]{-24,24})
            {
                var p=new {Inventory=new {ManualStock=manual}};
                var Lab=new {Scale=width==1400?1.5f:1f};
                Vector2 Frame(float x=-1,bool? down=null)
                {
                    io.AddMousePosEvent(x,60);
                    if(down.HasValue)io.AddMouseButtonEvent(0,down.Value);
                    ImGui.NewFrame();
                    ImGui.SetNextWindowPos(Vector2.Zero);
                    ImGui.SetNextWindowSize(new Vector2(width,300));
                    ImGui.Begin("Probe");
                    ImGui.BeginTable("stock"+checks,3,ImGuiTableFlags.Resizable|ImGuiTableFlags.ScrollY,new Vector2(0,230));
                    /*SETUP*/
                    ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
                    var pos=Vector2.Zero;
                    for(int i=0;i<3;i++)
                    {
                        ImGui.TableSetColumnIndex(i);
                        float left=ImGui.GetCursorScreenPos().X-ImGui.GetStyle().CellPadding.X;
                        if(i==1)pos.X=left;
                        if(i==2)pos.Y=left;
                        ImGui.Dummy(new Vector2(ImGui.GetContentRegionAvail().X,34));
                    }
                    ImGui.EndTable(); ImGui.End(); ImGui.Render();
                    return pos;
                }
                Frame(); Frame();
                var before=Frame();
                float x=index==1?before.Y:before.X;
                Frame(x); Frame(x,true); Frame(x+delta); Frame(x+delta); Frame(x+delta,false);
                var actual=Frame()-before;
                var expected=index==1?new Vector2(0,delta):new Vector2(delta,0);
                if(Vector2.Distance(actual,expected)>1.5f)
                    throw new Exception($"Width {width}, manual {manual}, divider {index}: {actual} vs {expected}");
                checks++;
            }
            Console.WriteLine($"ImGui {ImGui.GetVersion()}: {checks} divider drags passed, alignment arguments verified");
        }
        finally { ImGui.DestroyContext(ctx); }
    }
}
'@
$out = Join-Path (New-Item -ItemType Directory -Force "$PSScriptRoot/../artifacts").FullName "MaterialTableTest.dll"
if (Test-Path -LiteralPath $out) { Remove-Item -LiteralPath $out }
Add-Type -TypeDefinition ($source.Replace('/*SETUP*/',$setup)) -CompilerOptions '/nowarn:1701','/unsafe' -ReferencedAssemblies $binding,"$DalamudHome/HexaGen.Runtime.dll","System.Numerics.Vectors","System.Runtime","System.Console","System.Collections" -OutputAssembly $out
[Reflection.Assembly]::LoadFrom($out) | Out-Null
[MaterialTableTest]::Run()
