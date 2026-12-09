using System.Text;

namespace Lyravoxen.Services;

/// <summary>
/// Candidate-only contract for comparing singing-aware lyric aligners.
/// It records word onsets only; it never creates projection cues or changes playback.
/// </summary>
public static class SingingAlignmentBenchmarkContract
{
    public const int CurrentSchemaVersion = 1;

    public enum EngineKind
    {
        MusicSpecificCtc,
        SpeechForcedAligner,
        VocalActivityDetector,
        MusicalStructureAligner
    }

    public sealed record EngineProfile(
        string EngineId,
        EngineKind Kind,
        string ModelId,
        string ModelRevision,
        string ModelSha256,
        string RuntimeId,
        string LicenseId,
        bool LicenseVerified,
        int SampleRate,
        double MaximumWindowSeconds,
        bool SupportsFullMix,
        bool SupportsKnownLyrics);

    public sealed record WordOnset(
        string Token,
        double StartSeconds,
        double? LexicalConfidence = null,
        double? AcousticConfidence = null);

    public sealed record GroundTruthWord(string Token, double OnsetSeconds);

    public sealed record CandidateResult(
        int SchemaVersion,
        string EngineId,
        string RecordingId,
        string AudioSha256,
        double DurationSeconds,
        bool Abstained,
        bool CandidateOnly,
        bool PublishedToScheduler,
        IReadOnlyList<WordOnset> Words);

    public sealed record Validation(bool IsValid, string ReasonCode);

    public sealed record Metrics(
        int ExpectedWords,
        int AlignedWords,
        int MissedWords,
        int ExtraWords,
        double? Coverage,
        double? FalsePositiveRate,
        double? FalseNegativeRate,
        double? MedianOnsetErrorSeconds,
        double? P95OnsetErrorSeconds,
        double? MaximumOnsetErrorSeconds,
        double? EndToEndDriftSeconds,
        string EvaluationStatus = "measured",
        string? ReasonCode = null);

    public static Validation ValidateProfile(EngineProfile? profile)
    {
        if (profile is null) return Invalid("engine_profile_missing");
        if (Blank(profile.EngineId) || Blank(profile.ModelId) || !IsImmutableRevision(profile.ModelRevision) ||
            Blank(profile.RuntimeId) || Blank(profile.LicenseId) || !Enum.IsDefined(profile.Kind))
            return Invalid("engine_identity_or_runtime_missing");
        if (!IsSha256(profile.ModelSha256)) return Invalid("model_sha256_invalid");
        if (!profile.LicenseVerified) return Invalid("model_license_not_verified");
        if (profile.SampleRate != 16000) return Invalid("sample_rate_unsupported");
        if (!double.IsFinite(profile.MaximumWindowSeconds) ||
            profile.MaximumWindowSeconds <= 0 || profile.MaximumWindowSeconds > 30)
            return Invalid("window_limit_invalid");
        if (profile.Kind == EngineKind.MusicSpecificCtc &&
            (!profile.SupportsFullMix || !profile.SupportsKnownLyrics))
            return Invalid("music_ctc_capability_missing");
        return new Validation(true, "engine_profile_valid");
    }

    public static Validation ValidateCandidate(CandidateResult? result)
    {
        if (result is null) return Invalid("candidate_result_missing");
        if (result.SchemaVersion != CurrentSchemaVersion) return Invalid("schema_version_unsupported");
        if (Blank(result.EngineId) || Blank(result.RecordingId) || !IsSha256(result.AudioSha256))
            return Invalid("candidate_identity_invalid");
        if (!double.IsFinite(result.DurationSeconds) || result.DurationSeconds <= 0)
            return Invalid("audio_duration_invalid");
        if (!result.CandidateOnly || result.PublishedToScheduler)
            return Invalid("candidate_must_remain_unpublished");
        if (result.Words is null) return Invalid("word_onsets_missing");
        if (result.Abstained && result.Words.Count != 0)
            return Invalid("abstained_result_contains_words");

        var previous = double.NegativeInfinity;
        foreach (var word in result.Words)
        {
            if (word is null || Blank(word.Token)) return Invalid("word_token_missing");
            if (!double.IsFinite(word.StartSeconds) || word.StartSeconds < 0 ||
                word.StartSeconds >= result.DurationSeconds || word.StartSeconds < previous)
                return Invalid("word_onset_invalid_or_regressive");
            if (!ConfidenceValid(word.LexicalConfidence) || !ConfidenceValid(word.AcousticConfidence))
                return Invalid("confidence_out_of_range");
            previous = word.StartSeconds;
        }

        return new Validation(true, result.Abstained ? "candidate_abstained" : "candidate_valid");
    }

    private const long MaximumAlignmentCells = 4_000_000;

    public static Metrics Evaluate(
        IReadOnlyList<GroundTruthWord>? groundTruth,
        CandidateResult? candidate)
    {
        if (groundTruth is null || candidate is null)
            return EmptyMetrics(groundTruth?.Count ?? 0, 0, groundTruth?.Count ?? 0,
                candidate?.Words?.Count ?? 0, "insufficient", "evaluation_input_missing");

        var validation = ValidateCandidate(candidate);
        if (!validation.IsValid)
            return EmptyMetrics(groundTruth.Count, 0, groundTruth.Count,
                candidate.Words?.Count ?? 0, "invalid", validation.ReasonCode);

        if (groundTruth.Any(word => word is null || Blank(word.Token) ||
                !double.IsFinite(word.OnsetSeconds) || word.OnsetSeconds < 0 ||
                word.OnsetSeconds >= candidate.DurationSeconds) ||
            groundTruth.Zip(groundTruth.Skip(1), (left, right) => right.OnsetSeconds >= left.OnsetSeconds)
                .Any(valid => !valid))
            return EmptyMetrics(groundTruth.Count, 0, groundTruth.Count,
                candidate.Words.Count, "invalid", "ground_truth_invalid");

        if (candidate.Abstained)
            return new Metrics(groundTruth.Count, 0, groundTruth.Count, 0,
                groundTruth.Count == 0 ? null : 0d,
                null,
                groundTruth.Count == 0 ? null : 1d,
                null, null, null, null, "measured", "candidate_abstained");

        var expected = groundTruth.Count;
        var predicted = candidate.Words.Count;
        var cellCount = ((long)expected + 1) * ((long)predicted + 1);
        if (cellCount > MaximumAlignmentCells)
            return EmptyMetrics(expected, 0, expected, predicted,
                "insufficient", "sequence_alignment_limit_exceeded");

        var expectedTokens = groundTruth.Select(word => NormalizeToken(word.Token)).ToArray();
        var candidateTokens = candidate.Words.Select(word => NormalizeToken(word.Token)).ToArray();
        var costs = new int[expected + 1, predicted + 1];
        for (var i = 0; i <= expected; i++) costs[i, 0] = i;
        for (var j = 0; j <= predicted; j++) costs[0, j] = j;

        for (var i = 1; i <= expected; i++)
        {
            for (var j = 1; j <= predicted; j++)
            {
                if (string.Equals(expectedTokens[i - 1], candidateTokens[j - 1], StringComparison.Ordinal))
                {
                    costs[i, j] = costs[i - 1, j - 1];
                    continue;
                }

                // A lexical substitution is deliberately represented as one omission plus one extra.
                // Ties prefer consuming the expected token first, making repeated-token alignment stable.
                var omit = costs[i - 1, j] + 1;
                var extra = costs[i, j - 1] + 1;
                costs[i, j] = Math.Min(omit, extra);
            }
        }

        var matches = new List<(int ExpectedIndex, int CandidateIndex)>();
        var missed = 0;
        var extras = 0;
        var row = expected;
        var column = predicted;
        while (row > 0 || column > 0)
        {
            if (row > 0 && column > 0 &&
                string.Equals(expectedTokens[row - 1], candidateTokens[column - 1], StringComparison.Ordinal) &&
                costs[row, column] == costs[row - 1, column - 1])
            {
                matches.Add((row - 1, column - 1));
                row--;
                column--;
            }
            else if (row > 0 && costs[row, column] == costs[row - 1, column] + 1)
            {
                missed++;
                row--;
            }
            else if (column > 0 && costs[row, column] == costs[row, column - 1] + 1)
            {
                extras++;
                column--;
            }
            else
            {
                return EmptyMetrics(expected, 0, expected, predicted,
                    "invalid", "sequence_alignment_backtrack_failed");
            }
        }

        matches.Reverse();
        var errors = new List<double>(matches.Count);
        var signedOffsets = new List<double>(matches.Count);
        foreach (var match in matches)
        {
            var signedOffset = candidate.Words[match.CandidateIndex].StartSeconds -
                               groundTruth[match.ExpectedIndex].OnsetSeconds;
            signedOffsets.Add(signedOffset);
            errors.Add(Math.Abs(signedOffset));
        }

        var orderedErrors = errors.OrderBy(value => value).ToArray();
        return new Metrics(
            expected, matches.Count, missed, extras,
            expected == 0 ? null : (double)matches.Count / expected,
            predicted == 0 ? null : (double)extras / predicted,
            expected == 0 ? null : (double)missed / expected,
            Median(orderedErrors),
            Percentile(orderedErrors, 0.95),
            orderedErrors.Length == 0 ? null : orderedErrors[^1],
            signedOffsets.Count < 2 ? null : signedOffsets[^1] - signedOffsets[0],
            "measured", null);
    }

    private static Metrics EmptyMetrics(
        int expected, int aligned, int missed, int extra,
        string status, string reasonCode) =>
        new(expected, aligned, missed, extra, null, null, null, null, null, null, null, status, reasonCode);

    private static double? Median(IReadOnlyList<double> sorted)
    {
        if (sorted.Count == 0) return null;
        var middle = sorted.Count / 2;
        return sorted.Count % 2 == 0
            ? (sorted[middle - 1] + sorted[middle]) / 2d
            : sorted[middle];
    }

    private static double? Percentile(IReadOnlyList<double> sorted, double percentile)
    {
        if (sorted.Count == 0) return null;
        var index = Math.Clamp((int)Math.Ceiling(percentile * sorted.Count) - 1, 0, sorted.Count - 1);
        return sorted[index];
    }

    private static string NormalizeToken(string value) =>
        value.Normalize(NormalizationForm.FormKC).Trim().ToLowerInvariant();

    private static bool ConfidenceValid(double? value) =>
        value is null || (double.IsFinite(value.Value) && value.Value is >= 0 and <= 1);

    private static bool IsImmutableRevision(string? value) =>
        value is { Length: 40 or 64 } && value.All(Uri.IsHexDigit);

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static bool Blank(string? value) => string.IsNullOrWhiteSpace(value);

    private static Validation Invalid(string reason) => new(false, reason);
}
