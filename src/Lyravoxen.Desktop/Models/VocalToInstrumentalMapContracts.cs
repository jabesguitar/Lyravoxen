namespace Lyravoxen.Models;

public enum VocalToInstrumentalRecordingRole
{
    VocalReference = 1,
    InstrumentalPlayback = 2
}

public sealed record VocalToInstrumentalRecordingIdentity(
    string RecordingId,
    VocalToInstrumentalRecordingRole Role,
    string AudioSha256,
    double DurationSeconds,
    string Source,
    string Provenance);

public sealed record MusicalAnchor(
    string AnchorId,
    double TimeSeconds,
    string SectionId,
    string OccurrenceId,
    string Layer,
    string EventKind);

public sealed record AnchorCorrespondence(
    MusicalAnchor VocalAnchor,
    MusicalAnchor PlaybackAnchor,
    string MatchingMethod,
    string EvidenceId);

public sealed record VocalToInstrumentalMapSegment(
    double VocalStartSeconds,
    double VocalEndSeconds,
    double PlaybackStartSeconds,
    double PlaybackEndSeconds,
    string SectionId,
    string OccurrenceId,
    string Layer,
    bool IsMapped,
    string? UnmatchedReason);

public sealed record VocalToInstrumentalMapBundle(
    int SchemaVersion,
    VocalToInstrumentalRecordingIdentity VocalRecording,
    VocalToInstrumentalRecordingIdentity PlaybackRecording,
    IReadOnlyList<AnchorCorrespondence> Anchors,
    IReadOnlyList<VocalToInstrumentalMapSegment> Segments,
    string EvidenceSetId);

public enum VocalToInstrumentalMapStatus
{
    Valid = 1,
    Abstain = 2
}

public sealed record VocalToInstrumentalMapValidationResult(
    VocalToInstrumentalMapStatus Status,
    string ReasonCode,
    IReadOnlyList<string> Issues)
{
    public bool IsValid => Status == VocalToInstrumentalMapStatus.Valid;
    public static VocalToInstrumentalMapValidationResult Valid() =>
        new(VocalToInstrumentalMapStatus.Valid, "map_structure_valid", Array.Empty<string>());
    public static VocalToInstrumentalMapValidationResult Abstain(params string[] issues) =>
        new(VocalToInstrumentalMapStatus.Abstain,
            issues.FirstOrDefault() ?? "map_not_verifiable", issues);
}
