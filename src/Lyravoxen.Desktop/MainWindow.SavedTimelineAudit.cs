using System.IO;
using WpfControls = System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly SavedTimelineAuditDedup _savedTimelineAuditKeys = new();
    // One offer per active recording. The evidence remains on disk; this offer
    // is never used after a change of recording, revision or measured duration.
    private (LibraryVideo Video, SyncProfile Profile, string Path)? _savedRepairOffer;
    // Keep at most one active audit per recording/mode. A newer request is
    // coalesced and re-reads the live library only after the old job finishes.
    private readonly SavedTimelineAuditCoalescer<(string VideoId, LyricsPreview Preview, AiPreparationPriority Priority)> _savedAuditRequests = new();

    private async void QueueSavedTimelineAudit(string videoId, LyricsPreview preview, AiPreparationPriority priority)
    {
        if (priority == AiPreparationPriority.CurrentPlayback ||
            !LyricsPreviewService.HasExactSourceIdentityForVideo(preview, videoId) ||
            preview.Availability != LyricsAvailability.Library || preview.Cues.Count == 0 ||
            RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return;
        var record = _library.SelectMany(folder => folder.Videos)
            .FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId && item.Cues.Count > 0)
            ?? _permanentLyrics?.Find(videoId, "");
        if (record is null || record.IsOffline || IsRecordingLyricsHeld(record)) return;
        var key = SavedTimelineAuditCoalescer<(string, LyricsPreview, AiPreparationPriority)>.RevisionKey(record);
        var mode = _aiPreparationMode;
        var auditKey = videoId + ":" + (int)mode;
        if (!_savedAuditRequests.TryBegin(auditKey, (videoId, preview, priority))) return;
        if (!_savedTimelineAuditKeys.TryStart(auditKey, key))
        {
            _savedAuditRequests.Finish(auditKey, out _);
            return;
        }
        try
        {
            var snapshot = new[] { new LibraryFolder { Name = "Conferência antecipada", Videos = new() { record } } };
            await _aiPreparation.PrepareLyricsAsync(videoId, snapshot, priority, mode, auditExistingOnly: true);
        }
        catch (Exception ex)
        {
            _savedTimelineAuditKeys.Forget(auditKey, key);
            AppLog.Error("Falha na conferência antecipada de tempos salvos.", ex);
        }
        finally
        {
            if (_savedAuditRequests.Finish(auditKey, out var pending))
                QueueSavedTimelineAudit(pending.VideoId, pending.Preview, pending.Priority);
        }
    }

    // Called only after the existing exact profile identity/duration/revision gate.
    // Local diagnostic candidate, never a replacement of the library or playback.
    private bool AuditSavedTimelineAgainstValidatedProfile(LibraryVideo video, SyncProfile profile,
        double durationSeconds)
    {
        if (!ReferenceEquals(_currentVideo, video) || CurrentRecordingLyricsHeld ||
            _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive || _manualProjectionMode ||
            _cues.Count == 0 || video.Cues.Count != _cues.Count)
            return false;
        _savedRepairOffer = null;
        // Ensure the live cues still represent the saved record, not a temporary draft.
        for (var i = 0; i < _cues.Count; i++)
            if (_cues[i].Seconds != video.Cues[i].Seconds ||
                !string.Equals(_cues[i].Text, video.Cues[i].Text, StringComparison.Ordinal))
                return false;
        var plan = SavedTimelineSelectiveRepair.Plan(video.Cues,
            profile.Words.OrderBy(word => word.StartSeconds).ToArray(), durationSeconds);
        var message = plan.Disposition == SavedTimelineAuditDisposition.CompleteMissingTiming
            ? "IA: há ocorrências ausentes na sincronização salva. Completar os trechos faltantes pela referência exata; cadastro preservado até a validação."
            : plan.Disposition == SavedTimelineAuditDisposition.ReidentifyComposition
            ? "IA: letra salva diverge da referência; reidentificar composição e ocorrências antes de reconstruir. Cadastro preservado."
            : plan.Disposition == SavedTimelineAuditDisposition.RebuildTiming
                ? "IA: todos os tempos divergem; proposta de reconstrução integral. Cadastro original preservado."
                : !plan.IsComparable
            ? "IA: não foi possível comparar integralmente a letra salva com a referência exata; cadastro preservado."
            : plan.Changes.Count > 0
                ? $"IA: {plan.PreservedCount} frases preservadas; {plan.Changes.Count} propostas de correção; {plan.UncertainCount} incertas. Cadastro original preservado."
                : plan.UncertainCount > 0
                    ? "IA: alguns tempos salvos exigem conferência; nenhum tempo foi alterado."
                    : "IA: tempos salvos conferem com o perfil exato; nenhuma alteração.";
        if (plan.Disposition == SavedTimelineAuditDisposition.CompleteMissingTiming &&
            SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(video, profile,
                durationSeconds, out var completion))
        {
            try
            {
                var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Lyravoxen", "SyncRepairCandidates");
                var path = SavedTimelineRepairJournal.PreserveCompletion(directory, video, profile, durationSeconds);
                _savedRepairOffer = (video, profile, path);
                message += $" Proposta de {completion.Count - video.Cues.Count} frase(s) faltante(s) preservada para conferência; cadastro intacto. Menu IA: Revisar correções de tempo.";
                AppLog.Info("[IA auditoria de cobertura] diário: " + Path.GetFileName(path));
            }
            catch (Exception ex)
            {
                AppLog.Error("Não foi possível preservar proposta de cobertura.", ex);
                message += " Proposta não gravada; cadastro intacto.";
            }
        }
        if (plan.IsComparable && plan.Changes.Count > 0)
        {
            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "SyncRepairCandidates");
            try
            {
                var evidencePath = SavedTimelineRepairJournal.Preserve(directory, video, profile, durationSeconds, plan);
                _savedRepairOffer = (video, profile, evidencePath);
                if (TryPersistExactValidatedYouTubeRepair(video, profile, durationSeconds))
                {
                    message = $"IA: {plan.PreservedCount} frases preservadas; {plan.Changes.Count} corrigidas e salvas a partir do perfil exato já validado.";
                    _savedRepairOffer = null;
                    AppLog.Info("[IA reparo seletivo] " + message);
                    PublishAiPreparationMessage(message);
                    LinkLyricsStatusText.Text = UrlLyricsHintText.Text = message;
                    return true;
                }
                message += " Menu IA: Revisar correções de tempo.";
            }
            catch (Exception ex)
            {
                AppLog.Error("Não foi possível preservar proposta seletiva de sincronização.", ex);
                message = "IA: divergências detectadas, mas a proposta não pôde ser gravada. Cadastro preservado.";
            }
        }
        AppLog.Info("[IA auditoria de tempos] " + plan.ReasonCode + "; rota=" + plan.Disposition + "; preservadas=" +
            plan.PreservedCount + "; correções candidatas=" + plan.Changes.Count + "; incertas=" + plan.UncertainCount);
        PublishAiPreparationMessage(message);
        LinkLyricsStatusText.Text = UrlLyricsHintText.Text = message;
        // Only matching, non-provisional saved cues may enrich word projection.
        return plan.IsComparable && !plan.RequiresReview;
    }

    // Safe automatic reuse of a previously validated profile, never a new model candidate.
    // Keep manual corrections, divergent copies and active playback out of this transaction.
    private bool TryPersistExactValidatedYouTubeRepair(LibraryVideo video, SyncProfile profile, double durationSeconds)
    {
        if (!ReferenceEquals(_currentVideo, video) || CurrentRecordingLyricsHeld ||
            SavedLyricsOptOutActiveForCurrentVideo || _lyricsEditorHasUnsavedChanges ||
            _manualDraftProjectionActive || _manualProjectionMode || _manualDraftActive ||
            _liveRecognition is not null || _isLocalAudioPlaying || _lastPlayerState == 1 ||
            !string.Equals(YouTubeLink.TryGetVideoId(video.Url), video.VideoId, StringComparison.Ordinal) ||
            !string.Equals(video.TrackName, MusicTrackBox.Text.Trim(), StringComparison.Ordinal) ||
            !string.Equals(video.Artist, MusicArtistBox.Text.Trim(), StringComparison.Ordinal) ||
            !string.Equals(video.Composer, MusicComposerBox.Text.Trim(), StringComparison.Ordinal) ||
            !SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(video, profile, durationSeconds, out var corrected))
            return false;
        // Existing save propagates to copies of the same VideoId; never overwrite divergent copies.
        var revision = SavedTimelineAuditCoalescer<string>.RevisionKey(video);
        bool SameCopy(LibraryVideo item) =>
            string.Equals(revision, SavedTimelineAuditCoalescer<string>.RevisionKey(item), StringComparison.Ordinal) &&
            System.Text.Json.JsonSerializer.Serialize(item.Sections) == System.Text.Json.JsonSerializer.Serialize(video.Sections) &&
            System.Text.Json.JsonSerializer.Serialize(item.ExecutionOrder) == System.Text.Json.JsonSerializer.Serialize(video.ExecutionOrder) &&
            System.Text.Json.JsonSerializer.Serialize(item.TimelineAdjustments) == System.Text.Json.JsonSerializer.Serialize(video.TimelineAdjustments);
        if (_library.SelectMany(folder => folder.Videos).Any(item => !item.IsOffline &&
                item.VideoId == video.VideoId && !SameCopy(item)))
            return false;
        var archive = _permanentLyrics?.Find(video.VideoId, video.Url);
        if (archive is not null && !SameCopy(archive)) return false;
        var previous = _cues.Select(CloneLyricCue).ToArray();
        _cues.Clear();
        _cues.AddRange(corrected.Select(CloneLyricCue));
        if (!TryPersistCurrentCues())
        {
            _cues.Clear();
            _cues.AddRange(previous);
            RefreshCueList();
            return false;
        }
        ResetLyricsEditorDraftFromCurrentVideo();
        ApplyDraftCueTimesToCards(_cues);
        RefreshCueList();
        _lastAutomaticCue = -1;
        return true;
    }

    // Explicit local operator action. Never changes the live cue list or saves
    // a recording. The ordinary Cadastro de Letras review/save path owns that.
    private void ReviewSavedTimelineRepair_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_savedRepairOffer is not { } offer || !ReferenceEquals(_currentVideo, offer.Video))
        {
            StatusText.Text = "Nenhuma proposta verificada para esta gravação. Carregue a música e aguarde a conferência IA.";
            return;
        }
        var mediaToken = _linkCheckToken;
        bool CanReview() => mediaToken == _linkCheckToken &&
            _savedRepairOffer is { } latest && string.Equals(latest.Path, offer.Path, StringComparison.Ordinal) &&
            ReferenceEquals(latest.Profile, offer.Profile) && ReferenceEquals(_currentVideo, offer.Video) &&
            !CurrentRecordingLyricsHeld && !SavedLyricsOptOutActiveForCurrentVideo &&
            !_lyricsEditorHasUnsavedChanges && !_manualDraftProjectionActive &&
            !_manualProjectionMode && !_manualDraftActive && _liveRecognition is null &&
            !_isLocalAudioPlaying && _lastPlayerState != 1;
        double Duration() => offer.Video.IsOffline
            ? LocalAudioPlayer.NaturalDuration.HasTimeSpan ? LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0
            : _playerDurationSeconds;
        if (!CanReview())
        {
            StatusText.Text = "Pause a reprodução e encerre a edição pendente para revisar a proposta no Windows.";
            return;
        }
        try
        {
            var coverage = Path.GetFileName(offer.Path).StartsWith("coverage-v1-", StringComparison.Ordinal);
            var coverageDraft = coverage ? SavedTimelineRepairJournal.BuildCompletionDraft(offer.Path, offer.Video,
                offer.Profile, Duration()) : null;
            var evidence = coverage ? null : SavedTimelineRepairJournal.OpenVerified(offer.Path);
            // Verify before presenting text; never display a previous recording's proposal.
            if (evidence is not null)
                _ = SavedTimelineRepairJournal.BuildReviewDraft(offer.Path, offer.Video, offer.Profile,
                    Duration(), evidence.Changes.Select(change => change.CueIndex).ToArray());
            var dialog = new System.Windows.Window
            {
                Owner = this, Title = "Revisar correções de tempo", Width = 670, Height = 430,
                MinWidth = 380, MinHeight = 280, WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false
            };
            var panel = new WpfControls.DockPanel { Margin = new System.Windows.Thickness(14) };
            var summary = new WpfControls.TextBlock
            {
                Text = coverageDraft is not null
                    ? $"{coverageDraft.Count - offer.Video.Cues.Count} frases faltantes propostas. Confira a sequência completa, com os tempos originais preservados. Preparar rascunho não altera o cadastro nem o telão."
                    : $"{evidence!.PreservedCount} frases preservadas; {evidence.Changes.Length} propostas. Selecione apenas as correções que deseja conferir. A letra e o telão não serão alterados neste passo.",
                TextWrapping = System.Windows.TextWrapping.Wrap, Margin = new System.Windows.Thickness(0, 0, 0, 12)
            };
            WpfControls.DockPanel.SetDock(summary, WpfControls.Dock.Top);
            panel.Children.Add(summary);
            var actions = new WpfControls.StackPanel { Orientation = WpfControls.Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Right, Margin = new System.Windows.Thickness(0, 10, 0, 0) };
            WpfControls.DockPanel.SetDock(actions, WpfControls.Dock.Bottom);
            panel.Children.Add(actions);
            var list = new WpfControls.ListBox { SelectionMode = WpfControls.SelectionMode.Multiple };
            if (coverageDraft is not null)
            {
                // Full ordered candidate; partial acceptance may lose coverage or change occurrence identity.
                foreach (var cue in coverageDraft)
                    list.Items.Add(new WpfControls.ListBoxItem
                    {
                        Content = new WpfControls.TextBlock
                        {
                            Text = $"{cue.Seconds:0.00}s | {cue.Text}" + (cue.NeedsReview ? " (conferir)" : ""),
                            TextWrapping = System.Windows.TextWrapping.Wrap
                        }
                    });
            }
            else foreach (var change in evidence!.Changes)
            {
                var item = new WpfControls.ListBoxItem
                {
                    Tag = change.CueIndex,
                    Content = new WpfControls.TextBlock
                    {
                        Text = $"{change.CueIndex + 1}. {change.OriginalSeconds:0.00}s → {change.ProposedSeconds:0.00}s  |  {evidence.Original.Cues[change.CueIndex].Text}",
                        TextWrapping = System.Windows.TextWrapping.Wrap
                    }
                };
                list.Items.Add(item);
            }
            var cancel = new WpfControls.Button { Content = "Cancelar", IsCancel = true, Padding = new System.Windows.Thickness(12, 5, 12, 5) };
            var stage = new WpfControls.Button { Content = "Preparar rascunho", IsEnabled = coverage, Padding = new System.Windows.Thickness(12, 5, 12, 5), Margin = new System.Windows.Thickness(8, 0, 0, 0) };
            actions.Children.Add(cancel);
            actions.Children.Add(stage);
            list.SelectionChanged += (_, _) => stage.IsEnabled = coverage || list.SelectedItems.Count > 0;
            stage.Click += (_, _) => dialog.DialogResult = true;
            panel.Children.Add(list);
            dialog.Content = panel;
            if (dialog.ShowDialog() != true) return;
            if (!CanReview()) throw new InvalidDataException("A gravação ou o estado de edição mudou durante a revisão.");
            var selected = coverage ? Array.Empty<int>() :
                list.SelectedItems.Cast<WpfControls.ListBoxItem>().Select(item => (int)item.Tag).ToArray();
            var draftCues = coverage
                ? SavedTimelineRepairJournal.BuildCompletionDraft(offer.Path, offer.Video, offer.Profile, Duration())
                : SavedTimelineRepairJournal.BuildReviewDraft(offer.Path, offer.Video, offer.Profile, Duration(), selected);
            // Preserve the complete source snapshot and use the existing isolated draft.
            // Do not touch _cues, the player, Holyrics, or the saved archive.
            _lyricsEditorDraft = LyricsEditorDraft.From(offer.Video);
            _lyricsTimelineDraftOwner = offer.Video;
            _lyricsEditorDraft.Cues = draftCues.Select(CloneLyricCue).ToList();
            var wasLoading = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try
            {
                MusicTrackBox.Text = _lyricsEditorDraft.TrackName;
                MusicArtistBox.Text = _lyricsEditorDraft.Artist;
                MusicComposerBox.Text = _lyricsEditorDraft.Composer;
                ManualLyricsBox.Text = _lyricsEditorDraft.FullLyrics;
            }
            finally { _lyricsEditorLoadingDraft = wasLoading; }
            _savedLyricsReviewVideoId = offer.Video.VideoId;
            _manualDraftCues.Clear();
            _manualDraftCues.AddRange(draftCues.Select(CloneLyricCue));
            _manualDraftCuesPendingSave = true;
            ApplyDraftCueTimesToCards(draftCues);
            SetLyricsEditorDirty("Proposta de sincronismo preparada no rascunho; confira antes de salvar. Nenhum tempo foi aplicado ao Ao Vivo.");
            _legacyCueDraftPendingSave = true;
            UpdateLyricsEditorAvailability();
            LyricsEditorStatus.Text = coverage
                ? $"{draftCues.Count - offer.Video.Cues.Count} frases faltantes propostas em rascunho. Confira tempos e ocorrências; a sincronização salva permanece intacta."
                : $"{selected.Length} correções propostas em rascunho. Revise ou cancele; a sincronização salva permanece intacta.";
            WorkspaceTabs.SelectedItem = ManualSyncTab;
            StatusText.Text = LyricsEditorStatus.Text;
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao preparar revisão seletiva.", ex);
            StatusText.Text = "Proposta indisponível ou desatualizada. Faça nova conferência; a gravação salva foi preservada.";
        }
    }
}
