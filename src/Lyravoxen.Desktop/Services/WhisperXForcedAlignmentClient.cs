using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Opt-in configuration for an external, local-only WhisperX forced-alignment worker.</summary>
public sealed record WhisperXAlignmentSettings
{
    public bool Enabled { get; init; }
    public string PythonExecutable { get; init; } = "";
    public string ModelDirectory { get; init; } = "";
    public string FfmpegExecutable { get; init; } = "";
    public int TimeoutMinutes { get; init; } = 20;
}

/// <summary>Result from the optional WhisperX aligner. LexicalCoverage is not acoustic confidence.</summary>
public sealed record WhisperXAlignmentResources(
    double? CpuPercent, double? RamMb, double? ElapsedSeconds);

public sealed record WhisperXAlignmentResult(
    string Engine, string LanguageCode, double DurationSeconds,
    double LexicalCoverage, IReadOnlyList<WordCue> Words)
{
    public WhisperXAlignmentResources? Resources { get; init; }
    public string AlignmentModel { get; init; } = "";
}

/// <summary>
/// Runs an explicitly configured Python/WhisperX worker without network access.
/// It is optional and never downloads a model; all output remains NeedsReview.
/// </summary>
public static class WhisperXForcedAlignmentClient
{
    private const int ProtocolVersion = 1;
    private const string ExpectedAlignmentModel = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string SettingsPath => WhisperXSetupService.SettingsPath;

    public static WhisperXAlignmentSettings? LoadSettings()
    {
        if (!File.Exists(SettingsPath)) return null;
        var settings = JsonSerializer.Deserialize<WhisperXAlignmentSettings>(
            File.ReadAllText(SettingsPath), JsonOptions);
        if (settings is null || !settings.Enabled) return null;
        if (string.IsNullOrWhiteSpace(settings.PythonExecutable) ||
            !File.Exists(settings.PythonExecutable))
            throw new FileNotFoundException("Python configurado para WhisperX não foi encontrado.", settings.PythonExecutable);
        if (string.IsNullOrWhiteSpace(settings.ModelDirectory) ||
            !Directory.Exists(settings.ModelDirectory))
            throw new DirectoryNotFoundException("A pasta local do modelo de alinhamento WhisperX não foi encontrada.");
        if (!string.IsNullOrWhiteSpace(settings.FfmpegExecutable) && !File.Exists(settings.FfmpegExecutable))
            throw new FileNotFoundException("FFmpeg configurado para WhisperX não foi encontrado.", settings.FfmpegExecutable);
        return settings;
    }

    /// <summary>Returns null when the user has not explicitly enabled/configured the optional backend.</summary>
    public static async Task<WhisperXAlignmentResult?> TryAlignConfiguredAsync(
        string audioPath, string referenceLyrics, CancellationToken cancellationToken = default)
    {
        var settings = LoadSettings();
        if (settings is null) return null;
        return await AlignAsync(settings, audioPath, referenceLyrics, cancellationToken).ConfigureAwait(false);
    }

    public static async Task<WhisperXAlignmentResult> AlignAsync(
        WhisperXAlignmentSettings settings, string audioPath, string referenceLyrics,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(referenceLyrics);
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Áudio local para alinhamento não encontrado.", audioPath);
        if (!settings.Enabled) throw new InvalidOperationException("O backend WhisperX não foi habilitado explicitamente.");
        if (!File.Exists(settings.PythonExecutable)) throw new FileNotFoundException("Python não encontrado.", settings.PythonExecutable);
        if (!Directory.Exists(settings.ModelDirectory)) throw new DirectoryNotFoundException("Pasta do modelo WhisperX não encontrada.");

        var scriptPath = Path.Combine(AppContext.BaseDirectory, "ai", "whisperx-aligner", "align.py");
        if (!File.Exists(scriptPath))
            throw new FileNotFoundException("Worker WhisperX não foi incluído na instalação.", scriptPath);

        // Fail closed before launching Python: the prepared offline manifest must attest
        // the exact model payload and the exact worker script shipped with this application.
        var manifestPath = Path.Combine(WhisperXSetupService.DataRoot, "whisperx-pt-environment.json");
        if (!WhisperXRuntimeAttestationValidator.TryValidate(
                manifestPath, settings.ModelDirectory, scriptPath,
                out _, out var attestationFailure))
            throw new InvalidDataException(
                "A validação de integridade do runtime WhisperX falhou (" + attestationFailure +
                "). Execute novamente a preparação offline antes de alinhar.");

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
        start.ArgumentList.Add(scriptPath);
        if (!string.IsNullOrWhiteSpace(settings.FfmpegExecutable) && File.Exists(settings.FfmpegExecutable))
        {
            var ffmpegDirectory = Path.GetDirectoryName(settings.FfmpegExecutable);
            if (!string.IsNullOrWhiteSpace(ffmpegDirectory))
                start.Environment["PATH"] = ffmpegDirectory + Path.PathSeparator +
                    (Environment.GetEnvironmentVariable("PATH") ?? "");
        }
        start.Environment["HF_HUB_OFFLINE"] = "1";
        start.Environment["TRANSFORMERS_OFFLINE"] = "1";
        start.Environment["HF_HUB_DISABLE_TELEMETRY"] = "1";
        start.Environment["OMP_NUM_THREADS"] = "2";
        start.Environment["MKL_NUM_THREADS"] = "2";
        start.Environment["OPENBLAS_NUM_THREADS"] = "2";

        var request = JsonSerializer.Serialize(new WorkerRequest(
            ProtocolVersion, Path.GetFullPath(audioPath), referenceLyrics.Trim(),
            "pt", Path.GetFullPath(settings.ModelDirectory)));
        using var process = new Process { StartInfo = start };
        if (!process.Start()) throw new InvalidOperationException("Não foi possível iniciar o worker WhisperX.");

        try { process.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(Math.Clamp(settings.TimeoutMinutes, 1, 90)));
        var stdoutTask = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var stderrTask = process.StandardError.ReadToEndAsync(timeout.Token);

        string stdout;
        string stderr;
        try
        {
            await process.StandardInput.WriteAsync(request.AsMemory(), timeout.Token).ConfigureAwait(false);
            await process.StandardInput.FlushAsync(timeout.Token).ConfigureAwait(false);
            process.StandardInput.Close();
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
            stdout = await stdoutTask.ConfigureAwait(false);
            stderr = await stderrTask.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            var terminated = await WorkerProcessLifecycle.TerminateTreeAsync(process).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stdoutTask).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stderrTask).ConfigureAwait(false);
            if (!terminated)
                throw new TimeoutException("Não foi possível confirmar o encerramento do worker WhisperX após o cancelamento.");
            if (cancellationToken.IsCancellationRequested) throw;
            throw new TimeoutException("O alinhamento WhisperX excedeu o limite configurado e foi interrompido.");
        }
        catch (IOException ex)
        {
            var terminated = await WorkerProcessLifecycle.TerminateTreeAsync(process).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stdoutTask).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stderrTask).ConfigureAwait(false);
            if (!terminated)
                throw new InvalidOperationException("Não foi possível confirmar o encerramento do worker WhisperX após uma falha de comunicação.", ex);
            throw new InvalidOperationException("O worker WhisperX encerrou o canal de comunicação antes de concluir o alinhamento.", ex);
        }
        if (process.ExitCode != 0)
            throw new InvalidOperationException("Worker WhisperX falhou: " + Limit(stderr + Environment.NewLine + stdout, 4000));
        return ParseWorkerOutput(stdout, referenceLyrics);
    }

    /// <summary>Strict protocol and timeline validation; malformed or partial output fails closed.</summary>
    public static WhisperXAlignmentResult ParseWorkerOutput(string json, string referenceLyrics)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var protocol = root.TryGetProperty("protocol_version", out var protocolValue)
            ? protocolValue.GetInt32() : 0;
        if (protocol != ProtocolVersion)
            throw new InvalidDataException("Versão do protocolo WhisperX incompatível.");
        var status = root.TryGetProperty("status", out var statusValue) ? statusValue.GetString() : null;
        if (!string.Equals(status, "ok", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("O worker WhisperX não retornou um alinhamento válido.");
        var engine = root.TryGetProperty("engine", out var engineValue) ? engineValue.GetString() ?? "" : "";
        var language = root.TryGetProperty("language_code", out var languageValue) ? languageValue.GetString() ?? "" : "";
        var alignmentModel = "";
        if (root.TryGetProperty("alignment_model", out var modelValue))
        {
            if (modelValue.ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Identificador do modelo de alinhamento inválido.");
            alignmentModel = modelValue.GetString() ?? "";
            if (alignmentModel.Length > 0 && !string.Equals(alignmentModel, ExpectedAlignmentModel, StringComparison.Ordinal))
                throw new InvalidDataException("O worker retornou um modelo de alinhamento não aprovado.");
        }
        var duration = root.TryGetProperty("duration_seconds", out var durationValue) ? durationValue.GetDouble() : 0;
        if (engine.Length == 0 || language != "pt" || !double.IsFinite(duration) || duration <= 0)
            throw new InvalidDataException("Metadados de alinhamento WhisperX inválidos.");

        WhisperXAlignmentResources? resources = null;
        if (root.TryGetProperty("resources", out var resourcesValue))
        {
            if (resourcesValue.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Métricas de recursos WhisperX inválidas.");
            resources = new WhisperXAlignmentResources(
                ReadOptionalNonNegativeResource(resourcesValue, "cpu_percent"),
                ReadOptionalNonNegativeResource(resourcesValue, "ram_mb"),
                ReadOptionalNonNegativeResource(resourcesValue, "elapsed_seconds"));
        }

        if (!root.TryGetProperty("words", out var wordsValue) || wordsValue.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("O worker não retornou a lista de palavras.");

        var rawWords = wordsValue.EnumerateArray().ToList();
        if (rawWords.Count is < 2 or > 2500)
            throw new InvalidDataException("Quantidade de palavras alinhadas fora do limite seguro.");

        var tokens = new List<(double Start, double End, string Text, double? Score)>();
        var previousStart = -1d;
        var previousEnd = -1d;
        foreach (var item in rawWords)
        {
            var start = item.TryGetProperty("start", out var startValue) ? startValue.GetDouble() : double.NaN;
            var end = item.TryGetProperty("end", out var endValue) ? endValue.GetDouble() : double.NaN;
            var word = item.TryGetProperty("word", out var wordValue) ? wordValue.GetString()?.Trim() ?? "" : "";
            double? score = item.TryGetProperty("score", out var scoreValue) && scoreValue.ValueKind == JsonValueKind.Number
                ? scoreValue.GetDouble() : null;
            if (!double.IsFinite(start) || !double.IsFinite(end) || start < 0 || end <= start ||
                end > duration + 0.25 || start < previousStart || start < previousEnd - 0.08 ||
                string.IsNullOrWhiteSpace(word))
                throw new InvalidDataException("O worker retornou palavra com tempo inválido, fora de ordem ou sobreposição excessiva.");
            if (score.HasValue && (!double.IsFinite(score.Value) || score.Value < 0 || score.Value > 1))
                score = null;
            tokens.Add((start, end, word, score));
            previousStart = start;
            previousEnd = end;
        }

        var referenceTokens = LyricsPreviewService.Normalize(referenceLyrics)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var alignedTokens = LyricsPreviewService.Normalize(string.Join(" ", tokens.Select(token => token.Text)))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lexicalCoverage = CalculateSequenceSimilarity(referenceTokens, alignedTokens);
        var cues = tokens.Select(token => new WordCue
        {
            StartSeconds = token.Start,
            EndSeconds = token.End,
            Text = token.Text,
            Confidence = lexicalCoverage,
            AlignmentScore = token.Score
        }).ToList();

        if (!WordCueTimelineValidator.IsValid(cues))
            throw new InvalidDataException("A timeline WhisperX foi rejeitada por ordem, duração ou sobreposição.");
        return new WhisperXAlignmentResult(engine, language, duration, lexicalCoverage, cues)
        {
            Resources = resources,
            AlignmentModel = alignmentModel
        };
    }

    private static double? ReadOptionalNonNegativeResource(JsonElement resources, string name)
    {
        if (!resources.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
            return null;
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var number) ||
            !double.IsFinite(number) || number < 0)
            throw new InvalidDataException($"Métrica WhisperX inválida: {name}.");
        return number;
    }

    private static double CalculateSequenceSimilarity(IReadOnlyList<string> reference, IReadOnlyList<string> aligned)
    {
        if (reference.Count == 0 || aligned.Count == 0) return 0;
        var previous = new int[aligned.Count + 1];
        var current = new int[aligned.Count + 1];
        foreach (var expected in reference)
        {
            Array.Clear(current);
            for (var j = 1; j <= aligned.Count; j++)
                current[j] = string.Equals(expected, aligned[j - 1], StringComparison.Ordinal)
                    ? previous[j - 1] + 1
                    : Math.Max(previous[j], current[j - 1]);
            (previous, current) = (current, previous);
        }
        return Math.Clamp(2d * previous[aligned.Count] / (reference.Count + aligned.Count), 0d, 1d);
    }

    private static string Limit(string value, int maxLength) =>
        string.IsNullOrWhiteSpace(value) ? "(sem detalhes)" :
        value.Length <= maxLength ? value : value[..maxLength];

    private sealed record WorkerRequest(
        int ProtocolVersion, string AudioPath, string LyricsText,
        string LanguageCode, string ModelDirectory);
}
