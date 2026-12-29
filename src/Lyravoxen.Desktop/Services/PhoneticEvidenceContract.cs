using Lyravoxen.Models;

namespace Lyravoxen.Services;

public enum PhoneticEvidenceStatus { Unknown, Available, Rejected }
public enum PhoneticEvidenceOrigin { HumanVerified, ApprovedAcousticModel, ImportedExternal }

public sealed record PhonemeEvidence(string Symbol, double? StartSeconds, double? EndSeconds, double? AcousticConfidence);
public sealed record WordPhoneticEvidence(int WordIndex, int OccurrenceNumber, string SourceText, string? Ipa,
    IReadOnlyList<PhonemeEvidence> Phonemes, PhoneticEvidenceOrigin Origin, string ProviderId, string ProviderVersion);
public sealed record PhoneticEvidenceDocument(int SchemaVersion, string RecordingId, string LanguageTag,
    string TranscriptionRevision, PhoneticEvidenceStatus Status, IReadOnlyList<WordPhoneticEvidence> Words, bool NeedsReview);
public sealed record PhoneticEvidenceValidation(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>PT-BR phonetic evidence contract; lexical scores are deliberately not acoustic confidence.</summary>
public static class PhoneticEvidenceContract
{
    public const int CurrentSchemaVersion = 1;
    public const string BrazilianPortugueseTag = "pt-BR";

    public static PhoneticEvidenceValidation Validate(PhoneticEvidenceDocument document,
        IReadOnlyList<LyricWordOccurrence> expectedOccurrences, double? audioDurationSeconds = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(expectedOccurrences);
        var errors = new List<string>();
        if (document.SchemaVersion != CurrentSchemaVersion) errors.Add("Unsupported phonetic evidence schema version.");
        if (string.IsNullOrWhiteSpace(document.RecordingId)) errors.Add("RecordingId is required.");
        if (document.LanguageTag != BrazilianPortugueseTag) errors.Add("LanguageTag must be pt-BR.");
        if (string.IsNullOrWhiteSpace(document.TranscriptionRevision)) errors.Add("TranscriptionRevision is required.");
        if (!document.NeedsReview) errors.Add("Phonetic evidence must remain marked NeedsReview.");
        if (document.Status != PhoneticEvidenceStatus.Available && document.Words.Count != 0)
            errors.Add("Unavailable evidence cannot contain phoneme records.");
        if (document.Status == PhoneticEvidenceStatus.Available && document.Words.Count != expectedOccurrences.Count)
            errors.Add("Available evidence must map every expected lyric occurrence.");

        var seen = new HashSet<int>();
        foreach (var word in document.Words)
        {
            if (word.WordIndex < 0 || word.WordIndex >= expectedOccurrences.Count || !seen.Add(word.WordIndex))
            { errors.Add("WordIndex is outside the lyric occurrence set or duplicated."); continue; }
            var expected = expectedOccurrences[word.WordIndex];
            if (word.OccurrenceNumber != expected.OccurrenceNumber || word.SourceText != expected.Text)
                errors.Add("Evidence does not match the exact lyric occurrence.");
            if (word.Origin != PhoneticEvidenceOrigin.HumanVerified &&
                (string.IsNullOrWhiteSpace(word.ProviderId) || string.IsNullOrWhiteSpace(word.ProviderVersion)))
                errors.Add("Model/imported evidence requires provider identity and version.");
            if (word.Ipa is { Length: > 256 }) errors.Add("IPA transcription exceeds the supported length.");
            foreach (var phoneme in word.Phonemes)
            {
                if (string.IsNullOrWhiteSpace(phoneme.Symbol) || phoneme.Symbol.Length > 32)
                    errors.Add("Phoneme symbol is empty or too long.");
                if (phoneme.AcousticConfidence is double confidence &&
                    (!double.IsFinite(confidence) || confidence < 0 || confidence > 1))
                    errors.Add("Acoustic confidence must be null or between 0 and 1.");
                if (phoneme.StartSeconds.HasValue != phoneme.EndSeconds.HasValue)
                    errors.Add("Phoneme boundaries must both be present or both be absent.");
                if (phoneme.StartSeconds is double start && phoneme.EndSeconds is double end &&
                    (!double.IsFinite(start) || !double.IsFinite(end) || start < 0 || end <= start ||
                     (audioDurationSeconds is double duration &&
                      (!double.IsFinite(duration) || duration <= 0 || end > duration + 0.25))))
                    errors.Add("Phoneme interval is invalid or exceeds the recording duration.");
            }
        }
        if (document.Status == PhoneticEvidenceStatus.Available && seen.Count != expectedOccurrences.Count)
            errors.Add("At least one lyric occurrence has no phonetic evidence.");
        return new PhoneticEvidenceValidation(errors.Count == 0, errors);
    }

    public static PhoneticEvidenceDocument Unknown(string recordingId, string transcriptionRevision)
        => new(CurrentSchemaVersion, recordingId, BrazilianPortugueseTag, transcriptionRevision,
            PhoneticEvidenceStatus.Unknown, Array.Empty<WordPhoneticEvidence>(), true);
}
