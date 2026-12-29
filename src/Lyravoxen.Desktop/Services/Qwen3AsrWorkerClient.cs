using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record Qwen3AsrTranscriptionResult(
    string EngineId, string PackageVersion, string ModelRevision,
    string AudioSha256, string Language, string Text, double ElapsedMilliseconds,
    bool ShadowOnly);

/// <summary>Strict, offline-only process bridge for the separately installed Qwen3-ASR worker.</summary>
public static class Qwen3AsrWorkerClient
{
    public const string ModelRepo = "Qwen/Qwen3-ASR-0.6B";
    public const string ModelRevision = "deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2";
    public const string PackageVersion = "0.0.6";

    public static async Task<Qwen3AsrTranscriptionResult> RunAsync(
        string pythonExecutable, string workerScript, string manifestPath, string trustedManifestSha256,
        string audioPath, string workingDirectory, TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        RequireExistingAbsoluteFile(pythonExecutable, nameof(pythonExecutable));
        RequireExistingAbsoluteFile(workerScript, nameof(workerScript));
        RequireExistingAbsoluteFile(manifestPath, nameof(manifestPath));
        RequireExistingAbsoluteFile(audioPath, nameof(audioPath));
        if (!Path.IsPathFullyQualified(workingDirectory) || !Directory.Exists(workingDirectory))
            throw new DirectoryNotFoundException("Qwen working directory must exist and be absolute.");
        if (!AlignmentEvidenceValidator.IsSha256(trustedManifestSha256))
            throw new ArgumentException("Trusted manifest SHA-256 is invalid.", nameof(trustedManifestSha256));

        var audioSha = await HashFileAsync(audioPath, cancellationToken).ConfigureAwait(false);
        var request = new EngineExecutionRequest("qwen3-asr", PackageVersion, Path.GetFullPath(pythonExecutable),
            new[] { Path.GetFullPath(workerScript), "--manifest", Path.GetFullPath(manifestPath),
                "--manifest-sha256", trustedManifestSha256.ToLowerInvariant(), "--audio", Path.GetFullPath(audioPath),
                "--language", "pt-BR" },
            Path.GetFullPath(workingDirectory),
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["HF_HUB_OFFLINE"] = "1", ["TRANSFORMERS_OFFLINE"] = "1",
                ["HF_DATASETS_OFFLINE"] = "1", ["PYTHONNOUSERSITE"] = "1"
            }, timeout, 128_000);

        var execution = await EngineExecutorContract.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
        if (execution.Cancelled) throw new OperationCanceledException("Qwen worker execution cancelled.", cancellationToken);
        if (execution.TimedOut) throw new TimeoutException("Qwen worker execution timed out.");
        if (!execution.Succeeded) throw new InvalidOperationException("Qwen worker failed: " + SafeReason(execution.StandardOutput));
        return ParseOutput(execution.StandardOutput, audioSha);
    }

    public static Qwen3AsrTranscriptionResult ParseOutput(string output, string expectedAudioSha256)
    {
        if (string.IsNullOrWhiteSpace(output) || output.Length > 128_000 ||
            !AlignmentEvidenceValidator.IsSha256(expectedAudioSha256))
            throw new InvalidDataException("qwen_output_invalid");
        try
        {
            using var document = JsonDocument.Parse(output);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                root.GetProperty("schema_version").GetInt32() != 1 ||
                root.GetProperty("status").GetString() != "succeeded" ||
                root.GetProperty("engine_id").GetString() != "qwen3-asr" ||
                root.GetProperty("package_version").GetString() != PackageVersion ||
                root.GetProperty("model_repo").GetString() != ModelRepo ||
                root.GetProperty("model_revision").GetString() != ModelRevision ||
                root.GetProperty("shadow_only").ValueKind != JsonValueKind.True)
                throw new InvalidDataException("qwen_output_identity_mismatch");

            var audioSha = root.GetProperty("audio_sha256").GetString();
            var language = root.GetProperty("language").GetString();
            var text = root.GetProperty("text").GetString();
            var elapsed = root.GetProperty("elapsed_ms").GetDouble();
            if (!string.Equals(audioSha, expectedAudioSha256, StringComparison.OrdinalIgnoreCase) ||
                language is not ("Portuguese" or "pt-BR") || string.IsNullOrWhiteSpace(text) ||
                text.Length > 100_000 || !double.IsFinite(elapsed) || elapsed < 0)
                throw new InvalidDataException("qwen_output_payload_invalid");
            return new Qwen3AsrTranscriptionResult("qwen3-asr", PackageVersion, ModelRevision,
                audioSha!, language!, text!, elapsed, true);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new InvalidDataException("qwen_output_malformed", ex);
        }
    }

    private static void RequireExistingAbsoluteFile(string path, string parameter)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !File.Exists(path))
            throw new FileNotFoundException(parameter + " must be an existing absolute file.", path);
    }

    private static async Task<string> HashFileAsync(string path, CancellationToken token)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var hash = await SHA256.HashDataAsync(stream, token).ConfigureAwait(false);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string SafeReason(string output)
    {
        try
        {
            using var document = JsonDocument.Parse(output);
            if (document.RootElement.TryGetProperty("reason_code", out var reason) &&
                reason.ValueKind == JsonValueKind.String)
                return reason.GetString() ?? "worker_failed";
        }
        catch (JsonException) { }
        return "worker_failed";
    }
}
