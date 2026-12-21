namespace RaceData;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;
    public static readonly string[] Cars = ["Street", "Sport", "Prototype"];
    public static readonly string[] Tracks = ["Учебный овал", "Городское кольцо", "Спринт"];

    public static void Validate(RaceResult row)
    {
        if (row is null) throw new ArgumentException("Запись заезда отсутствует.");
        row.Driver = (row.Driver ?? "").Trim();
        if (row.Driver.Length == 0) throw new ArgumentException("Имя пилота не может быть пустым.");
        if (!Cars.Contains(row.Car)) throw new ArgumentException("Выберите автомобиль из списка.");
        if (!Tracks.Contains(row.Track)) throw new ArgumentException("Выберите трассу из списка.");
        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
            throw new ArgumentException($"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд.");
    }
}
