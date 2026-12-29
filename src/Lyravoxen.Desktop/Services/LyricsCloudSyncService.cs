using System.IO;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed class LyricsCloudSyncItem
{
    public string EventKey { get; set; } = "";
    public string VideoId { get; set; } = "";
    public string Url { get; set; } = "";
    public string Title { get; set; } = "";
    public string TrackName { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Composer { get; set; } = "";
    public string CopyrightNotice { get; set; } = "";
    public string CcliSongNumber { get; set; } = "";
    public string FullLyrics { get; set; } = "";
    public string Revision { get; set; } = "";
    public string ModifiedAtUtc { get; set; } = "";
    public string DeviceId { get; set; } = "";
    public List<LyricCue> Cues { get; set; } = new();
    public List<LyricsSectionBlock> Sections { get; set; } = new();
    public List<LyricsExecutionOccurrence> ExecutionOrder { get; set; } = new();
    public List<LyricsTimelineAdjustment> TimelineAdjustments { get; set; } = new();
}

internal sealed record LyricsCloudPull(bool Ok, List<LyricsCloudSyncItem> Items, string Cursor, string Message);

/// <summary>
/// Sincronização autenticada, incremental e sem áudio. Os eventos são imutáveis no Worker:
/// duas alterações simultâneas não sobrescrevem a mesma chave; todos os clientes resolvem
/// conflitos pela mesma ordem (data UTC, aparelho e revisão).
/// </summary>
internal sealed class LyricsCloudSyncService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly string _statePath = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "lyrics-cloud-sync.json");
    private readonly PersistentState _state;

    public LyricsCloudSyncService()
    {
        _state = LoadState();
        if (string.IsNullOrWhiteSpace(_state.DeviceId))
            _state.DeviceId = Guid.NewGuid().ToString("N");
        SaveState();
    }

    public string DeviceId => _state.DeviceId;
    public string Cursor => _state.Cursor;

    public List<LyricsCloudSyncItem> GetPendingItems(IEnumerable<LibraryVideo> videos)
    {
        return videos
            .Where(video => !video.IsOffline &&
                !RecordingLyricsHoldStore.Shared.IsRecordBlocked(video) &&
                !string.IsNullOrWhiteSpace(video.VideoId) &&
                (!string.IsNullOrWhiteSpace(video.FullLyrics) || video.Cues.Count > 0) &&
                !string.IsNullOrWhiteSpace(video.LyricsRevision))
            .GroupBy(video => video.VideoId, StringComparer.Ordinal)
            .Select(group => group.OrderByDescending(video => video.LyricsModifiedAtUtc).First())
            .Where(video => !_state.PushedRevisions.TryGetValue(video.VideoId, out var pushed) ||
                !string.Equals(pushed, video.LyricsRevision, StringComparison.Ordinal))
            .Select(ToCloudItem)
            .ToList();
    }

    public async Task<(bool Ok, string Message)> PushAsync(string baseUrl, string token,
        IReadOnlyList<LyricsCloudSyncItem> items, CancellationToken cancellationToken = default)
    {
        if (items.Count == 0) return (true, "");
        foreach (var batch in items.Chunk(15))
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post,
                    baseUrl.TrimEnd('/') + "/lyrics/sync/push");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Content = new StringContent(
                    JsonSerializer.Serialize(new { deviceId = DeviceId, items = batch }, Json),
                    Encoding.UTF8, "application/json");
                using var response = await Http.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                    return (false, "O serviço de letras respondeu com HTTP " + (int)response.StatusCode + ".");
                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                if (!document.RootElement.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
                    return (false, "O serviço não confirmou o envio das letras.");
                foreach (var item in batch)
                    _state.PushedRevisions[item.VideoId] = item.Revision;
                SaveState();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                return (false, "Não foi possível enviar as letras: " + Explain(ex));
            }
        }
        return (true, "");
    }

    public async Task<LyricsCloudPull> PullAsync(string baseUrl, string token,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var url = baseUrl.TrimEnd('/') + "/lyrics/sync/pull?after=" + Uri.EscapeDataString(Cursor) + "&limit=100";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await Http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return new LyricsCloudPull(false, new(), Cursor, "O serviço de letras respondeu com HTTP " + (int)response.StatusCode + ".");
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var root = document.RootElement;
            if (!root.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
                return new LyricsCloudPull(false, new(), Cursor, "O serviço não confirmou a leitura das letras.");
            var items = root.TryGetProperty("items", out var values) && values.ValueKind == JsonValueKind.Array
                ? JsonSerializer.Deserialize<List<LyricsCloudSyncItem>>(values.GetRawText(), Json) ?? new()
                : new List<LyricsCloudSyncItem>();
            var reset = root.TryGetProperty("reset", out var resetNode) &&
                resetNode.ValueKind == JsonValueKind.True;
            var cursor = reset ? "" :
                root.TryGetProperty("after", out var after) ? after.GetString() ?? Cursor : Cursor;
            return new LyricsCloudPull(true, items, cursor, "");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new LyricsCloudPull(false, new(), Cursor, "Não foi possível receber as letras: " + Explain(ex));
        }
    }

    /// <summary>Evita reenviar uma revisão que acabou de chegar do Worker para este mesmo catálogo.</summary>
    public void AcknowledgePulled(LyricsCloudSyncItem item)
    {
        if (string.IsNullOrWhiteSpace(item.VideoId) || string.IsNullOrWhiteSpace(item.Revision)) return;
        _state.PushedRevisions[item.VideoId] = item.Revision;
        SaveState();
    }

    public void CommitCursor(string cursor)
    {
        _state.Cursor = cursor ?? "";
        SaveState();
    }

    public static LyricsCloudSyncItem ToCloudItem(LibraryVideo video)
    {
        return new LyricsCloudSyncItem
        {
            VideoId = video.VideoId,
            Url = video.Url,
            Title = video.Title,
            TrackName = video.TrackName,
            Artist = video.Artist,
            Composer = video.Composer,
            CopyrightNotice = video.CopyrightNotice,
            CcliSongNumber = video.CcliSongNumber,
            FullLyrics = video.FullLyrics,
            Revision = video.LyricsRevision,
            ModifiedAtUtc = (video.LyricsModifiedAtUtc ?? DateTime.UtcNow).ToUniversalTime()
                .ToString("O", CultureInfo.InvariantCulture),
            DeviceId = video.LyricsModifiedByDevice,
            Cues = video.Cues.Select(CloneCue).ToList(),
            Sections = video.Sections.Select(CloneSection).ToList(),
            ExecutionOrder = video.ExecutionOrder.Select(CloneOccurrence).ToList(),
            TimelineAdjustments = video.TimelineAdjustments.Select(CloneAdjustment).ToList()
        };
    }

    internal static bool ShouldPreserveLocalTiming(LibraryVideo local, LibraryVideo incoming) =>
        string.Equals(local.VideoId, incoming.VideoId, StringComparison.Ordinal) &&
        local.Cues.Any(CueTimeline.IsAutomaticProjectionEligible) &&
        (incoming.Cues.Count == 0 ||
         incoming.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)));

    // Durable local-only conflict record. The caller must not advance the
    // cloud cursor if this write fails; no remote event or private lyric is lost.
    internal static string PreserveProtectedConflict(string directory, LyricsCloudSyncItem incoming, string reason)
    {
        var content = JsonSerializer.SerializeToUtf8Bytes(new { SchemaVersion = 1, Reason = reason, Incoming = incoming });
        var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(content));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, key + ".json");
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temp, content);
            File.Move(temp, path, overwrite: true);
            return path;
        }
        finally { try { if (File.Exists(temp)) File.Delete(temp); } catch { } }
    }

    public static bool IsNewer(LyricsCloudSyncItem incoming, LibraryVideo local)
    {
        if (string.IsNullOrWhiteSpace(local.LyricsRevision)) return true;
        var remoteTime = ParseTimestamp(incoming.ModifiedAtUtc);
        var localTime = local.LyricsModifiedAtUtc.HasValue
            ? new DateTimeOffset(DateTime.SpecifyKind(local.LyricsModifiedAtUtc.Value, DateTimeKind.Utc))
            : DateTimeOffset.MinValue;
        var timeCompare = remoteTime.CompareTo(localTime);
        if (timeCompare != 0) return timeCompare > 0;
        var deviceCompare = string.Compare(incoming.DeviceId, local.LyricsModifiedByDevice, StringComparison.Ordinal);
        if (deviceCompare != 0) return deviceCompare > 0;
        return string.Compare(incoming.Revision, local.LyricsRevision, StringComparison.Ordinal) > 0;
    }

    private static DateTimeOffset ParseTimestamp(string value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed)
            ? parsed : DateTimeOffset.MinValue;

    private static LyricCue CloneCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds, Text = cue.Text, SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex, SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence, NeedsReview = cue.NeedsReview, IsManual = cue.IsManual
    };

    private static LyricsSectionBlock CloneSection(LyricsSectionBlock section) => new()
    {
        SectionId = section.SectionId, Label = section.Label, Kind = section.Kind,
        SourceIndex = section.SourceIndex, Lines = new List<string>(section.Lines),
        RepeatCount = section.RepeatCount, OccurrenceCount = section.OccurrenceCount,
        ExplicitlyLabeled = section.ExplicitlyLabeled, NeedsReview = section.NeedsReview
    };

    private static LyricsExecutionOccurrence CloneOccurrence(LyricsExecutionOccurrence item) => new()
    {
        SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
        OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
        LineOrder = new List<int>(item.LineOrder)
    };

    private static LyricsTimelineAdjustment CloneAdjustment(LyricsTimelineAdjustment item) => new()
    {
        SectionId = item.SectionId, OccurrenceIndex = item.OccurrenceIndex,
        SourceLineIndex = item.SourceLineIndex, AnchorOrderIndex = item.AnchorOrderIndex,
        DeltaSeconds = item.DeltaSeconds
    };

    private PersistentState LoadState()
    {
        try
        {
            if (File.Exists(_statePath))
                return JsonSerializer.Deserialize<PersistentState>(File.ReadAllText(_statePath), Json) ?? new();
        }
        catch (Exception ex) { AppLog.Error("Não foi possível ler o cursor da sincronização de letras", ex); }
        return new PersistentState();
    }

    private void SaveState()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_statePath)!);
            var temp = _statePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(_state, Json));
            File.Move(temp, _statePath, true);
        }
        catch (Exception ex) { AppLog.Error("Não foi possível gravar o cursor da sincronização de letras", ex); }
    }

    private static string Explain(Exception ex) => ex switch
    {
        TaskCanceledException => "a conexão demorou a responder.",
        HttpRequestException => "confira a conexão e o endereço do Worker.",
        JsonException => "o serviço devolveu uma resposta inválida.",
        _ => ex.Message
    };

    private sealed class PersistentState
    {
        public string DeviceId { get; set; } = "";
        public string Cursor { get; set; } = "";
        public Dictionary<string, string> PushedRevisions { get; set; } = new(StringComparer.Ordinal);
    }
}
