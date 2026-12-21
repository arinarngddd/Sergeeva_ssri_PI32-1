using PilotNotes.Core;
using System.Collections.Specialized;

int passed = 0, failed = 0;
string temp = Path.Combine(Path.GetTempPath(), "PilotNotes-checks-" + Guid.NewGuid());
Directory.CreateDirectory(temp);
string path = Path.Combine(temp, "notes.json");
var store = new JsonNoteStore(path);
var vm = new NotesViewModel(store);
string[] texts = ["На учебном овале тормозить раньше.", "На спринте проверить давление шин.", "На учебном овале держать ровный газ."];

void Check(string name, Action test)
{
    try { test(); Console.WriteLine("OK: " + name); passed++; }
    catch (Exception ex) { Console.WriteLine("FAIL: " + name + " — " + ex.Message); failed++; }
}
void Assert(bool condition)
{
    if (!condition) throw new Exception("Условие не выполнено.");
}
void Add(string text) { vm.Draft = text; vm.Add(); }
void Search(string query) { vm.Query = query; vm.Search(); }

try
{
    Check("1. Первый запуск", () => { vm.Load(); Assert(vm.VisibleNotes.Count == 0 && !vm.IsDirty); });
    Check("2. Пустой текст", () =>
    {
        vm.Draft = "   "; Assert(!vm.AddCommand.CanExecute(null)); vm.Add();
        Assert(vm.VisibleNotes.Count == 0 && !vm.IsDirty);
    });
    Check("3. Trim и очистка Draft", () =>
    {
        Add(" Учебный овал "); Assert(vm.VisibleNotes.Single().Text == "Учебный овал" && vm.Draft == "");
        vm.SelectedNote = vm.VisibleNotes[0]; vm.Delete(); vm.Save();
    });
    Check("4. Три записи", () =>
    {
        foreach (var t in texts) Add(t);
        Assert(vm.CountText == "Показано: 3. Всего: 3");
    });
    Check("5. Повтор текста с новым Id", () =>
    {
        Add(texts[0]);
        Assert(vm.VisibleNotes.Count == 4 && vm.VisibleNotes.Select(n => n.Id).Distinct().Count() == 4);
        vm.SelectedNote = vm.VisibleNotes.Last(); vm.Delete();
        Assert(vm.VisibleNotes.Count == 3 && vm.VisibleNotes[0].Text == texts[0]);
    });
    Check("6. Поиск без регистра", () =>
    {
        Search("ОВАЛ"); Assert(vm.VisibleNotes.Count == 2);
        Search("овал"); Assert(vm.VisibleNotes.Count == 2);
        Search("давление"); Assert(vm.VisibleNotes.Single().Text == texts[1]);
    });
    Check("7. Нет совпадений", () =>
    {
        Search("нет такого"); Assert(vm.CountText == "Показано: 0. Всего: 3");
    });
    Check("8. Сброс поиска", () =>
    {
        Search("ОВАЛ"); vm.SelectedNote = vm.VisibleNotes[0]; vm.ResetSearch();
        Assert(vm.VisibleNotes.Count == 3 && vm.SelectedNote is null && vm.Query == "");
    });
    Check("9. Удаление без выбора", () =>
    {
        Assert(!vm.DeleteCommand.CanExecute(null)); vm.Delete(); Assert(vm.VisibleNotes.Count == 3);
    });
    Check("10. Удаление по Id после фильтра", () =>
    {
        Search("ОВАЛ"); long id = vm.VisibleNotes[1].Id;
        vm.SelectedNote = vm.VisibleNotes[1]; vm.Delete(); vm.ResetSearch();
        Assert(vm.VisibleNotes.Count == 2 && vm.VisibleNotes.All(n => n.Id != id) && vm.VisibleNotes.Any(n => n.Text == texts[1]));
        Add(texts[2]);
    });
    Check("11. CanExecuteChanged и PropertyChanged", () =>
    {
        int changes = 0; bool notified = false;
        vm.AddCommand.CanExecuteChanged += (_, _) => changes++;
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(vm.Draft)) notified = true; };
        vm.Draft = "Проверка"; Assert(vm.AddCommand.CanExecute(null) && notified);
        vm.Draft = ""; Assert(!vm.AddCommand.CanExecute(null) && changes == 2);
    });
    Check("12. Уведомления коллекции", () =>
    {
        bool notified = false;
        vm.VisibleNotes.CollectionChanged += (_, e) => { if (e.Action == NotifyCollectionChangedAction.Add) notified = true; };
        Add("Временная"); Assert(notified && vm.VisibleNotes.Count == 4);
        vm.SelectedNote = vm.VisibleNotes.Last(); vm.Delete();
    });
    Check("13. Сохранение всего списка при поиске", () =>
    {
        Search("ОВАЛ"); Assert(vm.VisibleNotes.Count == 2); vm.Save();
        Assert(store.Load().Count == 3 && !vm.IsDirty && vm.LoadCommand.CanExecute(null));
    });
    Check("14. Перезапуск", () =>
    {
        vm = new NotesViewModel(new JsonNoteStore(path)); vm.Load();
        Assert(vm.VisibleNotes.Count == 3);
    });
    Check("15. Запрет загрузки при изменениях", () =>
    {
        Add("Новая"); Assert(vm.IsDirty && !vm.LoadCommand.CanExecute(null)); vm.Load();
        Assert(vm.VisibleNotes.Count == 4 && vm.IsDirty);
        vm.SelectedNote = vm.VisibleNotes.Last(); vm.Delete(); vm.Save();
    });
    Check("16. Загрузка без дублей", () =>
    {
        vm.Load(); vm.Load(); Assert(vm.VisibleNotes.Count == 3);
    });
    Check("17. Отклонение неверной копии", () =>
    {
        string valid = File.ReadAllText(path);
        string[] invalid = ["null", "{", "[null]", "[{\"Id\":0,\"Text\":\"x\"}]", "[{\"Id\":1,\"Text\":\" \"}]", "[{\"Id\":1,\"Text\":\"A\"},{\"Id\":1,\"Text\":\"B\"}]"];
        foreach (var json in invalid)
        {
            File.WriteAllText(path, json); vm.Load();
            Assert(vm.Status.StartsWith("Ошибка загрузки") && vm.VisibleNotes.Count == 3);
        }
        File.WriteAllText(path, valid);
    });
    Check("18. Ошибка записи", () =>
    {
        var faulty = new NotesViewModel(new FailingStore());
        faulty.Draft = "Заметка"; faulty.Add(); faulty.Save();
        Assert(faulty.IsDirty && faulty.VisibleNotes.Count == 1 && faulty.Status.StartsWith("Ошибка сохранения"));
    });
    Check("19. Пустой журнал", () =>
    {
        while (vm.VisibleNotes.Count != 0) { vm.SelectedNote = vm.VisibleNotes[0]; vm.Delete(); }
        vm.Save(); vm.Load(); Assert(!vm.IsDirty && store.Load().Count == 0 && vm.VisibleNotes.Count == 0);
    });
}
finally { Directory.Delete(temp, recursive: true); }
Console.WriteLine($"Успешно: {passed}. Ошибок: {failed}.");
return failed == 0 ? 0 : 1;

sealed class FailingStore : INoteStore
{
    public List<Note> Load() => [];
    public void Save(List<Note> notes) => throw new IOException("Запись недоступна.");
}
