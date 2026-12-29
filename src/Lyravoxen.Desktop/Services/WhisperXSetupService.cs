using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>
/// Runs the bundled WhisperX preparation workflow without requiring the operator to open PowerShell.
/// The script installs user-scoped prerequisites, prepares the CPU environment and verifies the
/// pinned Portuguese model before enabling the optional local backend.
/// </summary>
public static class WhisperXSetupService
{
    private const string PortableMarker = "lyravoxen.portable";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string DataRoot
    {
        get
        {
            var portableRoot = Path.Combine(AppContext.BaseDirectory, "data", "ai-runtime");
            if (File.Exists(Path.Combine(AppContext.BaseDirectory, PortableMarker)) &&
                CanWriteDirectory(Path.GetDirectoryName(portableRoot)!))
                return portableRoot;

            return Path.Combine(
                Lyravoxen.AppDataPath.LocalApplicationData,
                "Lyravoxen");
        }
    }

    public static string SettingsPath
    {
        get
        {
            var directory = File.Exists(Path.Combine(AppContext.BaseDirectory, PortableMarker))
                ? DataRoot
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Lyravoxen");
            return Path.Combine(directory, "whisperx-alignment.json");
        }
    }

    public static bool IsPrepared
    {
        get
        {
            try
            {
                var root = DataRoot;
                var python = Path.Combine(root, "whisperx-env", "Scripts", "python.exe");
                var model = Path.Combine(root, "WhisperXModels");
                var manifestPath = Path.Combine(root, "whisperx-pt-environment.json");
                var ffmpegPathFile = Path.Combine(root, "ffmpeg.path");
                var ffmpeg = File.Exists(ffmpegPathFile) ? File.ReadAllText(ffmpegPathFile).Trim() : "";
                if (!File.Exists(python) || !Directory.Exists(model) ||
                    !File.Exists(manifestPath) || string.IsNullOrWhiteSpace(ffmpeg) || !File.Exists(ffmpeg))
                    return false;

                return IsValidOfflineManifest(manifestPath, model);
            }
            catch { return false; }
        }
    }

    internal static bool IsValidOfflineManifest(string manifestPath, string modelDirectory)
    {
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(manifestPath));
            var json = manifest.RootElement;
            return json.ValueKind == JsonValueKind.Object &&
                HasString(json, "status", "verified_offline") &&
                HasString(json, "language", "pt") &&
                HasString(json, "device", "cpu") &&
                HasString(json, "alignment_model", "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese") &&
                HasBoolean(json, "offline", true) &&
                HasSamePath(json, "model_directory", modelDirectory);
        }
        catch { return false; }
    }

    private static bool HasString(JsonElement root, string property, string expected) =>
        root.TryGetProperty(property, out var value) &&
        value.ValueKind == JsonValueKind.String &&
        string.Equals(value.GetString(), expected, StringComparison.Ordinal);

    private static bool HasBoolean(JsonElement root, string property, bool expected) =>
        root.TryGetProperty(property, out var value) &&
        (value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False) &&
        value.GetBoolean() == expected;

    private static bool HasSamePath(JsonElement root, string property, string expectedPath)
    {
        if (!root.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.String)
            return false;

        var actualPath = value.GetString();
        if (string.IsNullOrWhiteSpace(actualPath))
            return false;

        try
        {
            return string.Equals(
                Path.GetFullPath(actualPath),
                Path.GetFullPath(expectedPath),
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        catch { return false; }
    }

    public static async Task PrepareAsync(
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var root = DataRoot;
        if (await ReuseVerifiedInstallationAsync(root, progress, cancellationToken).ConfigureAwait(false))
            return;

        var script = Path.Combine(AppContext.BaseDirectory, "ai", "whisperx-aligner", "prepare_whisperx_pt.ps1");
        if (!File.Exists(script))
            throw new FileNotFoundException(
                "O assistente de preparação WhisperX não foi incluído neste pacote. Reinstale usando o instalador ou portable mais recente.",
                script);

        Directory.CreateDirectory(root);
        var shell = FindPowerShell();
        var start = new ProcessStartInfo
        {
            FileName = shell,
            WorkingDirectory = AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("-NoLogo");
        start.ArgumentList.Add("-NoProfile");
        start.ArgumentList.Add("-NonInteractive");
        start.ArgumentList.Add("-ExecutionPolicy");
        start.ArgumentList.Add("Bypass");
        start.ArgumentList.Add("-File");
        start.ArgumentList.Add(script);
        start.ArgumentList.Add("-Install");
        start.ArgumentList.Add("-PreparePortugueseModel");
        start.ArgumentList.Add("-OfflineVerify");
        start.ArgumentList.Add("-HashModelFiles");
        start.ArgumentList.Add("-Root");
        start.ArgumentList.Add(root);

        using var process = new Process { StartInfo = start, EnableRaisingEvents = true };
        if (!process.Start())
            throw new InvalidOperationException("Não foi possível iniciar o assistente de instalação da IA.");

        var stdoutTask = PumpLinesAsync(process.StandardOutput, progress, cancellationToken);
        var stderrTask = PumpLinesAsync(process.StandardError, progress, cancellationToken);
        try
        {
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            var terminated = await WorkerProcessLifecycle.TerminateTreeAsync(process).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stdoutTask).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stderrTask).ConfigureAwait(false);
            if (!terminated)
                throw new TimeoutException("Não foi possível confirmar o encerramento do assistente WhisperX após o cancelamento.");
            throw;
        }

        if (process.ExitCode != 0)
            throw new InvalidOperationException(
                "A preparação automática da IA não foi concluída. Consulte a mensagem exibida acima e tente novamente.");

        var python = Path.Combine(root, "whisperx-env", "Scripts", "python.exe");
        var modelDirectory = Path.Combine(root, "WhisperXModels");
        var manifest = Path.Combine(root, "whisperx-pt-environment.json");
        if (!File.Exists(python) || !Directory.Exists(modelDirectory) || !File.Exists(manifest))
            throw new InvalidDataException("O assistente terminou sem confirmar Python, modelo pt-BR e manifesto offline.");

        var ffmpegPathFile = Path.Combine(root, "ffmpeg.path");
        var ffmpegExecutable = File.Exists(ffmpegPathFile) ? (await File.ReadAllTextAsync(ffmpegPathFile, cancellationToken)).Trim() : "";
        if (string.IsNullOrWhiteSpace(ffmpegExecutable) || !File.Exists(ffmpegExecutable))
            throw new InvalidDataException("FFmpeg não foi confirmado no caminho registrado pelo assistente.");

        // Do not enable the backend merely because the installer exited successfully.
        // Re-read and validate the complete offline manifest before writing enabled=true.
        if (!IsPrepared)
            throw new InvalidDataException("O manifesto WhisperX não corresponde ao modelo pt-BR CPU verificado no diretório de cache atual.");

        var settings = new
        {
            enabled = true,
            pythonExecutable = python,
            modelDirectory,
            ffmpegExecutable,
            timeoutMinutes = 20
        };
        var settingsPath = SettingsPath;
        Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
        var temporary = settingsPath + ".tmp";
        await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(settings, JsonOptions), cancellationToken)
            .ConfigureAwait(false);
        File.Move(temporary, settingsPath, overwrite: true);
        progress?.Report("IA de canto preparada e verificada offline. O alinhamento continua em revisão antes de qualquer aplicação.");
    }

    private static async Task<bool> ReuseVerifiedInstallationAsync(
        string root,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        // The manifest is written only after the Portuguese model loads in offline mode.
        // Re-running pip and loading the multi-gigabyte model on every Studio click can
        // look like a hung download even when the verified installation is already usable.
        if (!IsPrepared)
            return false;

        var python = Path.Combine(root, "whisperx-env", "Scripts", "python.exe");
        var ffmpegPathFile = Path.Combine(root, "ffmpeg.path");
        var ffmpeg = File.Exists(ffmpegPathFile) ? (await File.ReadAllTextAsync(ffmpegPathFile, cancellationToken).ConfigureAwait(false)).Trim() : "";
        if (!File.Exists(python) || string.IsNullOrWhiteSpace(ffmpeg) || !File.Exists(ffmpeg))
            return false;

        cancellationToken.ThrowIfCancellationRequested();
        progress?.Report("Python, FFmpeg e modelo pt-BR já estão validados localmente. Reutilizando a instalação, sem novo download.");
        var settings = new
        {
            enabled = true,
            pythonExecutable = python,
            modelDirectory = Path.Combine(root, "WhisperXModels"),
            ffmpegExecutable = ffmpeg,
            timeoutMinutes = 20
        };
        var settingsPath = SettingsPath;
        Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
        var temporary = settingsPath + ".tmp";
        await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(settings, JsonOptions), cancellationToken)
            .ConfigureAwait(false);
        File.Move(temporary, settingsPath, overwrite: true);
        progress?.Report("IA de canto pronta. O alinhamento continua em revisão antes de qualquer aplicação.");
        return true;
    }

    private static string FindPowerShell()
    {
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var windowsPowerShell = Path.Combine(system, "WindowsPowerShell", "v1.0", "powershell.exe");
        if (File.Exists(windowsPowerShell)) return windowsPowerShell;
        var command = Environment.GetEnvironmentVariable("PATH")?.Split(Path.PathSeparator)
            .Select(path => Path.Combine(path.Trim('"'), "pwsh.exe"))
            .FirstOrDefault(File.Exists);
        return command ?? "powershell.exe";
    }

    private static async Task PumpLinesAsync(
        StreamReader reader, IProgress<string>? progress, CancellationToken cancellationToken)
    {
        while (true)
        {
            var line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (line is null) break;
            if (!string.IsNullOrWhiteSpace(line)) progress?.Report(line.Trim());
        }
    }

    private static bool CanWriteDirectory(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
            var probe = Path.Combine(directory, ".lyravoxen-write-test-" + Guid.NewGuid().ToString("N"));
            File.WriteAllText(probe, "ok");
            File.Delete(probe);
            return true;
        }
        catch { return false; }
    }
}
