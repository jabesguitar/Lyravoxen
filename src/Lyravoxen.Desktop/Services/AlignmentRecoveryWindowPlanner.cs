using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoveryWindow(
    int WindowIndex, double StartSeconds, double EndSeconds,
    int FirstOriginalCueIndex, int LastOriginalCueIndex,
    IReadOnlyList<int> SegmentIndexes, IReadOnlyList<string> ReasonCodes,
    AlignmentRetryPlan RetryPlan)
{
    public bool ShadowOnly => true;
}

public sealed record AlignmentRecoveryWindowPlan(
    bool IsComparable, bool NeedsReview,
    IReadOnlyList<AlignmentRecoveryWindow> Windows,
    IReadOnlyList<string> Issues);

/// <summary>Plans bounded retry windows from text/time diagnostics; never executes or promotes an engine.</summary>
public static class AlignmentRecoveryWindowPlanner
{
    public static AlignmentRecoveryWindowPlan Plan(
        IReadOnlyList<WordCue> originalCues, VocalAlignmentDiagnosticsReport diagnostics,
        string candidateId, string targetEngineId, double audioDurationSeconds,
        int attempt = 1, int maximumAttempts = 2, double contextSeconds = 2.5,
        double maximumWindowSeconds = 45, int maximumWindows = 8,
        double driftThresholdMilliseconds = 120)
    {
        ArgumentNullException.ThrowIfNull(originalCues);
        ArgumentNullException.ThrowIfNull(diagnostics);
        ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetEngineId);
        if (!double.IsFinite(audioDurationSeconds) || audioDurationSeconds <= 0 || audioDurationSeconds > 86400)
            throw new ArgumentOutOfRangeException(nameof(audioDurationSeconds));
        if (attempt < 1 || maximumAttempts < 1 || maximumAttempts > 3 || attempt > maximumAttempts)
            throw new ArgumentOutOfRangeException(nameof(attempt));
        if (!double.IsFinite(contextSeconds) || contextSeconds < 0 || contextSeconds > 15)
            throw new ArgumentOutOfRangeException(nameof(contextSeconds));
        if (!double.IsFinite(maximumWindowSeconds) || maximumWindowSeconds < 1 || maximumWindowSeconds > 120)
            throw new ArgumentOutOfRangeException(nameof(maximumWindowSeconds));
        if (maximumWindows is < 1 or > 32)
            throw new ArgumentOutOfRangeException(nameof(maximumWindows));
        if (!double.IsFinite(driftThresholdMilliseconds) || driftThresholdMilliseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(driftThresholdMilliseconds));

        if (!diagnostics.Comparison.IsComparable || !WordCueTimelineValidator.IsValid(originalCues) ||
            originalCues.Any(cue => cue.EndSeconds > audioDurationSeconds + 0.05))
        {
            var inputIssues = diagnostics.ReviewReasons.Concat(new[] { "retry_window_input_not_comparable" })
                .Distinct(StringComparer.Ordinal).ToArray();
            return new AlignmentRecoveryWindowPlan(false, true, Array.Empty<AlignmentRecoveryWindow>(), inputIssues);
        }

        var issues = new List<string>();
        var raw = new List<(double Start, double End, int First, int Last, int Segment, string Reason)>();
        foreach (var segment in diagnostics.Segments)
        {
            var hasLexicalGap = segment.MissingWordCount > 0 || segment.ExtraWordCount > 0;
            var hasDrift = segment.SegmentDriftMilliseconds.HasValue &&
                Math.Abs(segment.SegmentDriftMilliseconds.Value) > driftThresholdMilliseconds;
            var hasNoMatches = segment.MatchedWordCount == 0;
            if (!hasLexicalGap && !hasDrift && !hasNoMatches) continue;

            var first = Math.Clamp(segment.OriginalStartIndex, 0, originalCues.Count);
            var endExclusive = Math.Clamp(segment.OriginalStartIndex + segment.OriginalWordCount, first, originalCues.Count);
            if (first >= endExclusive) continue;
            var reason = hasNoMatches ? "unmatched_segment" : hasLexicalGap ? "lexical_gap" : "segment_drift";

            var chunkFirst = -1;
            var chunkLast = -1;
            var chunkStart = 0d;
            var chunkEnd = 0d;
            for (var cueIndex = first; cueIndex < endExclusive; cueIndex++)
            {
                var cueStart = Math.Max(0, originalCues[cueIndex].StartSeconds - contextSeconds);
                var cueEnd = Math.Min(audioDurationSeconds, originalCues[cueIndex].EndSeconds + contextSeconds);
                if (cueEnd <= cueStart || cueEnd - cueStart > maximumWindowSeconds)
                {
                    if (chunkFirst >= 0)
                    {
                        raw.Add((chunkStart, chunkEnd, chunkFirst, chunkLast, segment.SegmentIndex, reason));
                        chunkFirst = -1;
                        chunkLast = -1;
                    }
                    issues.Add("retry_window_cue_exceeds_maximum_window");
                    continue;
                }

                if (chunkFirst < 0)
                {
                    chunkFirst = cueIndex;
                    chunkLast = cueIndex;
                    chunkStart = cueStart;
                    chunkEnd = cueEnd;
                    continue;
                }

                if (cueEnd - chunkStart > maximumWindowSeconds)
                {
                    raw.Add((chunkStart, chunkEnd, chunkFirst, chunkLast, segment.SegmentIndex, reason));
                    chunkFirst = cueIndex;
                    chunkLast = cueIndex;
                    chunkStart = cueStart;
                    chunkEnd = cueEnd;
                    continue;
                }

                chunkLast = cueIndex;
                chunkEnd = Math.Max(chunkEnd, cueEnd);
            }

            if (chunkFirst >= 0)
                raw.Add((chunkStart, chunkEnd, chunkFirst, chunkLast, segment.SegmentIndex, reason));
        }

        var merged = new List<(double Start, double End, int First, int Last, HashSet<int> Segments, HashSet<string> Reasons)>();
        foreach (var item in raw.OrderBy(item => item.Start).ThenBy(item => item.End))
        {
            if (item.End <= item.Start || item.End > audioDurationSeconds + 0.001) continue;
            if (merged.Count > 0)
            {
                var previous = merged[^1];
                var mergedEnd = Math.Max(previous.End, item.End);
                if (item.Start <= previous.End && mergedEnd - previous.Start <= maximumWindowSeconds)
                {
                    previous.Segments.Add(item.Segment);
                    previous.Reasons.Add(item.Reason);
                    merged[^1] = (previous.Start, mergedEnd, Math.Min(previous.First, item.First),
                        Math.Max(previous.Last, item.Last), previous.Segments, previous.Reasons);
                    continue;
                }
            }
            merged.Add((item.Start, item.End, item.First, item.Last,
                new HashSet<int> { item.Segment }, new HashSet<string>(StringComparer.Ordinal) { item.Reason }));
        }

        var windows = merged.Take(maximumWindows).Select((item, index) =>
        {
            var reasons = item.Reasons.OrderBy(value => value, StringComparer.Ordinal).ToArray();
            var retry = new AlignmentRetryPlan(candidateId, string.Join("+", reasons), targetEngineId,
                item.Start, item.End, attempt, maximumAttempts);
            return new AlignmentRecoveryWindow(index, item.Start, item.End, item.First, item.Last,
                item.Segments.OrderBy(value => value).ToArray(), reasons, retry);
        }).ToArray();

        if (merged.Count > maximumWindows) issues.Add("retry_window_limit_reached");
        if (windows.Length == 0 && diagnostics.NeedsReview)
            issues.Add("review_required_without_safe_retry_window");
        return new AlignmentRecoveryWindowPlan(true, true, windows, issues);
    }
}
