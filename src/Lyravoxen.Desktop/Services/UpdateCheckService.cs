using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Lyravoxen.Services;

public sealed record MotorUpdateCheckResult(
    string CurrentBuildDate,
    string YtDlpCurrentVersion,
    string YtDlpLatestVersion,
    bool YtDlpUpdateAvailable,
    bool YtDlpInstalled,
    bool WhisperNoAvxReady,
    bool FfmpegReady,
    bool TesseractReady,
    string SummaryLine);

/// <summary>
/// Lightweight, non-blocking update & readiness checker for the Lyravoxen sync engine
/// (build timestamp, yt-dlp version vs GitHub latest, Whisper NoAVX, ffmpeg, Tesseract).
/// </summary>
public static class UpdateCheckService
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(6)
    };

    static UpdateCheckService()
    {
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen-Desktop/1.0");
    }

    public static async Task<MotorUpdateCheckResult> CheckMotorStatusAsync(CancellationToken ct = default)
    {
        string buildDate = "desconhecida";
        try
        {
            var exePath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(exePath) && File.Exists(exePath))
                buildDate = File.GetLastWriteTime(exePath).ToString("dd/MM/yyyy HH:mm");
        }
        catch { }

        var ytDlpPath = ResolveYtDlpPath();
        var ffmpegPath = FastLookaheadSyncService.ResolveFfmpegPath();
        var whisperDll = Path.Combine(AppContext.BaseDirectory, "runtimes", "noavx", "win-x64", "whisper.dll");
        var tessDll = Path.Combine(AppContext.BaseDirectory, "ai", "acoustic-shadow", "ocr", "libtesseract-5.dll");

        bool ytDlpInstalled = !string.IsNullOrWhiteSpace(ytDlpPath) && File.Exists(ytDlpPath);
        bool ffmpegReady = !string.IsNullOrWhiteSpace(ffmpegPath) && File.Exists(ffmpegPath);
        bool whisperReady = File.Exists(whisperDll);
        bool tessReady = File.Exists(tessDll);

        string currentYtDlp = ytDlpInstalled ? await RunVersionQuickAsync(ytDlpPath!, ct) : "não encontrado";
        string latestYtDlp = await FetchLatestYtDlpTagAsync(ct);

        bool updateAvailable = ytDlpInstalled &&
            !string.IsNullOrWhiteSpace(currentYtDlp) &&
            !string.IsNullOrWhiteSpace(latestYtDlp) &&
            !string.Equals(currentYtDlp.Trim(), latestYtDlp.Trim(), StringComparison.OrdinalIgnoreCase);

        string summary = updateAvailable
            ? $"Atualização disponível para yt-dlp ({currentYtDlp} -> {latestYtDlp}). Clique em 'Atualizar motor'."
            : $"Motor atualizado (compilação {buildDate}; yt-dlp {currentYtDlp}).";

        return new MotorUpdateCheckResult(
            buildDate,
            currentYtDlp,
            latestYtDlp,
            updateAvailable,
            ytDlpInstalled,
            whisperReady,
            ffmpegReady,
            tessReady,
            summary);
    }

    public static async Task<(bool Ok, string Output)> TryUpdateYtDlpAsync(CancellationToken ct = default)
    {
        var ytDlpPath = ResolveYtDlpPath();
        if (string.IsNullOrWhiteSpace(ytDlpPath) || !File.Exists(ytDlpPath))
            return (false, "yt-dlp.exe não foi encontrado nesta instalação.");

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(60));
            var psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = "-U",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var proc = Process.Start(psi);
            if (proc is null) return (false, "Não foi possível iniciar o yt-dlp.exe.");
            using var reg = timeout.Token.Register(() => { try { proc.Kill(entireProcessTree: true); } catch { } });
            var stdoutTask = proc.StandardOutput.ReadToEndAsync(timeout.Token);
            var stderrTask = proc.StandardError.ReadToEndAsync(timeout.Token);
            await proc.WaitForExitAsync(timeout.Token);
            var combined = ((await stdoutTask) + "\n" + (await stderrTask)).Trim();
            return (proc.ExitCode == 0, string.IsNullOrWhiteSpace(combined) ? "Atualização concluída." : combined);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public static string ResolveYtDlpPath()
    {
        try
        {
            var realLocal = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "Tools", "yt-dlp.exe");
            if (File.Exists(realLocal)) return realLocal;
        }
        catch { }

        var fromLookahead = FastLookaheadSyncService.ResolveYtDlpPath();
        if (!string.IsNullOrWhiteSpace(fromLookahead) && File.Exists(fromLookahead))
            return fromLookahead;

        foreach (var candidate in new[]
        {
            Path.Combine(AppContext.BaseDirectory, "yt-dlp.exe"),
            Path.Combine(AppContext.BaseDirectory, "Tools", "yt-dlp.exe")
        })
        {
            if (File.Exists(candidate)) return candidate;
        }

        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(dir.Trim(), "yt-dlp.exe");
                if (File.Exists(candidate)) return candidate;
            }
            catch { }
        }

        return "";
    }

    public static string? TryReadPeDateVersion(string exePath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(exePath) || !File.Exists(exePath)) return null;
            var vi = FileVersionInfo.GetVersionInfo(exePath);
            foreach (var raw in new[] { vi.FileVersion, vi.ProductVersion })
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                var m = System.Text.RegularExpressions.Regex.Match(raw.Trim(), @"^([0-9]{4}\.[0-9]{1,2}\.[0-9]{1,2})(?:[^0-9]|$)");
                if (m.Success) return m.Groups[1].Value;
            }
        }
        catch { }
        return null;
    }

    private static async Task<string> RunVersionQuickAsync(string exePath, CancellationToken ct)
    {
        var peVersion = TryReadPeDateVersion(exePath);
        if (!string.IsNullOrWhiteSpace(peVersion))
            return peVersion;

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = "--version",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var proc = Process.Start(psi);
            if (proc is null) return "indisponível";
            using var reg = timeout.Token.Register(() => { try { proc.Kill(entireProcessTree: true); } catch { } });
            var stdoutTask = proc.StandardOutput.ReadToEndAsync(timeout.Token);
            var stderrTask = proc.StandardError.ReadToEndAsync(timeout.Token);
            await proc.WaitForExitAsync(timeout.Token);
            var line = (await stdoutTask).Trim();
            _ = await stderrTask;
            return string.IsNullOrWhiteSpace(line) ? "indisponível" : line.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
        }
        catch
        {
            return "indisponível";
        }
    }

    private static async Task<string> FetchLatestYtDlpTagAsync(CancellationToken ct)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(6));
            using var resp = await Http.GetAsync("https://api.github.com/repos/yt-dlp/yt-dlp/releases/latest", timeout.Token);
            if (!resp.IsSuccessStatusCode) return "";
            var json = await resp.Content.ReadAsStringAsync(timeout.Token);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("tag_name", out var tag) ? (tag.GetString() ?? "").Trim() : "";
        }
        catch
        {
            return "";
        }
    }
}
