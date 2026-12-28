$ErrorActionPreference="Stop"
$root=Split-Path $PSScriptRoot
$test=Join-Path $root "out\test-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $test|Out-Null
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$test\test.exe" "$PSScriptRoot\Test.cs" "$PSScriptRoot\AwardTests.cs" "$root\src\Progress.cs" "$root\src\LobbyCode.cs" "$root\src\TeamAwards.cs"
if($LASTEXITCODE){throw "Compilation failed"}
& "$test\test.exe"
if($LASTEXITCODE){throw "Checks failed"}

