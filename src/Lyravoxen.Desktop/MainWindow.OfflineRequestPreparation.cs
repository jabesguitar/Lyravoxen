using System.IO;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly SemaphoreSlim _offlineRequestPreparationGate = new(1, 1);
    private readonly HashSet<string> _offlineRequestPreparationInFlight = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (string Key, string Status)> _offlineRequestPreparationStates = new(StringComparer.Ordinal);

    // Preparation runs before playback and never modifies the active selection.
    // Local file identity, exact lyrics revision and validated profile are separate checks.
    private void QueueOfflineRequestPreparation(SongRequest request, LibraryVideo video)
    {
        if (ReferenceEquals(_currentVideo, video) || !video.IsOffline ||
            string.IsNullOrWhiteSpace(video.LocalPath) || IsRecordingLyricsHeld(video) ||
            !string.Equals(request.OfflineLocalPath, video.LocalPath, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(request.OfflineVideoId, video.VideoId, StringComparison.Ordinal) ||
            !IsOfflineBackupUsable(video)) return;
        var path = video.LocalPath;
        var info = new FileInfo(path);
        if (!info.Exists) return;
        var length = info.Length;
        var ticks = info.LastWriteTimeUtc.Ticks;
        var original = RecordingLyricsHoldStore.Fingerprint(video);
        var snapshot = LyricsEditorDraft.CreatePreparationSnapshot(video);
        // A separate online record can supply candidate text, never timing. Only an exact
        // validated fingerprint + lyrics revision match can authorize local persistence.
        if (string.IsNullOrWhiteSpace(snapshot.FullLyrics) && !string.IsNullOrWhiteSpace(video.VideoId))
        {
            var source = _library.SelectMany(f => f.Videos).FirstOrDefault(v =>
                !v.IsOffline && v.VideoId == video.VideoId && !IsRecordingLyricsHeld(v) &&
                !string.IsNullOrWhiteSpace(v.FullLyrics));
            if (source is not null)
            {
                snapshot.TrackName = source.TrackName;
                snapshot.Artist = source.Artist;
                snapshot.Composer = source.Composer;
                snapshot.FullLyrics = source.FullLyrics;
                snapshot.CopyrightNotice = source.CopyrightNotice;
                snapshot.CcliSongNumber = source.CcliSongNumber;
                snapshot.Sections = CloneLyricsSections(source.Sections);
                snapshot.ExecutionOrder = CloneLyricsExecutionOrder(source.ExecutionOrder);
            }
        }
        var key = string.Join("|", path, length, ticks, original,
            SyncProfileStore.BuildCompositionKey(snapshot.TrackName, snapshot.Artist, snapshot.Composer),
            SyncProfileStore.ComputeLyricsRevision(snapshot.FullLyrics));
        if (_offlineRequestPreparationStates.TryGetValue(request.Id, out var state) &&
            state.Key == key && !state.Status.StartsWith("Falha", StringComparison.Ordinal)) return;
        if (!_offlineRequestPreparationInFlight.Add(request.Id)) return;
        _offlineRequestPreparationStates[request.Id] = (key, "Na fila de análise acústica local");
        _ = AnalyzeOfflineRequestAsync(request, video, snapshot, key, original, path, length, ticks);
    }

    private async Task AnalyzeOfflineRequestAsync(SongRequest request, LibraryVideo video,
        LibraryVideo snapshot, string key, string original, string path, long length, long ticks)
    {
        bool Current()
        {
            var file = new FileInfo(path);
            return (_requests.Any(r => ReferenceEquals(r, request)) || ReferenceEquals(_nextOfflineVideo, video)) &&
                !ReferenceEquals(_currentVideo, video) && _library.SelectMany(f => f.Videos).Any(v => ReferenceEquals(v, video)) &&
                !IsRecordingLyricsHeld(video) && IsOfflineBackupUsable(video) &&
                string.Equals(video.LocalPath, path, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(request.OfflineLocalPath, path, StringComparison.OrdinalIgnoreCase) &&
                video.VideoId == request.OfflineVideoId &&
                RecordingLyricsHoldStore.Fingerprint(video) == original &&
                file.Exists && file.Length == length && file.LastWriteTimeUtc.Ticks == ticks;
        }
        void SetStatus(string status)
        {
            _offlineRequestPreparationStates[request.Id] = (key, status);
            RefreshRequestsWindow();
        }
        var entered = false;
        try
        {
            await _offlineRequestPreparationGate.WaitAsync();
            entered = true;
            if (!Current()) { _offlineRequestPreparationStates.Remove(request.Id); return; }
            SetStatus("Analisando áudio local e perfis de sincronismo");
            var prepared = await Task.Run(() => _aiPreparation.PrepareLocalAudioAsync(snapshot, AiPreparationPriority.Request));
            if (!Current() || !LocalAudioFingerprintService.IsCacheValid(path, prepared.AudioFingerprint,
                    snapshot.AudioContentHashFileLength, snapshot.AudioContentHashLastWriteUtcTicks))
            { _offlineRequestPreparationStates.Remove(request.Id); return; }

            var rollback = new LyricsSaveRollback(_library, video);
            var oldFingerprint = (video.AudioContentHash, video.ArrangementHash, video.ArrangementFeatures,
                video.AudioContentHashFileLength, video.AudioContentHashLastWriteUtcTicks);
            video.AudioContentHash = snapshot.AudioContentHash;
            video.ArrangementHash = snapshot.ArrangementHash;
            video.ArrangementFeatures = snapshot.ArrangementFeatures;
            video.AudioContentHashFileLength = snapshot.AudioContentHashFileLength;
            video.AudioContentHashLastWriteUtcTicks = snapshot.AudioContentHashLastWriteUtcTicks;

            bool applied = false;
            // Never overwrite an existing timeline. A discovered arrangement candidate
            // is useful evidence but is not an exact validated synchronization.
            if (video.Cues.Count == 0 && !string.IsNullOrWhiteSpace(snapshot.FullLyrics) &&
                ValidatedSyncProfileApplicator.TryCreatePhraseCues(prepared.ExactValidatedProfile,
                    prepared.CompositionKey, prepared.AudioFingerprint, prepared.LyricsRevision, out var cues) &&
                cues.All(CueTimeline.IsAutomaticProjectionEligible))
            {
                video.TrackName = snapshot.TrackName;
                video.Artist = snapshot.Artist;
                video.Composer = snapshot.Composer;
                video.FullLyrics = snapshot.FullLyrics;
                video.CopyrightNotice = snapshot.CopyrightNotice;
                video.CcliSongNumber = snapshot.CcliSongNumber;
                video.Sections = CloneLyricsSections(snapshot.Sections);
                video.ExecutionOrder = CloneLyricsExecutionOrder(snapshot.ExecutionOrder);
                video.Cues = cues.Select(LyricsPreviewService.CopyCue).ToList();
                video.SavedAt = DateTime.Now;
                MarkLyricsRevision(video);
                applied = true;
            }
            if (!SaveLibrary())
            {
                rollback.Restore(_library);
                (video.AudioContentHash, video.ArrangementHash, video.ArrangementFeatures,
                    video.AudioContentHashFileLength, video.AudioContentHashLastWriteUtcTicks) = oldFingerprint;
                SetStatus("Falha ao salvar a análise local");
                return;
            }
            SetStatus(applied ? $"Sincronismo exato salvo: {video.Cues.Count} frases" :
                video.Cues.Count > 0 ? "Áudio analisado; sincronismo existente preservado" :
                prepared.ArrangementCandidates.Count > 0 ? "Áudio analisado; referência de arranjo encontrada, tempos pendentes" :
                "Áudio analisado; alinhamento das frases pendente");
            if (applied) RefreshLibrarySongs();
        }
        catch (Exception ex)
        {
            AppLog.Error("Preparação antecipada do áudio offline do pedido falhou", ex);
            SetStatus("Falha na análise local; cópia offline preservada");
        }
        finally
        {
            if (entered) _offlineRequestPreparationGate.Release();
            _offlineRequestPreparationInFlight.Remove(request.Id);
        }
    }

    private string OfflineRequestPreparationLabel(SongRequest request)
    {
        if (!_offlineRequestPreparationStates.TryGetValue(request.Id, out var state) ||
            string.IsNullOrWhiteSpace(request.OfflineLocalPath) || !File.Exists(request.OfflineLocalPath) ||
            (request.OfflineExpiresAt.HasValue && request.OfflineExpiresAt.Value <= DateTime.Now))
            return "";
        return " · Offline: " + state.Status;
    }
}
