using System.Diagnostics;
using FlaUI.Core;
using FlaUI.UIA3;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: Lyravoxen.DesktopUiSmokeTests <path-to-published-exe>");
    return 2;
}

var executable = Path.GetFullPath(args[0]);
if (!File.Exists(executable))
{
    Console.Error.WriteLine($"Published application was not found: {executable}");
    return 3;
}

Application? app = null;
try
{
    app = Application.Launch(new ProcessStartInfo
    {
        FileName = executable,
        WorkingDirectory = Path.GetDirectoryName(executable)!
    });

    using var automation = new UIA3Automation();
    var window = app.GetMainWindow(automation, TimeSpan.FromSeconds(60));
    if (window is null)
        throw new InvalidOperationException("Lyravoxen did not expose a main window within 60 seconds.");

    if (!window.IsEnabled)
        throw new InvalidOperationException("Lyravoxen main window is present but not enabled.");

    var title = window.Title ?? string.Empty;
    if (!title.Contains("Estúdio de Letras", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"Unexpected main window title: '{title}'.");

    var version = FileVersionInfo.GetVersionInfo(executable).FileVersion ?? "unknown";
    Console.WriteLine($"PASS: WPF main window launched through UI Automation. Title='{title}'; FileVersion={version}.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"FAIL: desktop UI smoke test: {ex}");
    return 1;
}
finally
{
    if (app is not null)
    {
        try { app.Close(); }
        catch { /* The runner will clean up the process if shutdown is already in progress. */ }
        app.Dispose();
    }
}
