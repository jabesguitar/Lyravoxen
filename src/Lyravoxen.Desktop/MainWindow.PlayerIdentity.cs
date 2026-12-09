using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    // Identidade efetivamente reportada pelo IFrame Player, diferente da URL inicial
    // quando o YouTube avança sozinho dentro de playlist/rádio.
    private string _activePlayerVideoId = "";
    private int _playerIdentityChangeToken;

    private async Task HandleActivePlayerVideoIdentityChangedAsync(string videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId) ||
            !System.Text.RegularExpressions.Regex.IsMatch(videoId, "^[A-Za-z0-9_-]{11}$") ||
            _isLoadingVideo ||
            string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
            return;

        var token = ++_playerIdentityChangeToken;
        var url = "https://www.youtube.com/watch?v=" + videoId;
        AppLog.Info("[Player identity] O item ativo do YouTube mudou. videoId=" + videoId);

        try
        {
            if (_liveRecognition is not null)
                await StopAutoRecognitionAsync(savePartial: false);
            StoreLyricsEditorSessionBeforeMediaTransition();
            ClearHolyricsWordSlides();

            _playbackEnded = false;
            _autoSyncPending = false;
            _playerDurationSeconds = 0;
            _lastKnownPlaybackSeconds = 0;
            _lastAutomaticCue = -1;
            _manualCueIndex = -1;
            _catalogPlaybackVideoId = "";
            _currentCatalogLyrics = null;
            _cues.Clear();
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            PublishProjectionOnly("");

            var saved = _library.SelectMany(folder => folder.Videos)
                .FirstOrDefault(item => !item.IsOffline && string.Equals(item.VideoId, videoId, StringComparison.Ordinal));
            var archived = _permanentLyrics?.Find(videoId, url);
            _currentVideo = saved ?? archived ?? new LibraryVideo
            {
                VideoId = videoId,
                Url = url,
                Title = "Vídeo do YouTube",
                TrackName = "",
                Artist = ""
            };
            _currentVideo.Url = url;
            YoutubeUrlBox.Text = url;

            var wasLoadingDraft = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try
            {
                MusicTrackBox.Text = _currentVideo.TrackName;
                MusicComposerBox.Text = _currentVideo.Composer;
                MusicArtistBox.Text = _currentVideo.Artist;
                ManualLyricsBox.Text = _currentVideo.FullLyrics ?? "";
            }
            finally { _lyricsEditorLoadingDraft = wasLoadingDraft; }

            _cues.AddRange(CueTimeline.Normalize(_currentVideo.Cues));
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            UpdateSavedLyricsToggleForCurrentVideo();
            UpdateLyricsEditorAvailability();

            if (string.IsNullOrWhiteSpace(_currentVideo.TrackName) ||
                string.IsNullOrWhiteSpace(_currentVideo.Artist))
            {
                var metadata = await LyricsPreviewService.ResolveVideoMetadataAsync(videoId, KnownArtists());
                if (token != _playerIdentityChangeToken ||
                    !string.Equals(_activePlayerVideoId, videoId, StringComparison.Ordinal))
                    return;
                if (metadata is { Confident: true })
                {
                    if (string.IsNullOrWhiteSpace(_currentVideo.TrackName))
                        _currentVideo.TrackName = metadata.VideoTitle;
                    if (string.IsNullOrWhiteSpace(_currentVideo.Title))
                        _currentVideo.Title = metadata.VideoTitle;
                    if (string.IsNullOrWhiteSpace(_currentVideo.Artist))
                        _currentVideo.Artist = metadata.VideoChannel;
                    MusicTrackBox.Text = _currentVideo.TrackName;
                    MusicArtistBox.Text = _currentVideo.Artist;
                }
            }

            if (_cues.Count == 0)
            {
                StatusText.Text = "Nova faixa detectada na playlist. Procurando letra para o vídeo atual; a letra anterior foi removida da projeção.";
                var preview = await PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback);
                if (token != _playerIdentityChangeToken ||
                    !string.Equals(_activePlayerVideoId, videoId, StringComparison.Ordinal))
                    return;

                if (_cues.Count == 0 &&
                    preview is { Availability: LyricsAvailability.Synced } &&
                    LyricsPreviewService.HasExactSourceIdentityForVideo(preview, videoId))
                    TryApplyCatalogSynchronizedLyrics(videoId, preview);

                if (_cues.Count == 0)
                {
                    var candidate = !string.IsNullOrWhiteSpace(preview.Headline)
                        ? preview.Headline
                        : "Nenhuma letra sincronizada confiável foi encontrada.";
                    StatusText.Text = "Faixa atual identificada (" + videoId + "). " + candidate +
                        " A projeção automática permanece vazia até confirmar a letra desta faixa.";
                }
            }
            else
            {
                StatusText.Text = "Nova faixa da playlist identificada. Sincronização exata da biblioteca carregada (" +
                    _cues.Count + " frases).";
            }

            AppLog.Info("[Player identity] Faixa ativa=" + videoId + "; cues exatos carregados=" + _cues.Count);
        }
        catch (Exception ex)
        {
            AppLog.Error("[Player identity] Falha ao preparar a nova faixa da playlist " + videoId, ex);
            if (token == _playerIdentityChangeToken)
                StatusText.Text = "A playlist mudou para " + videoId +
                    ", mas a preparação da nova letra falhou. A letra anterior não será projetada.";
        }
    }
}
