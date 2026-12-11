using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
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
    var deadline = DateTime.UtcNow.AddSeconds(90);
    IReadOnlyList<string> observedTitles = Array.Empty<string>();
    Exception? lastAutomationError = null;

    while (DateTime.UtcNow < deadline)
    {
        if (app.HasExited)
            throw new InvalidOperationException($"Lyravoxen exited before its main window appeared (exit code {app.ExitCode}).");

        try
        {
            mainWindow = FindMainWindow(app, automation, out observedTitles, out var queryError);
            lastAutomationError = queryError ?? lastAutomationError;
        }
        catch (COMException ex)
        {
            lastAutomationError = ex;
        }

        if (mainWindow is not null) break;
        Thread.Sleep(TimeSpan.FromMilliseconds(500));
    }

    if (mainWindow is null)
    {
        var diagnostic = lastAutomationError is null ? "" : $" Last UI Automation error: {lastAutomationError.Message}";
        throw new InvalidOperationException(
            "Lyravoxen did not expose the expected 'Estúdio de Letras' main window within 90 seconds. " +
            $"Process windows observed: {string.Join(" | ", observedTitles)}.{diagnostic}");
    }

    if (!mainWindow.IsEnabled)
        throw new InvalidOperationException("Lyravoxen main window is present but not enabled.");

    var title = mainWindow.Title ?? string.Empty;
    var version = FileVersionInfo.GetVersionInfo(executable).FileVersion ?? "unknown";
    Console.WriteLine($"PASS: WPF main window launched through FlaUI. Title='{title}'; FileVersion={version}.");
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
            app.Close(killIfCloseFails: false);
            if (!app.HasExited) app.Kill();
        }
        catch
        {
            try { if (!app.HasExited) app.Kill(); }
            catch { /* The runner remains the final cleanup boundary. */ }
        }
        app.Dispose();
    }
}

static Window? FindMainWindow(
    Application app,
    UIA3Automation automation,
    out IReadOnlyList<string> observedTitles,
    out Exception? queryError)
{
    var titles = new List<string>();
    Window? found = null;
    Exception? localQueryError = null;
    queryError = null;

    NativeMethods.EnumWindows((handle, _) =>
    {
        NativeMethods.GetWindowThreadProcessId(handle, out var processId);
        if (processId != (uint)app.ProcessId) return true;

        var title = GetWindowTitle(handle);
        if (!string.IsNullOrWhiteSpace(title)) titles.Add(title);
        if (!title.Contains("Estúdio de Letras", StringComparison.OrdinalIgnoreCase)) return true;

        try
        {
            found = automation.FromHandle(handle).AsWindow();
            return false;
        }
        catch (Exception ex) when (ex is COMException or TimeoutException)
        {
            localQueryError = ex;
            return true;
        }
    }, IntPtr.Zero);

    queryError = localQueryError;
    observedTitles = titles.ToArray();
    return found;
}

static string GetWindowTitle(IntPtr handle)
{
    var buffer = new StringBuilder(512);
    _ = NativeMethods.GetWindowText(handle, buffer, buffer.Capacity);
    return buffer.ToString();
}

internal static class NativeMethods
{
    internal delegate bool EnumWindowsProc(IntPtr handle, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern bool EnumWindows(EnumWindowsProc callback, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern uint GetWindowThreadProcessId(IntPtr handle, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern int GetWindowText(IntPtr handle, StringBuilder text, int maxCount);
}
