using System.Text.Json;

namespace PilotNotes.Core;

public sealed class JsonNoteStore(string path) : INoteStore
{
    public List<Note> Load()
    {
        string json;
        try { json = File.ReadAllText(path); }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
        return NoteRules.ValidateCopy(JsonSerializer.Deserialize<List<Note>>(json));
    }

    public void Save(List<Note> notes)
    {
        var copy = NoteRules.ValidateCopy(notes);
        string fullPath = Path.GetFullPath(path);
        string folder = Path.GetDirectoryName(fullPath)!;
        Directory.CreateDirectory(folder);
        string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(copy,
                new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
