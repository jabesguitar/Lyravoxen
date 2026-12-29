using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private bool _savingHeldLyricsExplicitly;

    private static string RecordingLyricsIdentity(LibraryVideo? video) =>
        video is null ? "" : YouTubeLink.TryGetVideoId(video.Url) ?? video.VideoId;

    private static bool IsRecordingLyricsHeld(LibraryVideo? video) =>
        video is not null && (RecordingLyricsHoldStore.Shared.IsRecordBlocked(video, RecordingLyricsIdentity(video)) ||
            RecordingLyricsHoldStore.Shared.IsRecordBlocked(video));

    private bool CurrentRecordingLyricsHeld => IsRecordingLyricsHeld(_currentVideo);

    private async void RecordingLyricsHold_Click(object sender, RoutedEventArgs e)
    {
        var target = _currentVideo;
        var id = RecordingLyricsIdentity(target);
        if (target is null || string.IsNullOrWhiteSpace(id))
        {
            StatusText.Text = "Carregue primeiro a gravação cuja letra precisa ser conferida.";
            return;
        }
        var held = CurrentRecordingLyricsHeld;
        if (_lyricsEditorHasUnsavedChanges)
        {
            StatusText.Text = "Salve ou cancele o rascunho antes de alterar a suspensão desta gravação.";
            return;
        }
        if (_isLoadingVideo || _liveRecognition is not null)
        {
            StatusText.Text = "Conclua o carregamento ou encerre o reconhecimento antes de alterar a suspensão.";
            return;
        }
        var prompt = held
            ? "Você confirmou que a letra salva pertence a esta gravação e que seus tempos foram conferidos? Somente o conteúdo desta ficha será liberado; cópias antigas diferentes continuarão bloqueadas. O áudio não será reiniciado automaticamente."
            : "Suspender a letra desta gravação também após reiniciar? O áudio continuará; a projeção de letra será bloqueada. A ficha original ficará preservada localmente.";
        if (System.Windows.MessageBox.Show(this, prompt, "Conferência da letra",
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
            return;
        if (!ReferenceEquals(_currentVideo, target)) return;
        try
        {
            NoteSessionExplicitHoldP35(id, !held);
            if (!RecordingLyricsHoldStore.Shared.SetHeld(id, !held, target))
            {
                StatusText.Text = "Não foi possível alterar o registro de suspensão.";
                return;
            }
            ++_linkCheckToken;
            _geminiCurrentWork?.Cancel();
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            ReviewVisualDraftButton.Visibility = Visibility.Collapsed;
            _savedLyricsOptOutVideoId = _savedLyricsRestoredVideoId = _savedLyricsReviewVideoId = "";
            _savedLyricsBeforeOverride.Clear();
            _manualProjectionMode = false;
            _manualDraftProjectionActive = false;
            _lastAutomaticCue = _manualCueIndex = -1;
            _cues.Clear();
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            PublishProjectionOnly("");
            ClearHolyricsWordSlides();
            SyncLyricsProjectionModeControl();
            target.SyncReviewMessage = held ? "" : RecordingLyricsHoldStore.ReviewMessage;
            UpdateLyricsEditorAvailability();
            UpdateSavedLyricsToggleForCurrentVideo();
            if (string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), id, StringComparison.Ordinal))
                RefreshNextLyricsPreview();
            RefreshRequestsWindow();
            StatusText.Text = held
                ? "Letra liberada pelo operador. Carregue a gravação novamente para retomar os tempos salvos."
                : RecordingLyricsHoldStore.ReviewMessage;
            LinkLyricsStatusText.Text = UrlLyricsHintText.Text = StatusText.Text;
            if (_holyricsEnabled && _holyrics.IsConfigured)
                await ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao registrar suspensão de letra.", ex);
            StatusText.Text = "Não foi possível registrar a decisão: " + ex.Message;
        }
    }
}
