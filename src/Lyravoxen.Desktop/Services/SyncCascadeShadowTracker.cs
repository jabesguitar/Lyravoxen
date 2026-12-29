using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Lyravoxen.Services;

// V438-P7: read-only snapshot of the latest shadow cascade evaluation for one entry point.
// Informational only (prepared for the Remote Control / Help tab in V438-P8). It never
// grants projection or voice authority.
internal sealed record SyncCascadeShadowSnapshot(
    string EntryPoint,
    string? VideoId,
    string? Title,
    string Scenario,
    string ConfidenceBand,
    double ConfidenceScore,
    int? DetectedSemitoneShift,
    IReadOnlyList<string> Blocks,
    string DiagnosticReason,
    bool CacheFound,
    int FilesScanned,
    int ExactVideoIdEntries,
    DateTime EvaluatedAtUtc,
    // V438-P26: live state of today's UTC daily text quota read (strictly read-only) from the
    // usage table of discovery.sqlite. true = exhausted today, false = today still has balance
    // (the text_budget_exhausted block then came from an earlier day's record), null = unknown.
    // Informational only: it never removes the block and never changes the quota.
    bool? TextBudgetExhaustedTodayUtc = null,
    // V438-P28: where the lyric used by the shadow evaluation came from:
    // "preparation_cache", "letras_permanentes_somente_leitura" (permanent archive, read-only,
    // exact case-sensitive VideoId) or "nenhuma". Informational only.
    string LyricSource = "nenhuma")
{
    public bool ProjectionAuthority => false;
    public bool VoiceAuthority => false;

    public string LogLine
    {
        get
        {
            var inv = CultureInfo.InvariantCulture;
            return $"V438-P7 sombra cascata entrada={EntryPoint} video={(string.IsNullOrEmpty(VideoId) ? "n/a" : VideoId)} " +
                $"cache={(CacheFound ? "exato" : "ausente")} exatos={ExactVideoIdEntries} cenario={Scenario} " +
                $"confianca={ConfidenceScore.ToString("0.000", inv)} faixa={ConfidenceBand} " +
                $"shift={(DetectedSemitoneShift.HasValue ? DetectedSemitoneShift.Value.ToString(inv) : "n/a")} " +
                $"blocos={(Blocks.Count == 0 ? "none" : string.Join(",", Blocks))} motivo={DiagnosticReason} " +
                $"avaliado_utc={EvaluatedAtUtc.ToString("o", inv)} fonte_letra={LyricSource} projection_authority={ProjectionAuthority} voz={VoiceAuthority}";
        }
    }
}

// V438-P7: thread-safe, non-blocking shadow tracker wired into Pedidos, Próxima Música and
// Carregar YouTube (Ao Vivo). It reads PreparationCache files only (shared read access),
// only by exact case-sensitive VideoId, never writes the cache or library.json, and every
// public entry point swallows all failures so it can never break the UI or the player.
// No song, artist or VideoId is special-cased here.
// V438-P9: also surfaces real preparation blocks (visual opt-out and daily text budget)
// and real 12-semitone chroma evidence into the same read-only snapshot.
internal static class SyncCascadeShadowTracker
{
    internal const string EntryPedidos = "pedidos";
    internal const string EntryProximaMusica = "proxima_musica";
    internal const string EntryAoVivoYouTube = "ao_vivo_youtube";

    internal static readonly string[] KnownEntryPoints = { EntryPedidos, EntryProximaMusica, EntryAoVivoYouTube };

    private static readonly object Gate = new();
    private static readonly Dictionary<string, SyncCascadeShadowSnapshot> LatestByEntry = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, long> SequenceByEntry = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, AudioShadowEvidence> AudioByVideo = new(StringComparer.Ordinal);
    private static long _sequence;
    private static SyncCascadeShadowSnapshot? _latest;

    // V438-P16: bounded recent history across Pedidos, Próxima Música and Ao Vivo.
    // One slot per (entry point, exact case-sensitive VideoId). Only the most recent
    // RecentHistoryVideoLimit distinct VideoIds (ordinal, case-sensitive) are kept, so a
    // burst of Pedidos never hides the song playing Ao Vivo and two VideoIds never mix.
    internal const int RecentHistoryVideoLimit = 6;
    private sealed record HistorySlot(string Entry, string VideoId, long Sequence, SyncCascadeShadowSnapshot Snapshot);
    private static readonly List<HistorySlot> History = new();

    private sealed record AudioShadowEvidence(int DetectedSemitoneShift, double AlignmentScore);

    internal static string DefaultCacheDirectory =>
        Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "PreparationCache");

    // Fire-and-forget: returns immediately to the caller (UI thread). Never throws.
    internal static void ObserveShadow(string entryPoint, string? videoId, string? title, Action<string>? log = null,
        string? cacheDir = null, bool? visualOptOut = null, bool? dailyBudgetExhausted = null)
    {
        try
        {
            var dir = cacheDir ?? DefaultCacheDirectory;
            _ = Task.Run(() =>
            {
                try
                {
                    var snapshot = EvaluateShadow(entryPoint, videoId, title, dir, null, visualOptOut, dailyBudgetExhausted);
                    if (log is not null)
                    {
                        try { log(snapshot.LogLine); } catch { }
                    }
                }
                catch { }
            });
        }
        catch { }
    }

    // Synchronous evaluation used by the background observer and by tests. Never throws.
    // visualOptOut / dailyBudgetExhausted are optional live flags from callers. When omitted,
    // real blocks are read from the exact PreparationCache entry and from local read-only
    // evidence stores keyed by the exact case-sensitive VideoId.
    internal static SyncCascadeShadowSnapshot EvaluateShadow(string? entryPoint, string? videoId, string? title,
        string? cacheDir, SyncCascadeRegistration? cachedPayload = null,
        bool? visualOptOut = null, bool? dailyBudgetExhausted = null,
        string? permanentLyricsPath = null)
    {
        var entry = NormalizeEntryPoint(entryPoint);
        long sequence;
        lock (Gate) sequence = ++_sequence;
        SyncCascadeShadowSnapshot snapshot;
        try
        {
            var requested = string.IsNullOrWhiteSpace(videoId) ? null : videoId;
            var scanned = 0;
            var exact = 0;
            SyncCascadeRegistration? registration = null;
            if (requested is not null)
            {
                if (cachedPayload is not null)
                {
                    registration = cachedPayload;
                    exact = string.Equals(cachedPayload.VideoId, requested, StringComparison.Ordinal) ? 1 : 0;
                }
                else
                {
                    registration = SyncCascadeV438.ReadRegistrationReadOnly(cacheDir, requested, out scanned, out exact);
                }
            }

            // V438-P28: when the PreparationCache (or the payload) has no usable lyric for this exact
            // VideoId, fall back read-only to the permanent lyrics archive, only for a record whose
            // VideoId equals the requested one with ordinal, case-sensitive comparison. A registration
            // of another VideoId (quarantine) is never replaced.
            var lyricSource = "nenhuma";
            if (registration is not null && HasUsableLyric(registration))
                lyricSource = PermanentLyricsShadowReader.SourcePreparationCache;
            else if (requested is not null &&
                     (registration is null || string.Equals(registration.VideoId, requested, StringComparison.Ordinal)))
            {
                var permanent = PermanentLyricsShadowReader.TryReadExact(permanentLyricsPath, requested);
                if (permanent is not null && string.Equals(permanent.VideoId, requested, StringComparison.Ordinal))
                {
                    var timedCues = permanent.Cues.Count(c => c.Seconds.HasValue);
                    registration = new SyncCascadeRegistration(requested, null, true,
                        timedCues > 0 ? SyncCascadeV438.AvailabilitySynced : 2,
                        permanent.PlainText, permanent.Cues);
                    lyricSource = PermanentLyricsShadowReader.SourcePermanentReadOnly;
                }
            }

            var observed = requested is null
                ? ObservedBlocks.None
                : ReadObservedBlocks(cacheDir, requested);
            var visual = visualOptOut == true || observed.VisualOptOut;
            var budget = dailyBudgetExhausted == true || observed.TextBudgetExhausted;
            // V438-P26: only consulted when the block is surfaced and the caller did not pass a live
            // "exhausted" flag. Unknown (null) keeps the previous "esgotada hoje" guidance.
            bool? budgetTodayUtc = null;
            if (budget)
                budgetTodayUtc = dailyBudgetExhausted == true ? true : ReadTodayTextQuotaExhaustedUtc(cacheDir);

            var assessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest(requested, registration, visual, budget));
            var reason = assessment.DiagnosticReason;
            if (requested is null) reason = "video_id_missing;" + reason;
            else if (registration is null && cachedPayload is null) reason += ";cache_exact_entry_absent";
            if (lyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly) reason += ";letra_das_letras_permanentes_somente_leitura";
            snapshot = new SyncCascadeShadowSnapshot(entry, videoId, title,
                assessment.Scenario.ToString(), assessment.ConfidenceBand.ToString(), assessment.ConfidenceScore,
                assessment.DetectedSemitoneShift, assessment.SurfacedBlocks.ToArray(), reason,
                registration is not null && lyricSource != PermanentLyricsShadowReader.SourcePermanentReadOnly,
                scanned, exact, DateTime.UtcNow, budgetTodayUtc, lyricSource);
            snapshot = ApplyStoredAudio(snapshot);
        }
        catch (Exception ex)
        {
            snapshot = SafeFailure(entry, videoId, title, ex);
        }
        Store(entry, sequence, snapshot);
        return snapshot;
    }

    // V438-P28: a registration carries a usable lyric when it has text lines or cues.
    private static bool HasUsableLyric(SyncCascadeRegistration registration) =>
        SyncCascadeV438.SplitLines(registration.PlainText).Length > 0 || (registration.Cues?.Count ?? 0) > 0;

    // V438-P9: records real 12-semitone alignment evidence onto matching shadow snapshots.
    // Updates only when the stored VideoId equals exactVideoId with ordinal, case-sensitive
    // comparison. A different case or a different id never overwrites an entry.
    // Non-comparable or missing shift never writes a detected shift.
    // Never throws. Never grants projection or voice authority.
    internal static bool RecordAudioAlignmentShadow(string? entryPoint, string? exactVideoId,
        int? detectedSemitoneShift, double alignmentScore, bool isComparable)
    {
        try
        {
            if (string.IsNullOrEmpty(exactVideoId)) return false;
            if (!isComparable || !detectedSemitoneShift.HasValue) return false;
            var shift = detectedSemitoneShift.Value;
            if (shift < -6 || shift > 6) shift = SyncCascadeV438.ToSignedSemitones(shift);
            if (shift < -6 || shift > 6) return false;
            var score = double.IsFinite(alignmentScore) ? Math.Clamp(alignmentScore, 0d, 1d) : 0d;
            var evidence = new AudioShadowEvidence(shift, score);
            var filterEntry = string.IsNullOrWhiteSpace(entryPoint) ? null : NormalizeEntryPoint(entryPoint);
            var updated = false;
            lock (Gate)
            {
                AudioByVideo[exactVideoId] = evidence;
                foreach (var key in LatestByEntry.Keys.ToArray())
                {
                    if (filterEntry is not null && !string.Equals(key, filterEntry, StringComparison.Ordinal)) continue;
                    var snap = LatestByEntry[key];
                    if (!string.Equals(snap.VideoId, exactVideoId, StringComparison.Ordinal)) continue;
                    LatestByEntry[key] = WithAudio(snap, evidence);
                    updated = true;
                }
                if (_latest is not null &&
                    string.Equals(_latest.VideoId, exactVideoId, StringComparison.Ordinal) &&
                    (filterEntry is null || string.Equals(_latest.EntryPoint, filterEntry, StringComparison.Ordinal)))
                {
                    _latest = WithAudio(_latest, evidence);
                }
                for (var i = 0; i < History.Count; i++)
                {
                    var slot = History[i];
                    if (filterEntry is not null && !string.Equals(slot.Entry, filterEntry, StringComparison.Ordinal)) continue;
                    if (!string.Equals(slot.VideoId, exactVideoId, StringComparison.Ordinal)) continue;
                    History[i] = slot with { Snapshot = WithAudio(slot.Snapshot, evidence) };
                }
            }
            return updated;
        }
        catch
        {
            return false;
        }
    }

    // Runs the real chroma matcher on already extracted frames and records the result
    // only when the matcher accepted the alignment. Read-only and non-throwing.
    internal static bool RecordAudioAlignmentShadowFromFrames(string? entryPoint, string? exactVideoId,
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? reference,
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? playback)
    {
        try
        {
            var chroma = SyncCascadeV438.EvaluateChroma(reference, playback);
            var comparable = chroma.Status == "Matched" && chroma.DetectedSemitoneShift.HasValue;
            return RecordAudioAlignmentShadow(entryPoint, exactVideoId, chroma.DetectedSemitoneShift, chroma.Score, comparable);
        }
        catch
        {
            return false;
        }
    }

    internal static bool RecordAudioAlignmentShadowFromTemporalFrames(string? entryPoint, string? exactVideoId,
        IReadOnlyList<TemporalChromaFrame>? reference,
        IReadOnlyList<TemporalChromaFrame>? playback)
    {
        try
        {
            if (reference is null || playback is null) return false;
            static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] ConvertFrames(IReadOnlyList<TemporalChromaFrame> frames) =>
                frames.Where(f => f is not null).Select(f => new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(f.StartSeconds, f.Values)).ToArray();
            return RecordAudioAlignmentShadowFromFrames(entryPoint, exactVideoId, ConvertFrames(reference), ConvertFrames(playback));
        }
        catch
        {
            return false;
        }
    }

    // Latest snapshot across all entry points (read-only copy semantics: records are immutable).
    internal static SyncCascadeShadowSnapshot? Latest
    {
        get { lock (Gate) return _latest; }
    }

    internal static SyncCascadeShadowSnapshot? LatestFor(string entryPoint)
    {
        var entry = NormalizeEntryPoint(entryPoint);
        lock (Gate) return LatestByEntry.TryGetValue(entry, out var s) ? s : null;
    }

    // Read-only view for V438-P8 (Remote Control / Help tab). Never throws.
    internal static IReadOnlyDictionary<string, SyncCascadeShadowSnapshot> ReadOnlySnapshotByEntryPoint()
    {
        try
        {
            lock (Gate) return new Dictionary<string, SyncCascadeShadowSnapshot>(LatestByEntry, StringComparer.Ordinal);
        }
        catch
        {
            return new Dictionary<string, SyncCascadeShadowSnapshot>(StringComparer.Ordinal);
        }
    }

    // V438-P16: read-only recent history, most recent first. Never throws.
    internal static IReadOnlyList<SyncCascadeShadowSnapshot> ReadOnlyRecentHistory()
    {
        try
        {
            lock (Gate) return History.OrderByDescending(h => h.Sequence).Select(h => h.Snapshot).ToArray();
        }
        catch
        {
            return Array.Empty<SyncCascadeShadowSnapshot>();
        }
    }

    internal static void ResetForTests()
    {
        lock (Gate)
        {
            LatestByEntry.Clear();
            SequenceByEntry.Clear();
            AudioByVideo.Clear();
            History.Clear();
            _latest = null;
        }
    }

    private static void RememberHistoryUnlocked(string entry, long sequence, SyncCascadeShadowSnapshot snapshot)
    {
        var videoId = snapshot.VideoId;
        if (string.IsNullOrWhiteSpace(videoId)) return;
        var index = History.FindIndex(h =>
            string.Equals(h.Entry, entry, StringComparison.Ordinal) &&
            string.Equals(h.VideoId, videoId, StringComparison.Ordinal));
        if (index >= 0)
        {
            // An older evaluation of the same entry and VideoId that finished late is ignored.
            if (History[index].Sequence > sequence) return;
            // V438-P29: a re-evaluation of the same entry point and the same exact VideoId (for
            // example Pedidos rechecked every few seconds while the phone polls the live tab)
            // refreshes the diagnosis but keeps the place of the first evaluation. It never jumps
            // ahead of a later Próxima Música or Ao Vivo evaluation of the same song, and never
            // pushes other songs out of the bounded history. Read-only shadow bookkeeping.
            History[index] = new HistorySlot(entry, videoId, History[index].Sequence, snapshot);
            return;
        }
        History.Insert(0, new HistorySlot(entry, videoId, sequence, snapshot));
        // V438-P21: order by evaluation sequence (newest first), not by completion order, so an
        // older evaluation of the same VideoId that finished late (for example Pedidos finishing
        // after the same song already reached Ao Vivo) never jumps ahead of the newer entry point.
        History.Sort((a, b) => b.Sequence.CompareTo(a.Sequence));
        var kept = new HashSet<string>(StringComparer.Ordinal);
        foreach (var slot in History)
        {
            if (kept.Count < RecentHistoryVideoLimit) kept.Add(slot.VideoId);
        }
        History.RemoveAll(h => !kept.Contains(h.VideoId));
    }

    private static void Store(string entry, long sequence, SyncCascadeShadowSnapshot snapshot)
    {
        lock (Gate)
        {
            snapshot = ApplyStoredAudioUnlocked(snapshot);
            // V438-P16: history keeps every recent VideoId, even when an older evaluation of the
            // same entry finished late and therefore must not replace the latest slot.
            RememberHistoryUnlocked(entry, sequence, snapshot);
            // An older evaluation that finished late must not overwrite a newer one.
            if (SequenceByEntry.TryGetValue(entry, out var last) && last > sequence) return;
            SequenceByEntry[entry] = sequence;
            LatestByEntry[entry] = snapshot;
            _latest = snapshot;
        }
    }

    private static SyncCascadeShadowSnapshot ApplyStoredAudio(SyncCascadeShadowSnapshot snapshot)
    {
        lock (Gate) return ApplyStoredAudioUnlocked(snapshot);
    }

    private static SyncCascadeShadowSnapshot ApplyStoredAudioUnlocked(SyncCascadeShadowSnapshot snapshot)
    {
        if (string.IsNullOrEmpty(snapshot.VideoId)) return snapshot;
        if (!AudioByVideo.TryGetValue(snapshot.VideoId, out var evidence)) return snapshot;
        return WithAudio(snapshot, evidence);
    }

    private static SyncCascadeShadowSnapshot WithAudio(SyncCascadeShadowSnapshot snapshot, AudioShadowEvidence evidence)
    {
        var band = evidence.AlignmentScore >= SyncCascadeV438.HighConfidenceScore
            ? SyncCascadeConfidenceBand.High.ToString()
            : SyncCascadeConfidenceBand.Medium.ToString();
        if (snapshot.Scenario == nameof(SyncCascadeScenario.RegisteredLyricMismatch))
            band = snapshot.ConfidenceBand;
        return snapshot with
        {
            DetectedSemitoneShift = evidence.DetectedSemitoneShift,
            ConfidenceScore = snapshot.Scenario == nameof(SyncCascadeScenario.RegisteredLyricMismatch)
                ? snapshot.ConfidenceScore
                : evidence.AlignmentScore,
            ConfidenceBand = band
        };
    }

    private static string NormalizeEntryPoint(string? entryPoint) =>
        string.IsNullOrWhiteSpace(entryPoint) ? "desconhecida" : entryPoint.Trim();

    private static SyncCascadeShadowSnapshot SafeFailure(string entry, string? videoId, string? title, Exception ex) =>
        new(entry, videoId, title, SyncCascadeScenario.NoRegisteredLyric.ToString(),
            SyncCascadeConfidenceBand.Rejected.ToString(), 0d, null, Array.Empty<string>(),
            "shadow_evaluation_failed:" + ex.GetType().Name, false, 0, 0, DateTime.UtcNow);

    private readonly record struct ObservedBlocks(bool VisualOptOut, bool TextBudgetExhausted)
    {
        public static ObservedBlocks None => new(false, false);
    }

    // Read-only. Exact case-sensitive VideoId only. Never writes.
    private static ObservedBlocks ReadObservedBlocks(string? cacheDir, string videoId)
    {
        var visual = false;
        var budget = false;
        try
        {
            ReadPrepJsonBlocks(cacheDir, videoId, ref visual, ref budget);
            foreach (var root in EvidenceRoots(cacheDir))
            {
                if (!visual) visual = HoldIsActive(root, videoId);
                if (!budget) budget = DiscoveryHasDailyBudget(root, videoId);
                if (!budget || !visual) ReadLogBlocks(root, videoId, ref visual, ref budget);
                if (visual && budget) break;
            }
        }
        catch
        {
        }
        return new ObservedBlocks(visual, budget);
    }

    private static IEnumerable<string> EvidenceRoots(string? cacheDir)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<string>();
        void Add(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                var full = Path.GetFullPath(path);
                if (seen.Add(full)) list.Add(full);
            }
            catch { }
        }
        Add(cacheDir);
        if (!string.IsNullOrWhiteSpace(cacheDir))
        {
            try { Add(Directory.GetParent(cacheDir)?.FullName); } catch { }
        }
        Add(DefaultCacheDirectory);
        try { Add(Directory.GetParent(DefaultCacheDirectory)?.FullName); } catch { }
        return list;
    }

    private static void ReadPrepJsonBlocks(string? cacheDir, string videoId, ref bool visual, ref bool budget)
    {
        if (string.IsNullOrWhiteSpace(cacheDir) || !Directory.Exists(cacheDir)) return;
        string[] files;
        try { files = Directory.GetFiles(cacheDir, "*.prep.json", SearchOption.TopDirectoryOnly); }
        catch { return; }
        string? bestFile = null;
        var bestCreated = DateTime.MinValue;
        foreach (var file in files)
        {
            try
            {
                var info = new FileInfo(file);
                if (info.Length <= 0 || info.Length > 4 * 1024 * 1024) continue;
                using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var doc = JsonDocument.Parse(stream);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object) continue;
                if (!root.TryGetProperty("VideoId", out var vidEl) || vidEl.ValueKind != JsonValueKind.String) continue;
                if (!string.Equals(vidEl.GetString(), videoId, StringComparison.Ordinal)) continue;
                var created = info.LastWriteTimeUtc;
                if (root.TryGetProperty("CreatedAtUtc", out var c) && c.ValueKind == JsonValueKind.String &&
                    DateTime.TryParse(c.GetString(), CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
                    created = parsed;
                if (bestFile is not null && created < bestCreated) continue;
                bestFile = file;
                bestCreated = created;
            }
            catch { }
        }
        if (bestFile is null) return;
        try
        {
            using var stream = new FileStream(bestFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var doc = JsonDocument.Parse(stream);
            CollectJsonBlocks(doc.RootElement, ref visual, ref budget);
        }
        catch { }
    }

    private static void CollectJsonBlocks(JsonElement element, ref bool visual, ref bool budget)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var prop in element.EnumerateObject())
                {
                    var name = prop.Name;
                    if (name is "PlainText" or "Preview" or "Cues" or "CatalogResults") continue;
                    if (IsVisualName(name) && prop.Value.ValueKind == JsonValueKind.True) visual = true;
                    if (IsBudgetName(name) && prop.Value.ValueKind == JsonValueKind.True) budget = true;
                    if (prop.Value.ValueKind == JsonValueKind.String)
                        NoteToken(prop.Value.GetString(), ref visual, ref budget);
                    else
                        CollectJsonBlocks(prop.Value, ref visual, ref budget);
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String) NoteToken(item.GetString(), ref visual, ref budget);
                    else CollectJsonBlocks(item, ref visual, ref budget);
                }
                break;
        }
    }

    private static bool IsVisualName(string name) =>
        name.Equals("VisualOptOut", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("visual_opt_out", StringComparison.OrdinalIgnoreCase);

    private static bool IsBudgetName(string name) =>
        name.Equals("TextBudgetExhausted", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("text_budget_exhausted", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("local_daily_budget", StringComparison.OrdinalIgnoreCase);

    private static void NoteToken(string? value, ref bool visual, ref bool budget)
    {
        if (string.IsNullOrEmpty(value)) return;
        if (value.Contains("visual_opt_out", StringComparison.Ordinal)) visual = true;
        if (value.Contains("text_budget_exhausted", StringComparison.Ordinal) ||
            value.Contains("local_daily_budget", StringComparison.Ordinal)) budget = true;
    }

    private static bool HoldIsActive(string root, string videoId)
    {
        var path = Path.Combine(root, "recording-lyrics-holds.json");
        if (!File.Exists(path)) return false;
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var doc = JsonDocument.Parse(stream);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return false;
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (!string.Equals(prop.Name, videoId, StringComparison.Ordinal)) continue;
                if (prop.Value.ValueKind == JsonValueKind.Object &&
                    prop.Value.TryGetProperty("Held", out var held) &&
                    held.ValueKind == JsonValueKind.True)
                    return true;
            }
        }
        catch { }
        return false;
    }

    private static bool DiscoveryHasDailyBudget(string root, string videoId)
    {
        var path = Path.Combine(root, "Discovery", "discovery.sqlite");
        if (!File.Exists(path)) path = Path.Combine(root, "discovery.sqlite");
        if (!File.Exists(path)) return false;
        try
        {
            var info = new FileInfo(path);
            if (info.Length <= 0 || info.Length > 32 * 1024 * 1024) return false;
            byte[] bytes;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                bytes = ms.ToArray();
            }
            var text = Encoding.UTF8.GetString(bytes);
            var marker = "\"playback_id\":\"" + videoId + "\"";
            var start = 0;
            while (true)
            {
                var at = text.IndexOf(marker, start, StringComparison.Ordinal);
                if (at < 0) return false;
                var next = text.IndexOf("\"playback_id\":\"", at + marker.Length, StringComparison.Ordinal);
                var end = next < 0 ? text.Length : next;
                var slice = text.Substring(at, end - at);
                if (slice.Contains("local_daily_budget", StringComparison.Ordinal) ||
                    slice.Contains("text_budget_exhausted", StringComparison.Ordinal))
                    return true;
                start = at + marker.Length;
            }
        }
        catch { return false; }
    }

    private static void ReadLogBlocks(string root, string videoId, ref bool visual, ref bool budget)
    {
        var dir = Path.Combine(root, "logs");
        if (!Directory.Exists(dir)) return;
        string[] files;
        try { files = Directory.GetFiles(dir, "*.log", SearchOption.TopDirectoryOnly); }
        catch { return; }
        foreach (var file in files)
        {
            if (visual && budget) return;
            try
            {
                var info = new FileInfo(file);
                if (info.Length <= 0 || info.Length > 16 * 1024 * 1024) continue;
                using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream, Encoding.UTF8, true);
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (!ContainsExactId(line, videoId)) continue;
                    if (!visual && line.Contains("visual_opt_out", StringComparison.Ordinal)) visual = true;
                    if (!budget && (line.Contains("text_budget_exhausted", StringComparison.Ordinal) ||
                                    line.Contains("local_daily_budget", StringComparison.Ordinal)))
                        budget = true;
                    if (visual && budget) return;
                }
            }
            catch { }
        }
    }

    // V438-P26: text sources whose per-source daily limit (20 per UTC day) produces
    // local_daily_budget / text_budget_exhausted. Metadata-only providers are not counted.
    private static readonly string[] TextQuotaProviders = { "lrclib", "apple_search", "hymnary_csv" };
    private const int TextQuotaDailyLimit = 20;

    // V438-P26: reads today's UTC quota rows from discovery.sqlite strictly read-only
    // (SQLite URI mode=ro&immutable=1: no lock, no journal, no write, no file creation).
    // Looks only inside the evaluated cache directory and its parent, so an isolated cache
    // never picks up another installation's database. Returns null when unknown.
    // Today's text quota has balance while at least one text source is below the daily limit.
    // Never throws.
    internal static bool? ReadTodayTextQuotaExhaustedUtc(string? cacheDir) =>
        ReadTodayTextQuotaExhaustedUtc(cacheDir, DateTime.UtcNow);

    internal static bool? ReadTodayTextQuotaExhaustedUtc(string? cacheDir, DateTime utcNow)
    {
        try
        {
            var dir = string.IsNullOrWhiteSpace(cacheDir) ? DefaultCacheDirectory : cacheDir;
            var candidates = new List<string>();
            void AddRoot(string? root)
            {
                if (string.IsNullOrWhiteSpace(root)) return;
                candidates.Add(Path.Combine(root, "Discovery", "discovery.sqlite"));
                candidates.Add(Path.Combine(root, "discovery.sqlite"));
            }
            AddRoot(dir);
            try { AddRoot(Directory.GetParent(Path.GetFullPath(dir))?.FullName); } catch { }
            var path = candidates.FirstOrDefault(File.Exists);
            if (path is null) return null;
            var info = new FileInfo(path);
            if (info.Length < 100 || info.Length > 256L * 1024 * 1024) return null;
            var rows = ReadUsageRowsReadOnly(path, utcNow.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (rows is null) return null;
            var anyBalance = TextQuotaProviders.Any(p => !rows.TryGetValue(p, out var n) || n < TextQuotaDailyLimit);
            return !anyBalance;
        }
        catch
        {
            return null;
        }
    }

    private static Dictionary<string, long>? ReadUsageRowsReadOnly(string path, string dayUtc)
    {
        IntPtr db = IntPtr.Zero;
        IntPtr stmt = IntPtr.Zero;
        try
        {
            var uri = new Uri(Path.GetFullPath(path)).AbsoluteUri + "?mode=ro&immutable=1";
            const int SQLITE_OPEN_READONLY = 0x00000001;
            const int SQLITE_OPEN_URI = 0x00000040;
            if (WinSqlite.sqlite3_open_v2(Utf8(uri), out db, SQLITE_OPEN_READONLY | SQLITE_OPEN_URI, IntPtr.Zero) != 0 || db == IntPtr.Zero)
                return null;
            var sql = "SELECT provider, n FROM usage WHERE day = '" + dayUtc + "'";
            if (WinSqlite.sqlite3_prepare_v2(db, Utf8(sql), -1, out stmt, IntPtr.Zero) != 0 || stmt == IntPtr.Zero)
                return null;
            var rows = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            while (true)
            {
                var rc = WinSqlite.sqlite3_step(stmt);
                if (rc == 101) break; // SQLITE_DONE
                if (rc != 100) return null; // SQLITE_ROW
                var providerPtr = WinSqlite.sqlite3_column_text(stmt, 0);
                var provider = providerPtr == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(providerPtr);
                if (string.IsNullOrEmpty(provider)) continue;
                rows[provider] = WinSqlite.sqlite3_column_int64(stmt, 1);
            }
            return rows;
        }
        catch
        {
            return null;
        }
        finally
        {
            try { if (stmt != IntPtr.Zero) WinSqlite.sqlite3_finalize(stmt); } catch { }
            try { if (db != IntPtr.Zero) WinSqlite.sqlite3_close_v2(db); } catch { }
        }
    }

    private static byte[] Utf8(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var zero = new byte[bytes.Length + 1];
        Array.Copy(bytes, zero, bytes.Length);
        return zero;
    }

    // Windows ships winsqlite3.dll in System32. Read-only use only.
    private static class WinSqlite
    {
        private const string Lib = "winsqlite3.dll";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_open_v2(byte[] filename, out IntPtr db, int flags, IntPtr zVfs);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int nByte, out IntPtr stmt, IntPtr tail);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_step(IntPtr stmt);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr sqlite3_column_text(IntPtr stmt, int col);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern long sqlite3_column_int64(IntPtr stmt, int col);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_close_v2(IntPtr db);
    }

    private static bool ContainsExactId(string line, string id)
    {
        var start = 0;
        while (start <= line.Length - id.Length)
        {
            var i = line.IndexOf(id, start, StringComparison.Ordinal);
            if (i < 0) return false;
            var beforeOk = i == 0 || !IsIdChar(line[i - 1]);
            var after = i + id.Length;
            var afterOk = after >= line.Length || !IsIdChar(line[after]);
            if (beforeOk && afterOk) return true;
            start = i + 1;
        }
        return false;
    }

    private static bool IsIdChar(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '-';
}
