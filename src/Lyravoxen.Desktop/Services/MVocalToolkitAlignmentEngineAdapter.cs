using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Lyravoxen.Services;

/// <summary>
/// Connects the installed mVocalToolkit loopback service to the autonomous alignment
/// contract. Results remain shadow/review evidence; production trust is decided only
/// by the orchestrator's independently provisioned trust provider.
/// </summary>
public sealed class MVocalToolkitAlignmentEngineAdapter : IAutonomousAlignmentEngineAdapter
{
    private readonly MVocalToolkitClient _client;
    private readonly TimeSpan _pollInterval;
    private readonly TimeSpan _jobTimeout;

    public MVocalToolkitAlignmentEngineAdapter(
        MVocalToolkitClient client,
        AlignmentEngineCapability capability,
        string codeSha256,
        string modelSha256,
        TimeSpan? pollInterval = null,
        TimeSpan? jobTimeout = null)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        Capability = capability ?? throw new ArgumentNullException(nameof(capability));
        CodeSha256 = NormalizeHash(codeSha256, nameof(codeSha256));
        ModelSha256 = NormalizeHash(modelSha256, nameof(modelSha256));
        _pollInterval = pollInterval ?? TimeSpan.FromSeconds(2);
        _jobTimeout = jobTimeout ?? TimeSpan.FromMinutes(4);
        if (_pollInterval < TimeSpan.FromMilliseconds(250) || _pollInterval > TimeSpan.FromSeconds(30))
            throw new ArgumentOutOfRangeException(nameof(pollInterval));
        if (_jobTimeout <= TimeSpan.Zero || _jobTimeout > TimeSpan.FromMinutes(30))
            throw new ArgumentOutOfRangeException(nameof(jobTimeout));
        if (!string.Equals(Capability.EngineId, "mVocalToolkit", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Capability must identify the mVocalToolkit engine.", nameof(capability));
    }

    public AlignmentEngineCapability Capability { get; }
    public string CodeSha256 { get; }
    public string ModelSha256 { get; }

    public async Task<AlignmentCandidate> AlignAsync(
        AlignmentEngineRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var status = await _client.CheckAsync(cancellationToken).ConfigureAwait(false);
        if (!status.Available)
            throw new InvalidOperationException("mVocalToolkit service unavailable: " + status.Message);
        if (!status.SupportsPortuguese)
            throw new InvalidOperationException("mVocalToolkit has no Portuguese alignment model installed.");
        if (!status.PortugueseModels.Any(model =>
                model.Installed && string.Equals(model.Id, Capability.ModelId, StringComparison.Ordinal)))
            throw new InvalidOperationException("The trusted mVocalToolkit model is not installed in the local service.");

        var job = await _client.AlignAsync(request.AudioPath, request.LyricsText,
            Capability.ModelId, NormalizeLanguage(request.LanguageTag), cancellationToken).ConfigureAwait(false);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_jobTimeout);

        try
        {
            while (!IsTerminal(job.Status))
            {
                await Task.Delay(_pollInterval, timeout.Token).ConfigureAwait(false);
                job = await _client.GetJobAsync(job.Id, timeout.Token).ConfigureAwait(false);
            }

            if (!IsSuccessful(job.Status))
                throw new InvalidOperationException("mVocalToolkit job ended with status: " +
                    (string.IsNullOrWhiteSpace(job.Status) ? "unknown" : job.Status));

            var preview = MVocalToolkitResultParser.Parse(job.RawJson, request.AudioPath,
                request.LyricsText, request.AudioDurationSeconds);
            var reportedModelMatches = IsReportedModelMatch(preview.Model, Capability);
            if (!reportedModelMatches)
                throw new InvalidDataException("mVocalToolkit returned a model identity different from the trusted capability.");
            var metrics = new List<AlignmentCandidateMetric>();
            AddMetric(metrics, AlignmentEvidenceDimension.Lexical,
                preview.LexicallyMatched ? 1d : 0d, "exact_sequence_match");
            AddMetric(metrics, AlignmentEvidenceDimension.Temporal,
                preview.Monotonicity, "engine_reported_ratio");
            AddMetric(metrics, AlignmentEvidenceDimension.Acoustic,
                preview.Confidence, "engine_reported_confidence");
            AddMetric(metrics, AlignmentEvidenceDimension.Phonetic,
                preview.Agreement, "engine_reported_agreement");

            var candidateStatus = preview.CanReview && preview.ItemOk &&
                preview.AudioIdentityMatched && preview.LexicallyMatched && preview.TimelineValid
                ? AlignmentCandidateStatus.Succeeded
                : AlignmentCandidateStatus.Failed;

            return new AlignmentCandidate(
                "mvocal-" + job.Id,
                Capability.EngineId,
                Capability.EngineVersion,
                Capability.ModelId,
                Capability.ModelRevision,
                request.AudioSha256,
                request.LyricsSha256,
                request.AudioSha256,
                request.LanguageTag,
                candidateStatus,
                false,
                true,
                request.AudioDurationSeconds,
                preview.Words,
                metrics,
                candidateStatus == AlignmentCandidateStatus.Succeeded
                    ? null
                    : "review_gate_blocked:" + string.Join(",", preview.Issues.Take(8)));
        }
        catch
        {
            // A polling/network/parser failure must not leave a remote alignment job running.
            try { await _client.CancelJobAsync(job.Id, CancellationToken.None).ConfigureAwait(false); }
            catch (Exception ex) when (ex is InvalidOperationException or System.Net.Http.HttpRequestException or TaskCanceledException or IOException) { }
            throw;
        }
    }

    internal static bool IsReportedModelMatch(string? reportedModel, AlignmentEngineCapability capability) =>
        !string.IsNullOrWhiteSpace(reportedModel) &&
        !string.Equals(reportedModel, "n/d", StringComparison.OrdinalIgnoreCase) &&
        string.Equals(reportedModel, capability.ModelId, StringComparison.Ordinal);

    private static bool IsTerminal(string? status) =>
        IsSuccessful(status) || string.Equals(status, "failed", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "error", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "cancelled", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "canceled", StringComparison.OrdinalIgnoreCase);

    internal static bool IsSuccessful(string? status) =>
        string.Equals(status, "done", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "completed", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "succeeded", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "success", StringComparison.OrdinalIgnoreCase);

    private static string NormalizeLanguage(string languageTag) =>
        languageTag.StartsWith("pt", StringComparison.OrdinalIgnoreCase) ? "pt" : languageTag;

    private static string NormalizeHash(string value, string parameterName)
    {
        if (!AlignmentEvidenceValidator.IsSha256(value))
            throw new ArgumentException("A SHA-256 value must contain exactly 64 hexadecimal characters.", parameterName);
        return value.ToLowerInvariant();
    }

    private static void AddMetric(ICollection<AlignmentCandidateMetric> metrics,
        AlignmentEvidenceDimension dimension, double? value, string unit)
    {
        if (value is double number && double.IsFinite(number) && number >= 0 && number <= 1)
            metrics.Add(new AlignmentCandidateMetric(dimension, number, unit));
    }
}
