namespace lab_2;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;

    public static readonly string[] Cars = { "Street", "Sport", "Prototype" };
    public static readonly string[] Tracks = { "Учебный овал", "Городское кольцо", "Спринт" };

    public static void Validate(RaceResult row)
    {
        if (row is null)
            throw new ArgumentException("Запись заезда отсутствует.");

        row.Driver = (row.Driver ?? "").Trim();
        if (row.Driver.Length == 0)
            throw new ArgumentException("Имя пилота не может быть пустым.");

        if (!Cars.Contains(row.Car))
            throw new ArgumentException("Выберите автомобиль из списка.");

        if (!Tracks.Contains(row.Track))
            throw new ArgumentException("Выберите трассу из списка.");

        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
            throw new ArgumentException($"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд.");
    }

    public static void ValidateImport(List<RaceResult>? rows)
    {
        if (rows is null)
            throw new ArgumentException("Файл не содержит списка заездов.");

        var ids = new List<long>();
        foreach (var row in rows)
        {
            if (row is null)
                throw new ArgumentException("Копия содержит пустую запись.");

            Validate(row);
            if (row.Id <= 0)
                throw new ArgumentException("Id каждой импортируемой записи должен быть положительным.");

            if (ids.Contains(row.Id))
                throw new ArgumentException($"В копии повторяется Id {row.Id}.");

            ids.Add(row.Id);
        }
    }
}
