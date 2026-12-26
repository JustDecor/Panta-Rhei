#!/usr/bin/env python3
"""Check and repair _ERP maps such as Resources/Maps/_ERP/Island.yml."""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MAP_PATH = ROOT / "Resources" / "Maps" / "_ERP" / "Island.yml"
PROTO_DIR = ROOT / "Resources" / "Prototypes"
IMPORT_DIR = PROTO_DIR / "_Imported"

PROTO_RE = re.compile(r'^- proto:\s*"?([A-Za-z0-9_]+)"?\s*$', re.M)
ID_RE = re.compile(r'^[ \t]*id:[ \t]*"?([A-Za-z0-9_]+)"?[ \t]*$', re.M)


def map_prototypes(text: str) -> list[str]:
    return sorted(set(PROTO_RE.findall(text)))


def prototype_ids(proto_dir: Path) -> set[str]:
    ids: set[str] = set()
    for path in proto_dir.rglob("*.yml"):
        try:
            ids.update(ID_RE.findall(path.read_text(encoding="utf-8", errors="ignore")))
        except OSError:
            pass
    return ids


def command_check(map_path: Path, floof: Path | None) -> int:
    known = prototype_ids(PROTO_DIR)
    missing = [p for p in map_prototypes(map_path.read_text(encoding="utf-8")) if p not in known]
    if not missing:
        print("No missing prototypes in", map_path)
        return 0

    floof_ids = prototype_ids(floof / "Resources" / "Prototypes") if floof else set()
    print(f"Missing prototypes ({len(missing)}):")
    for proto in missing:
        note = " (found in Floof build)" if proto in floof_ids else ""
        print(f"  - {proto}{note}")
    return 1


def command_fix_actions(map_path: Path) -> int:
    lines = map_path.read_text(encoding="utf-8").splitlines(keepends=True)

    # Drop whole "- proto: ActionSomething" blocks and remember their UIDs.
    action_uids: set[str] = set()
    kept: list[str] = []
    skipping = False
    for line in lines:
        if line.startswith("- proto:"):
            proto = PROTO_RE.match(line)
            skipping = bool(proto and proto.group(1).startswith("Action"))
        if skipping:
            uid = re.match(r"^\s+- uid:\s*(\d+)\s*$", line)
            if uid:
                action_uids.add(uid.group(1))
            continue
        kept.append(line)

    if not action_uids:
        print("No serialized action entities found.")
        return 0

    # Remove references to those UIDs, including the now-empty HandheldLight type.
    cleaned: list[str] = []
    removed_links = 0
    for line in kept:
        toggle = re.match(r"^\s*toggleActionEntity:\s*(\d+)\s*$", line)
        if toggle and toggle.group(1) in action_uids:
            if cleaned and cleaned[-1].strip() == "- type: HandheldLight":
                cleaned.pop()
            removed_links += 1
            continue
        ref = re.match(r"^\s*- (\d+)\s*$", line)
        if ref and ref.group(1) in action_uids:
            removed_links += 1
            continue
        cleaned.append(line)

    # YAML "ents:" with no items is null, which the engine rejects.
    out: list[str] = []
    for idx, line in enumerate(cleaned):
        match = re.match(r"^(\s*)ents:\s*$", line)
        if match:
            indent = len(match.group(1))
            nxt = next((l for l in cleaned[idx + 1:] if l.strip()), "")
            nxt_indent = len(nxt) - len(nxt.lstrip())
            if not (nxt.lstrip().startswith("- ") and nxt_indent >= indent):
                line = f"{match.group(1)}ents: []\n"
        out.append(line)

    map_path.write_text("".join(out), encoding="utf-8")
    print(
        f"Removed {len(action_uids)} action entities and "
        f"{removed_links} stale references from {map_path}"
    )
    return 0


def entity_blocks(text: str) -> dict[str, str]:
    """Return entity prototype blocks keyed by id."""
    blocks: dict[str, str] = {}
    starts = [m.start() for m in re.finditer(r"^-\s*type:\s*", text, re.M)]
    for i, start in enumerate(starts):
        end = starts[i + 1] if i + 1 < len(starts) else len(text)
        chunk = text[start:end]
        if not re.match(r"^-\s*type:\s*entity\s*$", chunk, re.M):
            continue
        id_match = re.search(r'^[ \t]*id:[ \t]*"?([A-Za-z0-9_]+)"?[ \t]*$', chunk, re.M)
        if id_match:
            blocks[id_match.group(1)] = chunk.rstrip() + "\n"
    return blocks


def command_import(map_path: Path, floof: Path) -> int:
    known = prototype_ids(PROTO_DIR)
    missing = [p for p in map_prototypes(map_path.read_text(encoding="utf-8")) if p not in known]
    if not missing:
        print("No missing prototypes to import.")
        return 0

    sources: dict[str, str] = {}
    for path in (floof / "Resources" / "Prototypes").rglob("*.yml"):
        try:
            blocks = entity_blocks(path.read_text(encoding="utf-8", errors="ignore"))
        except OSError:
            continue
        for pid in missing:
            if pid in blocks:
                sources[pid] = blocks[pid]

    imported = [pid for pid in missing if pid in sources]
    if not imported:
        print("None of the missing prototypes exist in the Floof checkout.")
        return 1

    IMPORT_DIR.mkdir(parents=True, exist_ok=True)
    target = IMPORT_DIR / "from_floof.yml"
    existing = target.read_text(encoding="utf-8") if target.exists() else ""
    added: list[str] = []
    with target.open("a", encoding="utf-8") as handle:
        if not existing:
            handle.write("# Prototypes copied from JustDecor/SS14-Floof by map_fixer.py\n")
        elif not existing.endswith("\n"):
            handle.write("\n")
        for pid in imported:
            if re.search(rf'^[ \t]*id:[ \t]*"?{re.escape(pid)}"?[ \t]*$', existing, re.M):
                continue
            handle.write("\n" + sources[pid])
            added.append(pid)

    print("Imported:", ", ".join(added) if added else "nothing new")
    still_missing = [pid for pid in missing if pid not in sources]
    if still_missing:
        print("Still missing:", ", ".join(still_missing))
        return 1
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--map", default=str(MAP_PATH), help="Path to the map file")
    parser.add_argument("--check", action="store_true", help="Report missing prototypes")
    parser.add_argument("--fix-actions", action="store_true", help="Remove stale Action entities")
    parser.add_argument("--import", dest="do_import", action="store_true",
                        help="Import missing prototypes from a Floof checkout")
    parser.add_argument("--floof", type=Path, help="Path to a JustDecor/SS14-Floof checkout")
    args = parser.parse_args()

    if not (args.check or args.fix_actions or args.do_import):
        parser.print_help()
        return 2
    if args.do_import and not args.floof:
        parser.error("--import requires --floof PATH")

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
    if args.do_import:
        status |= command_import(map_path, args.floof)
    return status


if __name__ == "__main__":
    raise SystemExit(main())
