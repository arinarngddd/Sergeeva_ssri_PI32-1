namespace RaceLog;

partial class Form1
{
    private TextBox txtSource = null!;
    private Button btnChoose = null!, btnLoad = null!, btnExport = null!, btnCancel = null!,
        btnFilter = null!, btnPing = null!;
    private CheckBox chkSlow = null!;
    private ComboBox cmbTrack = null!;
    private DataGridView gridResults = null!;
    private ProgressBar bar = null!;
    private Label lblCount = null!, lblStatus = null!, lblTime = null!, lblPing = null!;

    private void InitializeComponent()
    {
        Text = "Журнал заездов — асинхронная загрузка и экспорт";
        ClientSize = new Size(960, 600);
        MinimumSize = new Size(720, 470);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterScreen;
        txtSource = new TextBox { Name = "txtSource", Dock = DockStyle.Fill };
        btnChoose = new Button { Name = "btnChoose", Text = "Выбрать базу", AutoSize = true, Dock = DockStyle.Fill };
        btnLoad = new Button { Name = "btnLoad", Text = "Загрузить", AutoSize = true };
        btnExport = new Button { Name = "btnExport", Text = "Экспорт JSON", AutoSize = true };
        btnCancel = new Button { Name = "btnCancel", Text = "Отмена", AutoSize = true, Enabled = false };
        chkSlow = new CheckBox { Name = "chkSlow", Text = "Учебная задержка (50 мс)", AutoSize = true, Checked = true, Margin = new Padding(12, 8, 3, 3) };
        cmbTrack = new ComboBox { Name = "cmbTrack", DropDownStyle = ComboBoxStyle.DropDownList, Width = 210 };
        btnFilter = new Button { Name = "btnFilter", Text = "Показать", AutoSize = true };
        btnPing = new Button { Name = "btnPing", Text = "Проверить отклик", AutoSize = true };
        lblCount = new Label { Name = "lblCount", Text = "Показано: 0. Всего: 0", AutoSize = true, Margin = new Padding(12, 8, 3, 3) };
        lblStatus = new Label { Name = "lblStatus", Text = "Выберите источник и нажмите «Загрузить».", Dock = DockStyle.Fill, AutoEllipsis = true };
        lblTime = new Label { Name = "lblTime", Text = "Время: —", AutoSize = true };
        lblPing = new Label { Name = "lblPing", Text = "Откликов: 0", AutoSize = true, Margin = new Padding(12, 8, 3, 3) };
        bar = new ProgressBar { Name = "bar", Dock = DockStyle.Fill, Minimum = 0, Maximum = 100, Style = ProgressBarStyle.Continuous };
        gridResults = new DataGridView
        {
            Name = "gridResults", Dock = DockStyle.Fill, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false, BackgroundColor = SystemColors.Window
        };
        gridResults.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", FillWeight = 35 },
            new DataGridViewTextBoxColumn { HeaderText = "Пилот", DataPropertyName = "Driver", FillWeight = 95 },
            new DataGridViewTextBoxColumn { HeaderText = "Автомобиль", DataPropertyName = "Car", FillWeight = 100 },
            new DataGridViewTextBoxColumn { HeaderText = "Трасса", DataPropertyName = "Track", FillWeight = 150 },
            new DataGridViewTextBoxColumn { HeaderText = "Время, с", DataPropertyName = "LapSeconds", FillWeight = 65 });

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 2, RowCount = 8 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(txtSource, 0, 0);
        layout.Controls.Add(btnChoose, 1, 0);
        var commands = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        commands.Controls.AddRange([btnLoad, btnExport, btnCancel, chkSlow]);
        layout.Controls.Add(commands, 0, 1); layout.SetColumnSpan(commands, 2);
        var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        filter.Controls.AddRange([cmbTrack, btnFilter, lblCount]);
        layout.Controls.Add(filter, 0, 2); layout.SetColumnSpan(filter, 2);
        layout.Controls.Add(gridResults, 0, 3); layout.SetColumnSpan(gridResults, 2);
        layout.Controls.Add(bar, 0, 4); layout.SetColumnSpan(bar, 2);
        layout.Controls.Add(lblStatus, 0, 5); layout.SetColumnSpan(lblStatus, 2);
        layout.Controls.Add(lblTime, 0, 6); layout.SetColumnSpan(lblTime, 2);
        var responsiveness = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        responsiveness.Controls.AddRange([btnPing, lblPing]);
        layout.Controls.Add(responsiveness, 0, 7); layout.SetColumnSpan(responsiveness, 2);
        Controls.Add(layout);

        btnChoose.Click += ChooseClicked;
        btnLoad.Click += LoadClicked;
        btnExport.Click += ExportClicked;
        btnCancel.Click += CancelClicked;
        btnFilter.Click += FilterClicked;
        btnPing.Click += PingClicked;
        FormClosing += ClosingRequested;
        FormClosed += (_, _) => source.Dispose();
    }
}
