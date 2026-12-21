namespace PilotNotes.Core;

public static class NoteRules
{
    public static string CleanText(string? text)
    {
        string clean = (text ?? "").Trim();
        if (clean.Length == 0)
            throw new ArgumentException("Введите текст заметки.");
        return clean;
    }

    public static long NextId(IEnumerable<Note> notes) =>
        checked(notes.Select(n => n.Id).DefaultIfEmpty(0L).Max() + 1);

    public static List<Note> Find(IEnumerable<Note> notes, string? query)
    {
        string text = (query ?? "").Trim();
        return notes.Where(n => n.Text.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static List<Note> ValidateCopy(List<Note>? notes)
    {
        if (notes is null)
            throw new InvalidDataException("Ожидается список заметок.");
        var ids = new HashSet<long>();
        var copy = new List<Note>();
        foreach (var note in notes)
        {
            if (note is null || note.Id <= 0 || !ids.Add(note.Id) ||
                string.IsNullOrWhiteSpace(note.Text))
                throw new InvalidDataException("Копия содержит неверный Id, повтор Id или пустой текст.");
            copy.Add(new Note { Id = note.Id, Text = note.Text });
        }
        return copy;
    }
}
