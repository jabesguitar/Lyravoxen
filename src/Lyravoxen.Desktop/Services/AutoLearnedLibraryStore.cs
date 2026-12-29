using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed class AutoLearnedEntry
{
    public string VideoId { get; set; } = "";
    public string TrackName { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Source { get; set; } = "";
    public string FullLyrics { get; set; } = "";
    public double DurationSeconds { get; set; }
    public List<LyricCue> Cues { get; set; } = new();
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Safe sidecar persistence (%LOCALAPPDATA%\Lyravoxen\library-auto-learned.json)
/// keyed strictly by exact case-sensitive VideoId. Never touches library.json or library.json.bak.
/// </summary>
public sealed class AutoLearnedLibraryStore
{
    public static readonly AutoLearnedLibraryStore Shared = new(DefaultPath);

    public static string DefaultPath => Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "library-auto-learned.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _path;
    private readonly object _gate = new();
    private Dictionary<string, AutoLearnedEntry>? _cache;

    public AutoLearnedLibraryStore(string path)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
    }

    public string FilePath => _path;

    public AutoLearnedEntry? TryGet(string? videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;
        lock (_gate)
        {
            var map = LoadLocked();
            if (!map.TryGetValue(videoId, out var entry)) return null;
            return Clone(entry);
        }
    }

    public bool Save(AutoLearnedEntry entry, bool allowDowngrade = false)
    {
        if (entry is null || string.IsNullOrWhiteSpace(entry.VideoId)) return false;
        var cleanCues = (entry.Cues ?? new List<LyricCue>())
            .Where(c => c is not null && !string.IsNullOrWhiteSpace(c.Text) && double.IsFinite(c.Seconds) && c.Seconds >= 0)
            .OrderBy(c => c.Seconds)
            .Select(c => new LyricCue
            {
                Seconds = Math.Round(c.Seconds, 3),
                Text = c.Text.Trim(),
                NeedsReview = false,
                IsManual = c.IsManual
            })
            .ToList();
        var cleanLyrics = (entry.FullLyrics ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        if (cleanCues.Count == 0 && string.IsNullOrWhiteSpace(cleanLyrics)) return false;

        lock (_gate)
        {
            var map = LoadLocked();
            if (!allowDowngrade && map.TryGetValue(entry.VideoId, out var existing))
            {
                if (existing.Cues.Count > cleanCues.Count && cleanCues.Count == 0)
                    cleanCues = existing.Cues.Select(CloneCue).ToList();
                if (string.IsNullOrWhiteSpace(cleanLyrics) && !string.IsNullOrWhiteSpace(existing.FullLyrics))
                    cleanLyrics = existing.FullLyrics;
            }

            map[entry.VideoId] = new AutoLearnedEntry
            {
                VideoId = entry.VideoId,
                TrackName = entry.TrackName ?? "",
                Artist = entry.Artist ?? "",
                Source = entry.Source ?? "",
                FullLyrics = cleanLyrics,
                DurationSeconds = double.IsFinite(entry.DurationSeconds) && entry.DurationSeconds > 0 ? entry.DurationSeconds : 0,
                Cues = cleanCues,
                UpdatedUtc = DateTime.UtcNow
            };

            PersistLocked(map);
            return true;
        }
    }

    public int Count
    {
        get
        {
            lock (_gate) return LoadLocked().Count;
        }
    }

    private Dictionary<string, AutoLearnedEntry> LoadLocked()
    {
        if (_cache is not null) return _cache;
        var map = new Dictionary<string, AutoLearnedEntry>(StringComparer.Ordinal);
        try
        {
            if (File.Exists(_path))
            {
                var json = File.ReadAllText(_path);
                if (!string.IsNullOrWhiteSpace(json) && json[0] != '\0')
                {
                    var items = JsonSerializer.Deserialize<List<AutoLearnedEntry>>(json, JsonOptions);
                    if (items is not null)
                    {
                        foreach (var item in items)
                        {
                            if (item is null || string.IsNullOrWhiteSpace(item.VideoId)) continue;
                            map[item.VideoId] = Clone(item);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao ler cofre lateral library-auto-learned.json.", ex);
        }
        _cache = map;
        return _cache;
    }

    private void PersistLocked(Dictionary<string, AutoLearnedEntry> map)
    {
        var dir = Path.GetDirectoryName(_path);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
        var temp = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var payload = map.Values.OrderBy(x => x.VideoId, StringComparer.Ordinal).ToList();
            File.WriteAllText(temp, JsonSerializer.Serialize(payload, JsonOptions));
            File.Move(temp, _path, true);
        }
        finally
        {
            if (File.Exists(temp))
            {
                try { File.Delete(temp); } catch { }
            }
        }
    }

    private static AutoLearnedEntry Clone(AutoLearnedEntry src) => new()
    {
        VideoId = src.VideoId ?? "",
        TrackName = src.TrackName ?? "",
        Artist = src.Artist ?? "",
        Source = src.Source ?? "",
        FullLyrics = src.FullLyrics ?? "",
        DurationSeconds = src.DurationSeconds,
        Cues = (src.Cues ?? new List<LyricCue>()).Select(CloneCue).ToList(),
        UpdatedUtc = src.UpdatedUtc
    };

    private static LyricCue CloneCue(LyricCue c) => new()
    {
        Seconds = c.Seconds,
        Text = c.Text ?? "",
        NeedsReview = c.NeedsReview,
        IsManual = c.IsManual
    };
}
