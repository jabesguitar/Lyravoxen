using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;

if (args.Length == 1 && args[0] == "--projection-evidence-selftest")
{
    YouTubeNativeLab.VerifyProjectionDiagnostic();
    return 0;
}

if (args.Length == 2 && args[0] == "--published-projection-contract")
{
    PublishedProjectionContract.Verify(args[1]);
    return 0;
}

var lab = args.Length == 3 && args[1] == "--youtube-lab" ? Path.GetFullPath(args[2]) : null;
if (args.Length != 1 && lab is null)
{
    Console.Error.WriteLine("Usage: Lyravoxen.DesktopUiSmokeTests <path-to-published-exe> [--youtube-lab <output-directory>]");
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
    WhisperNoAvxPublishedSmoke.Verify(Path.GetDirectoryName(executable)!);
    PublishedAcousticSmoke.Verify(Path.GetDirectoryName(executable)!);
    PublishedProjectionContract.Verify(Path.GetDirectoryName(executable)!);
    var launch = new ProcessStartInfo
    {
        FileName = executable,
        WorkingDirectory = Path.GetDirectoryName(executable)!
    };
    if (lab is not null)
    {
        Directory.CreateDirectory(lab);
        launch.Environment["LYRAVOXEN_YOUTUBE_LAB_DIR"] = lab;
        launch.Environment["LYRAVOXEN_YOUTUBE_LAB_AUTOPLAY"] = "1";
    }
    app = Application.Launch(launch);
    using var automation = new UIA3Automation();
    var deadline = DateTime.UtcNow.AddSeconds(90);
    IReadOnlyList<string> observedTitles = Array.Empty<string>();
    Exception? lastAutomationError = null;

    while (DateTime.UtcNow < deadline)
    {
        if (app.HasExited)
            throw new InvalidOperationException($"Lyravoxen exited before its main window appeared (exit code {app.ExitCode}).");

        // Keep EnumWindows limited to Win32 metadata. UI Automation COM calls
        // are performed only after the native enumeration callback has returned.
        var candidates = FindCandidateWindows(app.ProcessId, out observedTitles);
        foreach (var candidate in candidates)
        {
            try
            {
                mainWindow = automation.FromHandle(candidate.Handle).AsWindow();
                if (mainWindow is not null) break;
            }
            catch (Exception ex) when (ex is COMException or TimeoutException)
            {
                lastAutomationError = ex;
            }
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

    if (!mainWindow.Title.Contains("Estúdio de Letras", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"Unexpected WPF main window title: '{mainWindow.Title}'.");

    if (!mainWindow.IsEnabled)
        throw new InvalidOperationException("Lyravoxen main window is present but not enabled.");

    var aiTab = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AiWorkspaceTab"));
    if (aiTab is null)
        throw new InvalidOperationException("A aba lateral Assistente IA não foi encontrada.");
    aiTab.AsTabItem().Select();

    var aiDeadline = DateTime.UtcNow.AddSeconds(15);
    var aiReady = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AiStudioReady"));
    while (aiReady is null && DateTime.UtcNow < aiDeadline)
    {
        Thread.Sleep(250);
        aiReady = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AiStudioReady"));
    }
    if (aiReady is null)
        throw new InvalidOperationException("A aba Assistente IA foi selecionada, mas o workspace permaneceu vazio.");

    // The branding footer occupies only the left navigation column. Content
    // must extend below the top of the logo and never overlap the logo horizontally.
    var workspaceTabs = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("WorkspaceTabs"));
    if (workspaceTabs is null)
        throw new InvalidOperationException("A navegação Principal (WorkspaceTabs) não foi encontrada.");
    var brandLogo = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("SidebarBrandLogo"));
    if (brandLogo is null)
        throw new InvalidOperationException("O logotipo Principal (SidebarBrandLogo) não foi encontrado.");
    var tabsBounds = workspaceTabs.BoundingRectangle;
    var logoBounds = brandLogo.BoundingRectangle;
    Console.WriteLine($"R4 geometry: WorkspaceTabs={tabsBounds}; SidebarBrandLogo={logoBounds}");
    if (tabsBounds.Width <= 0 || tabsBounds.Height <= 0 || logoBounds.Width <= 0 || logoBounds.Height <= 0)
        throw new InvalidOperationException("A navegação ou o logotipo possui geometria vazia.");
    // Grid does not guarantee a WPF UI Automation peer. Use accessible TextBlocks.
    var status = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AiStudioStatus"));
    if (status is null) throw new InvalidOperationException("Estado inferior do Estúdio IA ausente.");
    var statusBounds = status.BoundingRectangle;
    var titleBounds = aiReady.BoundingRectangle;
    Console.WriteLine($"Workspace: title={titleBounds}; status={statusBounds}");
    if (titleBounds.Width <= 0 || statusBounds.Width <= 0 || statusBounds.Height <= 0 ||
        titleBounds.Left < logoBounds.Right || statusBounds.Left < logoBounds.Right ||
        statusBounds.Bottom <= logoBounds.Top + 2)
        throw new InvalidOperationException("O rodapé lateral invade ou reduz a área útil do workspace.");

    foreach(var id in new[]{"StudioAcousticReference","StudioAcousticReview","StudioMusicResults"}){
        var control=mainWindow.FindFirstDescendant(cf=>cf.ByAutomationId(id));
        if(control is null || control.BoundingRectangle.Width<=0 || control.BoundingRectangle.Height<=0) throw new InvalidOperationException("V165 missing visible control: "+id);
    }
    Console.WriteLine("V165 studio controls visible; not acoustic acceptance.");
    var updatesNav = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AiEngineUpdatesNav"));
    if (updatesNav is null) throw new InvalidOperationException("Área de Atualizações ausente.");
    updatesNav.AsButton().Invoke();
    var reviewDeadline = DateTime.UtcNow.AddSeconds(10);
    var accept = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateAccept"));
    var defer = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateDefer"));
    var download = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateDownload"));
    while ((accept is null || defer is null || download is null) && DateTime.UtcNow < reviewDeadline)
    {
        Thread.Sleep(200);
        accept = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateAccept"));
        defer = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateDefer"));
        download = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("EngineUpdateDownload"));
    }
    if (accept is null || defer is null || download is null || accept.IsEnabled || defer.IsEnabled || download.IsEnabled)
        throw new InvalidOperationException("Atualizações não devem permitir decisão/download sem selecionar revisão.");
    Console.WriteLine("PASS: painel de atualizações e controles de consentimento inicialmente bloqueados.");

    var liveTab = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("LiveWorkspaceTab"));
    if (liveTab is null) throw new InvalidOperationException("Aba Ao Vivo ausente.");
    liveTab.AsTabItem().Select();
    var liveDeadline = DateTime.UtcNow.AddSeconds(10);
    var aiButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("GeminiLiveSyncButton"));
    var exitButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("ExitProjectionButton"));
    while ((aiButton is null || exitButton is null) && DateTime.UtcNow < liveDeadline)
    {
        Thread.Sleep(200);
        aiButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("GeminiLiveSyncButton"));
        exitButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("ExitProjectionButton"));
    }
    if (aiButton is null || exitButton is null)
        throw new InvalidOperationException("Controles de IA ou de saída da projeção ausentes.");
    var aiBounds = aiButton.BoundingRectangle;
    var exitBounds = exitButton.BoundingRectangle;
    Console.WriteLine($"Live: IA={aiBounds}; exit={exitBounds}");
    if (aiBounds.Width <= 0 || aiBounds.Height <= 0 ||
        Math.Abs(aiBounds.Width - aiBounds.Height) > 2 || aiBounds.Width >= exitBounds.Width ||
        exitBounds.Left < aiBounds.Right || tabsBounds.Right - exitBounds.Right > tabsBounds.Width * 0.20)
        throw new InvalidOperationException("O controle IA deve ser compacto/quadrado e a saída deve permanecer à direita.");

    if (Environment.GetEnvironmentVariable("LYRAVOXEN_V166_LAYOUT_EVIDENCE") is string layoutEvidence)
    {
        Directory.CreateDirectory(layoutEvidence);
        var receipts = new List<object>();
        void Shot(string label)
        {
            Thread.Sleep(900);
            var bounds = mainWindow.BoundingRectangle;
            if (bounds.Width < 320 || bounds.Height < 240) throw new InvalidOperationException("Empty capture");
            var dest = Path.Combine(layoutEvidence, label + ".png");
            using (var capture = FlaUI.Core.Capturing.Capture.Element(mainWindow)) capture.ToFile(dest);
            receipts.Add(new { label, width = bounds.Width, height = bounds.Height, sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(dest))) });
        }
        var live=mainWindow.FindFirstDescendant(cf=>cf.ByAutomationId("LiveWorkspaceTab")) ?? throw new InvalidOperationException("Live tab absent");
        live.AsTabItem().Select();
        Thread.Sleep(500);
        var syncTab=mainWindow.FindFirstDescendant(cf=>cf.ByAutomationId("EngineSyncTab")) ?? throw new InvalidOperationException("Synchronization tab absent");
        syncTab.AsTabItem().Select();
        Shot("A2-engine-panel");
        var elements=new Dictionary<string,FlaUI.Core.AutomationElements.AutomationElement>();
        foreach(var id in new[]{"EngineStatusPanel","EngineActionsButton","EngineLoadState","EngineLyricsState","EngineSyncState","EngineProjectionState","EnginePrepareReference","EngineActivityExpander","EngineProjectionPreview"})
        {
            var element=mainWindow.FindFirstDescendant(cf=>cf.ByAutomationId(id)) ?? throw new InvalidOperationException("Engine panel control missing: "+id);
            var r=element.BoundingRectangle;
            Console.WriteLine("V171_GEOMETRY "+id+" "+r);
            if(r.Width<25||r.Height<10||r.Bottom>mainWindow.BoundingRectangle.Bottom||r.Right>mainWindow.BoundingRectangle.Right)throw new InvalidOperationException("Engine panel control outside viewport: "+id);
            elements.Add(id,element);
        }
        if(elements["EngineProjectionPreview"].BoundingRectangle.Top<elements["EngineProjectionState"].BoundingRectangle.Bottom)
            throw new InvalidOperationException("Projection preview overlaps engine status");
        if(elements["EngineSyncState"].Name.Contains("Sincronizado (automático)",StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Unexpected automatic-sync claim on empty launch");
        File.WriteAllText(Path.Combine(layoutEvidence, "layout-screens.json"), System.Text.Json.JsonSerializer.Serialize(receipts));
        Console.WriteLine("V171_ENGINE_PANEL visible controls=8; preview below status; no automatic alignment acceptance");
    }
    if (lab is not null) YouTubeNativeLab.Run(mainWindow, lab);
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

static IReadOnlyList<WindowCandidate> FindCandidateWindows(int processId, out IReadOnlyList<string> observedTitles)
{
    var titles = new List<string>();
    var candidates = new List<WindowCandidate>();

    NativeMethods.EnumWindows((handle, _) =>
    {
        NativeMethods.GetWindowThreadProcessId(handle, out var ownerProcessId);
        if (ownerProcessId != (uint)processId) return true;

        var title = GetWindowTitle(handle);
        if (!string.IsNullOrWhiteSpace(title))
        {
            titles.Add(title);
            if (title.Contains("Estúdio de Letras", StringComparison.OrdinalIgnoreCase))
                candidates.Add(new WindowCandidate(handle, title));
        }

        return true;
    }, IntPtr.Zero);

    observedTitles = titles.ToArray();
    return candidates;
}

static string GetWindowTitle(IntPtr handle)
{
    var buffer = new StringBuilder(512);
    _ = NativeMethods.GetWindowText(handle, buffer, buffer.Capacity);
    return buffer.ToString();
}

internal sealed record WindowCandidate(IntPtr Handle, string Title);

internal static class NativeMethods
{
    internal delegate bool EnumWindowsProc(IntPtr handle, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool EnumWindows(EnumWindowsProc callback, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern uint GetWindowThreadProcessId(IntPtr handle, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern int GetWindowText(IntPtr handle, StringBuilder text, int maxCount);
}
