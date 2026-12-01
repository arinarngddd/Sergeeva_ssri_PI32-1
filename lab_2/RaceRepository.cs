using Microsoft.Data.Sqlite;

namespace lab_2;

public sealed class RaceRepository
{
    private readonly string _connectionString;

    public RaceRepository(string databasePath)
    {
        var builder = new SqliteConnectionStringBuilder { DataSource = databasePath };
        _connectionString = builder.ToString();
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS RaceResults (
                Id INTEGER PRIMARY KEY,
                Driver TEXT NOT NULL,
                Car TEXT NOT NULL,
                Track TEXT NOT NULL,
                LapSeconds INTEGER NOT NULL CHECK(LapSeconds BETWEEN 30 AND 600)
            );
            """;
        command.ExecuteNonQuery();
    }

    public List<RaceResult> GetAll()
    {
        var rows = new List<RaceResult>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new RaceResult
            {
                Id = reader.GetInt64(0),
                Driver = reader.GetString(1),
                Car = reader.GetString(2),
                Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            });
        }
        return rows;
    }

    public long Add(RaceResult row)
    {
        RaceRules.Validate(row);
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO RaceResults (Driver, Car, Track, LapSeconds)
            VALUES ($driver, $car, $track, $seconds);
            """;
        command.Parameters.AddWithValue("$driver", row.Driver);
        command.Parameters.AddWithValue("$car", row.Car);
        command.Parameters.AddWithValue("$track", row.Track);
        command.Parameters.AddWithValue("$seconds", row.LapSeconds);
        command.ExecuteNonQuery();

        using var idCommand = connection.CreateCommand();
        idCommand.CommandText = "SELECT last_insert_rowid();";
        return (long)(idCommand.ExecuteScalar() ?? 0L);
    }

    public void Update(RaceResult row)
    {
        RaceRules.Validate(row);
        if (row.Id <= 0) throw new ArgumentException("Некорректный Id записи.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE RaceResults
            SET Driver=$driver, Car=$car, Track=$track, LapSeconds=$seconds
            WHERE Id=$id;
            """;
        command.Parameters.AddWithValue("$driver", row.Driver);
        command.Parameters.AddWithValue("$car", row.Car);
        command.Parameters.AddWithValue("$track", row.Track);
        command.Parameters.AddWithValue("$seconds", row.LapSeconds);
        command.Parameters.AddWithValue("$id", row.Id);
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Запись для изменения не найдена.");
    }

    public void Delete(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM RaceResults WHERE Id=$id;";
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Запись для удаления не найдена.");
    }

    public void ReplaceAll(List<RaceResult> rows)
    {
        RaceRules.ValidateImport(rows);
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using (var delete = connection.CreateCommand())
        {
            delete.Transaction = transaction;
            delete.CommandText = "DELETE FROM RaceResults;";
            delete.ExecuteNonQuery();
        }

        foreach (var row in rows)
        {
            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO RaceResults (Id, Driver, Car, Track, LapSeconds)
                VALUES ($id, $driver, $car, $track, $seconds);
                """;
            insert.Parameters.AddWithValue("$id", row.Id);
            insert.Parameters.AddWithValue("$driver", row.Driver);
            insert.Parameters.AddWithValue("$car", row.Car);
            insert.Parameters.AddWithValue("$track", row.Track);
            insert.Parameters.AddWithValue("$seconds", row.LapSeconds);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
