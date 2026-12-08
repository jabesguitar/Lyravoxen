using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly LyricsCloudSyncService _lyricsCloudSync = new();
    private DispatcherTimer? _lyricsCloudSyncTimer;
    private bool _lyricsCloudSyncBusy;
    private bool _lyricsCloudSyncUiInitializing;
    private bool _lyricsCloudSyncHasFailure;

    private void InitializeLyricsCloudSync()
    {
        _lyricsCloudSyncUiInitializing = true;
        LyricsSyncEnabledCheckBox.IsChecked = _whatsApp.LyricsCloudSyncEnabled;
        _lyricsCloudSyncUiInitializing = false;

        _lyricsCloudSyncTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(40) };
        _lyricsCloudSyncTimer.Tick += async (_, _) => await RunLyricsCloudSyncAsync(showStatus: false);
        Loaded += async (_, _) =>
        {
            UpdateLyricsCloudSyncStatus();
            if (!_whatsApp.LyricsCloudSyncEnabled) return;
            if (EnsureExistingLyricsHaveCloudRevision() && !SaveLibrary())
                UpdateLyricsCloudSyncStatus("Não foi possível preparar as revisões antigas para sincronização. A biblioteca local foi preservada.");
            _lyricsCloudSyncTimer.Start();
            await RunLyricsCloudSyncAsync(showStatus: false);
        };
    }

    private void StopLyricsCloudSync()
    {
        _lyricsCloudSyncTimer?.Stop();
    }

    private void LyricsCloudSyncEnabled_Changed(object sender, RoutedEventArgs e)
    {
        if (_lyricsCloudSyncUiInitializing || LyricsSyncEnabledCheckBox is null) return;
        _whatsApp.LyricsCloudSyncEnabled = LyricsSyncEnabledCheckBox.IsChecked == true;
        _whatsApp.Save();

        if (_whatsApp.LyricsCloudSyncEnabled)
        {
            if (!CloudConfigured)
            {
                UpdateLyricsCloudSyncStatus("Ative primeiro Pedidos pela internet e informe o mesmo endereço e senha em todos os aparelhos.");
                return;
            }

            var initialized = EnsureExistingLyricsHaveCloudRevision();
            if (initialized && !SaveLibrary())
            {
                UpdateLyricsCloudSyncStatus("A opção foi ativada, mas a biblioteca não foi salva. A sincronização tentará novamente.");
                return;
            }
            _lyricsCloudSyncTimer?.Start();
            _ = RunLyricsCloudSyncAsync(showStatus: true);
        }
        else
        {
            _lyricsCloudSyncTimer?.Stop();
            UpdateLyricsCloudSyncStatus("Sincronização entre aparelhos pausada. Os dados locais continuam disponíveis.");
        }
    }

    private async void LyricsCloudSyncNow_Click(object sender, RoutedEventArgs e)
    {
        await RunLyricsCloudSyncAsync(showStatus: true);
    }

    private bool EnsureExistingLyricsHaveCloudRevision()
    {
        var changed = false;
        foreach (var video in _library.SelectMany(folder => folder.Videos))
        {
            if (video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
                (string.IsNullOrWhiteSpace(video.FullLyrics) && video.Cues.Count == 0) ||
                !string.IsNullOrWhiteSpace(video.LyricsRevision))
                continue;
            MarkLyricsRevision(video);
            changed = true;
        }
        return changed;
    }

    private void MarkLyricsRevision(LibraryVideo video)
    {
        if (video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId)) return;
        video.LyricsRevision = Guid.NewGuid().ToString("N");
        video.LyricsModifiedAtUtc = DateTime.UtcNow;
        video.LyricsModifiedByDevice = _lyricsCloudSync.DeviceId;
    }

    private async Task RunLyricsCloudSyncAsync(bool showStatus)
    {
        if (_lyricsCloudSyncBusy || !_whatsApp.LyricsCloudSyncEnabled) return;
        if (!CloudConfigured)
        {
            UpdateLyricsCloudSyncStatus("Configure Pedidos pela internet: o endereço HTTPS e a senha ADMIN_TOKEN serão compartilhados entre os aparelhos.");
            return;
        }

        _lyricsCloudSyncBusy = true;
        try
        {
            var received = 0;
            var updated = 0;
            var changed = false;

            // Lotes limitados evitam uma operação longa bloquear o restante do aplicativo.
            for (var page = 0; page < 5; page++)
            {
                var pull = await _lyricsCloudSync.PullAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken);
                if (!pull.Ok)
                {
                    _lyricsCloudSyncHasFailure = true;
                    UpdateLyricsCloudSyncStatus(pull.Message);
                    return;
                }

                received += pull.Items.Count;
                foreach (var incoming in pull.Items)
                {
                    var outcome = ApplyIncomingCloudLyrics(incoming);
                    updated += outcome.Updated ? 1 : 0;
                    changed |= outcome.Changed;
                    if (outcome.LocalRevision == incoming.Revision)
                        _lyricsCloudSync.AcknowledgePulled(incoming);
                }

                if (pull.Items.Count > 0)
                {
                    // Só avança o cursor depois de confirmar a persistência local.
                    if (!SaveLibrary())
                    {
                        _lyricsCloudSyncHasFailure = true;
                        UpdateLyricsCloudSyncStatus("Recebi alterações, mas não consegui gravar a biblioteca neste computador. O lote será tentado novamente.");
                        return;
                    }
                    _lyricsCloudSync.CommitCursor(pull.Cursor);
                    var folderId = (LibraryFolderList.SelectedItem as LibraryFolder)?.Id;
                    RefreshFolders(folderId);
                    RefreshLibrarySongs();
                }
                else
                {
                    if (pull.Cursor != _lyricsCloudSync.Cursor)
                        _lyricsCloudSync.CommitCursor(pull.Cursor);
                    break;
                }

                if (pull.Items.Count < 100) break;
            }

            var pending = _lyricsCloudSync.GetPendingItems(_library.SelectMany(folder => folder.Videos));
            var push = await _lyricsCloudSync.PushAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken, pending);
            if (!push.Ok)
            {
                _lyricsCloudSyncHasFailure = true;
                UpdateLyricsCloudSyncStatus(push.Message);
                return;
            }

            _lyricsCloudSyncHasFailure = false;
            var message = received == 0 && pending.Count == 0
                ? "Biblioteca sincronizada. Nenhuma alteração nova."
                : $"{updated} atualização(ões) recebida(s); {pending.Count} revisão(ões) enviada(s).";
            UpdateLyricsCloudSyncStatus(message);
            if (showStatus)
                StatusText.Text = "Sincronização de letras concluída: " + message;
        }
        catch (Exception ex)
        {
            _lyricsCloudSyncHasFailure = true;
            AppLog.Error("Sincronização entre aparelhos falhou", ex);
            UpdateLyricsCloudSyncStatus("Falha inesperada. Confira o Relatório do Lyravoxen.");
        }
        finally
        {
            _lyricsCloudSyncBusy = false;
        }
    }

    private (bool Updated, bool Changed, string LocalRevision) ApplyIncomingCloudLyrics(LyricsCloudSyncItem incoming)
    {
        if (string.IsNullOrWhiteSpace(incoming.VideoId) || string.IsNullOrWhiteSpace(incoming.Revision))
            return (false, false, "");

        var matches = _library.SelectMany(folder => folder.Videos)
            .Where(video => !video.IsOffline && string.Equals(video.VideoId, incoming.VideoId, StringComparison.Ordinal))
            .ToList();

        if (matches.Count == 0)
        {
            var folder = _library.FirstOrDefault(item =>
                string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
            if (folder is null)
            {
                folder = new LibraryFolder { Name = "Músicas sincronizadas" };
                _library.Add(folder);
            }
            var created = CreateLibraryVideoFromCloud(incoming);
            folder.Videos.Add(created);
            if (_currentVideo is not null &&
                string.Equals(_currentVideo.VideoId, incoming.VideoId, StringComparison.Ordinal))
            {
                ApplyCloudItemToVideo(_currentVideo, incoming);
                if (!_lyricsEditorHasUnsavedChanges)
                    RefreshLyricsEditorFromCurrentVideo();
                else
                    LyricsEditorStatus.Text = "Esta música foi recebida da biblioteca compartilhada. Seu rascunho local foi preservado; descarte ou salve antes de recarregar a versão recebida.";
            }
            _permanentLyrics?.Save(created);
            return (true, true, incoming.Revision);
        }

        var representative = matches[0];
        if (!LyricsCloudSyncService.IsNewer(incoming, representative))
            return (false, false, representative.LyricsRevision);

        foreach (var local in matches)
        {
            ApplyCloudItemToVideo(local, incoming);
            _permanentLyrics?.Save(local);
        }

        if (_currentVideo is not null &&
            !_currentVideo.IsOffline &&
            string.Equals(_currentVideo.VideoId, incoming.VideoId, StringComparison.Ordinal) &&
            !matches.Any(local => ReferenceEquals(local, _currentVideo)))
            ApplyCloudItemToVideo(_currentVideo, incoming);

        if (_currentVideo is not null &&
            !_currentVideo.IsOffline &&
            string.Equals(_currentVideo.VideoId, incoming.VideoId, StringComparison.Ordinal))
        {
            if (!_lyricsEditorHasUnsavedChanges)
                RefreshLyricsEditorFromCurrentVideo();
            else
                LyricsEditorStatus.Text = "Outra instalação atualizou esta música. Seu rascunho não foi substituído; salve ou descarte antes de recarregar a versão sincronizada.";
        }

        return (true, true, incoming.Revision);
    }

    private static LibraryVideo CreateLibraryVideoFromCloud(LyricsCloudSyncItem incoming)
    {
        var video = new LibraryVideo();
        ApplyCloudItemToVideo(video, incoming);
        return video;
    }

    private static void ApplyCloudItemToVideo(LibraryVideo target, LyricsCloudSyncItem incoming)
    {
        target.VideoId = incoming.VideoId;
        target.Url = incoming.Url;
        target.Title = incoming.Title;
        target.TrackName = incoming.TrackName;
        target.Artist = incoming.Artist;
        target.Composer = incoming.Composer;
        target.CopyrightNotice = incoming.CopyrightNotice;
        target.CcliSongNumber = incoming.CcliSongNumber;
        target.FullLyrics = incoming.FullLyrics;
        target.LyricsRevision = incoming.Revision;
        target.LyricsModifiedAtUtc = DateTime.TryParse(incoming.ModifiedAtUtc, out var changed)
            ? DateTime.SpecifyKind(changed, DateTimeKind.Utc)
            : DateTime.UtcNow;
        target.LyricsModifiedByDevice = incoming.DeviceId;
        target.Cues = incoming.Cues.Select(CloneLyricCue).ToList();
        target.Sections = CloneLyricsSections(incoming.Sections);
        target.ExecutionOrder = CloneLyricsExecutionOrder(incoming.ExecutionOrder);
        target.TimelineAdjustments = CloneLyricsTimelineAdjustments(incoming.TimelineAdjustments);
        target.SavedAt = DateTime.Now;
        target.IsOffline = false;
        target.LocalPath = null;
        target.Format = null;
    }

    private void RefreshLyricsEditorFromCurrentVideo()
    {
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
            _lyricsEditorDraft = LyricsEditorDraft.From(_currentVideo);
            ReloadLyricsCardsFromCurrentVideo();
            UpdateLyricsRightsStatus();
            UpdateLyricsSaveState();
        }
        finally
        {
            _lyricsEditorLoadingDraft = wasLoading;
        }
    }

    private void UpdateLyricsCloudSyncStatus(string? message = null)
    {
        if (LyricsSyncStatusText is null) return;
        if (!string.IsNullOrWhiteSpace(message))
            LyricsSyncStatusText.Text = message;
        else if (!_whatsApp.LyricsCloudSyncEnabled)
            LyricsSyncStatusText.Text = "Sincronização desligada. As letras continuam salvas neste computador.";
        else if (!CloudConfigured)
            LyricsSyncStatusText.Text = "Configure endereço e senha em Pedidos pela internet.";
        else if (_lyricsCloudSyncBusy)
            LyricsSyncStatusText.Text = "Sincronizando alterações salvas...";
        else if (_lyricsCloudSyncHasFailure)
            LyricsSyncStatusText.Text = "Última sincronização com falha. Será tentada novamente.";
        else
            LyricsSyncStatusText.Text = "Sincronização automática ativa · verificação a cada 40 segundos.";
    }
}
