param(
    [Parameter(Mandatory = $true)][string]$ModPath,
    [Parameter(Mandatory = $true)][string]$ModManagerDir,
    [Parameter(Mandatory = $true)][string]$Baseline
)
# Lists the Unity Mod Manager and Harmony members a built mod references and the
# ones missing from the baseline of the declared minimum UMM. Neither assembly is
# strong-named, so a mod compiled against a newer UMM still loads on the minimum
# unless it uses a member that the minimum does not have.
$ErrorActionPreference = 'Stop'
# .NET resolves relative paths against the process directory, not the PowerShell location.
$ModPath = (Resolve-Path -LiteralPath $ModPath).Path
$ModManagerDir = (Resolve-Path -LiteralPath $ModManagerDir).Path
if (-not ('dnlib.DotNet.ModuleDefMD' -as [type])) {
    [Reflection.Assembly]::LoadFrom((Join-Path $ModManagerDir 'dnlib.dll')) | Out-Null
}
$known = @(Get-Content -LiteralPath $Baseline -Encoding UTF8 | Where-Object { $_ -and -not $_.StartsWith('#') })
$module = [dnlib.DotNet.ModuleDefMD]::Load($ModPath)
try {
    $used = @($module.GetMemberRefs() |
        Where-Object { [string]$_.DeclaringType.DefinitionAssembly.Name -in @('UnityModManager', '0Harmony') } |
        ForEach-Object { [string]$_.DeclaringType.DefinitionAssembly.Name + ' | ' + [string]$_.FullName } |
        Sort-Object -Unique)
} finally {
    $module.Dispose()
}
[pscustomobject]@{ Used = $used; Missing = @($used | Where-Object { $_ -notin $known }) }
