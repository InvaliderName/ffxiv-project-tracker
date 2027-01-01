# Run in a fresh PowerShell 7.6+ process against the compiled plugin, without FFXIV or the OS clipboard.
param([string]$DalamudHome=$env:DALAMUD_HOME, [string]$Bin="$PSScriptRoot/../artifacts/bin")
$ErrorActionPreference='Stop'
[Reflection.Assembly]::LoadFrom("$DalamudHome/Dalamud.dll") | Out-Null
[Reflection.Assembly]::LoadFrom("$Bin/ProjectTracker.Core.dll") | Out-Null
$tracker=[Reflection.Assembly]::LoadFrom("$Bin/ProjectTracker.dll").GetType('ProjectTracker.Tracker',$true)
$factory=$tracker.GetMethod('ExchangeNotification',[Reflection.BindingFlags]'NonPublic,Static')
$cases=@{
    'Preset exported'='Success'
    'Preset imported'='Success'
    'Clipboard failed'='Error'
    'Invalid preset data'='Error'
    'Import failed'='Error'
    'Preset too large'='Error'
    'Empty clipboard'='Error'
    'Unsupported requirement'='Error'
    'Not a preset'='Error'
    'Unsupported exchange version'='Error'
    'Invalid preset items'='Error'
}
foreach($key in $cases.Keys){
    $english=$null
    foreach($language in 'English','German'){
        $tracker.GetMethod('SetLanguage').Invoke($null,@($language))
        $n=$factory.Invoke($null,@($key))
        if($n.Type.ToString() -ne $cases[$key] -or !$n.UserDismissable -or
            $n.InitialDuration -ne [TimeSpan]::FromSeconds(10) -or
            $n.ExtensionDurationSinceLastInterest -ne [TimeSpan]::Zero -or
            !$n.Content -or $n.Content -eq $english){throw "Notification mismatch $language / $key"}
        $english=$n.Content
    }
}
# Guard the shared-window regression separately from the native notification settings.
$library=Get-Content "$PSScriptRoot/../src/ProjectTracker/Library.cs" -Raw
$actions=$library.Substring($library.IndexOf('private void ExportEntry(')).Split([string[]]@('private void BuiltInRows('),[StringSplitOptions]::None)[0]
foreach($action in $actions -split 'private void ImportEntry\('){
    if($action -match '\bnotice\b' -or [regex]::Matches($action,'notifications\.AddNotification\(').Count -ne 1){
        throw 'Expected a single native dispatch and no shared window notice per action'
    }
}
Write-Host "Verified $($cases.Count * 2) localized notifications and both dispatch sites."
