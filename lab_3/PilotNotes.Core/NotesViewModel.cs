using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PilotNotes.Core;

public sealed class NotesViewModel : INotifyPropertyChanged
{
    private readonly INoteStore store;
    private List<Note> allNotes = [];
    private string draft = "", query = "", status = "";
    private Note? selectedNote;
    private bool isDirty;

    public NotesViewModel(INoteStore store)
    {
        this.store = store;
        AddCommand = new RelayCommand(Add, () => !string.IsNullOrWhiteSpace(Draft));
        DeleteCommand = new RelayCommand(Delete, () => SelectedNote is not null);
        SearchCommand = new RelayCommand(Search);
        ResetSearchCommand = new RelayCommand(ResetSearch);
        SaveCommand = new RelayCommand(Save);
        LoadCommand = new RelayCommand(Load, () => !IsDirty);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Draft
    {
        get => draft;
        set
        {
            value ??= "";
            if (draft == value) return;
            draft = value;
            Changed();
            AddCommand.Refresh();
        }
    }
    public string Query
    {
        get => query;
        set
        {
            value ??= "";
            if (query == value) return;
            query = value;
            Changed();
        }
    }
    public Note? SelectedNote
    {
        get => selectedNote;
        set
        {
            if (ReferenceEquals(selectedNote, value)) return;
            selectedNote = value;
            Changed();
            DeleteCommand.Refresh();
        }
    }
    public string Status
    {
        get => status;
        private set { if (status == value) return; status = value; Changed(); }
    }
    public bool IsDirty
    {
        get => isDirty;
        private set
        {
            if (isDirty == value) return;
            isDirty = value;
            Changed();
            Changed(nameof(SaveState));
            LoadCommand.Refresh();
        }
    }
    public ObservableCollection<Note> VisibleNotes { get; } = [];
    public string CountText => $"Показано: {VisibleNotes.Count}. Всего: {allNotes.Count}";
    public string SaveState => IsDirty ? "Есть несохранённые изменения. Сохраните журнал." : "Нет несохранённых изменений.";

    public RelayCommand AddCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetSearchCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand LoadCommand { get; }

    private void RebuildVisible()
    {
        SelectedNote = null;
        VisibleNotes.Clear();
        foreach (var note in NoteRules.Find(allNotes, Query))
            VisibleNotes.Add(note);
        Changed(nameof(CountText));
    }

    public void Add()
    {
        try
        {
            string text = NoteRules.CleanText(Draft);
            allNotes.Add(new Note { Id = NoteRules.NextId(allNotes), Text = text });
            Draft = "";
            IsDirty = true;
            RebuildVisible();
            Status = "Заметка добавлена.";
        }
        catch (Exception ex) { Status = "Не удалось добавить: " + ex.Message; }
    }

    public void Delete()
    {
        if (SelectedNote is null) { Status = "Выберите заметку."; return; }
        var note = allNotes.Find(n => n.Id == SelectedNote.Id);
        if (note is null) { Status = "Заметка не найдена."; return; }
        allNotes.Remove(note);
        IsDirty = true;
        RebuildVisible();
        Status = "Заметка удалена.";
    }

    public void Search()
    {
        RebuildVisible();
        Status = "Поиск выполнен.";
    }

    public void ResetSearch()
    {
        Query = "";
        RebuildVisible();
        Status = "Поиск сброшен.";
    }

    public void Save()
    {
        try
        {
            store.Save(allNotes);
            IsDirty = false;
            Status = "Журнал сохранён.";
        }
        catch (Exception ex) { Status = "Ошибка сохранения: " + ex.Message; }
    }

    public void Load()
    {
        if (IsDirty) { Status = "Сначала сохраните изменения."; return; }
        try
        {
            var loaded = NoteRules.ValidateCopy(store.Load());
            allNotes = loaded;
            Draft = "";
            Query = "";
            RebuildVisible();
            IsDirty = false;
            Status = "Журнал загружен.";
        }
        catch (Exception ex) { Status = "Ошибка загрузки: " + ex.Message; }
    }
}
