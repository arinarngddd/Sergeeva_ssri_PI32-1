namespace lab_2;

public static class RaceQuery
{
    public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
    {
        string query = (text ?? "").Trim();
        IEnumerable<RaceResult> result = all;

        if (query.Length > 0)
            result = result.Where(r => r.Driver.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(track) && track != "Все трассы")
            result = result.Where(r => r.Track == track);

        return result.OrderBy(r => r.Id).ToList();
    }
}
