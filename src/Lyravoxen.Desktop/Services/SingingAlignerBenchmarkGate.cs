namespace Lyravoxen.Services;

public sealed record SingingAlignerBenchmarkEvidence(
    string EngineId, string EngineVersion, string ModelId, string ModelRevision,
    string CodeLicenseSpdx, string WeightsLicenseSpdx, string LanguageTag,
    string CorpusId, string CorpusManifestSha256, int SampleCount,
    double WordErrorRate, double OnsetMaeMilliseconds, double OnsetP95Milliseconds,
    double RealTimeFactor, int FailedSamples, DateTimeOffset MeasuredAtUtc);

public sealed record SingingAlignerBenchmarkDecision(
    bool EligibleForControlledTrial, IReadOnlyList<string> Reasons);

/// <summary>Evidence gate only: does not claim a model winner or run an acoustic benchmark.</summary>
public static class SingingAlignerBenchmarkGate
{
    private static readonly System.Text.RegularExpressions.Regex Hash =
        new("^[a-fA-F0-9]{64}$", System.Text.RegularExpressions.RegexOptions.Compiled);

    public static SingingAlignerBenchmarkDecision Evaluate(SingingAlignerBenchmarkEvidence? evidence)
    {
        var reasons = new List<string>();
        void Reject(string reason) => reasons.Add(reason);
        if (evidence is null) return new(false, new[] { "benchmark_evidence_missing" });
        if (string.IsNullOrWhiteSpace(evidence.EngineId) || string.IsNullOrWhiteSpace(evidence.EngineVersion) ||
            string.IsNullOrWhiteSpace(evidence.ModelId) || string.IsNullOrWhiteSpace(evidence.ModelRevision))
            Reject("engine_and_model_must_be_pinned");
        if (string.IsNullOrWhiteSpace(evidence.CodeLicenseSpdx) ||
            string.IsNullOrWhiteSpace(evidence.WeightsLicenseSpdx) ||
            evidence.WeightsLicenseSpdx.Equals("unknown", StringComparison.OrdinalIgnoreCase))
            Reject("code_and_weights_licenses_must_be_verified");
        if (!string.Equals(evidence.LanguageTag, "pt-BR", StringComparison.OrdinalIgnoreCase))
            Reject("pt_br_evidence_required");
        if (string.IsNullOrWhiteSpace(evidence.CorpusId) || !Hash.IsMatch(evidence.CorpusManifestSha256 ?? ""))
            Reject("versioned_corpus_manifest_required");
        if (evidence.SampleCount < 30) Reject("at_least_30_samples_required");
        if (!double.IsFinite(evidence.WordErrorRate) || evidence.WordErrorRate is < 0 or > 1)
            Reject("wer_invalid");
        if (!double.IsFinite(evidence.OnsetMaeMilliseconds) || evidence.OnsetMaeMilliseconds < 0 ||
            !double.IsFinite(evidence.OnsetP95Milliseconds) || evidence.OnsetP95Milliseconds < evidence.OnsetMaeMilliseconds)
            Reject("onset_error_metrics_invalid");
        if (!double.IsFinite(evidence.RealTimeFactor) || evidence.RealTimeFactor <= 0)
            Reject("real_time_factor_invalid");
        if (evidence.FailedSamples < 0 || evidence.FailedSamples > evidence.SampleCount)
            Reject("failed_sample_count_invalid");
        if (evidence.MeasuredAtUtc == default || evidence.MeasuredAtUtc > DateTimeOffset.UtcNow.AddMinutes(5))
            Reject("measurement_timestamp_invalid");
        return new(reasons.Count == 0, reasons);
    }
}
