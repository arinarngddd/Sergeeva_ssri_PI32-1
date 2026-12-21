namespace RaceData;

public static class RaceQuery
{
    public static List<RaceResult> Apply(List<RaceResult> all, string? track) =>
        all.Where(r => string.IsNullOrWhiteSpace(track) || track == "Все трассы" || r.Track == track)
            .OrderBy(r => r.Id).ToList();
}
