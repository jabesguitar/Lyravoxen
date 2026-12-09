using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Services;

namespace Lyravoxen.Services;

/// <summary>
/// Versioned identity for the exact feature-extraction configuration used to produce chroma
/// frames. This is provenance metadata only; it does not change extraction or authorize cues.
/// </summary>
public sealed record ChromaExtractionProvenance(
    int SchemaVersion,
    string ExtractorId,
    string ExtractorVersion,
    int SampleRate,
    int FftSize,
    int HopSize,
    double MinimumFrequencyHz,
    double MaximumFrequencyHz,
    int MaximumFrames,
    string Fingerprint)
{
    public const int CurrentSchemaVersion = 1;
    public const string CurrentExtractorId = "lyravoxen.temporal-chroma";
    public const string CurrentExtractorVersion = "1.0.0";

    public static ChromaExtractionProvenance Create(
        TemporalChromaFeatureExtractor.Options options,
        string extractorVersion = CurrentExtractorVersion)
    {
        ArgumentNullException.ThrowIfNull(options);
        var profile = new ChromaExtractionProvenance(
            CurrentSchemaVersion, CurrentExtractorId, extractorVersion,
            options.SampleRate, options.FftSize, options.HopSize,
            options.MinimumFrequencyHz, options.MaximumFrequencyHz,
            options.MaximumFrames, string.Empty);
        return profile with { Fingerprint = ComputeFingerprint(profile) };
    }

    public static (bool IsValid, string ReasonCode) Validate(ChromaExtractionProvenance? profile)
    {
        if (profile is null) return (false, "profile_missing");
        if (profile.SchemaVersion != CurrentSchemaVersion) return (false, "schema_version_unsupported");
        if (!string.Equals(profile.ExtractorId, CurrentExtractorId, StringComparison.Ordinal))
            return (false, "extractor_id_unsupported");
        if (string.IsNullOrWhiteSpace(profile.ExtractorVersion)) return (false, "extractor_version_missing");
        if (profile.SampleRate is < 8000 or > 48000 ||
            profile.FftSize < 256 || (profile.FftSize & (profile.FftSize - 1)) != 0 ||
            profile.HopSize < 1 || profile.HopSize > profile.FftSize ||
            !double.IsFinite(profile.MinimumFrequencyHz) ||
            !double.IsFinite(profile.MaximumFrequencyHz) ||
            profile.MinimumFrequencyHz <= 0 ||
            profile.MaximumFrequencyHz <= profile.MinimumFrequencyHz ||
            profile.MaximumFrequencyHz > profile.SampleRate / 2d ||
            profile.MaximumFrames < 1 ||
            profile.MaximumFrames > ArrangementSubsequenceMatcher.MaxPlaybackFrames)
            return (false, "extraction_configuration_invalid");
        if (profile.Fingerprint.Length != 64 ||
            !profile.Fingerprint.All(Uri.IsHexDigit))
            return (false, "fingerprint_invalid");
        var expected = ComputeFingerprint(profile);
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromHexString(profile.Fingerprint),
            Convert.FromHexString(expected))
            ? (true, "provenance_valid")
            : (false, "fingerprint_mismatch");
    }

    private static string ComputeFingerprint(ChromaExtractionProvenance profile)
    {
        var canonical = string.Join("|",
            profile.SchemaVersion.ToString(CultureInfo.InvariantCulture),
            profile.ExtractorId,
            profile.ExtractorVersion,
            profile.SampleRate.ToString(CultureInfo.InvariantCulture),
            profile.FftSize.ToString(CultureInfo.InvariantCulture),
            profile.HopSize.ToString(CultureInfo.InvariantCulture),
            profile.MinimumFrequencyHz.ToString("R", CultureInfo.InvariantCulture),
            profile.MaximumFrequencyHz.ToString("R", CultureInfo.InvariantCulture),
            profile.MaximumFrames.ToString(CultureInfo.InvariantCulture));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
    }
}
