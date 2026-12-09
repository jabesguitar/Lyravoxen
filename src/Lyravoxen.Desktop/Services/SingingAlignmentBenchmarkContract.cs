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
        double? EndToEndDriftSeconds);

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

    public static Metrics Evaluate(
        IReadOnlyList<GroundTruthWord>? groundTruth,
        CandidateResult? candidate)
    {
        if (groundTruth is null || candidate is null)
            return EmptyMetrics(0, 0, 0);
        var validation = ValidateCandidate(candidate);
        if (!validation.IsValid || groundTruth.Any(word => word is null ||
            Blank(word.Token) || !double.IsFinite(word.OnsetSeconds) ||
            word.OnsetSeconds < 0 || word.OnsetSeconds >= candidate.DurationSeconds) ||
            groundTruth.Zip(groundTruth.Skip(1), (left, right) => right.OnsetSeconds >= left.OnsetSeconds).Any(valid => !valid))
            return EmptyMetrics(groundTruth.Count, 0, groundTruth.Count);

        if (candidate.Abstained)
            return new Metrics(groundTruth.Count, 0, groundTruth.Count, 0,
                groundTruth.Count == 0 ? null : 0d,
                null,
                groundTruth.Count == 0 ? null : 1d,
                null, null, null, null);

        var errors = new List<double>();
        var signedOffsets = new List<double>();
        var aligned = 0;
        var missed = 0;
        var extra = 0;
        var paired = Math.Min(groundTruth.Count, candidate.Words.Count);
        for (var index = 0; index < paired; index++)
        {
            if (!string.Equals(NormalizeToken(groundTruth[index].Token),
                    NormalizeToken(candidate.Words[index].Token), StringComparison.Ordinal))
            {
                missed++;
                extra++;
                continue;
            }
            aligned++;
            var signedOffset = candidate.Words[index].StartSeconds - groundTruth[index].OnsetSeconds;
            signedOffsets.Add(signedOffset);
            errors.Add(Math.Abs(signedOffset));
        }
        missed += groundTruth.Count - paired;
        extra += candidate.Words.Count - paired;

        var totalPredicted = candidate.Words.Count;
        var totalExpected = groundTruth.Count;
        var orderedErrors = errors.OrderBy(value => value).ToArray();
        return new Metrics(
            totalExpected, aligned, missed, extra,
            totalExpected == 0 ? null : (double)aligned / totalExpected,
            totalPredicted == 0 ? null : (double)extra / totalPredicted,
            totalExpected == 0 ? null : (double)missed / totalExpected,
            Median(orderedErrors),
            Percentile(orderedErrors, 0.95),
            orderedErrors.Length == 0 ? null : orderedErrors[^1],
            signedOffsets.Count < 2 ? null : signedOffsets[^1] - signedOffsets[0]);
    }

    private static Metrics EmptyMetrics(int expected, int aligned, int missed) =>
        new(expected, aligned, missed, 0, null, null, null, null, null, null, null);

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
