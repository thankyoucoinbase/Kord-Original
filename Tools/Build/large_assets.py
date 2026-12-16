"""The light-probe assets GitHub refuses (over 100 MB of YAML), stored compressed in KORD/LargeAssets.

Usage:
    python -I Tools/Build/large_assets.py unpack     after cloning: writes the assets that are missing into KORD/Assets
    python -I Tools/Build/large_assets.py pack       after changing one: compresses them again
    python -I Tools/Build/large_assets.py check      exit 1 if an asset is missing or differs from its archive

The unpacked assets are git-ignored; their .meta files and the .xz archives are tracked.
"""
import hashlib
import lzma
import os
import shutil
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ASSETS = {
    "KORD/Assets/Scenes/kids party/LightProbes.asset": "KORD/LargeAssets/kids-party-LightProbes.asset.xz",
    "KORD/Assets/Scenes/monument/LightProbes.asset": "KORD/LargeAssets/monument-LightProbes.asset.xz",
}


def digest(stream):
    h = hashlib.sha256()
    while block := stream.read(1 << 20):
        h.update(block)
    return h.digest()


def main():
    mode = sys.argv[1] if len(sys.argv) == 2 else ""
    if mode not in ("unpack", "pack", "check"):
        print(__doc__)
        return 2
    bad = 0
    for asset, archive in ASSETS.items():
        a, x = os.path.join(ROOT, asset), os.path.join(ROOT, archive)
        if mode == "pack":
            os.makedirs(os.path.dirname(x), exist_ok=True)
            with open(a, "rb") as src, lzma.open(x, "wb", preset=6) as dst:
                shutil.copyfileobj(src, dst, 1 << 20)
            print(f"packed {archive}: {os.path.getsize(a) >> 20} MB -> {os.path.getsize(x) >> 20} MB")
        elif mode == "unpack":
            if os.path.exists(a):
                print(f"already there: {asset}")
                continue
            with lzma.open(x, "rb") as src, open(a + ".tmp", "wb") as dst:
                shutil.copyfileobj(src, dst, 1 << 20)
            os.replace(a + ".tmp", a)
            print(f"unpacked {asset}")
        else:
            same = os.path.exists(a)
            if same:
                with open(a, "rb") as one, lzma.open(x, "rb") as two:
                    same = digest(one) == digest(two)
            print(("ok " if same else "MISSING OR DIFFERENT ") + asset)
            bad += not same
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())
