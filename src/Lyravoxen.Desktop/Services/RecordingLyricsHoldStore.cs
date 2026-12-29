using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Local, recording-scoped operator decision. A hold never deletes or edits a
/// library record, a profile, an audio file, or another recording's lyrics.
/// The first rejected record is retained locally for recovery, even after release.
/// </summary>
internal sealed class RecordingLyricsHoldStore
{
    internal sealed record Entry(bool Held, DateTimeOffset ChangedUtc, string OriginalSnapshot, string? ApprovedFingerprint = null);
    private readonly string _path;
    private readonly object _gate = new();
    private Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private bool _readFailed;
    internal static RecordingLyricsHoldStore Shared { get; } = new(Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "recording-lyrics-holds.json"));
    internal const string ReviewMessage =
        "Letra desta gravação suspensa para conferência. A música pode tocar; projeção de letra bloqueada.";

    internal RecordingLyricsHoldStore(string path)
    {
        _path = Path.GetFullPath(path);
        try
        {
            if (File.Exists(_path))
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, Entry>>(File.ReadAllText(_path));
                if (loaded is null || loaded.Any(pair => string.IsNullOrWhiteSpace(pair.Key) || pair.Value is null))
                    throw new InvalidDataException("Registro de suspensão inválido.");
                _entries = new(loaded, StringComparer.Ordinal);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            _readFailed = true;
            AppLog.Error("Não foi possível ler as suspensões de letras; aplicação automática bloqueada até recuperação.", ex);
        }
    }

    internal bool IsHeld(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        lock (_gate) return _readFailed || (_entries.TryGetValue(id, out var entry) && entry.Held);
    }

    // Release is for the reviewed content, not every old copy with the same ID.
    // Include text and ordered timing metadata; do not bind mutable path/title/date.
    internal static string Fingerprint(LibraryVideo video) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            Track = video.TrackName ?? "",
            Artist = video.Artist ?? "",
            Lyrics = video.FullLyrics ?? "",
            Cues = (video.Cues ?? new List<LyricCue>()).Select(cue => new
            {
                Seconds = cue.Seconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
                cue.Text, cue.NeedsReview, cue.IsManual,
                Confidence = cue.Confidence?.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
                cue.SectionId, cue.OccurrenceIndex, cue.SourceLineIndex
            }).ToArray()
        })));

    // A specific rejected association was demonstrated by the operator's
    // 07/12/2026 capture: the title is correct but the saved performer/lyrics
    // are from a different composition. This is NOT a video blacklist.
    // A corrected record or a different recording does not match this rule.
    internal static bool MatchesKnownRejectedComposition(LibraryVideo? video, string? identity = null) =>
        video is not null &&
        (Field438.Conflict(video.FullLyrics,video.Cues.Select(c=>c.Text)) ||
        Field438.Rejected(identity ?? video.VideoId,video.FullLyrics) ||
        string.Equals(identity ?? video.VideoId, "M0phH2a8iFw", StringComparison.Ordinal) &&
        LyricsPreviewService.Normalize(video.TrackName) == "chuva de verao" &&
        LyricsPreviewService.Normalize(video.Artist) == "abdias guilherme" &&
        (video.Cues.Count > 0 || !string.IsNullOrWhiteSpace(video.FullLyrics)));

    internal bool IsRecordBlocked(LibraryVideo? video, string? identity = null)
    {
        if (video is null) return false;
        if (MatchesKnownRejectedComposition(video, identity)) return true;
        var key = identity ?? video.VideoId;
        if (string.IsNullOrWhiteSpace(key)) return false;
        lock (_gate)
        {
            if (_readFailed) return true;
            if (!_entries.TryGetValue(key, out var entry)) return false;
            return entry.Held || string.IsNullOrWhiteSpace(entry.ApprovedFingerprint) ||
                !string.Equals(entry.ApprovedFingerprint, Fingerprint(video), StringComparison.Ordinal);
        }
    }

    // A projection hold must not prevent read-only replacement research.
    // Corrupt stores still fail closed; never use this permission to release a hold.
    internal string? ReplacementSearchKey(string id,LibraryVideo? video)
    {
        if(string.IsNullOrWhiteSpace(id)||video is not null&&(video.VideoId!=id||video.IsOffline))return null;
        lock(_gate){
            if(_readFailed)return null;
            if(_entries.TryGetValue(id,out var entry)&&entry.Held)
                return "held:"+entry.ChangedUtc.ToString("O")+":"+(video is null?"":Fingerprint(video));
            return MatchesKnownRejectedComposition(video,id)?"rejected:"+Fingerprint(video!):null;
        }
    }
    internal string ReplacementRejectedText(string id,LibraryVideo? video)
    {
        lock(_gate){
            if(_readFailed)return "";
            if(_entries.TryGetValue(id,out var e)&&!string.IsNullOrWhiteSpace(e.OriginalSnapshot)){
                try{
                    var original=JsonSerializer.Deserialize<LibraryVideo>(e.OriginalSnapshot);
                    if(original is not null&&original.VideoId==id)return original.FullLyrics??"";
                }catch(JsonException){}
            }
            return video?.VideoId==id?video.FullLyrics??"":"";
        }
    }

    // Bind a review to the operator's exact release generation. The token
    // changes on every hold/release; corrupted store and active hold fail closed.
    internal string? ReviewEpoch(string? id)
    {
        if(string.IsNullOrWhiteSpace(id))return null;
        lock(_gate)
        {
            if(_readFailed)return null;
            if(!_entries.TryGetValue(id,out var e))return "never-held";
            if(e.Held||string.IsNullOrWhiteSpace(e.ApprovedFingerprint))return null;
            return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { Id=id,e.ChangedUtc,e.ApprovedFingerprint })));
        }
    }

    // Never replay older cache results for a recording that has been held, even
    // after release. Keep the original audit entry rather than deleting the key.
    internal bool WasHeld(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        lock (_gate) return _readFailed || _entries.ContainsKey(id);
    }

    internal bool SetHeld(string id, bool held, LibraryVideo? original = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        lock (_gate)
        {
            if (_readFailed) throw new InvalidOperationException("Arquivo de suspensão precisa ser recuperado; não será sobrescrito.");
            if (!held && (!_entries.ContainsKey(id) || original is null || MatchesKnownRejectedComposition(original, id))) return false;
            var previous = _entries.TryGetValue(id, out var existing) ? existing : null;
            var snapshot = previous?.OriginalSnapshot ?? (original is null ? "" : JsonSerializer.Serialize(original));
            var next = new Dictionary<string, Entry>(_entries, StringComparer.Ordinal)
            {
                [id] = new(held, DateTimeOffset.UtcNow, snapshot,
                    held ? null : Fingerprint(original!))
            };
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            var temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonSerializer.Serialize(next));
                File.Move(temporary, _path, overwrite: true);
                _entries = next;
                return true;
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
