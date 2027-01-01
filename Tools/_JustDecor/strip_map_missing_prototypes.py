#!/usr/bin/env python3
"""
Генерує stripped версію мапи Tools/_JustDecor/Missions_old.yml, видаляючи усі entity
з прототипами, яких немає в поточному репозиторії (Resources/Prototypes).
Результат записується в _JustDecor/Missions.yml.

Використання:
    python3 Tools/_JustDecor/strip_map_missing_prototypes.py
"""

from __future__ import annotations

import glob
import re
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[2]  # Tools/_JustDecor -> repo root
MAP_PATH = REPO_ROOT / "Tools" / "_JustDecor" / "Missions_old.yml"
OUT_PATH = REPO_ROOT / "Resources" / "Maps" / "_JustDecor" / "Missions.yml"
PROTOTYPES_GLOB = REPO_ROOT / "Resources" / "Prototypes" / "**" / "*.yml"


def collect_available_prototypes() -> set[str]:
    """Збирає всі prototype id з Resources/Prototypes/**/*.yml"""
    available: set[str] = set()
    # Шукаємо id: <proto> на початку рядка (з можливим відступом)
    proto_re = re.compile(r"^\s+id:\s*([A-Za-z0-9_]+)", re.MULTILINE)
    for path in glob.glob(str(PROTOTYPES_GLOB), recursive=True):
        try:
            with open(path, encoding="utf-8") as fh:
                content = fh.read()
        except Exception:
            continue
        for match in proto_re.finditer(content):
            available.add(match.group(1))
    return available


def strip_map(available: set[str], map_text: str) -> tuple[str, int, int]:
    """
    Видаляє з мапи усі блоки `proto: X` де X не в available.
    Повертає (новий_текст, кількість_залишених_блоків, кількість_видалених_блоків).
    """
    # Розділяємо на блоки, кожен починається з '- proto: ' або 'proto: ' (перший блок без '-')
    # Структура мапи:
    # entities:
    # - proto: Foo
    #   entities:
    #   - uid: 1
    #     ...
    # - proto: Bar
    #   entities:
    #   ...

    # Знаходимо всі початки блоків proto
    block_start_re = re.compile(r"^(?:- )?proto:\s*([A-Za-z0-9_]+)\s*$", re.MULTILINE)

    matches = list(block_start_re.finditer(map_text))
    if not matches:
        return map_text, 0, 0

    kept_blocks: list[str] = []
    removed_count = 0
    kept_count = 0

    for i, match in enumerate(matches):
        proto_name = match.group(1)
        start = match.start()
        # Кінець поточного блоку — початок наступного або кінець файлу
        end = matches[i + 1].start() if i + 1 < len(matches) else len(map_text)
        block_text = map_text[start:end]

        if proto_name in available:
            kept_blocks.append(block_text)
            kept_count += 1
        else:
            removed_count += 1

    # Тепер потрібно відтворити текст. Блоки ідуть послідовно, між ними може бути
    # порожній рядок або інший текст. Найпростіше — rebuilt з попереднього тексту.
    # Знайдемо частину перед першим блоком і після останнього.
    first_start = matches[0].start()
    prefix = map_text[:first_start]
    # Останній блок уже включає весь текст до кінця файлу, тому suffix порожній.
    suffix = ""

    # Підключаємо блоки з порожнім рядком між ними
    new_middle = "\n".join(kept_blocks)
    new_text = prefix + new_middle + suffix

    return new_text, kept_count, removed_count


def main() -> None:
    available = collect_available_prototypes()
    print(f"Available prototypes in repo: {len(available)}")

    with open(MAP_PATH, encoding="utf-8") as fh:
        map_text = fh.read()

    new_text, kept, removed = strip_map(available, map_text)
    print(f"Map proto blocks kept: {kept}, removed: {removed}")

    with open(OUT_PATH, "w", encoding="utf-8") as fh:
        fh.write(new_text)

    print(f"Written stripped map to: {OUT_PATH}")


if __name__ == "__main__":
    main()
