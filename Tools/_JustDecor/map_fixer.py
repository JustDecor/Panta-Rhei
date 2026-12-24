#!/usr/bin/env python3
"""Helper for the _ERP maps (e.g. Resources/Maps/_ERP/Island.yml).

It automates the common fixes that are needed after an upstream merge:

1. ``--check``: list prototypes/tiles used by the map that are missing from
   ``Resources/Prototypes``.
2. ``--fix-actions``: remove stale map-init Action entities (children of
   HandheldLight items) from the map. They were saved by an older engine that
   did not persist ``ActionComponent.Container``, which makes the current
   server hit a debug assert during map init. Removing them lets the server
   recreate the actions correctly.
3. ``--floof PATH``: when a missing prototype exists in an older build
   (JustDecor/SS14-Floof), copy its definition into
   ``Resources/Prototypes/_Imported`` so it can be reviewed and adjusted.

Usage:
    python3 Tools/_JustDecor/map_fixer.py --check
    python3 Tools/_JustDecor/map_fixer.py --fix-actions
    python3 Tools/_JustDecor/map_fixer.py --check --floof /path/to/SS14-Floof
"""

from __future__ import annotations

import argparse
import os
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MAP_PATH = ROOT / "Resources" / "Maps" / "_ERP" / "Island.yml"
PROTO_DIR = ROOT / "Resources" / "Prototypes"
IMPORT_DIR = PROTO_DIR / "_Imported"


def map_prototypes(text: str) -> list[str]:
    return sorted(set(re.findall(r'^- proto:\s*"?([A-Za-z0-9_]+)"?\s*$', text, re.M)))


def collect_prototype_ids(proto_dir: Path) -> set[str]:
    ids: set[str] = set()
    for path in proto_dir.rglob("*.yml"):
        try:
            content = path.read_text(encoding="utf-8", errors="ignore")
        except OSError:
            continue
        ids.update(re.findall(r'^\s*id:\s*"?([A-Za-z0-9_]+)"?\s*$', content, re.M))
    return ids


def command_check(map_path: Path, floof: str | None) -> int:
    text = map_path.read_text(encoding="utf-8")
    used = map_prototypes(text)
    known = collect_prototype_ids(PROTO_DIR)

    missing = [proto for proto in used if proto not in known]
    if not missing:
        print("No missing prototypes in", map_path)
        return 0

    print(f"Missing prototypes ({len(missing)}):")
    floof_root = Path(floof) if floof else None
    floof_ids: set[str] = set()
    if floof_root:
        floof_ids = collect_prototype_ids(floof_root / "Resources" / "Prototypes")

    for proto in missing:
        note = ""
        if floof_root and proto in floof_ids:
            note = " (found in Floof build)"
        print(f"  - {proto}{note}")
    return 1


def command_fix_actions(map_path: Path) -> int:
    lines = map_path.read_text(encoding="utf-8").splitlines(keepends=True)

    # Find all serialized action entities (blocks like "- proto: ActionSomething").
    action_protos = [
        proto
        for proto in map_prototypes("".join(lines))
        if proto.startswith("Action")
    ]
    action_uids: set[str] = set()
    out: list[str] = []
    i = 0
    removed_entities = 0
    while i < len(lines):
        line = lines[i]
        match = re.match(r"^- proto:\s*(\S+)\s*$", line)
        if match and match.group(1) in action_protos:
            # Skip the whole "- proto: X" block (all following lines indented).
            i += 1
            while i < len(lines) and not lines[i].startswith("- proto:"):
                uid_match = re.match(r"^\s+- uid:\s*(\d+)\s*$", lines[i])
                if uid_match:
                    action_uids.add(uid_match.group(1))
                    removed_entities += 1
                i += 1
            continue
        out.append(line)
        i += 1

    if not action_uids:
        print("No serialized action entities found.")

    cleaned: list[str] = []
    i = 0
    removed_links = 0
    while i < len(out):
        line = out[i]
        # Remove "toggleActionEntity: <uid>" lines along with their HandheldLight type.
        toggle = re.match(r"^(\s*)toggleActionEntity:\s*(\d+)\s*$", line)
        if toggle and toggle.group(2) in action_uids:
            if cleaned and cleaned[-1].strip() == "- type: HandheldLight":
                cleaned.pop()
            i += 1
            removed_links += 1
            continue

        # Remove action uids from ContainerContainer action lists.
        ref = re.match(r"^(\s*)- (\d+)\s*$", line)
        if ref and ref.group(2) in action_uids:
            removed_links += 1
            i += 1
            continue

        cleaned.append(line)
        i += 1

    # Empty "ents:" (no list value) deserializes as null and is rejected by the
    # engine, so turn it into an explicit empty list.
    normalized: list[str] = []
    for idx, line in enumerate(cleaned):
        match = re.match(r"^(\s*)ents:\s*$", line)
        if match:
            current_indent = len(match.group(1))
            next_line = next((l for l in cleaned[idx + 1:] if l.strip()), "")
            next_indent = len(next_line) - len(next_line.lstrip())
            next_stripped = next_line.lstrip()
            is_list_item = next_stripped.startswith("- ") and next_indent >= current_indent
            if not is_list_item:
                line = f"{match.group(1)}ents: []\n"
        normalized.append(line)

    map_path.write_text("".join(normalized), encoding="utf-8")
    print(
        f"Removed {removed_entities} serialized action entities and "
        f"{removed_links} stale references from {map_path}"
    )
    return 0


def command_copy_from_floof(map_path: Path, floof: str, import_all: bool = False) -> int:
    """Copy missing entity prototypes from a Floof checkout into _Imported."""
    floof_root = Path(floof)
    text = map_path.read_text(encoding="utf-8")
    used = set(map_prototypes(text))
    known = collect_prototype_ids(PROTO_DIR)
    missing = sorted(used - known)
    if not missing:
        print("No missing prototypes to import.")
        return 0

    sources: dict[str, list[str]] = {}
    for path in (floof_root / "Resources" / "Prototypes").rglob("*.yml"):
        content = path.read_text(encoding="utf-8", errors="ignore")
        for m in re.finditer(r"^-\s*type:\s*entity\s*$", content, re.M):
            start = m.start()
            nxt = re.search(r"^-\s*type:\s*", content[m.end():], re.M)
            block = content[start: m.end() + nxt.start()] if nxt else content[start:]
            id_match = re.search(r"^\s*id:\s*\"?([A-Za-z0-9_]+)\"?\s*$", block, re.M)
            if not id_match:
                continue
            pid = id_match.group(1)
            if pid in missing:
                sources[pid] = block.rstrip() + "\n"

    to_import = list(missing) if import_all else missing
    imported = [p for p in to_import if p in sources]
    if not imported:
        print("None of the missing prototypes exist in the Floof checkout.")
        return 1

    IMPORT_DIR.mkdir(parents=True, exist_ok=True)
    target = IMPORT_DIR / "from_floof.yml"
    existing = target.read_text(encoding="utf-8") if target.exists() else ""
    added = []
    with target.open("a", encoding="utf-8") as handle:
        if not existing:
            handle.write("# Prototypes copied from JustDecor/SS14-Floof by Tools/_JustDecor/map_fixer.py\n")
        elif not existing.endswith("\n"):
            handle.write("\n")
        for pid in imported:
            if re.search(rf'^\s*id:\s*"?{re.escape(pid)}"?\s*$', existing, re.M):
                continue
            handle.write("\n" + sources[pid])
            added.append(pid)

    print("Imported:", ", ".join(added) if added else "nothing new")
    still_missing = sorted(set(missing) - set(imported))
    if still_missing:
        print("Still missing:", ", ".join(still_missing))
        return 1
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--map", default=str(MAP_PATH), help="Path to the map file")
    parser.add_argument("--check", action="store_true", help="Report missing prototypes")
    parser.add_argument("--fix-actions", action="store_true", help="Remove stale Action entities")
    parser.add_argument("--floof", help="Path to a JustDecor/SS14-Floof checkout")
    parser.add_argument("--import", dest="do_import", action="store_true", help="Import missing prototypes from Floof")
    args = parser.parse_args()

    map_path = Path(args.map)
    if not map_path.is_absolute():
        map_path = ROOT / map_path
    if not map_path.exists():
        print("Map not found:", map_path, file=sys.stderr)
        return 2

    status = 0
    if args.fix_actions:
        status |= command_fix_actions(map_path)
    if args.check:
        status |= command_check(map_path, args.floof)
    if args.do_import and args.floof:
        status |= command_copy_from_floof(map_path, args.floof)
    if not (args.check or args.fix_actions or args.do_import):
        parser.print_help()
        return 2
    return status


if __name__ == "__main__":
    raise SystemExit(main())
