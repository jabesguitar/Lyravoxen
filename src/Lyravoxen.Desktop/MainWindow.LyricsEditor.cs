using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public sealed class LyricsEditorCard : INotifyPropertyChanged
{
    private double? _seconds;
    private double? _confidence;
    private bool _needsReview;
    private bool _isManual;

    public string SectionId { get; init; } = "";
    public string SectionLabel { get; init; } = "";
    public string Text { get; init; } = "";
    public int SourceLineIndex { get; init; }
    public int SourceLineCount { get; init; } = 1;
    public int SourceBlockIndex { get; init; }
    public int OccurrenceIndex { get; init; }
    public bool IsRepeat { get; init; }
    public double PendingOffsetSeconds { get; set; }

    public double? Seconds
    {
        get => _seconds;
        set { if (_seconds == value) return; _seconds = value; OnPropertyChanged(); OnPropertyChanged(nameof(TimeLabel)); OnPropertyChanged(nameof(MarkButtonText)); }
    }

    public double? Confidence
    {
        get => _confidence;
        set { if (_confidence == value) return; _confidence = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusLabel)); }
    }

    public bool NeedsReview
    {
        get => _needsReview;
        set { if (_needsReview == value) return; _needsReview = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusLabel)); }
    }

    public bool IsManual
    {
        get => _isManual;
        set { if (_isManual == value) return; _isManual = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusLabel)); }
    }

    public string TimeLabel => Seconds.HasValue
        ? TimeSpan.FromSeconds(Math.Max(0, Seconds.Value)).ToString(@"mm\:ss\.f")
        : "Ainda não marcado";

    public string MarkButtonText => Seconds.HasValue ? "REMARCAR" : "MARCAR AGORA";

    public string StatusLabel => NeedsReview
        ? "REVISAR · tempo estimado ou baixa confiança"
        : IsManual
            ? "MARCADO MANUALMENTE"
            : Confidence.HasValue
                ? $"AUTOMÁTICO · confiança {Confidence.Value:P0}"
                : "AGUARDANDO MARCAÇÃO";

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public partial class MainWindow
{
    private sealed class LyricsEditorSessionSnapshot
    {
        public LyricsEditorDraft Draft { get; init; } = new();
        public bool IsDirty { get; init; }
        public bool LegacyCueDraftPendingSave { get; init; }
        public bool ManualDraftCuesPendingSave { get; init; }
        public bool ManualDraftActive { get; init; }
        public int ManualDraftIndex { get; init; }
        public List<string> ManualDraftLines { get; init; } = new();
        public List<LyricCue> ManualDraftCues { get; init; } = new();
        public int SelectedCardIndex { get; init; } = -1;
    }

    private readonly Dictionary<string, LyricsEditorSessionSnapshot> _lyricsEditorSessions =
        new(StringComparer.Ordinal);

    private readonly ObservableCollection<LyricsEditorCard> _lyricsEditorCards = new();
    private readonly List<LyricsCatalogResult> _remoteLyricsCatalogResults = new();
    private string _remoteLyricsCatalogQuery = "";
    private string _remoteLyricsCatalogTrack = "";
    private string _remoteLyricsCatalogArtist = "";
    private LyricsStructureAnalysis? _lyricsStructureDraft;
    private LyricsEditorDraft? _lyricsEditorDraft;
    private LibraryVideo? _lyricsTimelineDraftOwner;
    private bool _lyricsEditorHasUnsavedChanges;
    private bool _lyricsEditorLoadingDraft;
    private readonly Stack<Action> _lyricsEditorUndo = new();
    private bool _updatingLyricsTimelineSlider;
    private bool _updatingLyricsProjectionToggle;
    // Impede que eventos Checked/Unchecked do XAML executem lógica antes de todos os controles existirem.
    private bool _lyricsProjectionUiReady;
    private bool _lyricsCardMousePressed;
    private bool _legacyCueDraftPendingSave;
    private System.Windows.Threading.DispatcherTimer? _lyricsCardsBuildTimer;
    private string _lyricsEditorBuiltFromText = "";
    private bool _lyricsCardsNeedRebuild;
    private List<LyricsEditorCard> _automaticCardSequence = new();
    private List<(LyricsEditorCard Card, string Line, int CardIndex, int LineIndex)> _automaticCardLines = new();

    private void InitializeLyricsEditor()
    {
        var view = System.Windows.Data.CollectionViewSource.GetDefaultView(_lyricsEditorCards);
        // Mostra cada cartão como item selecionável; seção/ocorrência aparecem no próprio cartão.
        view.GroupDescriptions.Clear();
        LyricsLineCardsList.ItemsSource = view;

        _lyricsCardsBuildTimer ??= new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(650)
        };
        _lyricsCardsBuildTimer.Tick -= LyricsCardsBuildTimer_Tick;
        _lyricsCardsBuildTimer.Tick += LyricsCardsBuildTimer_Tick;
        UpdateLyricsCardsEmptyState();
        _lyricsProjectionUiReady = true;
        SyncLyricsProjectionModeControl();
    }

    private void LyricsCardsBuildTimer_Tick(object? sender, EventArgs e)
    {
        _lyricsCardsBuildTimer?.Stop();
        if (_lyricsEditorLoadingDraft || string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            return;

        BuildLyricsCards_Click(this, new RoutedEventArgs());
        if (_lyricsEditorCards.Count > 0)
            StatusText.Text = $"Cartões montados automaticamente: {_lyricsEditorCards.Count}. Confira a sequência e salve quando estiver pronta.";
    }

    private void UpdateLyricsCardsEmptyState()
    {
        if (LyricsCardsEmptyState is not null)
            LyricsCardsEmptyState.Visibility = _lyricsEditorCards.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private static bool HasUsableSavedCues(IEnumerable<LyricCue>? cues) =>
        cues?.Any(cue => double.IsFinite(cue.Seconds) && cue.Seconds >= 0 &&
                         !string.IsNullOrWhiteSpace(cue.Text)) == true;

    /// <summary>
    /// Só considera sincronização salva para a gravação exata carregada.
    /// Uma música parecida ou outra gravação nunca herda esta proteção.
    /// </summary>
    private bool CurrentVideoHasSavedSynchronization()
    {
        if (_currentVideo is null) return false;
        if (SavedLyricsOptOutActiveForCurrentVideo) return false;
        if (SavedLyricsRestoredActiveForCurrentVideo) return true;
        if (HasUsableSavedCues(_currentVideo.Cues)) return true;

        var videoId = !string.IsNullOrWhiteSpace(_currentVideo.VideoId)
            ? _currentVideo.VideoId
            : YouTubeLink.TryGetVideoId(_currentVideo.Url);
        if (string.IsNullOrWhiteSpace(videoId)) return false;

        var savedLibraryVideo = _library.SelectMany(folder => folder.Videos)
            .FirstOrDefault(video => !video.IsOffline && video.VideoId == videoId);
        if (savedLibraryVideo is not null && HasUsableSavedCues(savedLibraryVideo.Cues))
            return true;

        var archived = _permanentLyrics?.Find(videoId, _currentVideo.Url);
        return archived is not null && HasUsableSavedCues(archived.Cues);
    }

    private void UpdateLyricsEditorAvailability()
    {
        var synchronized = CurrentVideoHasSavedSynchronization();
        var reviewMode = SavedLyricsReviewModeActiveForCurrentVideo;
        var editorLocked = synchronized && !reviewMode;
        if (ManualLyricsBox is not null) ManualLyricsBox.IsReadOnly = editorLocked;
        if (MusicTrackBox is not null) MusicTrackBox.IsReadOnly = editorLocked;
        if (MusicArtistBox is not null) MusicArtistBox.IsReadOnly = editorLocked;
        if (MusicComposerBox is not null) MusicComposerBox.IsReadOnly = editorLocked;
        if (LyricsTrackNameBox is not null) LyricsTrackNameBox.IsReadOnly = editorLocked;
        if (LyricsArtistNameBox is not null) LyricsArtistNameBox.IsReadOnly = editorLocked;
        if (LyricsComposerNameBox is not null) LyricsComposerNameBox.IsReadOnly = editorLocked;
        if (LyricsTextEditPanel is not null) LyricsTextEditPanel.IsEnabled = !editorLocked;
        if (LyricsSearchImportPanel is not null) LyricsSearchImportPanel.IsEnabled = !editorLocked;
        if (LyricsQuickSearchButton is not null) LyricsQuickSearchButton.IsEnabled = !editorLocked;
        if (LyricsFixNamesButton is not null) LyricsFixNamesButton.IsEnabled = !editorLocked;
        if (LyricsMoreSourcesButton is not null) LyricsMoreSourcesButton.IsEnabled = !editorLocked;
        if (LyricsRepeatOccurrenceButton is not null) LyricsRepeatOccurrenceButton.IsEnabled = !editorLocked;
        if (LyricsMoveUpButton is not null) LyricsMoveUpButton.IsEnabled = !editorLocked;
        if (LyricsMoveDownButton is not null) LyricsMoveDownButton.IsEnabled = !editorLocked;
        if (LyricsBuildEmptyStateButton is not null) LyricsBuildEmptyStateButton.IsEnabled = !editorLocked;

        if (LyricsEditorStatus is not null)
        {
            if (CurrentRecordingLyricsHeld)
                LyricsEditorStatus.Text = RecordingLyricsHoldStore.ReviewMessage + " Corrija e salve o cadastro; depois libere explicitamente pelo menu IA.";
            else if (SavedLyricsOptOutActiveForCurrentVideo)
                LyricsEditorStatus.Text = "Sincronização salva desmarcada somente nesta sessão. A ficha original está preservada; você pode buscar outra versão.";
            else if (synchronized && reviewMode)
                LyricsEditorStatus.Text = _catalogPlaybackVideoId == _currentVideo?.VideoId
                    ? "CONFERÊNCIA ATIVA · sincronização reconhecida do catálogo em rascunho. O Ao Vivo continua usando os tempos atuais até Salvar cadastro."
                    : "CONFERÊNCIA ATIVA · edição em rascunho. O Ao Vivo continua usando a sincronização salva até Salvar cadastro.";
            else if (synchronized)
                LyricsEditorStatus.Text = _catalogPlaybackVideoId == _currentVideo?.VideoId
                    ? "Sincronização do catálogo carregada automaticamente no Ao Vivo. Marque Conferir / editar se esta versão precisar de correção."
                    : "Esta faixa já tem letra sincronizada salva. O Ao Vivo usa essa versão automaticamente; edição e busca ficam protegidas.";
            else if (!string.IsNullOrWhiteSpace(_currentVideo?.SyncReviewMessage))
                LyricsEditorStatus.Text = _currentVideo.SyncReviewMessage;
            else if (LyricsEditorStatus.Text.StartsWith("Esta faixa já tem letra sincronizada", StringComparison.Ordinal))
                LyricsEditorStatus.Text = "Esta música ainda não tem sincronização salva. Pesquise ou cole a letra para montar os blocos.";
        }
        UpdateLyricsSaveState();
        UpdateSavedLyricsToggleForCurrentVideo();
    }

    private bool StageLyricsCatalogResult(string track, string artist, string fullLyrics, IEnumerable<LyricCue> cues,
        string? composer = null, string? copyrightNotice = null, string? ccliSongNumber = null)
    {
        if (_currentVideo is null) return false;
        if (CurrentVideoHasSavedSynchronization() && !SavedLyricsReviewModeActiveForCurrentVideo)
        {
            StatusText.Text = "Esta gravação já possui letra sincronizada salva. Ela será usada automaticamente ao tocar; o cadastro existente não será substituído por uma busca.";
            UpdateLyricsEditorAvailability();
            return false;
        }
        if (_lyricsEditorHasUnsavedChanges)
        {
            // Não interrompe o Ao Vivo nem pede para substituir o cadastro.
            // O rascunho fica isolado pelo VideoId e poderá ser retomado nesta mesma gravação.
            StoreLyricsEditorSessionBeforeMediaTransition();
            StatusText.Text = "Seu rascunho do Cadastro de Letras foi preservado. A letra encontrada não substituiu a edição pendente; salve ou cancele o rascunho quando decidir. A reprodução ao vivo continua usando apenas os tempos salvos.";
            LyricsEditorStatus.Text = "RASCUNHO PRESERVADO · a busca não substituiu sua edição.";
            return false;
        }

        if (_liveRecognition is not null)
            _ = StopAutoRecognitionAsync(savePartial: false);

        var stagedCues = (cues ?? Enumerable.Empty<LyricCue>())
            .Select(CloneLyricCue)
            .OrderBy(cue => cue.Seconds)
            .ToList();
        var text = string.IsNullOrWhiteSpace(fullLyrics)
            ? string.Join(Environment.NewLine, stagedCues.Select(cue => cue.Text))
            : fullLyrics.Trim();
        var resolvedTrack = string.IsNullOrWhiteSpace(track) ? MusicTrackBox.Text.Trim() : track.Trim();
        var resolvedArtist = string.IsNullOrWhiteSpace(artist) ? MusicArtistBox.Text.Trim() : artist.Trim();
        var resolvedComposer = string.IsNullOrWhiteSpace(composer) ? MusicComposerBox.Text.Trim() : composer.Trim();
        var resolvedCopyright = copyrightNotice ?? _lyricsEditorDraft?.CopyrightNotice ?? _currentVideo.CopyrightNotice;
        var resolvedCcliNumber = ccliSongNumber ?? _lyricsEditorDraft?.CcliSongNumber ?? _currentVideo.CcliSongNumber;

        var wasLoading = _lyricsEditorLoadingDraft;
        _lyricsEditorLoadingDraft = true;
        try
        {
            MusicTrackBox.Text = resolvedTrack;
            MusicComposerBox.Text = resolvedComposer;
            MusicArtistBox.Text = resolvedArtist;
            ManualLyricsBox.Text = text;
        }
        finally { _lyricsEditorLoadingDraft = wasLoading; }

        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is null) return false;
        _lyricsEditorDraft.TrackName = resolvedTrack;
        _lyricsEditorDraft.Composer = resolvedComposer;
        _lyricsEditorDraft.Artist = resolvedArtist;
        _lyricsEditorDraft.CopyrightNotice = resolvedCopyright;
        _lyricsEditorDraft.CcliSongNumber = resolvedCcliNumber;
        _lyricsEditorDraft.FullLyrics = text;
        _lyricsStructureDraft = LyricsStructureAnalyzer.Analyze(text);
        _lyricsEditorDraft.Sections = CloneLyricsSections(_lyricsStructureDraft.Sections);
        _lyricsEditorDraft.ExecutionOrder = _lyricsStructureDraft.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
        {
            SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
            OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
            LineOrder = item.LineOrder.ToList()
        }).ToList();
        _lyricsEditorDraft.TimelineAdjustments.Clear();
        _lyricsEditorDraft.Cues = stagedCues.Select(CloneLyricCue).ToList();

        _manualDraftCues.Clear();
        _manualDraftCues.AddRange(stagedCues.Select(CloneLyricCue));
        _manualDraftCuesPendingSave = stagedCues.Count > 0;
        BuildLyricsCards_Click(this, new RoutedEventArgs());
        ApplyDraftCueTimesToCards(stagedCues);
        SetLyricsEditorDirty(stagedCues.Count > 0
            ? $"Resultado da pesquisa preparado com {stagedCues.Count} frases no rascunho. Ainda não foi salvo."
            : "Texto da pesquisa preparado no rascunho. Confira e use Salvar cadastro para gravar.");
        WorkspaceTabs.SelectedItem = ManualSyncTab;
        return true;
    }

    private void UpdateLyricsSaveState()
    {
        if (LyricsSaveStateText is not null)
            LyricsSaveStateText.Text = _lyricsEditorHasUnsavedChanges
                ? "ALTERAÇÕES NÃO SALVAS"
                : CurrentVideoHasSavedSynchronization() ? "SINCRONIZAÇÃO SALVA · SOMENTE LEITURA" : "SALVAMENTO MANUAL";
        var editorLocked = CurrentVideoHasSavedSynchronization() && !SavedLyricsReviewModeActiveForCurrentVideo;
        if (SavedLyricsReviewModeActiveForCurrentVideo && !_lyricsEditorHasUnsavedChanges && LyricsSaveStateText is not null)
            LyricsSaveStateText.Text = "CONFERÊNCIA · RASCUNHO";
        if (CancelLyricsEditButton is not null)
            CancelLyricsEditButton.IsEnabled = !editorLocked && _lyricsEditorHasUnsavedChanges;
        if (LyricsSaveButton is not null)
            LyricsSaveButton.IsEnabled = !editorLocked && _currentVideo is not null;
    }

    private void CancelLyricsEdit_Click(object sender, RoutedEventArgs e)
    {
        if (!_lyricsEditorHasUnsavedChanges) return;
        var choice = System.Windows.MessageBox.Show(
            this,
            "Descartar todas as alterações ainda não salvas desta música?\n\n" +
            "Sim: cancelar a edição e restaurar o último cadastro salvo.\n" +
            "Não: continuar editando.",
            "Cancelar edição — Cadastro de Letras",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (choice != MessageBoxResult.Yes) return;

        DiscardLyricsEditorDraft();
        var activeIndex = FindActiveCue(GetPlaybackSeconds());
        _lastAutomaticCue = activeIndex;
        if (activeIndex >= 0) PublishCueBlock(activeIndex);
        else PublishProjectionOnly("");
        StatusText.Text = "Edição cancelada. A versão salva foi restaurada sem gravar as alterações descartadas.";
    }

    private static LyricCue CloneEditorSessionCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds,
        Text = cue.Text,
        SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex,
        SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence,
        NeedsReview = cue.NeedsReview,
        IsManual = cue.IsManual
    };

    private static LyricsEditorDraft CloneEditorSessionDraft(LyricsEditorDraft source) => new()
    {
        TrackName = source.TrackName,
        Composer = source.Composer,
        CopyrightNotice = source.CopyrightNotice,
        CcliSongNumber = source.CcliSongNumber,
        Artist = source.Artist,
        FullLyrics = source.FullLyrics,
        Cues = source.Cues.Select(CloneEditorSessionCue).ToList(),
        Sections = CloneLyricsSections(source.Sections),
        ExecutionOrder = CloneLyricsExecutionOrder(source.ExecutionOrder),
        TimelineAdjustments = CloneLyricsTimelineAdjustments(source.TimelineAdjustments)
    };

    private static string LyricsEditorSessionKey(LibraryVideo video) =>
        video.IsOffline
            ? "file:" + (video.LocalPath ?? video.VideoId)
            : "youtube:" + (video.VideoId ?? video.Url);

    private void StoreLyricsEditorSessionBeforeMediaTransition()
    {
        if (_currentVideo is null || !_lyricsEditorHasUnsavedChanges) return;
        CaptureLyricsEditorDraftBeforeMediaTransition();
        if (_lyricsEditorDraft is null) return;

        var key = LyricsEditorSessionKey(_currentVideo);
        _lyricsEditorSessions[key] = new LyricsEditorSessionSnapshot
        {
            Draft = CloneEditorSessionDraft(_lyricsEditorDraft),
            IsDirty = _lyricsEditorHasUnsavedChanges,
            LegacyCueDraftPendingSave = _legacyCueDraftPendingSave,
            ManualDraftCuesPendingSave = _manualDraftCuesPendingSave,
            ManualDraftActive = _manualDraftActive,
            ManualDraftIndex = _manualDraftIndex,
            ManualDraftLines = _manualDraftLines.ToList(),
            ManualDraftCues = _manualDraftCues.Select(CloneEditorSessionCue).ToList(),
            SelectedCardIndex = LyricsLineCardsList?.SelectedIndex ?? -1
        };
    }

    private bool RestoreLyricsEditorSessionForCurrentVideo()
    {
        if (_currentVideo is null ||
            !_lyricsEditorSessions.TryGetValue(LyricsEditorSessionKey(_currentVideo), out var session))
            return false;

        _lyricsEditorDraft = CloneEditorSessionDraft(session.Draft);
        _lyricsTimelineDraftOwner = _currentVideo;
        _legacyCueDraftPendingSave = session.LegacyCueDraftPendingSave;
        _manualDraftCuesPendingSave = session.ManualDraftCuesPendingSave;
        _manualDraftActive = session.ManualDraftActive;
        _manualDraftIndex = session.ManualDraftIndex;
        _manualDraftLines.Clear();
        _manualDraftLines.AddRange(session.ManualDraftLines);
        _manualDraftCues.Clear();
        _manualDraftCues.AddRange(session.ManualDraftCues.Select(CloneEditorSessionCue));
        _manualDraftProjectionActive = false;

        var wasLoading = _lyricsEditorLoadingDraft;
        _lyricsEditorLoadingDraft = true;
        try
        {
            MusicTrackBox.Text = _lyricsEditorDraft.TrackName;
            MusicComposerBox.Text = _lyricsEditorDraft.Composer;
            MusicArtistBox.Text = _lyricsEditorDraft.Artist;
            ManualLyricsBox.Text = _lyricsEditorDraft.FullLyrics;
            _lyricsStructureDraft = string.IsNullOrWhiteSpace(ManualLyricsBox.Text)
                ? null
                : LyricsStructureAnalyzer.Analyze(ManualLyricsBox.Text);
            if (!string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            {
                BuildLyricsCards_Click(this, new RoutedEventArgs());
                ApplyDraftCueTimesToCards(_lyricsEditorDraft.Cues);
            }
            var selected = session.SelectedCardIndex;
            LyricsLineCardsList.SelectedIndex = selected >= 0 && selected < _lyricsEditorCards.Count
                ? selected
                : (_lyricsEditorCards.Count > 0 ? 0 : -1);
        }
        finally
        {
            _lyricsEditorLoadingDraft = wasLoading;
        }

        _lyricsEditorHasUnsavedChanges = session.IsDirty;
        _manualProjectionMode = false;
        UpdateLyricsEditorAvailability();
        _manualCueIndex = -1;
        UpdateLyricsSelectedBlockLabel();
        UpdateLyricsCardsEmptyState();
        UpdateLyricsSaveState();
        LyricsEditorStatus.Text = "Rascunho desta música restaurado. A projeção ao vivo continua usando somente a sincronização salva.";
        ManualSyncProgressText.Text = "Edição pendente restaurada sem interferir na reprodução. Salve quando terminar a revisão.";
        return true;
    }

    private void ResetLyricsEditorDraftFromCurrentVideo()
    {
        _lyricsEditorDraft = _currentVideo is null ? null : LyricsEditorDraft.From(_currentVideo);
        _lyricsTimelineDraftOwner = _currentVideo;
        _lyricsEditorHasUnsavedChanges = false;
        _legacyCueDraftPendingSave = false;
        _manualDraftCuesPendingSave = false;
        _manualDraftProjectionActive = false;
        _manualDraftCues.Clear();
        UpdateLyricsEditorAvailability();
    }

    private void EnsureLyricsEditorDraft()
    {
        if (_currentVideo is null) return;
        if (_lyricsEditorDraft is null)
            ResetLyricsEditorDraftFromCurrentVideo();
        _lyricsTimelineDraftOwner ??= _currentVideo;
    }

    private void SetLyricsEditorDirty(string reason)
    {
        if (_lyricsEditorLoadingDraft || _currentVideo is null) return;
        EnsureLyricsEditorDraft();
        _legacyCueDraftPendingSave = false;
        _lyricsEditorHasUnsavedChanges = true;
        UpdateLyricsSaveState();
        UpdateSavedLyricsToggleForCurrentVideo();
        if (!string.IsNullOrWhiteSpace(reason) && LyricsEditorStatus is not null)
            LyricsEditorStatus.Text = reason;
    }

    private void ManualLyricsBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_lyricsEditorLoadingDraft) return;
        SetLyricsEditorDirty("Texto da letra alterado. As mudanças ainda não foram salvas.");

        _lyricsCardsBuildTimer?.Stop();
        var source = ManualLyricsBox.Text;
        if (string.IsNullOrWhiteSpace(source))
        {
            _lyricsCardsNeedRebuild = false;
            _lyricsStructureDraft = null;
            _lyricsCardsNeedRebuild = false;
            _lyricsEditorBuiltFromText = "";
            _lyricsEditorCards.Clear();
            LyricsLineCardsList.SelectedIndex = -1;
            ProjectionPreviewText.Text = "Aguardando uma frase sincronizada...";
            NextProjectionPreviewText.Text = "Próxima: —";
            ManualCurrentLineText.Text = "Cole a letra para gerar os cartões.";
            LyricsBlocksCountText.Text = "Nenhum bloco ainda.";
            LyricsEditorStatus.Text = "Cole a letra. Os cartões serão montados automaticamente.";
            UpdateLyricsSelectedBlockLabel();
            UpdateLyricsCardsEmptyState();
            return;
        }

        _lyricsCardsNeedRebuild = true;
        LyricsBlocksCountText.Text = "Atualizando cartões automaticamente…";
        LyricsEditorStatus.Text = "A sequência anterior ficará desatualizada até esta montagem terminar. Salvar também força a atualização.";
        _lyricsCardsBuildTimer?.Start();
    }

    private void DiscardLyricsEditorDraft()
    {
        if (_currentVideo is not null)
            _lyricsEditorSessions.Remove(LyricsEditorSessionKey(_currentVideo));
        if (_liveRecognition is not null)
            _ = StopAutoRecognitionAsync(savePartial: false);
        _manualDraftActive = false;
        _manualDraftLines.Clear();
        _manualDraftCues.Clear();
        _manualDraftIndex = 0;
        _manualDraftCuesPendingSave = false;
        _manualDraftProjectionActive = false;
        _savedLyricsReviewVideoId = "";
        ResetLyricsEditorDraftFromCurrentVideo();
        if (_currentVideo is null) return;

        var wasLoading = _lyricsEditorLoadingDraft;
        _lyricsEditorLoadingDraft = true;
        try
        {
            MusicTrackBox.Text = _currentVideo.TrackName;
            MusicComposerBox.Text = _currentVideo.Composer;
            MusicArtistBox.Text = _currentVideo.Artist;
            ManualLyricsBox.Text = _currentVideo.FullLyrics;
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(_currentVideo.Cues));
            RefreshCueList();
            ReloadLyricsCardsFromCurrentVideo();
        }
        finally { _lyricsEditorLoadingDraft = wasLoading; }
        StatusText.Text = "Alterações do Cadastro de Letras descartadas. A versão salva foi restaurada.";
        UpdateLyricsSaveState();
    }

    private void ApplyDraftCueTimesToCards(IReadOnlyList<LyricCue> cues)
    {
        if (cues.Count == 0 || _lyricsEditorCards.Count == 0) return;
        var used = new HashSet<int>();
        foreach (var card in _lyricsEditorCards)
        {
            var firstLine = card.Text
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()?.Trim() ?? "";
            var cueIndex = Enumerable.Range(0, cues.Count).FirstOrDefault(index =>
                !used.Contains(index) &&
                (string.Equals(cues[index].Text.Trim(), firstLine, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(cues[index].Text.Trim(), card.Text.Trim(), StringComparison.OrdinalIgnoreCase)), -1);
            if (cueIndex < 0) continue;
            used.Add(cueIndex);
            var cue = cues[cueIndex];
            card.Seconds = cue.Seconds;
            card.Confidence = cue.Confidence;
            card.NeedsReview = cue.NeedsReview;
            card.IsManual = cue.IsManual;
        }
    }

    private void SyncLyricsProjectionModeControl()
    {
        if (AutoLyricsProjectionToggle is null) return;
        _updatingLyricsProjectionToggle = true;
        try { AutoLyricsProjectionToggle.IsChecked = !_manualProjectionMode; }
        finally { _updatingLyricsProjectionToggle = false; }
    }

    private void LyricsProjectionMode_Checked(object sender, RoutedEventArgs e)
    {
        if (!_lyricsProjectionUiReady || _updatingLyricsProjectionToggle) return;
        _manualProjectionMode = false;
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        if (_cues.Count > 0)
        {
            var activeIndex = FindActiveCue(GetPlaybackSeconds());
            _lastAutomaticCue = activeIndex;
            if (activeIndex >= 0) PublishCueBlock(activeIndex);
            StatusText.Text = "Modo automático seguindo a sincronização salva. O Ao Vivo não precisa reconhecer nem cadastrar novamente esta letra.";
            return;
        }

        if (_lyricsEditorHasUnsavedChanges)
        {
            _autoSyncPending = false;
            StatusText.Text = _cues.Count > 0
                ? "Modo automático alinhado somente aos tempos salvos. O rascunho do Cadastro permanece suspenso e não altera a projeção ao vivo."
                : "Há um rascunho não salvo no Cadastro. Ele permanece isolado; salve o cadastro antes de usá-lo no reconhecimento ao vivo.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(ManualLyricsBox.Text) &&
            (_cues.Count == 0 || _lyricsEditorCards.Any(card => !card.Seconds.HasValue)))
        {
            if (_lyricsEditorCards.Count == 0)
                BuildLyricsCards_Click(this, new RoutedEventArgs());
            if (_isLocalAudioPlaying || _lastPlayerState == 1)
            {
                _ = StartAutoRecognitionAsync();
                StatusText.Text = "Modo automático: reconhecendo a voz e sincronizando os blocos durante a reprodução.";
            }
            else
            {
                _autoSyncPending = true;
                StatusText.Text = "Modo automático preparado. A sincronização começa quando a música tocar.";
            }
        }
        else
        {
            StatusText.Text = "Modo automático ativado e alinhado aos tempos já salvos.";
        }
    }

    private void SetLyricsManualMode_Click(object sender, RoutedEventArgs e)
    {
        if (AutoLyricsProjectionToggle is not null)
            AutoLyricsProjectionToggle.IsChecked = false;
        else
            _manualProjectionMode = true;
        StatusText.Text = "Modo manual ativado. Selecione um cartão para projetá-lo.";
    }

    private async void LyricsProjectionMode_Unchecked(object sender, RoutedEventArgs e)
    {
        if (!_lyricsProjectionUiReady || _updatingLyricsProjectionToggle) return;
        _manualProjectionMode = true;
        _manualCueIndex = -1;
        if (_liveRecognition is not null)
            await StopAutoRecognitionAsync(savePartial: false);
        StatusText.Text = "Modo manual ativado. Clique em um bloco para projetá-lo; ↑/↓ mudam a seleção e Enter projeta.";
    }

    private void SetLyricsAutomaticMode_Click(object sender, RoutedEventArgs e)
    {
        if (AutoLyricsProjectionToggle is not null)
            AutoLyricsProjectionToggle.IsChecked = true;
        else
            LyricsProjectionMode_Checked(this, new RoutedEventArgs());
    }

    private void ProjectSelectedLyricsEditorCard()
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard card)
        {
            StatusText.Text = "Selecione um bloco de letra para projetar.";
            return;
        }
        ProjectLyricsEditorCard(card);
    }

    private void ProjectSelectedLyricsCard_Click(object sender, RoutedEventArgs e)
    {
        ProjectSelectedLyricsEditorCard();
    }

    private void ClearLyricsProjection_Click(object sender, RoutedEventArgs e)
    {
        if (_tapActive)
        {
            StatusText.Text = "Conclua ou cancele a marcação por toque antes de limpar a projeção.";
            return;
        }

        _manualProjectionMode = true;
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        PublishProjectionOnly("");
        if (_projection is { IsVisible: true }) _projection.ShowLyric("");
        if (_holyricsEnabled && _holyrics.IsConfigured)
            _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());
        StatusText.Text = "Projeção limpa. A música continua tocando; selecione outro bloco ou use Voltar ao automático.";
    }

    private void ProjectLyricsEditorCard(LyricsEditorCard card)
    {
        var text = card.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        _manualProjectionMode = true;
        _manualCueIndex = -1;
        SyncLyricsProjectionModeControl();
        if (_liveRecognition is not null)
            _ = StopAutoRecognitionAsync(savePartial: false);

        PublishLyric(text);
        var index = _lyricsEditorCards.IndexOf(card);
        var nextIndex = LyricsNavigation.WrapIndex(index, 1, _lyricsEditorCards.Count);
        NextProjectionPreviewText.Text = nextIndex >= 0
            ? "Próximo bloco: " + _lyricsEditorCards[nextIndex].Text
            : "Próximo bloco: —";
        ManualCurrentLineText.Text = text;
        StatusText.Text = $"Bloco {index + 1} de {_lyricsEditorCards.Count} projetado manualmente. A música continua no mesmo ponto.";
    }

    private void NavigateLyricsEditorBlock(int direction)
    {
        if (_lyricsEditorCards.Count == 0)
        {
            StatusText.Text = "Monte os blocos da letra antes de navegar.";
            return;
        }

        var current = LyricsLineCardsList.SelectedIndex;
        var next = LyricsNavigation.WrapIndex(current, direction, _lyricsEditorCards.Count);
        LyricsLineCardsList.SelectedIndex = next;
        LyricsLineCardsList.ScrollIntoView(LyricsLineCardsList.SelectedItem);
        LyricsLineCardsList.Focus();
        Keyboard.Focus(LyricsLineCardsList);
        UpdateLyricsSelectedBlockLabel();
        if (LyricsLineCardsList.SelectedItem is LyricsEditorCard card &&
            !string.Equals(_currentProjectedLyric, card.Text, StringComparison.Ordinal))
            ProjectLyricsEditorCard(card);
    }

    private void NavigateLyricsEditorPrevious_Click(object sender, RoutedEventArgs e) => NavigateLyricsEditorBlock(-1);

    private void NavigateLyricsEditorNext_Click(object sender, RoutedEventArgs e) => NavigateLyricsEditorBlock(1);

    private void SearchLyricsForCurrentTrack_Click(object sender, RoutedEventArgs e)
    {
        // Busca principal sempre utiliza os dois campos que permanecem visíveis: título e intérprete.
        if (LyricsCatalogSearchBox is not null)
            LyricsCatalogSearchBox.Clear();
        SearchLyricsCatalog_Click(sender, e);
    }

    private void LyricsLineCardsList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _lyricsCardMousePressed = true;
        LyricsLineCardsList.Focus();
    }

    private void LyricsLineCardsList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var wasPressed = _lyricsCardMousePressed;
        _lyricsCardMousePressed = false;
        if (!wasPressed) return;

        var source = e.OriginalSource as DependencyObject;
        if (FindLyricsVisualAncestor<System.Windows.Controls.Primitives.ButtonBase>(source) is not null)
            return; // O botão de marcação mantém sua ação sem projetar por acidente.

        var container = FindLyricsVisualAncestor<ListBoxItem>(source);
        if (container?.DataContext is LyricsEditorCard card)
        {
            LyricsLineCardsList.SelectedItem = card;
            LyricsLineCardsList.ScrollIntoView(card);
            LyricsLineCardsList.Focus();
            Keyboard.Focus(LyricsLineCardsList);
            if (!string.Equals(_currentProjectedLyric, card.Text, StringComparison.Ordinal))
                ProjectLyricsEditorCard(card);
        }
    }

    private static T? FindLyricsVisualAncestor<T>(DependencyObject? source) where T : DependencyObject
    {
        while (source is not null)
        {
            if (source is T match) return match;
            if (source is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D)
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);
            else
                source = LogicalTreeHelper.GetParent(source);
        }
        return null;
    }

    private void BuildLyricsCards_Click(object sender, RoutedEventArgs e)
    {
        _lyricsCardsBuildTimer?.Stop();
        var source = ManualLyricsBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(source))
        {
            _lyricsEditorBuiltFromText = "";
            _lyricsEditorCards.Clear();
            LyricsLineCardsList.SelectedIndex = -1;
            ProjectionPreviewText.Text = "Aguardando uma frase sincronizada...";
            NextProjectionPreviewText.Text = "Próxima: —";
            LyricsEditorStatus.Text = "Cole a letra para gerar os cartões.";
            LyricsBlocksCountText.Text = "Nenhum bloco ainda.";
            ManualCurrentLineText.Text = "Nenhuma linha disponível.";
            UpdateLyricsSelectedBlockLabel();
            UpdateLyricsCardsEmptyState();
            StatusText.Text = "Cole ou digite a letra completa antes de criar os cartões.";
            ManualLyricsBox.Focus();
            return;
        }

        _lyricsStructureDraft = LyricsStructureAnalyzer.Analyze(source);
        _lyricsEditorCards.Clear();
        _lyricsEditorUndo.Clear();
        EnsureLyricsEditorDraft();

        var definitions = LyricsCardSequenceBuilder.Build(
            _lyricsStructureDraft,
            _lyricsEditorDraft?.ExecutionOrder,
            _currentVideo?.ExecutionOrder.Count,
            _maxProjectionLines);
        foreach (var definition in definitions)
        {
            _lyricsEditorCards.Add(new LyricsEditorCard
            {
                SectionId = definition.SectionId,
                SectionLabel = definition.SectionLabel,
                Text = definition.Text,
                SourceLineIndex = definition.SourceLineIndex,
                SourceLineCount = definition.SourceLineCount,
                SourceBlockIndex = definition.SourceBlockIndex,
                OccurrenceIndex = definition.OccurrenceIndex,
                IsRepeat = definition.IsRepeat,
                NeedsReview = definition.NeedsReview
            });
        }

        _lyricsEditorBuiltFromText = source;
        _lyricsCardsNeedRebuild = false;
        LyricsEditorStatus.Text = _lyricsEditorCards.Count > 0
            ? $"{_lyricsEditorCards.Count} cartões selecionáveis · {_lyricsStructureDraft.Sections.Count} blocos-fonte."
            : "Não foi possível dividir o texto em blocos. Separe as estrofes com uma linha em branco e tente novamente.";
        LyricsBlocksCountText.Text = _lyricsEditorCards.Count > 0
            ? $"{_lyricsEditorCards.Count} cartões · {_lyricsStructureDraft.Sections.Count} seções"
            : "Nenhum cartão criado — revise as separações do texto.";
        ManualSyncProgressText.Text = _lyricsEditorCards.Count > 0
            ? "Cartões montados. Clique em um deles ou use as setas. Em modo Manual, selecionar projeta."
            : "Use linhas em branco para separar as partes da música; os cartões são montados automaticamente.";
        ManualCurrentLineText.Text = _lyricsEditorCards.FirstOrDefault()?.Text ?? "Nenhuma linha disponível.";
        LyricsLineCardsList.SelectedIndex = _lyricsEditorCards.Count > 0 ? 0 : -1;
        if (_lyricsEditorCards.Count > 0)
            LyricsLineCardsList.ScrollIntoView(LyricsLineCardsList.SelectedItem);
        else
        {
            ProjectionPreviewText.Text = "Nenhuma parte da letra foi reconhecida.";
            NextProjectionPreviewText.Text = "Próxima: —";
        }
        UpdateLyricsSelectedBlockLabel();
        UpdateLyricsCardsEmptyState();
        ApplySavedCueTimesToCards();
        ApplyStoredTimelineAdjustmentsToCards();
        if (!_lyricsEditorLoadingDraft)
            SetLyricsEditorDirty("Cartões atualizados no rascunho. Clique em Salvar cadastro para gravar.");
        StatusText.Text = _lyricsEditorCards.Count > 0
            ? $"Letra organizada automaticamente em {_lyricsEditorCards.Count} cartões. Repetições continuam ligadas ao mesmo texto-fonte."
            : "A letra foi lida, mas não gerou cartões. Confira a separação das estrofes e o estado do cadastro.";
    }

    private void ReloadLyricsCardsFromCurrentVideo()
    {
        if (_currentVideo is null)
        {
            _lyricsEditorCards.Clear();
            _lyricsStructureDraft = null;
            ResetLyricsEditorDraftFromCurrentVideo();
            return;
        }

        // A sessão já foi guardada/restaurada pela chave exata do vídeo.
        // Nunca mantenha o rascunho de outra gravação por semelhança de título/intérprete.

        ResetLyricsEditorDraftFromCurrentVideo();
        var wasLoading = _lyricsEditorLoadingDraft;
        _lyricsEditorLoadingDraft = true;
        try
        {
            if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
                ManualLyricsBox.Text = _currentVideo.FullLyrics ?? "";

            if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            {
                _lyricsEditorCards.Clear();
                _lyricsStructureDraft = null;
                LyricsEditorStatus.Text = "Esta música ainda não tem letra. Pesquise ou cole a letra para criar os cartões.";
                return;
            }

            BuildLyricsCards_Click(this, new RoutedEventArgs());
        }
        finally
        {
            _lyricsEditorLoadingDraft = wasLoading;
            UpdateLyricsSaveState();
        }
    }

    private void ApplySavedCueTimesToCards()
    {
        var savedCues = _lyricsEditorDraft?.Cues ?? _currentVideo?.Cues;
        if (savedCues is null || savedCues.Count == 0 || _lyricsEditorCards.Count == 0) return;
        var used = new HashSet<LyricCue>();
        foreach (var card in _lyricsEditorCards)
        {
            var cue = savedCues.FirstOrDefault(item =>
                !used.Contains(item) &&
                !string.IsNullOrWhiteSpace(item.SectionId) &&
                item.SectionId == card.SectionId &&
                item.OccurrenceIndex == card.OccurrenceIndex &&
                item.SourceLineIndex == card.SourceLineIndex);
            cue ??= savedCues.FirstOrDefault(item =>
                !used.Contains(item) &&
                (string.Equals(item.Text.Trim(), card.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(item.Text.Trim(), card.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim(), StringComparison.OrdinalIgnoreCase)));
            if (cue is null) continue;

            used.Add(cue);
            card.Seconds = cue.Seconds;
            card.Confidence = cue.Confidence;
            card.NeedsReview = cue.NeedsReview;
            card.IsManual = cue.IsManual;
        }
    }

    private void LyricsLineCardsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard card)
        {
            UpdateLyricsSelectedBlockLabel();
            return;
        }
        if (CurrentRecordingLyricsHeld)
        {
            PublishProjectionOnly("");
            ManualCurrentLineText.Text = card.Text;
            UpdateLyricsSelectedBlockLabel();
            UpdateLyricsTimelineSliderForSelection(card);
            return;
        }
        ProjectionPreviewText.Text = card.Text;
        var nextIndex = LyricsLineCardsList.SelectedIndex + 1;
        NextProjectionPreviewText.Text = nextIndex >= 0 && nextIndex < _lyricsEditorCards.Count
            ? "Próximo bloco: " + _lyricsEditorCards[nextIndex].Text
            : "Fim da sequência cadastrada.";
        ManualCurrentLineText.Text = card.Text;
        UpdateLyricsSelectedBlockLabel();
        UpdateLyricsTimelineSliderForSelection(card);
    }

    private void UpdateLyricsSelectedBlockLabel()
    {
        if (LyricsSelectedBlockText is null) return;
        if (LyricsLineCardsList?.SelectedItem is not LyricsEditorCard selected)
        {
            LyricsSelectedBlockText.Text = "SELECIONE UM BLOCO";
            return;
        }

        var index = LyricsLineCardsList.SelectedIndex + 1;
        LyricsSelectedBlockText.Text = $"BLOCO {index:00}/{_lyricsEditorCards.Count:00} · {selected.SectionLabel}";
    }

    private void UpdateLyricsTimelineSliderForSelection(LyricsEditorCard? card)
    {
        if (TimelineAdjustmentSlider is null || TimelinePreviewReadout is null) return;

        var duration = _playerDurationSeconds;
        if (_isLocalAudioPlaying && LocalAudioPlayer.NaturalDuration.HasTimeSpan)
            duration = LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;

        var lastMarked = _lyricsEditorCards
            .Where(item => item.Seconds.HasValue)
            .Select(item => item.Seconds!.Value)
            .DefaultIfEmpty(0)
            .Max();

        var maximum = Math.Max(60, Math.Max(duration, lastMarked + 5));
        _updatingLyricsTimelineSlider = true;
        try
        {
            TimelineAdjustmentSlider.Minimum = 0;
            TimelineAdjustmentSlider.Maximum = maximum;
            TimelineAdjustmentSlider.Value = card?.Seconds.HasValue == true
                ? Math.Clamp(card.Seconds.Value, 0, maximum)
                : 0;
            TimelineAdjustmentSlider.IsEnabled = card?.Seconds.HasValue == true;
            TimelineAdjustmentCurrentLabel.Text = card?.Seconds.HasValue == true
                ? FormatLyricsTimelineTime(card.Seconds.Value)
                : "--:--";
            TimelineAdjustmentStartLabel.Text = "00:00";
            TimelineAdjustmentEndLabel.Text = FormatLyricsTimelineTime(maximum);
            TimelineAdjustmentApplyButton.IsEnabled = false;
            TimelineAdjustmentCancelButton.IsEnabled = false;
        }
        finally
        {
            _updatingLyricsTimelineSlider = false;
        }

        if (card?.Seconds.HasValue != true)
            TimelinePreviewReadout.Text = "Marque esta frase primeiro para ajustar seu ponto na linha do tempo.";
        else
            TimelinePreviewReadout.Text = $"Ponto salvo: {FormatLyricsTimelineTime(card.Seconds.Value)}. Arraste o marcador ou use ← / → para simular o ajuste.";
    }

    private static string FormatLyricsTimelineTime(double seconds) =>
        TimeSpan.FromSeconds(Math.Max(0, seconds)).ToString(@"mm\:ss\.f");

    private void TimelineAdjustmentSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updatingLyricsTimelineSlider) return;
        UpdateLyricsTimelinePreview();
    }

    private void TimelineAdjustmentSlider_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (sender is not Slider slider || !slider.IsEnabled) return;

        var step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 0.5 : 0.1;
        if (e.Key == Key.Left)
        {
            slider.Value = Math.Max(slider.Minimum, slider.Value - step);
            e.Handled = true;
        }
        else if (e.Key == Key.Right)
        {
            slider.Value = Math.Min(slider.Maximum, slider.Value + step);
            e.Handled = true;
        }
        else if (e.Key == Key.PageDown)
        {
            slider.Value = Math.Max(slider.Minimum, slider.Value - 1.0);
            e.Handled = true;
        }
        else if (e.Key == Key.PageUp)
        {
            slider.Value = Math.Min(slider.Maximum, slider.Value + 1.0);
            e.Handled = true;
        }
    }

    private void UpdateLyricsTimelinePreview()
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected || !selected.Seconds.HasValue)
        {
            TimelineAdjustmentApplyButton.IsEnabled = false;
            TimelineAdjustmentCancelButton.IsEnabled = false;
            TimelineAdjustmentCurrentLabel.Text = "--:--";
            TimelinePreviewReadout.Text = "Selecione uma frase já marcada para pré-visualizar o novo ponto.";
            return;
        }

        var anchorIndex = _lyricsEditorCards.IndexOf(selected);
        var originalTimes = _lyricsEditorCards.Select(card => card.Seconds).ToList();
        var previewTimes = CueTimeline.PreviewShiftAfterAnchor(
            originalTimes, anchorIndex, TimelineAdjustmentSlider.Value);
        var current = selected.Seconds.Value;
        var preview = previewTimes[anchorIndex] ?? current;
        var delta = preview - current;
        TimelineAdjustmentCurrentLabel.Text = FormatLyricsTimelineTime(preview);
        var nextMarked = Enumerable.Range(anchorIndex + 1, Math.Max(0, _lyricsEditorCards.Count - anchorIndex - 1))
            .FirstOrDefault(index => _lyricsEditorCards[index].Seconds.HasValue, -1);

        var summary = Math.Abs(delta) < 0.005
            ? $"Ponto salvo: {FormatLyricsTimelineTime(current)}. Mova a linha para criar uma prévia."
            : $"PRÉVIA TEMPORÁRIA · {FormatLyricsTimelineTime(current)} → {FormatLyricsTimelineTime(preview)} ({delta:+0.0;-0.0;0.0}s).";

        if (nextMarked >= 0)
        {
            var nextCurrent = _lyricsEditorCards[nextMarked].Seconds!.Value;
            var nextPreview = previewTimes[nextMarked] ?? nextCurrent;
            summary += $" Próxima frase: {FormatLyricsTimelineTime(nextCurrent)} → {FormatLyricsTimelineTime(nextPreview)}.";
        }

        var previousMarked = _lyricsEditorCards.Take(anchorIndex)
            .LastOrDefault(card => card.Seconds.HasValue);
        if (previousMarked?.Seconds is double previousSeconds &&
            preview < previousSeconds + 0.05 - 0.001)
            summary += $" Limite da frase anterior: não será permitido antes de {FormatLyricsTimelineTime(previousSeconds + 0.05)}.";

        TimelinePreviewReadout.Text = summary;
        TimelineAdjustmentApplyButton.IsEnabled = Math.Abs(delta) >= 0.005;
        TimelineAdjustmentCancelButton.IsEnabled = Math.Abs(delta) >= 0.005;
    }

    private void ApplyTimelineAdjustmentPreview_Click(object sender, RoutedEventArgs e)
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected || !selected.Seconds.HasValue)
        {
            StatusText.Text = "Selecione uma frase marcada antes de aplicar a prévia.";
            return;
        }

        var requestedSeconds = TimelineAdjustmentSlider.Value;
        var before = selected.Seconds.Value;
        if (Math.Abs(requestedSeconds - before) < 0.005)
        {
            StatusText.Text = "A linha do tempo está no ponto original. Nenhuma alteração foi aplicada.";
            return;
        }

        AdjustSelectedLyricsTiming(requestedSeconds - before);
        UpdateLyricsTimelineSliderForSelection(selected);
        TimelinePreviewReadout.Text = $"Ajuste aplicado no rascunho em {selected.TimeLabel}. Clique em Salvar cadastro para confirmar.";
    }

    private void CancelTimelineAdjustmentPreview_Click(object sender, RoutedEventArgs e)
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected)
        {
            UpdateLyricsTimelineSliderForSelection(null);
            return;
        }

        UpdateLyricsTimelineSliderForSelection(selected);
        StatusText.Text = "Prévia descartada. Os tempos salvos permaneceram inalterados.";
    }

    private void MarkLyricsLine_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is LyricsEditorCard card)
        {
            LyricsLineCardsList.SelectedItem = card;
            LyricsLineCardsList.Focus();
            if (_tapActive)
                TapMarkStanza();
            else
                MarkLyricsCard(card);
        }
    }

    private void MarkSelectedLyricsLine_Click(object sender, RoutedEventArgs e)
    {
        if (LyricsLineCardsList.SelectedItem is LyricsEditorCard card)
        {
            if (_tapActive) TapMarkStanza();
            else MarkLyricsCard(card);
        }
        else
            StatusText.Text = "Selecione o cartão da frase que deseja marcar.";
    }

    private void MarkLyricsCard(LyricsEditorCard card)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue a música na aba Ao vivo antes de marcar os cartões.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }
        if (!_isLocalAudioPlaying && _lastPlayerState != 1)
        {
            StatusText.Text = "Dê play na música e marque o cartão exatamente quando a frase começar.";
            return;
        }
        var index = _lyricsEditorCards.IndexOf(card);
        if (index < 0) return;
        var oldSeconds = card.Seconds;
        var oldConfidence = card.Confidence;
        var oldNeedsReview = card.NeedsReview;
        var oldManual = card.IsManual;
        var oldPending = card.PendingOffsetSeconds;
        _lyricsEditorUndo.Push(() =>
        {
            card.Seconds = oldSeconds;
            card.Confidence = oldConfidence;
            card.NeedsReview = oldNeedsReview;
            card.IsManual = oldManual;
            card.PendingOffsetSeconds = oldPending;
            if (_tapActive && _tapMarkedCards.Count > 0 && ReferenceEquals(_tapMarkedCards[^1], card))
                _tapMarkedCards.RemoveAt(_tapMarkedCards.Count - 1);
            LyricsLineCardsList.SelectedItem = card;
        });
        var seconds = Math.Max(0, GetPlaybackSeconds() + card.PendingOffsetSeconds);
        var previous = _lyricsEditorCards.Take(index).LastOrDefault(item => item.Seconds.HasValue);
        if (previous is not null) seconds = Math.Max(seconds, previous.Seconds!.Value + 0.05);
        card.Seconds = seconds;
        card.PendingOffsetSeconds = 0;
        card.Confidence = 1.0;
        card.NeedsReview = false;
        card.IsManual = true;
        SetLyricsEditorDirty($"Cartão marcado em {card.TimeLabel} · {card.SectionLabel}. A marcação está no rascunho.");
        LyricsEditorStatus.Text = $"Marcado em {card.TimeLabel} · {card.SectionLabel} · não salvo";
        StatusText.Text = $"Frase marcada em {card.TimeLabel}: {card.Text}";
        if (index + 1 < _lyricsEditorCards.Count) LyricsLineCardsList.SelectedIndex = index + 1;
    }

    private void UndoLyricsMark_Click(object sender, RoutedEventArgs e)
    {
        if (_lyricsEditorUndo.Count == 0)
        {
            StatusText.Text = "Ainda não há alteração para desfazer.";
            return;
        }
        _lyricsEditorUndo.Pop().Invoke();
        SetLyricsEditorDirty("Última marcação/correção desfeita no rascunho. Ainda não foi salvo.");
        StatusText.Text = "Última marcação ou correção de tempo desfeita no rascunho.";
        if (_tapActive) UpdateTapUi();
    }

    private void NudgeLyricsEarlier05_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsTiming(-0.5);
    private void NudgeLyricsEarlier01_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsTiming(-0.1);
    private void NudgeLyricsLater01_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsTiming(0.1);
    private void NudgeLyricsLater05_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsTiming(0.5);
    private void AccelerateLyricsRate_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsRate(0.99);
    private void DecelerateLyricsRate_Click(object sender, RoutedEventArgs e) => AdjustSelectedLyricsRate(1.01);

    private void AdjustSelectedLyricsRate(double rateMultiplier)
    {
        if (_currentVideo is null || LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected)
        {
            StatusText.Text = "Selecione o cartão de referência para ajustar o ritmo das próximas frases.";
            return;
        }
        if (!selected.Seconds.HasValue)
        {
            StatusText.Text = "Marque primeiro o tempo do cartão selecionado. Ele será a âncora do ajuste de ritmo.";
            return;
        }

        var anchorIndex = _lyricsEditorCards.IndexOf(selected);
        if (anchorIndex < 0) return;
        var originalTimes = _lyricsEditorCards.Select(card => card.Seconds).ToList();
        var adjustedTimes = CueTimeline.ScaleAfterAnchor(originalTimes, anchorIndex, rateMultiplier);
        var changed = _lyricsEditorCards.Skip(anchorIndex + 1)
            .Select((card, offset) => (Card: card, NewSeconds: adjustedTimes[anchorIndex + 1 + offset]))
            .Where(item => item.Card.Seconds.HasValue && item.NewSeconds.HasValue &&
                Math.Abs(item.Card.Seconds.Value - item.NewSeconds.Value) > 0.001)
            .ToList();

        if (changed.Count == 0)
        {
            StatusText.Text = "Não há tempos posteriores já marcados para ajustar. Marque mais frases ou importe uma letra sincronizada.";
            return;
        }

        var previous = changed.Select(item => (item.Card, Seconds: item.Card.Seconds)).ToList();
        foreach (var item in changed)
            item.Card.Seconds = item.NewSeconds;

        _lyricsEditorUndo.Push(() =>
        {
            foreach (var item in previous)
                item.Card.Seconds = item.Seconds;
            SetLyricsEditorDirty("Ajuste de ritmo desfeito no rascunho. Ainda não foi salvo.");
        });
        SetLyricsEditorDirty($"Ritmo {(rateMultiplier < 1 ? "acelerado" : "desacelerado")} em 1% no rascunho.");
        var action = rateMultiplier < 1 ? "acelerado" : "desacelerado";
        LyricsEditorStatus.Text = $"Ritmo {action} em 1% a partir do cartão selecionado · não salvo.";
        StatusText.Text = $"Os intervalos das próximas {changed.Count} frases foram {action}s em 1%. A música continua tocando. Clique em Salvar cadastro para gravar.";
    }

    private void ApplyStoredTimelineAdjustmentsToCards()
    {
        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is null || _lyricsEditorCards.Count == 0) return;
        foreach (var adjustment in _lyricsEditorDraft.TimelineAdjustments)
        {
            var anchor = _lyricsEditorCards.Select((card, index) => (card, index))
                .Where(item => item.card.SectionId == adjustment.SectionId &&
                    item.card.OccurrenceIndex == adjustment.OccurrenceIndex &&
                    item.card.SourceLineIndex == adjustment.SourceLineIndex)
                .Select(item => item.index).DefaultIfEmpty(-1).First();
            if (anchor < 0) anchor = Math.Clamp(adjustment.AnchorOrderIndex, 0, _lyricsEditorCards.Count - 1);
            for (var i = anchor; i < _lyricsEditorCards.Count; i++)
                if (!_lyricsEditorCards[i].Seconds.HasValue)
                    _lyricsEditorCards[i].PendingOffsetSeconds += adjustment.DeltaSeconds;
        }
    }

    private void AdjustSelectedLyricsTiming(double requestedDelta)
    {
        if (_currentVideo is null || LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected)
        {
            StatusText.Text = "Selecione o cartão a partir do qual deseja corrigir a sincronização.";
            return;
        }
        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is null) return;
        var anchorIndex = _lyricsEditorCards.IndexOf(selected);
        if (anchorIndex < 0) return;
        var delta = CueTimeline.ClampForwardOffset(_lyricsEditorCards.Select(card => card.Seconds).ToList(), anchorIndex, requestedDelta);
        if (Math.Abs(delta) < 0.001)
        {
            StatusText.Text = "O ajuste solicitado ultrapassaria a frase anterior.";
            return;
        }

        var adjustment = new LyricsTimelineAdjustment
        {
            SectionId = selected.SectionId, OccurrenceIndex = selected.OccurrenceIndex,
            SourceLineIndex = selected.SourceLineIndex, AnchorOrderIndex = anchorIndex, DeltaSeconds = delta
        };
        var before = _lyricsEditorCards.Skip(anchorIndex)
            .Select(card => (Card: card, Seconds: card.Seconds, Pending: card.PendingOffsetSeconds)).ToList();
        _lyricsEditorDraft.TimelineAdjustments.Add(adjustment);
        foreach (var state in before)
        {
            if (state.Card.Seconds.HasValue) state.Card.Seconds = Math.Max(0, state.Card.Seconds.Value + delta);
            else state.Card.PendingOffsetSeconds += delta;
        }
        _lyricsEditorUndo.Push(() =>
        {
            foreach (var state in before)
            {
                state.Card.Seconds = state.Seconds;
                state.Card.PendingOffsetSeconds = state.Pending;
            }
            _lyricsEditorDraft?.TimelineAdjustments.Remove(adjustment);
            SetLyricsEditorDirty("Ajuste fino desfeito no rascunho. A versão salva não foi alterada.");
        });
        SetLyricsEditorDirty($"Ajuste de {delta:+0.00;-0.00;0.00}s aplicado no rascunho.");
        LyricsEditorStatus.Text = $"Ajuste de {delta:+0.00;-0.00;0.00}s aplicado ao cartão selecionado e às frases seguintes · não salvo.";
        StatusText.Text = $"Sincronização ajustada em {Math.Abs(delta):0.00}s no rascunho. A música não foi reiniciada nem reposicionada. Clique em Salvar cadastro para gravar.";
    }

    private void RepeatLyricsBlock_Click(object sender, RoutedEventArgs e)
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected)
        {
            StatusText.Text = "Selecione uma linha do bloco que deseja repetir.";
            return;
        }

        var sourceRows = _lyricsEditorCards
            .Where(card => card.SectionId == selected.SectionId && card.OccurrenceIndex == selected.OccurrenceIndex)
            .ToList();
        if (sourceRows.Count == 0) return;

        var nextOccurrence = _lyricsEditorCards
            .Where(card => card.SectionId == selected.SectionId)
            .Select(card => card.OccurrenceIndex)
            .DefaultIfEmpty(0).Max() + 1;

        foreach (var source in sourceRows)
        {
            _lyricsEditorCards.Add(new LyricsEditorCard
            {
                SectionId = source.SectionId,
                SectionLabel = source.SectionLabel.Split('·')[0].Trim() + $" · ocorrência {nextOccurrence}",
                Text = source.Text,
                SourceLineIndex = source.SourceLineIndex,
                SourceLineCount = source.SourceLineCount,
                SourceBlockIndex = source.SourceBlockIndex,
                OccurrenceIndex = nextOccurrence,
                IsRepeat = true
            });
        }

        LyricsLineCardsList.SelectedItem = _lyricsEditorCards[^sourceRows.Count];
        SetLyricsEditorDirty($"Bloco repetido como ocorrência {nextOccurrence}. Ainda não foi salvo.");
        LyricsEditorStatus.Text = $"Bloco repetido como ocorrência {nextOccurrence}. O texto-fonte não foi duplicado.";
        StatusText.Text = "Repetição adicionada à sequência. Marque os novos cartões no momento em que forem cantados.";
    }

    private void MoveLyricsCardUp_Click(object sender, RoutedEventArgs e) => MoveSelectedLyricsCard(-1);
    private void MoveLyricsCardDown_Click(object sender, RoutedEventArgs e) => MoveSelectedLyricsCard(1);

    private void MoveSelectedLyricsCard(int direction)
    {
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard selected) return;
        var index = _lyricsEditorCards.IndexOf(selected);
        var moved = LyricsSequenceOperations.MoveOccurrence(_lyricsEditorCards, index, direction, card => card.SectionId, card => card.OccurrenceIndex);
        if (!moved) return;
        LyricsLineCardsList.SelectedItem = selected;
        LyricsLineCardsList.ScrollIntoView(selected);
        SetLyricsEditorDirty("Ocorrência inteira movida no rascunho. Todos os slides do bloco permaneceram juntos; ainda não foi salva.");
    }

    private void LyricsEditorNavigation_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        // Ctrl+S salva rapidamente, inclusive durante a edição do texto-fonte.
        if (e.Key == Key.S && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            SaveLyricsEditor_Click(this, new RoutedEventArgs());
            e.Handled = true;
            return;
        }

        var focused = Keyboard.FocusedElement as DependencyObject;
        var editingText = FindLyricsVisualAncestor<System.Windows.Controls.Primitives.TextBoxBase>(focused) is not null ||
            FindLyricsVisualAncestor<System.Windows.Controls.ComboBox>(focused) is not null ||
            FindLyricsVisualAncestor<Slider>(focused) is not null;
        if (editingText) return;

        if (e.Key == Key.Up && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            MoveSelectedLyricsCard(-1);
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Down && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            MoveSelectedLyricsCard(1);
            e.Handled = true;
            return;
        }

        // Atalhos rápidos de operação (Cadastro de Letras): sem duplo clique.
        if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && !Keyboard.Modifiers.HasFlag(ModifierKeys.Alt))
        {
            var count = LyricsLineCardsList.Items.Count;
            int digit = e.Key >= Key.D1 && e.Key <= Key.D9 ? e.Key - Key.D1
                : e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9 ? e.Key - Key.NumPad1 : -1;
            if (digit >= 0 && digit < count)
            {
                LyricsLineCardsList.SelectedIndex = digit;
                LyricsLineCardsList.ScrollIntoView(LyricsLineCardsList.SelectedItem);
                e.Handled = true;
                return;
            }
            if ((e.Key == Key.Home || e.Key == Key.End) && count > 0)
            {
                LyricsLineCardsList.SelectedIndex = e.Key == Key.Home ? 0 : count - 1;
                LyricsLineCardsList.ScrollIntoView(LyricsLineCardsList.SelectedItem);
                e.Handled = true;
                return;
            }
            if (e.Key == Key.PageUp || e.Key == Key.PageDown)
            {
                NavigateLyricsEditorBlock(e.Key == Key.PageUp ? -1 : 1);
                e.Handled = true;
                return;
            }
            if (e.Key == Key.B)
            {
                ClearLyricsProjection_Click(this, new RoutedEventArgs());
                e.Handled = true;
                return;
            }
        }

        if (e.Key is Key.Left or Key.Up)
        {
            NavigateLyricsEditorBlock(-1);
            e.Handled = true;
        }
        else if (e.Key is Key.Right or Key.Down)
        {
            NavigateLyricsEditorBlock(1);
            e.Handled = true;
        }
        else if (e.Key == Key.Enter &&
                 (LyricsLineCardsList.IsKeyboardFocusWithin || LyricsPreviewPanel.IsKeyboardFocusWithin))
        {
            ProjectSelectedLyricsEditorCard();
            e.Handled = true;
        }
        else if (e.Key == Key.Space && LyricsLineCardsList.IsKeyboardFocusWithin &&
                 LyricsLineCardsList.SelectedItem is LyricsEditorCard card)
        {
            if (_tapActive) TapMarkStanza();
            else MarkLyricsCard(card);
            e.Handled = true;
        }
    }

    private async void SaveLyricsEditor_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue primeiro a música na aba Ao vivo.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }
        var saveTargetVideo = _currentVideo;
        if (CurrentVideoHasSavedSynchronization() && !SavedLyricsReviewModeActiveForCurrentVideo)
        {
            if (_liveRecognition is not null)
                await StopAutoRecognitionAsync(savePartial: true);
            if (!ReferenceEquals(_currentVideo, saveTargetVideo)) return;
            if (_manualDraftWordCues.Count > 0 && await SaveAiSyncDraftProfileAsync())
            {
                ResetAiWordDraft();
                StatusText.Text = "Perfil IA salvo para revisão. A sincronização já salva foi preservada sem alteração.";
            }
            else
            {
                StatusText.Text = "Esta gravação já possui sincronização salva. A reprodução usa essa letra automaticamente; o salvamento manual fica bloqueado para proteger a versão sincronizada.";
            }
            UpdateLyricsEditorAvailability();
            return;
        }

        if (_liveRecognition is not null)
            await StopAutoRecognitionAsync(savePartial: true);
        if (!ReferenceEquals(_currentVideo, saveTargetVideo)) return;
        _automaticLyricsActive = false;
        _manualDraftActive = false;

        if (!_legacyCueDraftPendingSave)
        {
            if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text) &&
                _manualDraftCuesPendingSave && _manualDraftCues.Count > 0)
                ManualLyricsBox.Text = string.Join(Environment.NewLine, _manualDraftCues.Select(cue => cue.Text));

            if (_lyricsCardsNeedRebuild ||
                _lyricsEditorCards.Count == 0 ||
                string.IsNullOrWhiteSpace(ManualLyricsBox.Text) ||
                !string.Equals(_lyricsEditorBuiltFromText, ManualLyricsBox.Text.Trim(), StringComparison.Ordinal))
            {
                BuildLyricsCards_Click(sender, new RoutedEventArgs());
                if (_lyricsEditorCards.Count == 0 && !_manualDraftCuesPendingSave) return;
            }
        }

        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is null) return;
        _lyricsEditorDraft.TrackName = MusicTrackBox.Text.Trim();
        _lyricsEditorDraft.Composer = MusicComposerBox.Text.Trim();
        _lyricsEditorDraft.Artist = MusicArtistBox.Text.Trim();
        _lyricsEditorDraft.FullLyrics = ManualLyricsBox.Text.Trim();
        if (!_legacyCueDraftPendingSave)
        {
            _lyricsStructureDraft ??= LyricsStructureAnalyzer.Analyze(ManualLyricsBox.Text);
            if (_lyricsStructureDraft is not null && _lyricsEditorCards.Count > 0)
            {
                _lyricsEditorDraft.ExecutionOrder = BuildExecutionOrderFromCards();
                _lyricsEditorDraft.Sections = CloneLyricsSections(_lyricsStructureDraft.Sections);
            }
        }
        var marked = BuildCurrentLyricsDraftCues();
        _lyricsEditorDraft.Cues = marked;
        var previousSave = new LyricsSaveRollback(_library, saveTargetVideo);
        var previousWordFingerprint = RecordingLyricsHoldStore.Fingerprint(saveTargetVideo);
        var previousComposer = saveTargetVideo.Composer;
        var previousLiveCues = _cues.Select(CloneLyricCue).ToArray();
        _lyricsEditorDraft.CommitTo(_currentVideo);
        _cues.Clear();
        _cues.AddRange(CueTimeline.Normalize(_currentVideo.Cues));
        bool persisted;
        _savingHeldLyricsExplicitly = true;
        try { persisted = TryPersistCurrentCues(); }
        finally { _savingHeldLyricsExplicitly = false; }
        if (!persisted)
        {
            previousSave.Restore(_library);
            _cues.Clear();
            _cues.AddRange(previousLiveCues);
            RefreshCueList();
            RefreshLibrarySongs();
            _lyricsEditorHasUnsavedChanges = true;
            UpdateLyricsSaveState();
            StatusText.Text = "Cadastro não foi gravado. A sincronização anterior continua ativa; o rascunho pode ser salvo novamente.";
            return;
        }
        if (!string.Equals(previousWordFingerprint, RecordingLyricsHoldStore.Fingerprint(saveTargetVideo), StringComparison.Ordinal) ||
            !string.Equals(previousComposer, saveTargetVideo.Composer, StringComparison.Ordinal))
            ClearHolyricsWordSlides();
        RefreshCueList();
        _savedLyricsOptOutVideoId = "";
        _savedLyricsRestoredVideoId = "";
        _savedLyricsReviewVideoId = "";
        _savedLyricsBeforeOverride.Clear();
        _catalogPlaybackVideoId = "";

        _manualDraftCues.Clear();
        _manualDraftCuesPendingSave = false;
        _legacyCueDraftPendingSave = false;
        _manualDraftProjectionActive = false;
        _manualDraftLines.Clear();
        _manualDraftIndex = 0;
        _lyricsEditorHasUnsavedChanges = false;
        _lyricsTimelineDraftOwner = _currentVideo;
        _lyricsEditorDraft = LyricsEditorDraft.From(_currentVideo);
        _lyricsEditorSessions.Remove(LyricsEditorSessionKey(_currentVideo));
        UpdateLyricsEditorAvailability();
        UpdateLyricsRightsStatus();

        // Recalcula somente a frase ativa da letra. Não envia Play/Pause/Stop/Seek ao player.
        if (!_manualProjectionMode && !_automaticLyricsActive)
        {
            var activeCue = FindActiveCue(GetPlaybackSeconds());
            _lastAutomaticCue = activeCue;
            if (activeCue >= 0) PublishCueBlock(activeCue);
            else if (!CurrentRecordingLyricsHeld)
            {
                PublishProjectionOnly("");
                if (_holyricsEnabled && _holyrics.IsConfigured)
                    _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
            }
        }

        var unmarked = Math.Max(0, _lyricsEditorCards.Count - _cues.Count);
        var reviewed = _cues.Count(cue => cue.NeedsReview);
        LyricsEditorStatus.Text = $"{_cues.Count} frases salvas · {unmarked} cartões sem marcação · {reviewed} para revisar.";
        ManualSyncProgressText.Text = unmarked == 0
            ? "Cadastro salvo. A letra-fonte, a ordem e a sincronização foram gravadas na biblioteca."
            : $"Cadastro salvo parcialmente. {unmarked} cartões ainda não têm tempo; você poderá completá-los e salvar novamente.";
        StatusText.Text = CurrentRecordingLyricsHeld
            ? "Cadastro corrigido salvo. A projeção continua suspensa até sua liberação explícita no menu IA."
            : $"Cadastro salvo para {MusicTrackBox.Text}: {_cues.Count} frases. A música continuou no mesmo ponto.";

        if (CurrentLyricsArchivePending)
        {
            StatusText.Text += " Arquivo permanente pendente; a biblioteca foi gravada.";
            ManualSyncProgressText.Text += " Confira a pasta de armazenamento; não substitua o arquivo original.";
        }

        _ = QueueSavedLyricsPreparationAsync(saveTargetVideo);
        if (await SaveAiSyncDraftProfileAsync())
            ResetAiWordDraft();
    }


    private List<LyricCue> BuildCurrentLyricsDraftCues()
    {
        if (_legacyCueDraftPendingSave && _lyricsEditorDraft is not null)
            return _lyricsEditorDraft.Cues.Select(CloneLyricCue).OrderBy(cue => cue.Seconds).ToList();

        var marked = _lyricsEditorCards.Where(card => card.Seconds.HasValue)
            .Select(card => new LyricCue
            {
                Seconds = card.Seconds!.Value, Text = card.Text, SectionId = card.SectionId,
                OccurrenceIndex = card.OccurrenceIndex, SourceLineIndex = card.SourceLineIndex,
                Confidence = card.Confidence, NeedsReview = card.NeedsReview, IsManual = card.IsManual
            }).OrderBy(cue => cue.Seconds).ToList();

        if (_manualDraftCuesPendingSave && _manualDraftCues.Count > 0)
        {
            var represented = new bool[marked.Count];
            foreach (var draftCue in _manualDraftCues.OrderBy(cue => cue.Seconds))
            {
                var matchIndex = -1;
                for (var i = 0; i < marked.Count; i++)
                {
                    if (represented[i]) continue;
                    var savedDraftCue = marked[i];
                    var sameIdentity = !string.IsNullOrWhiteSpace(draftCue.SectionId) &&
                        savedDraftCue.SectionId == draftCue.SectionId &&
                        savedDraftCue.OccurrenceIndex == draftCue.OccurrenceIndex &&
                        savedDraftCue.SourceLineIndex == draftCue.SourceLineIndex;
                    var firstCardLine = savedDraftCue.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? "";
                    var sameText = NormalizeMusicText(draftCue.Text) == NormalizeMusicText(firstCardLine) ||
                        NormalizeMusicText(draftCue.Text) == NormalizeMusicText(savedDraftCue.Text);
                    if (sameIdentity || sameText) { matchIndex = i; break; }
                }
                if (matchIndex >= 0) represented[matchIndex] = true;
                else marked.Add(CloneLyricCue(draftCue));
            }
            marked = marked.OrderBy(cue => cue.Seconds).ToList();
        }
        return marked;
    }

    private void CaptureLyricsEditorDraftBeforeMediaTransition()
    {
        if (!_lyricsEditorHasUnsavedChanges || _lyricsEditorDraft is null) return;
        _lyricsEditorDraft.TrackName = MusicTrackBox.Text.Trim();
        _lyricsEditorDraft.Composer = MusicComposerBox.Text.Trim();
        _lyricsEditorDraft.Artist = MusicArtistBox.Text.Trim();
        _lyricsEditorDraft.FullLyrics = ManualLyricsBox.Text.Trim();
        if (!_legacyCueDraftPendingSave && _lyricsStructureDraft is not null && _lyricsEditorCards.Count > 0)
        {
            _lyricsEditorDraft.Sections = CloneLyricsSections(_lyricsStructureDraft.Sections);
            _lyricsEditorDraft.ExecutionOrder = BuildExecutionOrderFromCards();
        }
        _lyricsEditorDraft.Cues = BuildCurrentLyricsDraftCues();
    }

    private List<LyricsExecutionOccurrence> BuildExecutionOrderFromCards()
    {
        var order = new List<LyricsExecutionOccurrence>();
        if (_lyricsStructureDraft is null) return order;

        var index = 0;
        while (index < _lyricsEditorCards.Count)
        {
            var first = _lyricsEditorCards[index];
            var key = (first.SectionId, first.OccurrenceIndex);
            var end = index + 1;
            while (end < _lyricsEditorCards.Count &&
                   _lyricsEditorCards[end].SectionId == key.SectionId &&
                   _lyricsEditorCards[end].OccurrenceIndex == key.OccurrenceIndex)
                end++;

            var section = _lyricsStructureDraft.Sections.FirstOrDefault(item => item.SectionId == first.SectionId);
            if (section is not null)
            {
                order.Add(new LyricsExecutionOccurrence
                {
                    SectionId = first.SectionId,
                    Label = first.SectionLabel.Split('·')[0].Trim(),
                    Kind = section.Kind,
                    OccurrenceIndex = first.OccurrenceIndex,
                    SourceIndex = first.SourceBlockIndex,
                    LineOrder = _lyricsEditorCards.Skip(index).Take(end - index)
                        .Select(card => card.SourceLineIndex).ToList()
                });
            }
            index = end;
        }

        foreach (var section in _lyricsStructureDraft.Sections)
            section.OccurrenceCount = order.Count(item => item.SectionId == section.SectionId);
        return order;
    }

    private static LyricCue CloneLyricCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds,
        Text = cue.Text,
        SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex,
        SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence,
        NeedsReview = cue.NeedsReview,
        IsManual = cue.IsManual
    };

    private sealed record LyricsCatalogResult(
        string Track, string Artist, string Album, double Duration,
        string PlainLyrics, List<LyricCue> TimedCues, int BrazilianPortugueseScore)
    {
        public string LocaleLabel => LyricsCatalogRanking.GetLocaleLabel(BrazilianPortugueseScore);
        public string Display => (string.IsNullOrWhiteSpace(Artist) ? Track : Track + " — " + Artist) + " · " + LocaleLabel;
        public string Preview => !string.IsNullOrWhiteSpace(PlainLyrics)
            ? PlainLyrics
            : string.Join(Environment.NewLine, TimedCues.Select(cue => cue.Text));
    }

    private async Task<string> SearchLyricsForRemoteAsync(string argument)
    {
        string title;
        string artist;
        try
        {
            using var input = JsonDocument.Parse(argument);
            title = input.RootElement.TryGetProperty("title", out var titleNode) ? titleNode.GetString()?.Trim() ?? "" : "";
            artist = input.RootElement.TryGetProperty("artist", out var artistNode) ? artistNode.GetString()?.Trim() ?? "" : "";
        }
        catch (JsonException)
        {
            return JsonSerializer.Serialize(new { message = "Os campos de pesquisa não foram enviados corretamente.", results = Array.Empty<object>() });
        }

        if (title.Length == 0)
            return JsonSerializer.Serialize(new { message = "Informe o título da música. O intérprete é opcional.", results = Array.Empty<object>() });
        if (title.Length > 180) title = title[..180];
        if (artist.Length > 180) artist = artist[..180];

        var query = (title + " " + artist).Trim();
        _remoteLyricsCatalogQuery = query;
        _remoteLyricsCatalogTrack = title;
        _remoteLyricsCatalogArtist = artist;
        _remoteLyricsCatalogResults.Clear();

        var url = "https://lrclib.net/api/search?q=" + Uri.EscapeDataString(query);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("Lyravoxen/1.0 (https://github.com/jabesguitar/Lyravoxen)");
        using var response = await MetadataHttp.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        if ((int)response.StatusCode == 429)
        {
            var retryAfter = response.Headers.RetryAfter?.Delta ??
                (response.Headers.RetryAfter?.Date is DateTimeOffset retryDate
                    ? retryDate - DateTimeOffset.UtcNow
                    : TimeSpan.FromSeconds(60));
            var seconds = Math.Clamp((int)Math.Ceiling(retryAfter.TotalSeconds), 1, 300);
            return JsonSerializer.Serialize(new
            {
                message = $"O catálogo limitou temporariamente as consultas. Tente novamente em {seconds} segundos.",
                results = Array.Empty<object>()
            });
        }

        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("O catálogo respondeu em um formato inesperado.");

        var results = new List<LyricsCatalogResult>();
        foreach (var item in document.RootElement.EnumerateArray())
        {
            var track = item.TryGetProperty("trackName", out var trackNode) ? trackNode.GetString() ?? "" : "";
            var resultArtist = item.TryGetProperty("artistName", out var artistNode) ? artistNode.GetString() ?? "" : "";
            var album = item.TryGetProperty("albumName", out var albumNode) ? albumNode.GetString() ?? "" : "";
            var duration = item.TryGetProperty("duration", out var durationNode) && durationNode.ValueKind == JsonValueKind.Number
                ? durationNode.GetDouble() : 0;
            var plain = item.TryGetProperty("plainLyrics", out var plainNode) && plainNode.ValueKind == JsonValueKind.String
                ? plainNode.GetString() ?? "" : "";
            var synced = item.TryGetProperty("syncedLyrics", out var syncedNode) && syncedNode.ValueKind == JsonValueKind.String
                ? syncedNode.GetString() ?? "" : "";
            var timed = string.IsNullOrWhiteSpace(synced)
                ? new List<LyricCue>()
                : ParseTimedLyrics(synced, ".lrc").OrderBy(cue => cue.Seconds).ToList();
            if (string.IsNullOrWhiteSpace(plain) && timed.Count == 0) continue;
            var localeScore = LyricsCatalogRanking.ScoreBrazilianPortuguese(plain + Environment.NewLine + synced);
            results.Add(new LyricsCatalogResult(track, resultArtist, album, duration, plain.Trim(), timed, localeScore));
        }

        _remoteLyricsCatalogResults.AddRange(results
            .OrderByDescending(item => item.BrazilianPortugueseScore)
            .ThenByDescending(item => LyricsCatalogRanking.GetNameMatchScore(title, item.Track))
            .ThenByDescending(item => LyricsCatalogRanking.GetNameMatchScore(artist, item.Artist))
            .ThenByDescending(item => item.TimedCues.Count)
            .Take(15));

        var responseItems = _remoteLyricsCatalogResults.Select((item, index) => new
        {
            index,
            title = item.Track,
            artist = item.Artist,
            album = item.Album,
            duration = item.Duration > 0 ? TimeSpan.FromSeconds(item.Duration).ToString(@"mm\:ss") : "",
            timedCount = item.TimedCues.Count,
            hasTimed = item.TimedCues.Count > 0,
            preview = item.Preview.Length > 420 ? item.Preview[..420] + "…" : item.Preview
        }).ToList();

        return JsonSerializer.Serialize(new
        {
            query,
            message = responseItems.Count == 0
                ? "Nenhuma letra encontrada no LRCLIB. Tente conferir título e intérprete."
                : $"{responseItems.Count} versões encontradas. Confira a prévia e escolha importar texto ou letra com tempos.",
            results = responseItems
        });
    }

    private string UseRemoteLyricsSearchResult(string argument)
    {
        var parts = (argument ?? "").Split('|', 2);
        if (!int.TryParse(parts[0], out var index) || index < 0 || index >= _remoteLyricsCatalogResults.Count)
            return "Esta versão da pesquisa não está mais disponível. Pesquise novamente no celular.";

        if (_currentVideo is null)
            return "Carregue primeiro a música na aba Ao vivo do computador. A letra pode ser pesquisada no celular depois.";

        var selected = _remoteLyricsCatalogResults[index];
        var useTimed = parts.Length > 1 && string.Equals(parts[1], "timed", StringComparison.OrdinalIgnoreCase);
        if (useTimed && selected.TimedCues.Count == 0)
            return "Esta versão não contém tempos. Escolha Importar texto ou selecione outra versão.";

        var importedCues = useTimed
            ? selected.TimedCues.Select(CloneLyricCue).ToList()
            : new List<LyricCue>();
        var sourceText = !string.IsNullOrWhiteSpace(selected.PlainLyrics)
            ? selected.PlainLyrics
            : string.Join(Environment.NewLine, importedCues.Select(cue => cue.Text));

        if (string.IsNullOrWhiteSpace(sourceText))
            return "A versão escolhida não contém texto utilizável.";

        // Preserve exatamente o título/intérprete digitados pelo operador no celular.
        // Só completa o intérprete com o catálogo quando o campo foi deixado vazio.
        var trackToSave = string.IsNullOrWhiteSpace(_remoteLyricsCatalogTrack) ? selected.Track : _remoteLyricsCatalogTrack;
        var artistToSave = string.IsNullOrWhiteSpace(_remoteLyricsCatalogArtist) ? selected.Artist : _remoteLyricsCatalogArtist;
        if (!StageLyricsCatalogResult(trackToSave, artistToSave, sourceText, importedCues))
            return StatusText.Text;

        return useTimed
            ? $"✅ {selected.Display} importada para o rascunho com {importedCues.Count} tempos. Confira os blocos e salve o cadastro."
            : $"✅ Texto de {selected.Display} importado para o rascunho. Confira os blocos, marque os inícios e salve o cadastro.";
    }

    private string PasteRemoteLyricsIntoDraft(string argument)
    {
        if (_currentVideo is null)
            return "Carregue primeiro a música que receberá a letra. O texto não foi aplicado.";

        var text = argument ?? string.Empty;
        if (text.Trim().Length < 20)
            return "O texto é muito curto. Cole a letra completa antes de gerar os blocos.";
        if (text.Length > 20000)
            return "O texto excede o limite de 20.000 caracteres. Reduza a letra antes de enviar.";

        if (_lyricsEditorHasUnsavedChanges)
            return "Há alterações não salvas no Cadastro de Letras. Salve ou descarte esse rascunho no Controle antes de importar outro texto.";

        var track = MusicTrackBox.Text.Trim();
        var artist = MusicArtistBox.Text.Trim();
        if (!StageLyricsCatalogResult(track, artist, text, Array.Empty<LyricCue>()))
            return string.IsNullOrWhiteSpace(StatusText.Text)
                ? "Não foi possível importar o texto para o Cadastro de Letras."
                : StatusText.Text;

        return $"✅ Letra recebida do Controle. {_lyricsEditorCards.Count} cartões gerados no rascunho. Confira a sequência e use Salvar cadastro quando estiver pronta.";
    }

    private async void OpenLyricsWebSearches_Click(object sender, RoutedEventArgs e)
    {
        var track = MusicTrackBox.Text.Trim();
        var artist = MusicArtistBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(track))
        {
            StatusText.Text = "Informe o título ou selecione uma música antes de abrir outras fontes.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }

        await OpenLyricsSourceSearchesAsync(track, artist);
    }

    private async void SearchLyricsCatalog_Click(object sender, RoutedEventArgs e)
    {
        var query = LyricsCatalogSearchBox.Text.Trim();
        if (query.Length == 0)
        {
            query = (MusicTrackBox.Text + " " + MusicArtistBox.Text).Trim();
            LyricsCatalogSearchBox.Text = query;
        }
        if (query.Length == 0)
        {
            StatusText.Text = "Digite o título, intérprete ou um trecho da letra para pesquisar.";
            LyricsCatalogSearchBox.Focus();
            return;
        }

        try
        {
            StatusText.Text = "Pesquisando no catálogo gratuito de letras e sincronizações...";
            var url = "https://lrclib.net/api/search?q=" + Uri.EscapeDataString(query);
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.ParseAdd("Lyravoxen/1.0 (https://github.com/jabesguitar/Lyravoxen)");
            using var response = await MetadataHttp.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            if ((int)response.StatusCode == 429)
            {
                var retryAfter = response.Headers.RetryAfter?.Delta ??
                    (response.Headers.RetryAfter?.Date is DateTimeOffset retryDate
                        ? retryDate - DateTimeOffset.UtcNow
                        : TimeSpan.FromSeconds(60));
                var seconds = Math.Clamp((int)Math.Ceiling(retryAfter.TotalSeconds), 1, 300);
                StatusText.Text = $"O LRCLIB limitou temporariamente as consultas. Aguarde {seconds} segundos e tente novamente; a pesquisa web continua disponível.";
                return;
            }
            response.EnsureSuccessStatusCode();
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                throw new InvalidOperationException("O catálogo respondeu em um formato inesperado.");

            var results = new List<LyricsCatalogResult>();
            foreach (var item in document.RootElement.EnumerateArray())
            {
                var track = item.TryGetProperty("trackName", out var trackNode) ? trackNode.GetString() ?? "" : "";
                var artist = item.TryGetProperty("artistName", out var artistNode) ? artistNode.GetString() ?? "" : "";
                var album = item.TryGetProperty("albumName", out var albumNode) ? albumNode.GetString() ?? "" : "";
                var duration = item.TryGetProperty("duration", out var durationNode) && durationNode.ValueKind == JsonValueKind.Number
                    ? durationNode.GetDouble() : 0;
                var plain = item.TryGetProperty("plainLyrics", out var plainNode) && plainNode.ValueKind == JsonValueKind.String
                    ? plainNode.GetString() ?? "" : "";
                var synced = item.TryGetProperty("syncedLyrics", out var syncedNode) && syncedNode.ValueKind == JsonValueKind.String
                    ? syncedNode.GetString() ?? "" : "";
                var timed = string.IsNullOrWhiteSpace(synced)
                    ? new List<LyricCue>()
                    : ParseTimedLyrics(synced, ".lrc").OrderBy(cue => cue.Seconds).ToList();
                if (string.IsNullOrWhiteSpace(plain) && timed.Count == 0) continue;
                var localeScore = LyricsCatalogRanking.ScoreBrazilianPortuguese(plain + Environment.NewLine + synced);
                results.Add(new LyricsCatalogResult(track, artist, album, duration, plain.Trim(), timed, localeScore));
            }

            results = results
                .OrderByDescending(item => item.BrazilianPortugueseScore)
                .ThenByDescending(item => LyricsCatalogRanking.GetNameMatchScore(query, item.Track))
                .ThenByDescending(item => LyricsCatalogRanking.GetNameMatchScore(MusicArtistBox.Text, item.Artist))
                .ThenByDescending(item => item.TimedCues.Count)
                .ToList();

            if (results.Count == 0)
            {
                StatusText.Text = "O catálogo gratuito não encontrou resultados. Vou abrir as fontes alternativas de pesquisa.";
                await OpenLyricsSourceSearchesAsync(query, "");
                return;
            }

            var window = new Window
            {
                Title = "Pesquisa de letras — Lyravoxen",
                Owner = this,
                Width = 920,
                Height = 650,
                MinWidth = 720,
                MinHeight = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = Hex("#07172C"),
                Foreground = Hex("#F2F6F8")
            };
            var root = new Grid { Margin = new Thickness(16) };
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.35, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var heading = new TextBlock
            {
                Text = $"RESULTADOS PARA “{query}” · {results.Count} encontradas",
                FontSize = 16, FontWeight = FontWeights.Bold,
                Foreground = Hex("#00D9F5"), Margin = new Thickness(0, 0, 0, 12)
            };
            Grid.SetColumnSpan(heading, 2);
            root.Children.Add(heading);

            var list = new System.Windows.Controls.ListBox
            {
                ItemsSource = results,
                DisplayMemberPath = nameof(LyricsCatalogResult.Display),
                Background = Hex("#0B2450"),
                Foreground = Hex("#F2F6F8"),
                BorderBrush = Hex("#245B88"),
                FontSize = 13,
                Margin = new Thickness(0, 0, 9, 0)
            };
            Grid.SetRow(list, 1);
            root.Children.Add(list);

            var previewPanel = new DockPanel();
            var previewInfo = new TextBlock
            {
                Text = "Selecione uma versão para conferir a letra e os tempos.",
                Foreground = Hex("#B8CAD5"), FontSize = 11, TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(4, 0, 4, 8)
            };
            DockPanel.SetDock(previewInfo, Dock.Top);
            previewPanel.Children.Add(previewInfo);
            var preview = new System.Windows.Controls.TextBox
            {
                IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontSize = 13, Padding = new Thickness(10),
                Background = Hex("#020A18"), Foreground = Hex("#F2F6F8"),
                BorderBrush = Hex("#245B88")
            };
            previewPanel.Children.Add(preview);
            Grid.SetRow(previewPanel, 1);
            Grid.SetColumn(previewPanel, 1);
            root.Children.Add(previewPanel);

            LyricsCatalogResult? selected = null;
            list.SelectionChanged += (_, _) =>
            {
                selected = list.SelectedItem as LyricsCatalogResult;
                preview.Text = selected?.Preview ?? "";
                previewInfo.Text = selected is null
                    ? "Selecione uma versão."
                    : selected.Display +
                      (string.IsNullOrWhiteSpace(selected.Album) ? "" : " · " + selected.Album) +
                      (selected.Duration > 0 ? " · " + TimeSpan.FromSeconds(selected.Duration).ToString(@"mm\:ss") : "") +
                      (selected.TimedCues.Count > 0 ? $" · {selected.TimedCues.Count} tempos encontrados" : " · letra sem tempos");
            };
            if (results.Count > 0) list.SelectedIndex = 0;

            var buttons = new System.Windows.Controls.StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
            var useTimed = new System.Windows.Controls.Button
            {
                Content = "Usar letra + tempos",
                MinWidth = 150, Padding = new Thickness(14, 8, 14, 8), Margin = new Thickness(5, 12, 0, 0),
                Background = Hex("#087F9E"), Foreground = Hex("#FFFFFF"), FontWeight = FontWeights.Bold,
                IsEnabled = false
            };
            var useText = new System.Windows.Controls.Button
            {
                Content = "Usar texto para revisar",
                MinWidth = 150, Padding = new Thickness(14, 8, 14, 8), Margin = new Thickness(5, 12, 0, 0),
                Background = Hex("#153B69"), Foreground = Hex("#FFFFFF"), IsEnabled = false
            };
            var cancel = new System.Windows.Controls.Button
            {
                Content = "Cancelar", MinWidth = 95, Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(5, 12, 0, 0), Background = Hex("#153B69"), Foreground = Hex("#FFFFFF"), IsCancel = true
            };
            void RefreshButtons()
            {
                useText.IsEnabled = selected is not null && !string.IsNullOrWhiteSpace(selected.Preview);
                useTimed.IsEnabled = selected is not null && selected.TimedCues.Count > 0;
            }
            list.SelectionChanged += (_, _) => RefreshButtons();
            RefreshButtons(); // Atualiza o primeiro resultado sem exigir trocar de linha.
            var importTimed = false;
            useTimed.Click += (_, _) => { importTimed = true; window.DialogResult = true; };
            useText.Click += (_, _) => { importTimed = false; window.DialogResult = true; };
            buttons.Children.Add(cancel);
            buttons.Children.Add(useText);
            buttons.Children.Add(useTimed);
            Grid.SetRow(buttons, 2);
            Grid.SetColumnSpan(buttons, 2);
            root.Children.Add(buttons);
            window.Content = root;

            if (window.ShowDialog() != true || selected is null) return;
            if (_currentVideo is null)
            {
                StatusText.Text = "Letra selecionada. Carregue primeiro o vídeo da música na aba Ao vivo para vincular e salvar.";
                return;
            }

            var importedCues = importTimed ? selected.TimedCues.Select(CloneLyricCue).ToList() : new List<LyricCue>();
            var sourceText = importTimed && importedCues.Count > 1
                ? string.Join(Environment.NewLine, importedCues.Select(cue => cue.Text))
                : !string.IsNullOrWhiteSpace(selected.PlainLyrics)
                    ? selected.PlainLyrics
                    : string.Join(Environment.NewLine, importedCues.Select(cue => cue.Text));

            MusicTrackBox.Text = selected.Track;
            MusicArtistBox.Text = selected.Artist;
            ManualLyricsBox.Text = sourceText;
            EnsureLyricsEditorDraft();
            if (_lyricsEditorDraft is null) return;
            _lyricsEditorDraft.TrackName = selected.Track;
            _lyricsEditorDraft.Artist = selected.Artist;
            _lyricsEditorDraft.CopyrightNotice = "";
            _lyricsEditorDraft.CcliSongNumber = "";
            _lyricsEditorDraft.FullLyrics = sourceText;
            _lyricsStructureDraft = LyricsStructureAnalyzer.Analyze(sourceText);
            _lyricsEditorDraft.Sections = CloneLyricsSections(_lyricsStructureDraft.Sections);
            _lyricsEditorDraft.ExecutionOrder = _lyricsStructureDraft.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
            {
                SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
                OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
                LineOrder = item.LineOrder.ToList()
            }).ToList();
            _lyricsEditorDraft.TimelineAdjustments.Clear();
            _manualDraftCues.Clear();
            _manualDraftCues.AddRange(importedCues);
            _manualDraftCuesPendingSave = importedCues.Count > 0;
            _lyricsEditorDraft.Cues = importedCues.Select(CloneLyricCue).ToList();
            BuildLyricsCards_Click(this, new RoutedEventArgs());
            ApplyDraftCueTimesToCards(importedCues);
            SetLyricsEditorDirty(importTimed
                ? $"Letra importada com {importedCues.Count} tempos para o rascunho. Confira e ajuste antes de salvar."
                : "Texto importado para o rascunho. Marque as frases e clique em Salvar cadastro.");
            LyricsEditorStatus.Text = importTimed
                ? $"Letra importada com {selected.TimedCues.Count} marcações do catálogo · ainda não salva."
                : "Texto importado sem tempos · ainda não salvo.";
            UpdateLyricsRightsStatus("", "");
            StatusText.Text = (_isLocalAudioPlaying || _lastPlayerState == 1)
                ? "Letra carregada no rascunho durante a reprodução. A música não foi interrompida; salve quando terminar a revisão."
                : "Letra encontrada no catálogo gratuito e colocada no rascunho. Confira a versão antes de salvar.";
            WorkspaceTabs.SelectedItem = ManualSyncTab;
        }
        catch (TaskCanceledException)
        {
            StatusText.Text = "A pesquisa de letras foi cancelada por tempo limite.";
        }
        catch (HttpRequestException ex)
        {
            StatusText.Text = "Não foi possível acessar o catálogo gratuito de letras: " + ex.Message;
        }
        catch (JsonException)
        {
            StatusText.Text = "O catálogo respondeu com dados inválidos.";
        }
        catch (Exception ex)
        {
            AppLog.Error("Pesquisa integrada de letras falhou", ex);
            StatusText.Text = "Falha ao pesquisar letras: " + ex.Message;
        }
    }

}
