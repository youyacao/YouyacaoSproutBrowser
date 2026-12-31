# ============================================================================
# 优雅草豆芽浏览器（Youyacao Sprout Browser）
# 产品来自成都市一颗优雅草科技有限公司
# 优雅草软件大全
# www.youyacao.cn
# 主程序：卓伊凡
# 抖音号：zhuoivan
# 微信号：yikeyouyacao
# QQ号：422108995
# 优雅草科技官网：www.youyacao.com
# 本产品是优雅草科技2026年12月31日年末发出的重磅产品之一
# 世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力
# ============================================================================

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
