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
