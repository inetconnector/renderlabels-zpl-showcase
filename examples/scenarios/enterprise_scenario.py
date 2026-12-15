#!/usr/bin/env python3
"""RenderLabels ZPL 2.0 v2.0.0 — Enterprise Industry Scenario Verification."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]

def main() -> None:
    inp = ROOT / "samples" / "inputs" / "shipping_label_4x6.zpl"
    prev = ROOT / "samples" / "previews" / "preview.svg"
    assert inp.is_file(), f"Missing synthetic input: {inp}"
    assert prev.is_file(), f"Missing preview SVG: {prev}"
    print(f"[RenderLabels ZPL 2.0 Scenario] Input={inp.name} ({inp.stat().st_size} B) | Preview={prev.name} ({prev.stat().st_size} B)")
    print("Product Page: https://renderlabels.com/zpl-sdk/")

if __name__ == "__main__":
    main()
