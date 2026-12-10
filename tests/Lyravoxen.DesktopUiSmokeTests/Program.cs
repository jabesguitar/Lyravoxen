using System.Diagnostics;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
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
Window? mainWindow = null;
try
{
    app = Application.Launch(new ProcessStartInfo
    {
        FileName = executable,
        WorkingDirectory = Path.GetDirectoryName(executable)!
    });

    using var automation = new UIA3Automation();
    var deadline = DateTime.UtcNow.AddSeconds(60);

    // WPF may expose its configured splash screen before MainWindow. Do not
    // mistake that transient top-level window for the application main window.
    while (DateTime.UtcNow < deadline)
    {
        mainWindow = app.GetAllTopLevelWindows(automation)
            .FirstOrDefault(window =>
                (window.Title ?? string.Empty).Contains(
                    "Estúdio de Letras",
                    StringComparison.OrdinalIgnoreCase));

        if (mainWindow is not null)
            break;

        if (app.Process.HasExited)
            throw new InvalidOperationException(
                $"Lyravoxen exited before its main window appeared (exit code {app.Process.ExitCode}).");

        Thread.Sleep(TimeSpan.FromMilliseconds(500));
    }

    if (mainWindow is null)
    {
        var observed = app.GetAllTopLevelWindows(automation)
            .Select(window => string.IsNullOrWhiteSpace(window.Title) ? "<untitled>" : window.Title)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        throw new InvalidOperationException(
            "Lyravoxen did not expose the expected 'Estúdio de Letras' main window within 60 seconds. " +
            $"Observed top-level windows: {string.Join(" | ", observed)}.");
    }

    if (!mainWindow.IsEnabled)
        throw new InvalidOperationException("Lyravoxen main window is present but not enabled.");

    var title = mainWindow.Title ?? string.Empty;
    var version = FileVersionInfo.GetVersionInfo(executable).FileVersion ?? "unknown";
    Console.WriteLine(
        $"PASS: WPF main window launched through UI Automation. Title='{title}'; FileVersion={version}.");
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
        try
        {
            app.Close();
            if (!app.Process.WaitForExit(5000) && !app.Process.HasExited)
                app.Process.Kill(entireProcessTree: true);
        }
        catch
        {
            try
            {
                if (!app.Process.HasExited)
                    app.Process.Kill(entireProcessTree: true);
            }
            catch { /* The runner remains the final cleanup boundary. */ }
        }

        app.Dispose();
    }
}
