using Lyravoxen.Models;

namespace Lyravoxen.Models;

public sealed record LyricsCardDefinition(
    string SectionId,
    string SectionLabel,
    string Text,
    int SourceLineIndex,
    int SourceLineCount,
    int SourceBlockIndex,
    int OccurrenceIndex,
    bool IsRepeat,
    bool NeedsReview);

/// <summary>
/// Converts the source-section analysis and an optional saved execution order into
/// concrete projection cards. Missing or stale saved-order entries are repaired
/// by appending source sections, so valid lyrics are never silently hidden.
/// </summary>
public static class LyricsCardSequenceBuilder
{
    public static IReadOnlyList<LyricsCardDefinition> Build(
        LyricsStructureAnalysis? analysis,
        IEnumerable<LyricsExecutionOccurrence>? preferredOrder = null,
        int? savedExecutionOrderCount = null,
        int linesPerSlide = 3)
    {
        if (analysis?.Sections is not { Count: > 0 })
            return Array.Empty<LyricsCardDefinition>();

        var sections = analysis.Sections
            .Where(section => !string.IsNullOrWhiteSpace(section.SectionId) && section.Lines.Count > 0)
            .GroupBy(section => section.SectionId, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToDictionary(section => section.SectionId, StringComparer.Ordinal);
        if (sections.Count == 0)
            return Array.Empty<LyricsCardDefinition>();

        var saved = (preferredOrder ?? Enumerable.Empty<LyricsExecutionOccurrence>())
            .Where(item => !string.IsNullOrWhiteSpace(item.SectionId) && sections.ContainsKey(item.SectionId))
            .ToList();
        var useSavedOrder = saved.Count > 0 &&
            (!savedExecutionOrderCount.HasValue || saved.Count == savedExecutionOrderCount.Value);
        var execution = (useSavedOrder ? saved : analysis.ExecutionOrder.ToList()).ToList();

        // A section missing from a stale/partial saved order must remain selectable.
        var represented = execution.Select(item => item.SectionId).ToHashSet(StringComparer.Ordinal);
        foreach (var section in sections.Values.OrderBy(item => item.SourceIndex))
        {
            if (represented.Contains(section.SectionId))
                continue;

            execution.Add(new LyricsExecutionOccurrence
            {
                SectionId = section.SectionId,
                Label = section.Label,
                Kind = section.Kind,
                OccurrenceIndex = 1,
                SourceIndex = section.SourceIndex,
                LineOrder = new List<int>()
            });
            represented.Add(section.SectionId);
        }

        // Older/imported structures may contain source sections but no execution list.
        if (execution.Count == 0)
        {
            execution.AddRange(sections.Values.OrderBy(item => item.SourceIndex).Select(section =>
                new LyricsExecutionOccurrence
                {
                    SectionId = section.SectionId,
                    Label = section.Label,
                    Kind = section.Kind,
                    OccurrenceIndex = 1,
                    SourceIndex = section.SourceIndex,
                    LineOrder = new List<int>()
                }));
        }

        var perSlide = Math.Clamp(linesPerSlide, 1, 10);
        var cards = new List<LyricsCardDefinition>();

        foreach (var occurrence in execution)
        {
            if (!sections.TryGetValue(occurrence.SectionId, out var section))
                continue;

            var starts = occurrence.LineOrder
                .Where(index => index >= 0 && index < section.Lines.Count)
                .Distinct()
                .ToList();
            if (starts.Count == 0)
            {
                starts = Enumerable.Range(0, (section.Lines.Count + perSlide - 1) / perSlide)
                    .Select(page => page * perSlide)
                    .ToList();
            }

            var occurrenceIndex = Math.Max(1, occurrence.OccurrenceIndex);
            var label = string.IsNullOrWhiteSpace(occurrence.Label) ? section.Label : occurrence.Label;
            foreach (var lineStart in starts)
            {
                var slideLines = section.Lines.Skip(lineStart).Take(perSlide).ToList();
                if (slideLines.Count == 0)
                    continue;

                cards.Add(new LyricsCardDefinition(
                    section.SectionId,
                    $"{label} · ocorrência {occurrenceIndex}",
                    string.Join(Environment.NewLine, slideLines),
                    lineStart,
                    slideLines.Count,
                    section.SourceIndex,
                    occurrenceIndex,
                    occurrenceIndex > 1,
                    section.NeedsReview));
            }
        }

        return cards;
    }
}
