namespace lab_2;

public partial class Form1 : Form
{
    private readonly BindingSource source = new();
    private readonly RaceRepository repository;
    private readonly string databasePath;
    private List<RaceResult> allResults = new();

    public Form1()
    {
        InitializeComponent();

        cmbCar.Items.AddRange(RaceRules.Cars);
        cmbTrack.Items.AddRange(RaceRules.Tracks);
        cmbTrackFilter.Items.Add("Все трассы");
        cmbTrackFilter.Items.AddRange(RaceRules.Tracks);
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        cmbTrackFilter.SelectedIndex = 0;

        gridResults.AutoGenerateColumns = false;
        source.DataSource = allResults;
        gridResults.DataSource = source;

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RaceLogLab2");
        Directory.CreateDirectory(folder);
        databasePath = Path.Combine(folder, "raceresults.db");
        repository = new RaceRepository(databasePath);
        lblStorage.Text = "База данных: " + databasePath;

        try
        {
            repository.Initialize();
            Reload();
            lblStatus.Text = "База данных готова. Добавьте первый заезд или восстановите копию.";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void Reload()
    {
        allResults = repository.GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        source.DataSource = RaceQuery.Apply(allResults, txtSearch.Text, cmbTrackFilter.Text);
        gridResults.ClearSelection();
        lblStatus.Text = $"Показано: {source.Count}. Всего: {allResults.Count}";
    }

    private RaceResult ReadInput(long id)
    {
        if (!int.TryParse(txtSeconds.Text.Trim(), out int seconds))
            throw new ArgumentException("Время должно быть целым числом секунд.");

        var row = new RaceResult
        {
            Id = id,
            Driver = txtDriver.Text.Trim(),
            Car = cmbCar.Text,
            Track = cmbTrack.Text,
            LapSeconds = seconds
        };
        RaceRules.Validate(row);
        return row;
    }

    private RaceResult? SelectedResult()
    {
        if (gridResults.SelectedRows.Count != 1) return null;
        return gridResults.SelectedRows[0].DataBoundItem as RaceResult;
    }

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        var row = SelectedResult();
        if (row is null) return;
        txtDriver.Text = row.Driver;
        cmbCar.SelectedItem = row.Car;
        cmbTrack.SelectedItem = row.Track;
        txtSeconds.Text = row.LapSeconds.ToString();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            var row = ReadInput(0);
            long id = repository.Add(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Заезд добавлен. Id: {id}. Всего: {allResults.Count}";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        try
        {
            var selected = SelectedResult();
            if (selected is null) throw new InvalidOperationException("Сначала выберите запись в таблице.");
            var row = ReadInput(selected.Id);
            repository.Update(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Запись Id {row.Id} изменена.";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        try
        {
            var selected = SelectedResult();
            if (selected is null) throw new InvalidOperationException("Сначала выберите запись в таблице.");
            var answer = MessageBox.Show(
                $"Удалить заезд Id {selected.Id} (пилот: {selected.Driver})?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            repository.Delete(selected.Id);
            Reload();
            ClearInput();
            lblStatus.Text = $"Запись Id {selected.Id} удалена.";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInput();
        gridResults.ClearSelection();
        lblStatus.Text = "Поля очищены. Журнал не изменён.";
    }

    private void ClearInput()
    {
        txtDriver.Clear();
        txtSeconds.Clear();
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        gridResults.ClearSelection();
        txtDriver.Focus();
    }

    private void btnFilter_Click(object? sender, EventArgs e) => ApplyFilter();

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
        ApplyFilter();
    }

    private void btnReload_Click(object? sender, EventArgs e)
    {
        try { Reload(); lblStatus.Text = "Журнал перечитан из SQLite."; }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SaveCopy(bool xml)
    {
        using var dialog = new SaveFileDialog
        {
            Title = xml ? "Сохранить копию XML" : "Сохранить копию JSON",
            Filter = xml ? "XML-файл (*.xml)|*.xml" : "JSON-файл (*.json)|*.json",
            DefaultExt = xml ? "xml" : "json",
            AddExtension = true,
            FileName = xml ? "Заезды.xml" : "Заезды.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (string.Equals(Path.GetFullPath(dialog.FileName), Path.GetFullPath(databasePath), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Нельзя перезаписывать файл рабочей базы данных.");
            var all = repository.GetAll();
            if (xml) RaceTransfer.SaveXml(dialog.FileName, all);
            else RaceTransfer.SaveJson(dialog.FileName, all);
            lblStatus.Text = $"Сохранено записей: {all.Count}. Файл: {dialog.FileName}";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void LoadCopy(bool xml)
    {
        using var dialog = new OpenFileDialog
        {
            Title = xml ? "Восстановить журнал из XML" : "Восстановить журнал из JSON",
            Filter = xml ? "XML-файл (*.xml)|*.xml" : "JSON-файл (*.json)|*.json",
            CheckFileExists = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            List<RaceResult> imported = xml
                ? RaceTransfer.LoadXml(dialog.FileName)
                : RaceTransfer.LoadJson(dialog.FileName);
            RaceRules.ValidateImport(imported);

            int currentCount = repository.GetAll().Count;
            var answer = MessageBox.Show(
                $"Текущий журнал ({currentCount} записей) будет полностью заменён.\n" +
                $"Новая копия содержит {imported.Count} записей.\nПродолжить?",
                "Подтверждение восстановления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            repository.ReplaceAll(imported);
            txtSearch.Clear();
            cmbTrackFilter.SelectedIndex = 0;
            Reload();
            gridResults.ClearSelection();
            lblStatus.Text = $"Восстановлено записей: {imported.Count}.";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnSaveJson_Click(object? sender, EventArgs e) => SaveCopy(false);
    private void btnSaveXml_Click(object? sender, EventArgs e) => SaveCopy(true);
    private void btnLoadJson_Click(object? sender, EventArgs e) => LoadCopy(false);
    private void btnLoadXml_Click(object? sender, EventArgs e) => LoadCopy(true);

    private void ShowError(Exception ex)
    {
        lblStatus.Text = "Ошибка: " + ex.Message;
        MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
