using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace lab_2;

public static class RaceTransfer
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static void SaveJson(string path, List<RaceResult> rows)
    {
        string json = JsonSerializer.Serialize(rows, JsonOptions);
        File.WriteAllText(path, json);
    }

    public static void SaveXml(string path, List<RaceResult> rows)
    {
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        using var stream = File.Create(path);
        serializer.Serialize(stream, rows);
    }

    public static List<RaceResult> LoadJson(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<RaceResult>>(json)
            ?? throw new ArgumentException("JSON-файл не содержит списка заездов.");
    }

    public static List<RaceResult> LoadXml(string path)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        using XmlReader reader = XmlReader.Create(path, settings);
        object? value = serializer.Deserialize(reader);
        return value as List<RaceResult>
            ?? throw new ArgumentException("XML-файл не содержит списка заездов.");
    }
}
