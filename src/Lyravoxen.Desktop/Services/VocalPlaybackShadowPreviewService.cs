using System;
using System.Collections.Generic;
using System.Linq;

namespace Lyravoxen.Services;

/// <summary>
/// Builds ordered vocal section/occurrence spans from the CTC shadow result and
/// aligns those spans against an instrumental chroma sequence. Diagnostic only.
/// </summary>
public sealed record VocalPlaybackOccurrence(
    int SectionIndex, int StanzaIndex, double StartSeconds, double EndSeconds, string? SectionLabel = null);


public sealed record VocalPlaybackWordCue(
    int WordIndex, string Text, double StartSeconds, double EndSeconds);

public sealed record VocalPlaybackMappedWord(
    int WordIndex, string Text,
    double VocalStartSeconds, double VocalEndSeconds,
    double PlaybackStartSeconds, double PlaybackEndSeconds);

public sealed record VocalPlaybackWordMappingResult(
    bool IsComparable, bool NeedsReview,
    IReadOnlyList<VocalPlaybackMappedWord> Words, string ReasonCode);

public static class VocalPlaybackShadowPreviewService
{
    public static PlaybackReferenceAlignmentResult Align(
        IReadOnlyList<TemporalChromaFrame> vocalFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalPlaybackOccurrence> occurrenceCues)
    {
        var segments = BuildSegments(occurrenceCues);
        if (segments.Count < 2)
            return new PlaybackReferenceAlignmentResult(false, true, null,
                Array.Empty<PlaybackReferenceSegmentDiagnostic>(), "insufficient_vocal_occurrences");
        return PlaybackReferenceAlignmentService.AlignSegments(vocalFrames, playbackFrames, segments);
    }

    public static IReadOnlyList<VocalReferenceSegment> BuildSegments(
        IReadOnlyList<VocalPlaybackOccurrence> occurrenceCues)
    {
        ArgumentNullException.ThrowIfNull(occurrenceCues);
        if (occurrenceCues.Count == 0) return Array.Empty<VocalReferenceSegment>();

        var segments = new List<VocalReferenceSegment>();
        var first = occurrenceCues[0];
        var sectionIndex = first.SectionIndex;
        var stanzaIndex = first.StanzaIndex;
        var start = first.StartSeconds;
        var end = first.EndSeconds;
        var previousStart = first.StartSeconds;

        if (!ValidCue(first)) return Array.Empty<VocalReferenceSegment>();
        for (var i = 1; i < occurrenceCues.Count; i++)
        {
            var cue = occurrenceCues[i];
            if (!ValidCue(cue) || cue.StartSeconds < previousStart)
                return Array.Empty<VocalReferenceSegment>();
            if (cue.SectionIndex == sectionIndex && cue.StanzaIndex == stanzaIndex)
            {
                if (cue.StartSeconds < end) return Array.Empty<VocalReferenceSegment>();
                end = cue.EndSeconds;
            }
            else
            {
                segments.Add(Create(sectionIndex, stanzaIndex, start, end, first.SectionLabel));
                sectionIndex = cue.SectionIndex;
                stanzaIndex = cue.StanzaIndex;
                start = cue.StartSeconds;
                end = cue.EndSeconds;
                first = cue;
            }
            previousStart = cue.StartSeconds;
        }
        segments.Add(Create(sectionIndex, stanzaIndex, start, end, first.SectionLabel));
        return segments;
    }


    /// <summary>
    /// Maps individual CTC word intervals through a validated segment map.
    /// Extrapolation, invalid order, overlap and any non-monotonic result abstain.
    /// This output is review-only and cannot be applied to the live cue timeline.
    /// </summary>
    public static VocalPlaybackWordMappingResult MapWordsForReview(
        PlaybackReferenceMapResult? map,
        IReadOnlyList<VocalPlaybackWordCue> words)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (map is null || !map.IsComparable || !map.NeedsReview ||
            map.Anchors is null || map.Anchors.Count < 4)
            return EmptyWordMapping("reference_map_unavailable_or_untrusted");
        if (words.Count == 0)
            return EmptyWordMapping("no_vocal_words");

        var mapped = new List<VocalPlaybackMappedWord>(words.Count);
        var previousWordIndex = -1;
        double previousVocalEnd = -1;
        double previousPlaybackEnd = -1;
        foreach (var word in words)
        {
            if (word is null || word.WordIndex <= previousWordIndex ||
                string.IsNullOrWhiteSpace(word.Text) ||
                !double.IsFinite(word.StartSeconds) || !double.IsFinite(word.EndSeconds) ||
                word.StartSeconds < 0 || word.EndSeconds <= word.StartSeconds)
                return EmptyWordMapping("invalid_or_unordered_vocal_word");
            if (word.StartSeconds < previousVocalEnd)
                return EmptyWordMapping("overlapping_vocal_words");
            if (!PlaybackReferenceMapper.TryMapPlaybackSeconds(map, word.StartSeconds, out var playbackStart) ||
                !PlaybackReferenceMapper.TryMapPlaybackSeconds(map, word.EndSeconds, out var playbackEnd))
                return EmptyWordMapping("word_outside_reference_anchors");
            if (!double.IsFinite(playbackStart) || !double.IsFinite(playbackEnd) ||
                playbackEnd <= playbackStart || playbackStart < previousPlaybackEnd)
                return EmptyWordMapping("non_monotonic_or_overlapping_playback_words");

            mapped.Add(new VocalPlaybackMappedWord(
                word.WordIndex, word.Text, word.StartSeconds, word.EndSeconds,
                playbackStart, playbackEnd));
            previousWordIndex = word.WordIndex;
            previousVocalEnd = word.EndSeconds;
            previousPlaybackEnd = playbackEnd;
        }

        return new VocalPlaybackWordMappingResult(true, true, mapped.ToArray(),
            "word_times_mapped_for_human_review_only");
    }

    private static VocalPlaybackWordMappingResult EmptyWordMapping(string reason) =>
        new(false, true, Array.Empty<VocalPlaybackMappedWord>(), reason);

    private static bool ValidCue(VocalPlaybackOccurrence cue) =>
        cue is not null && cue.SectionIndex >= 0 && cue.StanzaIndex >= 0 &&
        double.IsFinite(cue.StartSeconds) && double.IsFinite(cue.EndSeconds) &&
        cue.StartSeconds >= 0 && cue.EndSeconds > cue.StartSeconds;

    private static VocalReferenceSegment Create(
        int sectionIndex, int stanzaIndex, double start, double end, string? sectionLabel)
    {
        var sectionId = "section-" + sectionIndex.ToString(System.Globalization.CultureInfo.InvariantCulture) +
            (string.IsNullOrWhiteSpace(sectionLabel) ? "" : "-" + NormalizeId(sectionLabel));
        var occurrenceId = sectionId + "-stanza-" +
            stanzaIndex.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return new VocalReferenceSegment(sectionId, occurrenceId, start, end);
    }

    private static string NormalizeId(string value)
    {
        var normalized = new string(value.Trim().ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        while (normalized.Contains("--", StringComparison.Ordinal))
            normalized = normalized.Replace("--", "-", StringComparison.Ordinal);
        return normalized.Trim('-');
    }
}


/// <summary>Serializes shadow CTC operations and rejects results from superseded sessions.</summary>
public sealed class TurboOperationSessionGuard
{
    private readonly object _sync = new();
    private long _generation;
    private bool _active;
    public bool TryBegin(out long sessionId)
    {
        lock (_sync)
        {
            if (_active) { sessionId = _generation; return false; }
            _active = true; sessionId = ++_generation; return true;
        }
    }
    public bool IsCurrent(long sessionId)
    {
        lock (_sync) return _active && sessionId == _generation;
    }
    public bool End(long sessionId)
    {
        lock (_sync)
        {
            if (!_active || sessionId != _generation) return false;
            _active = false; return true;
        }
    }
    public long Invalidate()
    {
        lock (_sync) { _active = false; return ++_generation; }
    }
}
