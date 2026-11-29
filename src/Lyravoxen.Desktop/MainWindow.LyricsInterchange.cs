using System.IO;
using System.Text;
using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Microsoft.Win32;

namespace Lyravoxen;

public partial class MainWindow
{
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
            Filter = "Arquivos de letra|*.xml;*.song;*.lrc;*.srt;*.txt|OpenLyrics / OpenSong XML|*.xml;*.song|LRC sincronizado|*.lrc|SubRip sincronizado|*.srt|Texto simples|*.txt|Todos os arquivos|*.*",
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;

        try
        {
            var content = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            var imported = LyricsInterchangeService.Import(dialog.FileName, content);
            var track = string.IsNullOrWhiteSpace(imported.Title) ? MusicTrackBox.Text : imported.Title;
            var composer = string.IsNullOrWhiteSpace(imported.Composer) ? MusicComposerBox.Text : imported.Composer;
            var artist = string.IsNullOrWhiteSpace(imported.Artist) ? MusicArtistBox.Text : imported.Artist;
            if (!StageLyricsCatalogResult(track, artist, imported.FullLyrics, imported.Cues, composer)) return;

            var timed = imported.Cues.Count;
            StatusText.Text = timed > 0
                ? $"Importação preparada: {Path.GetFileName(dialog.FileName)} · {timed} frases com tempo. Revise e clique em Salvar cadastro."
                : $"Importação preparada: {Path.GetFileName(dialog.FileName)}. Organize os cartões e clique em Salvar cadastro.";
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

        var dialog = new SaveFileDialog
        {
            Title = "Exportar cadastro de letra",
            FileName = SafeLyricsFileName(MusicTrackBox.Text, MusicArtistBox.Text),
            AddExtension = true,
            OverwritePrompt = true
        };
        var format = (sender as FrameworkElement)?.Tag?.ToString()?.ToLowerInvariant() ?? "xml";
        string content;
        switch (format)
        {
            case "lrc":
                dialog.Filter = "Letra sincronizada LRC|*.lrc";
                dialog.DefaultExt = ".lrc";
                content = LyricsInterchangeService.ExportLrc(_currentVideo.Cues, MusicTrackBox.Text, MusicArtistBox.Text, MusicComposerBox.Text);
                break;
            case "srt":
                dialog.Filter = "Legendas SubRip|*.srt";
                dialog.DefaultExt = ".srt";
                content = LyricsInterchangeService.ExportSrt(_currentVideo.Cues);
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
                    MusicTrackBox.Text, MusicComposerBox.Text, MusicArtistBox.Text, ManualLyricsBox.Text);
                break;
        }

        if (dialog.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dialog.FileName, content, new UTF8Encoding(false));
            StatusText.Text = "Letra exportada em " + Path.GetFileName(dialog.FileName) + ".";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível salvar o arquivo exportado: " + ex.Message;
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

    private void OpenLyricsRepository_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var view = BrowserTabs.Items.OfType<TabItem>()
                .FirstOrDefault(item => string.Equals(item.Header?.ToString(), "Repositório Gospel", StringComparison.Ordinal));
            Microsoft.Web.WebView2.Wpf.WebView2 browser;
            if (view?.Content is Microsoft.Web.WebView2.Wpf.WebView2 existing)
                browser = existing;
            else
            {
                browser = new Microsoft.Web.WebView2.Wpf.WebView2();
                view = new TabItem { Header = "Repositório Gospel", Content = browser, Tag = "lyrics-source" };
                BrowserTabs.Items.Add(view);
            }
            _ = InitializeBrowserViewAsync(browser).ContinueWith(task => Dispatcher.Invoke(() =>
            {
                if (task.IsFaulted)
                {
                    StatusText.Text = "Não foi possível abrir o repositório gospel.";
                    return;
                }
                browser.CoreWebView2.Navigate("https://github.com/damarals/letras/releases/latest");
                WorkspaceTabs.SelectedIndex = 2;
                BrowserTabs.SelectedItem = view;
                StatusText.Text = "Repositório gospel aberto. Baixe o pacote OpenLyrics XML ou TXT e importe o arquivo da música atual.";
            }), TaskScheduler.Default);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível abrir o repositório gospel: " + ex.Message;
        }
    }
}
