# Shared assembly loading for the PowerShell test scripts. Dot-source it, then call
# Import-GameAssemblies (or Import-Newtonsoft for harnesses that only need JSON).
#
# Since the 2026-11-17 game update the game's Newtonsoft.Json.dll fails .NET Framework
# strong-name validation. Unity does not validate strong names, so the game is not
# affected, but PowerShell cannot load that copy. The tests then load a correctly signed
# Newtonsoft.Json 13.0.0.0 for .NET Framework instead. It has the same assembly identity,
# so references compiled against the game's copy bind to it. Release builds still compile
# against the game's copy. Other signed game assemblies that fail validation are skipped so
# that the .NET Framework's own copies load instead.

$script:NewtonsoftFallbacks = @(
    $env:GHOSTIFY_TEST_NEWTONSOFT,
    'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\Common7\IDE\CommonExtensions\Microsoft\NuGet\Newtonsoft.Json.dll',
    'C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\CommonExtensions\Microsoft\NuGet\Newtonsoft.Json.dll'
)

function Test-StrongNameSignature([string]$Path) {
    # The check has to happen before any load attempt: .NET caches a failed bind for the
    # assembly identity, which would also reject a valid copy loaded afterwards.
    if (-not ('GhostifyTests.StrongName' -as [type])) {
        Add-Type -Namespace GhostifyTests -Name StrongName -MemberDefinition @'
[System.Runtime.InteropServices.DllImport("mscoree.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
public static extern bool StrongNameSignatureVerificationEx(string path, bool force, ref bool verified);
'@
    }
    $verified = $false
    return [GhostifyTests.StrongName]::StrongNameSignatureVerificationEx($Path, $true, [ref]$verified)
}

function Import-Newtonsoft([string]$Managed) {
    $loaded = [AppDomain]::CurrentDomain.GetAssemblies() | Where-Object { $_.GetName().Name -eq 'Newtonsoft.Json' } | Select-Object -First 1
    if ($loaded) { return $loaded.Location }
    $game = Join-Path $Managed 'Newtonsoft.Json.dll'
    $identity = [Reflection.AssemblyName]::GetAssemblyName($game)
    $path = $null
    if (Test-StrongNameSignature $game) { $path = $game }
    else {
        foreach ($candidate in $script:NewtonsoftFallbacks) {
            if (!$candidate -or !(Test-Path -LiteralPath $candidate)) { continue }
            $name = [Reflection.AssemblyName]::GetAssemblyName($candidate)
            if ($name.Version -ne $identity.Version -or [BitConverter]::ToString($name.GetPublicKeyToken()) -ne [BitConverter]::ToString($identity.GetPublicKeyToken())) { continue }
            if (Test-StrongNameSignature $candidate) { $path = $candidate; break }
        }
    }
    if (!$path) { throw ('The game''s Newtonsoft.Json fails strong-name validation and no signed Newtonsoft.Json '+$identity.Version+' was found. Set GHOSTIFY_TEST_NEWTONSOFT to one.') }
    [Reflection.Assembly]::LoadFrom($path) | Out-Null
    return $path
}

function Import-GameAssemblies([string]$Managed, [switch]$ModManager) {
    Import-Newtonsoft $Managed | Out-Null
    $directories = @($Managed)
    if ($ModManager) { $directories += Join-Path $Managed 'UnityModManager' }
    foreach ($directory in $directories) {
        foreach ($file in Get-ChildItem -LiteralPath $directory -Filter *.dll) {
            try {
                # Unity's copies of signed framework assemblies (System.Data and others) fail
                # validation too; loading one would block the machine's own copy.
                $token = [Reflection.AssemblyName]::GetAssemblyName($file.FullName).GetPublicKeyToken()
                if ($token -and $token.Length -gt 0 -and !(Test-StrongNameSignature $file.FullName)) { continue }
                [Reflection.Assembly]::LoadFrom($file.FullName) | Out-Null
            } catch {}
        }
    }
}
