using System.IO;
using System.Windows;
using Lyravoxen.Services;
using Lyravoxen.Models;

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
        var publish = new System.Windows.Controls.MenuItem { Header = "FastSync — projetar prefixo conferido até este cartão" };
        publish.Click += async (_, _) => await ApproveFastSyncPrefixAsync();
        menu.Items.Add(publish);
        var stop = new System.Windows.Controls.MenuItem { Header = "FastSync — encerrar prévia progressiva" };
        stop.Click += (_, _) => ClearFastSyncPrefix(clearOwnedProjection: true);
        menu.Items.Add(stop);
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

    // Explicit operator-reviewed preview only. Does not write through to the saved timeline.
    private sealed class FastSyncPrefixSession
    {
        public required LibraryVideo Video { get; init; }
        public required int LinkToken { get; init; }
        public required string Lyrics { get; init; }
        public required string Path { get; init; }
        public required double Duration { get; init; }
        public required int LinesPerSlide { get; init; }
        public required FileStream FileLock { get; init; }
        public required LyricsEditorCard[] Cards { get; init; }
        public required double[] Starts { get; init; }
        public required FastSyncProjectionPrefix Plan { get; init; }
        public string Published { get; set; } = "";
        public bool OwnsProjection { get; set; }
    }
    private FastSyncPrefixSession? _fastSyncPrefix;

    private bool CanUseFastSyncPrefix(LibraryVideo? video)
    {
        return video is not null && ReferenceEquals(video, _currentVideo) && video.IsOffline &&
            !string.IsNullOrWhiteSpace(video.LocalPath) && LocalAudioPlayer.Source is { IsFile: true } source &&
            string.Equals(Path.GetFullPath(source.LocalPath), Path.GetFullPath(video.LocalPath), StringComparison.OrdinalIgnoreCase) &&
            LocalAudioPlayer.NaturalDuration.HasTimeSpan && _cues.Count == 0 &&
            !_manualProjectionMode && !_automaticLyricsActive && !_manualDraftProjectionActive &&
            !_manualDraftActive && !_lyricsCardsNeedRebuild && !_lyricsEditorLoadingDraft && _liveRecognition is null &&
            !_holyricsWordSlidesActive && !_holyricsWordSlidesPreparing;
    }

    private async Task ApproveFastSyncPrefixAsync()
    {
        var video = _currentVideo;
        if (!CanUseFastSyncPrefix(video) || CurrentVideoHasSavedSynchronization() ||
            LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected)
        { StatusText.Text = "FastSync: use o arquivo local sem sincronização salva e selecione o último cartão conferido."; return; }
        var count = _lyricsEditorCards.IndexOf(selected) + 1;
        if (count <= 0) return;
        var revision = _linkCheckToken;
        var lyrics = ManualLyricsBox.Text;
        var lines = _maxProjectionLines;
        var duration = LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;
        var path = Path.GetFullPath(video!.LocalPath);
        var cards = _lyricsEditorCards.ToArray();
        var identity = cards.Select(c => new FastSyncReceiptReader.Card(c.SectionId, c.OccurrenceIndex, c.SourceLineIndex, c.Text)).ToArray();
        FileStream? held = null;
        try
        {
            // Keep the exact local file read-locked throughout the preview.
            held = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var proposals = await Task.Run(() => FastSyncReceiptReader.Read(video.VideoId, path, duration, identity));
            bool StillCurrent() => CanUseFastSyncPrefix(video) && revision == _linkCheckToken &&
                lyrics == ManualLyricsBox.Text && lines == _maxProjectionLines &&
                cards.SequenceEqual(_lyricsEditorCards) && Math.Abs(LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds - duration) <= .01;
            if (!StillCurrent()) return;
            var prefix = proposals.Where(p => p.Index < count).OrderBy(p => p.Index).ToArray();
            if (prefix.Length != count || !prefix.Select(p => p.Index).SequenceEqual(Enumerable.Range(0, count)) ||
                prefix.Any(p => !cards[p.Index].Seconds.HasValue || Math.Abs(cards[p.Index].Seconds!.Value - p.Start) > .001))
            { StatusText.Text = "FastSync: confira primeiro as propostas no editor; o prefixo precisa estar completo e corresponder aos tempos exibidos."; return; }
            if (System.Windows.MessageBox.Show($"Você conferiu, ouvindo esta gravação, os tempos dos {count} primeiros cartões? Apenas esse trecho será projetado. O restante continuará em revisão. Não será salvo automaticamente.",
                    "FastSync — confirmar trecho conferido", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (!StillCurrent() || prefix.Any(p => !cards[p.Index].Seconds.HasValue || Math.Abs(cards[p.Index].Seconds!.Value - p.Start) > .001)) return;
            var intervals = prefix.Select(p => new FastSyncProjectionPrefix.Interval(new LyricCue
            {
                Seconds = p.Start, Text = cards[p.Index].Text, SectionId = cards[p.Index].SectionId,
                OccurrenceIndex = cards[p.Index].OccurrenceIndex, SourceLineIndex = cards[p.Index].SourceLineIndex,
                NeedsReview = false, IsManual = true
            }, p.End)).ToArray();
            var plan = FastSyncProjectionPrefix.Create(intervals, duration, explicitlyApproved: true);
            if (plan is null) return;
            ClearFastSyncPrefix(clearOwnedProjection: true);
            _fastSyncPrefix = new FastSyncPrefixSession
            {
                Video = video, LinkToken = revision, Lyrics = lyrics, Path = path, Duration = duration,
                LinesPerSlide = lines, Cards = cards.Take(count).ToArray(), Starts = prefix.Select(p => p.Start).ToArray(),
                FileLock = held, Plan = plan
            };
            held = null;
            StatusText.Text = $"FastSync: {count} cartões conferidos liberados para prévia progressiva; restante não aprovado.";
            if (_isLocalAudioPlaying) TryPublishFastSyncPrefix(GetPlaybackSeconds());
        }
        catch (Exception ex)
        {
            AppLog.Error("FastSync prefix unavailable", ex);
            StatusText.Text = "FastSync: não foi possível vincular o trecho à gravação; projeção anterior preservada.";
        }
        finally { held?.Dispose(); }
    }

    private bool TryPublishFastSyncPrefix(double seconds)
    {
        var session = _fastSyncPrefix;
        if (session is null) return false;
        if (!CanUseFastSyncPrefix(session.Video) || session.LinkToken != _linkCheckToken ||
            session.Lyrics != ManualLyricsBox.Text || session.LinesPerSlide != _maxProjectionLines ||
            !string.Equals(session.Path, Path.GetFullPath(session.Video.LocalPath), StringComparison.OrdinalIgnoreCase) ||
            Math.Abs(LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds - session.Duration) > .01 ||
            _lyricsEditorCards.Count < session.Cards.Length ||
            session.Cards.Where((c, i) => !ReferenceEquals(c, _lyricsEditorCards[i]) || !c.Seconds.HasValue ||
                Math.Abs(c.Seconds.Value - session.Starts[i]) > .001).Any())
        {
            ClearFastSyncPrefix(clearOwnedProjection: _cues.Count == 0 && !_manualProjectionMode && !_automaticLyricsActive);
            return false;
        }
        var text = session.Plan.TextAt(seconds, _maxProjectionLines);
        if (text != session.Published)
        {
            if (string.IsNullOrEmpty(text))
            {
                if (session.OwnsProjection)
                {
                    PublishProjectionOnly("");
                    if (_holyricsEnabled) _ = QueueHolyricsCloseQuickAsync();
                }
                session.OwnsProjection = false;
            }
            else { PublishLyric(text); session.OwnsProjection = true; }
            session.Published = text;
        }
        return true;
    }

    private void ClearFastSyncPrefix(bool clearOwnedProjection)
    {
        var session = _fastSyncPrefix;
        _fastSyncPrefix = null;
        if (session is null) return;
        session.FileLock.Dispose();
        if (clearOwnedProjection && session.OwnsProjection && _currentProjectedLyric == session.Published)
        {
            PublishProjectionOnly("");
            if (_holyricsEnabled) _ = QueueHolyricsCloseQuickAsync();
        }
    }
}
