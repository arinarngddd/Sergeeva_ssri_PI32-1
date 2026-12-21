using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace RaceData;

public sealed class RaceTransfer
{
    public Task<List<RaceResult>> LoadAsync(string sourcePath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        // SQLite работает синхронно: весь сеанс чтения начинается в пуле потоков.
        return Task.Run(() => ReadAsync(sourcePath, slowMode, progress, token), token);
    }

    private static async Task<List<RaceResult>> ReadAsync(string sourcePath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("Источник SQLite не найден.", sourcePath);

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = sourcePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };
        using var connection = new SqliteConnection(builder.ToString());
        connection.Open();
        using var transaction = connection.BeginTransaction(deferred: true);

        using var countCommand = connection.CreateCommand();
        countCommand.Transaction = transaction;
        countCommand.CommandText = "SELECT COUNT(*) FROM RaceResults";
        int total = checked((int)(long)countCommand.ExecuteScalar()!);
        progress.Report(new WorkProgress(WorkProgress.Reading, 0, total));
        token.ThrowIfCancellationRequested();

        using var selectCommand = connection.CreateCommand();
        selectCommand.Transaction = transaction;
        selectCommand.CommandText = """
            SELECT Id, Driver, Car, Track, LapSeconds
            FROM RaceResults ORDER BY Id
            """;

        var rows = new List<RaceResult>();
        var ids = new HashSet<long>();
        using (var reader = selectCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                token.ThrowIfCancellationRequested();
                if (slowMode) await Task.Delay(50, token).ConfigureAwait(false);
                var row = new RaceResult
                {
                    Id = reader.GetInt64(0),
                    Driver = reader.GetString(1),
                    Car = reader.GetString(2),
                    Track = reader.GetString(3),
                    LapSeconds = checked((int)reader.GetInt64(4))
                };
                if (row.Id <= 0 || !ids.Add(row.Id))
                    throw new InvalidDataException("Некорректный или повторяющийся Id.");
                RaceRules.Validate(row);
                rows.Add(row);
                progress.Report(new WorkProgress(WorkProgress.Reading, rows.Count, total));
            }
        }
        token.ThrowIfCancellationRequested();
        transaction.Commit();
        token.ThrowIfCancellationRequested();
        return rows;
    }

    public async Task<int> ExportAsync(string sourcePath, string targetPath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string source = Path.GetFullPath(sourcePath);
        string target = Path.GetFullPath(targetPath);
        if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя перезаписывать исходную базу SQLite.");

        var rows = await LoadAsync(source, slowMode, progress, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        string folder = Path.GetDirectoryName(target)!;
        string temporary = Path.Combine(folder, Path.GetRandomFileName());
        bool ownsTemporary = false;
        try
        {
            progress.Report(new WorkProgress(WorkProgress.Writing, 0, 0));
            token.ThrowIfCancellationRequested();
            await using (var stream = new FileStream(temporary, FileMode.CreateNew,
                FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
            {
                ownsTemporary = true;
                await JsonSerializer.SerializeAsync(stream, rows,
                    new JsonSerializerOptions { WriteIndented = true }, token).ConfigureAwait(false);
                await stream.FlushAsync(token).ConfigureAwait(false);
            }
            token.ThrowIfCancellationRequested();
            File.Move(temporary, target, overwrite: true);
            ownsTemporary = false;
            // После замены экспорт завершён: поздняя отмена не откатывает файл.
            return rows.Count;
        }
        finally
        {
            if (ownsTemporary)
            {
                try { File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
