$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\Shared\Build-Common.ps1')

$settingsSource = Join-Path $PSScriptRoot 'src\StoreLoopSettings.cs'
$overlaySources = @($playerSource, $runtimeSource, $settingsSource, (Join-Path $PSScriptRoot 'src\StoreOverlayProgram.cs'))
Build-PromeExecutable -Output (Join-Path $PSScriptRoot 'Prome-Store-Overlay.exe') `
    -Main 'DragonCodexBoot.StoreOverlayProgram' -Define 'PROME_STORE' -Sources $overlaySources -References $playerReferences

$watcherSources = @($runtimeSource, $settingsSource)
$watcherSources += @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src\Watcher') -Filter '*.cs' -File |
    Sort-Object Name | ForEach-Object { $_.FullName })
$watcherReferences = @(
    'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll',
    'System.Management.dll', 'System.Xml.Linq.dll', 'System.Web.Extensions.dll',
    'System.Xaml.dll', 'WPF\WindowsBase.dll', 'WPF\PresentationCore.dll', 'WPF\PresentationFramework.dll', 'WPF\UIAutomationClient.dll', 'WPF\UIAutomationTypes.dll'
)
Build-PromeExecutable -Output (Join-Path $PSScriptRoot 'Watch-Codex-Prome.exe') `
    -Main 'DragonLauncher.WatchProgram' -Define 'PROME_STORE' -Sources $watcherSources -References $watcherReferences
