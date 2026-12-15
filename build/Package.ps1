param([Parameter(Mandatory)][string]$InputDirectory)
$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot/.."
$version = ([xml](Get-Content Directory.Build.props -Raw)).Project.PropertyGroup.Version
$meta = ([xml](Get-Content src/ProjectTracker/ProjectTracker.csproj -Raw)).Project.PropertyGroup
if ($version -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw 'Invalid version' }
$dir = New-Item -ItemType Directory -Force artifacts/package
$manifest = [ordered]@{
    Author=$meta.Author
    Name=$meta.Name
    InternalName='ProjectTracker'
    Punchline=$meta.Punchline
    Description=$meta.Description
    RepoUrl=$meta.RepoUrl
    Tags=$meta.Tags.Split(';')
    AssemblyVersion=$version
    DalamudApiLevel=15
    ApplicableVersion='any'
    LoadRequiredState=0
    LoadSync=$false
    CanUnloadAsync=$false
}
$files = @()
foreach ($assembly in 'ProjectTracker','ProjectTracker.Core') {
    $file = Get-Item "$InputDirectory/$assembly.dll"
    $identity = [Reflection.AssemblyName]::GetAssemblyName($file.FullName)
    if ($identity.Name -cne $assembly -or $identity.Version.ToString() -cne $version) { throw "Invalid assembly $assembly" }
    $files += $file.FullName
}
$manifest | ConvertTo-Json | Set-Content "$dir/ProjectTracker.json" -Encoding utf8NoBOM
$files += "$dir/ProjectTracker.json"
Compress-Archive -LiteralPath $files -DestinationPath "$dir/latest.zip" -Force
$link = "$($meta.RepoUrl)/releases/download/v$version/latest.zip"
$manifest.DownloadLinkInstall = $link
$manifest.DownloadLinkUpdate = $link
$manifest.LastUpdate = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds().ToString()
ConvertTo-Json -InputObject @($manifest) | Set-Content "$dir/repo.json" -Encoding utf8NoBOM
$entries = ConvertFrom-Json -NoEnumerate -InputObject (Get-Content "$dir/repo.json" -Raw)
if ($entries -isnot [array] -or $entries.Length -ne 1 -or $entries[0].DownloadLinkUpdate -ne $link -or
    $entries[0].DownloadLinkInstall -ne $link -or $entries[0].DalamudApiLevel -ne 15 -or $entries[0].InternalName -cne 'ProjectTracker') { throw 'Invalid repository manifest' }
$zip = [IO.Compression.ZipFile]::OpenRead("$dir/latest.zip")
try {
    if (Compare-Object @('ProjectTracker.dll','ProjectTracker.Core.dll','ProjectTracker.json') $zip.Entries.FullName) { throw 'Unexpected files' }
    $reader = [IO.StreamReader]::new($zip.GetEntry('ProjectTracker.json').Open())
    try { $inner = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    if ($inner.AssemblyVersion -ne $entries[0].AssemblyVersion -or $inner.InternalName -cne 'ProjectTracker') { throw 'Manifest mismatch' }
} finally { $zip.Dispose() }
Write-Host "Validated v$version"
Get-FileHash "$dir/latest.zip"
