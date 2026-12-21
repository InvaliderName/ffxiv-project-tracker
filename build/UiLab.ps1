param([string]$InputDirectory = 'artifacts/UiLab')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$meta=([xml](Get-Content "$root/src/ProjectTrackerUiLab/ProjectTrackerUiLab.csproj" -Raw)).Project.PropertyGroup
$id='ProjectTrackerUiLab'
$dir=(Resolve-Path $InputDirectory).Path
$dll="$dir/$id.dll"
$identity=[Reflection.AssemblyName]::GetAssemblyName($dll)
if($identity.Name -cne $id -or $identity.Version.ToString() -cne $meta.Version){ throw 'Wrong UI Lab binary' }
$manifest=[ordered]@{
    Author=$meta.Author
    Name=$meta.Name
    InternalName=$id
    Punchline=$meta.Punchline
    Description=$meta.Description
    AssemblyVersion=$meta.Version
    DalamudApiLevel=15
    ApplicableVersion='any'
    LoadRequiredState=0
    LoadSync=$false
    CanUnloadAsync=$false
}
$manifest | ConvertTo-Json | Set-Content "$dir/$id.json" -Encoding utf8NoBOM
$zip="$root/artifacts/$id.zip"
Compress-Archive -LiteralPath $dll,"$dir/$id.json" -DestinationPath $zip -Force
$archive=[IO.Compression.ZipFile]::OpenRead($zip)
try {
    if(Compare-Object @("$id.dll","$id.json") $archive.Entries.FullName){throw 'Wrong UI Lab files'}
    $reader=[IO.StreamReader]::new($archive.GetEntry("$id.json").Open())
    try {$lab=$reader.ReadToEnd()|ConvertFrom-Json}finally{$reader.Dispose()}
    if($lab.InternalName -cne $id -or $lab.AssemblyVersion -ne $meta.Version -or $lab.DalamudApiLevel -ne 15){throw 'Invalid UI Lab manifest'}
}finally{$archive.Dispose()}
Get-FileHash $zip
