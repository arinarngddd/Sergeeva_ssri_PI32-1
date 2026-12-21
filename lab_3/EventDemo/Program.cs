namespace EventDemo;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}

public class Form1 : Form
{
    private readonly TextBox txtDraft = new() { Name = "txtDraft", Width = 260 };
    private readonly Button btnShow = new() { Name = "btnShow", Text = "Показать", AutoSize = true };
    private readonly Label lblResult = new() { Name = "lblResult", AutoSize = true };

    public Form1()
    {
        Text = "Пример события";
        ClientSize = new Size(420, 160);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), FlowDirection = FlowDirection.TopDown };
        panel.Controls.AddRange([txtDraft, btnShow, lblResult]);
        Controls.Add(panel);
        btnShow.Click += btnShow_Click;
    }

    private void btnShow_Click(object? sender, EventArgs e)
    {
        string text = txtDraft.Text.Trim();
        lblResult.Text = text.Length == 0 ? "Введите текст" : text;
    }
}
