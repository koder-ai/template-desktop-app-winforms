using System.Diagnostics;

namespace my_app;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void OpenKoder_Click(object? sender, EventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://koder.com",
            UseShellExecute = true
        });
    }
}