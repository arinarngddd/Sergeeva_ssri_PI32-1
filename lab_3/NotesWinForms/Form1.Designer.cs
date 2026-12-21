namespace NotesWinForms;

partial class Form1
{
    private TextBox txtDraft = null!, txtQuery = null!;
    private ListBox lstNotes = null!;
    private Button btnAdd = null!, btnSearch = null!, btnReset = null!,
        btnDelete = null!, btnSave = null!, btnLoad = null!;
    private Label lblCount = null!, lblSaveState = null!, lblStatus = null!, lblPath = null!;

    private void InitializeComponent()
    {
        Text = "Заметки пилота — Windows Forms";
        ClientSize = new Size(800, 520);
        MinimumSize = new Size(620, 420);
        Font = new Font("Segoe UI", 11);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterScreen;
        txtDraft = new TextBox { Name = "txtDraft", PlaceholderText = "Новая заметка", Dock = DockStyle.Fill };
        txtQuery = new TextBox { Name = "txtQuery", PlaceholderText = "Поиск по тексту", Dock = DockStyle.Fill };
        lstNotes = new ListBox { Name = "lstNotes", Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
        btnAdd = new Button { Name = "btnAdd", Text = "Добавить", AutoSize = true, Dock = DockStyle.Fill };
        btnSearch = new Button { Name = "btnSearch", Text = "Найти", AutoSize = true, Dock = DockStyle.Fill };
        btnReset = new Button { Name = "btnReset", Text = "Сбросить", AutoSize = true, Dock = DockStyle.Fill };
        btnDelete = new Button { Name = "btnDelete", Text = "Удалить", AutoSize = true };
        btnSave = new Button { Name = "btnSave", Text = "Сохранить", AutoSize = true };
        btnLoad = new Button { Name = "btnLoad", Text = "Загрузить", AutoSize = true };
        lblCount = new Label { Name = "lblCount", AutoSize = true };
        lblSaveState = new Label { Name = "lblSaveState", AutoSize = true };
        lblStatus = new Label { Name = "lblStatus", AutoSize = true };
        lblPath = new Label { Name = "lblPath", AutoSize = false, Dock = DockStyle.Fill, AutoEllipsis = true };
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 3, RowCount = 7 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        grid.Controls.Add(txtDraft, 0, 0); grid.SetColumnSpan(txtDraft, 2);
        grid.Controls.Add(btnAdd, 2, 0);
        grid.Controls.Add(txtQuery, 0, 1);
        grid.Controls.Add(btnSearch, 1, 1);
        grid.Controls.Add(btnReset, 2, 1);
        grid.Controls.Add(lstNotes, 0, 2); grid.SetColumnSpan(lstNotes, 3);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        actions.Controls.AddRange([btnDelete, btnSave, btnLoad]);
        grid.Controls.Add(actions, 0, 3); grid.SetColumnSpan(actions, 3);
        var info = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        info.Controls.AddRange([lblCount, lblSaveState]);
        grid.Controls.Add(info, 0, 4); grid.SetColumnSpan(info, 3);
        grid.Controls.Add(lblStatus, 0, 5); grid.SetColumnSpan(lblStatus, 3);
        grid.Controls.Add(lblPath, 0, 6); grid.SetColumnSpan(lblPath, 3);
        Controls.Add(grid);
        btnAdd.Click += AddClicked;
        btnDelete.Click += DeleteClicked;
        btnSearch.Click += SearchClicked;
        btnReset.Click += ResetClicked;
        btnSave.Click += SaveClicked;
        btnLoad.Click += LoadClicked;
        txtDraft.TextChanged += (_, _) => RefreshControls();
        lstNotes.SelectedIndexChanged += (_, _) => RefreshControls();
        lblCount.Text = "Показано: 0. Всего: 0";
    }
}
