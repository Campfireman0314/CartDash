#!/usr/bin/env python3
"""Create a Cart Dash experience slice package from bundled templates."""

from __future__ import annotations

import argparse
import re
import shutil
import sys
from pathlib import Path


SLICE_ID_PATTERN = re.compile(r"^[a-z0-9]+(?:-[a-z0-9]+)*$")


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("slice_id", help="Lowercase hyphenated slice identifier")
    parser.add_argument("--title", required=True, help="Human-readable slice title")
    parser.add_argument(
        "--storyboard-ref",
        required=True,
        help="Source storyboard heading, beat ID, or canon reference",
    )
    parser.add_argument(
        "--repo",
        type=Path,
        default=Path.cwd(),
        help="Cart Dash repository root (default: current directory)",
    )
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    if not SLICE_ID_PATTERN.fullmatch(args.slice_id):
        print("ERROR: slice_id must use lowercase letters, digits, and hyphens.")
        return 2

    repo = args.repo.resolve()
    template_dir = Path(__file__).resolve().parent.parent / "assets" / "experience-slice-template"
    output_dir = repo / "docs" / "experience" / args.slice_id

    if not (repo / "project.godot").is_file():
        print(f"ERROR: repository root does not contain project.godot: {repo}")
        return 2
    if not template_dir.is_dir():
        print(f"ERROR: template directory is missing: {template_dir}")
        return 2
    if output_dir.exists():
        print(f"ERROR: slice already exists; refusing to overwrite: {output_dir}")
        return 2

    output_dir.mkdir(parents=True)
    replacements = {
        "{{SLICE_ID}}": args.slice_id,
        "{{TITLE}}": args.title.replace('"', "'"),
        "{{STORYBOARD_REF}}": args.storyboard_ref.replace('"', "'"),
    }

    for source in sorted(template_dir.glob("*.md")):
        content = source.read_text(encoding="utf-8")
        for marker, value in replacements.items():
            content = content.replace(marker, value)
        (output_dir / source.name).write_text(content, encoding="utf-8", newline="\n")

    print(f"Created experience slice: {output_dir}")
    return 0


if __name__ == "__main__":
    sys.exit(main())

