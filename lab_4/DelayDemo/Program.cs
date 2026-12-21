namespace DelayDemo;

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
    private readonly Button start = new() { Name = "start", Text = "Начать", AutoSize = true };
    private readonly Label status = new() { Name = "status", AutoSize = true, Text = "Готово к запуску" };

    public Form1()
    {
        Text = "Ожидание без блокировки";
        ClientSize = new Size(420, 160);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), FlowDirection = FlowDirection.TopDown };
        panel.Controls.AddRange([start, new TextBox { Width = 320, PlaceholderText = "Введите текст во время ожидания" }, status]);
        Controls.Add(panel);
        start.Click += StartClicked;
    }

    private async void StartClicked(object? sender, EventArgs e)
    {
        start.Enabled = false;
        status.Text = "Подождите две секунды";
        await Task.Delay(TimeSpan.FromSeconds(2));
        if (IsDisposed || Disposing) return;
        status.Text = "Ожидание завершено";
        start.Enabled = true;
    }
}
