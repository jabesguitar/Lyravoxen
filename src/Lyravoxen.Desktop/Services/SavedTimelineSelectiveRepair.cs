using Lyravoxen.Models;

namespace Lyravoxen.Services;

// A reference must have passed the existing exact validated profile gate before
// entering this planner. This pure method never claims acoustic validation.
internal sealed record SavedTimelineRepairChange(int CueIndex, double OriginalSeconds, double ProposedSeconds);
internal sealed record SavedTimelineRepairPlan(bool IsComparable, string ReasonCode,
    IReadOnlyList<LyricCue> Candidate, IReadOnlyList<SavedTimelineRepairChange> Changes,
    int PreservedCount, int UncertainCount)
{
    public bool RequiresReview => !IsComparable || Changes.Count > 0 || UncertainCount > 0;
    public bool CanApplyAutomatically => false;
}

internal static class SavedTimelineSelectiveRepair
{
    // Conservative diagnostic thresholds; not calibrated acoustic acceptance.
    internal const double PreserveToleranceSeconds = 0.35;
    internal const double RepairThresholdSeconds = 0.75;
    internal const int MaximumItems = 5000;

    internal static SavedTimelineRepairPlan Plan(IReadOnlyList<LyricCue>? saved,
        IReadOnlyList<WordCue>? reference, double durationSeconds)
    {
        static SavedTimelineRepairPlan Abstain(string reason) =>
            new(false, reason, Array.Empty<LyricCue>(), Array.Empty<SavedTimelineRepairChange>(), 0, 0);
        if (saved is null || reference is null || saved.Count is < 1 or > MaximumItems ||
            reference.Count is < 1 or > MaximumItems || !double.IsFinite(durationSeconds) || durationSeconds <= 0)
            return Abstain("invalid_input");
        double last = -1;
        foreach (var cue in saved)
        {
            if (cue is null || !double.IsFinite(cue.Seconds) || cue.Seconds < 0 ||
                cue.Seconds <= last || cue.Seconds > durationSeconds || string.IsNullOrWhiteSpace(cue.Text))
                return Abstain("saved_timeline_invalid");
            last = cue.Seconds;
        }
        last = -1;
        foreach (var word in reference)
        {
            if (word is null || !word.IsValid || word.Confidence < 0.82 ||
                word.StartSeconds <= last || word.EndSeconds > durationSeconds + 0.05 ||
                LyricsPreviewService.Normalize(word.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries).Length != 1)
                return Abstain("reference_timeline_invalid");
            last = word.StartSeconds;
        }
        // Full ordered token sequence must match exactly. No fuzzy text match,
        // partial matching or repeated chorus reassignment is permitted.
        var starts = new double[saved.Count];
        var position = 0;
        for (var i = 0; i < saved.Count; i++)
        {
            var tokens = LyricsPreviewService.Normalize(saved[i].Text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 || tokens.Length > reference.Count - position)
                return Abstain("lyrics_occurrence_mismatch");
            starts[i] = reference[position].StartSeconds;
            foreach (var token in tokens)
                if (!string.Equals(token, LyricsPreviewService.Normalize(reference[position++].Text), StringComparison.Ordinal))
                    return Abstain("lyrics_occurrence_mismatch");
        }
        if (position != reference.Count) return Abstain("lyrics_occurrence_mismatch");

        var proposed = saved.Select(LyricsPreviewService.CopyCue).ToArray();
        var changes = new List<SavedTimelineRepairChange>();
        var preserved = 0;
        var uncertain = 0;
        for (var i = 0; i < saved.Count; i++)
        {
            var error = Math.Abs(saved[i].Seconds - starts[i]);
            if (error <= PreserveToleranceSeconds)
            {
                if (saved[i].NeedsReview && !saved[i].IsManual) uncertain++;
                else preserved++;
                continue;
            }
            if (error < RepairThresholdSeconds)
            {
                uncertain++;
                continue;
            }
            changes.Add(new(i, saved[i].Seconds, starts[i]));
            proposed[i].Seconds = starts[i];
            // The candidate is not a human correction or an approved timeline.
            proposed[i].NeedsReview = true;
            proposed[i].IsManual = false;
            proposed[i].Confidence = null;
        }
        for (var i = 1; i < proposed.Length; i++)
            if (proposed[i].Seconds <= proposed[i - 1].Seconds)
                return Abstain("repair_crosses_preserved_boundary");
        return new(true, changes.Count > 0 ? "selective_repair_candidate" :
            uncertain > 0 ? "uncertain_saved_timing" : "saved_timing_preserved",
            proposed, changes, preserved, uncertain);
    }
}

// Bounded session deduplication, used on the UI dispatcher. A full cache
// must not permanently exclude new recordings during a long session.
internal sealed class SavedTimelineAuditDedup
{
    private readonly int _capacity;
    private readonly Dictionary<string, (string Fingerprint, long Sequence)> _items = new(StringComparer.Ordinal);
    private long _sequence;

    internal SavedTimelineAuditDedup(int capacity = 200)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    internal bool TryStart(string key, string fingerprint)
    {
        if (_items.TryGetValue(key, out var existing) &&
            string.Equals(existing.Fingerprint, fingerprint, StringComparison.Ordinal))
        {
            _items[key] = (fingerprint, ++_sequence);
            return false;
        }

        if (_items.Count >= _capacity && !_items.ContainsKey(key))
            _items.Remove(_items.OrderBy(item => item.Value.Sequence).First().Key);
        _items[key] = (fingerprint, ++_sequence);
        return true;
    }

    internal void Forget(string key, string fingerprint)
    {
        if (_items.TryGetValue(key, out var existing) &&
            string.Equals(existing.Fingerprint, fingerprint, StringComparison.Ordinal))
            _items.Remove(key);
    }
}

// UI-dispatcher-owned single flight per recording/mode; pending is replaced by
// the latest request rather than joining a task using the previous revision.
internal sealed class SavedTimelineAuditCoalescer<T>
{
    private readonly HashSet<string> _running = new(StringComparer.Ordinal);
    private readonly Dictionary<string, T> _pending = new(StringComparer.Ordinal);
    internal bool TryBegin(string key, T request)
    {
        if (_running.Add(key)) return true;
        _pending[key] = request;
        return false;
    }
    internal bool Finish(string key, out T pending)
    {
        _running.Remove(key);
        return _pending.Remove(key, out pending!);
    }
    internal static string RevisionKey(LibraryVideo video) =>
        RecordingLyricsHoldStore.Fingerprint(video) + ":" +
        System.Text.Json.JsonSerializer.Serialize(new { video.LyricsRevision, video.TrackName, video.Artist, video.Composer });
}
