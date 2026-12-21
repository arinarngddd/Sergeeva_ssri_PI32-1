# Лабораторная работа № 3 — «Заметки пилота»

Событийная модель и MVVM. C# / .NET 10 LTS.

## Состав решения

- `PilotNotes.slnx` — решение Visual Studio.
- `PilotNotes.Core` — модель Note, общие правила, JSON-хранилище, RelayCommand и NotesViewModel.
- `NotesWinForms` — события формы, ручное обновление списка и состояния кнопок.
- `NotesMaui` — MVVM, Windows и Android.
- `NotesAvalonia` — MVVM с той же ViewModel, отдельное хранилище.
- `EventDemo` — небольшой пример события Click.
- `Checks` — консольные проверки без окна (1–19).
- `Data` — учебные JSON-копии, не загружаются автоматически.
- [Отчёт](REPORT.md) — описание, анализ и таблица проверок.

## Запуск

1. Установить Visual Studio 2026 и .NET 10 SDK, рабочие нагрузки .NET desktop development и .NET MAUI development, Android SDK/эмулятор.
2. Открыть `PilotNotes.slnx`, восстановить NuGet-пакеты. MAUI Controls — 10.0.101, Avalonia — 12.1.2.
3. Выбрать NotesWinForms запускаемым проектом и нажать F5. Аналогично NotesAvalonia.
4. Для NotesMaui выбрать Windows Machine, затем Android Emulator или устройство и F5.
5. Для автоматических проверок выбрать Checks и Ctrl+F5 либо в терминале выполнить:

```sh
dotnet run --project Checks/Checks.csproj
```

Проекты можно собирать по отдельности. Для MAUI нужны соответствующие workloads; остальные проекты от них не зависят.

## Проверка журнала

В каждом новом приложении вручную добавить:
- На учебном овале тормозить раньше.
- На спринте проверить давление шин.
- На учебном овале держать ровный газ.

По запросу ОВАЛ видны 2 из 3 записей. Сохранить при включённом поиске, перезапустить — должны восстановиться все 3. Удалить выбранную строку в отфильтрованном списке, сбросить поиск. При несохранённых изменениях загрузка запрещена.

Хранилища независимы: WinForms — LocalApplicationData/PilotNotes.WinForms/notes.json; MAUI — AppDataDirectory/notes.json; Avalonia — LocalApplicationData/PilotNotes.Avalonia/notes.json. Автоматического сохранения и синхронизации нет.

**Статус проверки:** в среде подготовки отсутствует .NET SDK, Windows и Android; сборка, запуск и снимки реальных экранов не подтверждены. Консольные проверки подготовлены для запуска в Visual Studio. Не заменяйте действительный запуск снимками-макетами.
