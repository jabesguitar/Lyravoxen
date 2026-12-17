using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Opt-in configuration for an external, local-only Basic Pitch note worker.</summary>
public sealed record BasicPitchNoteRuntimeSettings
{
    public bool Enabled { get; init; }
    public string PythonExecutable { get; init; } = "";
    public string WorkerScriptPath { get; init; } = "";
    public int TimeoutMinutes { get; init; } = 10;
    public string Backend { get; init; } = "onnx";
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
    private const long MaxAudioBytes = 500L * 1024 * 1024;
    private const int MaxNotes = 50000;
    private const int MaxResponseChars = 16 * 1024 * 1024;
    private const int MaxStderrChars = 256 * 1024;
    private const string ExpectedModelFile = "saved_models/icassp_2022/nmp.onnx";
    private static readonly JsonSerializerOptions SettingsJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static BasicPitchNoteRuntimeSettings? LoadSettings(string settingsPath)
    {
        if (string.IsNullOrWhiteSpace(settingsPath) || !File.Exists(settingsPath)) return null;
        if (new FileInfo(settingsPath).Length > 64 * 1024)
            throw new FormatException("basic_pitch_settings_too_large");
        var settings = JsonSerializer.Deserialize<BasicPitchNoteRuntimeSettings>(
            File.ReadAllText(settingsPath), SettingsJsonOptions);
        if (settings is null || !settings.Enabled) return null;
        ValidateBackend(settings.Backend);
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
        ValidateBackend(settings.Backend);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!settings.Enabled) throw new InvalidOperationException("O runtime Basic Pitch não foi habilitado explicitamente.");
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Áudio local para inferência de notas não encontrado.", audioPath);
        if (!File.Exists(settings.PythonExecutable)) throw new FileNotFoundException("Python não encontrado.", settings.PythonExecutable);
        if (!File.Exists(settings.WorkerScriptPath)) throw new FileNotFoundException("Worker Basic Pitch não encontrado.", settings.WorkerScriptPath);

        cancellationToken.ThrowIfCancellationRequested();
        var fullAudioPath = Path.GetFullPath(audioPath);
        await using var audio = new FileStream(fullAudioPath, FileMode.Open, FileAccess.Read,
            FileShare.Read, 64 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var audioBytes = audio.Length;
        if (audioBytes <= 0 || audioBytes > MaxAudioBytes)
            throw new FormatException("basic_pitch_audio_size_invalid");
        var expectedAudioSha = Convert.ToHexString(await SHA256.HashDataAsync(audio, cancellationToken)
            .ConfigureAwait(false)).ToLowerInvariant();
        var fullWorkerPath = Path.GetFullPath(settings.WorkerScriptPath);
        var start = new ProcessStartInfo
        {
            FileName = Path.GetFullPath(settings.PythonExecutable),
            WorkingDirectory = Path.GetDirectoryName(fullWorkerPath) ?? AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = new UTF8Encoding(false),
            StandardErrorEncoding = new UTF8Encoding(false)
        };
        start.ArgumentList.Add("-I");
        start.ArgumentList.Add("-X");
        start.ArgumentList.Add("utf8");
        start.ArgumentList.Add(fullWorkerPath);
        start.Environment["HF_HUB_OFFLINE"] = "1";
        start.Environment["TRANSFORMERS_OFFLINE"] = "1";
        start.Environment["HF_HUB_DISABLE_TELEMETRY"] = "1";
        start.Environment["OMP_NUM_THREADS"] = "2";
        start.Environment["MKL_NUM_THREADS"] = "2";
        start.Environment["LYRAVOXEN_PITCH_BACKEND"] = settings.Backend;

        var request = BuildRequest(fullAudioPath);
        using var process = new Process { StartInfo = start };
        if (!process.Start()) throw new InvalidOperationException("Não foi possível iniciar o worker Basic Pitch.");
        try { process.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }

        var stopwatch = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(Math.Clamp(settings.TimeoutMinutes, 1, 120)));
        var stdoutTask = ReadBoundedAsync(process.StandardOutput, MaxResponseChars, timeout.Token);
        var stderrTask = ReadBoundedAsync(process.StandardError, MaxStderrChars, timeout.Token);

        string stdout;
        try
        {
            await process.StandardInput.WriteAsync(request.AsMemory(), timeout.Token).ConfigureAwait(false);
            await process.StandardInput.FlushAsync(timeout.Token).ConfigureAwait(false);
            process.StandardInput.Close();
            var pending = new List<Task> { stdoutTask, stderrTask, process.WaitForExitAsync(timeout.Token) };
            while (pending.Count > 0)
            {
                var done = await Task.WhenAny(pending).ConfigureAwait(false);
                pending.Remove(done);
                await done.ConfigureAwait(false);
            }
            stdout = await stdoutTask.ConfigureAwait(false);
        }
        catch
        {
            timeout.Cancel();
            try { process.Kill(entireProcessTree: true); } catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            // Observe stream/exit errors after cancellation to avoid abandoned tasks.
            try { await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false); } catch { }
            throw;
        }
        stopwatch.Stop();
        if (process.ExitCode != 0)
            throw new InvalidOperationException("Worker Basic Pitch falhou (código " + process.ExitCode + ").");
        audio.Position = 0;
        var finalAudioSha = Convert.ToHexString(await SHA256.HashDataAsync(audio, cancellationToken)
            .ConfigureAwait(false)).ToLowerInvariant();
        if (audio.Length != audioBytes || finalAudioSha != expectedAudioSha)
            throw new FormatException("basic_pitch_audio_changed");
        var result = ParseResponse(stdout, stopwatch.Elapsed.TotalSeconds, expectedAudioSha, audioBytes, cancellationToken);
        ValidateBackendReceipt(stdout,settings.Backend);
        return result;
    }

    private static void ValidateBackend(string backend)
    {
        if (backend is not ("onnx" or "openvino"))
            throw new FormatException("basic_pitch_backend_invalid");
    }

    internal static void ValidateBackendReceipt(string json,string expected)
    {
        ValidateBackend(expected);
        using var doc=JsonDocument.Parse(json);
        if(!doc.RootElement.TryGetProperty("backend",out var field))
        {
            // Old default workers remain compatible. Never silently fall back
            // from an explicitly selected alternative.
            if(expected=="onnx")return;
            throw new FormatException("basic_pitch_backend_receipt_missing");
        }
        if(field.ValueKind!=JsonValueKind.String||field.GetString()!=expected)
            throw new FormatException("basic_pitch_backend_receipt_mismatch");
    }

    internal static string BuildRequest(string path) =>
        JsonSerializer.Serialize(new { protocolVersion = ProtocolVersion, audioPath = path });

    internal static async Task<string> ReadBoundedAsync(TextReader reader, int maximumChars, CancellationToken cancellationToken)
    {
        var builder = new StringBuilder(Math.Min(maximumChars, 8192));
        var buffer = new char[8192];
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = await reader.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            if (count == 0) return builder.ToString();
            if (count > maximumChars - builder.Length)
                throw new FormatException("basic_pitch_worker_output_limit_exceeded");
            builder.Append(buffer, 0, count);
        }
    }

    /// <summary>Strict protocol validation: pinned engine/model identity, one CSV header, finite times.</summary>
    public static BasicPitchNoteRuntimeResult ParseResponse(string json, double? elapsedSeconds = null,
        string? expectedAudioSha = null, long? expectedAudioBytes = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(json) || json.Length > MaxResponseChars)
            throw new FormatException("basic_pitch_response_size_invalid");
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || ContainsDuplicateJsonMembers(root))
                throw new FormatException("basic_pitch_response_contract_invalid");
            string? Field(string name) => root.TryGetProperty(name, out var value) &&
                value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            if (!root.TryGetProperty("protocolVersion", out var protocol) ||
                protocol.ValueKind != JsonValueKind.Number || !protocol.TryGetInt32(out var version) || version != ProtocolVersion ||
                Field("engine") != ExpectedEngine || Field("engineVersion") != ExpectedEngineVersion ||
                Field("modelFile") != ExpectedModelFile || Field("modelSha256") != ExpectedModelSha256 ||
                !root.TryGetProperty("audioBytes", out var bytes) || bytes.ValueKind != JsonValueKind.Number ||
                !bytes.TryGetInt64(out var audioBytes) || audioBytes is <= 0 or > MaxAudioBytes ||
                !root.TryGetProperty("durationSeconds", out var duration) || duration.ValueKind != JsonValueKind.Number ||
                !duration.TryGetDouble(out var seconds) || !double.IsFinite(seconds) || seconds is <= 0 or > MaxDurationSeconds ||
                !root.TryGetProperty("noteCount", out var count) || count.ValueKind != JsonValueKind.Number ||
                !count.TryGetInt32(out var noteCount) || noteCount is < 1 or > MaxNotes)
                throw new FormatException("basic_pitch_response_contract_invalid");
            var audioSha = Field("audioSha256");
            if (audioSha is null || audioSha.Length != 64 || audioSha.Any(c => !(c >= '0' && c <= '9' || c >= 'a' && c <= 'f')) ||
                (expectedAudioSha is not null && audioSha != expectedAudioSha) ||
                (expectedAudioBytes.HasValue && audioBytes != expectedAudioBytes.Value))
                throw new FormatException("basic_pitch_audio_identity_mismatch");
            var csv = Field("csv") ?? "";
            using var reader = new StringReader(csv);
            if (reader.ReadLine() != ExpectedCsvHeader)
                throw new FormatException("basic_pitch_response_csv_invalid");
            var rows = 0;
            string? line;
            while ((line = reader.ReadLine()) is not null)
                if (!string.IsNullOrWhiteSpace(line) && ++rows > MaxNotes)
                    throw new FormatException("basic_pitch_response_csv_invalid");
            if (rows != noteCount) throw new FormatException("basic_pitch_response_csv_invalid");
            // Reuse the existing strict event/overlap/frame-budget checks.
            var frames = BasicPitchNoteEvidenceAdapter.Parse(csv, seconds, maximumFrames:
                TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames, cancellationToken: cancellationToken);
            // The worker must return musical evidence, not just structurally valid zero-velocity rows.
            if (!frames.Any(frame => frame.Values.Any(value => value > 0)))
                throw new FormatException("basic_pitch_response_no_active_notes");
            return new BasicPitchNoteRuntimeResult(csv, seconds, noteCount, ExpectedEngineVersion,
                ExpectedModelSha256, audioSha, elapsedSeconds);
        }
        catch (JsonException ex) { throw new FormatException("basic_pitch_response_json_invalid", ex); }
        catch (ArgumentException ex) { throw new FormatException("basic_pitch_response_csv_invalid", ex); }
    }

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
