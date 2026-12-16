using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen.Services;

/// <summary>Opt-in research only. This contract is not a playback or trust decision.
/// Credentials, quota checks and the remote transport are deliberately outside it.</summary>
public sealed record KaggleResearchRequest(
    string RequestId, string RecordingSha256, string ReferenceSha256,
    string EngineId, string EngineVersion, int ExpectedOccurrences,
    double DurationSeconds, int MaxRuntimeSeconds,
    bool ExplicitConsent, bool InputAuthorized, bool PrivateNotebook);

public sealed record KaggleOccurrenceCandidate(int Index, double StartSeconds, double EndSeconds, double Confidence);
public sealed record KaggleResearchResponse(
    int ProtocolVersion, string RequestFingerprint, string EngineId, string EngineVersion,
    string RecordingSha256, string ReferenceSha256, string Status,
    IReadOnlyList<KaggleOccurrenceCandidate>? Occurrences, bool ClaimsValidated);

public sealed record KaggleResearchReview(
    string RequestFingerprint, IReadOnlyList<KaggleOccurrenceCandidate> Occurrences)
{
    public bool RequiresReview => true;
    public bool CanProject => false;
}

public static class KaggleResearchJobContract
{
    public const int ProtocolVersion = 1;
    public const int MaximumOccurrences = 20000;
    private static bool HexHash(string? value) => value is { Length:64 } &&
        value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool SafeId(string? value) => value is {Length: >0 and <=128} &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_');
    public static bool IsValid(KaggleResearchRequest? q) =>
        q is not null && q.ExplicitConsent && q.InputAuthorized && q.PrivateNotebook &&
        SafeId(q.RequestId) && HexHash(q.RecordingSha256) && HexHash(q.ReferenceSha256) &&
        SafeId(q.EngineId) && SafeId(q.EngineVersion) &&
        q.ExpectedOccurrences is >0 and <=MaximumOccurrences &&
        double.IsFinite(q.DurationSeconds) && q.DurationSeconds is >0 and <=1800 &&
        q.MaxRuntimeSeconds is >=60 and <=3600;

    public static string Fingerprint(KaggleResearchRequest q)
    {
        if (!IsValid(q)) throw new ArgumentException("kaggle_request_invalid", nameof(q));
        var data = FormattableString.Invariant(
            $"{ProtocolVersion}|{q.RequestId}|{q.RecordingSha256}|{q.ReferenceSha256}|{q.EngineId}|{q.EngineVersion}|{q.ExpectedOccurrences}|{q.DurationSeconds:R}|{q.MaxRuntimeSeconds}|private-research");
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(data))).ToLowerInvariant();
    }

    // Results are shadow candidates. A matching fingerprint proves correlation, not acoustic accuracy.
    public static bool TryReview(KaggleResearchRequest? q, KaggleResearchResponse? r,
        out KaggleResearchReview? review)
    {
        review = null;
        if (q is null || !IsValid(q) || r is null || r.ProtocolVersion != ProtocolVersion ||
            r.ClaimsValidated || r.Status != "complete" ||
            r.RequestFingerprint != Fingerprint(q) || r.EngineId != q.EngineId ||
            r.EngineVersion != q.EngineVersion || r.RecordingSha256 != q.RecordingSha256 ||
            r.ReferenceSha256 != q.ReferenceSha256 ||
            r.Occurrences is null || r.Occurrences.Count == 0 || r.Occurrences.Count > q.ExpectedOccurrences)
            return false;

        var copy = new List<KaggleOccurrenceCandidate>(r.Occurrences.Count);
        int previousIndex = -1;
        double previousStart = -1;
        foreach (var item in r.Occurrences)
        {
            if (item is null || item.Index <= previousIndex || item.Index >= q.ExpectedOccurrences ||
                !double.IsFinite(item.StartSeconds) || !double.IsFinite(item.EndSeconds) ||
                !double.IsFinite(item.Confidence) || item.StartSeconds < 0 ||
                item.StartSeconds < previousStart || item.EndSeconds <= item.StartSeconds ||
                item.EndSeconds > q.DurationSeconds || item.Confidence is < 0 or > 1)
                return false;
            previousIndex = item.Index;
            previousStart = item.StartSeconds;
            copy.Add(item with { });
        }
        review = new KaggleResearchReview(Fingerprint(q), copy.AsReadOnly());
        return true;
    }
}
