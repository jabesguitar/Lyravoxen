using System.IO;
using System.Text;
using System.Xml;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;

namespace Lyravoxen;

public partial class MainWindow
{
    private void UpdateLyricsRightsStatus(string? copyrightNotice = null, string? ccliSongNumber = null)
    {
        if (LyricsRightsStatusText is null) return;
        var copyright = copyrightNotice ?? _lyricsEditorDraft?.CopyrightNotice ?? _currentVideo?.CopyrightNotice ?? "";
        var ccli = ccliSongNumber ?? _lyricsEditorDraft?.CcliSongNumber ?? _currentVideo?.CcliSongNumber ?? "";
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(ccli)) parts.Add("CCLI " + ccli);
        if (!string.IsNullOrWhiteSpace(copyright)) parts.Add(copyright);
        LyricsRightsStatusText.Text = parts.Count == 0
            ? ""
            : "DIREITOS / FONTE: " + string.Join(" · ", parts);
        LyricsRightsStatusText.Visibility = parts.Count == 0
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private void ImportLyricsFile_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue a música do YouTube na aba Ao vivo antes de importar a letra.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }

        var dialog = new OpenFileDialog
        {
            Title = "Importar letra para a música atual",
            Filter = "Arquivos de letra|*.xml;*.song;*.lrc;*.srt;*.txt;*.json;*.usr;*.bin|OpenLyrics / OpenSong XML|*.xml;*.song|CCLI SongSelect (.USR/.BIN/.TXT)|*.usr;*.bin;*.txt|LRC sincronizado|*.lrc|SubRip sincronizado|*.srt|Texto simples|*.txt|Catálogo público / CC0 JSON|*.json|Todos os arquivos|*.*",
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;

        try
        {
            var content = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            var imported = LyricsInterchangeService.Import(dialog.FileName, content, MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim());
            var track = string.IsNullOrWhiteSpace(imported.Title) ? MusicTrackBox.Text : imported.Title;
            var composer = string.IsNullOrWhiteSpace(imported.Composer) ? MusicComposerBox.Text : imported.Composer;
            var artist = string.IsNullOrWhiteSpace(imported.Artist) ? MusicArtistBox.Text : imported.Artist;
            if (!StageLyricsCatalogResult(track, artist, imported.FullLyrics, imported.Cues, composer, imported.CopyrightNotice, imported.CcliSongNumber)) return;
            UpdateLyricsRightsStatus(imported.CopyrightNotice, imported.CcliSongNumber);

            var timed = imported.Cues.Count;
            var rightsInfo = string.IsNullOrWhiteSpace(imported.CopyrightNotice)
                ? ""
                : " · Direitos: " + imported.CopyrightNotice;
            var songNumberInfo = string.IsNullOrWhiteSpace(imported.CcliSongNumber)
                ? ""
                : " · CCLI " + imported.CcliSongNumber;
            StatusText.Text = timed > 0
                ? $"Importação preparada: {Path.GetFileName(dialog.FileName)} · {timed} frases com tempo. Revise e clique em Salvar cadastro.{rightsInfo}{songNumberInfo}"
                : $"Importação preparada: {Path.GetFileName(dialog.FileName)}. Organize os cartões e clique em Salvar cadastro.{rightsInfo}{songNumberInfo}";
            LyricsEditorStatus.Text = timed > 0
                ? $"Arquivo importado com {timed} marcações temporais. A importação está no rascunho, ainda não salva."
                : "Arquivo importado. Confira os títulos das seções, a ordem e as repetições antes de salvar.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or XmlException or NotSupportedException)
        {
            StatusText.Text = "Não foi possível importar esta letra: " + ex.Message;
            AppLog.Error("Importação de arquivo de letra falhou", ex);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Falha inesperada ao importar a letra. Consulte o Relatório.";
            AppLog.Error("Importação de arquivo de letra falhou", ex);
        }
    }

    private void ExportLyricsFile_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue uma música antes de exportar a letra.";
            return;
        }

        try
        {
            var dialog = new SaveFileDialog
            {
                Title = "Exportar cadastro de letra",
                FileName = SafeLyricsFileName(MusicTrackBox.Text, MusicArtistBox.Text),
                AddExtension = true,
                OverwritePrompt = true
            };
            var format = LyricsExportFormatBox.SelectedItem is ComboBoxItem selectedFormat
                ? selectedFormat.Tag?.ToString()?.ToLowerInvariant() ?? "xml"
                : "xml";
            var exportCues = BuildCurrentLyricsDraftCues();
            string content;
            switch (format)
            {
                case "lrc":
                    dialog.Filter = "Letra sincronizada LRC|*.lrc";
                    dialog.DefaultExt = ".lrc";
                    content = LyricsInterchangeService.ExportLrc(exportCues, MusicTrackBox.Text, MusicArtistBox.Text, MusicComposerBox.Text);
                    break;
                case "srt":
                    dialog.Filter = "Legendas SubRip|*.srt";
                    dialog.DefaultExt = ".srt";
                    content = LyricsInterchangeService.ExportSrt(exportCues);
                    break;
                case "txt":
                    dialog.Filter = "Texto simples|*.txt";
                    dialog.DefaultExt = ".txt";
                    content = LyricsInterchangeService.ExportText(ManualLyricsBox.Text);
                    break;
                default:
                    dialog.Filter = "OpenLyrics XML|*.xml";
                    dialog.DefaultExt = ".xml";
                    content = LyricsInterchangeService.ExportOpenLyrics(
                        MusicTrackBox.Text, MusicComposerBox.Text, MusicArtistBox.Text, ManualLyricsBox.Text,
                        BuildExecutionOrderFromCards());
                    break;
            }

            if (dialog.ShowDialog(this) != true) return;
            File.WriteAllText(dialog.FileName, content, new UTF8Encoding(false));
            StatusText.Text = "Letra exportada em " + Path.GetFileName(dialog.FileName) + ".";
        }
        catch (InvalidDataException ex)
        {
            StatusText.Text = ex.Message;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível exportar a letra: " + ex.Message;
            AppLog.Error("Exportação de letra falhou", ex);
        }
    }

    private static string SafeLyricsFileName(string? title, string? artist)
    {
        var raw = string.Join(" - ", new[] { artist, title }.Where(value => !string.IsNullOrWhiteSpace(value)));
        if (raw.Length == 0) raw = "Lyravoxen - letra";
        var invalid = Path.GetInvalidFileNameChars().ToHashSet();
        var safe = new string(raw.Select(character => invalid.Contains(character) ? '_' : character).ToArray()).Trim();
        return safe.Length > 100 ? safe[..100] : safe;
    }

    private async void OpenLyricsRepository_Click(object sender, RoutedEventArgs e)
    {
        await OpenLyricsRepositoryInBrowserAsync();
    }
}