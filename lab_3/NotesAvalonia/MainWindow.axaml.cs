using Avalonia.Controls;
using PilotNotes.Core;

namespace NotesAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.Avalonia", "notes.json");
        var vm = new NotesViewModel(new JsonNoteStore(path));
        DataContext = vm;
        vm.Load();
    }
}
