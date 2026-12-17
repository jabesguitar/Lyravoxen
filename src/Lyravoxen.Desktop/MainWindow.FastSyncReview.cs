using System.IO;
using System.Windows;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private void AttachFastSyncReviewMenu()
    {
        var menu = LyricsLineCardsList.ContextMenu ?? new System.Windows.Controls.ContextMenu();
        if (LyricsLineCardsList.ContextMenu is null) LyricsLineCardsList.ContextMenu = menu;
        var item = new System.Windows.Controls.MenuItem { Header = "FastSync — conferir proposta local" };
        item.Click += async (_, _) => await StageFastSyncReviewAsync();
        menu.Items.Add(item);
    }

    private async Task StageFastSyncReviewAsync()
    {
        var video = _currentVideo;
        var revision = _linkCheckToken;
        var linesPerSlide = _maxProjectionLines;
        bool CanStage() => video is not null && ReferenceEquals(video, _currentVideo) && revision == _linkCheckToken &&
            linesPerSlide == _maxProjectionLines && video.IsOffline && !string.IsNullOrWhiteSpace(video.LocalPath) &&
            !CurrentVideoHasSavedSynchronization() && !_lyricsCardsNeedRebuild && !_lyricsEditorLoadingDraft &&
            !_manualDraftProjectionActive && !_manualDraftActive && !_manualProjectionMode &&
            _liveRecognition is null && !_isLocalAudioPlaying && _lastPlayerState != 1;
        if (!CanStage())
        {
            StatusText.Text = "FastSync: carregue e pause o arquivo local correspondente; tempos salvos permanecem protegidos.";
            return;
        }
        var path = video!.LocalPath;
        var duration = LocalAudioPlayer.NaturalDuration.HasTimeSpan ? LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0;
        var cards = _lyricsEditorCards.Select(c => new FastSyncReceiptReader.Card(c.SectionId, c.OccurrenceIndex, c.SourceLineIndex, c.Text)).ToArray();
        var currentCards = _lyricsEditorCards.ToArray();
        var before = currentCards.Select(c => (c.Seconds, c.NeedsReview, c.IsManual, c.Confidence)).ToArray();
        try
        {
            var proposals = await Task.Run(() => FastSyncReceiptReader.Read(video.VideoId, path, duration, cards));
            if (!CanStage() || !currentCards.SequenceEqual(_lyricsEditorCards) ||
                !before.SequenceEqual(currentCards.Select(c => (c.Seconds, c.NeedsReview, c.IsManual, c.Confidence)))) return;
            // Fill only completely unmarked draft cards, never overwrite existing marks.
            var missing = proposals.Where(p => !currentCards[p.Index].Seconds.HasValue && !currentCards[p.Index].IsManual).ToArray();
            if (missing.Length == 0) { StatusText.Text = "FastSync: nenhuma proposta vinculada a cartões sem tempo."; return; }
            var times = currentCards.Select(c => c.Seconds).ToArray();
            foreach (var p in missing) times[p.Index] = p.Start;
            var last = -1d;
            foreach (var value in times)
            {
                if (!value.HasValue) continue;
                if (!double.IsFinite(value.Value) || value.Value < 0 || value.Value <= last)
                { StatusText.Text = "FastSync: conflito com tempos existentes; rascunho preservado."; return; }
                last = value.Value;
            }
            EnsureLyricsEditorDraft();
            foreach (var p in missing)
            {
                var card = currentCards[p.Index];
                card.Seconds = p.Start; card.NeedsReview = true; card.IsManual = false; card.Confidence = null;
            }
            _lyricsEditorUndo.Push(() =>
            {
                foreach (var p in missing)
                {
                    var c = currentCards[p.Index]; var b = before[p.Index];
                    c.Seconds = b.Seconds; c.NeedsReview = b.NeedsReview; c.IsManual = b.IsManual; c.Confidence = b.Confidence;
                }
                SetLyricsEditorDirty("Propostas FastSync desfeitas.");
            });
            SetLyricsEditorDirty($"FastSync: {missing.Length} propostas no rascunho. Confira os tempos antes de salvar.");
            StatusText.Text = "Propostas carregadas apenas para revisão; projeção não alterada.";
        }
        catch (Exception ex)
        {
            AppLog.Error("FastSync review unavailable", ex);
            StatusText.Text = "FastSync: proposta não disponível; cadastro preservado.";
        }
    }
}
