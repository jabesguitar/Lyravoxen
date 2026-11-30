using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// Digitação rápida na aba Bíblia (como no Holyrics): digite "jo 3 16" e Enter projeta.
// Enquanto digita o nome do livro, ele já fica destacado na lista.
public partial class MainWindow
{
    private enum BibleQuickEntryStage { Book, Chapter, Verse }
    private bool _bibleQuickEntryActive;
    private BibleQuickEntryStage _bibleQuickEntryStage;
    private readonly StringBuilder _bibleQuickBookInput = new();
    private string _bibleQuickChapterInput = "";
    private string _bibleQuickVerseInput = "";
    private int _bibleQuickCandidateIndex;
    private BibleBookInfo? _bibleQuickSelectedBook;

    private void BeginBibleQuickEntry()
    {
        _bibleQuickEntryActive = true;
        _bibleQuickEntryStage = BibleQuickEntryStage.Book;
        _bibleQuickBookInput.Clear();
        _bibleQuickChapterInput = "";
        _bibleQuickVerseInput = "";
        _bibleQuickCandidateIndex = 0;
        _bibleQuickSelectedBook = null;
        UpdateBibleQuickEntryOverlay();
    }

    private void CloseBibleQuickEntry()
    {
        _bibleQuickEntryActive = false;
        BibleQuickEntryOverlay.Visibility = Visibility.Collapsed;
    }

    private IReadOnlyList<BibleBookInfo> BibleQuickEntryMatches() =>
        BibleReferenceParser.FindBooksByPrefix(_bibleQuickBookInput.ToString());

    private void AppendBibleQuickEntryText(string value)
    {
        if (!_bibleQuickEntryActive) BeginBibleQuickEntry();
        foreach (var character in value)
        {
            if (_bibleQuickEntryStage == BibleQuickEntryStage.Book)
            {
                if (char.IsLetterOrDigit(character) || character == ' ')
                {
                    if (_bibleQuickBookInput.Length < 36) _bibleQuickBookInput.Append(character);
                }
            }
            else if (char.IsDigit(character))
            {
                if (_bibleQuickEntryStage == BibleQuickEntryStage.Chapter && _bibleQuickChapterInput.Length < 3)
                    _bibleQuickChapterInput += character;
                else if (_bibleQuickEntryStage == BibleQuickEntryStage.Verse && _bibleQuickVerseInput.Length < 3)
                    _bibleQuickVerseInput += character;
            }
        }
        _bibleQuickCandidateIndex = 0;
        UpdateBibleQuickEntryOverlay();
    }

    private void UpdateBibleQuickEntryOverlay(string? message = null)
    {
        if (!_bibleQuickEntryActive) return;
        BibleQuickEntryOverlay.Visibility = Visibility.Visible;
        var matches = BibleQuickEntryMatches();
        var bookValue = _bibleQuickSelectedBook?.Name ??
            (_bibleQuickBookInput.Length == 0 ? "Digite o nome ou as iniciais" : _bibleQuickBookInput.ToString());
        BibleQuickEntryBookText.Text = bookValue;
        BibleQuickEntryChapterText.Text = _bibleQuickChapterInput.Length == 0 ? "—" : _bibleQuickChapterInput;
        BibleQuickEntryVerseText.Text = _bibleQuickVerseInput.Length == 0 ? "—" : _bibleQuickVerseInput;
        BibleQuickEntryOptionsText.Text = _bibleQuickEntryStage == BibleQuickEntryStage.Book
            ? matches.Count == 0
                ? (_bibleQuickBookInput.Length == 0 ? "Ex.: SAM · S A M · 1SM · João" : "Nenhum livro encontrado")
                : string.Join("     ", matches.Select((book, index) =>
                    (index == _bibleQuickCandidateIndex ? "▶ " : "") + book.Name))
            : "Livro selecionado: " + (_bibleQuickSelectedBook?.Name ?? "—");
        BibleQuickEntryHintText.Text = message ?? _bibleQuickEntryStage switch
        {
            BibleQuickEntryStage.Book => "LIVRO  ·  Digite as iniciais; ↑/↓ escolhe entre resultados; Enter confirma",
            BibleQuickEntryStage.Chapter => "CAPÍTULO  ·  Digite o número e pressione Enter",
            _ => "VERSÍCULO  ·  Digite o número e pressione Enter para localizar e projetar"
        };
    }

    private bool HandleBibleQuickEntryText(TextCompositionEventArgs e)
    {
        if (WorkspaceTabs.SelectedItem != BibleWorkspaceTab || _tapActive) return false;
        if (e.OriginalSource is Microsoft.Web.WebView2.Wpf.WebView2) return false;
        if (Keyboard.FocusedElement is System.Windows.Controls.ComboBox) return false;
        if (Keyboard.FocusedElement is System.Windows.Controls.TextBox box &&
            !ReferenceEquals(box, BibleSearchBox)) return false;
        if (string.IsNullOrEmpty(e.Text) || (!e.Text.Any(char.IsLetterOrDigit) &&
            !(_bibleQuickEntryActive && _bibleQuickEntryStage == BibleQuickEntryStage.Book && e.Text.Contains(' ')))) return false;
        AppendBibleQuickEntryText(e.Text);
        e.Handled = true;
        return true;
    }

    private bool HandleBibleQuickEntryKey(System.Windows.Input.KeyEventArgs e)
    {
        if (!_bibleQuickEntryActive) return false;
        switch (e.Key)
        {
            case Key.Escape:
                CloseBibleQuickEntry();
                e.Handled = true;
                return true;
            case Key.Back:
                if (_bibleQuickEntryStage == BibleQuickEntryStage.Book && _bibleQuickBookInput.Length > 0)
                    _bibleQuickBookInput.Length--;
                else if (_bibleQuickEntryStage == BibleQuickEntryStage.Chapter && _bibleQuickChapterInput.Length > 0)
                    _bibleQuickChapterInput = _bibleQuickChapterInput[..^1];
                else if (_bibleQuickEntryStage == BibleQuickEntryStage.Verse && _bibleQuickVerseInput.Length > 0)
                    _bibleQuickVerseInput = _bibleQuickVerseInput[..^1];
                else if (_bibleQuickEntryStage == BibleQuickEntryStage.Verse)
                {
                    _bibleQuickEntryStage = BibleQuickEntryStage.Chapter;
                    _bibleQuickChapterInput = "";
                }
                else if (_bibleQuickEntryStage == BibleQuickEntryStage.Chapter)
                {
                    _bibleQuickEntryStage = BibleQuickEntryStage.Book;
                    _bibleQuickSelectedBook = null;
                    _bibleQuickChapterInput = "";
                }
                else CloseBibleQuickEntry();
                UpdateBibleQuickEntryOverlay();
                e.Handled = true;
                return true;
            case Key.Up:
            case Key.Down:
                if (_bibleQuickEntryStage == BibleQuickEntryStage.Book)
                {
                    var matches = BibleQuickEntryMatches();
                    if (matches.Count > 1)
                    {
                        _bibleQuickCandidateIndex = (_bibleQuickCandidateIndex +
                            (e.Key == Key.Down ? 1 : matches.Count - 1)) % matches.Count;
                        UpdateBibleQuickEntryOverlay();
                    }
                    e.Handled = true;
                    return true;
                }
                return false;
            case Key.Enter:
            case Key.Tab:
                _ = AdvanceBibleQuickEntryAsync();
                e.Handled = true;
                return true;
            default:
                return false;
        }
    }

    private async Task AdvanceBibleQuickEntryAsync()
    {
        if (_bibleQuickEntryStage == BibleQuickEntryStage.Book)
        {
            var matches = BibleQuickEntryMatches();
            if (matches.Count == 0)
            {
                UpdateBibleQuickEntryOverlay("Livro não encontrado. Digite mais letras ou corrija com Backspace.");
                return;
            }
            _bibleQuickCandidateIndex = Math.Clamp(_bibleQuickCandidateIndex, 0, matches.Count - 1);
            var book = matches[_bibleQuickCandidateIndex];
            _bibleQuickSelectedBook = book;
            _bibleUiUpdating = true;
            try
            {
                if (BibleBooksList.ItemsSource is System.ComponentModel.ICollectionView view)
                {
                    view.Filter = null;
                    view.Refresh();
                }
                BibleBooksList.SelectedItem = book;
                BibleBooksList.ScrollIntoView(book);
                BibleChaptersList.ItemsSource = Enumerable.Range(1, book.Chapters).ToList();
                BibleChaptersList.SelectedItem = 1;
            }
            finally { _bibleUiUpdating = false; }
            _bibleQuickEntryStage = BibleQuickEntryStage.Chapter;
            _bibleQuickChapterInput = "";
            await ReloadBibleChapterTextAsync();
            UpdateBibleQuickEntryOverlay("CAPÍTULO  ·  Livro: " + book.Name + "  ·  Digite o capítulo e pressione Enter");
            return;
        }

        if (_bibleQuickSelectedBook is null) return;
        if (_bibleQuickEntryStage == BibleQuickEntryStage.Chapter)
        {
            if (!int.TryParse(_bibleQuickChapterInput, out var chapter) ||
                chapter < 1 || chapter > _bibleQuickSelectedBook.Chapters)
            {
                UpdateBibleQuickEntryOverlay("Capítulo inválido. Digite de 1 a " + _bibleQuickSelectedBook.Chapters + ".");
                return;
            }
            _bibleUiUpdating = true;
            try
            {
                BibleChaptersList.SelectedItem = chapter;
                BibleChaptersList.ScrollIntoView(chapter);
            }
            finally { _bibleUiUpdating = false; }
            await ReloadBibleChapterTextAsync();
            _bibleQuickEntryStage = BibleQuickEntryStage.Verse;
            _bibleQuickVerseInput = "";
            UpdateBibleQuickEntryOverlay("VERSÍCULO  ·  Capítulo " + chapter + "  ·  Digite o versículo e pressione Enter");
            return;
        }

        if (!int.TryParse(_bibleQuickVerseInput, out var verse) || verse < 1 ||
            !BibleVersesList.Items.OfType<BibleVerseItem>().Any(item => item.Number == verse))
        {
            UpdateBibleQuickEntryOverlay("Versículo inválido para o capítulo selecionado. Confira o número e tente novamente.");
            return;
        }
        var reference = _bibleQuickSelectedBook.Name + " " + _bibleQuickChapterInput + ":" + verse;
        CloseBibleQuickEntry();
        BibleSearchBox.Text = reference;
        await LocateBibleReferenceAsync(project: true);
    }
    private void WorkspaceTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, WorkspaceTabs)) return;
        if (WorkspaceTabs.SelectedItem != BibleWorkspaceTab && _bibleQuickEntryActive)
            CloseBibleQuickEntry();
    }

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
        var matches = BibleReferenceParser.FindBooksByPrefix(text);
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

    /// <summary>Qualquer área não editável da aba Bíblia pode iniciar a localização rápida pelo teclado.</summary>
    private void MainWindow_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        _ = HandleBibleQuickEntryText(e);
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
