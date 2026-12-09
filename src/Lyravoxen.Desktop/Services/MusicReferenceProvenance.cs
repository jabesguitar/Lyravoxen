namespace Lyravoxen.Services;

public enum RightsStatus { Unknown, VerifiedOpenLicense, ExplicitPermission, UserSupplied, Prohibited, Expired }
public enum ReferenceSourceKind { LyricsCatalog, Publisher, ArtistChannel, UserProvided, PublicArchive, Other }

public sealed record MusicReferenceProvenance(
    string WorkId,
    string VersionId,
    string Title,
    string Artist,
    string LanguageTag,
    string SourceUri,
    ReferenceSourceKind SourceKind,
    string LicenseSpdx,
    RightsStatus RightsStatus,
    string RightsEvidence,
    string RightsHolder,
    DateTimeOffset RetrievedAtUtc,
    DateTimeOffset? PermissionExpiresAtUtc,
    string ContentSha256,
    string ArrangementFingerprint,
    string? VocalReferenceUri);

public sealed record ProvenanceValidation(bool IsUsableForAutomaticAlignment, IReadOnlyList<string> Errors);

/// <summary>Conservative gate for candidate lyric/vocal references. It records provenance, not lyric text.</summary>
public static class MusicReferenceProvenanceValidator
{
    private static readonly System.Text.RegularExpressions.Regex Hash =
        new("^[a-fA-F0-9]{64}$", System.Text.RegularExpressions.RegexOptions.Compiled);

    public static ProvenanceValidation Validate(MusicReferenceProvenance? item, DateTimeOffset nowUtc)
    {
        var errors = new List<string>();
        void Reject(string reason) => errors.Add(reason);
        if (item is null) return new(false, new[] { "reference_missing" });
        if (string.IsNullOrWhiteSpace(item.WorkId) || string.IsNullOrWhiteSpace(item.VersionId) ||
            string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.Artist))
            Reject("work_and_version_identity_required");
        if (!string.Equals(item.LanguageTag, "pt-BR", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(item.LanguageTag))
            Reject("language_tag_required");
        if (!Uri.TryCreate(item.SourceUri, UriKind.Absolute, out var source) ||
            source.Scheme != Uri.UriSchemeHttps)
            Reject("source_must_be_https");
        if (!Hash.IsMatch(item.ContentSha256 ?? string.Empty))
            Reject("content_sha256_required");
        if (string.IsNullOrWhiteSpace(item.ArrangementFingerprint))
            Reject("arrangement_fingerprint_required");
        if (item.RetrievedAtUtc == default || item.RetrievedAtUtc > nowUtc.AddMinutes(5))
            Reject("retrieval_timestamp_invalid");
        if (string.IsNullOrWhiteSpace(item.RightsEvidence) || string.IsNullOrWhiteSpace(item.RightsHolder))
            Reject("rights_evidence_and_holder_required");
        if (item.RightsStatus is RightsStatus.Unknown or RightsStatus.Prohibited or RightsStatus.Expired)
            Reject("rights_status_not_usable");
        if (item.RightsStatus == RightsStatus.VerifiedOpenLicense &&
            (string.IsNullOrWhiteSpace(item.LicenseSpdx) || item.LicenseSpdx.Equals("unknown", StringComparison.OrdinalIgnoreCase)))
            Reject("verified_license_must_have_spdx");
        if (item.RightsStatus == RightsStatus.ExplicitPermission &&
            item.PermissionExpiresAtUtc.HasValue && item.PermissionExpiresAtUtc.Value <= nowUtc)
            Reject("permission_expired");
        if (item.VocalReferenceUri is not null &&
            (!Uri.TryCreate(item.VocalReferenceUri, UriKind.Absolute, out var vocal) || vocal.Scheme != Uri.UriSchemeHttps))
            Reject("vocal_reference_must_be_https");
        return new(errors.Count == 0, errors);
    }
}
