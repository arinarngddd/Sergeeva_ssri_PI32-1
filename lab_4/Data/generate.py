"""Regenerate the four training sources in a new directory."""
import sqlite3
from pathlib import Path
import sys

folder = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).parent
folder.mkdir(parents=True, exist_ok=True)
samples = [
    ("Анна", "Street", "Учебный овал", 94),
    ("Борис", "Sport", "Городское кольцо", 126),
    ("Анна", "Prototype", "Спринт", 73),
    ("Вера", "Street", "Учебный овал", 101),
    ("Глеб", "Sport", "Спринт", 80),
    ("Дина", "Prototype", "Городское кольцо", 118),
]
for name, repeats in [("Заезды", 20), ("Шесть заездов", 1), ("Пустой журнал", 0)]:
    path = folder / (name + ".db")
    if path.exists():
        raise FileExistsError(path)
    with sqlite3.connect(path) as db:
        db.execute("""CREATE TABLE RaceResults (
            Id INTEGER PRIMARY KEY, Driver TEXT NOT NULL, Car TEXT NOT NULL,
            Track TEXT NOT NULL, LapSeconds INTEGER NOT NULL CHECK(LapSeconds BETWEEN 30 AND 600)
        )""")
        db.executemany("INSERT INTO RaceResults VALUES (?, ?, ?, ?, ?)",
                       ((i, *row) for i, row in enumerate(samples * repeats, start=1)))
with (folder / "Нечитаемая база.db").open("x", encoding="utf-8") as f:
    f.write("Это учебный повреждённый источник, не SQLite.\n")
