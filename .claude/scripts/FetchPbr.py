"""Downloads the environment's CC0 textures and sky from Poly Haven and packs them for URP.

Run from the project root: python -I .claude/scripts/FetchPbr.py <download cache folder>
Per surface: <Name>_BaseColor.jpg, <Name>_Normal.jpg (OpenGL), <Name>_Mask.png (R metal, G occlusion, B 0, A smoothness).
Also writes the tiling water normal map. Import settings are applied by ClaudeEnvironmentImport (EnvironmentImport.cs).
"""
import json
import math
import os
import shutil
import sys
import urllib.request

from PIL import Image, ImageChops, ImageFilter, ImageStat

SURFACES = {
    "Sand": "sandy_gravel_02",
    "Road": "gravelly_sand",
    "RockLight": "sandstone_cracks",
    "RockMid": "cliff_side",
    "RockDark": "rock_face",
    "Wood": "weathered_brown_planks",
    "Metal": "metal_plate_02",
    "Hazard": "rusty_metal_02",
}
SKY = ("goegap", "4k")
RESOLUTION = "2k"
# Ground surfaces whose broad light and dark patches would repeat as stripes across the road.
EVEN_OUT = ("Sand", "Road", "RockLight")
AGENT = {"User-Agent": "game-dev-tool"}
OUT = os.path.join("Assets", "Game", "Environment")


def fetch(url, path):
    if not os.path.exists(path):
        with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT)) as response, open(path + ".part", "wb") as file:
            shutil.copyfileobj(response, file)
        os.replace(path + ".part", path)
    return path


def files_of(asset, cache):
    with open(fetch(f"https://api.polyhaven.com/files/{asset}", os.path.join(cache, asset + ".json")), encoding="utf-8") as file:
        return json.load(file)


def surface(name, asset, cache):
    files = files_of(asset, cache)
    target = os.path.join(OUT, "Textures", name)
    os.makedirs(target, exist_ok=True)

    def get(key):
        url = files[key][RESOLUTION]["jpg"]["url"]
        return fetch(url, os.path.join(cache, url.rsplit("/", 1)[1]))

    colour = os.path.join(target, name + "_BaseColor.jpg")
    if name in EVEN_OUT:
        even_out(Image.open(get("Diffuse")).convert("RGB")).save(colour, quality=95)
    else:
        shutil.copyfile(get("Diffuse"), colour)
    shutil.copyfile(get("nor_gl"), os.path.join(target, name + "_Normal.jpg"))
    occlusion, roughness, metal = Image.open(get("arm")).convert("RGB").split()
    smoothness = roughness.point(lambda v: 255 - v)
    Image.merge("RGBA", (metal, occlusion, Image.new("L", metal.size, 0), smoothness)).save(os.path.join(target, name + "_Mask.png"))


def even_out(image):
    """Removes brightness and colour variation broader than about an eighth of the tile, keeping it seamless."""
    width, height = image.size
    small = image.resize((128, 128), Image.BOX)
    tiled = Image.new("RGB", (384, 384))
    for x in range(3):
        for y in range(3):
            tiled.paste(small, (x * 128, y * 128))
    low = tiled.filter(ImageFilter.GaussianBlur(8)).crop((128, 128, 256, 256)).resize((width, height), Image.BICUBIC)
    mean = tuple(int(round(v)) for v in ImageStat.Stat(image).mean)
    # image - low + mean, per channel
    return ImageChops.add(ImageChops.subtract(image, low, 1.0, 128), Image.new("RGB", image.size, mean), 1.0, -128)


def sky(cache):
    asset, resolution = SKY
    url = files_of(asset, cache)["hdri"][resolution]["hdr"]["url"]
    target = os.path.join(OUT, "Sky")
    os.makedirs(target, exist_ok=True)
    shutil.copyfile(fetch(url, os.path.join(cache, url.rsplit("/", 1)[1])), os.path.join(target, "CanyonSky.hdr"))


def water_normal(size=512):
    """A seamless ripple normal map: a sum of sine waves with whole periods across the texture."""
    waves = [(1, 3, 1.0, 0.3), (4, -2, 0.7, 1.7), (-3, 5, 0.5, 4.1), (7, 4, 0.3, 2.2), (-8, -6, 0.22, 5.3), (11, -9, 0.14, 0.9)]
    image = Image.new("RGB", (size, size))
    pixels = image.load()
    strength = 0.09
    for y in range(size):
        for x in range(size):
            dx = dy = 0.0
            for kx, ky, amplitude, phase in waves:
                slope = amplitude * math.cos(2 * math.pi * (kx * x + ky * y) / size + phase)
                length = math.hypot(kx, ky)
                dx += slope * kx / length
                dy += slope * ky / length
            nx, ny, nz = -dx * strength * 3, -dy * strength * 3, 1.0
            norm = math.sqrt(nx * nx + ny * ny + nz * nz)
            pixels[x, y] = tuple(int(round((c / norm * 0.5 + 0.5) * 255)) for c in (nx, ny, nz))
    target = os.path.join(OUT, "Textures", "Water")
    os.makedirs(target, exist_ok=True)
    image.save(os.path.join(target, "Water_Normal.png"))


def main():
    cache = sys.argv[1]
    os.makedirs(cache, exist_ok=True)
    for name, asset in SURFACES.items():
        surface(name, asset, cache)
        print(name, asset)
    sky(cache)
    water_normal()
    print("done")


main()
