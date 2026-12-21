using PilotNotes.Core;

namespace NotesWinForms;

public partial class Form1 : Form
{
    private List<Note> allNotes = [];
    private readonly INoteStore store;
    private bool IsDirty;

    public Form1()
    {
        InitializeComponent();
        lstNotes.DisplayMember = nameof(Note.Text);
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.WinForms", "notes.json");
        store = new JsonNoteStore(path);
        lblPath.Text = path;
        LoadNotes();
        RefreshControls();
    }

    private void RefreshControls()
    {
        btnAdd.Enabled = !string.IsNullOrWhiteSpace(txtDraft.Text);
        btnDelete.Enabled = lstNotes.SelectedItem is Note;
        btnLoad.Enabled = !IsDirty;
        lblSaveState.Text = IsDirty ? "Есть несохранённые изменения. Сохраните журнал." : "Нет несохранённых изменений.";
    }

    private void RenderNotes()
    {
        var visible = NoteRules.Find(allNotes, txtQuery.Text);
        lstNotes.DataSource = visible;
        lstNotes.ClearSelected();
        lblCount.Text = $"Показано: {visible.Count}. Всего: {allNotes.Count}";
        RefreshControls();
    }

    private void AddClicked(object? sender, EventArgs e)
    {
        try
        {
            string text = NoteRules.CleanText(txtDraft.Text);
            allNotes.Add(new Note { Id = NoteRules.NextId(allNotes), Text = text });
            txtDraft.Clear();
            IsDirty = true;
            RenderNotes();
            lblStatus.Text = "Заметка добавлена.";
        }
        catch (Exception ex) { lblStatus.Text = "Не удалось добавить: " + ex.Message; }
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        if (lstNotes.SelectedItem is not Note selected)
        {
            lblStatus.Text = "Выберите заметку.";
            return;
        }
        var note = allNotes.Find(n => n.Id == selected.Id);
        if (note is null) { lblStatus.Text = "Заметка не найдена."; return; }
        allNotes.Remove(note);
        IsDirty = true;
        RenderNotes();
        lblStatus.Text = "Заметка удалена.";
    }

    private void SearchClicked(object? sender, EventArgs e)
    {
        RenderNotes();
        lblStatus.Text = "Поиск выполнен.";
    }

    private void ResetClicked(object? sender, EventArgs e)
    {
        txtQuery.Clear();
        RenderNotes();
        lblStatus.Text = "Поиск сброшен.";
    }

    private void SaveClicked(object? sender, EventArgs e)
    {
        try
        {
            store.Save(allNotes);
            IsDirty = false;
            lblStatus.Text = "Журнал сохранён.";
        }
        catch (Exception ex) { lblStatus.Text = "Ошибка сохранения: " + ex.Message; }
        RefreshControls();
    }

    private void LoadClicked(object? sender, EventArgs e) => LoadNotes();

    private void LoadNotes()
    {
        if (IsDirty) { lblStatus.Text = "Сначала сохраните изменения."; return; }
        try
        {
            var loaded = NoteRules.ValidateCopy(store.Load());
            allNotes = loaded;
            txtDraft.Clear();
            txtQuery.Clear();
            IsDirty = false;
            RenderNotes();
            lblStatus.Text = "Журнал загружен.";
        }
        catch (Exception ex) { lblStatus.Text = "Ошибка загрузки: " + ex.Message; }
    }
}
