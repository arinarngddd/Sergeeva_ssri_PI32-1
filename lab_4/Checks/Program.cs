using RaceData;
using Microsoft.Data.Sqlite;
using System.Text.Json;

var transfer = new RaceTransfer();
string data = Path.Combine(AppContext.BaseDirectory, "Data");
string big = Path.Combine(data, "Заезды.db");
string small = Path.Combine(data, "Шесть заездов.db");
string empty = Path.Combine(data, "Пустой журнал.db");
string broken = Path.Combine(data, "Нечитаемая база.db");
string folder = Path.Combine(Path.GetTempPath(), "RaceLogChecks-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(folder);
string target = Path.Combine(folder, "copy.json");
int passed = 0, failed = 0;

void Assert(bool condition)
{
    if (!condition) throw new Exception("Условие не выполнено.");
}
async Task Check(string name, Func<Task> test)
{
    try { await test(); Console.WriteLine("OK: " + name); passed++; }
    catch (Exception ex) { Console.WriteLine("FAIL: " + name + " — " + ex.Message); failed++; }
}
async Task Throws<T>(Func<Task> action) where T : Exception
{
    try { await action(); }
    catch (T) { return; }
    throw new Exception($"Ожидалось исключение {typeof(T).Name}.");
}
Task<List<RaceResult>> Load(string path, IProgress<WorkProgress>? progress = null, CancellationToken token = default, bool slow = false) =>
    transfer.LoadAsync(path, slow, progress ?? new InlineProgress(_ => { }), token);
Task<int> Export(string path, string destination, IProgress<WorkProgress>? progress = null, CancellationToken token = default, bool slow = false) =>
    transfer.ExportAsync(path, destination, slow, progress ?? new InlineProgress(_ => { }), token);
List<RaceResult> ReadCopy() => JsonSerializer.Deserialize<List<RaceResult>>(File.ReadAllText(target))!;
async Task CancellationAt(string path, int done)
{
    using var cts = new CancellationTokenSource();
    await Throws<OperationCanceledException>(() => Load(path, new InlineProgress(p =>
    {
        if (p.Done >= done) cts.Cancel();
    }), cts.Token, true));
}
string BadDatabase(long id, string driver, string car, string track, int seconds)
{
    string path = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".db");
    using var db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
    db.Open();
    using var cmd = db.CreateCommand();
    cmd.CommandText = "CREATE TABLE RaceResults (Id INTEGER, Driver TEXT, Car TEXT, Track TEXT, LapSeconds INTEGER)";
    cmd.ExecuteNonQuery();
    cmd.CommandText = "INSERT INTO RaceResults VALUES ($id,$driver,$car,$track,$seconds)";
    cmd.Parameters.AddWithValue("$id", id);
    cmd.Parameters.AddWithValue("$driver", driver);
    cmd.Parameters.AddWithValue("$car", car);
    cmd.Parameters.AddWithValue("$track", track);
    cmd.Parameters.AddWithValue("$seconds", seconds);
    cmd.ExecuteNonQuery();
    return path;
}

try
{
    await Check("1. Полный источник: 120 записей", async () => Assert((await Load(big)).Count == 120));
    await Check("2. Порядок Id", async () => Assert((await Load(big)).Select(r => r.Id).SequenceEqual(Enumerable.Range(1, 120).Select(i => (long)i))));
    await Check("3. Шесть заездов, первая Анна 94", async () =>
    {
        var rows = await Load(small);
        Assert(rows.Count == 6 && rows[0].Driver == "Анна" && rows[0].LapSeconds == 94);
    });
    await Check("4. Три трассы по 40 строк", async () =>
    {
        var rows = await Load(big);
        Assert(RaceRules.Tracks.All(t => RaceQuery.Apply(rows, t).Count == 40) && RaceQuery.Apply(rows, "Все трассы").Count == 120);
    });
    await Check("5. Фильтр не меняет список", async () =>
    {
        var rows = await Load(big);
        var filtered = RaceQuery.Apply(rows, "Спринт");
        filtered.Clear();
        Assert(rows.Count == 120);
    });
    await Check("6. Прогресс чтения от 0 до 120", async () =>
    {
        var updates = new List<WorkProgress>();
        await Load(big, new InlineProgress(updates.Add));
        Assert(updates.Select(p => p.Done).SequenceEqual(Enumerable.Range(0, 121)) &&
            updates.All(p => p.Total == 120 && p.Stage == WorkProgress.Reading) && updates.Last().Percent == 100);
    });
    await Check("7. Процент без деления на ноль", () =>
    {
        Assert(new WorkProgress("Чтение", 0, 0).Percent == 0 &&
            new WorkProgress("Чтение", 1, 3).Percent == 33 &&
            new WorkProgress("Чтение", int.MaxValue, int.MaxValue).Percent == 100);
        return Task.CompletedTask;
    });
    await Check("8. Отмена до старта", async () =>
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Throws<OperationCanceledException>(() => Load(big, token: cts.Token));
    });
    await Check("9. Отмена в начале чтения", () => CancellationAt(big, 0));
    await Check("10. Отмена после нескольких строк", () => CancellationAt(big, 3));
    await Check("11. Новый запуск после отмены", async () => Assert((await Load(small)).Count == 6));
    await Check("12. Пустая база", async () => Assert((await Load(empty)).Count == 0));
    await Check("13. Повреждённая база", () => Throws<SqliteException>(() => Load(broken)));
    await Check("14. Отсутствующий источник не создаётся", async () =>
    {
        string missing = Path.Combine(folder, "missing.db");
        await Throws<FileNotFoundException>(() => Load(missing));
        Assert(!File.Exists(missing));
    });
    await Check("15. Id должен быть положительным", () =>
        Throws<InvalidDataException>(() => Load(BadDatabase(0, "Анна", "Street", "Спринт", 94))));
    await Check("16. Пустой пилот", () =>
        Throws<ArgumentException>(() => Load(BadDatabase(1, " ", "Street", "Спринт", 94))));
    await Check("17. Недопустимый автомобиль", () =>
        Throws<ArgumentException>(() => Load(BadDatabase(1, "Анна", "Unknown", "Спринт", 94))));
    await Check("18. Недопустимая трасса", () =>
        Throws<ArgumentException>(() => Load(BadDatabase(1, "Анна", "Street", "Unknown", 94))));
    await Check("19. Границы секунд", async () =>
    {
        await Throws<ArgumentException>(() => Load(BadDatabase(1, "Анна", "Street", "Спринт", 29)));
        await Throws<ArgumentException>(() => Load(BadDatabase(1, "Анна", "Street", "Спринт", 601)));
        Assert((await Load(BadDatabase(1, "Анна", "Street", "Спринт", 30)))[0].LapSeconds == 30);
        Assert((await Load(BadDatabase(1, "Анна", "Street", "Спринт", 600)))[0].LapSeconds == 600);
    });
    await Check("20. Экспорт полного источника при фильтре", async () =>
    {
        var shown = RaceQuery.Apply(await Load(big), "Спринт");
        Assert(shown.Count == 40 && await Export(big, target) == 120 && ReadCopy().Count == 120);
    });
    await Check("21. Экспорт другой выбранной базы", async () =>
    {
        var shown = await Load(big);
        Assert(await Export(small, target) == 6 && ReadCopy().Count == 6 && shown.Count == 120);
    });
    await Check("22. Стадия записи и целое число в JSON", async () =>
    {
        var updates = new List<WorkProgress>();
        await Export(small, target, new InlineProgress(updates.Add));
        Assert(updates.Last().Stage == WorkProgress.Writing && updates.Last().Total == 0);
        using var doc = JsonDocument.Parse(File.ReadAllText(target));
        Assert(doc.RootElement[0].GetProperty("LapSeconds").GetInt32() == 94);
    });
    await Check("23. Отменённый экспорт оставляет старую копию", async () =>
    {
        await Export(small, target);
        string previous = File.ReadAllText(target);
        using var cts = new CancellationTokenSource();
        await Throws<OperationCanceledException>(() => Export(big, target,
            new InlineProgress(p => { if (p.Done >= 3) cts.Cancel(); }), cts.Token, true));
        Assert(File.ReadAllText(target) == previous);
    });
    await Check("24. Отмена на стадии записи", async () =>
    {
        string previous = File.ReadAllText(target);
        var before = Directory.GetFiles(folder).Order().ToArray();
        using var cts = new CancellationTokenSource();
        await Throws<OperationCanceledException>(() => Export(big, target,
            new InlineProgress(p => { if (p.Stage == WorkProgress.Writing) cts.Cancel(); }), cts.Token));
        Assert(File.ReadAllText(target) == previous && Directory.GetFiles(folder).Order().SequenceEqual(before));
    });
    await Check("25. Отказ чтения не меняет копию", async () =>
    {
        string previous = File.ReadAllText(target);
        await Throws<SqliteException>(() => Export(broken, target));
        Assert(File.ReadAllText(target) == previous);
    });
    await Check("26. Пустой экспорт — []", async () => Assert(await Export(empty, target) == 0 && ReadCopy().Count == 0));
    await Check("27. Защита пути и исходной базы", async () =>
    {
        byte[] before = File.ReadAllBytes(small);
        await Throws<InvalidOperationException>(() => Export(small, Path.Combine(data, ".", "Шесть заездов.db")));
        Assert(before.SequenceEqual(File.ReadAllBytes(small)) && (await Load(small)).Count == 6);
    });
    await Check("28. Недоступное назначение и отсутствие временных файлов", async () =>
    {
        var before = Directory.GetFiles(folder).Order().ToArray();
        await Throws<DirectoryNotFoundException>(() => Export(small, Path.Combine(folder, "missing", "copy.json")));
        try { await Export(small, folder); throw new Exception("Ожидался отказ записи в каталог."); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        Assert(Directory.GetFiles(folder).Order().SequenceEqual(before));
    });
}
finally
{
    Directory.Delete(folder, recursive: true);
}
Console.WriteLine($"Успешно: {passed}. Ошибок: {failed}.");
return failed == 0 ? 0 : 1;

sealed class InlineProgress(Action<WorkProgress> report) : IProgress<WorkProgress>
{
    public void Report(WorkProgress value) => report(value);
}
