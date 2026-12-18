using System.Windows;
using Lyravoxen;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var app = new System.Windows.Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var window = new ProjectionWindow();
        window.Show();
        window.UpdateLayout();
        var display = window.FindName("LyricDisplay") as System.Windows.Controls.TextBlock;
        if (!window.IsVisible || display is null) throw new InvalidOperationException("Output unavailable");
        window.SetMaxLines(1);
        foreach (var n in new[]{4,8,6})
        {
            for (var i=1; i<=n; i++)
            {
                string label = $"Controle {n} / {i}";
                window.ShowLyric(label);
                window.UpdateLayout();
                if (display.Text != label) throw new InvalidOperationException("WPF text mismatch");
            }
            window.ClearDisplay();
            if (display.Text.Length != 0) throw new InvalidOperationException("WPF clear failed");
        }
        window.Close();
        app.Shutdown();
        Console.WriteLine("V121_WPF window=true controlLabels=18 clears=3 liveAudio=false autoApproval=false");
    }
}
