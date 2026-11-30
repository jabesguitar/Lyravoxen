using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// Digitação rápida na aba Bíblia (como no Holyrics): digite "jo 3 16" e Enter projeta.
// Enquanto digita o nome do livro, ele já fica destacado na lista.
public partial class MainWindow
{
    private void ExpandTypedBookPrefix()
    {
        var text = BibleSearchBox.Text.Trim();
        if (text.Length == 0 || BibleReferenceParser.TryParseReference(text, allowBookOnly: true) is not null) return;
        var book = BibleReferenceParser.FindBookByPrefix(text, out var rest);
        if (book is null) return;
        BibleSearchBox.Text = book.Name + rest;
    }

    private void BibleSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded || _bibleUiUpdating) return;
        var text = BibleSearchBox.Text.Trim();
        if (BibleBooksList.ItemsSource is not System.ComponentModel.ICollectionView view) return;
        if (text.Length == 0)
        {
            _bibleUiUpdating = true;
            try { view.Filter = null; view.Refresh(); }
            finally { _bibleUiUpdating = false; }
            return;
        }
        var numericBookPrefix = text.Trim() is "1" or "2" or "3";
        IReadOnlyList<BibleBookInfo> matches = numericBookPrefix
            ? BibleReferenceParser.Books.Where(book => book.Name.StartsWith(text.Trim() + " ", StringComparison.Ordinal)).ToArray()
            : BibleReferenceParser.FindBooksByPrefix(text);
        var numbers = matches.Select(book => book.Number).ToHashSet();
        _bibleUiUpdating = true;
        try
        {
            view.Filter = item => item is BibleBookInfo candidate && numbers.Contains(candidate.Number);
            view.Refresh();
            if (matches.Count != 1)
            {
                Interlocked.Increment(ref _bibleLoadVersion);
                BibleBooksList.SelectedItem = null;
                BibleChaptersList.ItemsSource = null;
                BibleChaptersList.SelectedItem = null;
                BibleVersesList.ItemsSource = null;
                BibleReadingList.ItemsSource = null;
                _bibleVerses.Clear();
                _bibleTypedReference = null;
                BiblePreviewReferenceText.Text = matches.Count == 0 ? "Livro não encontrado" : matches.Count + " livros encontrados";
                BiblePreviewVerseText.Text = matches.Count == 0 ? "O campo foi limpo. Digite novamente uma abreviação ou o nome do livro." : "Digite mais letras para restringir a busca ou escolha um dos livros mostrados.";
                BiblePreviewVersionText.Text = "";
                BibleProjectionStateText.Text = matches.Count == 0 ? "NENHUM RESULTADO" : "ESCOLHA UM LIVRO";
                if (matches.Count == 0 && !numericBookPrefix)
                {
                    view.Filter = null;
                    view.Refresh();
                    BibleSearchBox.Clear();
                    BibleSearchBox.CaretIndex = 0;
                    BibleSearchBox.Focus();
                }
            }
            else
            {
                var book = matches[0];
                var parsed = BibleReferenceParser.TryParseReference(text, allowBookOnly: true);
                var chapter = parsed?.Chapter ?? 1;
                BibleBooksList.SelectedItem = book;
                BibleBooksList.ScrollIntoView(book);
                BibleChaptersList.ItemsSource = Enumerable.Range(1, book.Chapters).ToList();
                BibleChaptersList.SelectedItem = Math.Clamp(chapter, 1, book.Chapters);
                BibleChaptersList.ScrollIntoView(BibleChaptersList.SelectedItem);
                _bibleTypedReference = parsed?.VerseStart.HasValue == true ? parsed : null;
            }
        }
        finally { _bibleUiUpdating = false; }
        if (matches.Count == 1)
        {
            var parsed = BibleReferenceParser.TryParseReference(text, allowBookOnly: true);
            _ = ReloadBibleChapterTextAsync(parsed?.VerseStart, parsed?.VerseEnd);
        }
        else
        {
            SetBibleStatus(matches.Count == 0
                ? (numericBookPrefix ? "Digite a abreviação ou o nome após o número " + text + "." : "Nenhum livro corresponde a “" + text + "”. Campo limpo; pode digitar novamente.")
                : matches.Count + " opções: " + string.Join(" · ", matches.Select(book => book.Name)) + ". Digite mais uma letra.");
        }
    }

    /// <summary>Qualquer letra ou número digitado na aba Bíblia vai para o campo de referência.</summary>
    private void MainWindow_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (WorkspaceTabs.SelectedItem != BibleWorkspaceTab || _tapActive) return;
        if (Keyboard.FocusedElement is System.Windows.Controls.TextBox or System.Windows.Controls.ComboBox or System.Windows.Controls.Primitives.TextBoxBase) return;
        if (e.OriginalSource is Microsoft.Web.WebView2.Wpf.WebView2) return;
        if (string.IsNullOrEmpty(e.Text) || !char.IsLetterOrDigit(e.Text[0])) return;

        BibleSearchBox.Focus();
        BibleSearchBox.Text = e.Text;
        BibleSearchBox.CaretIndex = e.Text.Length;
        e.Handled = true;
    }

    /// <summary>O Holyrics abre a "Apresentação Rápida" na frente; traz o Lyravoxen de volta e devolve o foco ao campo.</summary>
    private async Task BringToFrontAsync()
    {
        foreach (var delay in new[] { 300, 800 })
        {
            await Task.Delay(delay);
            try
            {
                var moved = NativeWindows.SendToBack("Apresentação Rápida") + NativeWindows.SendToBack("Quick Presentation");
                AppLog.Info("Janelas do Holyrics enviadas para trás: " + moved);
                if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
                Topmost = true;
                if (!_pinnedOnTop) Topmost = false;
                Activate();
                if (WorkspaceTabs.SelectedItem == BibleWorkspaceTab) BibleSearchBox.Focus();
            }
            catch { /* melhor esforço */ }
        }
    }

    private bool _pinnedOnTop;

    private void PinTop_Click(object sender, RoutedEventArgs e)
    {
        _pinnedOnTop = !_pinnedOnTop;
        Topmost = _pinnedOnTop;
        PinTopButton.Content = _pinnedOnTop ? "📌 Fixado à frente" : "📌 Fixar à frente";
    }
}
