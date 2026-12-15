using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Opt-in configuration for an external, local-only Basic Pitch note worker.</summary>
public sealed record BasicPitchNoteRuntimeSettings
{
    public bool Enabled { get; init; }
    public string PythonExecutable { get; init; } = "";
    public string WorkerScriptPath { get; init; } = "";
    public int TimeoutMinutes { get; init; } = 10;
}

/// <summary>
/// Real neural note evidence produced locally by the pinned Basic Pitch runtime.
/// The CSV is diagnostic input for the existing matcher and never a trust or
/// projection decision by itself.
/// </summary>
public sealed record BasicPitchNoteRuntimeResult(
    string Csv, double DurationSeconds, int NoteCount,
    string EngineVersion, string ModelSha256, string AudioSha256,
    double? ElapsedSeconds);

/// <summary>
/// Runs an explicitly configured local Basic Pitch worker (Apache-2.0, ONNX,
/// offline, zero cost) and validates its pinned-model protocol response.
/// Mirrors the WhisperX worker contract: one JSON request on stdin, one JSON
/// response on stdout, no network and no model download.
/// </summary>
public static class BasicPitchNoteRuntimeClient
{
    public const int ProtocolVersion = 1;
    public const string ExpectedEngine = "basic-pitch";
    public const string ExpectedEngineVersion = "0.4.0";
    public const string ExpectedModelSha256 = "2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec";
    public const string ExpectedCsvHeader = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend";
    private const double MaxDurationSeconds = 1800.0;
    private static readonly JsonSerializerOptions SettingsJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static BasicPitchNoteRuntimeSettings? LoadSettings(string settingsPath)
    {
        if (string.IsNullOrWhiteSpace(settingsPath) || !File.Exists(settingsPath)) return null;
        var settings = JsonSerializer.Deserialize<BasicPitchNoteRuntimeSettings>(
            File.ReadAllText(settingsPath), SettingsJsonOptions);
        if (settings is null || !settings.Enabled) return null;
        if (string.IsNullOrWhiteSpace(settings.PythonExecutable) ||
            !File.Exists(settings.PythonExecutable))
            throw new FileNotFoundException("Python configurado para o runtime Basic Pitch não foi encontrado.", settings.PythonExecutable);
        if (string.IsNullOrWhiteSpace(settings.WorkerScriptPath) ||
            !File.Exists(settings.WorkerScriptPath))
            throw new FileNotFoundException("Worker Basic Pitch não foi encontrado.", settings.WorkerScriptPath);
        return settings;
    }

    public static async Task<BasicPitchNoteRuntimeResult> RunNotesAsync(
        BasicPitchNoteRuntimeSettings settings, string audioPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!settings.Enabled) throw new InvalidOperationException("O runtime Basic Pitch não foi habilitado explicitamente.");
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Áudio local para inferência de notas não encontrado.", audioPath);
        if (!File.Exists(settings.PythonExecutable)) throw new FileNotFoundException("Python não encontrado.", settings.PythonExecutable);
        if (!File.Exists(settings.WorkerScriptPath)) throw new FileNotFoundException("Worker Basic Pitch não encontrado.", settings.WorkerScriptPath);

        var start = new ProcessStartInfo
        {
            FileName = settings.PythonExecutable,
            WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(audioPath)) ?? AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add(Path.GetFullPath(settings.WorkerScriptPath));
        start.Environment["HF_HUB_OFFLINE"] = "1";
        start.Environment["TRANSFORMERS_OFFLINE"] = "1";
        start.Environment["HF_HUB_DISABLE_TELEMETRY"] = "1";
        start.Environment["OMP_NUM_THREADS"] = "2";
        start.Environment["MKL_NUM_THREADS"] = "2";

        var request = JsonSerializer.Serialize(new WorkerRequest(
            ProtocolVersion, Path.GetFullPath(audioPath)));
        using var process = new Process { StartInfo = start };
        if (!process.Start()) throw new InvalidOperationException("Não foi possível iniciar o worker Basic Pitch.");
        try { process.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }

        var stopwatch = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(Math.Clamp(settings.TimeoutMinutes, 1, 120)));
        var stdoutTask = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var stderrTask = process.StandardError.ReadToEndAsync(timeout.Token);

        string stdout;
        try
        {
            await process.StandardInput.WriteAsync(request.AsMemory(), timeout.Token).ConfigureAwait(false);
            await process.StandardInput.FlushAsync(timeout.Token).ConfigureAwait(false);
            process.StandardInput.Close();
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
            stdout = await stdoutTask.ConfigureAwait(false);
            _ = await stderrTask.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            throw;
        }
        stopwatch.Stop();
        if (process.ExitCode != 0)
            throw new InvalidOperationException("Worker Basic Pitch falhou (código " + process.ExitCode + ").");
        var result = ParseResponse(stdout, stopwatch.Elapsed.TotalSeconds);
        return result;
    }

    private sealed record WorkerRequest(int ProtocolVersion, string AudioPath);

    /// <summary>Strict protocol validation: pinned engine/model identity, one CSV header, finite times.</summary>
    public static BasicPitchNoteRuntimeResult ParseResponse(string json, double? elapsedSeconds = null)
    {
        JsonDocument document;
        try { document = JsonDocument.Parse(json); }
        catch (JsonException) { throw new FormatException("basic_pitch_response_json_invalid"); }
        using (document)
        {
            if (ContainsDuplicateJsonMembers(document.RootElement))
                throw new FormatException("basic_pitch_response_duplicate_member");
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("protocolVersion", out var protocol) ||
                protocol.ValueKind != JsonValueKind.Number || protocol.GetInt32() != ProtocolVersion ||
                !root.TryGetProperty("engine", out var engine) ||
                engine.GetString() != ExpectedEngine ||
                !root.TryGetProperty("engineVersion", out var engineVersion) ||
                engineVersion.GetString() != ExpectedEngineVersion ||
                !root.TryGetProperty("modelSha256", out var modelSha) ||
                !IsSha256(modelSha.GetString()) ||
                modelSha.GetString() != ExpectedModelSha256 ||
                !root.TryGetProperty("audioSha256", out var audioSha) ||
                !IsSha256(audioSha.GetString()) ||
                !root.TryGetProperty("durationSeconds", out var duration) ||
                duration.ValueKind != JsonValueKind.Number ||
                !IsFinite(duration.GetDouble()) ||
                duration.GetDouble() is <= 0 or > MaxDurationSeconds ||
                !root.TryGetProperty("noteCount", out var noteCount) ||
                noteCount.ValueKind != JsonValueKind.Number ||
                noteCount.GetInt32() < 1 ||
                !root.TryGetProperty("csv", out var csv) ||
                csv.ValueKind != JsonValueKind.String)
                throw new FormatException("basic_pitch_response_contract_invalid");
            var csvText = csv.GetString() ?? "";
            var lines = csvText.Split('\n');
            if (lines.Length < 2 || lines[0].TrimEnd('\r') != ExpectedCsvHeader ||
                string.IsNullOrWhiteSpace(lines[1]) ||
                noteCount.GetInt32() != CountDataRows(lines))
                throw new FormatException("basic_pitch_response_csv_invalid");
            return new BasicPitchNoteRuntimeResult(csvText, duration.GetDouble(),
                noteCount.GetInt32(), engineVersion.GetString()!, modelSha.GetString()!,
                audioSha.GetString()!, elapsedSeconds);
        }
    }

    private static int CountDataRows(string[] lines)
    {
        var rows = 0;
        for (var i = 1; i < lines.Length; i++)
            if (!string.IsNullOrWhiteSpace(lines[i])) rows++;
        return rows;
    }

    private static bool IsSha256(string? value)
    {
        if (value is null || value.Length != 64) return false;
        foreach (var c in value)
            if (!Uri.IsHexDigit(c)) return false;
        return value.All(char.IsLower) || value.All(char.IsUpper);
    }

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    private static bool ContainsDuplicateJsonMembers(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
                if (!names.Add(property.Name) || ContainsDuplicateJsonMembers(property.Value))
                    return true;
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                if (ContainsDuplicateJsonMembers(item)) return true;
        }
        return false;
    }
}
