using PilotNotes.Core;

namespace NotesMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        string path = Path.Combine(FileSystem.Current.AppDataDirectory, "notes.json");
        var vm = new NotesViewModel(new JsonNoteStore(path));
        BindingContext = vm;
        vm.Load();
    }
}
