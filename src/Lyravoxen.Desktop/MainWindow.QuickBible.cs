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
        var book = BibleReferenceParser.FindBookByPrefix(BibleSearchBox.Text, out _);
        if (book is null || ReferenceEquals(BibleBooksList.SelectedItem, book)) return;
        _bibleUiUpdating = true;
        try
        {
            _bibleTypedReference = null;
            BibleBooksList.SelectedItem = book;
            BibleBooksList.ScrollIntoView(book);
            BibleChaptersList.ItemsSource = Enumerable.Range(1, book.Chapters).ToList();
            BibleChaptersList.SelectedItem = 1;
        }
        finally
        {
            _bibleUiUpdating = false;
        }
        _ = ReloadBibleChapterTextAsync();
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
