namespace RaceData;

public sealed class WorkProgress
{
    public const string Reading = "Чтение";
    public const string Writing = "Запись копии";

    public string Stage { get; init; } = Reading;
    public int Done { get; init; }
    public int Total { get; init; }
    public int Percent => Total <= 0 ? 0 : (int)Math.Clamp(100L * Done / Total, 0, 100);

    public WorkProgress() { }
    public WorkProgress(string stage, int done, int total)
    {
        Stage = stage;
        Done = done;
        Total = total;
    }
}
