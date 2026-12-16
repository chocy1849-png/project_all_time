[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Build','EditorWrite','EditorRead','PlayerWrite','PlayerRead','Visual','Discover','EditMode')]
    [string]$Action,
    [Parameter(Mandatory)][string]$RunDirectory,
    [string]$UnityExe = 'C:/Program Files/Unity/Hub/Editor/6000.3.21f1/Editor/Unity.exe',
    [ValidatePattern('^[\w.,|\-]+$')][string]$TestFilter,
    [string]$Project = (Join-Path $PSScriptRoot '../..')
)

$ErrorActionPreference = 'Stop'
$company = 'ProjectAllTime_M13_08A_QA'
$utf8 = [Text.UTF8Encoding]::new($false)
$project = (Resolve-Path -LiteralPath $Project).Path
$run = [IO.Path]::GetFullPath($RunDirectory)
$package = Join-Path $run 'M13_08A_QA_Baseline'
$manifestPath = Join-Path $run 'qa_build_manifest.json'
$settingsPath = Join-Path $project 'ProjectSettings/ProjectSettings.asset'

function Assert-NoReparsePoint([string]$Path) {
    for ($item = [IO.DirectoryInfo]::new($Path); $null -ne $item; $item = $item.Parent) {
        if ($item.Exists -and ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Reparse point in QA path: $item"
        }
    }
}

function Get-PackageInventory([string]$Root) {
    Assert-NoReparsePoint $Root
    foreach ($item in (Get-ChildItem -LiteralPath $Root -Force | Sort-Object Name -CaseSensitive)) {
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Reparse point in package: $item" }
        if ($item.PSIsContainer) {
            Get-PackageInventory $item.FullName
        } else {
            [ordered]@{
                path = $item.FullName.Substring($package.Length + 1).Replace('\','/')
                bytes = $item.Length
                sha256 = (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash
            }
        }
    }
}

function Assert-PackageInventory($manifest) {
        $current = @(Get-PackageInventory $package)
        if ($current.Count -ne $manifest.files.Count) { throw 'Package file count changed.' }
        for ($i = 0; $i -lt $current.Count; $i++) {
            $expected = $manifest.files[$i]
            $actual = $current[$i]
            if ($expected.path -cne $actual.path -or $expected.bytes -ne $actual.bytes -or $expected.sha256 -cne $actual.sha256) {
                throw "Package manifest mismatch at index $i."
            }
        }
}

function Start-CheckedProcess([string]$Executable, [string]$ArgumentLine, [string]$Log, [int]$Timeout, [switch]$Visible) {
    $windowStyle = if ($Visible) { 'Normal' } else { 'Hidden' }
    $process = Start-Process -FilePath $Executable -ArgumentList $ArgumentLine -PassThru -WindowStyle $windowStyle
    Write-Output "$Action PID=$($process.Id) log=$Log"
    if ($Timeout -gt 0) {
        if (!$process.WaitForExit($Timeout * 1000)) {
            $process.Kill()
            $process.WaitForExit()
            throw "$Action timed out at ${Timeout}s. Inspect $Log."
        }
    } else {
        $process.WaitForExit()
    }
    $process.ExitCode | Set-Content -LiteralPath "$Log.exit"
    if ($process.ExitCode -ne 0) { throw "$Action exited $($process.ExitCode). Inspect $Log." }
}

$localLow = Join-Path ([Environment]::GetFolderPath('LocalApplicationData') | Split-Path) 'LocalLow'
function Test-OverlappingPath([string]$First, [string]$Second) {
    $a = [IO.Path]::GetFullPath($First).TrimEnd('\','/') + '\'
    $b = [IO.Path]::GetFullPath($Second).TrimEnd('\','/') + '\'
    $a.StartsWith($b,[StringComparison]::OrdinalIgnoreCase) -or $b.StartsWith($a,[StringComparison]::OrdinalIgnoreCase)
}

if ((Test-OverlappingPath $run $localLow) -or (Test-OverlappingPath $run $project)) {
    throw 'Place the run in a separate evidence directory outside the project and LocalLow.'
}
Assert-NoReparsePoint $run
if ($Action -in 'Build','EditorWrite','Discover','EditMode') {
    if (Test-Path -LiteralPath $run) { throw "Use a new QA run directory: $run" }
    $product = 'QA_' + [guid]::NewGuid().ToString('N')
    New-Item -Path $run -ItemType Directory | Out-Null
    [IO.File]::WriteAllText((Join-Path $run '.m1308'), $product, $utf8)
} else {
    $product = [IO.File]::ReadAllText((Join-Path $run '.m1308'))
}
if ($product -cnotmatch '^QA_[0-9a-f]{32}$') { throw 'Invalid QA run marker.' }

$persistent = Join-Path (Join-Path $localLow $company) $product
Assert-NoReparsePoint $persistent
$log = Join-Path $run "$Action.log"
if (Test-Path -LiteralPath $log) { throw "Existing attempt log. Preserve the attempt and create a new run: $log" }
$playerAction = $Action -in 'PlayerWrite','PlayerRead','Visual'
$editorPlay = $Action -in 'EditorWrite','EditorRead'
$editorQaIdentity = $editorPlay -or $Action -in 'Discover','EditMode'
$lockPath = Join-Path $project 'Temp/UnityLockfile'
if (!$playerAction -and (Test-Path -LiteralPath $lockPath)) {
    try {
        $lockProbe = [IO.File]::Open($lockPath, 'Open', 'Read', 'None')
        $lockProbe.Dispose()
    } catch [IO.IOException] {
        throw 'Unity holds the project lock. Close its Editor before running QA.'
    }
}
$root = if ($editorPlay) { Join-Path $run 'storage' } else { $persistent }
Assert-NoReparsePoint $root
if ($Action -in 'PlayerWrite','EditorWrite','Visual') {
    $registryPath = if ($editorPlay) { "HKCU:/Software/Unity/UnityEditor/$company/$product" } else { "HKCU:/Software/$company/$product" }
    $paths = @($root,$persistent,$registryPath)
    foreach ($path in $paths) {
        if (Test-Path -LiteralPath $path) { throw "QA namespace already exists: $path" }
    }
}
if ($Action -in 'PlayerRead','EditorRead' -and !(Test-Path -LiteralPath (Join-Path $run 'write.pass'))) {
    throw 'Read requires a completed write in the same QA run.'
}

$values = @{
    M1308_BUILD = $package
    M1308_PRODUCT = $product
    M1308_PERSISTENT = $persistent
    M1308_ROOT = $root
    M1308_OUTPUT = $run
    M1308_MODE = if ($Action -eq 'Visual') { 'visual' } elseif ($Action -in 'PlayerWrite','EditorWrite','Visual') { 'write' } elseif ($Action -in 'PlayerRead','EditorRead') { 'read' } else { $null }
    PROJECT_ALL_TIME_TEST_ROOT = if ($editorPlay) { $root } else { $null }
}
$previous = @{}
foreach ($key in $values.Keys) { $previous[$key] = [Environment]::GetEnvironmentVariable($key,'Process') }

try {
    foreach ($key in $values.Keys) { [Environment]::SetEnvironmentVariable($key,$values[$key],'Process') }
    if ($playerAction) {
        $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
        if ($manifest.company -cne $company -or $manifest.product -cne $product -or $manifest.target -ne 'StandaloneWindows64') {
            throw 'Package manifest identity does not match the QA run.'
        }
        Assert-PackageInventory $manifest
        $identity = @(Get-Content -LiteralPath (Join-Path $package 'M13_08A_QA_Data/app.info'))
        if ($identity.Count -ne 2 -or $identity[0] -cne $company -or $identity[1] -cne $product) {
            throw 'Packaged app.info identity does not match the QA run.'
        }
        Write-Output "Verified $($manifest.files.Count) packaged files and QA app.info before launch."
        Start-CheckedProcess (Join-Path $package 'M13_08A_QA.exe') "-logFile `"$log`" -screen-fullscreen 0 -popupwindow -screen-width 1280 -screen-height 720" $log $(if ($Action -eq 'Visual') { 900 } else { 240 }) -Visible
        Assert-PackageInventory $manifest
    } else {
        $method = switch ($Action) {
            'Build' { 'Build' }
            'Discover' { 'DiscoverPlayMode' }
            default { 'Play' }
        }
        $quit = if ($Action -eq 'Build') { '-quit' } else { '' }
        $settingsBytes = [IO.File]::ReadAllBytes($settingsPath)
        $beforeHash = (Get-FileHash -LiteralPath $settingsPath).Hash
        try {
            if ($editorQaIdentity) {
                $yaml = [IO.File]::ReadAllText($settingsPath)
                if ($yaml -cnotmatch '(?m)^  companyName: DefaultCompany\r?$' -or $yaml -cnotmatch '(?m)^  productName: My project\r?$') {
                    throw 'Unexpected Editor production identity.'
                }
                $yaml = $yaml.Replace('  companyName: DefaultCompany', "  companyName: $company").Replace('  productName: My project', "  productName: $product")
                [IO.File]::WriteAllText($settingsPath, $yaml, $utf8)
            }
            $arguments = if ($Action -eq 'EditMode') {
                $xml = Join-Path $run 'editmode.xml'
                $filter = if ($TestFilter) { "-testFilter `"$TestFilter`"" }
                "-runTests -testPlatform EditMode -testResults `"$xml`" $filter"
            } else {
                "$quit -executeMethod ProjectAllTime.QA.M1308Editor.$method"
            }
            Start-CheckedProcess $UnityExe "-batchmode -projectPath `"$project`" -buildTarget Win64 $arguments -logFile `"$log`"" $log 0
        } finally {
            if ((Get-FileHash -LiteralPath $settingsPath).Hash -ne $beforeHash) {
                [IO.File]::WriteAllBytes($settingsPath, $settingsBytes)
            }
            if ((Get-FileHash -LiteralPath $settingsPath).Hash -ne $beforeHash) { throw 'ProjectSettings restoration failed.' }
            Write-Output "Restored ProjectSettings SHA-256 $beforeHash"
        }
    }

    if ($Action -eq 'Build') {
        $report = Select-String -LiteralPath $log -SimpleMatch '[M13-08A] BuildReport Succeeded; errors=0;' | Select-Object -Last 1
        if (!$report) { throw 'No successful Unity BuildReport.' }
        $inventory = @(Get-PackageInventory $package)
        [ordered]@{
            company = $company
            product = $product
            target = 'StandaloneWindows64'
            buildReport = $report.Line
            files = $inventory
        } | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    }
    if ($playerAction -or $editorPlay) {
        $pass = Join-Path $run ($values.M1308_MODE + '.pass')
        if (!(Test-Path -LiteralPath $pass)) { throw "Missing smoke completion marker. Inspect $log." }
    }
} finally {
    foreach ($key in $previous.Keys) { [Environment]::SetEnvironmentVariable($key,$previous[$key],'Process') }
}
