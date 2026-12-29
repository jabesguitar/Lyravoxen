using System.IO;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;
using System.Text.RegularExpressions;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly List<WordCue> _manualDraftWordCues = new();
    private double _manualDraftWordConfidenceTotal;
    private int _manualDraftWordAlignmentCount;

    private void ResetAiWordDraft()
    {
        _manualDraftWordCues.Clear();
        _manualDraftWordConfidenceTotal = 0;
        _manualDraftWordAlignmentCount = 0;
    }

    private void CaptureAiWordCues(string expectedLine, IReadOnlyList<WordCue>? recognizedWords)
    {
        if (string.IsNullOrWhiteSpace(expectedLine) || recognizedWords is null || recognizedWords.Count == 0)
            return;

        var alignment = WordCueAligner.AlignLine(expectedLine, recognizedWords);
        if (alignment.LexicalSimilarity < 0.55 || alignment.Cues.Count == 0)
            return;

        foreach (var cue in alignment.Cues)
        {
            var duplicate = _manualDraftWordCues.Any(existing =>
                Math.Abs(existing.StartSeconds - cue.StartSeconds) <= 0.12 &&
                string.Equals(existing.Text, cue.Text, StringComparison.OrdinalIgnoreCase));
            if (!duplicate) _manualDraftWordCues.Add(cue);
        }

        _manualDraftWordCues.Sort((left, right) => left.StartSeconds.CompareTo(right.StartSeconds));
        _manualDraftWordConfidenceTotal += alignment.LexicalSimilarity;
        _manualDraftWordAlignmentCount++;
    }

    private async Task<bool> SaveAiSyncDraftProfileAsync()
    {
        var targetVideo = _currentVideo;
        var lyrics = ManualLyricsBox.Text.Trim();
        if (targetVideo is null || _manualDraftWordCues.Count == 0 || string.IsNullOrWhiteSpace(lyrics))
            return false;
        var expectedWordCount = Regex.Matches(lyrics, @"[\p{L}\p{N}]+").Count;
        if (expectedWordCount <= 0)
        {
            ManualSyncProgressText.Text = "Não foi possível calcular a quantidade de palavras da letra; o perfil não será validado.";
            return false;
        }

        var words = _manualDraftWordCues
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .Select(CloneWordCue)
            .ToList();
        if (words.Count == 0 || !WordCueTimelineValidator.IsValid(words))
        {
            ManualSyncProgressText.Text = "O alinhamento por palavra foi preservado como rascunho, mas contém intervalos inconsistentes e não pode ser validado.";
            AppLog.Error("[IA word cues] Rascunho não persistido: linha do tempo de palavras inválida.");
            return false;
        }

        var forcedAlignmentUsed = false;
        WhisperXAlignmentResult? forcedAlignmentResult = null;
        var localAudioPath = targetVideo.LocalPath;
        if (!string.IsNullOrWhiteSpace(localAudioPath) && File.Exists(localAudioPath))
        {
            try
            {
                ManualSyncProgressText.Text = "Conferindo alinhador WhisperX local opcional; nenhum modelo será baixado nesta etapa.";
                using var cancellation = new CancellationTokenSource();
                forcedAlignmentResult = await WhisperXForcedAlignmentClient.TryAlignConfiguredAsync(
                    localAudioPath, lyrics, cancellation.Token);
                if (forcedAlignmentResult is not null &&
                    forcedAlignmentResult.LexicalCoverage >= 0.90 &&
                    forcedAlignmentResult.Words.Count > 0 &&
                    WordCueTimelineValidator.IsValid(forcedAlignmentResult.Words))
                {
                    words = forcedAlignmentResult.Words.Select(CloneWordCue).ToList();
                    forcedAlignmentUsed = true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("[IA word cues] WhisperX opcional falhou; mantendo timestamps ASR por palavra.", ex);
            }
        }

        var arrangementFingerprint = "";
        if (!string.IsNullOrWhiteSpace(localAudioPath) && File.Exists(localAudioPath))
        {
            try
            {
                var previousAudioHash = targetVideo.AudioContentHash;
                var previousArrangementHash = targetVideo.ArrangementHash;
                var previousArrangementFeatures = targetVideo.ArrangementFeatures;
                arrangementFingerprint = await LocalAudioFingerprintService.EnsureFingerprintAsync(targetVideo);
                if (!string.Equals(previousAudioHash, targetVideo.AudioContentHash, StringComparison.Ordinal) ||
                    !string.Equals(previousArrangementHash, targetVideo.ArrangementHash, StringComparison.Ordinal) ||
                    !string.Equals(previousArrangementFeatures, targetVideo.ArrangementFeatures, StringComparison.Ordinal))
                    SaveLibrary();
            }
            catch (Exception ex)
            {
                AppLog.Error("[IA word cues] Fingerprint local indisponível; o perfil ficará sem identidade criptográfica de áudio.", ex);
            }
        }

        var sourceVideoId = YouTubeLink.TryGetVideoId(targetVideo.Url);
        if (sourceVideoId is null || !string.Equals(sourceVideoId, targetVideo.VideoId, StringComparison.Ordinal))
        {
            var typedSourceId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
            sourceVideoId = string.Equals(typedSourceId, targetVideo.VideoId, StringComparison.Ordinal)
                ? typedSourceId : null;
        }
        var sourceDurationSeconds = sourceVideoId is not null && _playerDurationSeconds > 0
            ? _playerDurationSeconds : 0;
        var compositionKey = SyncProfileStore.BuildCompositionKey(
            MusicTrackBox.Text, MusicArtistBox.Text, targetVideo.Composer);
        var lyricsRevision = SyncProfileStore.ComputeLyricsRevision(lyrics);
        if (compositionKey.Length == 0 || lyricsRevision.Length == 0)
        {
            ManualSyncProgressText.Text = "Tempos por palavra reconhecidos, mas faltam música, intérprete ou letra para identificar o perfil.";
            return false;
        }

        // Confidence stores lexical compatibility for the final cue source, never calibrated acoustic confidence.
        var profileLexicalCompatibility = forcedAlignmentUsed && forcedAlignmentResult is not null
            ? forcedAlignmentResult.LexicalCoverage
            : _manualDraftWordAlignmentCount == 0
                ? words.Average(word => word.Confidence)
                : _manualDraftWordConfidenceTotal / _manualDraftWordAlignmentCount;

        var profile = new SyncProfile
        {
            CompositionKey = compositionKey,
            ArrangementFingerprint = arrangementFingerprint,
            SourceVideoId = sourceVideoId ?? "",
            SourceDurationSeconds = sourceDurationSeconds,
            ArrangementSignature = targetVideo.ArrangementFeatures ?? "",
            LyricsRevision = lyricsRevision,
            ExpectedWordCount = expectedWordCount,
            EngineVersion = forcedAlignmentUsed
                ? "whisperx-pt-forced-alignment-v1"
                : "whisper.net-1.8.1-token-timestamps",
            ReferenceDescription = forcedAlignmentUsed
                ? $"WhisperX local/CPU em português; cobertura de palavras {Math.Min(1.0, words.Count / (double)expectedWordCount):P0}; similaridade lexical {forcedAlignmentResult.LexicalCoverage:P0}; exige revisão humana."
                : string.IsNullOrWhiteSpace(arrangementFingerprint)
                    ? sourceVideoId is not null && sourceDurationSeconds > 0
                        ? "Rascunho ASR com ID exato do vídeo e duração do player; exige revisão humana."
                        : "Rascunho ASR por token sem identidade exata de gravação; exige revisão humana."
                    : "Rascunho ASR com fingerprint SHA-256 do arquivo local; exige revisão humana.",
            Status = SyncProfileStatus.NeedsReview,
            Confidence = profileLexicalCompatibility,
            AlignmentCpuPercent = forcedAlignmentResult?.Resources?.CpuPercent,
            AlignmentRamMb = forcedAlignmentResult?.Resources?.RamMb,
            AlignmentElapsedSeconds = forcedAlignmentResult?.Resources?.ElapsedSeconds,
            AlignmentModel = forcedAlignmentResult?.AlignmentModel ?? "",
            Words = words
        };

        try
        {
            var existingProfiles = await SyncProfileStore.FindCandidatesAsync(
                SyncProfileStore.DefaultDirectory, compositionKey);
            var exactExisting = existingProfiles.FirstOrDefault(candidate =>
                string.Equals(candidate.LyricsRevision, lyricsRevision, StringComparison.Ordinal) &&
                ((!string.IsNullOrWhiteSpace(arrangementFingerprint) &&
                  string.Equals(candidate.ArrangementFingerprint, arrangementFingerprint, StringComparison.OrdinalIgnoreCase)) ||
                 (string.IsNullOrWhiteSpace(arrangementFingerprint) && !string.IsNullOrWhiteSpace(sourceVideoId) &&
                  string.IsNullOrWhiteSpace(candidate.ArrangementFingerprint) &&
                  string.Equals(candidate.SourceVideoId, sourceVideoId, StringComparison.Ordinal) &&
                  sourceDurationSeconds > 0 && candidate.SourceDurationSeconds > 0 &&
                  Math.Abs(candidate.SourceDurationSeconds - sourceDurationSeconds) <= 0.5)));
            if (exactExisting?.Status == SyncProfileStatus.Validated)
            {
                ManualSyncProgressText.Text = "Já existe um perfil exato validado; ele foi preservado sem sobrescrita.";
                return false;
            }
            if (exactExisting is not null)
            {
                profile.ProfileId = exactExisting.ProfileId;
                profile.CreatedAtUtc = exactExisting.CreatedAtUtc;
            }
            await SyncProfileStore.SaveAsync(profile);
            if (ReferenceEquals(_currentVideo, targetVideo))
            {
                ManualSyncProgressText.Text =
                    $"Rascunho IA salvo: {profile.Words.Count}/{expectedWordCount} palavras · cobertura {Math.Min(1.0, profile.Words.Count / (double)expectedWordCount):P0} · compatibilidade textual {profile.Confidence:P0} · NeedsReview. Revise antes de aplicar.";
                StatusText.Text = "Sincronização por palavra preparada e salva para revisão. Nenhum tempo foi aplicado automaticamente.";
            }
            AppLog.Info($"[IA word cues] Perfil NeedsReview salvo: {profile.Words.Count} palavras; fingerprint={(string.IsNullOrWhiteSpace(arrangementFingerprint) ? "ausente" : "SHA-256")}; engine={profile.EngineVersion}.");
            return true;
        }
        catch (Exception ex)
        {
            AppLog.Error("[IA word cues] Falha ao salvar perfil NeedsReview.", ex);
            if (ReferenceEquals(_currentVideo, targetVideo))
                ManualSyncProgressText.Text = "Não foi possível salvar o perfil IA: " + ex.Message;
            return false;
        }
    }

    private async void ValidateAiSyncProfile_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue uma música antes de revisar o perfil IA.";
            return;
        }

        var targetVideo = _currentVideo;
        if (CurrentRecordingLyricsHeld || _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive)
        {
            StatusText.Text = "Salve ou descarte o rascunho e resolva a suspensão da letra antes de aplicar um perfil IA.";
            return;
        }
        var mediaToken = _linkCheckToken;
        var originalRevision = targetVideo.LyricsRevision;
        var originalFingerprint = RecordingLyricsHoldStore.Fingerprint(targetVideo);
        var track = MusicTrackBox.Text.Trim();
        var artist = MusicArtistBox.Text.Trim();
        var compositionKey = SyncProfileStore.BuildCompositionKey(track, artist, targetVideo.Composer);
        var lyricsRevision = SyncProfileStore.ComputeLyricsRevision(ManualLyricsBox.Text);
        if (compositionKey.Length == 0 || lyricsRevision.Length == 0)
        {
            StatusText.Text = "Preencha música, intérprete e letra antes de revisar o perfil IA.";
            return;
        }

        bool ApprovalStillCurrent() => mediaToken == _linkCheckToken &&
            ReferenceEquals(_currentVideo, targetVideo) && !CurrentRecordingLyricsHeld &&
            !_lyricsEditorHasUnsavedChanges && !_manualDraftProjectionActive &&
            string.Equals(originalRevision, targetVideo.LyricsRevision, StringComparison.Ordinal) &&
            string.Equals(originalFingerprint, RecordingLyricsHoldStore.Fingerprint(targetVideo), StringComparison.Ordinal) &&
            string.Equals(compositionKey, SyncProfileStore.BuildCompositionKey(
                MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim(), targetVideo.Composer), StringComparison.Ordinal) &&
            string.Equals(lyricsRevision, SyncProfileStore.ComputeLyricsRevision(ManualLyricsBox.Text), StringComparison.Ordinal);
        try
        {
            var candidates = await SyncProfileStore.FindCandidatesAsync(
                SyncProfileStore.DefaultDirectory, compositionKey);
            if (!ApprovalStillCurrent()) return;
            var draft = candidates.FirstOrDefault(profile =>
                profile.Status == SyncProfileStatus.NeedsReview &&
                string.Equals(profile.LyricsRevision, lyricsRevision, StringComparison.Ordinal));
            if (draft is null)
            {
                StatusText.Text = "Nenhum perfil NeedsReview corresponde exatamente à composição e à revisão atual da letra.";
                return;
            }

            var hasLocalAudio = !string.IsNullOrWhiteSpace(targetVideo.LocalPath) && File.Exists(targetVideo.LocalPath);
            var fingerprint = "";
            if (hasLocalAudio)
            {
                fingerprint = await LocalAudioFingerprintService.EnsureFingerprintAsync(targetVideo);
                if (!ApprovalStillCurrent()) return;
                SaveLibrary();
            }

            var sourceVideoId = YouTubeLink.TryGetVideoId(targetVideo.Url);
            if (sourceVideoId is null || !string.Equals(sourceVideoId, targetVideo.VideoId, StringComparison.Ordinal))
            {
                var typedSourceId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
                sourceVideoId = string.Equals(typedSourceId, targetVideo.VideoId, StringComparison.Ordinal)
                    ? typedSourceId : null;
            }
            var sourceDurationSeconds = sourceVideoId is not null && _playerDurationSeconds > 0
                ? _playerDurationSeconds : 0;

            string reason;
            var localIdentity = hasLocalAudio && !string.IsNullOrWhiteSpace(fingerprint) &&
                string.Equals(draft.ArrangementFingerprint, fingerprint, StringComparison.Ordinal);
            var sourceIdentity = !localIdentity && sourceVideoId is not null && sourceDurationSeconds > 0 &&
                string.IsNullOrWhiteSpace(draft.ArrangementFingerprint) &&
                string.Equals(draft.SourceVideoId, sourceVideoId, StringComparison.Ordinal) &&
                Math.Abs(draft.SourceDurationSeconds - sourceDurationSeconds) <= 0.5;
            var canValidate = localIdentity
                ? SyncProfileStore.CanValidateDraft(draft, compositionKey, fingerprint, lyricsRevision, 0.90, out reason)
                : sourceIdentity
                    ? SyncProfileStore.CanValidateDraftForSourceVideo(
                        draft, compositionKey, sourceVideoId!, sourceDurationSeconds, lyricsRevision, 0.90, out reason)
                    : FailValidation("O áudio local/fingerprint ou o ID e a duração exatos do vídeo não correspondem.", out reason);
            if (!canValidate)
            {
                StatusText.Text = reason;
                ManualSyncProgressText.Text = "Perfil IA não aprovado: " + reason;
                return;
            }

            var previousStatus = draft.Status;
            draft.Status = SyncProfileStatus.Validated;
            IReadOnlyList<LyricCue> phraseCues;
            var canProject = localIdentity
                ? ValidatedSyncProfileApplicator.TryCreatePhraseCues(
                    draft, compositionKey, fingerprint, lyricsRevision, out phraseCues)
                : ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo(
                    draft, compositionKey, sourceVideoId!, sourceDurationSeconds, lyricsRevision, out phraseCues);
            draft.Status = previousStatus;
            if (!canProject || phraseCues.Count == 0)
            {
                StatusText.Text = "O perfil passou pela identidade inicial, mas não gerou uma sequência de frases segura para projeção.";
                return;
            }

            var sample = string.Join(Environment.NewLine, draft.Words.Take(12).Select(word =>
                $"{FormatAiWordTime(word.StartSeconds)}–{FormatAiWordTime(word.EndSeconds)}  {word.Text} · CTC {(word.AlignmentScore.HasValue ? word.AlignmentScore.Value.ToString("P0") : "N/D")}"));
            var orderedAcousticScores = draft.Words
                .Where(word => word.AlignmentScore.HasValue)
                .Select(word => word.AlignmentScore.GetValueOrDefault())
                .OrderBy(score => score)
                .ToArray();
            double? medianAcousticScore = orderedAcousticScores.Length == 0
                ? null
                : orderedAcousticScores.Length % 2 == 1
                    ? orderedAcousticScores[orderedAcousticScores.Length / 2]
                    : (orderedAcousticScores[orderedAcousticScores.Length / 2 - 1] +
                       orderedAcousticScores[orderedAcousticScores.Length / 2]) / 2d;
            var lowAcousticScoreCount = draft.Words.Count(word =>
                word.AlignmentScore.HasValue && word.AlignmentScore.Value < 0.3);
            var missingAcousticScoreCount = draft.Words.Count - orderedAcousticScores.Length;
            var acousticScoreSummary = medianAcousticScore.HasValue
                ? $"Score CTC diagnóstico (não calibrado): mediana {medianAcousticScore.Value:P0}; {lowAcousticScoreCount} abaixo de 30%; {missingAcousticScoreCount} sem score."
                : "Score CTC diagnóstico: não medido neste alinhamento.";
            var replaceWarning = CurrentVideoHasSavedSynchronization()
                ? Environment.NewLine + Environment.NewLine + "ATENÇÃO: a aprovação substituirá os tempos de frase atualmente salvos nesta gravação."
                : "";
            var confirmation = System.Windows.MessageBox.Show(
                this,
                $"Confira as primeiras {Math.Min(12, draft.Words.Count)} palavras e seus tempos. Compatibilidade textual média: {draft.Confidence:P0}.{Environment.NewLine}{acousticScoreSummary}{Environment.NewLine}{Environment.NewLine}{sample}{replaceWarning}{Environment.NewLine}{Environment.NewLine}Aprovar este perfil exato e aplicar {phraseCues.Count} blocos de projeção?",
                "Revisar e aplicar sincronização IA",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);
            if (confirmation != System.Windows.MessageBoxResult.Yes || !ApprovalStillCurrent()) return;
            bool IdentityStillCurrent() => localIdentity
                ? !string.IsNullOrWhiteSpace(targetVideo.LocalPath) &&
                  string.Equals(targetVideo.AudioContentHash, fingerprint, StringComparison.Ordinal) &&
                  LocalAudioFingerprintService.IsCacheValid(targetVideo.LocalPath, fingerprint,
                      targetVideo.AudioContentHashFileLength, targetVideo.AudioContentHashLastWriteUtcTicks)
                : string.Equals(targetVideo.VideoId, sourceVideoId, StringComparison.Ordinal) &&
                  Math.Abs(_playerDurationSeconds - sourceDurationSeconds) <= 0.05;
            if (!IdentityStillCurrent()) return;

            var validated = localIdentity
                ? SyncProfileStore.TryValidateDraft(draft, compositionKey, fingerprint, lyricsRevision, 0.90, out reason)
                : SyncProfileStore.TryValidateDraftForSourceVideo(
                    draft, compositionKey, sourceVideoId!, sourceDurationSeconds, lyricsRevision, 0.90, out reason);
            if (!validated)
            {
                StatusText.Text = "O perfil não foi aprovado: " + reason;
                return;
            }

            await SyncProfileStore.SaveAsync(draft);
            if (!ApprovalStillCurrent() || !IdentityStillCurrent()) return;

            var previousLiveCues = _cues.Select(CloneLyricCue).ToArray();
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(phraseCues));
            if (!TryPersistCurrentCues())
            {
                _cues.Clear();
                _cues.AddRange(previousLiveCues);
                RefreshCueList();
                StatusText.Text = "Perfil aprovado e salvo separadamente, mas a biblioteca não foi gravada. A sincronização anterior continua ativa.";
                return;
            }
            ClearHolyricsWordSlides();
            ResetLyricsEditorDraftFromCurrentVideo();
            ApplyDraftCueTimesToCards(_cues);
            RefreshCueList();
            var appliedWords = draft.Words.Select(CloneWordCue).ToList();
            _activeWordCues = appliedWords;
            await EnsureHolyricsWordSlidesAsync();
            if (mediaToken != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
                !ReferenceEquals(_activeWordCues, appliedWords)) return;
            UpdateLyricsEditorAvailability();
            UpdateLyricsSaveState();
            if (_isLocalAudioPlaying)
            {
                _lastAutomaticCue = -1;
                ProcessAudioCue();
            }

            ManualSyncProgressText.Text = $"Perfil IA Validated e aplicado: {draft.Words.Count} palavras convertidas em {_cues.Count} blocos. Identidade exata e revisão humana registradas.";
            StatusText.Text = "Sincronização IA aprovada e aplicada à gravação correspondente. A reprodução não foi reiniciada.";
            AppLog.Info($"[IA word cues] Perfil {draft.ProfileId} validado e aplicado; source={(localIdentity ? "local SHA-256" : "YouTube ID + duração")}; words={draft.Words.Count}; phrases={_cues.Count}.");
        }
        catch (Exception ex)
        {
            AppLog.Error("[IA word cues] Falha na revisão/aplicação do perfil.", ex);
            if (mediaToken == _linkCheckToken && ReferenceEquals(_currentVideo, targetVideo))
                StatusText.Text = "Não foi possível revisar o perfil IA: " + ex.Message;
        }
    }

    private static string FormatAiWordTime(double seconds) =>
        TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss\.ff");

    private static bool FailValidation(string message, out string reason)
    {
        reason = message;
        return false;
    }

    private static WordCue CloneWordCue(WordCue word) => new()
    {
        StartSeconds = word.StartSeconds,
        EndSeconds = word.EndSeconds,
        Text = word.Text,
        Confidence = word.Confidence,
        AlignmentScore = word.AlignmentScore
    };
}
