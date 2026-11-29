namespace Lyravoxen.Models;

/// <summary>Moves contiguous slide cards as one section occurrence, preserving slide order.</summary>
public static class LyricsSequenceOperations
{
    public static bool MoveOccurrence<T>(IList<T> items, int selectedIndex, int direction, Func<T, string> sectionIdSelector, Func<T, int> occurrenceIndexSelector)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(sectionIdSelector);
        ArgumentNullException.ThrowIfNull(occurrenceIndexSelector);
        if (selectedIndex < 0 || selectedIndex >= items.Count || direction == 0 || items.Count < 2)
            return false;

        var selected = items[selectedIndex];
        var sectionId = sectionIdSelector(selected) ?? "";
        var occurrence = occurrenceIndexSelector(selected);
        bool SameOccurrence(T item) =>
            string.Equals(sectionIdSelector(item) ?? "", sectionId, StringComparison.Ordinal) &&
            occurrenceIndexSelector(item) == occurrence;
        bool SameKey(T left, T right) =>
            string.Equals(sectionIdSelector(left) ?? "", sectionIdSelector(right) ?? "", StringComparison.Ordinal) &&
            occurrenceIndexSelector(left) == occurrenceIndexSelector(right);

        var start = selectedIndex;
        while (start > 0 && SameOccurrence(items[start - 1])) start--;
        var end = selectedIndex;
        while (end + 1 < items.Count && SameOccurrence(items[end + 1])) end++;
        var count = end - start + 1;

        if (direction < 0)
        {
            if (start == 0) return false;
            var previousEnd = start - 1;
            var previousStart = previousEnd;
            while (previousStart > 0 && SameKey(items[previousStart - 1], items[previousEnd])) previousStart--;
            var moving = new List<T>(count);
            for (var i = start; i <= end; i++) moving.Add(items[i]);
            for (var i = end; i >= start; i--) items.RemoveAt(i);
            for (var i = 0; i < moving.Count; i++) items.Insert(previousStart + i, moving[i]);
            return true;
        }

        if (end >= items.Count - 1) return false;
        var nextStart = end + 1;
        var nextEnd = nextStart;
        while (nextEnd + 1 < items.Count && SameKey(items[nextEnd + 1], items[nextStart])) nextEnd++;
        var insertionIndex = nextEnd + 1 - count;
        var block = new List<T>(count);
        for (var i = start; i <= end; i++) block.Add(items[i]);
        for (var i = end; i >= start; i--) items.RemoveAt(i);
        for (var i = 0; i < block.Count; i++) items.Insert(insertionIndex + i, block[i]);
        return true;
    }
}
