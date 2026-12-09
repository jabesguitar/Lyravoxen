namespace Lyravoxen.Services;

public enum CorpusRightsStatus
{
    Unknown,
    VerifiedOpenLicense,
    ExplicitPermission,
    Prohibited
}

public sealed record CorpusSampleEvidence(
    string SampleId,
    string LanguageTag,
    string RecordingSha256,
    string TranscriptSha256,
    string SourceUri,
    CorpusRightsStatus RightsStatus,
    string? LicenseSpdx,
    string? PermissionEvidence,
    bool ConsentRecorded,
    int IndependentAnnotatorCount,
    bool Adjudicated);

public sealed record CorpusSampleValidation(bool EligibleForBenchmark, IReadOnlyList<string> Errors);

/// <summary>Validates provenance and annotation evidence; it does not create or certify a corpus.</summary>
public static class AuthorizedCorpusGate
{
    private static readonly HashSet<string> AcceptedLicenses = new(StringComparer.OrdinalIgnoreCase)
    {
        "CC0-1.0", "CC-BY-4.0", "CC-BY-SA-4.0"
    };

    public static CorpusSampleValidation Validate(CorpusSampleEvidence? sample)
    {
        var errors = new List<string>();
        if (sample is null) return new(false, new[] { "sample_missing" });
        if (string.IsNullOrWhiteSpace(sample.SampleId)) errors.Add("sample_id_missing");
        if (string.IsNullOrWhiteSpace(sample.LanguageTag)) errors.Add("language_missing");
        if (!IsSha256(sample.RecordingSha256)) errors.Add("recording_hash_invalid");
        if (!IsSha256(sample.TranscriptSha256)) errors.Add("transcript_hash_invalid");
        if (!Uri.TryCreate(sample.SourceUri, UriKind.Absolute, out var source) ||
            source.Scheme != Uri.UriSchemeHttps) errors.Add("source_must_be_https");
        if (!sample.ConsentRecorded) errors.Add("consent_not_recorded");
        if (sample.IndependentAnnotatorCount < 2) errors.Add("two_independent_annotations_required");
        if (!sample.Adjudicated) errors.Add("adjudication_required");

        switch (sample.RightsStatus)
        {
            case CorpusRightsStatus.VerifiedOpenLicense:
                if (string.IsNullOrWhiteSpace(sample.LicenseSpdx) ||
                    !AcceptedLicenses.Contains(sample.LicenseSpdx))
                    errors.Add("open_license_not_allowlisted");
                break;
            case CorpusRightsStatus.ExplicitPermission:
                if (string.IsNullOrWhiteSpace(sample.PermissionEvidence))
                    errors.Add("permission_evidence_missing");
                break;
            default:
                errors.Add("rights_not_verified_or_prohibited");
                break;
        }

        return new(errors.Count == 0, errors);
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
