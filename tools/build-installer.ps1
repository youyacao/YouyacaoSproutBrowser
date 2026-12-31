$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root "src\YouyacaoSproutBrowser\YouyacaoSproutBrowser.csproj"
$publishDir = Join-Path $root "installer\publish"
$iss = Join-Path $root "installer\YouyacaoSproutBrowser.iss"
$iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

python (Join-Path $root "tools\prepare_assets.py")
python (Join-Path $root "tools\crop_company_mark.py")

if (Test-Path $publishDir) {
    Remove-Item $publishDir -Recurse -Force
}

dotnet publish $project -c Release -r win-x64 --self-contained true -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

& $iscc $iss
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compile failed" }

Write-Host "Installer written to installer\output"
