using System.IO;
using Lyravoxen.Services;

namespace Lyravoxen.Models;

public sealed record OfflineLibraryMatch(LibraryVideo Video, bool MatchedByVideoId);

public static class OfflineLibraryMatcher
{
    public static OfflineLibraryMatch? FindMatchingBackup(
        IEnumerable<LibraryVideo>? libraryItems,
        LibraryVideo? source,
        DateTime now)
    {
        if (source is null) return null;
        var available = (libraryItems ?? Enumerable.Empty<LibraryVideo>())
            .Where(item => item is not null && item.IsOffline &&
                !string.IsNullOrWhiteSpace(item.LocalPath) &&
                File.Exists(item.LocalPath) &&
                (!item.OfflineExpiresAt.HasValue || item.OfflineExpiresAt.Value > now))
            .ToList();

        var sourceId = NormalizeVideoId(source.VideoId);
        // A local recording must never inherit a different local file's clock
        // merely because the title and performer describe the same composition.
        if (source.IsOffline)
        {
            var sameFile = available.Where(item => SameLocalFile(source, item) &&
                !HasConflictingVideoIds(source, item)).OrderByDescending(item => item.SavedAt).FirstOrDefault();
            return sameFile is null ? null : new OfflineLibraryMatch(sameFile,
                MatchedByVideoId: sourceId.Length > 0 && NormalizeVideoId(sameFile.VideoId) == sourceId);
        }
        if (sourceId.Length > 0)
        {
            var exactId = available
                .Where(item => NormalizeVideoId(item.VideoId) == sourceId)
                .OrderByDescending(item => item.SavedAt)
                .FirstOrDefault();
            if (exactId is not null)
                return new OfflineLibraryMatch(exactId, MatchedByVideoId: true);
            // A title/artist match cannot override a different explicit recording ID.
            available = available.Where(item => NormalizeVideoId(item.VideoId).Length == 0).ToList();
        }

        var sourceIdentity = GetIdentity(source);
        if (sourceIdentity.Track.Length == 0) return null;

        var sameTitle = available
            .Where(item => GetIdentity(item).Track == sourceIdentity.Track)
            .ToList();
        if (sameTitle.Count == 0) return null;

        if (sourceIdentity.Artist.Length > 0)
        {
            var exactArtist = sameTitle
                .Where(item => GetIdentity(item).Artist == sourceIdentity.Artist)
                .OrderByDescending(item => item.SavedAt)
                .ToList();
            if (exactArtist.Count == 1)
                return new OfflineLibraryMatch(exactArtist[0], MatchedByVideoId: false);
            if (exactArtist.Count > 1) return null;

            // Arquivo importado pelo nome, sem intérprete reconhecido, só é aceito quando único.
            var noArtist = sameTitle.Where(item => GetIdentity(item).Artist.Length == 0).ToList();
            return sameTitle.Count == 1 && noArtist.Count == 1
                ? new OfflineLibraryMatch(noArtist[0], MatchedByVideoId: false)
                : null;
        }

        return sameTitle.Count == 1
            ? new OfflineLibraryMatch(sameTitle[0], MatchedByVideoId: false)
            : null;
    }

    public static bool AreSameRecording(LibraryVideo? left, LibraryVideo? right)
    {
        if (left is null || right is null) return false;
        if (left.IsOffline && right.IsOffline)
            return SameLocalFile(left, right) && !HasConflictingVideoIds(left, right);
        var leftId = NormalizeVideoId(left.VideoId);
        var rightId = NormalizeVideoId(right.VideoId);
        if (leftId.Length > 0 && rightId.Length > 0)
            return string.Equals(leftId, rightId, StringComparison.Ordinal);

        var leftIdentity = GetIdentity(left);
        var rightIdentity = GetIdentity(right);
        if (leftIdentity.Track.Length == 0 || leftIdentity.Track != rightIdentity.Track) return false;
        return leftIdentity.Artist.Length == 0 || rightIdentity.Artist.Length == 0 ||
            leftIdentity.Artist == rightIdentity.Artist;
    }

    private static (string Track, string Artist) GetIdentity(LibraryVideo video)
    {
        var rawTrack = !string.IsNullOrWhiteSpace(video.TrackName) ? video.TrackName : video.Title;
        var parsed = TrackTitleParser.Parse(rawTrack, video.Artist);
        var track = string.IsNullOrWhiteSpace(parsed.Track)
            ? LyricsPreviewService.CleanTitle(rawTrack)
            : parsed.Track;
        var artist = !string.IsNullOrWhiteSpace(video.Artist) ? video.Artist : parsed.Artist;
        return (LyricsPreviewService.Normalize(track), LyricsPreviewService.Normalize(artist));
    }

    private static bool SameLocalFile(LibraryVideo left, LibraryVideo right)
    {
        if (string.IsNullOrWhiteSpace(left.LocalPath) || string.IsNullOrWhiteSpace(right.LocalPath)) return false;
        try
        {
            return string.Equals(Path.GetFullPath(left.LocalPath), Path.GetFullPath(right.LocalPath),
                StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or IOException)
        {
            return false;
        }
    }

    private static string NormalizeVideoId(string? value) => (value ?? "").Trim();

    private static bool HasConflictingVideoIds(LibraryVideo left, LibraryVideo right)
    {
        var leftId = NormalizeVideoId(left.VideoId);
        var rightId = NormalizeVideoId(right.VideoId);
        return leftId.Length > 0 && rightId.Length > 0 &&
            !string.Equals(leftId, rightId, StringComparison.Ordinal);
    }

    // Keep the persisted library snapshot transactional, even when the current
    // player references the very same LibraryVideo object as a library entry.
    public static bool TryPersistPlaybackPosition(IEnumerable<LibraryVideo> libraryItems,
        LibraryVideo source, double seconds, DateTime now, Func<bool> saveLibrary)
    {
        if (!double.IsFinite(seconds) || seconds < 0) return false;
        var items = libraryItems.ToList();
        var targets = items.Where(item => !HasConflictingVideoIds(item, source) && (ReferenceEquals(item, source) ||
            (source.IsOffline && item.IsOffline && SameLocalFile(item, source)) ||
            (!source.IsOffline && !string.IsNullOrWhiteSpace(source.VideoId) &&
             string.Equals(item.VideoId, source.VideoId, StringComparison.Ordinal)))).ToList();
        var backup = FindMatchingBackup(items, source, now);
        if (backup is not null) targets.Add(backup.Video);
        var previous = targets.Distinct()
            .Where(item => !double.IsFinite(item.LastPlaybackPositionSeconds) ||
                Math.Abs(item.LastPlaybackPositionSeconds - seconds) > 0.1 ||
                (seconds == 0 && item.LastPlaybackPositionSeconds != 0))
            .ToDictionary(item => item, item => item.LastPlaybackPositionSeconds);
        if (previous.Count > 0)
        {
            var saved = false;
            try
            {
                foreach (var item in previous.Keys) item.LastPlaybackPositionSeconds = seconds;
                saved = saveLibrary();
            }
            finally
            {
                if (!saved)
                    foreach (var entry in previous) entry.Key.LastPlaybackPositionSeconds = entry.Value;
            }
            if (!saved) return false;
        }
        // A detached player snapshot can follow the clock without mutating a
        // shared library entry after the disk transaction (or its no-op).
        if (!items.Any(item => ReferenceEquals(item, source)))
            source.LastPlaybackPositionSeconds = seconds;
        return true;
    }

    public static double ResolveResumePosition(double? requestedSeconds, double savedSeconds)
    {
        var value = requestedSeconds ?? savedSeconds;
        return double.IsFinite(value) && value > 0 ? value : 0;
    }


}
