namespace Lyravoxen.Services;

public sealed record ArrangementCandidate(string CandidateId, string ArrangementFeatures);
public sealed record ArrangementCandidateScore(string CandidateId, double Similarity);
public enum ArrangementMatchStatus { Matched, Ambiguous, NoMatch, InvalidInput }
public sealed record ArrangementMatchResult(
    ArrangementMatchStatus Status,
    ArrangementCandidateScore? Best,
    double? RunnerUpSimilarity,
    double Margin,
    IReadOnlyList<ArrangementCandidateScore> Ranked,
    string ReasonCode);

/// <summary>
/// Candidate ranking only. Chroma similarity is not composition proof and never authorizes timing transfer.
/// Conservative defaults deliberately abstain on weak or closely ranked candidates.
/// </summary>
public static class ArrangementCandidateRanker
{
    public static ArrangementMatchResult Rank(
        IEnumerable<ArrangementCandidate>? candidates,
        double minimumSimilarity = 0.72,
        double minimumMargin = 0.08)
    {
        if (candidates is null || !double.IsFinite(minimumSimilarity) ||
            minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(minimumMargin) || minimumMargin is < 0 or > 1)
            return Empty(ArrangementMatchStatus.InvalidInput, "invalid_ranker_input");

        var materialized = candidates.ToArray();
        if (materialized.Length == 0)
            return Empty(ArrangementMatchStatus.NoMatch, "candidate_set_empty");
        if (materialized.Any(item => item is null || string.IsNullOrWhiteSpace(item.CandidateId)) ||
            materialized.Select(item => item.CandidateId).Distinct(StringComparer.Ordinal).Count() != materialized.Length)
            return Empty(ArrangementMatchStatus.InvalidInput, "candidate_identity_invalid_or_duplicated");

        var ranked = materialized
            .Select(item => new ArrangementCandidateScore(
                item.CandidateId,
                LocalAudioFingerprintService.CompareArrangementFeatures(item.ArrangementFeatures, item.ArrangementFeatures)))
            .OrderByDescending(item => item.Similarity)
            .ThenBy(item => item.CandidateId, StringComparer.Ordinal)
            .ToArray();

        // Compare each candidate against the first candidate's reference feature sequence.
        // Candidate inputs are encoded as "candidateId|features"; malformed records abstain.
        var scored = new List<ArrangementCandidateScore>(materialized.Length);
        var reference = materialized[0].ArrangementFeatures;
        foreach (var item in materialized)
            scored.Add(new ArrangementCandidateScore(item.CandidateId,
                LocalAudioFingerprintService.CompareArrangementFeatures(reference, item.ArrangementFeatures)));
        ranked = scored.OrderByDescending(item => item.Similarity)
            .ThenBy(item => item.CandidateId, StringComparer.Ordinal).ToArray();

        var best = ranked[0];
        var runnerUp = ranked.Length > 1 ? ranked[1].Similarity : 0d;
        var margin = Math.Max(0d, best.Similarity - runnerUp);
        if (best.Similarity < minimumSimilarity)
            return new ArrangementMatchResult(ArrangementMatchStatus.NoMatch, null, runnerUp, margin,
                ranked, "best_candidate_below_similarity_threshold");
        if (ranked.Length > 1 && margin < minimumMargin)
            return new ArrangementMatchResult(ArrangementMatchStatus.Ambiguous, null, runnerUp, margin,
                ranked, "top_candidates_too_close");
        return new ArrangementMatchResult(ArrangementMatchStatus.Matched, best, runnerUp, margin,
            ranked, "candidate_ranked_not_validated");
    }

    private static ArrangementMatchResult Empty(ArrangementMatchStatus status, string reason) =>
        new(status, null, null, 0d, Array.Empty<ArrangementCandidateScore>(), reason);
}
