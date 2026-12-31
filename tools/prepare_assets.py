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

from pathlib import Path
import shutil
from PIL import Image

root = Path(r"h:\newclone\YouyacaoSproutBrowser")
assets = root / "src" / "YouyacaoSproutBrowser" / "Assets"
assets.mkdir(parents=True, exist_ok=True)

logo = Image.open(assets / "logo.png").convert("RGBA")
print("logo", logo.size, logo.mode)

sizes = [(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)]
logo.save(assets / "app.ico", format="ICO", sizes=sizes)
print("ico written", (assets / "app.ico").stat().st_size)

shutil.copy2(root / "src" / "img" / "youyacao.png", assets / "youyacao.png")
shutil.copy2(root / "src" / "img" / "logo.svg", assets / "logo.svg")
print("copied company logo and svg")

# Installer wizard images: Inno Setup expects BMP.
(root / "installer").mkdir(parents=True, exist_ok=True)
wizard = Image.new("RGB", (164, 314), "#102016")
mark = logo.resize((120, 120), Image.Resampling.LANCZOS)
wizard.paste(mark, (22, 28), mark)
wizard.save(root / "installer" / "wizard.bmp")

small = logo.resize((55, 55), Image.Resampling.LANCZOS)
small_bg = Image.new("RGB", (55, 55), "#f9f9f9")
small_bg.paste(small, (0, 0), small)
small_bg.save(root / "installer" / "wizard-small.bmp")
print("installer bitmaps written")
