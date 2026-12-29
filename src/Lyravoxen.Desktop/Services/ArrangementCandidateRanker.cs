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
/// Ranks candidate arrangements against an explicit reference. Scores are discovery hints only;
/// they never validate a composition or authorize transfer of lyric timings.
/// </summary>
public static class ArrangementCandidateRanker
{
    public static ArrangementMatchResult Rank(
        string? referenceFeatures,
        IEnumerable<ArrangementCandidate>? candidates,
        double minimumSimilarity = 0.72,
        double minimumMargin = 0.08)
    {
        if (string.IsNullOrWhiteSpace(referenceFeatures) || candidates is null ||
            !double.IsFinite(minimumSimilarity) || minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(minimumMargin) || minimumMargin is < 0 or > 1)
            return Empty(ArrangementMatchStatus.InvalidInput, "invalid_ranker_input");

        var materialized = candidates.ToArray();
        if (materialized.Length == 0)
            return Empty(ArrangementMatchStatus.NoMatch, "candidate_set_empty");
        if (materialized.Any(item => item is null || string.IsNullOrWhiteSpace(item.CandidateId)) ||
            materialized.Select(item => item.CandidateId).Distinct(StringComparer.Ordinal).Count() != materialized.Length)
            return Empty(ArrangementMatchStatus.InvalidInput, "candidate_identity_invalid_or_duplicated");

        var ranked = materialized
            .Select(item => new ArrangementCandidateScore(item.CandidateId,
                ArrangementFeatureComparer.Compare(referenceFeatures, item.ArrangementFeatures)))
            .OrderByDescending(item => item.Similarity)
            .ThenBy(item => item.CandidateId, StringComparer.Ordinal)
            .ToArray();

        var best = ranked[0];
        if (best.Similarity < minimumSimilarity)
            return new ArrangementMatchResult(ArrangementMatchStatus.NoMatch, null,
                ranked.Length > 1 ? ranked[1].Similarity : null, 0d,
                ranked, "best_candidate_below_similarity_threshold");
        if (ranked.Length == 1)
            return new ArrangementMatchResult(ArrangementMatchStatus.Ambiguous, null, null, 0d,
                ranked, "insufficient_candidates_to_establish_margin");

        var runnerUp = ranked[1].Similarity;
        var margin = Math.Max(0d, best.Similarity - runnerUp);
        if (ranked.Length > 1 && margin < minimumMargin)
            return new ArrangementMatchResult(ArrangementMatchStatus.Ambiguous, null, runnerUp, margin,
                ranked, "top_candidates_too_close");
        return new ArrangementMatchResult(ArrangementMatchStatus.Matched, best, runnerUp, margin,
            ranked, "candidate_ranked_not_validated");
    }

    private static ArrangementMatchResult Empty(ArrangementMatchStatus status, string reason) =>
        new(status, null, null, 0d, Array.Empty<ArrangementCandidateScore>(), reason);
}
