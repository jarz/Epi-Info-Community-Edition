$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSEdition -ne 'Desktop') {
    throw 'Run this test with Windows PowerShell (powershell.exe).'
}

$desktop = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$output = Join-Path $desktop 'build\Release'
$source = Join-Path $PSScriptRoot 'probes\DesktopBindingRedirectProbe.cs'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
foreach ($path in @($output, $source, $compiler)) {
    if (-not (Test-Path -LiteralPath $path)) { throw "Required binding-redirect test input not found: $path" }
}

$expectedConfigs = @(
    'Analysis.exe.config',
    'AnalysisDashboard.exe.config',
    'Config.exe.config',
    'DataPackager.exe.config',
    'DataUnpackager.exe.config',
    'Enter.exe.config',
    'EpiInfo.exe.config',
    'MakeView.exe.config',
    'Mapping.exe.config',
    'Menu.exe.config',
    'StatCalc.exe.config',
    'SyncFile2CSV.exe.config',
    'Updater.exe.config',
    'WebSurveyExporter.exe.config'
)
$configs = foreach ($name in $expectedConfigs) {
    $path = Join-Path $output $name
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Expected executable config was not built: $path" }
    Get-Item -LiteralPath $path
}
$probeDirectory = Join-Path ([IO.Path]::GetTempPath()) ('EpiInfoBindingProbe-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $probeDirectory | Out-Null
$probe = Join-Path $probeDirectory 'DesktopBindingRedirectProbe.exe'

try {
    & $compiler /nologo /platform:x86 "/out:$probe" $source
    if ($LASTEXITCODE -ne 0) { throw "Could not compile binding-redirect probe ($LASTEXITCODE)." }

    foreach ($config in $configs) {
        & $probe --run $output $config.FullName
        if ($LASTEXITCODE -ne 0) { throw "Binding redirects failed for $($config.Name)." }
    }

    $hostConfig = Join-Path $output 'EpiInfo.exe.config'
    if (-not (Test-Path -LiteralPath $hostConfig)) { throw "Desktop host config was not found: $hostConfig" }
    & $probe --sqlite-run $output $hostConfig
    if ($LASTEXITCODE -ne 0) { throw 'SQLite x86 native interop smoke test failed.' }
}
finally {
    if (Test-Path -LiteralPath $probeDirectory) {
        Remove-Item -LiteralPath $probeDirectory -Recurse -Force
    }
}
