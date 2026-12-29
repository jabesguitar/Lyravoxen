namespace Lyravoxen.Services;

/// <summary>A single OCR sample retained only for a human visual review.</summary>
public sealed record VisualReviewSnapshot(double Seconds, string Text);

/// <summary>A review card with screen-sample bounds, never vocal timing.</summary>
public sealed record VisualReviewSnapshotCard(double Start, double End, string Text)
{
    public bool HasTimingAuthority => false;
    public bool MayBeProjected => false;
}

public static class VisualReviewSnapshotFallback
{
    public static IReadOnlyList<VisualReviewSnapshotCard> Build(
        IEnumerable<VisualReviewSnapshot> snapshots, int maximumCards = 6)
    {
        ArgumentNullException.ThrowIfNull(snapshots);
        if (maximumCards is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(maximumCards));

        var cards = new List<VisualReviewSnapshotCard>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var snapshot in snapshots.OrderBy(item => item.Seconds))
        {
            if (!double.IsFinite(snapshot.Seconds) || snapshot.Seconds < 0) continue;
            var text = System.Text.RegularExpressions.Regex.Replace(snapshot.Text ?? "", @"\s+", " ").Trim();
            if (text.Length is < 8 or > 1000 || text.Count(char.IsLetterOrDigit) < 8) continue;

            var key = string.Concat(text.Normalize(System.Text.NormalizationForm.FormD)
                .Where(character => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character) !=
                                    System.Globalization.UnicodeCategory.NonSpacingMark &&
                                    char.IsLetterOrDigit(character))).ToUpperInvariant();
            if (key.Length < 8 || !seen.Add(key)) continue;

            var end = snapshot.Seconds;
            var start = Math.Max(0, end - .25);
            if (end <= start) end = start + .01;
            cards.Add(new(start, end, text));
            if (cards.Count >= maximumCards) break;
        }
        return cards;
    }
}

public static class VisualOcrWordPolicy
{
    public static double MinimumConfidence(bool reviewOnly) => reviewOnly ? 45 : 70;

    public static bool Accept(double confidence, bool reviewOnly) =>
        double.IsFinite(confidence) && confidence >= MinimumConfidence(reviewOnly);
}
