using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal sealed record PreparationCacheEntry
{
    public int SchemaVersion { get; init; } = 1;
    public required string CacheKey { get; init; }
    public required string VideoId { get; init; }
    public required AiPreparationMode Mode { get; init; }
    public required string Source { get; init; }
    public required string EngineVersion { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime ExpiresAtUtc { get; init; }
    public required LyricsAvailability Availability { get; init; }
    public string TrackName { get; init; } = "";
    public string Artist { get; init; } = "";
    public string PlainText { get; init; } = "";
    public string Preview { get; init; } = "";
    public List<LyricCue> Cues { get; init; } = new();
    public bool ArtistMatches { get; init; }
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
            if (entry is null || entry.SchemaVersion != 1 ||
                !string.Equals(entry.CacheKey, key, StringComparison.Ordinal) ||
                !string.Equals(entry.VideoId, videoId.Trim(), StringComparison.OrdinalIgnoreCase) ||
                entry.Mode != mode ||
                !string.Equals(entry.EngineVersion, _engineVersion, StringComparison.Ordinal) ||
                entry.ExpiresAtUtc <= DateTime.UtcNow)
                return null;

            return new LyricsPreview
            {
                Availability = entry.Availability,
                TrackName = entry.TrackName,
                Artist = entry.Artist,
                PlainText = entry.PlainText,
                Preview = entry.Preview,
                Cues = entry.Cues.ToList(),
                ArtistMatches = entry.ArtistMatches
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
        Directory.CreateDirectory(_directory);
        var key = BuildKey(videoId, mode, _engineVersion);
        var path = Path.Combine(_directory, key + ".prep.json");
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var now = DateTime.UtcNow;
        var entry = new PreparationCacheEntry
        {
            CacheKey = key, VideoId = videoId.Trim(), Mode = mode,
            Source = source.Trim(), EngineVersion = _engineVersion,
            CreatedAtUtc = now, ExpiresAtUtc = now.Add(_ttl),
            Availability = result.Availability, TrackName = result.TrackName ?? "",
            Artist = result.Artist ?? "", PlainText = result.PlainText ?? "",
            Preview = result.Preview ?? "",
            Cues = (result.Cues ?? new List<LyricCue>())
                .Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text }).ToList(),
            ArtistMatches = result.ArtistMatches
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