$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSEdition -ne 'Desktop') {
    throw 'Run this test with Windows PowerShell (powershell.exe).'
}

$desktop = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$output = Join-Path $desktop 'build\Release'
$source = Join-Path $PSScriptRoot 'probes\RedcapLoopbackProbe.cs'
$hostConfig = Join-Path $output 'EpiInfo.exe.config'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$frameworkReferences = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
foreach ($path in @($output, $source, $hostConfig, $vswhere)) {
    if (-not (Test-Path -LiteralPath $path)) { throw "Required REDCap provider test input not found: $path" }
}
foreach ($reference in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Data.dll', 'System.Net.Http.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $frameworkReferences $reference))) {
        throw "Required .NET Framework reference assembly not found: $reference"
    }
}

$vs = & $vswhere -latest -products '*' -property installationPath
if ($LASTEXITCODE -ne 0 -or -not $vs) { throw 'Visual Studio Build Tools were not found.' }
$compiler = Join-Path $vs 'MSBuild\Current\Bin\Roslyn\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw "C# compiler not found: $compiler" }
foreach ($assembly in @('Epi.Data.REDCap.dll', 'Epi.Core.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $output $assembly))) { throw "Required REDCap dependency missing from Desktop output: $assembly" }
}

$id = [guid]::NewGuid().ToString('N')
$probe = Join-Path $output "RedcapLoopbackProbe-$id.exe"
try {
    $arguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', '/platform:x86', "/out:$probe")
    $arguments += @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Data.dll', 'System.Net.Http.dll') |
        ForEach-Object { "/reference:$(Join-Path $frameworkReferences $_)" }
    $arguments += @(
        "/reference:$(Join-Path $output 'Epi.Data.REDCap.dll')",
        "/reference:$(Join-Path $output 'Epi.Core.dll')",
        $source
    )
    & $compiler @arguments
    if ($LASTEXITCODE -ne 0) { throw "Could not compile the REDCap loopback probe ($LASTEXITCODE)." }
    Copy-Item -LiteralPath $hostConfig -Destination "$probe.config"
    & $probe
    if ($LASTEXITCODE -ne 0) { throw "REDCap loopback probe failed ($LASTEXITCODE)." }
}
finally {
    Remove-Item -LiteralPath $probe, "$probe.config" -Force -ErrorAction SilentlyContinue
}
