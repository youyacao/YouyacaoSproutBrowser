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
from PIL import Image

assets = Path(r"h:\newclone\YouyacaoSproutBrowser\src\YouyacaoSproutBrowser\Assets")
src = Image.open(assets / "youyacao.png").convert("RGBA")
mark = src.crop((50, 30, 400, 570))

pixels = mark.load()
width, height = mark.size
for y in range(height):
    for x in range(width):
        r, g, b, a = pixels[x, y]
        if r < 28 and g < 28 and b < 28:
            pixels[x, y] = (r, g, b, 0)

bbox = mark.getbbox()
if bbox:
    mark = mark.crop(bbox)
mark.save(assets / "company-mark.png")
print("company-mark", mark.size)
