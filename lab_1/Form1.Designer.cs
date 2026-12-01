namespace lab_1;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox txtDriver = null!;
    private Button btnAdd = null!;
    private ListBox lstResults = null!;
    private Label lblStatus = null!;
    private Label lblDriver = null!;
    private ComboBox cmbCar = null!;
    private ComboBox cmbTrack = null!;
    private TextBox txtTime = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private Label lblCar = null!;
    private Label lblTrack = null!;
    private Label lblTime = null!;
    private Label lblResults = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtDriver = new TextBox();
        btnAdd = new Button();
        lstResults = new ListBox();
        lblStatus = new Label();
        lblDriver = new Label();
        cmbCar = new ComboBox();
        cmbTrack = new ComboBox();
        txtTime = new TextBox();
        btnDelete = new Button();
        btnClear = new Button();
        lblCar = new Label();
        lblTrack = new Label();
        lblTime = new Label();
        lblResults = new Label();
        SuspendLayout();
        // 
        // txtDriver
        // 
        txtDriver.Location = new Point(24, 54);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new Size(250, 27);
        txtDriver.TabIndex = 0;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(24, 340);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(112, 38);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // lstResults
        // 
        lstResults.FormattingEnabled = true;
        lstResults.HorizontalScrollbar = true;
        lstResults.ItemHeight = 20;
        lstResults.Location = new Point(304, 54);
        lstResults.Name = "lstResults";
        lstResults.SelectionMode = SelectionMode.One;
        lstResults.Size = new Size(652, 284);
        lstResults.TabIndex = 6;
        // 
        // lblStatus
        // 
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Location = new Point(24, 434);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(932, 48);
        lblStatus.TabIndex = 10;
        lblStatus.Text = "Введите данные заезда";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDriver
        // 
        lblDriver.AutoSize = true;
        lblDriver.Location = new Point(24, 29);
        lblDriver.Name = "lblDriver";
        lblDriver.Size = new Size(51, 20);
        lblDriver.TabIndex = 11;
        lblDriver.Text = "Пилот";
        // 
        // cmbCar
        // 
        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.FormattingEnabled = true;
        cmbCar.Items.AddRange(new object[] { "Street", "Sport", "Prototype" });
        cmbCar.Location = new Point(24, 124);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new Size(250, 28);
        cmbCar.TabIndex = 1;
        // 
        // cmbTrack
        // 
        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.FormattingEnabled = true;
        cmbTrack.Items.AddRange(new object[] { "Учебный овал", "Городское кольцо", "Спринт" });
        cmbTrack.Location = new Point(24, 194);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new Size(250, 28);
        cmbTrack.TabIndex = 2;
        // 
        // txtTime
        // 
        txtTime.Location = new Point(24, 264);
        txtTime.Name = "txtTime";
        txtTime.Size = new Size(250, 27);
        txtTime.TabIndex = 3;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(304, 356);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(220, 38);
        btnDelete.TabIndex = 7;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(146, 340);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(128, 38);
        btnClear.TabIndex = 5;
        btnClear.Text = "Очистить поля";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        // 
        // lblCar
        // 
        lblCar.AutoSize = true;
        lblCar.Location = new Point(24, 99);
        lblCar.Name = "lblCar";
        lblCar.Size = new Size(86, 20);
        lblCar.TabIndex = 12;
        lblCar.Text = "Автомобиль";
        // 
        // lblTrack
        // 
        lblTrack.AutoSize = true;
        lblTrack.Location = new Point(24, 169);
        lblTrack.Name = "lblTrack";
        lblTrack.Size = new Size(50, 20);
        lblTrack.TabIndex = 13;
        lblTrack.Text = "Трасса";
        // 
        // lblTime
        // 
        lblTime.AutoSize = true;
        lblTime.Location = new Point(24, 239);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(91, 20);
        lblTime.TabIndex = 14;
        lblTime.Text = "Время круга, с";
        // 
        // lblResults
        // 
        lblResults.AutoSize = true;
        lblResults.Location = new Point(304, 29);
        lblResults.Name = "lblResults";
        lblResults.Size = new Size(136, 20);
        lblResults.TabIndex = 15;
        lblResults.Text = "Результаты заездов";
        // 
        // Form1
        // 
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 500);
        Controls.Add(lblResults);
        Controls.Add(lblTime);
        Controls.Add(lblTrack);
        Controls.Add(lblCar);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(txtTime);
        Controls.Add(cmbTrack);
        Controls.Add(cmbCar);
        Controls.Add(lblDriver);
        Controls.Add(lblStatus);
        Controls.Add(lstResults);
        Controls.Add(btnAdd);
        Controls.Add(txtDriver);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Журнал заездов";
        ResumeLayout(false);
        PerformLayout();
    }
}
