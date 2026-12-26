# Tools/_JustDecor

Скрипти для обслуговування контенту Panta-Rhei.

## Правила для скриптів

- Кожен скрипт лежить у цій папці.
- Шляхи до файлів репозиторію рахуються від кореня проєкту:
  `ROOT = Path(__file__).resolve().parents[2]`.
- Скрипт має підтримувати `--help` і не змінювати файли без явного прапорця
  (наприклад, `--fix-actions`, `--import`).
- Для запуску достатньо Python 3.10+ зі стандартної бібліотеки.
  Зовнішні пакети не потрібні.
- Кожен новий скрипт треба описати в цьому README.

## map_fixer.py

Перевіряє та виправляє мапи `_ERP`, зокрема
`Resources/Maps/_ERP/Island.yml`.

### Перевірка відсутніх прототипів

```bash
python3 Tools/_JustDecor/map_fixer.py --check
```

Виводить прототипи, яких немає в `Resources/Prototypes`. Якщо передати
`--floof PATH`, скрипт також позначить прототипи, що є в старій збірці
`JustDecor/SS14-Floof`. Код виходу `0` — усе знайдено, `1` — є відсутні.

### Виправлення застарілих action-сутностей

```bash
python3 Tools/_JustDecor/map_fixer.py --fix-actions
```

Видаляє з мапи збережені сутності `Action*` та посилання на них.
Це прибирає помилку `EnsureAction` під час ініціалізації мапи: сервер
сам створює ці дії заново. Також замінює порожні `ents:` на `ents: []`.

### Імпорт прототипів зі старої збірки

```bash
git clone --depth 1 https://github.com/JustDecor/SS14-Floof /tmp/floof
python3 Tools/_JustDecor/map_fixer.py --import --floof /tmp/floof
```

Копіює відсутні визначення сутностей у
`Resources/Prototypes/_Imported/from_floof.yml`. Після імпорту перевірте
файл: текстури й інші ресурси треба перенести окремо.

### Типовий порядок дій

```bash
python3 Tools/_JustDecor/map_fixer.py --fix-actions --check --floof /tmp/floof
```

Після змін запустіть сервер і перевірте лог на `[ERRO]` та `[FATL]`.
