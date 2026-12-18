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
                window.ShowLyric(label + Environment.NewLine + "Linha de controle");
                window.UpdateLayout();
                if (display.Text != label + " Linha de controle") throw new InvalidOperationException("WPF text mismatch");
            }
            window.SetMaxLines(2);
            string block = new string('A', 38) + Environment.NewLine + "Segunda";
            window.ShowLyric(block);
            window.UpdateLayout();
            if (display.Text.Replace("\r", "") != block.Replace("\r", "")) throw new InvalidOperationException("Two lines");
            window.SetMaxLines(1);
            window.ClearDisplay();
            if (display.Text.Length != 0) throw new InvalidOperationException("WPF clear failed");
        }
        window.Close();
        app.Shutdown();
        Console.WriteLine("V121_WPF window=true controlLabels=18 clears=3 twoLineBlocks=3 liveAudio=false autoApproval=false");
    }
}
