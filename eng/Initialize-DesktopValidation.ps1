[CmdletBinding()]
param()

# Downloads the pinned NuGet CLI and restores the locked legacy .NET Framework reference
# assemblies used by the Desktop baselines into the ignored artifacts\scratch directory.
$ErrorActionPreference = 'Stop'
$desktopDirectory = Split-Path -Path $PSScriptRoot -Parent
$scratch = Join-Path $desktopDirectory 'artifacts\scratch'
$frameworkPackages = Join-Path $scratch 'framework-packages'
$restoreLog = Join-Path $scratch 'framework-reference-restore.log'
$bootstrap = Join-Path $PSScriptRoot 'framework-reference-bootstrap\Bootstrap.csproj'
$nuget = Join-Path $scratch 'nuget.exe'
$nugetVersion = '6.14.0'
New-Item -ItemType Directory -Path $scratch -Force | Out-Null

$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
if (-not (Test-Path -LiteralPath $vswhere)) { throw 'Install Visual Studio Build Tools with managed desktop and test tools first.' }
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
if ($LASTEXITCODE -ne 0 -or -not $msbuild -or -not (Test-Path -LiteralPath $msbuild -PathType Leaf)) { throw 'Visual Studio MSBuild was not found.' }

if (-not (Test-Path -LiteralPath $nuget -PathType Leaf)) {
    Invoke-WebRequest "https://dist.nuget.org/win-x86-commandline/v$nugetVersion/nuget.exe" -OutFile $nuget
}
$signature = Get-AuthenticodeSignature -FilePath $nuget
if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft Corporation') {
    throw 'NuGet CLI must have a valid Microsoft Authenticode signature.'
}
$installedNuGetVersion = (Get-Item -LiteralPath $nuget).VersionInfo.ProductVersion
if ($installedNuGetVersion -notlike "$nugetVersion*") { throw "Expected NuGet $nugetVersion; found $installedNuGetVersion." }

Write-Output '=== Restoring locked legacy .NET Framework reference assemblies ==='
$previousPackages = [Environment]::GetEnvironmentVariable('NUGET_PACKAGES', 'Process')
try {
    $env:NUGET_PACKAGES = $frameworkPackages
    & $nuget restore $bootstrap -Source 'https://api.nuget.org/v3/index.json' -NonInteractive -LockedMode -MSBuildPath (Split-Path $msbuild -Parent) -Verbosity quiet *> $restoreLog
    $restoreExit = $LASTEXITCODE
}
finally {
    if ($null -eq $previousPackages) {
        Remove-Item Env:\NUGET_PACKAGES -ErrorAction SilentlyContinue
    } else {
        [Environment]::SetEnvironmentVariable('NUGET_PACKAGES', $previousPackages, 'Process')
    }
}
if ($restoreExit -ne 0) {
    Get-Content -LiteralPath $restoreLog | Write-Output
    throw "Locked framework reference restore failed ($restoreExit). See $restoreLog."
}
& (Join-Path $PSScriptRoot 'Test-LegacyFrameworkReferences.ps1')
Write-Output "PASS: NuGet $nugetVersion and legacy framework references are ready in $scratch."
