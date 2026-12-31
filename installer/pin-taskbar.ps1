param(
    [Parameter(Mandatory = $true)]
    [string]$ExePath
)

$ErrorActionPreference = "SilentlyContinue"
$shell = New-Object -ComObject WScript.Shell
$programs = [Environment]::GetFolderPath("Programs")
$shortcutPath = Join-Path $programs "优雅草豆芽浏览器.lnk"

if (-not (Test-Path $shortcutPath)) {
    $shortcut = $shell.CreateShortcut($shortcutPath)
    $shortcut.TargetPath = $ExePath
    $shortcut.WorkingDirectory = Split-Path $ExePath
    $shortcut.IconLocation = "$ExePath,0"
    $shortcut.Save()
}

$taskbarDir = Join-Path $env:APPDATA "Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar"
if (-not (Test-Path $taskbarDir)) {
    New-Item -ItemType Directory -Force -Path $taskbarDir | Out-Null
}

Copy-Item $shortcutPath (Join-Path $taskbarDir "优雅草豆芽浏览器.lnk") -Force

try {
    $folder = (New-Object -ComObject Shell.Application).NameSpace((Split-Path $shortcutPath))
    $item = $folder.ParseName((Split-Path $shortcutPath -Leaf))
    $item.InvokeVerb("taskbarpin")
} catch {
}
