namespace Lyravoxen.Services;

/// <summary>Metadata-only manifest for consented audio evaluation assets. Audio is never embedded.</summary>
public static class AuthorizedCorpusManifest
{
    public const int CurrentSchemaVersion = 1;
    public sealed record Annotation(string AnnotatorId, string ReviewerId, string Method,
        string ToolVersion, string Unit, bool HumanReviewed);
    public sealed record Asset(string AssetId, string RecordingId, string RecordingGroupId,
        string CompositionId, string ArrangementId, string Role, string Sha256,
        string SourceUri, string RightsHolder, string LicenseId, bool LicenseVerified,
        string ConsentReference, bool ConsentVerified, IReadOnlyList<string> PermittedUses,
        double DurationSeconds, int SampleRate, Annotation? GroundTruth);
    public sealed record Manifest(int SchemaVersion, string CorpusId, string Purpose,
        IReadOnlyList<Asset> Assets);
    public sealed record Validation(bool IsValid, string ReasonCode);

    public static Validation Validate(Manifest? manifest, string requiredUse = "synchronization-evaluation")
    {
        if (manifest is null || string.IsNullOrWhiteSpace(manifest.CorpusId) ||
            string.IsNullOrWhiteSpace(manifest.Purpose) || manifest.Assets is null || manifest.Assets.Count == 0)
            return Invalid("manifest_missing_required_fields");
        if (string.IsNullOrWhiteSpace(requiredUse)) return Invalid("required_use_missing");
        if (manifest.SchemaVersion != CurrentSchemaVersion) return Invalid("schema_version_unsupported");
        if (manifest.Assets.Any(a=>a is null)) return Invalid("asset_missing");
        if (manifest.Assets.Select(a=>a.AssetId).Any(string.IsNullOrWhiteSpace) ||
            manifest.Assets.Select(a=>a.AssetId).Distinct(StringComparer.Ordinal).Count()!=manifest.Assets.Count)
            return Invalid("asset_identity_missing_or_duplicated");
        foreach (var a in manifest.Assets)
        {
            if (string.IsNullOrWhiteSpace(a.RecordingId) || string.IsNullOrWhiteSpace(a.RecordingGroupId) ||
                string.IsNullOrWhiteSpace(a.CompositionId) || string.IsNullOrWhiteSpace(a.ArrangementId))
                return Invalid("recording_lineage_missing");
            if (a.Role is not ("vocal-reference" or "instrumental-playback"))
                return Invalid("asset_role_invalid");
            if (string.IsNullOrWhiteSpace(a.Sha256) || a.Sha256.Length!=64 || !a.Sha256.All(Uri.IsHexDigit)) return Invalid("sha256_invalid");
            if (string.IsNullOrWhiteSpace(a.SourceUri) || !Uri.TryCreate(a.SourceUri,UriKind.Absolute,out var uri) || uri.Scheme is not ("https" or "file"))
                return Invalid("source_uri_invalid");
            if (string.IsNullOrWhiteSpace(a.RightsHolder) || string.IsNullOrWhiteSpace(a.LicenseId) ||
                !a.LicenseVerified) return Invalid("license_not_verified");
            if (string.IsNullOrWhiteSpace(a.ConsentReference) || !a.ConsentVerified)
                return Invalid("consent_not_verified");
            if (a.PermittedUses is null || a.PermittedUses.Count == 0 ||
                a.PermittedUses.Any(string.IsNullOrWhiteSpace) ||
                !a.PermittedUses.Contains(requiredUse,StringComparer.Ordinal))
                return Invalid("requested_use_not_permitted");
            if (!double.IsFinite(a.DurationSeconds) || a.DurationSeconds<=0 ||
                a.SampleRate is < 8000 or > 192000) return Invalid("audio_metadata_invalid");
            if (a.GroundTruth is { } gt &&
                (string.IsNullOrWhiteSpace(gt.AnnotatorId) || string.IsNullOrWhiteSpace(gt.ReviewerId) ||
                 string.IsNullOrWhiteSpace(gt.Method) || string.IsNullOrWhiteSpace(gt.ToolVersion) ||
                 string.IsNullOrWhiteSpace(gt.Unit) || !gt.HumanReviewed))
                return Invalid("ground_truth_provenance_invalid");
        }
        if (manifest.Assets.GroupBy(a=>a.Sha256,StringComparer.OrdinalIgnoreCase)
            .Any(g=>g.Select(a=>a.RecordingGroupId).Distinct(StringComparer.Ordinal).Count()>1))
            return Invalid("duplicate_audio_hash_conflicting_lineage");
        return new Validation(true,"manifest_authorized_for_declared_use");
    }
    private static Validation Invalid(string reason)=>new(false,reason);
}
