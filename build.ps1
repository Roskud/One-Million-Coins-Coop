param([Parameter(Mandatory=$true)][string]$GameDir,
      [Parameter(Mandatory=$true)][string]$BaseDir)
$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$managed=Join-Path (Resolve-Path $GameDir) 'One Million Coins_Data\Managed'
$base=(Resolve-Path $BaseDir).Path
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
function Invoke-BuildStep($exe,[string[]]$arguments) {
    & $exe @arguments
    if($LASTEXITCODE -ne 0){throw "Build failed in $exe"}
}
$work=Join-Path $root ("out\"+[guid]::NewGuid().ToString("N"))
$payload=Join-Path $work 'files'
$plugins=Join-Path $payload 'BepInEx\plugins'
New-Item -ItemType Directory -Path $plugins | Out-Null
Push-Location $work
try {
    foreach($name in 'doorstop_config.ini','winhttp.dll','.doorstop_version'){
        Copy-Item "$base\$name" $payload
    }
    Copy-Item "$base\BepInEx\core" "$payload\BepInEx" -Recurse
    Copy-Item "$base\BepInEx\core\Mono.Cecil.dll","$root\build\ru.txt" .
    Copy-Item "$root\docs\Brigada-0.4.9.txt" $payload
    Copy-Item "$root\notices" "$payload\Brigada-Notices" -Recurse
    $refs=@('Assembly-CSharp','mscorlib','System','System.Core','UnityEngine.CoreModule','UnityEngine.PhysicsModule','UnityEngine.IMGUIModule','com.rlabrecque.steamworks.net','UnityEngine.TextRenderingModule','netstandard','UnityEngine.MathematicsModule','Unity.Mathematics') | ForEach-Object {"/r:$managed\$_.dll"}
    $crew="$plugins\VaultCrew44.dll"
    Invoke-BuildStep $csc (@('/nologo','/nostdlib','/noconfig','/target:library',"/out:$crew","$root\src\Miner.cs","$root\src\Progress.cs","$root\src\LobbyCode.cs","$root\src\TeamAwards.cs")+$refs)
    $source="$base\BepInEx\plugins\OMCCoop.dll"
    $version=[Reflection.AssemblyName]::GetAssemblyName($source)
    if($version.Name -ne 'OMCCoop'){throw 'Expected OMCCoop.dll'}
    $hash=(Get-FileHash $source).Hash
    if($hash -eq 'E93524FA97D469E333CD8CBBD2C6FC2B20FB344ABB90732B2EBE99FB64E7C6A7'){
        Copy-Item $source base.dll
    }else{
        Invoke-BuildStep $csc @('/nologo','/r:Mono.Cecil.dll','/out:Patch.exe',"$root\build\Patch.cs")
        Invoke-BuildStep '.\Patch.exe' @($source,'base.dll')
    }
    $prev='base.dll'
    foreach($step in 'Avatar','Sync','Release'){
        Invoke-BuildStep $csc @('/nologo','/r:Mono.Cecil.dll',"/out:$step.exe","$root\build\$step.cs")
        $next="$step.dll"
        Invoke-BuildStep ".\$step.exe" @($prev,$crew,$next)
        $prev=$next
    }
    Copy-Item $prev "$plugins\OMCCoop.dll"
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($payload,"$work\data.zip")
    Invoke-BuildStep $csc @('/nologo','/target:winexe','/r:System.IO.Compression.dll','/resource:data.zip,data.zip',"/out:$root\out\Brigada-0.4.9.exe","$root\src\Setup.cs")
    Write-Output $work
}finally{Pop-Location}
