using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal sealed record PreparationCacheEntry
{
    public int SchemaVersion { get; init; }
    public required string CacheKey { get; init; }
    public required string VideoId { get; init; }
    public string SourceVideoId { get; init; } = "";
    public required AiPreparationMode Mode { get; init; }
    public required string Source { get; init; }
    public required string EngineVersion { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime ExpiresAtUtc { get; init; }
    public required LyricsAvailability Availability { get; init; }
    public string VideoTitle { get; init; } = "";
    public string VideoChannel { get; init; } = "";
    public string GuessTrack { get; init; } = "";
    public string GuessArtist { get; init; } = "";
    public string FoundTrack { get; init; } = "";
    public string FoundArtist { get; init; } = "";
    public int CueCount { get; init; }
    public int CatalogResults { get; init; }
    public DateTime PreviewCreatedAt { get; init; }
    public string PlainText { get; init; } = "";
    public string Preview { get; init; } = "";
    public List<LyricCue> Cues { get; init; } = new();
    public bool ArtistMatches { get; init; }
    public double MatchScore { get; init; }
    public double MatchMargin { get; init; }
    public int CandidateCount { get; init; }
}

internal sealed class PreparationResultCache
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _directory;
    private readonly string _engineVersion;
    private readonly TimeSpan _ttl;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public PreparationResultCache(string directory, string engineVersion, TimeSpan? ttl = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineVersion);
        _directory = directory;
        _engineVersion = engineVersion;
        _ttl = ttl ?? TimeSpan.FromDays(30);
    }

    public static string BuildKey(string videoId, AiPreparationMode mode, string engineVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(videoId);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineVersion);
        var raw = string.Join("|", videoId.Trim(), (int)mode, engineVersion.Trim());
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
    }

    public async Task<LyricsPreview?> TryGetAsync(
        string videoId, AiPreparationMode mode, CancellationToken cancellationToken = default)
    {
        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId)) return null;
        var key = BuildKey(videoId, mode, _engineVersion);
        var path = Path.Combine(_directory, key + ".prep.json");
        if (!File.Exists(path)) return null;

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                16 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var entry = await JsonSerializer.DeserializeAsync<PreparationCacheEntry>(
                stream, JsonOptions, cancellationToken).ConfigureAwait(false);
            if (entry is null || entry.SchemaVersion != 3 ||
                !string.Equals(entry.CacheKey, key, StringComparison.Ordinal) ||
                !string.Equals(entry.VideoId, videoId.Trim(), StringComparison.Ordinal) ||
                entry.Mode != mode ||
                !string.Equals(entry.EngineVersion, _engineVersion, StringComparison.Ordinal) ||
                entry.ExpiresAtUtc <= DateTime.UtcNow ||
                RecordingLyricsHoldStore.Shared.WasHeld(entry.SourceVideoId))
                return null;

            return new LyricsPreview
            {
                Availability = entry.Availability,
                SourceVideoId = entry.SourceVideoId ?? "",
                VideoTitle = entry.VideoTitle,
                VideoChannel = entry.VideoChannel,
                GuessTrack = entry.GuessTrack,
                GuessArtist = entry.GuessArtist,
                FoundTrack = entry.FoundTrack,
                FoundArtist = entry.FoundArtist,
                CueCount = entry.CueCount,
                CatalogResults = entry.CatalogResults,
                CreatedAt = entry.PreviewCreatedAt,
                PlainText = entry.PlainText,
                Preview = entry.Preview,
                Cues = (entry.Cues ?? new List<LyricCue>()).ToList(),
                ArtistMatches = entry.ArtistMatches,
                MatchScore = entry.MatchScore,
                MatchMargin = entry.MatchMargin,
                CandidateCount = entry.CandidateCount
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
        finally { _gate.Release(); }
    }

    public async Task SaveAsync(
        string videoId, AiPreparationMode mode, LyricsPreview result, string source,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId) ||
            RecordingLyricsHoldStore.Shared.WasHeld(result.SourceVideoId)) return;
        Directory.CreateDirectory(_directory);
        var key = BuildKey(videoId, mode, _engineVersion);
        var path = Path.Combine(_directory, key + ".prep.json");
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var now = DateTime.UtcNow;
        var entry = new PreparationCacheEntry
        {
            SchemaVersion = 3,
            CacheKey = key, VideoId = videoId.Trim(), Mode = mode,
            Source = source.Trim(), EngineVersion = _engineVersion,
            CreatedAtUtc = now, ExpiresAtUtc = now.Add(_ttl),
            Availability = result.Availability,
            SourceVideoId = result.SourceVideoId ?? "",
            VideoTitle = result.VideoTitle ?? "", VideoChannel = result.VideoChannel ?? "",
            GuessTrack = result.GuessTrack ?? "", GuessArtist = result.GuessArtist ?? "",
            FoundTrack = result.FoundTrack ?? "", FoundArtist = result.FoundArtist ?? "",
            CueCount = result.CueCount, CatalogResults = result.CatalogResults,
            PreviewCreatedAt = result.CreatedAt, PlainText = result.PlainText ?? "",
            Preview = result.Preview ?? "",
            Cues = (result.Cues ?? new List<LyricCue>())
                .Select(LyricsPreviewService.CopyCue).ToList(),
            ArtistMatches = result.ArtistMatches,
            MatchScore = result.MatchScore,
            MatchMargin = result.MatchMargin,
            CandidateCount = result.CandidateCount
        };

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 16 * 1024, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, entry, JsonOptions, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
            _gate.Release();
        }
    }
}