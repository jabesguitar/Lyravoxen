using System.IO;
using System.Text.Json;
using Lyravoxen.Models;

using Lyravoxen.Services;
using System.Windows;

namespace Lyravoxen;

public partial class MainWindow
{
    private PermanentLyricsArchive? _permanentLyrics;

    private void ReloadPermanentLyricsArchive() => _permanentLyrics = new PermanentLyricsArchive(OfflineLyricsArchiveFile);

    private void LoadOfflineStorageSettings()
    {
        try
        {
            if (File.Exists(OfflineStorageSettingsFile))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(OfflineStorageSettingsFile));
                var path = doc.RootElement.TryGetProperty("rootFolder", out var value) ? value.GetString() : null;
                if (!string.IsNullOrWhiteSpace(path)) _offlineRootFolder = Path.GetFullPath(path);
            }
        }
        catch (Exception ex) { AppLog.Error("Falha ao ler pasta da Biblioteca Offline; usando o local padrão.", ex); }
        ReloadPermanentLyricsArchive();
    }

    private void EnsureOfflineStorageFolders()
    {
        Directory.CreateDirectory(OfflineMediaFolder);
        Directory.CreateDirectory(OfflineLyricsFolder);
        Directory.CreateDirectory(OfflineDataFolder);
        Directory.CreateDirectory(OfflineTempFolder);
        if (IsInitialized && OfflineStoragePathText is not null)
            OfflineStoragePathText.Text = _offlineRootFolder;
    }

    private LibraryVideo? _archiveWriteFailureVideo;
    private bool CurrentLyricsArchivePending => _currentVideo is not null &&
        (ReferenceEquals(_archiveWriteFailureVideo, _currentVideo) ||
         _currentVideo.PendingLyricsArchive is not null ||
         (!_currentVideo.IsOffline && _library.SelectMany(folder => folder.Videos).Any(record =>
             !record.IsOffline && string.Equals(record.VideoId, _currentVideo.VideoId, StringComparison.Ordinal) &&
             record.PendingLyricsArchive is not null)));

    private void ArchiveCurrentLyrics()
    {
        var video = _currentVideo;
        if (video is null) return;
        try
        {
            if (_permanentLyrics is null) throw new InvalidOperationException("Arquivo permanente indisponível.");
            var intent = video.PendingLyricsArchive;
            if (intent is null)
            {
                // Do not bypass a pending write by using another copy of this recording.
                if (!video.IsOffline && _library.SelectMany(folder => folder.Videos).Any(record =>
                    !record.IsOffline && string.Equals(record.VideoId, video.VideoId, StringComparison.Ordinal) &&
                    record.PendingLyricsArchive is not null))
                    throw new InvalidOperationException("Há uma revisão de arquivo pendente nesta gravação.");
                _permanentLyrics.Save(video);
            }
            else
            {
                if (!_permanentLyrics.TryCompletePendingWrite(video, intent))
                    throw new InvalidOperationException("Revisão de arquivo divergente; não sobrescrever.");
                video.PendingLyricsArchive = null;
                foreach (var record in _library.SelectMany(folder => folder.Videos).Where(record =>
                    !record.IsOffline && string.Equals(record.VideoId, video.VideoId, StringComparison.Ordinal) &&
                    record.PendingLyricsArchive == intent &&
                    string.Equals(PermanentLyricsArchive.RecordDigest(record), intent.TargetDigest, StringComparison.Ordinal)))
                    record.PendingLyricsArchive = null;
            }
            _archiveWriteFailureVideo = null;
        }
        catch (Exception ex)
        {
            _archiveWriteFailureVideo = video;
            AppLog.Error("Biblioteca salva; arquivo permanente pendente ou divergente.", ex);
            StatusText.Text = "Biblioteca salva; arquivo permanente pendente. Originais preservados.";
        }
    }

    private void RecoverPendingLyricsArchives()
    {
        if (_permanentLyrics is null) return;
        var groups = _library.SelectMany(folder => folder.Videos)
            .Where(record => !record.IsOffline && !string.IsNullOrWhiteSpace(record.VideoId))
            .GroupBy(record => record.VideoId, StringComparer.Ordinal)
            .Where(group => group.Any(record => record.PendingLyricsArchive is not null)).ToList();
        var pending = groups.Count;
        // Bound startup work; no timer or background job. Never recover from a backup library.
        foreach (var group in groups.Take(32))
        {
            try
            {
                var records = group.ToArray();
                var first = records.First(record => record.PendingLyricsArchive is not null);
                var intent = first.PendingLyricsArchive!;
                if (records.Any(record => record.PendingLyricsArchive != intent ||
                    !string.Equals(PermanentLyricsArchive.RecordDigest(record), intent.TargetDigest, StringComparison.Ordinal)))
                    continue; // conflicting folders: leave every original intact
                if (!_permanentLyrics.TryCompletePendingWrite(first, intent)) continue;
                foreach (var record in records) record.PendingLyricsArchive = null;
                pending--;
            }
            catch (Exception ex) { AppLog.Error("Recuperação do arquivo permanente pendente; originais preservados.", ex); }
        }
        if (pending > 0)
            StatusText.Text = $"{pending} gravações com arquivo permanente pendente. A biblioteca e as revisões originais foram preservadas.";
    }

    private void ChooseOfflineStorageFolder_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Escolha a pasta principal onde o Lyravoxen guardará músicas, letras e dados.",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            SelectedPath = Directory.Exists(_offlineRootFolder) ? _offlineRootFolder : Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
        var selected = Path.GetFullPath(dialog.SelectedPath);
        try
        {
            Directory.CreateDirectory(selected);
            var settingsDirectory = Path.GetDirectoryName(OfflineStorageSettingsFile)!;
            Directory.CreateDirectory(settingsDirectory);
            var temp = OfflineStorageSettingsFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(new { rootFolder = selected }, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, OfflineStorageSettingsFile, true);
            var previous = _offlineRootFolder;
            var previousArchive = Path.Combine(previous, "Letras", "letras-permanentes.json");
            _offlineRootFolder = selected;
            EnsureOfflineStorageFolders();
            var newArchive = OfflineLyricsArchiveFile;
            if (!string.Equals(previousArchive, newArchive, StringComparison.OrdinalIgnoreCase) &&
                File.Exists(previousArchive) && !File.Exists(newArchive))
                File.Copy(previousArchive, newArchive, false);
            ReloadPermanentLyricsArchive();
            StatusText.Text = "Pasta da Biblioteca Offline definida. Novos arquivos serão guardados em: " + selected;
            if (!string.Equals(previous, selected, StringComparison.OrdinalIgnoreCase))
                System.Windows.MessageBox.Show(this, "A nova pasta foi configurada. Os arquivos que já estavam na pasta anterior não foram movidos nem apagados; os novos downloads e importações usarão o novo local.", "Biblioteca Offline", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(this, "Não foi possível configurar a pasta: " + ex.Message, "Biblioteca Offline", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}