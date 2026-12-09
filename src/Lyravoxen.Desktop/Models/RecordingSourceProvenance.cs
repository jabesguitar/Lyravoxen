namespace Lyravoxen.Models;

/// <summary>
/// Describes where an audio recording came from. A system loopback mix is never
/// interchangeable with an independently captured or imported instrumental stem.
/// This contract classifies provenance only; it does not create a capture source.
/// </summary>
public enum RecordingAudioSourceKind
{
    Unknown = 0,
    SystemPlaybackMix = 1,
    InstrumentalStemFile = 2,
    DedicatedInstrumentalCapture = 3,
    VocalReferenceStemFile = 4
}

public sealed record RecordingAudioSourceDescriptor(
    RecordingAudioSourceKind Kind,
    string SourceId,
    string Provenance,
    bool IsIndependentFromVocalReference);

public sealed record RecordingAudioSourceValidation(
    bool IsValid,
    bool CanBeInstrumentalPlayback,
    string ReasonCode);

public static class RecordingSourceProvenance
{
    public static RecordingAudioSourceValidation Validate(
        RecordingAudioSourceDescriptor? source,
        VocalToInstrumentalRecordingRole targetRole)
    {
        if (source is null)
            return Invalid("recording_source_missing");
        if (!Enum.IsDefined(source.Kind))
            return Invalid("recording_source_kind_invalid");
        if (string.IsNullOrWhiteSpace(source.SourceId))
            return Invalid("recording_source_id_missing");
        if (string.IsNullOrWhiteSpace(source.Provenance))
            return Invalid("recording_source_provenance_missing");

        if (targetRole == VocalToInstrumentalRecordingRole.VocalReference)
        {
            if (source.Kind == RecordingAudioSourceKind.SystemPlaybackMix)
                return Invalid("system_playback_mix_not_vocal_reference");
            if (source.Kind == RecordingAudioSourceKind.Unknown)
                return Invalid("recording_source_unknown");
            if (source.Kind != RecordingAudioSourceKind.VocalReferenceStemFile)
                return Invalid("recording_source_kind_not_vocal_reference");
            return new RecordingAudioSourceValidation(true, false, "vocal_reference_stem_source_valid");
        }

        if (targetRole != VocalToInstrumentalRecordingRole.InstrumentalPlayback)
            return Invalid("recording_target_role_invalid");

        if (source.Kind == RecordingAudioSourceKind.SystemPlaybackMix)
            return Invalid("system_playback_mix_not_independent_instrumental");
        if (source.Kind == RecordingAudioSourceKind.Unknown)
            return Invalid("recording_source_unknown");
        if (!source.IsIndependentFromVocalReference)
            return Invalid("recording_source_not_independent");

        return source.Kind switch
        {
            RecordingAudioSourceKind.InstrumentalStemFile =>
                new RecordingAudioSourceValidation(true, true, "instrumental_stem_source_valid"),
            RecordingAudioSourceKind.DedicatedInstrumentalCapture =>
                new RecordingAudioSourceValidation(true, true, "dedicated_instrumental_source_valid"),
            _ => Invalid("recording_source_kind_unsupported")
        };
    }

    private static RecordingAudioSourceValidation Invalid(string reasonCode) =>
        new(false, false, reasonCode);
}
