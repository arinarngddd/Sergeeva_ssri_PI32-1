using System.Diagnostics;
using RaceData;

namespace RaceLog;

public partial class Form1 : Form
{
    private readonly RaceTransfer transfer = new();
    private readonly BindingSource source = new();
    private List<RaceResult> allRows = [];
    private CancellationTokenSource? active;
    private int ping;

    public Form1()
    {
        InitializeComponent();
        gridResults.AutoGenerateColumns = false;
        gridResults.DataSource = source;
        cmbTrack.Items.Add("Все трассы");
        cmbTrack.Items.AddRange(RaceRules.Tracks);
        cmbTrack.SelectedIndex = 0;
        txtSource.Text = Path.Combine(AppContext.BaseDirectory, "Data", "Заезды.db");
        ApplyFilter();
        SetBusy(false);
    }

    private void ApplyFilter()
    {
        var visible = RaceQuery.Apply(allRows, cmbTrack.Text);
        source.DataSource = visible;
        gridResults.ClearSelection();
        lblCount.Text = $"Показано: {visible.Count}. Всего: {allRows.Count}";
    }

    private void ChooseClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;
        using var dialog = new OpenFileDialog
        {
            Title = "Выберите SQLite-базу",
            Filter = "База данных SQLite (*.db;*.sqlite;*.sqlite3)|*.db;*.sqlite;*.sqlite3|Все файлы (*.*)|*.*",
            CheckFileExists = true,
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Data")
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtSource.Text = dialog.FileName;
    }

    private void SetBusy(bool busy)
    {
        btnLoad.Enabled = !busy;
        btnExport.Enabled = !busy;
        btnChoose.Enabled = !busy;
        txtSource.Enabled = !busy;
        chkSlow.Enabled = !busy;
        btnCancel.Enabled = busy;
    }

    private CancellationTokenSource BeginOperation(string status)
    {
        var run = new CancellationTokenSource();
        active = run;
        SetBusy(true);
        bar.Style = ProgressBarStyle.Continuous;
        bar.Value = 0;
        lblStatus.Text = status;
        lblTime.Text = "Выполняется...";
        return run;
    }

    private IProgress<WorkProgress> CreateProgress(CancellationTokenSource run)
    {
        // Создаётся в UI-потоке. Игнорируем запоздавшие сообщения.
        return new Progress<WorkProgress>(p =>
        {
            if (active != run || run.IsCancellationRequested) return;
            if (p.Stage == WorkProgress.Writing)
            {
                bar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = p.Stage + "...";
            }
            else
            {
                bar.Style = ProgressBarStyle.Continuous;
                bar.Value = p.Percent;
                lblStatus.Text = $"{p.Stage}: {p.Done} из {p.Total} ({p.Percent}%)";
            }
        });
    }

    private void EndOperation(CancellationTokenSource run, Stopwatch watch, bool success, bool slow)
    {
        active = null;
        run.Dispose();
        watch.Stop();
        bar.Style = ProgressBarStyle.Continuous;
        bar.Value = success ? 100 : 0;
        lblTime.Text = $"Время: {watch.Elapsed.TotalSeconds:F2} с. Учебная задержка: {(slow ? "вкл." : "выкл.")}";
        SetBusy(false);
    }

    private async void LoadClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;
        string path = txtSource.Text.Trim();
        bool slow = chkSlow.Checked;
        var run = BeginOperation("Начинаем загрузку...");
        var progress = CreateProgress(run);
        var watch = Stopwatch.StartNew();
        bool success = false;
        try
        {
            List<RaceResult> loaded = await transfer.LoadAsync(path, slow, progress, run.Token);
            run.Token.ThrowIfCancellationRequested();
            allRows = loaded;
            ApplyFilter();
            lblStatus.Text = $"Загружено записей: {loaded.Count}";
            success = true;
        }
        catch (OperationCanceledException) { lblStatus.Text = "Загрузка отменена. Прежняя таблица сохранена."; }
        catch (Exception ex) { lblStatus.Text = "Ошибка загрузки: " + ex.Message; }
        finally { EndOperation(run, watch, success, slow); }
    }

    private async void ExportClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;
        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить полную копию JSON",
            Filter = "JSON (*.json)|*.json",
            FileName = "Заезды.json",
            DefaultExt = "json",
            AddExtension = true,
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        string path = txtSource.Text.Trim();
        string target = dialog.FileName;
        bool slow = chkSlow.Checked;
        var run = BeginOperation("Начинаем экспорт...");
        var progress = CreateProgress(run);
        var watch = Stopwatch.StartNew();
        bool success = false;
        try
        {
            int count = await transfer.ExportAsync(path, target, slow, progress, run.Token);
            lblStatus.Text = $"Экспорт завершён. Записей: {count}. Файл: {target}";
            success = true;
        }
        catch (OperationCanceledException) { lblStatus.Text = "Экспорт отменён. Прежняя копия сохранена."; }
        catch (Exception ex) { lblStatus.Text = "Ошибка экспорта: " + ex.Message; }
        finally { EndOperation(run, watch, success, slow); }
    }

    private void CancelClicked(object? sender, EventArgs e)
    {
        if (active is null) return;
        active.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Ожидаем завершения отмены...";
    }

    private void ClosingRequested(object? sender, FormClosingEventArgs e)
    {
        if (active is null) return;
        e.Cancel = true;
        active.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Дождитесь отмены и закройте окно ещё раз.";
    }

    private void FilterClicked(object? sender, EventArgs e) => ApplyFilter();

    private void PingClicked(object? sender, EventArgs e)
    {
        ping++;
        lblPing.Text = $"Откликов: {ping}";
    }
}
