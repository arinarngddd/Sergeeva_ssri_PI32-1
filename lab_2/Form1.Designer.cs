namespace lab_2;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox txtDriver = null!, txtSeconds = null!, txtSearch = null!;
    private ComboBox cmbCar = null!, cmbTrack = null!, cmbTrackFilter = null!;
    private DataGridView gridResults = null!;
    private Label lblStatus = null!, lblStorage = null!;
    private Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!,
        btnReload = null!, btnFilter = null!, btnResetFilter = null!,
        btnSaveJson = null!, btnSaveXml = null!, btnLoadJson = null!, btnLoadXml = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtDriver = new TextBox(); txtSeconds = new TextBox(); txtSearch = new TextBox();
        cmbCar = new ComboBox(); cmbTrack = new ComboBox(); cmbTrackFilter = new ComboBox();
        gridResults = new DataGridView(); lblStatus = new Label(); lblStorage = new Label();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
        btnReload = new Button(); btnFilter = new Button(); btnResetFilter = new Button();
        btnSaveJson = new Button(); btnSaveXml = new Button(); btnLoadJson = new Button(); btnLoadXml = new Button();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();

        var lblDriver = MakeLabel("Пилот", 18, 15);
        var lblCar = MakeLabel("Автомобиль", 240, 15);
        var lblTrack = MakeLabel("Трасса", 462, 15);
        var lblSeconds = MakeLabel("Время круга, с", 684, 15);
        txtDriver.SetBounds(18, 40, 205, 28); txtDriver.Name = "txtDriver"; txtDriver.TabIndex = 0;
        cmbCar.SetBounds(240, 40, 205, 28); cmbCar.Name = "cmbCar"; cmbCar.DropDownStyle = ComboBoxStyle.DropDownList; cmbCar.TabIndex = 1;
        cmbTrack.SetBounds(462, 40, 205, 28); cmbTrack.Name = "cmbTrack"; cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList; cmbTrack.TabIndex = 2;
        txtSeconds.SetBounds(684, 40, 125, 28); txtSeconds.Name = "txtSeconds"; txtSeconds.TabIndex = 3;

        btnAdd.SetBounds(825, 37, 125, 34); SetupButton(btnAdd, "Добавить", "btnAdd", btnAdd_Click);
        btnUpdate.SetBounds(960, 37, 150, 34); SetupButton(btnUpdate, "Сохранить правку", "btnUpdate", btnUpdate_Click);
        btnDelete.SetBounds(1120, 37, 145, 34); SetupButton(btnDelete, "Удалить", "btnDelete", btnDelete_Click);
        btnClear.SetBounds(1275, 37, 125, 34); SetupButton(btnClear, "Очистить поля", "btnClear", btnClear_Click);

        var lblSearch = MakeLabel("Поиск пилота", 18, 83);
        txtSearch.SetBounds(18, 108, 270, 28); txtSearch.Name = "txtSearch";
        cmbTrackFilter.SetBounds(300, 108, 220, 28); cmbTrackFilter.Name = "cmbTrackFilter"; cmbTrackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        btnFilter.SetBounds(532, 105, 120, 34); SetupButton(btnFilter, "Найти", "btnFilter", btnFilter_Click);
        btnResetFilter.SetBounds(662, 105, 150, 34); SetupButton(btnResetFilter, "Сброс поиска", "btnResetFilter", btnResetFilter_Click);
        btnReload.SetBounds(822, 105, 130, 34); SetupButton(btnReload, "Обновить", "btnReload", btnReload_Click);

        gridResults.SetBounds(18, 155, 1382, 430);
        gridResults.Name = "gridResults"; gridResults.ReadOnly = true; gridResults.AllowUserToAddRows = false;
        gridResults.MultiSelect = false; gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.RowHeadersVisible = false; gridResults.BackgroundColor = SystemColors.Window;
        gridResults.Columns.Add(MakeColumn("colId", "Id", "Id", 65));
        gridResults.Columns.Add(MakeColumn("colDriver", "Пилот", "Driver", 180));
        gridResults.Columns.Add(MakeColumn("colCar", "Автомобиль", "Car", 160));
        gridResults.Columns.Add(MakeColumn("colTrack", "Трасса", "Track", 240));
        gridResults.Columns.Add(MakeColumn("colLapSeconds", "Время, с", "LapSeconds", 110));
        gridResults.SelectionChanged += gridResults_SelectionChanged;

        btnSaveJson.SetBounds(18, 600, 135, 34); SetupButton(btnSaveJson, "В JSON", "btnSaveJson", btnSaveJson_Click);
        btnSaveXml.SetBounds(163, 600, 135, 34); SetupButton(btnSaveXml, "В XML", "btnSaveXml", btnSaveXml_Click);
        btnLoadJson.SetBounds(308, 600, 135, 34); SetupButton(btnLoadJson, "Из JSON", "btnLoadJson", btnLoadJson_Click);
        btnLoadXml.SetBounds(453, 600, 135, 34); SetupButton(btnLoadXml, "Из XML", "btnLoadXml", btnLoadXml_Click);
        lblStatus.SetBounds(18, 647, 1382, 32); lblStatus.Name = "lblStatus"; lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Text = "Готово"; lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStorage.SetBounds(18, 685, 1382, 42); lblStorage.Name = "lblStorage"; lblStorage.AutoEllipsis = true;

        Controls.AddRange(new Control[] { lblDriver, lblCar, lblTrack, lblSeconds, txtDriver, cmbCar, cmbTrack, txtSeconds,
            btnAdd, btnUpdate, btnDelete, btnClear, lblSearch, txtSearch, cmbTrackFilter, btnFilter, btnResetFilter, btnReload,
            gridResults, btnSaveJson, btnSaveXml, btnLoadJson, btnLoadXml, lblStatus, lblStorage });

        AcceptButton = btnAdd;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1420, 745);
        MinimumSize = new Size(1200, 650);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RaceLog — каталог и база результатов заездов";
        Font = new Font("Segoe UI", 9.5F);
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static Label MakeLabel(string text, int x, int y) =>
        new() { Text = text, Location = new Point(x, y), AutoSize = true };

    private static DataGridViewTextBoxColumn MakeColumn(string name, string header, string property, int minWidth) =>
        new() { Name = name, HeaderText = header, DataPropertyName = property, SortMode = DataGridViewColumnSortMode.NotSortable, MinimumWidth = minWidth };

    private static void SetupButton(Button button, string text, string name, EventHandler handler)
    {
        button.Name = name; button.Text = text; button.UseVisualStyleBackColor = true;
        button.Click += handler;
    }
}
