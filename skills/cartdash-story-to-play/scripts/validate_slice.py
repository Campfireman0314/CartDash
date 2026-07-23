#!/usr/bin/env python3
"""Validate the structure and traceability skeleton of an experience slice."""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path


REQUIRED_FILES = {
    "experience-brief.md": [
        "# Experience Brief",
        "## Source Boundary",
        "## Dramatic Pressure",
        "## What The Player May Protect",
        "## Situation After",
    ],
    "traceability-matrix.md": ["# Traceability Matrix"],
    "mechanic-contract.md": [
        "# Mechanic Contract",
        "## Perception-Action Loop",
        "## Mechanics And State",
        "## Failure And Recovery",
    ],
    "visual-audio-cue-sheet.md": [
        "# Visual And Audio Cue Sheet",
        "## Visual Cues",
        "## Audio Cues",
        "## Camera And Composition",
    ],
    "implementation-slice.md": [
        "# Implementation Slice",
        "## Repository Evidence Inspected",
        "## Godot / FMOD Mapping",
        "## Ordered Tasks",
        "## Evidence Plan",
    ],
    "gate-report.md": ["# Gate Report", "## Decision", "## Gate Checklist"],
}

FRONTMATTER_FIELDS = ("slice_id", "title", "storyboard_ref", "status")
PLACEHOLDER_PATTERN = re.compile(r"\{\{[^}]+\}\}")
ID_PATTERNS = {
    "BEAT": re.compile(r"\bBEAT-\d{2}\b"),
    "MECH": re.compile(r"\bMECH-\d{2}\b"),
    "VIS": re.compile(r"\bVIS-\d{2}\b"),
    "AUD": re.compile(r"\bAUD-\d{2}\b"),
    "IMPL": re.compile(r"\bIMPL-\d{2}\b"),
    "EVID": re.compile(r"\bEVID-\d{2}\b"),
}

OWNING_FILES = {
    "BEAT": "traceability-matrix.md",
    "MECH": "mechanic-contract.md",
    "VIS": "visual-audio-cue-sheet.md",
    "AUD": "visual-audio-cue-sheet.md",
    "IMPL": "implementation-slice.md",
    "EVID": "implementation-slice.md",
}


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("slice_dir", type=Path, help="Path to an experience slice directory")
    parser.add_argument(
        "--strict",
        action="store_true",
        help="Require no TBD/TODO markers and a PASS gate decision",
    )
    return parser.parse_args()


def frontmatter_value(content: str, field: str) -> str | None:
    match = re.search(rf'^\s*{re.escape(field)}:\s*["\']?([^"\'\n]+)', content, re.MULTILINE)
    return match.group(1).strip() if match else None


def ids_in(content: str, prefix: str) -> set[str]:
    return set(ID_PATTERNS[prefix].findall(content))


def markdown_data_rows(content: str, prefix: str) -> list[str]:
    pattern = re.compile(rf"^\|\s*{re.escape(prefix)}-\d{{2}}\s*\|.*$", re.MULTILINE)
    return pattern.findall(content)


def main() -> int:
    args = parse_args()
    slice_dir = args.slice_dir.resolve()
    errors: list[str] = []
    warnings: list[str] = []
    contents: dict[str, str] = {}
    slice_ids: set[str] = set()

    if not slice_dir.is_dir():
        print(f"ERROR: slice directory does not exist: {slice_dir}")
        return 2

    for filename, headings in REQUIRED_FILES.items():
        path = slice_dir / filename
        if not path.is_file():
            errors.append(f"Missing required file: {filename}")
            continue
        content = path.read_text(encoding="utf-8")
        contents[filename] = content

        for heading in headings:
            if heading not in content:
                errors.append(f"{filename}: missing heading '{heading}'")
        for field in FRONTMATTER_FIELDS:
            value = frontmatter_value(content, field)
            if not value:
                errors.append(f"{filename}: missing frontmatter field '{field}'")
            elif field == "slice_id":
                slice_ids.add(value)
        if PLACEHOLDER_PATTERN.search(content):
            errors.append(f"{filename}: contains unreplaced template placeholders")
        if args.strict and re.search(r"\b(?:TBD|TODO)\b", content, re.IGNORECASE):
            errors.append(f"{filename}: strict mode forbids TBD/TODO markers")

    if len(slice_ids) > 1:
        errors.append(f"Inconsistent slice_id values: {', '.join(sorted(slice_ids))}")

    combined = "\n".join(contents.values())
    for prefix, pattern in ID_PATTERNS.items():
        if not pattern.search(combined):
            errors.append(f"No {prefix}-## identifier found in package")

    matrix = contents.get("traceability-matrix.md", "")
    if not re.search(r"^\|\s*BEAT-\d{2}\s*\|", matrix, re.MULTILINE):
        errors.append("traceability-matrix.md: no populated BEAT row found")

    if args.strict:
        matrix_ids = {prefix: ids_in(matrix, prefix) for prefix in ID_PATTERNS}
        for prefix, referenced in matrix_ids.items():
            owner = OWNING_FILES[prefix]
            defined = ids_in(contents.get(owner, ""), prefix)
            missing = referenced - defined
            if missing:
                errors.append(
                    f"{owner}: missing definitions referenced by matrix: {', '.join(sorted(missing))}"
                )

        for row in markdown_data_rows(matrix, "BEAT"):
            beat = ID_PATTERNS["BEAT"].search(row).group(0)
            for prefix in ("MECH", "VIS", "AUD", "IMPL", "EVID"):
                if not ID_PATTERNS[prefix].search(row):
                    errors.append(f"traceability-matrix.md: {beat} does not link a {prefix} ID")

        cue_sheet = contents.get("visual-audio-cue-sheet.md", "")
        visual_header = (
            "| Visual ID | Triggering state | Visible staging or change | Entry / exit | "
            "Persistence | Narrow / wide failure cases | Proposed owner | Evidence IDs |"
        )
        audio_header = (
            "| Audio ID | Triggering state | Source / event / layer | Parameters | "
            "Transition / stop | Persistence | Masking priority | Proposed owner | Evidence IDs |"
        )
        if visual_header not in cue_sheet:
            errors.append("visual-audio-cue-sheet.md: strict visual cue schema is incomplete")
        if audio_header not in cue_sheet:
            errors.append("visual-audio-cue-sheet.md: strict audio cue schema is incomplete")
        for row in markdown_data_rows(cue_sheet, "VIS"):
            if not ID_PATTERNS["EVID"].search(row):
                errors.append("visual-audio-cue-sheet.md: visual cue lacks evidence ID")
        for row in markdown_data_rows(cue_sheet, "AUD"):
            if not ID_PATTERNS["EVID"].search(row):
                errors.append("visual-audio-cue-sheet.md: audio cue lacks evidence ID")

        implementation = contents.get("implementation-slice.md", "")
        ordered_tasks = implementation
        if "## Ordered Tasks" in implementation:
            ordered_tasks = implementation.split("## Ordered Tasks", 1)[1]
            ordered_tasks = ordered_tasks.split("## Evidence Plan", 1)[0]
        seen_tasks: set[str] = set()
        for row in markdown_data_rows(ordered_tasks, "IMPL"):
            cells = [cell.strip() for cell in row.strip().strip("|").split("|")]
            task_id = cells[0]
            dependencies = set(ID_PATTERNS["IMPL"].findall(cells[1] if len(cells) > 1 else ""))
            missing_dependencies = dependencies - seen_tasks
            if missing_dependencies:
                errors.append(
                    f"implementation-slice.md: {task_id} appears before dependencies: "
                    f"{', '.join(sorted(missing_dependencies))}"
                )
            affected_paths = cells[2] if len(cells) > 2 else ""
            if "/" not in affected_paths and "\\" not in affected_paths:
                errors.append(
                    f"implementation-slice.md: {task_id} must name concrete affected paths"
                )
            seen_tasks.add(task_id)

    gate = contents.get("gate-report.md", "")
    if args.strict:
        decision_match = re.search(r"## Decision\s+\n+\s*(PASS|REVISE|BLOCKED)\b", gate)
        if not decision_match:
            errors.append("gate-report.md: strict mode requires a valid gate decision")
        elif decision_match.group(1) != "PASS":
            errors.append("gate-report.md: strict mode requires PASS")
    elif re.search(r"\b(?:TBD|TODO)\b", combined, re.IGNORECASE):
        warnings.append("Draft markers remain; use --strict only when implementation-ready.")

    for warning in warnings:
        print(f"WARNING: {warning}")
    for error in errors:
        print(f"ERROR: {error}")

    if errors:
        print(f"Validation failed with {len(errors)} error(s).")
        return 1

    print(f"Validation passed: {slice_dir}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
