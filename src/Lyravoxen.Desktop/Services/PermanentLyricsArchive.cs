using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Arquivo independente de letras e sincronizações; não depende da existência do áudio.</summary>
public sealed class PermanentLyricsArchive
{
    private readonly string _file;
    private readonly object _sync = new();
    private Dictionary<string, LibraryVideo> _items = new(StringComparer.Ordinal);
    private bool _writeBlocked;

    public IReadOnlyList<LibraryVideo> AllVideos { get { lock (_sync) return _items.Values.Select(Clone).ToList(); } }

    public PermanentLyricsArchive(string file)
    {
        _file = file;
        Load();
    }

    public void Save(LibraryVideo video)
    {
        var key = GetKey(video);
        if (string.IsNullOrWhiteSpace(key) || (string.IsNullOrWhiteSpace(video.FullLyrics) && video.Cues.Count == 0 && video.ExecutionOrder.Count == 0)) return;
        lock (_sync)
        {
            if (_writeBlocked)
                throw new InvalidOperationException("Arquivo de letras precisa de recuperação; originais preservados.");
            var next = new Dictionary<string, LibraryVideo>(_items, StringComparer.Ordinal)
            {
                [key] = Clone(video)
            };
            Persist(next);
            // The in-memory archive is published only after the atomic disk write.
            _items = next;
        }
    }

    // The library stores this intent atomically with the new lyrics revision.
    // It contains only digests and never authorizes projection.
    private string DestinationDigest() => Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes(Path.GetFullPath(_file))));

    internal static string RecordDigest(LibraryVideo record)
    {
        var copy = Clone(record);
        copy.SavedAt = default; // folder duplicates may have distinct display timestamps
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(copy)));
    }

    internal LyricsArchiveWriteIntent? PreparePendingWrite(LibraryVideo video)
    {
        // Legacy offline archive keys are metadata-based, not exact audio hashes.
        // Do not replay those automatically until their identity contract is migrated.
        if (video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
            !string.Equals(video.VideoId, video.VideoId.Trim(), StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(video.LyricsRevision) ||
            (string.IsNullOrWhiteSpace(video.FullLyrics) && video.Cues.Count == 0 && video.ExecutionOrder.Count == 0))
            return null;
        lock (_sync)
        {
            var before = _items.TryGetValue(GetKey(video), out var existing) ? RecordDigest(existing) : "";
            return new LyricsArchiveWriteIntent(DestinationDigest(), before, RecordDigest(video));
        }
    }

    internal bool TryCompletePendingWrite(LibraryVideo video, LyricsArchiveWriteIntent intent)
    {
        if (video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
            !string.Equals(video.VideoId, video.VideoId.Trim(), StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(video.LyricsRevision) ||
            !string.Equals(intent.Destination, DestinationDigest(), StringComparison.Ordinal) ||
            !string.Equals(intent.TargetDigest, RecordDigest(video), StringComparison.Ordinal))
            return false;
        lock (_sync)
        {
            if (_writeBlocked) throw new InvalidOperationException("Arquivo de letras precisa de recuperação; originais preservados.");
            // Re-read the destination rather than overwriting a newer external revision.
            var disk = File.Exists(_file) ? ReadExactArchive(_file) : new Dictionary<string, LibraryVideo>(StringComparer.Ordinal);
            var key = GetKey(video);
            var current = disk.TryGetValue(key, out var existing) ? RecordDigest(existing) : "";
            if (string.Equals(current, intent.TargetDigest, StringComparison.Ordinal))
            {
                _items = disk;
                return true; // idempotent after a crash following archive write
            }
            if (!string.Equals(current, intent.ExpectedDigest, StringComparison.Ordinal)) return false;
            disk[key] = Clone(video);
            Persist(disk);
            _items = disk;
            return true;
        }
    }

    // Compare-and-swap for a separately reviewed revision. A stale copy cannot
    // overwrite a newer saved record. This API is not an approval or live-player gate.
    internal bool TryReplaceUnchanged(LibraryVideo expected, LibraryVideo replacement)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(replacement);
        var key = GetKey(expected);
        if (string.IsNullOrWhiteSpace(key) || !string.Equals(key, GetKey(replacement), StringComparison.Ordinal) ||
            !string.Equals(expected.VideoId, replacement.VideoId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(replacement.LyricsRevision) ||
            string.Equals(expected.LyricsRevision, replacement.LyricsRevision, StringComparison.Ordinal))
            return false;
        lock (_sync)
        {
            if (_writeBlocked) throw new InvalidOperationException("Arquivo de letras precisa de recuperação; originais preservados.");
            if (!_items.TryGetValue(key, out var current) ||
                !JsonSerializer.SerializeToUtf8Bytes(Clone(current)).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(Clone(expected))))
                return false;
            var next = new Dictionary<string, LibraryVideo>(_items, StringComparer.Ordinal) { [key] = Clone(replacement) };
            Persist(next);
            _items = next;
            return true;
        }
    }

    public LibraryVideo? Find(string videoId, string url)
    {
        var key = !string.IsNullOrWhiteSpace(videoId) ? "youtube:" + videoId :
            (!string.IsNullOrWhiteSpace(url) ? "url:" + url.Trim() : "");
        if (key.Length == 0) return null;
        lock (_sync)
        {
            if (!_items.TryGetValue(key, out var item)) return null;
            if (!string.IsNullOrWhiteSpace(videoId) &&
                !string.Equals(item.VideoId, videoId, StringComparison.Ordinal)) return null;
            return Clone(item);
        }
    }

    /// <summary>Retorna uma ficha temporizada única quando título e canal identificam a faixa sem ambiguidade.</summary>
    public LibraryVideo? FindEquivalentSavedVideo(string videoTitle, string videoChannel)
    {
        List<LibraryVideo> timed;
        lock (_sync)
            timed = _items.Values.Where(item => item.Cues.Count > 0).Select(Clone).ToList();
        return LyricsPreviewService.FindEquivalentSavedVideo(videoTitle, videoChannel, timed);
    }

    private static string GetKey(LibraryVideo video)
    {
        if (!string.IsNullOrWhiteSpace(video.VideoId)) return "youtube:" + video.VideoId.Trim();
        if (!string.IsNullOrWhiteSpace(video.Url)) return "url:" + video.Url.Trim();
        var identity = (video.Artist + "|" + video.TrackName + "|" + video.Title).Trim('|', ' ');
        return identity.Length == 0 ? "" : "metadata:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity.ToUpperInvariant())));
    }

    private static Dictionary<string, LibraryVideo> ReadExactArchive(string path)
    {
        var raw = JsonSerializer.Deserialize<Dictionary<string, LibraryVideo>>(File.ReadAllText(path))
            ?? throw new InvalidDataException("Arquivo de letras sem conteúdo válido.");
        var exact = new Dictionary<string, LibraryVideo>(StringComparer.Ordinal);
        foreach (var pair in raw)
        {
            // A legacy case-insensitive dictionary could keep the first key
            // while replacing its value. Recover only the value's actual identity.
            if (pair.Value is null) throw new InvalidDataException("Ficha de letra inválida.");
            var canonical = GetKey(pair.Value);
            if (string.IsNullOrWhiteSpace(canonical) || !exact.TryAdd(canonical, pair.Value))
                throw new InvalidDataException("Identidade duplicada ou ambígua no arquivo de letras.");
        }
        return exact;
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_file)) return;
            _items = ReadExactArchive(_file);
        }
        catch (Exception ex)
        {
            _writeBlocked = true;
            AppLog.Error("Arquivo de letras não pode ser alterado até recuperação; originais preservados.", ex);
            var backup = _file + ".bak";
            try { if (File.Exists(backup)) _items = ReadExactArchive(backup); }
            catch { _items = new(StringComparer.Ordinal); }
        }
    }

    private void Persist(Dictionary<string, LibraryVideo> next)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_file))!);
        var temp = _file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var backup = _file + ".bak";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(next, new JsonSerializerOptions { WriteIndented = true }));
            if (File.Exists(_file)) File.Copy(_file, backup, true);
            File.Move(temp, _file, true);
        }
        finally { try { if (File.Exists(temp)) File.Delete(temp); } catch { } }
    }

    private static LibraryVideo Clone(LibraryVideo v) => new()
    {
        VideoId = v.VideoId, Title = v.Title, TrackName = v.TrackName, Artist = v.Artist,
        Composer = v.Composer, CopyrightNotice = v.CopyrightNotice, CcliSongNumber = v.CcliSongNumber, Url = v.Url, IsOffline = false, LocalPath = null, Format = null,
        FullLyrics = v.FullLyrics, SavedAt = v.SavedAt,
        Cues = v.Cues.Select(c => new LyricCue
        {
            Seconds = c.Seconds, Text = c.Text, SectionId = c.SectionId,
            OccurrenceIndex = c.OccurrenceIndex, SourceLineIndex = c.SourceLineIndex,
            Confidence = c.Confidence, NeedsReview = c.NeedsReview, IsManual = c.IsManual
        }).ToList(),
        Sections = v.Sections.Select(section => new LyricsSectionBlock
        {
            SectionId = section.SectionId, Label = section.Label, Kind = section.Kind,
            SourceIndex = section.SourceIndex, Lines = new List<string>(section.Lines),
            RepeatCount = section.RepeatCount, OccurrenceCount = section.OccurrenceCount,
            ExplicitlyLabeled = section.ExplicitlyLabeled, NeedsReview = section.NeedsReview
        }).ToList(),
        ExecutionOrder = v.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
        {
            SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
            OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
            LineOrder = new List<int>(item.LineOrder)
        }).ToList(),
        TimelineAdjustments = (v.TimelineAdjustments ?? new List<LyricsTimelineAdjustment>()).Select(item => new LyricsTimelineAdjustment
        {
            SectionId = item.SectionId, OccurrenceIndex = item.OccurrenceIndex,
            SourceLineIndex = item.SourceLineIndex, AnchorOrderIndex = item.AnchorOrderIndex,
            DeltaSeconds = item.DeltaSeconds
        }).ToList(),
        LyricsRevision = v.LyricsRevision,
        LyricsModifiedAtUtc = v.LyricsModifiedAtUtc,
        LyricsModifiedByDevice = v.LyricsModifiedByDevice
    };
}