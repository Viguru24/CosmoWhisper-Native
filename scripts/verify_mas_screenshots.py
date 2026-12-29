#!/usr/bin/env python3
"""Flatten, resize if needed, and verify CosmoWhisper Mac App Store screenshots."""

import os
import sys
from PIL import Image, ImageStat

EXPECTED_FILES = [
    "01_overview_dictation.png",
    "02_magic_spells.png",
    "03_vocabulary_corrections.png",
    "04_settings_shortcuts.png",
    "05_narration_and_themes.png",
    "06_premium_privacy.png",
]

TARGET_SIZE = (2880, 1800)
BG_RGB = (13, 20, 38)  # Deep cosmic navy (#0D1426)
MIN_BYTES = 40_000
MIN_STDDEV = 5.0


def main() -> int:
    if len(sys.argv) != 3:
        print(f"Usage: {sys.argv[0]} <raw_dir> <final_dir>", file=sys.stderr)
        return 2

    raw_dir, final_dir = sys.argv[1], sys.argv[2]
    os.makedirs(final_dir, exist_ok=True)

    failures = []
    for name in EXPECTED_FILES:
        src = os.path.join(raw_dir, name)
        if not os.path.isfile(src):
            failures.append(f"MISSING {name}")
            continue

        with Image.open(src) as im:
            if im.mode in ("RGBA", "LA") or "transparency" in im.info:
                rgba = im.convert("RGBA")
                bg = Image.new("RGB", rgba.size, BG_RGB)
                bg.paste(rgba, mask=rgba.split()[3])
                rgb = bg
            else:
                rgb = im.convert("RGB")

            if rgb.size != TARGET_SIZE:
                rgb = rgb.resize(TARGET_SIZE, Image.Resampling.LANCZOS)

            dst = os.path.join(final_dir, name)
            rgb.save(dst, format="PNG", optimize=True)

        size_bytes = os.path.getsize(dst)
        with Image.open(dst) as check:
            stat = ImageStat.Stat(check)
            max_stddev = max(stat.stddev)
            if check.size != TARGET_SIZE:
                failures.append(f"BAD_SIZE {name}: {check.size}")
            elif check.mode != "RGB":
                failures.append(f"BAD_MODE {name}: {check.mode} (expected 24-bit RGB without alpha)")
            elif size_bytes < MIN_BYTES:
                failures.append(f"TOO_SMALL {name}: {size_bytes} bytes")
            elif max_stddev <= MIN_STDDEV:
                failures.append(f"BLANK_IMAGE {name}: max stddev {max_stddev:.2f}")
            else:
                print(
                    f"PASS  {name}  {check.size[0]}x{check.size[1]}  "
                    f"mode={check.mode}  bytes={size_bytes}  stddev={max_stddev:.2f}"
                )

    if failures:
        print("\nVERIFICATION FAILED:", file=sys.stderr)
        for item in failures:
            print(f"  - {item}", file=sys.stderr)
        return 1

    print(f"\nAll {len(EXPECTED_FILES)} Mac App Store screenshots verified successfully.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
