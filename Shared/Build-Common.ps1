$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'

function Build-PromeExecutable {
    param(
        [Parameter(Mandatory)][string] $Output,
        [Parameter(Mandatory)][string] $Main,
        [Parameter(Mandatory)][string] $Define,
        [Parameter(Mandatory)][string[]] $Sources,
        [Parameter(Mandatory)][string[]] $References
    )

    $manifest = Join-Path $PSScriptRoot 'app.manifest'
    $compilerArgs = @(
        '/nologo', '/target:winexe', '/platform:x64', '/optimize+', '/codepage:65001',
        "/win32manifest:$manifest", "/main:$Main", "/define:$Define", "/out:$Output"
    )
    foreach ($reference in $References) {
        $compilerArgs += '/reference:' + (Join-Path $framework $reference)
    }
    & $compiler @compilerArgs @Sources
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed for $Output (exit $LASTEXITCODE)." }
}

$playerReferences = @(
    'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll',
    'System.Web.Extensions.dll', 'System.Xaml.dll', 'WPF\WindowsBase.dll',
    'WPF\PresentationCore.dll', 'WPF\PresentationFramework.dll'
)
$playerSource = Join-Path $PSScriptRoot 'Playback.cs'
$runtimeSource = Join-Path $PSScriptRoot 'PromeFiles.cs'
