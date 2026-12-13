param([string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\A Dance of Fire and Ice', [string]$ModManagerDir = '')
$ErrorActionPreference='Stop'
if (!$ModManagerDir) { $ModManagerDir=Join-Path $GameDir 'A Dance of Fire and Ice_Data\Managed\UnityModManager' }
$info=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Info.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$compatibility=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'GameCompatibility.json') -Raw -Encoding UTF8 | ConvertFrom-Json
if ($info.ManagerVersion -ne $compatibility.MinimumModManager) { throw 'Mod and installer UMM requirements differ' }
$ummVersion=[Reflection.AssemblyName]::GetAssemblyName((Join-Path $ModManagerDir 'UnityModManager.dll')).Version
if ($ummVersion -lt [version]$info.ManagerVersion) { throw ('Build against UMM '+$info.ManagerVersion+' or newer using -ModManagerDir; found '+$ummVersion) }
$msbuild='C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe'
& $msbuild (Join-Path $PSScriptRoot 'GhostifyOverlay.csproj') /t:Rebuild /p:Configuration=Release "/p:GameDir=$GameDir" "/p:ModManagerDir=$ModManagerDir" /p:FrameworkPathOverride=C:\Windows\Microsoft.NET\Framework64\v4.0.30319 /v:minimal /nologo /fl "/flp:logfile=$PSScriptRoot\build.log;verbosity=minimal"
if ($LASTEXITCODE -ne 0) { throw 'Release build failed' }
# A newer UMM may be the build reference while the mod uses only members the declared minimum has.
$baseline=Join-Path $PSScriptRoot ('Tests\Data\UmmApi-'+$info.ManagerVersion+'.txt')
$api=& (Join-Path $PSScriptRoot 'Tools\Test-ModManagerApi.ps1') -ModPath (Join-Path $PSScriptRoot 'bin\Release\GhostifyOverlay\GhostifyOverlay.dll') -ModManagerDir $ModManagerDir -Baseline $baseline
if ($api.Missing.Count -gt 0) { throw ('The mod uses UMM / Harmony members not verified in UMM '+$info.ManagerVersion+': '+($api.Missing -join '; ')) }
'Built against UMM '+$ummVersion.ToString(3)+'; all '+$api.Used.Count+' UMM / Harmony members exist in UMM '+$info.ManagerVersion+'.'
