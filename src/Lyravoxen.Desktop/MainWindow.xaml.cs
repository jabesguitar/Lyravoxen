using System.Text;
using System.IO;
using System.Windows.Threading;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Integration;
using Lyravoxen.Offline;
using Microsoft.Web.WebView2.Core;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow : Window
{
    private ProjectionWindow? _projection;
    private string _currentProjectedLyric = "";
    private string? _selectedProjectionBackgroundPath;
    private int _maxProjectionLines = 4;
    private long _holyricsUpdateVersion;
    private readonly object _holyricsQueueSync = new();
    private Task _holyricsSendQueue = Task.CompletedTask;
    private readonly List<LyricCue> _cues = new();
    private List<string> _manualDraftLines = new();
    private readonly List<LyricCue> _manualDraftCues = new();
    private bool _manualDraftCuesPendingSave;
    private bool _manualDraftProjectionActive;
    private LiveAudioTranscriptionService? _liveRecognition;
    private bool _whisperModelConsentGranted;
    private readonly BibleReaderService _bibleReader = new();
    private readonly List<string> _bibleFavorites = new();
    private readonly List<string> _bibleHistory = new();
    private readonly string _bibleShortcutsFile = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "bible-shortcuts.json");
    private IReadOnlyList<BibleBook> _bibleCatalog = Array.Empty<BibleBook>();
    private readonly Dictionary<int, BibleBook> _bibleLocalMap = new();
    private List<BibleVerseItem> _bibleVerses = new();
    private BibleReference? _bibleTypedReference;
    private bool _bibleUiUpdating;
    private bool _bibleSourceChosenByUser;
    private int _bibleLoadVersion;
    private int _bibleSelectionProjectionRequest;
    private bool _automaticLyricsActive;
    private bool _automaticLyricsStopping;
    // Letra salva antes de a música tocar: a sincronização começa sozinha no primeiro play.
    private bool _autoSyncPending;
    // Resultados seguidos sem casar com a letra; alarga a busca para o reconhecimento não travar.
    private int _unmatchedTranscriptBlocks;
    private readonly StringBuilder _liveTranscriptBuffer = new();
    private int _manualDraftIndex;
    private bool _manualDraftActive;
    private readonly List<VideoHistoryItem> _history = new();
    private readonly List<LibraryFolder> _library = new();
    private LibraryVideo? _currentVideo;
    private LibraryVideo? _selectedLibraryVideo;
    private readonly DispatcherTimer _audioTimer = new(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(80) };
    private readonly DispatcherTimer _offlineCleanupTimer = new(DispatcherPriority.Background) { Interval = TimeSpan.FromMinutes(1) };
    private bool _isLocalAudioPlaying;
    private bool _playbackEnded;
    private bool _librarySelectionChanging;
    private int _lastAutomaticCue = -1;
    private bool _manualProjectionMode;
    private int _manualCueIndex = -1;
    private double _playerDurationSeconds;
    private double _lastKnownPlaybackSeconds;
    private const double ProjectionLeadSeconds = 0.35;
    private int _lastPlayerState = -1;
    private bool _playerReady;
    private bool _isLoadingVideo;
    private string _playerSessionId = "";
    private bool _webMessageHandlerAttached;
    private bool _searchWebViewReady;
    private int _browserTabNumber = 1;
    private string? _nextVideoUrl;
    private LibraryVideo? _nextOfflineVideo;
    private string? _pendingQueueVideoId;
    private LibraryVideo? _pendingQueueOfflineSelection;
    private LibraryVideo? _pendingPreparedLocalNext;
    private LibraryVideo? _pendingPreparedLocalNextSelection;
    private string? _pendingPreparedLocalNextVideoId;
    // Arquivo local mantido como reserva até o player do YouTube confirmar que começou a tocar.
    private LibraryVideo? _pendingOfflineFallbackVideo;
    private bool _virtualHostMapped;
    private bool _historySelectionChanging;
    private readonly HolyricsClient _holyrics = new();
    private bool _holyricsEnabled = true;
    private readonly string _playerFolder = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "Player");
    private readonly string _historyFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "video-history.json");
    private readonly string _libraryFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "library.json");
    private bool _libraryLoadFailed;
    private readonly string _geminiKeyFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "gemini-api-key.dat");
    private readonly string _youtubeDataApiKeyFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "youtube-data-api-key.dat");
    private string _geminiPreparationState = "Revisar";
    private string _geminiPreparationVideoId = "";
    private bool _geminiBusy;
    private bool _geminiAutoSyncEnabled = false;
    private CancellationTokenSource? _geminiCurrentWork;
    private bool _geminiCurrentWorkAutomatic;
    private CancellationTokenSource? _geminiBackgroundWork;
    private static readonly HttpClient GeminiHttp = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly string _preferencesFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "preferences.json");
    private bool _loadingPreferences;
    private static readonly HttpClient MetadataHttp = new() { Timeout = TimeSpan.FromSeconds(8) };
    private readonly OfflineMediaService _offlineMedia = new();
    private readonly YoutubeAudioDownloadService _youtubeAudio = new(Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen"));
    private string _offlineRootFolder = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "Biblioteca Offline");
    private string _manualDownloadDestination = "";
    private string OfflineMediaFolder => Path.Combine(_offlineRootFolder, "Musicas");
    private string OfflineLyricsFolder => Path.Combine(_offlineRootFolder, "Letras");
    private string OfflineDataFolder => Path.Combine(_offlineRootFolder, "Dados");
    private string OfflineTempFolder => Path.Combine(_offlineRootFolder, "Temporarios");
    private string OfflineStorageSettingsFile => Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "offline-storage.json");
    private string OfflineLyricsArchiveFile => Path.Combine(OfflineLyricsFolder, "letras-permanentes.json");

    private LiveTap? diagnosticTap;
    public MainWindow()
    {
        InitializeComponent();
        diagnosticTap = LiveTap.Open();
        Closed += (_,_) => diagnosticTap?.Dispose();
        InitializeLyricsEditor();
        LyricTextFit.Attach(ProjectionPreviewText,()=>30);
        InitializeAiPreparationIntegration(); InitializeEngineStatusPanel();
        ThemeToggleButton.Content = App.IsLightTheme ? "☾" : "☀";
        ThemeToggleButton.ToolTip = App.IsLightTheme ? "Mudar para modo escuro" : "Mudar para modo claro";
        InitializeBackup();
        InitializeRemote();
        InitializeRequests();
        InitializeLyricsCloudSync();
        InitializeNextLyrics();
        InitializeHelp();
        LoadOfflineStorageSettings();
        EnsureOfflineStorageFolders();
        LoadHistory();
        LoadLibrary();
        InitializeMediaConnectivityMonitor();
        InitializeEngineUpdateMonitor();
        Closing += async (_, _) =>
        {
            PersistCurrentPlaybackPosition(GetPlaybackSeconds(), force: true);
            _offlineCleanupTimer.Stop();
            StopMediaConnectivityMonitor();
            StopLyricsCloudSync();
            _offlineMedia.Dispose();
            if (_liveRecognition is not null) await StopAutoRecognitionAsync(savePartial: false);
            _micService?.Dispose();
            _micService = null;
            DisposeContinuousBibleVoice();
        };
        _audioTimer.Tick += (_, _) => ProcessAudioCue();
        _offlineCleanupTimer.Tick += (_, _) => CleanupExpiredOfflineCopies();
        Loaded += async (_, _) =>
        {
            _offlineCleanupTimer.Start();
            V147Stage("loaded");
            // Local preferences are independent of browser initialization.
            LoadPreferences();
            V147Stage("preferences_loaded");
            ScheduleStartupMotorUpdateCheckP35();
            try
            {
                V147Stage("player_ensure_start");
                var playerFolder = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "PlayerWebView2");
                var playerEnvironment = await CoreWebView2Environment.CreateAsync(null, playerFolder);
                await YoutubePlayer.EnsureCoreWebView2Async(playerEnvironment);
                YoutubePlayer.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                YoutubePlayer.CoreWebView2.Settings.IsStatusBarEnabled = false;
                if (!_webMessageHandlerAttached)
                {
                    YoutubePlayer.CoreWebView2.WebMessageReceived += Player_WebMessageReceived;
                    _webMessageHandlerAttached = true;
                }
                V147Stage("player_ready", "player-ready.txt");
            }
            catch (Exception ex)
            {
                V147Stage("player_error", error: ex);
                StatusText.Text = "Não foi possível iniciar o player: " + ex.Message;
            }
            try
            {
                V147Stage("search_ensure_start");
                await InitializeBrowserViewAsync(YoutubeSearchView);
                YoutubeSearchView.CoreWebView2.Navigate("https://www.youtube.com/");
                _searchWebViewReady = true;
                V147Stage("search_ready", "webview-ready.txt");
                if (YoutubePlayer.CoreWebView2 is not null)
                    StatusText.Text = "Player pronto. Use a aba Próxima música para pesquisar e preparar a próxima faixa.";
            }
            catch (Exception ex)
            {
                V147Stage("search_error", error: ex);
                StatusText.Text = "Não foi possível iniciar o navegador de pesquisa: " + ex.Message;
            }
            try { await LoadBibleCatalogAsync(); V147Stage("bible_ready"); }
            catch (Exception ex) { V147Stage("bible_error", error: ex); }
        };
    }


    // ====================================================================== Central Bíblica
    private sealed record BibleSourceOption(bool IsHolyrics, string Id, string Title, string Note, string? NativeInstallationId = null);

    private sealed record BibleVerseItem(int Chapter, int Number, string Text);
    private sealed record BibleShortcutStore(List<string> Favorites, List<string> History);

    private Task LoadBibleCatalogAsync()
    {
        var view = new System.Windows.Data.ListCollectionView(BibleReferenceParser.Books.ToList());
        BibleBooksList.ItemsSource = view;
        LoadBibleShortcuts();
        RebuildBibleSources(null);
        SetBibleStatus("Digite O para ver as opções, OS para Oseias, Ob para Obadias ou uma referência completa.");
        _bibleUiUpdating = true;
        try { BibleBooksList.SelectedItem = BibleReferenceParser.Books[0]; }
        finally { _bibleUiUpdating = false; }
        BibleChaptersList.ItemsSource = Enumerable.Range(1, BibleReferenceParser.Books[0].Chapters).ToList();
        BibleChaptersList.SelectedItem = 1;
        _ = ReloadBibleChapterTextAsync();
        _bibleLocalCatalogLoadTask = LoadBibleLocalCatalogAsync();
        _ = RefreshBibleHolyricsVersionsAsync(showErrors: false);
        _ = RefreshNativeBibleCatalogAsync(showStatus: false);
        return Task.CompletedTask;
    }

    private async Task LoadBibleLocalCatalogAsync()
    {
        try
        {
            _bibleCatalog = await _bibleReader.GetBooksAsync();
            BuildLocalBibleBookMap();
            if (BibleSourceBox.SelectedItem is BibleSourceOption { NativeInstallationId: not null }) return;
            var current = SelectedBibleVerses();
            await ReloadBibleChapterTextAsync(current.FirstOrDefault()?.Number, current.Count > 1 ? (int?)current[^1].Number : null);
        }
        catch (Exception ex)
        {
            if (BibleSourceBox.SelectedItem is not BibleSourceOption { NativeInstallationId: not null })
                SetBibleStatus("Textos locais indisponíveis sem conexão inicial. A projeção pelo Holyrics continua funcionando. (" + ex.Message + ")");
        }
    }

    // Liga a tabela interna de livros ao catálogo do leitor local, sem confiar só no nome do livro.
    private void BuildLocalBibleBookMap()
    {
        _bibleLocalMap.Clear();
        var catalog = _bibleCatalog;
        if (catalog.Count == 0) return;

        var parsed = new int[catalog.Count];
        for (var i = 0; i < catalog.Count; i++)
            parsed[i] = BibleReferenceParser.TryParseReference(catalog[i].Name + " 1")?.Book.Number ?? 0;

        var recognised = parsed.Count(n => n > 0);
        var inOrder = catalog.Count == BibleReferenceParser.Books.Count;
        if (inOrder)
        {
            var agree = Enumerable.Range(0, catalog.Count).Count(i => parsed[i] == i + 1);
            inOrder = recognised > 0 && agree >= recognised * 0.85;
        }

        if (inOrder)
        {
            for (var i = 0; i < catalog.Count; i++)
                if (catalog[i].Chapters == BibleReferenceParser.Books[i].Chapters)
                    _bibleLocalMap[i + 1] = catalog[i];
            return;
        }

        foreach (var group in Enumerable.Range(0, catalog.Count)
                     .Where(i => parsed[i] > 0)
                     .GroupBy(i => parsed[i])
                     .Where(g => g.Count() == 1))
        {
            var index = group.First();
            if (catalog[index].Chapters == BibleReferenceParser.Books[group.Key - 1].Chapters)
                _bibleLocalMap[group.Key] = catalog[index];
        }
    }

    private BibleBook? ResolveLocalBibleBook(BibleBookInfo book)
        => _bibleLocalMap.TryGetValue(book.Number, out var local) ? local : null;

    private void SetBibleStatus(string message, bool alsoGlobal = false)
    {
        BibleStatusText.Text = message;
        Services.AppLog.Info("[bíblia] " + message);
        if (alsoGlobal) StatusText.Text = message;
    }

    private void RebuildBibleSources(IReadOnlyList<HolyricsClient.BibleVersionInfo>? holyricsVersions)
    {
        var previous = BibleSourceBox.SelectedItem as BibleSourceOption;
        if (holyricsVersions is not null) _lastBibleHolyricsVersions = holyricsVersions;
        holyricsVersions = _lastBibleHolyricsVersions;
        var options = new List<BibleSourceOption>();
        foreach (var edition in _nativeBibleEditions)
            options.Add(new BibleSourceOption(false, "native:" + edition.InstallationId,
                NativeBibleEditionTitle(edition), edition.Copyright, edition.InstallationId));
        if (holyricsVersions is not null)
        {
            var arc = holyricsVersions.FirstOrDefault(v => string.Equals(v.Version, "pt_arc", StringComparison.OrdinalIgnoreCase));
            if (arc is not null)
                options.Add(new BibleSourceOption(true, arc.Version, "Almeida Revista e Corrigida (ARC) — Holyrics", ""));
            foreach (var version in holyricsVersions
                         .Where(v => !string.Equals(v.Version, "pt_arc", StringComparison.OrdinalIgnoreCase))
                         .OrderBy(v => v.Title, StringComparer.CurrentCultureIgnoreCase))
                options.Add(new BibleSourceOption(true, version.Version, version.Title + " — Holyrics", ""));
        }

        foreach (var local in BibleReaderService.FreePortugueseVersions)
            options.Add(new BibleSourceOption(false, local.Slug, local.Name + " — local", local.License));

        // Enquanto você não escolher manualmente, a ARC do Holyrics (se instalada) é a versão padrão.
        BibleSourceOption? selected = null;
        if (previous is { NativeInstallationId: not null })
        {
            selected = options.FirstOrDefault(option => option.Id == previous.Id);
            if (selected is null)
            {
                // Do not silently fall back after expiration, revocation or damage.
                selected = previous with { Title = "Edição nativa indisponível · " + previous.NativeInstallationId[..8] };
                options.Insert(0, selected);
            }
        }
        else if (_bibleSourceChosenByUser && previous is not null)
            selected = options.FirstOrDefault(o => o.IsHolyrics == previous.IsHolyrics && string.Equals(o.Id, previous.Id, StringComparison.Ordinal));
        var nativeArc = options.Where(option => option.NativeInstallationId is not null &&
            _nativeBibleEditions.Any(edition => edition.InstallationId == option.NativeInstallationId &&
                edition.EditionId == NativeBibleEditionCatalog.PreferredEdition)).ToArray();
        // A single authorized ARC revision is the default. Multiple revisions
        // require explicit selection, never an arbitrary edition substitution.
        selected ??= nativeArc.Length == 1 ? nativeArc[0] :
            options.FirstOrDefault(option => option.NativeInstallationId is null);
        selected ??= options.Count == 1 ? options[0] : null;

        _bibleUiUpdating = true;
        try
        {
            BibleSourceBox.ItemsSource = options;
            BibleSourceBox.SelectedItem = selected;
        }
        finally
        {
            _bibleUiUpdating = false;
        }

        UpdateBibleSourceNote();

        if (previous is null || selected is null || previous.IsHolyrics != selected.IsHolyrics ||
            !string.Equals(previous.Id, selected.Id, StringComparison.Ordinal))
        {
            var current = SelectedBibleVerses();
            _ = ReloadBibleChapterTextAsync(current.FirstOrDefault()?.Number, current.Count > 1 ? (int?)current[^1].Number : null);
        }
    }

    private void UpdateBibleSourceNote()
    {
        if (BibleSourceBox.SelectedItem is not BibleSourceOption source)
        {
            BibleSourceNoteText.Text = "";
            BibleCopyrightText.Text = "";
            return;
        }

        if (source.NativeInstallationId is not null)
        {
            BibleSourceNoteText.Text = _nativeBibleEditions.Any(item => item.InstallationId == source.NativeInstallationId)
                ? "Saída nativa · edição instalada, sem consulta ao Holyrics."
                : "Edição nativa indisponível; nenhuma tradução alternativa será usada.";
            BibleCopyrightText.Text = source.Note;
            return;
        }
        BibleSourceNoteText.Text = source.IsHolyrics
            ? "Saída: Holyrics (" + source.Title + "). O texto desta prévia é local e pode ter diferenças de edição em relação à Bíblia instalada no Holyrics."
            : "Saída: tela própria do Lyravoxen · texto da versão local selecionada.";
        BibleCopyrightText.Text = source.IsHolyrics
            ? "A Bíblia precisa estar instalada e licenciada no Holyrics."
            : source.Note;
    }

    private async void RefreshHolyricsBibleVersions_Click(object sender, RoutedEventArgs e)
        => await RefreshBibleHolyricsVersionsAsync(showErrors: true);

    private async Task RefreshBibleHolyricsVersionsAsync(bool showErrors)
    {
        if (!_holyrics.IsConfigured)
        {
            if (showErrors)
                SetBibleStatus("Conecte o Holyrics (aba Ao vivo) para usar a ARC e as demais versões instaladas nele.", true);
            return;
        }

        try
        {
            SetBibleStatus("Consultando as Bíblias instaladas no Holyrics...");
            var versions = await _holyrics.GetBibleVersionsAsync();
            RebuildBibleSources(versions);
            if (BibleSourceBox.SelectedItem is BibleSourceOption { NativeInstallationId: not null }) return;
            var hasArc = versions.Any(v => string.Equals(v.Version, "pt_arc", StringComparison.OrdinalIgnoreCase));
            SetBibleStatus(hasArc
                ? versions.Count + " versões no Holyrics. ARC pronta para projetar."
                : versions.Count + " versões no Holyrics, mas a ARC (pt_arc) não está instalada nele.", showErrors);
        }
        catch (Exception ex)
        {
            if (showErrors)
                SetBibleStatus("Falha ao consultar o Holyrics: " + ex.Message, true);
            else
                SetBibleStatus("Holyrics não respondeu (" + ex.Message + "). Use o botão ↻ Holyrics quando ele estiver aberto.");
        }
    }

    private void BibleSourceBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_bibleUiUpdating || BibleSourceBox.SelectedItem is null) return;
        _bibleSourceChosenByUser = true;
        UpdateBibleSourceNote();
        var current = SelectedBibleVerses();
        _ = ReloadBibleChapterTextAsync(current.FirstOrDefault()?.Number, current.Count > 1 ? (int?)current[^1].Number : null);
    }

    private async void BibleBooksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_bibleUiUpdating || BibleBooksList.SelectedItem is not BibleBookInfo book) return;
        _bibleTypedReference = null;
        _bibleUiUpdating = true;
        try { BibleChaptersList.ItemsSource = Enumerable.Range(1, book.Chapters).ToList(); BibleChaptersList.SelectedItem = 1; }
        finally { _bibleUiUpdating = false; }
        await ReloadBibleChapterTextAsync();
        RememberBibleHistory();
    }

    private async void BibleChaptersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_bibleUiUpdating || BibleChaptersList.SelectedItem is not int) return;
        _bibleTypedReference = null;
        await ReloadBibleChapterTextAsync();
        RememberBibleHistory();
    }

    private void BibleReadingList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_bibleUiUpdating) return;
        SynchronizeBibleVerseSelection(BibleReadingList, BibleVersesList);
        QueueBibleSelectionProjection();
    }

    private void BibleVersesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_bibleUiUpdating) return;
        SynchronizeBibleVerseSelection(BibleVersesList, BibleReadingList);
        QueueBibleSelectionProjection();
    }

    // Um clique projeta; eventos consecutivos de seleção são agrupados e só o estado final é enviado.
    private void QueueBibleSelectionProjection()
    {
        var requestId = Interlocked.Increment(ref _bibleSelectionProjectionRequest);
        _ = ProjectBibleSelectionAfterSelectionAsync(requestId);
    }

    private async Task ProjectBibleSelectionAfterSelectionAsync(int requestId)
    {
        // Compatibility keeps its existing debounce; local rendering needs no fixed delay.
        if (BibleSourceBox.SelectedItem is BibleSourceOption { IsHolyrics: true })
            await Task.Delay(110);
        else
            await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background);
        if (requestId != Volatile.Read(ref _bibleSelectionProjectionRequest) ||
            _bibleUiUpdating || !IsLoaded || SelectedBibleVerses().Count == 0)
            return;
        await ProjectBibleSelectionAsync();
    }

    private void SynchronizeBibleVerseSelection(System.Windows.Controls.ListBox source, System.Windows.Controls.ListBox target)
    {
        var selected = source.SelectedItems.OfType<BibleVerseItem>().ToList();
        _bibleUiUpdating = true;
        try { target.SelectedItems.Clear(); foreach (var verse in selected) target.SelectedItems.Add(verse); }
        finally { _bibleUiUpdating = false; }
        UpdateBiblePreview();
        RememberBibleHistory();
    }

    private void LoadBibleShortcuts()
    {
        try
        {
            if (File.Exists(_bibleShortcutsFile))
            {
                var saved = JsonSerializer.Deserialize<BibleShortcutStore>(File.ReadAllText(_bibleShortcutsFile));
                if (saved is not null)
                {
                    _bibleFavorites.Clear();
                    _bibleFavorites.AddRange(saved.Favorites.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct(StringComparer.OrdinalIgnoreCase).Take(12));
                    _bibleHistory.Clear();
                    _bibleHistory.AddRange(saved.History.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct(StringComparer.OrdinalIgnoreCase).Take(20));
                }
            }
        }
        catch (Exception ex) { Services.AppLog.Info("[bíblia] Não foi possível ler favoritos/histórico: " + ex.Message); }
        RefreshBibleShortcuts();
    }

    private void SaveBibleShortcuts()
    {
        try
        {
            var folder = Path.GetDirectoryName(_bibleShortcutsFile);
            if (!string.IsNullOrWhiteSpace(folder)) Directory.CreateDirectory(folder);
            var temporaryFile = _bibleShortcutsFile + ".tmp";
            var json = JsonSerializer.Serialize(new BibleShortcutStore(_bibleFavorites.ToList(), _bibleHistory.ToList()));
            File.WriteAllText(temporaryFile, json);
            File.Move(temporaryFile, _bibleShortcutsFile, overwrite: true);
        }
        catch (Exception ex) { Services.AppLog.Info("[bíblia] Não foi possível guardar favoritos/histórico: " + ex.Message); }
    }

    private void RefreshBibleShortcuts()
    {
        BibleFavoritesList.ItemsSource = _bibleFavorites.ToList();
        BibleHistoryList.ItemsSource = _bibleHistory.ToList();
        var current = GetBibleSelectionReference()?.ToString();
        BibleFavoriteToggleButton.Content = current is not null && _bibleFavorites.Contains(current, StringComparer.OrdinalIgnoreCase) ? "★ Favorito" : "☆ Favoritar";
    }

    private void RememberBibleHistory()
    {
        var reference = GetBibleSelectionReference()?.ToString();
        if (string.IsNullOrWhiteSpace(reference)) return;
        _bibleHistory.RemoveAll(value => string.Equals(value, reference, StringComparison.OrdinalIgnoreCase));
        _bibleHistory.Insert(0, reference);
        if (_bibleHistory.Count > 20) _bibleHistory.RemoveRange(20, _bibleHistory.Count - 20);
        SaveBibleShortcuts();
        RefreshBibleShortcuts();
    }

    private void BibleFavoriteToggle_Click(object sender, RoutedEventArgs e)
    {
        var reference = GetBibleSelectionReference()?.ToString();
        if (string.IsNullOrWhiteSpace(reference)) return;
        var index = _bibleFavorites.FindIndex(value => string.Equals(value, reference, StringComparison.OrdinalIgnoreCase));
        if (index >= 0) _bibleFavorites.RemoveAt(index);
        else { _bibleFavorites.Insert(0, reference); if (_bibleFavorites.Count > 12) _bibleFavorites.RemoveAt(_bibleFavorites.Count - 1); }
        SaveBibleShortcuts();
        RefreshBibleShortcuts();
    }

    private async void BibleShortcutList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is not System.Windows.Controls.ListBox list || list.SelectedItem is not string reference) return;
        _bibleUiUpdating = true;
        try { BibleSearchBox.Text = reference; }
        finally { _bibleUiUpdating = false; }
        BibleSubTabs.SelectedIndex = 0;
        await LocateBibleReferenceAsync(project: false);
    }

    private async void BibleVersesList_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Enter) return;
        e.Handled = true;
        await ProjectBibleSelectionAsync();
    }

    private async void BibleSearchBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Enter) return;
        e.Handled = true;
        ExpandTypedBookPrefix();
        await LocateBibleReferenceAsync(project: true);
    }

    private async void BibleLocate_Click(object sender, RoutedEventArgs e)
        => await LocateBibleReferenceAsync(project: false);

    private async Task LocateBibleReferenceAsync(bool project)
    {
        var text = BibleSearchBox.Text.Trim();
        if (text.Length == 0) return;

        var parsed = BibleReferenceParser.TryParseReference(text, allowBookOnly: true);
        if (parsed is null)
        {
            SetBibleStatus("Não entendi “" + text + "”. Exemplos: João 3:16 · Sl 23 · 1 Co 13:4-7 · Gênesis 1");
            return;
        }

        _bibleTypedReference = parsed.VerseStart.HasValue ? parsed : null;
        _bibleUiUpdating = true;
        try
        {
            BibleBooksList.SelectedItem = parsed.Book;
            BibleBooksList.ScrollIntoView(parsed.Book);
            BibleChaptersList.ItemsSource = Enumerable.Range(1, parsed.Book.Chapters).ToList();
            BibleChaptersList.SelectedItem = parsed.Chapter;
            BibleChaptersList.ScrollIntoView(parsed.Chapter);
            BibleSearchBox.Text = parsed.ToString();
            BibleSearchBox.SelectAll();
        }
        finally
        {
            _bibleUiUpdating = false;
        }

        var load = ReloadBibleChapterTextAsync(parsed.VerseStart, parsed.VerseEnd);
        var loadRevision = _bibleLoadVersion;
        await load;
        if (loadRevision != _bibleLoadVersion) return;
        RememberBibleHistory();
        if (project && parsed.VerseStart.HasValue) await ProjectBibleSelectionAsync();
    }

    private async Task ReloadBibleChapterTextAsync(int? selectVerseStart = null, int? selectVerseEnd = null)
    {
        if (BibleBooksList.SelectedItem is not BibleBookInfo book || BibleChaptersList.SelectedItem is not int chapter) return;

        Interlocked.Increment(ref _bibleSelectionProjectionRequest);
        var requestId = Interlocked.Increment(ref _bibleLoadVersion);
        var source = BibleSourceBox.SelectedItem as BibleSourceOption;
        // O texto local aparece sempre na prévia. A versão instalada no Holyrics continua sendo a saída final.
        const bool numbersOnly = false;
        ApplyBibleVerseLayout(numbersOnly);
        _bibleUiUpdating = true;
        try
        {
            _bibleVerses = new List<BibleVerseItem>();
            BibleVersesList.ItemsSource = null;
            BibleReadingList.ItemsSource = null;
        }
        finally
        {
            _bibleUiUpdating = false;
        }

        UpdateBiblePreview();

        if (source is { NativeInstallationId: not null })
        {
            await LoadNativeBibleChapterAsync(source, book, chapter, requestId, selectVerseStart, selectVerseEnd);
            return; // no legacy/API fallback for a native edition
        }
        var previewVersion = source is { IsHolyrics: false }
            ? BibleReaderService.FreePortugueseVersions.FirstOrDefault(v => v.Slug == source.Id)
            : BibleReaderService.FreePortugueseVersions[0];
        if (previewVersion is null)
        {
            SetBibleStatus("Edição indisponível; nenhuma substituição automática.");
            return;
        }
        var local = ResolveLocalBibleBook(book);
        if (local is null)
        {
            SetBibleStatus(_bibleCatalog.Count == 0
                ? "Carregando o catálogo de textos... Pelo Holyrics já dá para projetar digitando a referência."
                : "Texto local indisponível para " + book.Name + ". Digite a referência e projete pelo Holyrics.");
            return;
        }

        SetBibleStatus("Carregando " + book.Name + " " + chapter + "...");
        try
        {
            var result = await _bibleReader.GetChapterAsync(previewVersion.Slug, local, chapter);
            if (requestId != _bibleLoadVersion) return;

            var verses = result.Verses.Select((text, index) => new BibleVerseItem(chapter, index + 1, numbersOnly ? "" : text)).ToList();
            _bibleUiUpdating = true;
            try
            {
                _bibleVerses = verses;
                BibleVersesList.ItemsSource = _bibleVerses;
                BibleReadingList.ItemsSource = _bibleVerses;
            }
            finally
            {
                _bibleUiUpdating = false;
            }

            if (selectVerseStart.HasValue) SelectBibleVerses(selectVerseStart.Value, selectVerseEnd);
            else UpdateBiblePreview();

            SetBibleStatus(book.Name + " " + chapter + " · " + verses.Count + " versículos" +
                           (source is { IsHolyrics: true }
                               ? " · prévia local: " + previewVersion.Name + " · saída: " + source.Title
                               : " · texto: " + previewVersion.Name));
            if (!string.IsNullOrWhiteSpace(result.Copyright) && source is { IsHolyrics: false })
                BibleCopyrightText.Text = result.Copyright;
        }
        catch (Exception ex)
        {
            if (requestId != _bibleLoadVersion) return;
            SetBibleStatus("Não foi possível carregar o texto de " + book.Name + " " + chapter + " (" + ex.Message +
                           "). Você ainda pode projetar digitando a referência.");
        }
    }

    private void ApplyBibleVerseLayout(bool numbersOnly)
    {
        // Os templates de número/grade já são declarados diretamente no XAML de BibleVersesList.
        // Não buscar recursos inexistentes em runtime: FindResource retornava um NamedObject e
        // causava ResourceReferenceKeyNotFoundException/InvalidCastException ao abrir um livro.
    }

    private void SelectBibleVerses(int start, int? end)
    {
        _bibleUiUpdating = true;
        try
        {
            BibleVersesList.SelectedItems.Clear();
            BibleReadingList.SelectedItems.Clear();
            if (_bibleVerses.Count > 0)
            {
                var local = BibleSourceBox.SelectedItem is BibleSourceOption { IsHolyrics: false };
                var first = start == int.MaxValue ? _bibleVerses[^1].Number :
                    local ? start : Math.Clamp(start, 1, _bibleVerses.Count);
                var last = local ? end ?? first :
                    end.HasValue ? Math.Clamp(end.Value, first, _bibleVerses.Count) : first;
                if (local && (first < 1 || last < first || last > 999 ||
                    _bibleVerses.Count(v => v.Number >= first && v.Number <= last) != last - first + 1))
                {
                    SetBibleStatus("Referência indisponível nesta edição; nenhum versículo substituído.");
                    UpdateBiblePreview();
                    return;
                }
                foreach (var verse in _bibleVerses.Where(v => v.Number >= first && v.Number <= last))
                {
                    BibleVersesList.SelectedItems.Add(verse);
                    BibleReadingList.SelectedItems.Add(verse);
                }
                var anchor = _bibleVerses.FirstOrDefault(v => v.Number == first);
                if (anchor is not null) { BibleVersesList.ScrollIntoView(anchor); BibleReadingList.ScrollIntoView(anchor); }
            }
        }
        finally { _bibleUiUpdating = false; }
        UpdateBiblePreview();
        RememberBibleHistory();
    }

    private List<BibleVerseItem> SelectedBibleVerses()
        => BibleVersesList.SelectedItems.OfType<BibleVerseItem>().OrderBy(v => v.Number).ToList();

    private static string ComposeBibleText(IReadOnlyList<BibleVerseItem> verses)
        => string.Join(" ", verses.Select(v => verses.Count > 1 ? v.Number + " " + v.Text : v.Text));

    private BibleReference? GetBibleSelectionReference()
    {
        if (BibleBooksList.SelectedItem is not BibleBookInfo book || BibleChaptersList.SelectedItem is not int chapter) return null;

        var selected = SelectedBibleVerses();
        if (selected.Count > 0)
        {
            var end = selected[^1].Number > selected[0].Number ? (int?)selected[^1].Number : null;
            return new BibleReference(book, chapter, selected[0].Number, end);
        }

        var typed = _bibleTypedReference;
        if (typed is not null && typed.Book.Number == book.Number && typed.Chapter == chapter) return typed;
        return new BibleReference(book, chapter, null, null);
    }

    private void UpdateBiblePreview()
    {
        var reference = GetBibleSelectionReference();
        if (reference is null)
        {
            BiblePreviewReferenceText.Text = "Nenhum versículo selecionado";
            BiblePreviewVerseText.Text = "Digite uma referência ou escolha livro, capítulo e versículo.";
            BiblePreviewVersionText.Text = "";
            BibleProjectionStateText.Text = "PRONTO PARA PROJETAR";
            return;
        }

        BiblePreviewReferenceText.Text = reference.ToString();
        var selected = SelectedBibleVerses();
        var source = BibleSourceBox.SelectedItem as BibleSourceOption;
        var localPreviewVersion = source is { IsHolyrics: true }
            ? BibleReaderService.FreePortugueseVersions[0].Name
            : source?.Title ?? "Versão local";
        BiblePreviewVersionText.Text = source is { IsHolyrics: true }
            ? "Prévia local: " + localPreviewVersion + " · saída: " + source.Title
            : "Texto de prévia: " + localPreviewVersion;

        if (selected.Count > 0)
        {
            BiblePreviewVerseText.Text = ComposeBibleText(selected);
            BibleProjectionStateText.Text = "PRONTO PARA PROJETAR";
        }
        else if (reference.VerseStart.HasValue)
        {
            var selectedVerse = _bibleVerses.FirstOrDefault(item => item.Number == reference.VerseStart.Value);
            BiblePreviewVerseText.Text = selectedVerse?.Text ??
                "O versículo foi localizado, mas o texto local ainda não está disponível.";
            BibleProjectionStateText.Text = "REFERÊNCIA SELECIONADA";
        }
        else
        {
            BiblePreviewVerseText.Text = "Escolha um versículo na lista ao lado.";
            BibleProjectionStateText.Text = "ESCOLHA UM VERSÍCULO";
        }
    }

    private bool HandleBibleKeyboardNavigation(System.Windows.Input.KeyEventArgs e)
    {
        // Não roubar as setas quando o operador está escolhendo a versão no ComboBox.
        if (System.Windows.Input.Keyboard.FocusedElement is System.Windows.Controls.ComboBox) return false;
        var key = e.Key == System.Windows.Input.Key.System ? e.SystemKey : e.Key;
        var modifiers = System.Windows.Input.Keyboard.Modifiers;
        var direction = key is System.Windows.Input.Key.Left or System.Windows.Input.Key.Up or System.Windows.Input.Key.PageUp ? -1
            : key is System.Windows.Input.Key.Right or System.Windows.Input.Key.Down or System.Windows.Input.Key.PageDown ? 1 : 0;
        if (direction == 0) return false;

        if ((modifiers & (System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift)) ==
            (System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift))
        {
            if (key is not (System.Windows.Input.Key.Left or System.Windows.Input.Key.Right or System.Windows.Input.Key.Up or System.Windows.Input.Key.Down)) return false;
            e.Handled = true;
            _ = NavigateBibleBookAsync(direction);
            return true;
        }
        if ((modifiers & System.Windows.Input.ModifierKeys.Control) != 0 ||
            key is System.Windows.Input.Key.Up or System.Windows.Input.Key.Down or System.Windows.Input.Key.PageUp or System.Windows.Input.Key.PageDown)
        {
            e.Handled = true;
            _ = NavigateBibleChapterAsync(direction);
            return true;
        }
        if (key is System.Windows.Input.Key.Left or System.Windows.Input.Key.Right)
        {
            e.Handled = true;
            _ = StepBibleVerseAsync(direction);
            return true;
        }
        return false;
    }

    private void ResetBibleKeyboardSearch()
    {
        _bibleUiUpdating = true;
        try
        {
            BibleSearchBox.Clear();
            if (BibleBooksList.ItemsSource is System.ComponentModel.ICollectionView view)
            {
                view.Filter = null;
                view.Refresh();
            }
        }
        finally { _bibleUiUpdating = false; }
    }

    private async Task NavigateBibleChapterAsync(int direction)
    {
        if (BibleBooksList.SelectedItem is not BibleBookInfo book || BibleChaptersList.SelectedItem is not int chapter) return;
        var target = chapter + direction;
        if (target < 1 || target > book.Chapters)
        {
            SetBibleStatus(direction > 0 ? "Último capítulo de " + book.Name + "." : "Primeiro capítulo de " + book.Name + ".");
            return;
        }
        ResetBibleKeyboardSearch();
        _bibleTypedReference = null;
        _bibleUiUpdating = true;
        try { BibleChaptersList.SelectedItem = target; BibleChaptersList.ScrollIntoView(target); }
        finally { _bibleUiUpdating = false; }
        await ReloadBibleChapterTextAsync(direction > 0 ? 1 : int.MaxValue, null);
        if (_bibleVerses.Count > 0) await ProjectBibleSelectionAsync();
    }

    private async Task NavigateBibleBookAsync(int direction)
    {
        if (BibleBooksList.SelectedItem is not BibleBookInfo current) return;
        var target = BibleReferenceParser.Books.FirstOrDefault(book => book.Number == current.Number + direction);
        if (target is null)
        {
            SetBibleStatus(direction > 0 ? "Último livro da Bíblia." : "Primeiro livro da Bíblia.");
            return;
        }
        ResetBibleKeyboardSearch();
        _bibleTypedReference = null;
        _bibleUiUpdating = true;
        try
        {
            BibleBooksList.SelectedItem = target;
            BibleBooksList.ScrollIntoView(target);
            BibleChaptersList.ItemsSource = Enumerable.Range(1, target.Chapters).ToList();
            BibleChaptersList.SelectedItem = 1;
            BibleChaptersList.ScrollIntoView(1);
        }
        finally { _bibleUiUpdating = false; }
        await ReloadBibleChapterTextAsync(1, null);
        if (_bibleVerses.Count > 0) await ProjectBibleSelectionAsync();
        RememberBibleHistory();
    }

    private async void BiblePrevious_Click(object sender, RoutedEventArgs e) => await StepBibleVerseAsync(-1);

    private async void BibleNext_Click(object sender, RoutedEventArgs e) => await StepBibleVerseAsync(1);

    // Anterior/Próximo andam um versículo (atravessando capítulos) e já projetam.
    private async Task StepBibleVerseAsync(int direction)
    {
        if (BibleBooksList.SelectedItem is not BibleBookInfo book || BibleChaptersList.SelectedItem is not int chapter) return;
        if (_bibleVerses.Count == 0)
        {
            SetBibleStatus("Sem texto carregado para andar de versículo em versículo. Digite a próxima referência.");
            return;
        }

        var selected = SelectedBibleVerses();
        var edge = selected.Count == 0 ? (direction > 0 ? 0 : int.MaxValue) :
            direction > 0 ? selected[^1].Number : selected[0].Number;
        // Navigate the actual editorial numbers; an omitted number is not a verse.
        var target = direction > 0
            ? _bibleVerses.FirstOrDefault(verse => verse.Number > edge)
            : _bibleVerses.LastOrDefault(verse => verse.Number < edge);
        if (target is not null)
        {
            SelectBibleVerses(target.Number, null);
            await ProjectBibleSelectionAsync();
            return;
        }

        var nextChapter = chapter + direction;
        if (nextChapter < 1 || nextChapter > book.Chapters)
        {
            SetBibleStatus(direction > 0 ? "Fim de " + book.Name + "." : "Início de " + book.Name + ".");
            return;
        }

        _bibleTypedReference = null;
        _bibleUiUpdating = true;
        try
        {
            BibleChaptersList.SelectedItem = nextChapter;
            BibleChaptersList.ScrollIntoView(nextChapter);
        }
        finally
        {
            _bibleUiUpdating = false;
        }

        var native = BibleSourceBox.SelectedItem is BibleSourceOption { NativeInstallationId: not null };
        var load = ReloadBibleChapterTextAsync(native ? null : direction > 0 ? 1 : int.MaxValue, null);
        var loadRevision = _bibleLoadVersion;
        await load;
        if (loadRevision != _bibleLoadVersion ||
            BibleBooksList.SelectedItem is not BibleBookInfo actualBook || actualBook.Number != book.Number ||
            BibleChaptersList.SelectedItem is not int actualChapter || actualChapter != nextChapter) return;
        if (native && _bibleVerses.Count > 0)
            SelectBibleVerses(direction > 0 ? _bibleVerses[0].Number : _bibleVerses[^1].Number, null);
        await ProjectBibleSelectionAsync();
    }

    private async void ProjectBibleSelection_Click(object sender, RoutedEventArgs e) => await ProjectBibleSelectionAsync();

    private async Task ProjectBibleSelectionAsync()
    {
        var reference = GetBibleSelectionReference();
        if (reference is null || !reference.VerseStart.HasValue)
        {
            SetBibleStatus("Escolha um versículo (ou digite a referência) antes de projetar.");
            return;
        }

        if (BibleSourceBox.SelectedItem is not BibleSourceOption source)
        {
            SetBibleStatus("Escolha a versão da Bíblia.");
            return;
        }

        var referenceText = reference.ToString();
        if (source.IsHolyrics)
        {
            if (!_holyricsEnabled)
            {
                SetBibleStatus("Ative a integração com o Holyrics (aba Ao vivo) para projetar a " + source.Title + ".", true);
                return;
            }

            try
            {
                await _holyrics.ShowBibleVerseAsync(referenceText, source.Id);
                DetachBibleOutputPreview("Holyrics · retorno visual indisponível");
                BibleProjectionStateText.Text = "ENVIADO AO HOLYRICS · " + referenceText;
                RememberBibleHistory();
                SetBibleStatus("Projetado no Holyrics: " + referenceText + " — " + source.Title, true);
                // Não reativar a janela após cada versículo; preserve o foco atual do operador.
            }
            catch (Exception ex)
            {
                SetBibleStatus("Não foi possível projetar no Holyrics: " + ex.Message, true);
            }

            return;
        }

        var selected = SelectedBibleVerses();
        if (selected.Count == 0)
        {
            SetBibleStatus("Esta versão ainda não tem o texto carregado. Conecte-se à internet uma vez para guardá-lo.", true);
            return;
        }

        try
        {
            if (selected[^1].Number - selected[0].Number + 1 != selected.Count)
            {
                SetBibleStatus("Seleção não contígua; escolha um intervalo completo.");
                return;
            }
            var projectionReference = referenceText;
            var projectionCredit = "";
            var projectionText = ComposeBibleText(selected);
            if (source.NativeInstallationId is not null)
            {
                if (!TryGetNativeBibleProjection(source, reference, selected, out projectionText, out projectionCredit))
                {
                    SetBibleStatus("Edição nativa não confirmada ou referência indisponível; projeção recusada.", true);
                    return;
                }
                projectionReference += " · " + source.Title;
            }
            // Reuse the actual output window; do not decode its background or activate
            // it again on every verse, and do not flash the previous lyric.
            string? outputDevice = null;
            if (_projection is null || !_projection.IsVisible)
                outputDevice = EnsureProjectionWindow(activate: false, initializeLyric: false);
            _projection!.ShowBibleVerse(projectionReference, projectionText, projectionCredit);
            AttachBibleOutputPreview(_projection);
            BibleProjectionStateText.Text = "PROJETADO NA TELA PRÓPRIA · " + referenceText;
            RememberBibleHistory();
            SetBibleStatus("Enviado para a projeção própria: " + referenceText +
                           (string.IsNullOrWhiteSpace(outputDevice) ? "" : " | Monitor: " + outputDevice), true);
        }
        catch (Exception ex)
        {
            SetBibleStatus("Não foi possível abrir a tela de projeção: " + ex.Message, true);
        }
    }

    private void ClearBibleProjection_Click(object sender, RoutedEventArgs e)
    {
        Interlocked.Increment(ref _bibleSelectionProjectionRequest);
        try
        {
            // The Bible clear action must not close a native lyric output.
            if (_projection is { IsVisible: true, IsBibleDisplaying: true }) _projection.Close();
        }
        catch (Exception ex)
        {
            SetBibleStatus("Falha ao fechar a projeção própria: " + ex.Message);
        }

        if (BibleSourceBox.SelectedItem is BibleSourceOption { IsHolyrics: true } &&
            _holyricsEnabled && _holyrics.IsConfigured)
            _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());
        DetachBibleOutputPreview("Sem retorno da saída própria");
        BibleProjectionStateText.Text = "TELÃO LIMPO";
        SetBibleStatus("Telão limpo.", true);
    }

    private bool _resumeMusicProjectionAfterEnd;

    private void OpenLocalProjection_Click(object sender, RoutedEventArgs e)
    {
        _resumeMusicProjectionAfterEnd = false;
        if (_projection is { IsVisible: true })
        {
            _projection.Close();
            LocalProjectionToggleButton.Content = "Abrir projeção própria";
            StatusText.Text = "Projeção própria fechada. O Lyravoxen continua aberto.";
            return;
        }

        EnsureProjectionWindow();
        LocalProjectionToggleButton.Content = "Fechar projeção própria";
        StatusText.Text = "Projeção própria aberta. Pressione ESC ou use Fechar projeção própria para sair.";
    }

    private void AttachBibleOutputPreview(ProjectionWindow window)
    {
        // The visual is the actual Lyravoxen output, not the selected text.
        // Holyrics has no verified visual return in this path.
        if (BibleOutputPreview.Fill is not System.Windows.Media.VisualBrush existing ||
            !ReferenceEquals(existing.Visual, window.Content))
            BibleOutputPreview.Fill = new System.Windows.Media.VisualBrush((System.Windows.Media.Visual)window.Content)
            {
                Stretch = System.Windows.Media.Stretch.Uniform
            };
        BibleOutputStatus.Text = "Espelho da janela Lyravoxen";
    }

    private void DetachBibleOutputPreview(string status)
    {
        BibleOutputPreview.Fill = System.Windows.Media.Brushes.Black;
        BibleOutputStatus.Text = status;
    }

    private string? EnsureProjectionWindow(bool activate = true, bool initializeLyric = true)
    {
        if (_projection is null || !_projection.IsVisible)
        {
            _projection = new ProjectionWindow { ShowActivated = activate };
            var opened = _projection;
            _projection.Closed += (_, _) =>
            {
                if (LocalProjectionToggleButton is not null)
                    LocalProjectionToggleButton.Content = "Abrir projeção própria";
                if (ReferenceEquals(_projection, opened)) DetachBibleOutputPreview("Sem retorno da saída própria");
            };
        }
        // Preserve the existing music path; prepare the Bible visual without
        // flashing the prior lyric or stealing focus.
        var outputDevice = _projection.ShowOnOutputDisplay(activate: activate);
        _projection.SetMaxLines(_maxProjectionLines);
        _projection.SetBackgroundImage(_selectedProjectionBackgroundPath);
        if (initializeLyric) _projection.ShowLyric(_currentProjectedLyric);
        return outputDevice;
    }

    private void SelectProjectionBackground_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Escolha um fundo de projeção",
            Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            if (extension is not ".jpg" and not ".jpeg" and not ".png")
                throw new InvalidDataException("Use uma imagem JPG ou PNG.");
            var folder = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,
                "Lyravoxen", "ProjectionBackgrounds");
            Directory.CreateDirectory(folder);
            var target = Path.Combine(folder, "background-" + Guid.NewGuid().ToString("N") + extension);
            File.Copy(dialog.FileName, target, false);
            _selectedProjectionBackgroundPath = target;
            EnsureProjectionWindow();
            _projection!.SetBackgroundImage(target);
            SaveProjectionBackgroundPreference(target);
            StatusText.Text = "Fundo personalizado aplicado à projeção.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível aplicar o fundo: " + ex.Message;
            System.Windows.MessageBox.Show(this, ex.Message, "Fundo de projeção", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SaveProjectionBackgroundPreference(string path)
    {
        try
        {
            var current = File.Exists(_preferencesFile)
                ? JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile)) ?? new()
                : new ProjectionPreferences();
            current.ProjectionBackgroundPath = path;
            Directory.CreateDirectory(Path.GetDirectoryName(_preferencesFile)!);
            var temp = _preferencesFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, _preferencesFile, true);
        }
        catch (Exception ex) { StatusText.Text = "Fundo aplicado, mas a preferência não pôde ser salva: " + ex.Message; }
    }

    private Microsoft.Web.WebView2.Wpf.WebView2? ActiveBrowserView => (BrowserTabs.SelectedItem as TabItem)?.Content as Microsoft.Web.WebView2.Wpf.WebView2;

    private static bool _uBlockExtensionInstalled;
    private static Task<CoreWebView2Environment>? _extensionEnabledEnvironmentTask;

    private static Task<CoreWebView2Environment> GetExtensionEnabledEnvironmentAsync()
    {
        _extensionEnabledEnvironmentTask ??= CreateExtensionEnabledEnvironmentAsync();
        return _extensionEnabledEnvironmentTask;
    }

    private static Task<CoreWebView2Environment> CreateExtensionEnabledEnvironmentAsync()
    {
        var userData = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "WebView2");
        var options = new CoreWebView2EnvironmentOptions { AreBrowserExtensionsEnabled = true };
        return CoreWebView2Environment.CreateAsync(null, userData, options);
    }

    private async Task InitializeBrowserViewAsync(Microsoft.Web.WebView2.Wpf.WebView2 view)
    {
        _ = BrowserAdBlocker.InitializeAsync();
        var environment = await GetExtensionEnabledEnvironmentAsync();
        await view.EnsureCoreWebView2Async(environment);

        // Load the official, unmodified uBlock Origin Lite Edge build when bundled.
        // The extension is installed in the WebView2 profile and persists across launches.
        if (!_uBlockExtensionInstalled)
        {
            var extensionPath = Path.Combine(AppContext.BaseDirectory, "Extensions", "uBOLite");
            var manifestPath = Path.Combine(extensionPath, "manifest.json");
            if (File.Exists(manifestPath))
            {
                try
                {
                    await view.CoreWebView2.Profile.AddBrowserExtensionAsync(extensionPath);
                    _uBlockExtensionInstalled = true;
                    StatusText.Text = "uBlock Origin Lite instalado no navegador interno.";
                }
                catch (Exception ex)
                {
                    StatusText.Text = "Extensão de proteção não pôde ser ativada: " + ex.Message;
                }
            }
        }

        BrowserAdBlocker.Attach(view.CoreWebView2);
        BrowserAdBlocker.BlockedCountChanged -= OnBrowserAdBlockedCountChanged;
        BrowserAdBlocker.BlockedCountChanged += OnBrowserAdBlockedCountChanged;
        RefreshBrowserProtectionStatus();
        view.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
        view.CoreWebView2.Settings.IsStatusBarEnabled = true;
        view.CoreWebView2.NavigationCompleted += (_, _) =>
        {
            _ = BrowserAdBlocker.ReapplyYouTubeAdBlockAsync(view.CoreWebView2, view.Source?.ToString());
            if (ReferenceEquals(ActiveBrowserView, view) && view.Source is not null)
                Dispatcher.Invoke(() => YoutubeSearchBox.Text = view.Source.ToString());
        };
    }

    private long _lastAdBlockUiTicks;
    private void OnBrowserAdBlockedCountChanged()
    {
        var now = Environment.TickCount64;
        if (now - Volatile.Read(ref _lastAdBlockUiTicks) < 350) return;
        Volatile.Write(ref _lastAdBlockUiTicks, now);
        Dispatcher.BeginInvoke(new Action(RefreshBrowserProtectionStatus));
    }

    private void RefreshBrowserProtectionStatus()
    {
        BrowserProtectionToggleButton.Content = BrowserAdBlocker.Enabled
            ? "🛡 Proteção ligada"
            : "Proteção desligada";
        BrowserProtectionStatusText.Text = BrowserAdBlocker.Enabled
            ? $"Proteção ativa · {BrowserAdBlocker.RuleCount:N0} regras · {BrowserAdBlocker.BlockedCount:N0} solicitações bloqueadas"
            : "Proteção desativada para todas as abas";
    }

    private void BrowserProtectionToggle_Click(object sender, RoutedEventArgs e)
    {
        BrowserAdBlocker.Enabled = !BrowserAdBlocker.Enabled;
        RefreshBrowserProtectionStatus();
    }

    private void BrowserAllowSite_Click(object sender, RoutedEventArgs e)
    {
        BrowserAdBlocker.AllowCurrentSite(ActiveBrowserView?.Source?.ToString());
        StatusText.Text = "Exceção registrada para o domínio desta aba.";
        RefreshBrowserProtectionStatus();
    }

    private async void NewBrowserTab_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var view = new Microsoft.Web.WebView2.Wpf.WebView2();
            var tab = new TabItem { Header = "YouTube " + (++_browserTabNumber), Content = view };
            BrowserTabs.Items.Add(tab);
            BrowserTabs.SelectedItem = tab;
            await InitializeBrowserViewAsync(view);
            view.CoreWebView2.Navigate("https://www.youtube.com/");
            _searchWebViewReady = true;
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível abrir nova aba: " + ex.Message; }
    }

    private void CloseBrowserTab_Click(object sender, RoutedEventArgs e)
    {
        if (BrowserTabs.Items.Count <= 1) { StatusText.Text = "Mantenha pelo menos uma aba aberta."; return; }
        var index = BrowserTabs.SelectedIndex;
        BrowserTabs.Items.RemoveAt(index);
        BrowserTabs.SelectedIndex = Math.Max(0, index - 1);
    }

    private void BrowserTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, BrowserTabs)) return;
        var view = ActiveBrowserView;
        _searchWebViewReady = view?.CoreWebView2 is not null;
        if (view?.Source is not null) YoutubeSearchBox.Text = view.Source.ToString();
    }

    private void YoutubeSearch_Click(object sender, RoutedEventArgs e)
    {
        var view = ActiveBrowserView;
        if (view?.CoreWebView2 is null) { StatusText.Text = "A aba ainda está inicializando."; return; }
        var text = YoutubeSearchBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;
        if (YouTubeLink.TryGetVideoId(text) is not null) view.CoreWebView2.Navigate(text);
        else view.CoreWebView2.Navigate("https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(text));
    }

    private void YoutubeSearchBack_Click(object sender, RoutedEventArgs e)
    {
        var view = ActiveBrowserView;
        if (view?.CoreWebView2 is not null && view.CoreWebView2.CanGoBack) view.CoreWebView2.GoBack();
    }

    private void YoutubeSearchForward_Click(object sender, RoutedEventArgs e)
    {
        var view = ActiveBrowserView;
        if (view?.CoreWebView2 is not null && view.CoreWebView2.CanGoForward) view.CoreWebView2.GoForward();
    }

    private async void OpenQuickSite_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button button || button.Tag is not string site) return;
        var songQuery = string.Join(" ", new[] { MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim() }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        var target = site switch
        {
            "youtube" => string.IsNullOrWhiteSpace(songQuery) ? "https://www.youtube.com/" :
                "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(songQuery),
            "google" => string.IsNullOrWhiteSpace(songQuery) ? "https://www.google.com/" :
                "https://www.google.com/search?q=" + Uri.EscapeDataString(songQuery + " letra"),
            "cifraclub" => "https://www.cifraclub.com.br/",
            "vagalume" => "https://www.vagalume.com.br/",
            "letras" => "https://www.letras.mus.br/",
            "pedidosonline" => Lyravoxen.Services.NextToRequestsTransfer.OnlineRequestsUrl,
            "ouvir" => "https://www.ouvirmusica.com.br/",
            "harpa" => "https://www.google.com/search?q=" + Uri.EscapeDataString("Harpa Cristã hinos letras"),
            _ => "https://www.google.com/"
        };
        try
        {
            var header = site switch
            {
                "youtube" => "YouTube",
                "google" => "Google",
                "cifraclub" => "Cifra Club",
                "vagalume" => "Vagalume",
                "letras" => "Letras.mus.br",
                "pedidosonline" => "Pedidos Online",
                "ouvir" => "Ouvir Música",
                _ => "Harpa Cristã"
            };
            var tab = BrowserTabs.Items.OfType<TabItem>()
                .FirstOrDefault(item => string.Equals(item.Header?.ToString(), header, StringComparison.Ordinal));
            Microsoft.Web.WebView2.Wpf.WebView2 view;
            if (tab?.Content is Microsoft.Web.WebView2.Wpf.WebView2 existing)
            {
                view = existing;
                if (view.CoreWebView2 is null) await InitializeBrowserViewAsync(view);
            }
            else
            {
                view = new Microsoft.Web.WebView2.Wpf.WebView2();
                tab = new TabItem { Header = header, Content = view, Tag = "quick-site" };
                BrowserTabs.Items.Add(tab);
                await InitializeBrowserViewAsync(view);
            }
            view.CoreWebView2.Navigate(target);
            BrowserTabs.SelectedItem = tab;
            StatusText.Text = header + " aberto dentro do Lyravoxen.";
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível abrir " + site + ": " + ex.Message; }
    }

    private void CopyBrowserLink_Click(object sender, RoutedEventArgs e)
    {
        var url = ActiveBrowserView?.Source?.ToString();
        if (string.IsNullOrWhiteSpace(url)) { StatusText.Text = "Nenhum endereço disponível nesta aba."; return; }
        try { System.Windows.Clipboard.SetText(url); StatusText.Text = "Link copiado: " + url; }
        catch (Exception ex) { StatusText.Text = "Não foi possível copiar o link: " + ex.Message; }
        if (ActiveBrowserView is { } labBrowser) _ = ObserveNativeSearchClockAsync(labBrowser, url);
    }

    private void YoutubeSearchRefresh_Click(object sender, RoutedEventArgs e)
    {
        var view = ActiveBrowserView;
        if (view?.CoreWebView2 is not null) view.CoreWebView2.Reload();
    }
    private async void PrepareNext_Click(object sender, RoutedEventArgs e)
    {
        var browser = ActiveBrowserView;
        if (browser?.CoreWebView2 is null) return;
        string currentUrl;
        try
        {
            var encodedUrl = await browser.CoreWebView2.ExecuteScriptAsync("window.location.href");
            currentUrl = JsonSerializer.Deserialize<string>(encodedUrl) ?? "";
        }
        catch { currentUrl = browser.Source?.ToString() ?? ""; }
        var videoId = YouTubeLink.TryGetVideoId(currentUrl);
        if (videoId is null)
        {
            System.Windows.MessageBox.Show("Abra o vídeo desejado na aba Próxima música (não apenas a página de resultados) e tente preparar novamente.", "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        StatusText.Text = EnqueueNextOnline(videoId, "").Message;
    }

    private async Task<bool> CanReachYoutubeAsync()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://www.youtube.com/generate_204");
            using var response = await MetadataHttp.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            return response.IsSuccessStatusCode;
        }
        catch (OperationCanceledException) { return false; }
        catch (HttpRequestException) { return false; }
        catch (IOException) { return false; }
    }

    private static bool IsOfflineBackupUsable(LibraryVideo video) =>
        !string.IsNullOrWhiteSpace(video.LocalPath) &&
        File.Exists(video.LocalPath) &&
        (!video.OfflineExpiresAt.HasValue || video.OfflineExpiresAt.Value > DateTime.Now);

    private async void PlayNextPrepared_Click(object sender, RoutedEventArgs e)
    {
        if (_isLoadingVideo || (_pendingLocalSeek && _pendingPreparedLocalNext is not null && ReferenceEquals(_pendingPreparedLocalNextSelection, _nextOfflineVideo) && _nextOfflineVideo is not null)) return;
        if (_nextOfflineVideo is { } offline)
        {
            var localBackupAvailable = IsOfflineBackupUsable(offline);
            var originalUrl = !string.IsNullOrWhiteSpace(offline.Url)
                ? offline.Url
                : (string.IsNullOrWhiteSpace(offline.VideoId) ? "" : "https://www.youtube.com/watch?v=" + offline.VideoId);
            var originalVideoId = YouTubeLink.TryGetVideoId(originalUrl) ?? offline.VideoId;

            // A validade expira somente a cópia local. Nunca impede tentar o vídeo original online.
            var reachable = !string.IsNullOrWhiteSpace(originalVideoId) && await CanReachYoutubeAsync();
            if (!ReferenceEquals(_nextOfflineVideo, offline) || _isLoadingVideo) return;
            if (reachable)
            {
                var onlineUrl = "https://www.youtube.com/watch?v=" + originalVideoId;
                WorkspaceTabs.SelectedIndex = 0;
                _pendingOfflineFallbackVideo = localBackupAvailable ? offline : null;
                _pendingQueueVideoId = originalVideoId;
                _pendingQueueOfflineSelection = offline;
                if (await LoadVideoAsync(onlineUrl, true, autoplay: true))
                {
                    if (ReferenceEquals(_pendingQueueOfflineSelection, offline))
                        StatusText.Text = localBackupAvailable
                            ? "Internet disponível: aguardando o vídeo original do YouTube iniciar. A cópia offline válida está reservada para fallback."
                            : "Internet disponível: abrindo o vídeo original do YouTube. A cópia offline expirou e não será usada como fallback.";
                    return;
                }

                if (ReferenceEquals(_pendingQueueOfflineSelection, offline)) ClearPendingOnlineNext();
                _pendingOfflineFallbackVideo = null;
                if (!ReferenceEquals(_nextOfflineVideo, offline)) return;
                if (!localBackupAvailable)
                {
                    PlayNextButton.IsEnabled = true;
                    StatusText.Text = "O vídeo online não pôde ser preparado e a cópia offline está vencida ou indisponível. A próxima faixa foi preservada.";
                    return;
                }

                StatusText.Text = "O vídeo online não pôde ser preparado. Vou usar a cópia offline salva.";
            }
            else if (!localBackupAvailable)
            {
                _pendingOfflineFallbackVideo = null;
                PlayNextButton.IsEnabled = true;
                StatusText.Text = string.IsNullOrWhiteSpace(originalVideoId)
                    ? "Esta cópia não tem um vídeo original vinculado e o arquivo offline venceu ou não está disponível."
                    : "YouTube sem conexão e a cópia offline venceu ou não está disponível.";
                return;
            }
            else if (!string.IsNullOrWhiteSpace(originalVideoId))
            {
                _pendingOfflineFallbackVideo = null;
                StatusText.Text = "YouTube sem conexão: usando a cópia offline salva.";
            }

            _pendingOfflineFallbackVideo = null;
            WorkspaceTabs.SelectedIndex = 0;
            PlayLocalAudio(offline, consumePreparedNext: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(_nextVideoUrl)) return;
        var url = _nextVideoUrl;
        var queuedVideoId = YouTubeLink.TryGetVideoId(url);
        if (queuedVideoId is null) return;
        _pendingQueueOfflineSelection = null;
        _pendingQueueVideoId = queuedVideoId;
        WorkspaceTabs.SelectedIndex = 0;
        if (!await LoadVideoAsync(url, true, autoplay: true))
        {
            if (string.Equals(_pendingQueueVideoId, queuedVideoId, StringComparison.Ordinal)) ClearPendingOnlineNext();
            PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
        }
    }

    private async void LoadYoutube_Click(object sender, RoutedEventArgs e)
    {
        if (_isLoadingVideo) return;
        // Manual loading is not a request to consume the prepared queue.
        ClearPendingOnlineNext();
        ClearPendingPreparedLocalNext();
        // V438-P29: start the read-only shadow diagnosis before the player load, with the exact
        // VideoId of the link as typed. ObserveShadow is fire-and-forget and never throws.
        Lyravoxen.Services.SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryAoVivoYouTube, YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text), null, AppLog.Info); // V438-P7 sombra
        await LoadVideoAsync(YoutubeUrlBox.Text, true, autoplay: IsYouTubeLabAutoplayRequested(YoutubeUrlBox.Text));
    }

    private async Task<bool> LoadVideoAsync(string url, bool addToHistory, bool autoplay = false)
    {
        var incomingVideoId = YouTubeLink.TryGetVideoId(url);
        var shouldAutoRunGemini = !string.IsNullOrWhiteSpace(incomingVideoId) &&
            !string.Equals(incomingVideoId, _currentVideo?.VideoId, StringComparison.Ordinal);
        var keepEditorDraftForSameSong =
            !string.IsNullOrWhiteSpace(incomingVideoId) &&
            string.Equals(incomingVideoId, _currentVideo?.VideoId, StringComparison.Ordinal);

        if (_isLoadingVideo) return false;
        var videoId = YouTubeLink.TryGetVideoId(url);
        if (videoId is null)
        {
            System.Windows.MessageBox.Show("Cole um link válido de vídeo do YouTube.", "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        if (!string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
        {
            if (_geminiCurrentWork is not null && _currentVideo is { } previous)
                _aiPreparation.PublishStatus(previous.VideoId, _aiPreparationMode, AiPreparationStage.Cancelled,
                    "Música substituída.", AiPreparationPriority.CurrentPlayback, alignment: true);
            _geminiCurrentWork?.Cancel();
            _geminiCurrentWork?.Dispose();
            _geminiCurrentWork = null;
            _geminiPreparationState = "Procurando";
        }
        _geminiPreparationVideoId = videoId;
        if (!string.Equals(_catalogPlaybackVideoId, videoId, StringComparison.Ordinal))
            _catalogPlaybackVideoId = "";
        if (!string.Equals(_savedLyricsOptOutVideoId, videoId, StringComparison.Ordinal) &&
            !string.Equals(_savedLyricsRestoredVideoId, videoId, StringComparison.Ordinal))
        {
            _savedLyricsOptOutVideoId = "";
            _savedLyricsRestoredVideoId = "";
            _savedLyricsBeforeOverride.Clear();
        }
        SavedLyricsEnabledBox.Visibility = Visibility.Collapsed;
        SavedLyricsReviewModeBox.Visibility = Visibility.Collapsed;
        if (!string.Equals(_savedLyricsReviewVideoId, videoId, StringComparison.Ordinal))
            _savedLyricsReviewVideoId = "";
        var ignoreSavedLyricsForVideo = RecordingLyricsHoldStore.Shared.IsHeld(videoId) ||
            string.Equals(_savedLyricsOptOutVideoId, videoId, StringComparison.Ordinal);
        if (_pendingOfflineFallbackVideo is { } pendingFallback)
        {
            var pendingFallbackId = YouTubeLink.TryGetVideoId(pendingFallback.Url) ?? pendingFallback.VideoId;
            if (!string.Equals(pendingFallbackId, videoId, StringComparison.Ordinal))
                _pendingOfflineFallbackVideo = null;
        }
        if (_pendingQueueVideoId is not null && !string.Equals(_pendingQueueVideoId, videoId, StringComparison.Ordinal))
            ClearPendingOnlineNext();
        var isPreparedNext = string.Equals(_pendingQueueVideoId, videoId, StringComparison.Ordinal) ||
            (_nextHint is { } nextHint && string.Equals(nextHint.VideoId, videoId, StringComparison.Ordinal)) ||
            string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), videoId, StringComparison.Ordinal) ||
            string.Equals(_nextOfflineVideo?.VideoId, videoId, StringComparison.Ordinal);
        _isLoadingVideo = true;
        var loadStage = "procurando sincronização salva";
        LoadYoutubeButton.IsEnabled = false;
        PlayNextButton.IsEnabled = false;
        try
        {
            loadStage = "procurando sincronização salva";
            LyricsPreview? preparedLyricsPreview = null;
            var exactLibrarySyncExists = !ignoreSavedLyricsForVideo && _library.SelectMany(folder => folder.Videos)
                .Any(item => item.VideoId == videoId && item.Cues.Count > 0 &&
                    (!item.IsOffline || !item.OfflineExpiresAt.HasValue || item.OfflineExpiresAt.Value > DateTime.Now));
            var exactArchiveSyncExists = !ignoreSavedLyricsForVideo && _permanentLyrics?.Find(videoId, url) is { Cues.Count: > 0 };
            if (!ignoreSavedLyricsForVideo && !exactLibrarySyncExists && !exactArchiveSyncExists)
            {
                // Todas as entradas usam o mesmo resolvedor: Pedidos, Próxima música e Carregar YouTube.
                // A prévia preparada é reaproveitada; se não existir, consulta biblioteca e catálogo.
                preparedLyricsPreview = isPreparedNext
                    ? await GetPreparedLyricsPreviewForPlaybackAsync(videoId)
                    : await PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback);

                // Uma sincronização do catálogo só pode alimentar o Ao Vivo quando o próprio
                // resolvedor encontrou cues associados exatamente a este VideoId.
                // A busca por título/intérprete serve para sugerir uma ficha, nunca para transferir cues.
                if (preparedLyricsPreview is not { Availability: LyricsAvailability.Library, CueCount: > 0 } &&
                    preparedLyricsPreview is not { Availability: LyricsAvailability.Synced, ArtistMatches: true, Cues.Count: >= 2 })
                {
                    var metadata = await LyricsPreviewService.ResolveVideoMetadataAsync(videoId, KnownArtists());
                    if (metadata is { Confident: true })
                    {
                        var savedVideos = _library.SelectMany(folder => folder.Videos).Where(item => !item.IsOffline).ToList();
                        var libraryEquivalent = LyricsPreviewService.FindEquivalentSavedVideo(
                            metadata.VideoTitle, metadata.VideoChannel, savedVideos);
                        var archiveEquivalent = _permanentLyrics?.FindEquivalentSavedVideo(
                            metadata.VideoTitle, metadata.VideoChannel);
                        var equivalents = new[] { libraryEquivalent, archiveEquivalent }
                            .Where(item => item is { Cues.Count: > 0 })
                            .Cast<LibraryVideo>()
                            .GroupBy(item => item.VideoId, StringComparer.Ordinal)
                            .Select(group => group.First())
                            .Where(item => !string.Equals(item.VideoId, videoId, StringComparison.Ordinal))
                            .ToList();

                        if (equivalents.Count == 1)
                        {
                            // Guarda a origem só como contexto para a etapa de revisão. Não transforma
                            // a ficha em preview Library, pois isso habilitaria o uso dos cues no Ao Vivo.
                            AppLog.Info("Candidata de sincronização de gravação diferente encontrada: destino " +
                                videoId + "; origem " + equivalents[0].VideoId + "; exige NeedsReview.");
                        }
                    }
                }
            }

            loadStage = "preparando a transição de mídia";
            ClearPendingPreparedLocalNext();
            _pendingLocalSeek = false;
            ++_linkCheckToken;
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            if (_liveRecognition is not null)
                await StopAutoRecognitionAsync(savePartial: false);
            if (!keepEditorDraftForSameSong)
                StoreLyricsEditorSessionBeforeMediaTransition();
            if (!keepEditorDraftForSameSong)
                ClearHolyricsWordSlides();
            CancelPendingOnlineResume();
            ResetMediaFailoverState();
            diagnosticTap?.Stop();
            CancelWarm394();
            _playerSessionId = Guid.NewGuid().ToString("N");
            _playbackEnded = false;
            _autoSyncPending = false;
            _manualDraftActive = false;
            _manualDraftLines.Clear();
            _manualDraftIndex = 0;
            if (!keepEditorDraftForSameSong)
            {
                var wasLoadingDraft = _lyricsEditorLoadingDraft;
                _lyricsEditorLoadingDraft = true;
                try
                {
                    ManualLyricsBox.Clear();
                    MusicTrackBox.Clear();
                    MusicArtistBox.Clear();
                }
                finally { _lyricsEditorLoadingDraft = wasLoadingDraft; }
            }
            StatusText.Text = "Preparando vídeo e procurando letra já cadastrada...";
            PublishProjectionOnly("");
            _audioTimer.Stop(); _isLocalAudioPlaying = false; LocalAudioPlayer.Stop(); LocalAudioPlayer.Visibility = Visibility.Collapsed; YoutubePlayer.Visibility = Visibility.Visible;
            _playerReady = false; _lastPlayerState = -1; _playerDurationSeconds = 0; _lastKnownPlaybackSeconds = 0; _lastAutomaticCue = -1;
            _manualCueIndex = -1;
            // A reprodução sempre recomeça pelo cadastro salvo da faixa; o rascunho segue isolado no editor.
            _manualProjectionMode = false;
            _manualDraftProjectionActive = false;
            SyncLyricsProjectionModeControl();

            // Pré-carrega as frases salvas para este vídeo antes de inicializar o player.
            loadStage = "montando a ficha da música e recuperando os tempos";
            var preparedVideo = _library.SelectMany(folder => folder.Videos)
                .FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
            var offlineBackupVideo = _library.SelectMany(folder => folder.Videos)
                .FirstOrDefault(item => item.IsOffline && item.VideoId == videoId &&
                    !string.IsNullOrWhiteSpace(item.LocalPath) && File.Exists(item.LocalPath) &&
                    (!item.OfflineExpiresAt.HasValue || item.OfflineExpiresAt.Value > DateTime.Now));
            var archivedLyrics = _permanentLyrics?.Find(videoId, url);
            _currentVideo = preparedVideo ?? archivedLyrics ?? (offlineBackupVideo is not null
                ? new LibraryVideo
                {
                    VideoId = offlineBackupVideo.VideoId, Title = offlineBackupVideo.Title,
                    TrackName = offlineBackupVideo.TrackName, Artist = offlineBackupVideo.Artist,
                    Composer = offlineBackupVideo.Composer, Url = url, IsOffline = false,
                    FullLyrics = offlineBackupVideo.FullLyrics,
                    Cues = offlineBackupVideo.Cues.Select(CloneLyricCue).ToList(),
                    Sections = CloneLyricsSections(offlineBackupVideo.Sections),
                    ExecutionOrder = CloneLyricsExecutionOrder(offlineBackupVideo.ExecutionOrder),
                    TimelineAdjustments = CloneLyricsTimelineAdjustments(offlineBackupVideo.TimelineAdjustments)
                }
                : new LibraryVideo
            {
                VideoId = videoId,
                Url = url,
                Title = _history.FirstOrDefault(v => v.VideoId == videoId)?.Title ?? "Vídeo do YouTube",
                TrackName = _history.FirstOrDefault(v => v.VideoId == videoId)?.TrackName ?? "",
                Composer = _history.FirstOrDefault(v => v.VideoId == videoId)?.Composer ?? "",
                Artist = _history.FirstOrDefault(v => v.VideoId == videoId)?.Artist ?? ""
            });
            var requiresSyncReview = !ignoreSavedLyricsForVideo &&
                LyricsPreviewService.RequiresSyncReviewForVideo(preparedLyricsPreview, videoId);
            var equivalentSource = requiresSyncReview && !string.IsNullOrWhiteSpace(preparedLyricsPreview?.SourceVideoId)
                ? _library.SelectMany(folder => folder.Videos).FirstOrDefault(item =>
                    !item.IsOffline && item.VideoId == preparedLyricsPreview!.SourceVideoId && item.Cues.Count > 0)
                    ?? _permanentLyrics?.Find(preparedLyricsPreview!.SourceVideoId, "")
                : null;
            var appliedEquivalentSavedLyrics = false;
            if (requiresSyncReview && _currentVideo.Cues.Count == 0)
            {
                var sourceLabel = equivalentSource is null ? "" :
                    string.Join(" — ", new[] { equivalentSource.TrackName, equivalentSource.Artist }
                        .Where(value => !string.IsNullOrWhiteSpace(value)));
                _currentVideo.SyncReviewMessage =
                    LyricsPreviewService.BuildSyncReviewMessage(preparedLyricsPreview!, videoId) +
                    (sourceLabel.Length > 0 ? " Ficha de origem: " + sourceLabel + "." : "");
                AppLog.Info(_currentVideo.SyncReviewMessage);
            }
            if (keepEditorDraftForSameSong && _currentVideo is not null) _lyricsTimelineDraftOwner = _currentVideo;
            // Se já existia uma ficha online incompleta, aproveita os dados da cópia salva.
            if (offlineBackupVideo is not null)
            {
                if (string.IsNullOrWhiteSpace(_currentVideo.FullLyrics)) _currentVideo.FullLyrics = offlineBackupVideo.FullLyrics;
                if (_currentVideo.Cues.Count == 0)
                    _currentVideo.Cues = offlineBackupVideo.Cues.Select(CloneLyricCue).ToList();
                if (_currentVideo.Sections.Count == 0)
                    _currentVideo.Sections = CloneLyricsSections(offlineBackupVideo.Sections);
                if (_currentVideo.ExecutionOrder.Count == 0)
                    _currentVideo.ExecutionOrder = CloneLyricsExecutionOrder(offlineBackupVideo.ExecutionOrder);
                if (_currentVideo.TimelineAdjustments.Count == 0)
                    _currentVideo.TimelineAdjustments = CloneLyricsTimelineAdjustments(offlineBackupVideo.TimelineAdjustments);
                if (string.IsNullOrWhiteSpace(_currentVideo.TrackName)) _currentVideo.TrackName = offlineBackupVideo.TrackName;
                if (string.IsNullOrWhiteSpace(_currentVideo.Artist)) _currentVideo.Artist = offlineBackupVideo.Artist;
            }
            // A ficha permanente prevalece sobre uma ficha sem letra; não perde letra/cues já arquivados.
            if (preparedVideo is not null && archivedLyrics is not null)
            {
                if (string.IsNullOrWhiteSpace(_currentVideo.FullLyrics)) _currentVideo.FullLyrics = archivedLyrics.FullLyrics;
                if (_currentVideo.Cues.Count == 0) _currentVideo.Cues = archivedLyrics.Cues;
                if (_currentVideo.Sections.Count == 0) _currentVideo.Sections = CloneLyricsSections(archivedLyrics.Sections);
                if (_currentVideo.ExecutionOrder.Count == 0) _currentVideo.ExecutionOrder = CloneLyricsExecutionOrder(archivedLyrics.ExecutionOrder);
                if (_currentVideo.TimelineAdjustments.Count == 0) _currentVideo.TimelineAdjustments = CloneLyricsTimelineAdjustments(archivedLyrics.TimelineAdjustments);
                if (string.IsNullOrWhiteSpace(_currentVideo.TrackName)) _currentVideo.TrackName = archivedLyrics.TrackName;
                if (string.IsNullOrWhiteSpace(_currentVideo.Artist)) _currentVideo.Artist = archivedLyrics.Artist;
            }
            _currentVideo.Url = url;
            var historyMetadata = _history.FirstOrDefault(v => v.VideoId == videoId);
            if (string.IsNullOrWhiteSpace(_currentVideo.TrackName)) _currentVideo.TrackName = historyMetadata?.TrackName ?? "";
            if (string.IsNullOrWhiteSpace(_currentVideo.Composer)) _currentVideo.Composer = historyMetadata?.Composer ?? "";
            if (string.IsNullOrWhiteSpace(_currentVideo.Artist)) _currentVideo.Artist = historyMetadata?.Artist ?? "";
            if (!keepEditorDraftForSameSong)
            {
                var wasLoadingDraft = _lyricsEditorLoadingDraft;
                _lyricsEditorLoadingDraft = true;
                try
                {
                    MusicTrackBox.Text = _currentVideo.TrackName;
                    MusicComposerBox.Text = _currentVideo.Composer;
                    MusicArtistBox.Text = _currentVideo.Artist;
                    ManualLyricsBox.Text = _currentVideo.FullLyrics ?? "";
                }
                finally { _lyricsEditorLoadingDraft = wasLoadingDraft; }
            }
            ManualSyncProgressText.Text = string.IsNullOrWhiteSpace(_currentVideo.FullLyrics)
                ? "Esta música ainda não tem letra completa salva."
                : "Letra completa carregada da biblioteca. Edite se necessário e salve para atualizar.";
            // Persist the original rejected association only once; do not
            // erase the saved record or block the audio. A previously reviewed
            // replacement must not be invalidated by an older conflicting copy.
            if (RecordingLyricsHoldStore.MatchesKnownRejectedComposition(_currentVideo, videoId) &&
                !RecordingLyricsHoldStore.Shared.WasHeld(videoId))
            {
                try { RecordingLyricsHoldStore.Shared.SetHeld(videoId, true, _currentVideo); }
                catch (Exception ex) { AppLog.Error("Não foi possível preservar a ocorrência conhecida; projeção incorreta permanece bloqueada nesta ficha.", ex); }
            }
            _cues.Clear();
            if (!ignoreSavedLyricsForVideo && !CurrentRecordingLyricsHeld)
                _cues.AddRange(CueTimeline.Normalize(_currentVideo.Cues));
            if (CurrentRecordingLyricsHeld)
                _currentVideo.SyncReviewMessage = RecordingLyricsHoldStore.ReviewMessage;
            else if (_cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)))
                _currentVideo.SyncReviewMessage = "Cadastro contém tempos provisórios. Somente frases elegíveis serão projetadas automaticamente.";
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            ResetLiveAutoProjectionForVideoP35(_currentVideo);
            // O painel de edição é secundário: se sua montagem falhar, a reprodução e os cues
            // já carregados continuam funcionando normalmente.
            loadStage = "atualizando o painel de edição";
            try
            {
                UpdateSavedLyricsToggleForCurrentVideo();
                if (!keepEditorDraftForSameSong)
                {
                    if (!RestoreLyricsEditorSessionForCurrentVideo())
                        ReloadLyricsCardsFromCurrentVideo();
                    UpdateLyricsRightsStatus();
                }
                UpdateLyricsEditorAvailability();
            }
            catch (Exception editorException)
            {
                AppLog.Error("Falha ao atualizar o painel de edição durante o carregamento. A reprodução seguirá com os cues já carregados.", editorException);
                try { LyricsEditorStatus.Text = "A sincronização foi carregada para o Ao Vivo. O painel de edição precisa ser atualizado separadamente."; } catch { }
            }
            if (EffectiveLyricsHoldBlocksProjectionP35) PublishProjectionOnly("");
            if (_cues.Count==0 && !_manualDraftProjectionActive && !_manualProjectionMode) {
                ProjectionPreviewText.Text=CurrentRecordingLyricsHeld && !AutoProjectionBypassesStaleHoldP35 ? "Letra em revisão. Projeção suspensa." :
                    string.IsNullOrWhiteSpace(_currentVideo.FullLyrics) ? "Aguardando letra confirmada." :
                    "Letra sem marcações. Aguardando sincronização.";
                NextProjectionPreviewText.Text="Próxima: —";
            }
            var appliedCatalogSynchronizedLyrics = false;
            // LRCLIB fornece letra/timeline por título e artista, não prova a identidade da
            // gravação do vídeo. Até existir validação acústica vinculada ao VideoId, não
            // transferir cues do catálogo diretamente para a projeção ao vivo.
            if (!CurrentRecordingLyricsHeld && _cues.Count == 0 &&
                preparedLyricsPreview is { Availability: LyricsAvailability.Synced } &&
                LyricsPreviewService.HasExactSourceIdentityForVideo(preparedLyricsPreview, videoId))
                appliedCatalogSynchronizedLyrics = TryApplyCatalogSynchronizedLyrics(videoId, preparedLyricsPreview);
            else if (_cues.Count == 0 &&
                preparedLyricsPreview is { Availability: LyricsAvailability.Synced })
                AppLog.Info("Letra sincronizada do catálogo mantida como candidata: identidade exata da gravação ainda não comprovada; projeção automática bloqueada.");

            _lastAutomaticCue = -1;
            StatusText.Text = _cues.Count > 0
                ? appliedCatalogSynchronizedLyrics
                    ? $"Sincronização do catálogo carregada automaticamente ({_cues.Count} frases). A letra acompanhará o vídeo; marque Conferir / editar se precisar corrigir."
                    : appliedEquivalentSavedLyrics
                        ? $"Sincronização salva equivalente reconhecida ({_cues.Count} frases). A ficha original foi preservada; inicializando o vídeo..."
                        : $"Letra preparada: {_cues.Count} frases carregadas. Inicializando o vídeo..."
                : "Vídeo identificado. Nenhuma sincronização salva ou versão sincronizada confiável foi confirmada; o vídeo será reproduzido sem associar uma letra incerta.";

            ObserveYouTubeLab(autoplay ? "autoplay_requested" : "manual_load", 0, -1);
            ObserveYouTubeLab("before_webview", 0, -1);
            loadStage = "inicializando o player do YouTube";
            await YoutubePlayer.EnsureCoreWebView2Async();
            Directory.CreateDirectory(_playerFolder);
            if (!_virtualHostMapped)
            {
                YoutubePlayer.CoreWebView2.SetVirtualHostNameToFolderMapping("lyravoxen.local", _playerFolder, CoreWebView2HostResourceAccessKind.Allow);
                _virtualHostMapped = true;
            }
            var loadingPlayerSession = _playerSessionId;
            YoutubePlayer.CoreWebView2.IsMuted=false;
            var html = YouTubePlayerPage.Build(videoId, loadingPlayerSession, autoplay: autoplay, startVolume: _lastYoutubeVolume, startMuted: _lastYoutubeMuted);
            await File.WriteAllTextAsync(Path.Combine(_playerFolder, "index.html"), html);
            YoutubePlayer.CoreWebView2.Navigate("https://lyravoxen.local/index.html");
            ObserveYouTubeLab("navigate_requested", 0, -1);
            YoutubeUrlBox.Text = url;
            loadStage = "atualizando o histórico da música";
            try { await AddVideoToHistoryAsync(videoId, url, addToHistory); }
            catch (Exception historyException)
            {
                AppLog.Error("Não foi possível atualizar o histórico após enviar o vídeo ao player. A reprodução continuará.", historyException);
            }
            // Player error/fallback can arrive while metadata history is awaited.
            // Do not overwrite its result or launch an obsolete online AI request.
            if (!string.Equals(_playerSessionId, loadingPlayerSession, StringComparison.Ordinal)) return true;
            // O título salvo no histórico pode conter também o nome do canal.
            // A busca usa o título puro do vídeo; o intérprete é informado separadamente.
            StatusText.Text = _cues.Count > 0
                ? appliedCatalogSynchronizedLyrics
                    ? $"Player preparado com {_cues.Count} frases sincronizadas reconhecidas no catálogo. A projeção acompanhará a música automaticamente."
                    : appliedEquivalentSavedLyrics
                        ? $"Player preparado com {_cues.Count} frases de uma ficha sincronizada equivalente. A letra acompanhará a reprodução; o cadastro original foi preservado."
                        : $"Player preparado com {_cues.Count} frases salvas. A letra acompanhará a reprodução automaticamente."
                : "Player preparado sem sincronização automática confiável. A música tocará normalmente, sem associar tempos de outra letra.";
            if (!string.IsNullOrWhiteSpace(_currentVideo.SyncReviewMessage))
            {
                var reviewMessage = _currentVideo.SyncReviewMessage;
                StatusText.Text = reviewMessage;
                LinkLyricsStatusText.Text = reviewMessage;
                UrlLyricsHintText.Text = reviewMessage;
                ManualSyncProgressText.Text = reviewMessage;
                PublishAiPreparationMessage(reviewMessage);
            }

            // Start Gemini automatically after a new Live video has finished loading.
            // Keep the existing fail-closed validation and approved cue preservation.
            if (shouldAutoRunGemini && _geminiAutoSyncEnabled && WorkspaceTabs.SelectedIndex == 0 &&
                _aiPreparationMode != AiPreparationMode.Offline && !_geminiAutomaticUnavailable &&
                !string.IsNullOrWhiteSpace(LoadGeminiApiKey()))
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (_geminiAutoSyncEnabled && WorkspaceTabs.SelectedIndex == 0 &&
                        _aiPreparationMode != AiPreparationMode.Offline && !_geminiAutomaticUnavailable &&
                        string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
                        GeminiLiveSync_Click(this, new RoutedEventArgs());
                }));
            }
            return true;
        }
        catch (Exception ex)
        {
            _playerReady = false;
            ObserveYouTubeLab("load_failed", 0, -1);
            AppLog.Error("Erro ao carregar o player na etapa '" + loadStage + "'.", ex);
            StatusText.Text = "Erro ao carregar o player (" + loadStage + "): " + ex.Message;
            return false;
        }
        finally
        {
            _isLoadingVideo = false;
            ObserveYouTubeLab("load_finished", 0, -1);
            UpdatePreparationIndicator();
            LoadYoutubeButton.IsEnabled = true;
            PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
        }
    }

    private static LibraryVideo CreateEquivalentSavedPlaybackSnapshot(
        LibraryVideo target, LibraryVideo savedSource, string videoId, string url, string? videoTitle)
    {
        return new LibraryVideo
        {
            VideoId = videoId,
            Url = url,
            Title = string.IsNullOrWhiteSpace(videoTitle) ? target.Title : videoTitle,
            // A ficha salva é a fonte confiável dos metadados; o título do vídeo pedido não a substitui.
            TrackName = string.IsNullOrWhiteSpace(savedSource.TrackName) ? target.TrackName : savedSource.TrackName,
            Artist = string.IsNullOrWhiteSpace(savedSource.Artist) ? target.Artist : savedSource.Artist,
            Composer = string.IsNullOrWhiteSpace(savedSource.Composer) ? target.Composer : savedSource.Composer,
            CopyrightNotice = savedSource.CopyrightNotice,
            CcliSongNumber = savedSource.CcliSongNumber,
            IsOffline = false,
            FullLyrics = savedSource.FullLyrics,
            Cues = savedSource.Cues.Select(cue => new LyricCue
            {
                Seconds = cue.Seconds,
                Text = cue.Text,
                SectionId = cue.SectionId,
                OccurrenceIndex = cue.OccurrenceIndex,
                SourceLineIndex = cue.SourceLineIndex,
                Confidence = cue.Confidence,
                NeedsReview = cue.NeedsReview,
                IsManual = cue.IsManual
            }).ToList(),
            Sections = CloneLyricsSections(savedSource.Sections),
            ExecutionOrder = CloneLyricsExecutionOrder(savedSource.ExecutionOrder),
            TimelineAdjustments = CloneLyricsTimelineAdjustments(savedSource.TimelineAdjustments),
            SavedAt = savedSource.SavedAt,
            LyricsModifiedAtUtc = savedSource.LyricsModifiedAtUtc,
            LyricsModifiedByDevice = savedSource.LyricsModifiedByDevice
        };
    }

    private static string NormalizeMusicText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var chars = decomposed.Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray();
        return Regex.Replace(new string(chars).ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
    }

    private static bool ContainsMusicPhrase(string normalizedText, string normalizedPhrase)
    {
        if (string.IsNullOrWhiteSpace(normalizedText) || string.IsNullOrWhiteSpace(normalizedPhrase)) return false;
        return (" " + normalizedText + " ").Contains(" " + normalizedPhrase + " ", StringComparison.Ordinal);
    }

    private void OpenManualLyricsEditor(string? lyricsToEdit = null)
    {
        if (lyricsToEdit is not null)
            ManualLyricsBox.Text = lyricsToEdit;
        WorkspaceTabs.SelectedItem = ManualSyncTab;
        ManualLyricsBox.Focus();
        StatusText.Text = "Cadastro de letra aberto. Cole a letra completa, salve e inicie o reconhecimento automático com a música tocando.";
    }

    private async void SearchLyrics_Click(object sender, RoutedEventArgs e)
    {
        var track = MusicTrackBox.Text.Trim();
        var artist = MusicArtistBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(track))
        {
            System.Windows.MessageBox.Show("Informe o título da música. O intérprete pode ficar em branco; nesse caso a busca será feita pelo título e você confirmará a versão encontrada.", "Buscar letra", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        await TryLoadAutomaticLyricsAsync(track, artist);
    }

private async void GeminiSettings_Click(object sender, RoutedEventArgs e)
    {
        var currentKey = LoadGeminiApiKey();
        var dialog = new Window
        {
            Title = "Configurar Gemini — IA de letras",
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 520,
            Height = 510,
            MinWidth = 460,
            ResizeMode = ResizeMode.NoResize,
            Background = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#081C34"))
        };
        var panel = new StackPanel { Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock
        {
            Text = "CHAVE DA API GEMINI",
            Foreground = System.Windows.Media.Brushes.White,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 8)
        });
        var input = new PasswordBox { Height = 34, Padding = new Thickness(8, 5, 8, 5), Password = currentKey };
        panel.Children.Add(input);
        panel.Children.Add(new TextBlock
        {
            Text = "A chave é criptografada pelo Windows (DPAPI) e salva somente neste computador. Ela nunca é enviada ao GitHub nem aparece nos logs.",
            Foreground = System.Windows.Media.Brushes.LightGray,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 10)
        });
        var status = new TextBlock { Foreground = System.Windows.Media.Brushes.LightGoldenrodYellow, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        panel.Children.Add(status);
        var autoSync = new System.Windows.Controls.CheckBox
        {
            Content = new System.Windows.Controls.TextBlock
            {
                Text = "Sincronizar automaticamente (Ao Vivo, Próxima Música e Pedidos)",
                TextWrapping = TextWrapping.Wrap
            },
            IsChecked = _geminiAutoSyncEnabled,
            Foreground = System.Windows.Media.Brushes.White,
            Margin = new Thickness(0, 4, 0, 8),
            ToolTip = "Desative para impedir chamadas automáticas ao Gemini. O botão IA · Sincronizar playback continua disponível para execução manual."
        };
        autoSync.Checked += (_, _) =>
        {
            _geminiAutoSyncEnabled = true;
            SaveGeminiAutoSyncPreference(true);
            status.Text = "Sincronização automática Gemini ativada.";
        };
        autoSync.Unchecked += (_, _) =>
        {
            _geminiAutoSyncEnabled = false;
            _aiPreparation.PlaybackAlignment.CancelBackground();
            if (_geminiCurrentWorkAutomatic) _geminiCurrentWork?.Cancel();
            SaveGeminiAutoSyncPreference(false);
            status.Text = "Sincronização automática Gemini desativada. A execução manual continua disponível.";
        };
        panel.Children.Add(autoSync);
        panel.Children.Add(new TextBlock
        {
            Text = "CHAVE SEPARADA — YOUTUBE DATA API v3",
            Foreground = System.Windows.Media.Brushes.White,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 12, 0, 8)
        });
        var youtubeInput = new PasswordBox
        {
            Height = 34,
            Padding = new Thickness(8, 5, 8, 5),
            Password = LoadYouTubeDataApiKey()
        };
        panel.Children.Add(youtubeInput);
        panel.Children.Add(new TextBlock
        {
            Text = "Usada somente para localizar uma versão cantada. Ative YouTube Data API v3 no Google Cloud. A chave fica protegida por DPAPI neste computador. Limite local: 20 buscas por dia UTC; o contador persiste mesmo após fechar o app.",
            Foreground = System.Windows.Media.Brushes.LightGray,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 8)
        });
        var youtubeButtons = new WrapPanel { HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var createYoutubeKey = new System.Windows.Controls.Button { Content = "ⓘ Criar chave YouTube", MinWidth = 160, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var enableYoutubeApi = new System.Windows.Controls.Button { Content = "Ativar YouTube API", MinWidth = 145, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var saveYoutube = new System.Windows.Controls.Button { Content = "Salvar chave YouTube", MinWidth = 150, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var testYoutube = new System.Windows.Controls.Button { Content = "Testar YouTube", MinWidth = 125, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var clearYoutube = new System.Windows.Controls.Button { Content = "Limpar chave YouTube", MinWidth = 150, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        createYoutubeKey.Click += (_, _) =>
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "https://console.cloud.google.com/apis/credentials") { UseShellExecute = true });
                status.Text = "Google Cloud aberto. Entre com sua conta Google, selecione o projeto e crie uma chave de API.";
            }
            catch (Exception ex) { status.Text = "Não foi possível abrir o Google Cloud: " + ex.Message; }
        };
        enableYoutubeApi.Click += (_, _) =>
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "https://console.cloud.google.com/apis/library/youtube.googleapis.com") { UseShellExecute = true });
                status.Text = "Ative YouTube Data API v3 no projeto usado para gerar a chave.";
            }
            catch (Exception ex) { status.Text = "Não foi possível abrir a página da API: " + ex.Message; }
        };
        saveYoutube.Click += (_, _) =>
        {
            try
            {
                SaveYouTubeDataApiKey(youtubeInput.Password);
                status.Text = string.IsNullOrWhiteSpace(youtubeInput.Password)
                    ? "Chave YouTube removida deste computador."
                    : "Chave YouTube salva e protegida por DPAPI neste computador.";
            }
            catch (Exception ex) { status.Text = "Não foi possível salvar a chave YouTube: " + ex.Message; }
        };
        testYoutube.Click += async (_, _) =>
        {
            var candidate = youtubeInput.Password.Trim();
            if (candidate.Length == 0) { status.Text = "Informe uma chave YouTube primeiro."; return; }
            testYoutube.IsEnabled = saveYoutube.IsEnabled = clearYoutube.IsEnabled = false;
            status.Text = "Testando a chave YouTube Data API v3…";
            try
            {
                var service = new YouTubeDataApiSearchService(Path.Combine(
                    Lyravoxen.AppDataPath.LocalApplicationData,
                    "Lyravoxen", "youtube-search-quota.json"));
                status.Text = await service.TestConnectionAsync(candidate, CancellationToken.None);
            }
            catch (Exception ex) { status.Text = "Falha no teste YouTube: " + ex.Message; }
            finally { testYoutube.IsEnabled = saveYoutube.IsEnabled = clearYoutube.IsEnabled = true; }
        };
        clearYoutube.Click += (_, _) =>
        {
            youtubeInput.Clear();
            try { SaveYouTubeDataApiKey(""); status.Text = "Chave YouTube removida deste computador."; }
            catch (Exception ex) { status.Text = "Não foi possível remover a chave YouTube: " + ex.Message; }
        };
        youtubeButtons.Children.Add(createYoutubeKey);
        youtubeButtons.Children.Add(enableYoutubeApi);
        youtubeButtons.Children.Add(saveYoutube);
        youtubeButtons.Children.Add(testYoutube);
        youtubeButtons.Children.Add(clearYoutube);
        panel.Children.Add(youtubeButtons);

        var buttons = new WrapPanel { HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var save = new System.Windows.Controls.Button { Content = "Salvar neste computador", MinWidth = 155, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var test = new System.Windows.Controls.Button { Content = "Testar Gemini", MinWidth = 110, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var clear = new System.Windows.Controls.Button { Content = "Limpar", MinWidth = 75, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        var close = new System.Windows.Controls.Button { Content = "Fechar", MinWidth = 75, Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6), IsCancel = true };
        save.Click += (_, _) =>
        {
            try
            {
                SaveGeminiApiKey(input.Password);
                status.Text = string.IsNullOrWhiteSpace(input.Password)
                    ? "Chave removida deste computador."
                    : "Chave salva localmente e protegida pelo Windows.";
            }
            catch (Exception ex) { status.Text = "Não foi possível salvar a chave: " + ex.Message; }
        };
        test.Click += async (_, _) =>
        {
            var candidate = input.Password.Trim();
            if (candidate.Length == 0) { status.Text = "Informe uma chave Gemini primeiro."; return; }
            test.IsEnabled = save.IsEnabled = clear.IsEnabled = false;
            status.Text = "Testando a chave e consultando os modelos disponíveis…";
            try
            {
                var result = await TestGeminiConnectionAsync(candidate);
                status.Text = result.Message;
            }
            catch (Exception ex) { status.Text = "Falha no teste Gemini: " + ex.Message; }
            finally { test.IsEnabled = save.IsEnabled = clear.IsEnabled = true; }
        };
        clear.Click += (_, _) =>
        {
            input.Clear();
            try { SaveGeminiApiKey(""); status.Text = "Chave removida deste computador."; }
            catch (Exception ex) { status.Text = "Não foi possível remover a chave: " + ex.Message; }
        };
        buttons.Children.Add(save);
        buttons.Children.Add(test);
        buttons.Children.Add(clear);
        buttons.Children.Add(close);
        panel.Children.Add(buttons);
        dialog.Content = panel;
        dialog.Loaded += (_, _) => input.Focus();
        dialog.ShowDialog();
    }

    private string LoadGeminiApiKey()
    {
        try
        {
            if (!File.Exists(_geminiKeyFile)) return "";
            var encrypted = File.ReadAllBytes(_geminiKeyFile);
            var decrypted = System.Security.Cryptography.ProtectedData.Unprotect(
                encrypted, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
            return System.Text.Encoding.UTF8.GetString(decrypted);
        }
        catch (Exception ex)
        {
            AppLog.Info("[Gemini] A chave local não pôde ser lida: " + ex.GetType().Name);
            return "";
        }
    }

    private void SaveGeminiApiKey(string key)
    {
        var directory = Path.GetDirectoryName(_geminiKeyFile)!;
        Directory.CreateDirectory(directory);
        if (string.IsNullOrWhiteSpace(key))
        {
            if (File.Exists(_geminiKeyFile)) File.Delete(_geminiKeyFile);
            return;
        }
        var encrypted = System.Security.Cryptography.ProtectedData.Protect(
            System.Text.Encoding.UTF8.GetBytes(key.Trim()), null,
            System.Security.Cryptography.DataProtectionScope.CurrentUser);
        var temp = _geminiKeyFile + ".tmp";
        File.WriteAllBytes(temp, encrypted);
        File.Move(temp, _geminiKeyFile, true);
    }

    private string LoadYouTubeDataApiKey()
    {
        try
        {
            if (!File.Exists(_youtubeDataApiKeyFile)) return "";
            var encrypted = File.ReadAllBytes(_youtubeDataApiKeyFile);
            var decrypted = System.Security.Cryptography.ProtectedData.Unprotect(
                encrypted, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
            return System.Text.Encoding.UTF8.GetString(decrypted);
        }
        catch (Exception ex)
        {
            AppLog.Info("[YouTube Data API] A chave local não pôde ser lida: " + ex.GetType().Name);
            return "";
        }
    }

    private void SaveYouTubeDataApiKey(string key)
    {
        var directory = Path.GetDirectoryName(_youtubeDataApiKeyFile)!;
        Directory.CreateDirectory(directory);
        if (string.IsNullOrWhiteSpace(key))
        {
            if (File.Exists(_youtubeDataApiKeyFile)) File.Delete(_youtubeDataApiKeyFile);
            return;
        }
        var encrypted = System.Security.Cryptography.ProtectedData.Protect(
            System.Text.Encoding.UTF8.GetBytes(key.Trim()), null,
            System.Security.Cryptography.DataProtectionScope.CurrentUser);
        var temp = _youtubeDataApiKeyFile + ".tmp";
        File.WriteAllBytes(temp, encrypted);
        File.Move(temp, _youtubeDataApiKeyFile, true);
    }

    private async Task<(bool Success, string Message)> TestGeminiConnectionAsync(string apiKey)
    {
        string model;
        try
        {
            model = await GeminiLyricsService.FindAvailableFlashModelAsync(apiKey, CancellationToken.None);
        }
        catch (Exception ex)
        {
            return (false, "Não foi possível listar modelos Gemini: " + ex.Message);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post,
            "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(model) + ":generateContent");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(new {
            contents = new[] { new { parts = new[] { new { text = "Responda somente: OK" } } } },
            generationConfig = new { maxOutputTokens = 16 }
        }), Encoding.UTF8, "application/json");

        using var response = await GeminiHttp.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            var detail = TryReadGeminiError(body);
            return (false, "O modelo " + model + " foi listado, mas a geração falhou (HTTP " +
                (int)response.StatusCode + "): " + detail);
        }

        try
        {
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            if (!root.TryGetProperty("candidates", out var candidates) ||
                candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0)
            {
                var blockReason = root.TryGetProperty("promptFeedback", out var feedback) &&
                    feedback.TryGetProperty("blockReason", out var reason)
                    ? reason.ToString() : "";
                return (false, "Gemini respondeu sem candidatos de texto." +
                    (string.IsNullOrWhiteSpace(blockReason) ? "" : " Motivo informado: " + blockReason) +
                    " Modelo: " + model + ".");
            }

            var candidate = candidates[0];
            if (!candidate.TryGetProperty("content", out var content) ||
                !content.TryGetProperty("parts", out var parts) ||
                parts.ValueKind != JsonValueKind.Array)
                return (false, "Gemini retornou candidato sem conteúdo textual. Modelo: " + model + ".");

            var answer = parts.EnumerateArray()
                .Where(part => part.TryGetProperty("text", out _))
                .Select(part => part.GetProperty("text").GetString() ?? "")
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
            return (!string.IsNullOrWhiteSpace(answer),
                string.IsNullOrWhiteSpace(answer)
                    ? "Gemini respondeu, mas não retornou texto. Modelo: " + model + "."
                    : "Conexão Gemini confirmada. Modelo disponível: " + model + ".");
        }
        catch (JsonException)
        {
            return (false, "Gemini retornou uma resposta que não é JSON válido. Modelo: " + model + ".");
        }
        catch (InvalidOperationException ex)
        {
            return (false, "Formato inesperado na resposta Gemini: " + ex.Message);
        }
    }

    private static string TryReadGeminiError(string body)
    {
        try
        {
            using var json = JsonDocument.Parse(body);
            if (json.RootElement.TryGetProperty("error", out var error) &&
                error.TryGetProperty("message", out var message))
                return message.GetString() ?? "O Google não forneceu detalhes.";
        }
        catch (JsonException) { }
        return "O Google não forneceu detalhes adicionais.";
    }

    private async Task<LibraryVideo?> FindSungReferenceAsync(
        string track, string artist, string playbackVideoId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(track)) return null;
        var knownVideos = _library.SelectMany(folder => folder.Videos)
            .Concat(_permanentLyrics?.AllVideos ?? Enumerable.Empty<LibraryVideo>())
            .Where(item => !item.IsOffline && !string.IsNullOrWhiteSpace(item.VideoId) &&
                !string.Equals(item.VideoId, playbackVideoId, StringComparison.Ordinal) &&
                string.Equals(YouTubeLink.TryGetVideoId(item.Url), item.VideoId, StringComparison.Ordinal) &&
                YouTubeSungReferencePolicy.IsEligible(item.Title, item.Artist, "", track, artist))
            .GroupBy(item => item.VideoId, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();
        var normalizedTrack = NormalizeMusicText(track);
        var normalizedArtist = NormalizeMusicText(artist);
        var exact = knownVideos.FirstOrDefault(item =>
            NormalizeMusicText(item.TrackName) == normalizedTrack &&
            (normalizedArtist.Length == 0 || NormalizeMusicText(item.Artist) == normalizedArtist));
        if (exact is not null) return exact;

        var youtubeApiKey = LoadYouTubeDataApiKey();
        if (!string.IsNullOrWhiteSpace(youtubeApiKey))
        {
            var quotaFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,
                "Lyravoxen", "youtube-search-quota.json");
            var youtubeSearch = new YouTubeDataApiSearchService(quotaFile);
            IReadOnlyList<YouTubeVideoSearchCandidate> onlineCandidates;
            try
            {
                onlineCandidates = await youtubeSearch.SearchSungReferencesAsync(
                    track, artist, youtubeApiKey, cancellationToken);
            }
            catch (Exception ex) when (YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(
                ex, cancellationToken.IsCancellationRequested))
            {
                if (YouTubeReferenceQuotaPolicy.IsDailySearchLimit(ex))
                    AppLog.Info("Cota diária de descoberta de referência atingida; continuando pelo catálogo de letras.");
                else
                    AppLog.Error("Falha operacional na descoberta de referência; continuando pelo catálogo de letras.", ex);
                onlineCandidates = Array.Empty<YouTubeVideoSearchCandidate>();
            }
            cancellationToken.ThrowIfCancellationRequested();
            var selected = onlineCandidates.FirstOrDefault(item =>
                !string.Equals(item.VideoId, playbackVideoId, StringComparison.Ordinal));
            if (selected is not null)
            {
                return new LibraryVideo
                {
                    VideoId = selected.VideoId,
                    Url = selected.Url,
                    Title = selected.Title,
                    TrackName = track,
                    Artist = artist,
                    Cues = new List<LyricCue>()
                };
            }
        }

        var catalog = await LyricsPreviewService.SearchCandidatesAsync(track, artist);
        cancellationToken.ThrowIfCancellationRequested();
        foreach (var candidate in catalog.Candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate.SourceVideoId) || candidate.SourceVideoId == playbackVideoId ||
                candidate.Cues.Count < 2) continue;
            var saved = _library.SelectMany(folder => folder.Videos)
                .Concat(_permanentLyrics?.AllVideos ?? Enumerable.Empty<LibraryVideo>())
                .FirstOrDefault(item => item.VideoId == candidate.SourceVideoId && !string.IsNullOrWhiteSpace(item.Url));
            if (saved is not null && !saved.IsOffline &&
                string.Equals(YouTubeLink.TryGetVideoId(saved.Url), saved.VideoId, StringComparison.Ordinal) &&
                YouTubeSungReferencePolicy.IsEligible(saved.Title, saved.Artist, "", track, artist) &&
                NormalizeMusicText(saved.TrackName) == normalizedTrack &&
                (normalizedArtist.Length == 0 || NormalizeMusicText(saved.Artist) == normalizedArtist))
                return saved;
        }

        var metadataMatches = knownVideos.Where(item =>
            NormalizeMusicText(item.TrackName) == normalizedTrack &&
            (normalizedArtist.Length == 0 || NormalizeMusicText(item.Artist) == normalizedArtist)).ToList();
        return metadataMatches.Count == 1 ? metadataMatches[0] : null;
    }

    private async void GeminiLiveSync_Click(object sender, RoutedEventArgs e)
    {
        var video = _currentVideo;
        if (video is null || string.IsNullOrWhiteSpace(video.VideoId))
        {
            StatusText.Text = "Carregue primeiro a música no Ao Vivo.";
            return;
        }
        var automatic = ReferenceEquals(sender, this);
        if (automatic) return; // Gemini removido: sincronização automática roda 100% local e grátis.
        if (LiveAutoProjectionBlockedByHoldP35)
        {
            StatusText.Text = RecordingLyricsHoldStore.ReviewMessage;
            return;
        }
        StartFastLookaheadForCurrentVideoP35(forceRestart: true);
        StatusText.Text = "Sincronização local iniciada para a música atual (100% grátis, sem chave).";
        return;
        _geminiCurrentWork?.Cancel();
        _geminiCurrentWork?.Dispose();
        var work = new CancellationTokenSource();
        _geminiCurrentWork = work;
        _geminiCurrentWorkAutomatic = automatic;
        var token = work.Token;
        var videoId = video.VideoId;
        var videoUrl = video.Url;
        bool OwnsCurrentWork() => ReferenceEquals(_geminiCurrentWork, work) &&
            ReferenceEquals(_currentVideo, video) && !token.IsCancellationRequested &&
            string.Equals(video.VideoId, videoId, StringComparison.Ordinal);
        bool IsCurrentWork() => OwnsCurrentWork() && CanRunGeminiPreparation(videoId, automatic);
        var mode = _aiPreparationMode;
        var finished = false;
        void Report(AiPreparationStage stage, string message)
        {
            if (!ReferenceEquals(_geminiCurrentWork, work)) return;
            _aiPreparation.PublishStatus(videoId, mode, stage, message,
                AiPreparationPriority.CurrentPlayback, alignment: true);
            finished = stage is AiPreparationStage.Ready or AiPreparationStage.NeedsReview
                or AiPreparationStage.Failed or AiPreparationStage.Cancelled;
        }

        try
        {
            Report(AiPreparationStage.Identifying, "Identificando composição e letra.");
            var track = video.TrackName;
            var artist = video.Artist;
            var lyrics = !string.IsNullOrWhiteSpace(video.FullLyrics)
                ? video.FullLyrics : string.Join(Environment.NewLine, _cues.Select(item => item.Text));
            if (string.IsNullOrWhiteSpace(track) || string.IsNullOrWhiteSpace(artist))
            {
                var metadata = await LyricsPreviewService.ResolveVideoMetadataAsync(video.VideoId, KnownArtists());
                if (!IsCurrentWork()) return;
                if (metadata is { Confident: true })
                {
                    if (string.IsNullOrWhiteSpace(track)) track = metadata.Track;
                    if (string.IsNullOrWhiteSpace(artist)) artist = metadata.Artist;
                }
            }
            if (string.IsNullOrWhiteSpace(lyrics))
            {
                var preview = await PrepareAiLyricsAsync(video.VideoId, AiPreparationPriority.CurrentPlayback, !automatic, token);
                if (!IsCurrentWork()) return;
                lyrics = preview.PlainText;
                if (string.IsNullOrWhiteSpace(track)) track = preview.FoundTrack.Length > 0 ? preview.FoundTrack : preview.GuessTrack;
                if (string.IsNullOrWhiteSpace(artist)) artist = preview.FoundArtist.Length > 0 ? preview.FoundArtist : preview.GuessArtist;
            }
            if (string.IsNullOrWhiteSpace(lyrics))
            {
                Report(AiPreparationStage.NeedsReview, "Letra não encontrada; nenhum tempo foi alterado.");
                return;
            }
            var lines = GeminiLyricLines(lyrics);
            var independent = video.Cues.Where(cue => !cue.NeedsReview).Select(CloneLyricCue).ToList();
            var preparationKey = GeminiPreparationKey.Create(video.VideoId, track, artist, lines, independent);
            Report(AiPreparationStage.Aligning, "Preparando ou reutilizando alinhamento desta gravação.");
            var candidate = await _aiPreparation.PlaybackAlignment.PrepareAsync(preparationKey,
                (int)AiPreparationPriority.CurrentPlayback, !automatic,
                workToken => BuildGeminiPlaybackCandidateAsync(videoId, videoUrl, track, artist, lines,
                    independent, "", automatic, workToken,
                    message => { if (IsCurrentWork()) Report(AiPreparationStage.Aligning, message); }), token);
            if (!IsCurrentWork()) return;
            if (candidate is null)
            {
                Report(AiPreparationStage.NeedsReview, "Nenhuma referência vocal segura disponível.");
                StatusText.Text = "Revisar: confirme título/intérprete ou cadastre a referência vocal sincronizada.";
                return;
            }
            if (!IsCurrentWork() || video.VideoId != candidate.PlaybackVideoId) return;
            Report(AiPreparationStage.Aligning, "Conferindo evidências independentes do playback.");
            Report(AiPreparationStage.Saving, "Salvando evidências do alinhamento.");
            var historySaved = PersistGeminiCandidate(candidate);
            var hasApprovedTimes = GeminiCandidateProjectionPolicy.HasApprovedCues(video.Cues) ||
                GeminiCandidateProjectionPolicy.HasApprovedCues(_cues);
            if (hasApprovedTimes)
            {
                Report(historySaved ? AiPreparationStage.NeedsReview : AiPreparationStage.Failed,
                    historySaved ? "Tempos aprovados existentes preservados; candidato salvo para comparação." :
                        "Tempos aprovados preservados; não foi possível salvar o candidato.");
                StatusText.Text = "Revisar: os tempos aprovados desta música não foram substituídos.";
                return;
            }
            // Automatic playback must not promote a candidate lacking independent validation.
            // Keep the existing explicit/manual review option.
            var canProjectForReview = !automatic && candidate.State != "Pronta" &&
                GeminiCandidateProjectionPolicy.CanProjectWithReview(candidate.Cues, hasApprovedTimes);
            if (candidate.State != "Pronta" && !canProjectForReview)
            {
                Report(AiPreparationStage.NeedsReview, candidate.ReviewReason + " Nenhum tempo projetado.");
                StatusText.Text = "Revisar: confiança insuficiente para projeção automática. " + candidate.ReviewReason;
                return;
            }
            var cuesToProject = candidate.Cues.Select(CloneLyricCue).ToList();
            if (canProjectForReview)
                foreach (var cue in cuesToProject) cue.NeedsReview = true;
            _cues.Clear();
            _cues.AddRange(cuesToProject);
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            // Persist through the existing library path (which inserts missing tracks and
            // marks cloud revisions); SaveLibrary alone may not contain the playing object.
            Report(AiPreparationStage.Saving, "Salvando tempos na biblioteca.");
            var librarySaved = TryPersistCurrentCues();
            _lastAutomaticCue = -1;
            if (!historySaved || !librarySaved)
            {
                Report(AiPreparationStage.Failed, "Tempos disponíveis nesta sessão, mas a gravação local não foi concluída.");
                StatusText.Text = "Não foi possível salvar todos os resultados. A projeção atual foi preservada; tente salvar novamente.";
                return;
            }
            StatusText.Text = canProjectForReview
                ? "Revisar: tempos candidatos salvos; use a conferência manual. Projeção automática bloqueada até aprovação."
                : "Pronta: tempos confirmados e salvos para este vídeo.";
            Report(canProjectForReview ? AiPreparationStage.NeedsReview : AiPreparationStage.Ready,
                canProjectForReview ? "Candidata disponível para revisão manual; aguarda evidência independente." : "Tempos confirmados e salvos.");
        }
        catch (OperationCanceledException)
        {
            Report(AiPreparationStage.Cancelled, "Operação cancelada ou expirada.");
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha no alinhamento Gemini playback.", ex);
            if (!OwnsCurrentWork()) return;
            Report(AiPreparationStage.Failed, "Alinhamento indisponível; consulte o diagnóstico.");
            StatusText.Text = "Revisar: " + ex.Message;
        }
        finally
        {
            if (ReferenceEquals(_geminiCurrentWork, work))
            {
                if (!finished) Report(AiPreparationStage.Cancelled, "Preparação interrompida.");
                _geminiCurrentWork = null;
                _geminiCurrentWorkAutomatic = false;
                work.Dispose();
                UpdatePreparationIndicator();
            }
        }
    }

    private bool PersistGeminiCandidate(GeminiPlaybackCandidate candidate)
    {
        var path = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,
            "Lyravoxen", "gemini-sync-results.json");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var history = File.Exists(path)
                ? JsonSerializer.Deserialize<Dictionary<string, List<GeminiPlaybackCandidate>>>(File.ReadAllText(path))
                    ?? new Dictionary<string, List<GeminiPlaybackCandidate>>(StringComparer.Ordinal)
                : new Dictionary<string, List<GeminiPlaybackCandidate>>(StringComparer.Ordinal);
            if (!history.TryGetValue(candidate.PlaybackVideoId, out var revisions))
                history[candidate.PlaybackVideoId] = revisions = new List<GeminiPlaybackCandidate>();
            // Live and prefetch may receive the same cached candidate. Do not append it twice.
            if (revisions.Any(item => item is not null &&
                item.CreatedUtc == candidate.CreatedUtc &&
                string.Equals(item.SungVideoId, candidate.SungVideoId, StringComparison.Ordinal) &&
                string.Equals(item.Model, candidate.Model, StringComparison.Ordinal) &&
                string.Equals(item.State, candidate.State, StringComparison.Ordinal)))
                return true;
            revisions.Add(candidate);
            var temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(history), Encoding.UTF8);
            File.Move(temp, path, true);
            return true;
        }
        catch (Exception ex)
        {
            AppLog.Error("Não foi possível preservar o histórico Gemini.", ex);
            return false;
        }
    }

    private async Task OpenLyricsSourceSearchesAsync(string track, string artist)
    {
        var searchTerms = string.IsNullOrWhiteSpace(artist)
            ? "\"" + track.Trim() + "\" letra música hino"
            : "\"" + track.Trim() + "\" \"" + artist.Trim() + "\" letra música hino";
        var selected = LyricsWebSourceBox?.SelectedItem as ComboBoxItem;
        var source = selected?.Tag?.ToString() ?? "all";
        var sourceName = selected?.Content?.ToString() ?? "Busca ampla";
        var domains = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["cifra"] = "cifraclub.com.br",
            ["vagalume"] = "vagalume.com.br",
            ["letras"] = "letras.mus.br",
            ["letrascom"] = "letras.com",
            ["harpa"] = "ogospel.com.br/harpa-crista",
            ["hinoteca"] = "hinoteca.com.br",
            ["songselect"] = "songselect.ccli.com",
            ["hymnary"] = "hymnary.org",
            ["openhymnal"] = "openhymnal.org"
        };

        if (source == "repository")
        {
            await OpenLyricsRepositoryInBrowserAsync();
            return;
        }
        if (source == "openhymnal")
        {
            await OpenLyricsSourceInBrowserAsync("https://openhymnal.org/alllyrics.html", "Open Hymnal",
                "Open Hymnal apresenta hinários cristãos majoritariamente em inglês e identifica cada hino como domínio público ou livremente distribuível. Copie a letra desejada e use Colar e limpar; confirme os direitos e a adaptação ao português.");
            return;
        }
        if (source == "publicdomain")
        {
            await OpenLyricsSourceInBrowserAsync("https://kennethyork.github.io/PubDomainOnly/", "Domínio Público / CC0",
                "Catálogo comunitário com dados JSON. Pesquise a música, baixe lyrics_data.json ou cc0_lyrics_data.json e use Importar; o Lyravoxen tentará localizar o título da música atual, sem escolher um registro aleatório.");
            return;
        }

        var query = domains.TryGetValue(source, out var domain)
            ? "site:" + domain + " " + searchTerms
            : searchTerms + " (site:cifraclub.com.br OR site:vagalume.com.br OR site:letras.mus.br OR site:letras.com OR site:hinoteca.com.br OR site:ogospel.com.br)";

        if (source == "songselect")
            StatusText.Text = "SongSelect exige conta e licença CCLI ativa. A pesquisa será aberta para você entrar e conferir a permissão.";
        else if (source == "hymnary")
            StatusText.Text = "Hymnary reúne hinários e informações de direitos. Confira a situação de cada texto antes de reproduzir.";
        else
            StatusText.Text = "Abrindo uma pesquisa na fonte selecionada: " + sourceName;

        try
        {
            var url = "https://www.google.com/search?q=" + Uri.EscapeDataString(query);
            var tab = BrowserTabs.Items.OfType<TabItem>()
                .FirstOrDefault(item => string.Equals(item.Header?.ToString(), "Pesquisa de Letras", StringComparison.Ordinal));
            Microsoft.Web.WebView2.Wpf.WebView2 view;
            if (tab?.Content is Microsoft.Web.WebView2.Wpf.WebView2 existing)
            {
                view = existing;
                if (view.CoreWebView2 is null) await InitializeBrowserViewAsync(view);
            }
            else
            {
                view = new Microsoft.Web.WebView2.Wpf.WebView2();
                tab = new TabItem { Header = "Pesquisa de Letras", Content = view, Tag = "lyrics-source" };
                BrowserTabs.Items.Add(tab);
                await InitializeBrowserViewAsync(view);
            }

            view.CoreWebView2.Navigate(url);
            WorkspaceTabs.SelectedIndex = 2;
            BrowserTabs.SelectedItem = tab;
            StatusText.Text = "Pesquisa aberta em uma única aba interna. Confira título, autor, intérprete, versão e direitos; depois importe ou cole a letra no Estúdio.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível abrir a pesquisa: " + ex.Message;
            AppLog.Error("Pesquisa web de letras falhou", ex);
        }
    }

    private Task OpenLyricsRepositoryInBrowserAsync() =>
        OpenLyricsSourceInBrowserAsync("https://github.com/damarals/letras/releases/latest", "Repositório Gospel",
            "Repositório gospel em português aberto. Baixe o release OpenLyrics XML ou TXT e importe o arquivo correspondente à música atual.");

    private async Task OpenLyricsSourceInBrowserAsync(string url, string tabTitle, string readyMessage)
    {
        try
        {
            var tab = BrowserTabs.Items.OfType<TabItem>()
                .FirstOrDefault(item => string.Equals(item.Header?.ToString(), tabTitle, StringComparison.Ordinal));
            Microsoft.Web.WebView2.Wpf.WebView2 view;
            if (tab?.Content is Microsoft.Web.WebView2.Wpf.WebView2 existing)
            {
                view = existing;
                if (view.CoreWebView2 is null) await InitializeBrowserViewAsync(view);
            }
            else
            {
                view = new Microsoft.Web.WebView2.Wpf.WebView2();
                tab = new TabItem { Header = tabTitle, Content = view, Tag = "lyrics-source" };
                BrowserTabs.Items.Add(tab);
                await InitializeBrowserViewAsync(view);
            }
            view.CoreWebView2.Navigate(url);
            WorkspaceTabs.SelectedIndex = 2;
            BrowserTabs.SelectedItem = tab;
            StatusText.Text = readyMessage;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível abrir " + tabTitle + ": " + ex.Message;
            AppLog.Error("Abertura do repositório gospel falhou", ex);
        }
    }

    private void SaveFullLyrics_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue primeiro a música na aba Ao vivo para vincular esta letra.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }
        var fullLyrics = ManualLyricsBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(fullLyrics))
        {
            StatusText.Text = "Cole ou digite a letra completa antes de preparar o rascunho.";
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;
        StageLegacyCueChanges("Letra completa preparada no rascunho. Clique em Salvar cadastro para gravar.", replacementLyrics: fullLyrics);
        StatusText.Text = "Letra completa preparada. A biblioteca não foi alterada; use Salvar cadastro no Cadastro de Letras.";
    }

    private async Task BeginAutomaticSyncAfterSaveAsync(bool lyricsChanged)
    {
        if (_liveRecognition is not null)
        {
            // Reconhecimento já ativo com a mesma letra: nada a refazer.
            if (!lyricsChanged) return;
            await StopAutoRecognitionAsync(savePartial: false);
        }

        var isPlaying = _isLocalAudioPlaying || _lastPlayerState == 1;
        if (!isPlaying)
        {
            _autoSyncPending = true;
            ManualSyncProgressText.Text = "Letra salva. A sincronização começa sozinha assim que a música tocar.";
            StatusText.Text = "Letra salva. Dê play na música: a sincronização e a projeção começam automaticamente.";
            return;
        }

        if (!_isLocalAudioPlaying && _lastKnownPlaybackSeconds > 15)
        {
            var restart = System.Windows.MessageBox.Show(
                "A música já está em " + TimeSpan.FromSeconds(_lastKnownPlaybackSeconds).ToString(@"mm\:ss") +
                ".\n\nPara sincronizar a letra inteira, é melhor começar do início.\n\nReiniciar a música agora?",
                "Sincronizar letra", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (restart == MessageBoxResult.Yes)
            {
                try
                {
                    await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
                        "typeof player !== 'undefined' && player && typeof player.seekTo === 'function' ? player.seekTo(0, true) : null");
                    _lastKnownPlaybackSeconds = 0;
                    await Task.Delay(400);
                }
                catch (Exception ex) { StatusText.Text = "Não foi possível reiniciar a música: " + ex.Message; }
            }
        }

        await StartAutoRecognitionAsync();
    }

    private async void ToggleAutoRecognition_Click(object sender, RoutedEventArgs e)
    {
        if (_liveRecognition is not null)
        {
            await StopAutoRecognitionAsync(savePartial: true);
            return;
        }

        _autoSyncPending = false;
        await StartAutoRecognitionAsync();
    }

    private async Task StartAutoRecognitionAsync()
    {
        if (_liveRecognition is not null) return;

        if (_lyricsEditorHasUnsavedChanges)
        {
            _autoSyncPending = false;
            StatusText.Text = _cues.Count > 0
                ? "O Ao Vivo continua usando a sincronização salva. O rascunho não salvo fica suspenso e não será usado pelo reconhecimento."
                : "O rascunho do Cadastro está pendente. Salve o cadastro antes de iniciar o reconhecimento ao vivo; a edição não será aplicada automaticamente.";
            return;
        }

        if (_currentVideo is null || (!_isLocalAudioPlaying && _lastPlayerState != 1))
        {
            StatusText.Text = "Carregue e inicie a música na aba Ao vivo antes de ativar o reconhecimento automático.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }

        if (!LiveAudioTranscriptionService.IsModelInstalled && !_whisperModelConsentGranted)
        {
            var consent = System.Windows.MessageBox.Show(
                this,
                "O modelo Whisper gratuito ainda não está instalado. O Lyravoxen fará um download único para este computador. Depois, o reconhecimento poderá funcionar localmente sem internet. Deseja baixar agora?",
                "Instalar modelo local de IA",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (consent != MessageBoxResult.Yes)
            {
                StatusText.Text = "Download do modelo cancelado pelo operador. A reprodução continua normalmente.";
                return;
            }
            _whisperModelConsentGranted = true;
        }

        if (_lyricsEditorCards.Count == 0)
            BuildLyricsCards_Click(this, new RoutedEventArgs());
        if (_lyricsEditorCards.Count == 0)
        {
            StatusText.Text = "Cole ou pesquise a letra e crie os cartões antes de iniciar o reconhecimento.";
            return;
        }

        _manualDraftCuesPendingSave = false;

        // Reconhecimento segue a sequência de execução (inclui retornos do coro),
        // não apenas o texto-fonte que pode conter o refrão uma única vez.
        _automaticCardSequence = _lyricsEditorCards.ToList();
        _automaticCardLines = _automaticCardSequence
            .SelectMany((card, cardIndex) => card.Text
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select((line, lineIndex) => (Card: card, Line: line.Trim(), CardIndex: cardIndex, LineIndex: lineIndex)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Line))
            .ToList();
        _manualDraftLines = _automaticCardLines.Select(item => item.Line).ToList();
        if (_automaticCardLines.Count == 0 || _manualDraftLines.Count == 0 ||
            _automaticCardLines.Count != _manualDraftLines.Count)
        {
            _automaticLyricsActive = false;
            _manualDraftProjectionActive = false;
            _manualDraftCues.Clear();
            StatusText.Text = "Não há linhas válidas para reconhecimento nesta letra. O rascunho foi preservado; confira o texto antes de iniciar.";
            AppLog.Info("AVISO: reconhecimento não iniciado; sequência de cartões sem linhas projetáveis.");
            return;
        }
        _manualDraftCues.Clear();
        ResetAiWordDraft();
        _manualDraftProjectionActive = true;
        _liveTranscriptBuffer.Clear();
        _unmatchedTranscriptBlocks = 0;
        _manualDraftIndex = 0;
        _automaticLyricsActive = true;
        _manualDraftActive = false;
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        ManualCurrentLineText.Text = _manualDraftLines[0];
        ManualSyncProgressText.Text = "Letra salva. Reconhecimento preparado para percorrer a sequência completa, incluindo repetições.";
        ProjectionPreviewText.Text = "Aguardando reconhecimento da primeira frase...";
        NextProjectionPreviewText.Text = "Próxima: " + _manualDraftLines[0];
        _ = ClearHolyricsForLiveDraftAsync();

        var service = new LiveAudioTranscriptionService(GetPlaybackSeconds);
        service.TranscriptReceived += LiveRecognition_TranscriptReceived;
        service.StatusChanged += LiveRecognition_StatusChanged;
        _liveRecognition = service;
        AutoRecognitionButton.IsEnabled = false;
        try
        {
            await service.StartAsync();
            AutoRecognitionButton.Content = "Parar reconhecimento automático";
            StatusText.Text = "Reconhecimento ativo. O áudio permanece neste computador; as repetições cadastradas estão incluídas na sequência.";
        }
        catch (Exception ex)
        {
            await StopAutoRecognitionAsync(savePartial: false);
            StatusText.Text = "Não foi possível iniciar o reconhecimento automático: " + ex.Message;
        }
        finally
        {
            AutoRecognitionButton.IsEnabled = true;
        }
    }

    private void LiveRecognition_StatusChanged(object? sender, string message)
    {
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (_automaticLyricsActive)
                StatusText.Text = message;
        }));
    }

    private void LiveRecognition_TranscriptReceived(object? sender, LiveTranscriptEventArgs e)
    {
        Dispatcher.Invoke(new Action(() =>
        {
            if (!_automaticLyricsActive) return;
            if (_manualDraftIndex < 0 || _manualDraftIndex >= _manualDraftLines.Count)
                return;
            if (_automaticCardLines.Count != _manualDraftLines.Count)
            {
                _automaticLyricsActive = false;
                _manualDraftProjectionActive = false;
                AppLog.Error("Reconhecimento interrompido: quantidade de linhas não corresponde à sequência de cartões.");
                StatusText.Text = "A sequência da letra mudou durante o reconhecimento. A sincronização foi interrompida sem alterar os tempos salvos.";
                return;
            }

            if (!e.IsFinal) return;
            if (_liveTranscriptBuffer.Length > 0) _liveTranscriptBuffer.Append(' ');
            _liveTranscriptBuffer.Append(e.Transcript);

            // Aceita a próxima frase ou uma das duas seguintes quando a transcrição vier agrupada.
            // Se o reconhecimento ficar preso (várias transcrições sem casar), a busca é alargada
            // gradualmente, com exigência de confiança maior para frases mais distantes.
            // O avanço é sempre para frente; nunca volta a projetar uma frase anterior.
            var lookAhead = _unmatchedTranscriptBlocks >= 6 ? 12 : _unmatchedTranscriptBlocks >= 3 ? 6 : 2;
            var match = LiveLyricsMatcher.FindNextLine(
                _manualDraftLines, _manualDraftIndex, _liveTranscriptBuffer.ToString(),
                out var confidence, 0.78, lookAhead);

            if (match < _manualDraftIndex)
            {
                _unmatchedTranscriptBlocks++;
                if (_liveTranscriptBuffer.Length > 600)
                    _liveTranscriptBuffer.Remove(0, _liveTranscriptBuffer.Length - 400);
                ManualSyncProgressText.Text = $"Comparando o áudio com a letra salva... confiança {confidence:P0}.";
                return;
            }

            _unmatchedTranscriptBlocks = 0;
            _liveTranscriptBuffer.Clear();
            var matchedIndex = match;
            if (matchedIndex >= 0 && matchedIndex < _manualDraftLines.Count)
                CaptureAiWordCues(_manualDraftLines[matchedIndex], e.WordCues);
            var estimatedSeconds = Math.Max(0, e.AudioStartSeconds + 0.5);
            double? lastCueSeconds = _manualDraftCues.Count > 0 ? _manualDraftCues[^1].Seconds : null;

            // Frases puladas pelo reconhecimento continuam na letra sincronizada (com tempos estimados).
            var plannedCues = AutoSyncPlanner.CreateCuesForMatch(
                _manualDraftLines, _manualDraftIndex, matchedIndex, lastCueSeconds, estimatedSeconds);
            if (plannedCues.Count == 0) return;

            var previousDraftIndex = _manualDraftIndex;
            if (matchedIndex < 0 || matchedIndex >= _automaticCardLines.Count)
            {
                _automaticLyricsActive = false;
                _manualDraftProjectionActive = false;
                AppLog.Error($"Reconhecimento retornou índice {matchedIndex}, mas a sequência possui {_automaticCardLines.Count} linhas.");
                StatusText.Text = "A correspondência do áudio ficou fora da sequência atual. A sincronização foi interrompida sem alterar os tempos salvos.";
                return;
            }

            // O planejador pode devolver só a linha realmente ouvida quando a música já começou
            // e não há uma marca anterior. Use o mesmo critério para mapear cue -> linha-fonte.
            var firstPlannedSourceIndex = AutoSyncPlanner.FirstTimedSourceLineIndex(
                previousDraftIndex, matchedIndex, lastCueSeconds.HasValue);
            if (firstPlannedSourceIndex < 0 || firstPlannedSourceIndex > matchedIndex ||
                plannedCues.Count != matchedIndex - firstPlannedSourceIndex + 1)
            {
                _automaticLyricsActive = false;
                _manualDraftProjectionActive = false;
                AppLog.Error($"Plano de sincronização inconsistente: início {firstPlannedSourceIndex}, correspondência {matchedIndex}, tempos {plannedCues.Count}.");
                StatusText.Text = "O plano de tempos não corresponde às linhas reconhecidas. A sincronização foi interrompida com segurança.";
                return;
            }

            var newSlideCues = new List<LyricCue>();
            for (var cueOffset = 0; cueOffset < plannedCues.Count; cueOffset++)
            {
                var sourceIndex = firstPlannedSourceIndex + cueOffset;
                if (sourceIndex < 0 || sourceIndex >= _automaticCardLines.Count)
                {
                    AppLog.Error($"Linha-fonte {sourceIndex} fora do intervalo da sequência ({_automaticCardLines.Count}).");
                    break;
                }
                var lineEntry = _automaticCardLines[sourceIndex];
                var card = lineEntry.Card;

                // A projection tile receives one timestamp: the first line detected in that tile.
                // If recognition starts halfway through a tile, keep it but flag it for manual review.
                if (card.Seconds.HasValue) continue;
                var generatedCue = plannedCues[cueOffset];
                var wasActuallyRecognized = sourceIndex == matchedIndex;
                card.Seconds = generatedCue.Seconds;
                card.Confidence = wasActuallyRecognized && lineEntry.LineIndex == 0 ? confidence : null;
                card.NeedsReview = !wasActuallyRecognized || lineEntry.LineIndex > 0 || confidence < 0.90;
                card.IsManual = false;

                newSlideCues.Add(new LyricCue
                {
                    Seconds = generatedCue.Seconds,
                    Text = card.Text,
                    SectionId = card.SectionId,
                    OccurrenceIndex = card.OccurrenceIndex,
                    SourceLineIndex = card.SourceLineIndex,
                    Confidence = card.Confidence,
                    NeedsReview = card.NeedsReview,
                    IsManual = false
                });
            }

            _manualDraftCues.AddRange(newSlideCues);
            _manualDraftCues.Sort((left, right) => left.Seconds.CompareTo(right.Seconds));
            _manualDraftProjectionActive = true;
            SetLyricsEditorDirty($"Reconhecimento preparou {_manualDraftCues.Count} frases. Ainda não salvas.");
            var matchedLine = _automaticCardLines[matchedIndex];
            estimatedSeconds = plannedCues[^1].Seconds;
            _manualDraftIndex = matchedIndex + 1;

            // Mesmo caminho da reprodução normal: prévia, janela de projeção própria e Holyrics.
            if (_manualDraftCues.Count > 0)
            {
                var activeCueIndex = _manualDraftCues.FindLastIndex(item => item.Seconds <= estimatedSeconds);
                var block = CueTimeline.BuildProjectionBlock(_manualDraftCues, activeCueIndex, _maxProjectionLines);
                ProjectionPreviewText.Text = block;
                if (!_manualProjectionMode)
                {
                    PublishProjectionOnly(block);
                    QueueHolyricsUpdate(block);
                }
            }

            SecondsBox.Text = estimatedSeconds.ToString("0.00", CultureInfo.InvariantCulture);
            if (_manualDraftIndex < _manualDraftLines.Count)
            {
                ManualCurrentLineText.Text = matchedLine.Card.Text;
                var nextSlide = _automaticCardLines.Skip(_manualDraftIndex).FirstOrDefault(item => !item.Card.Seconds.HasValue);
                NextProjectionPreviewText.Text = nextSlide.Card is null ? "Próxima: —" : "Próxima: " + nextSlide.Card.Text;
                var completedCards = _lyricsEditorCards.Count(card => card.Seconds.HasValue);
                ManualSyncProgressText.Text = $"Cartões sincronizados: {completedCards} de {_lyricsEditorCards.Count}. Última detecção: {confidence:P0} de confiança.";
                StatusText.Text = "Cartão reconhecido e enviado ao Holyrics: " + matchedLine.Card.Text;
            }
            else
            {
                ManualCurrentLineText.Text = "Todos os cartões foram processados. Sincronização concluída.";
                NextProjectionPreviewText.Text = "Próxima: —";
                ManualSyncProgressText.Text = $"Concluído: {_manualDraftCues.Count} cartões sincronizados. Confira os cartões sinalizados para revisão e salve o cadastro.";
                _ = StopAutoRecognitionAsync(savePartial: true);
            }
        }));
    }

    private async Task StopAutoRecognitionAsync(bool savePartial)
    {
        if (_automaticLyricsStopping) return;
        _automaticLyricsStopping = true;
        var service = _liveRecognition;
        try
        {
            if (service is not null)
            {
                try
                {
                    // Keep the event handlers and active flag alive while StopAsync drains
                    // every captured segment and synchronously delivers its final transcript.
                    await service.DisposeAsync();
                }
                catch (Exception ex)
                {
                    AppLog.Error("Falha ao encerrar o reconhecimento automático.", ex);
                    StatusText.Text = "O reconhecimento encerrou com aviso: " + ex.Message;
                }
                finally
                {
                    service.TranscriptReceived -= LiveRecognition_TranscriptReceived;
                    service.StatusChanged -= LiveRecognition_StatusChanged;
                    if (ReferenceEquals(_liveRecognition, service))
                        _liveRecognition = null;
                }
            }

            _automaticLyricsActive = false;
            if (savePartial && _manualDraftCues.Count > 0)
            {
                _lastAutomaticCue = -1;
                if (_automaticCardSequence.Count == 0 || _lyricsEditorCards.Count == 0)
                    _manualDraftCuesPendingSave = true;
                SetLyricsEditorDirty($"Reconhecimento encerrado com {_manualDraftCues.Count} frase(s) no rascunho.");
                ManualSyncProgressText.Text = $"Reconhecimento concluído/parcial: {_manualDraftCues.Count} frases preparadas. Clique em Salvar cadastro para gravar.";
            }

            // Save only after the worker has drained and all queued transcript callbacks reached the UI.
            if (savePartial && _manualDraftWordCues.Count > 0)
                await SaveAiSyncDraftProfileAsync();

            if (AutoRecognitionButton is not null)
            {
                AutoRecognitionButton.Content = "Reconhecer automaticamente (gratuito e offline)";
                AutoRecognitionButton.IsEnabled = true;
            }
        }
        finally
        {
            _automaticLyricsActive = false;
            _automaticLyricsStopping = false;
        }
    }

    private void StartLiveManualSync_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue primeiro a música na aba Ao vivo e deixe a reprodução começar.";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }
        if (!_isLocalAudioPlaying && _lastPlayerState != 1)
        {
            StatusText.Text = "Inicie a reprodução da música antes de começar a marcação ao vivo. Não é necessário reiniciar o vídeo.";
            return;
        }

        if (_lyricsEditorCards.Count == 0)
            BuildLyricsCards_Click(this, new RoutedEventArgs());

        _manualDraftLines = ManualLyricsBox.Text
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        if (_manualDraftLines.Count == 0)
        {
            StatusText.Text = "Cole a letra, separando as frases por linha, antes de iniciar.";
            return;
        }

        _manualDraftIndex = 0;
        _manualDraftCues.Clear();
        _manualDraftCuesPendingSave = false;
        _manualDraftProjectionActive = true;
        foreach (var card in _lyricsEditorCards)
        {
            card.Seconds = null;
            card.Confidence = null;
            card.NeedsReview = false;
            card.IsManual = false;
            card.PendingOffsetSeconds = 0;
        }
        _manualDraftActive = true;
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        LyricTextBox.Text = _manualDraftLines[0];
        SecondsBox.Text = "0.00";
        ProjectionPreviewText.Text = "Aguardando a primeira marcação desta nova sincronização...";
        NextProjectionPreviewText.Text = "Próxima: " + _manualDraftLines[0];
        ManualSyncProgressText.Text = "Sincronização ao vivo iniciada: frase 1 de " + _manualDraftLines.Count + ". A projeção será atualizada somente com as frases desta nova letra.";
        ManualCurrentLineText.Text = _manualDraftLines[0];
        SetLyricsEditorDirty("Nova sincronização iniciada. As marcações ficarão no rascunho até Salvar cadastro.");
        _ = ClearHolyricsForLiveDraftAsync();
        StatusText.Text = "Nova sincronização iniciada. A projeção anterior foi separada desta letra; marque a primeira frase quando ela for cantada.";
    }

    private void MarkNextManualDraftLine_Click(object sender, RoutedEventArgs e)
    {
        if (!_manualDraftActive)
        {
            StatusText.Text = "Primeiro clique em Iniciar sincronização ao vivo.";
            return;
        }
        if (!_isLocalAudioPlaying && _lastPlayerState != 1)
        {
            StatusText.Text = "A música está pausada. Retome a reprodução antes de marcar a próxima frase.";
            return;
        }
        MarkCueAtCurrentTime_Click(sender, e);
    }

    private async void ManualSync_Click(object sender, RoutedEventArgs e)
    {
        var pastedLyrics = ManualLyricsBox.Text.Trim();
        var track = MusicTrackBox.Text.Trim();
        var artist = MusicArtistBox.Text.Trim();

        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue primeiro a música na aba Ao vivo.";
            return;
        }
        if (string.IsNullOrWhiteSpace(track))
        {
            StatusText.Text = "Informe o título da música na aba Ao vivo. O intérprete pode ficar em branco.";
            WorkspaceTabs.SelectedIndex = 0;
            MusicTrackBox.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(pastedLyrics))
        {
            StatusText.Text = "Cole a letra completa no campo antes de sincronizar.";
            return;
        }

        await TryLoadAutomaticLyricsAsync(track, artist, pastedLyrics);
    }

    private static double CalculateLyricMatch(string expectedLyrics, IEnumerable<LyricCue> timedCues)
    {
        static Dictionary<string, int> CountWords(string value) =>
            Regex.Matches(NormalizeMusicText(value), @"[a-z0-9]+")
                .Select(match => match.Value)
                .Where(word => word.Length > 1)
                .GroupBy(word => word)
                .ToDictionary(group => group.Key, group => group.Count());

        var expected = CountWords(expectedLyrics);
        var actual = CountWords(string.Join(" ", timedCues.Select(cue => cue.Text)));
        var total = expected.Values.Sum();
        if (total == 0) return 0;

        var matched = expected.Sum(pair =>
            Math.Min(pair.Value, actual.TryGetValue(pair.Key, out var count) ? count : 0));
        return matched / (double)total;
    }

    private async Task TryLoadAutomaticLyricsAsync(string trackName, string artistName, string? expectedLyrics = null)
    {
        var targetVideo = _currentVideo;
        var targetSession = _playerSessionId;
        bool StillCurrent() => targetVideo is not null && ReferenceEquals(_currentVideo, targetVideo) &&
            string.Equals(_playerSessionId, targetSession, StringComparison.Ordinal);
        try
        {
            if (!StillCurrent()) return;
            var normalizedTrack = NormalizeMusicText(trackName);
            var normalizedArtist = NormalizeMusicText(artistName);
            var localMatch = SavedLyricsOptOutActiveForCurrentVideo ? null : _library.SelectMany(folder => folder.Videos)
                .Where(video => video.Cues.Count > 0 && !string.IsNullOrWhiteSpace(video.TrackName) &&
                    !IsRecordingLyricsHeld(video))
                .FirstOrDefault(video =>
                    NormalizeMusicText(video.TrackName) == normalizedTrack &&
                    (string.Equals(video.VideoId, targetVideo!.VideoId, StringComparison.Ordinal) ||
                     (!string.IsNullOrWhiteSpace(normalizedArtist) && NormalizeMusicText(video.Artist) == normalizedArtist)) &&
                    (expectedLyrics is null || CalculateLyricMatch(expectedLyrics, video.Cues) >= 0.72d));

            if (localMatch is not null)
            {
                var localPreview = string.Join(Environment.NewLine, localMatch.Cues.Take(8).Select(cue => cue.Text));
                var localDetails = "Letra salva neste computador.\nFaixa: " + localMatch.TrackName +
                    "\nAutor / intérprete: " + localMatch.Artist +
                    "\nFrases sincronizadas: " + localMatch.Cues.Count +
                    "\nVídeo original: " + localMatch.Title +
                    "\n\nPrévia:\n" + localPreview +
                    "\n\nSim: reutilizar esta letra.\nNão: procurar outra versão no catálogo online.\nCriar: editar ou cadastrar outra letra.";
                var localDialog = new MusicMatchDialog("Encontrei esta música na sua biblioteca", localDetails) { Owner = this };
                localDialog.ShowDialog();
                if (!StillCurrent()) return;
                if (localDialog.Choice == MusicMatchChoice.Create)
                {
                    OpenManualLyricsEditor(expectedLyrics);
                    return;
                }
                if (localDialog.Choice == MusicMatchChoice.Yes)
                {
                    // Title/artist agreement cannot transfer timing to another recording.
                    if (string.IsNullOrWhiteSpace(localMatch.VideoId) ||
                        !string.Equals(localMatch.VideoId, targetVideo!.VideoId, StringComparison.Ordinal))
                    {
                        var text = string.IsNullOrWhiteSpace(localMatch.FullLyrics)
                            ? string.Join(Environment.NewLine, localMatch.Cues.Select(cue => cue.Text))
                            : localMatch.FullLyrics;
                        if (StageLyricsCatalogResult(localMatch.TrackName, localMatch.Artist, text, Array.Empty<LyricCue>()))
                            StatusText.Text = "Letra candidata de outra gravação: somente texto no rascunho; tempos não aplicados.";
                        return;
                    }
                    _cues.Clear();
                    _cues.AddRange(CueTimeline.Normalize(localMatch.Cues));
                    CueList.ItemsSource = null;
                    CueList.ItemsSource = _cues;
                    _lastAutomaticCue = -1;
                    StatusText.Text = "Letra recuperada da biblioteca local: " + localMatch.TrackName + " — " + localMatch.Artist;
                    return;
                }
            }

            StatusText.Text = "Buscando letras e verificando correspondência: " + trackName + " — " + artistName;
            var searchItems = new List<JsonElement>();
            var searchQueries = new[] { trackName + " " + artistName, trackName }
                .Distinct(StringComparer.OrdinalIgnoreCase);
            foreach (var searchTerm in searchQueries)
            {
                var endpoint = "https://lrclib.net/api/search?q=" + Uri.EscapeDataString(searchTerm);
                using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
                request.Headers.UserAgent.ParseAdd("Lyravoxen/1.0 (https://github.com/jabesguitar/Lyravoxen)");
                using var response = await MetadataHttp.SendAsync(request);
                if (!response.IsSuccessStatusCode) continue;
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (json.RootElement.ValueKind != JsonValueKind.Array) continue;
                searchItems.AddRange(json.RootElement.EnumerateArray().Select(item => item.Clone()));
            }
            if (!StillCurrent()) return;
            if (searchItems.Count == 0)
            {
                StatusText.Text = "O catálogo automático não encontrou a letra. Abrindo outras fontes de pesquisa...";
                await OpenLyricsSourceSearchesAsync(trackName, artistName);
                return;
            }

            var wantedTrack = NormalizeMusicText(trackName);
            var wantedArtist = NormalizeMusicText(artistName);
            var candidates = new List<(double Score, double LyricMatch, string Track, string Artist, string Album, List<LyricCue> Cues)>();
            // Letras do catálogo que existem só como texto, sem tempos (usadas se não houver versão sincronizada).
            var plainCandidates = new List<(double Score, string Track, string Artist, string Album, string Text)>();
            foreach (var item in searchItems)
            {
                var foundTrack = item.TryGetProperty("trackName", out var tp) ? tp.GetString() ?? "" : "";
                var foundArtist = item.TryGetProperty("artistName", out var ap) ? ap.GetString() ?? "" : "";
                var foundAlbum = item.TryGetProperty("albumName", out var alp) ? alp.GetString() ?? "" : "";
                var normTrack = NormalizeMusicText(foundTrack);
                var normArtist = NormalizeMusicText(foundArtist);

                // Aceita pequenas variações de título e créditos (ex.: "ao vivo", "feat."),
                // mas sempre mostra a faixa encontrada para confirmação antes de aplicar.
                var trackMatches = normTrack == wantedTrack ||
                    ContainsMusicPhrase(normTrack, wantedTrack) ||
                    ContainsMusicPhrase(wantedTrack, normTrack);
                var artistMatches = normArtist == wantedArtist ||
                    ContainsMusicPhrase(normArtist, wantedArtist) ||
                    ContainsMusicPhrase(wantedArtist, normArtist);
                if (!trackMatches || (!string.IsNullOrWhiteSpace(wantedArtist) && !artistMatches))
                    continue;
                if (expectedLyrics is null &&
                    item.TryGetProperty("plainLyrics", out var plainElement) && plainElement.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(plainElement.GetString()))
                {
                    var plainText = plainElement.GetString()!.Replace("\r\n", "\n").Trim();
                    if (plainText.Count(ch => ch == '\n') >= 3)
                        plainCandidates.Add((100d - (normTrack == wantedTrack ? 0 : 12) - (artistMatches ? 0 : 35),
                            foundTrack, foundArtist, foundAlbum, plainText));
                }
                if (!item.TryGetProperty("syncedLyrics", out var synced) || synced.ValueKind != JsonValueKind.String)
                    continue;
                var lrc = synced.GetString();
                if (string.IsNullOrWhiteSpace(lrc)) continue;
                var imported = ParseTimedLyrics(lrc, ".lrc").OrderBy(c => c.Seconds).ToList();
                if (imported.Count < 2) continue;

                var lyricMatch = expectedLyrics is null ? 1d : CalculateLyricMatch(expectedLyrics, imported);
                // A letra colada precisa corresponder substancialmente à versão temporizada.
                // Sem essa validação, não substituímos a sincronização atual.
                if (expectedLyrics is not null && lyricMatch < 0.72d)
                    continue;

                var duration = item.TryGetProperty("duration", out var durationElement) &&
                    durationElement.ValueKind == JsonValueKind.Number ? durationElement.GetDouble() : 0;
                var score = 100d - (normTrack == wantedTrack ? 0 : 12) - (artistMatches ? 0 : 35);
                if (duration > 0 && _playerDurationSeconds > 0)
                {
                    var difference = Math.Abs(duration - _playerDurationSeconds);
                    score -= Math.Min(35, difference / Math.Max(1, _playerDurationSeconds) * 100);
                }
                candidates.Add((score, lyricMatch, foundTrack, foundArtist, foundAlbum, imported));
            }

            if (candidates.Count == 0)
            {
                if (expectedLyrics is not null)
                {
                    var noTimedMatch = new MusicMatchDialog(
                        "Não encontrei uma versão sincronizada compatível",
                        "A letra foi recebida, mas não encontrei tempos que correspondam a ela.\n\nSim: abrir outras fontes para procurar uma versão temporizada.\nNão: manter a letra atual sem alterações.\nCriar: sincronizar esta letra ao vivo com a música que já está tocando.") { Owner = this };
                    noTimedMatch.ShowDialog();
                    if (!StillCurrent()) return;
                    if (noTimedMatch.Choice == MusicMatchChoice.Create)
                        OpenManualLyricsEditor(expectedLyrics);
                    else if (noTimedMatch.Choice == MusicMatchChoice.Yes)
                        await OpenLyricsSourceSearchesAsync(trackName, artistName);
                    else
                        StatusText.Text = "A sincronização atual foi preservada. Você pode iniciar a marcação ao vivo quando quiser.";
                    return;
                }

                if (plainCandidates.Count > 0)
                {
                    var plain = plainCandidates.OrderByDescending(candidate => candidate.Score).First();
                    var plainPreview = string.Join(Environment.NewLine, plain.Text.Split('\n').Take(10));
                    var plainAlbum = string.IsNullOrWhiteSpace(plain.Album) ? "" : "\nÁlbum: " + plain.Album;
                    var plainDialog = new MusicMatchDialog(
                        "Encontrei a letra, mas sem tempos",
                        "Vídeo carregado: " + (_currentVideo?.Title ?? "") +
                        "\nFaixa encontrada: " + plain.Track + "\nAutor / intérprete: " + plain.Artist + plainAlbum +
                        "\n\nPrévia da letra:\n" + plainPreview +
                        "\n\nSim: colocar esta letra no rascunho para revisar. Use Salvar cadastro para gravar.\nNão: não usar.\nCriar: só colocar a letra na caixa para eu revisar antes.") { Owner = this };
                    plainDialog.ShowDialog();
                    if (!StillCurrent()) return;
                    if (plainDialog.Choice == MusicMatchChoice.Yes)
                    {
                        if (!StageLyricsCatalogResult(plain.Track, plain.Artist, plain.Text, Array.Empty<LyricCue>()))
                            return;
                        StatusText.Text = "Letra de texto carregada no rascunho. Confira e clique em Salvar cadastro quando estiver pronta.";
                    }
                    else if (plainDialog.Choice == MusicMatchChoice.Create)
                    {
                        OpenManualLyricsEditor(plain.Text);
                    }
                    else
                    {
                        StatusText.Text = "Letra do catálogo não aplicada.";
                    }
                    return;
                }

                StatusText.Text = "Não encontrei uma letra sincronizada para esta música. Abrindo automaticamente os catálogos alternativos...";
                await OpenLyricsSourceSearchesAsync(trackName, artistName);
                return;
            }

            var ordered = expectedLyrics is null
                ? candidates.OrderByDescending(candidate => candidate.Score).ToList()
                : candidates.OrderByDescending(candidate => candidate.LyricMatch).ThenByDescending(candidate => candidate.Score).ToList();
            var selected = ordered[0];
            var preview = string.Join(Environment.NewLine, selected.Cues.Take(8).Select(c => c.Text));
            var durationNote = _playerDurationSeconds > 0
                ? "\nDuração do vídeo: " + TimeSpan.FromSeconds(_playerDurationSeconds).ToString(@"mm\:ss")
                : "";
            var albumNote = string.IsNullOrWhiteSpace(selected.Album) ? "" : "\nÁlbum: " + selected.Album;
            var matchNote = expectedLyrics is null ? "" : "\nCorrespondência da letra colada: " + selected.LyricMatch.ToString("P0", CultureInfo.InvariantCulture);
            var dialogDetails =
                "Vídeo carregado: " + (_currentVideo?.Title ?? "") +
                "\nFaixa encontrada: " + selected.Track + "\nAutor / intérprete: " + selected.Artist + albumNote + durationNote + matchNote +
                "\n\nPrévia da letra sincronizada:\n" + preview +
                "\n\nSim: usar esta letra e seus tempos.\nNão: manter a letra atual.\nCriar: inserir ou editar a letra para esta música.";
            var matchDialog = new MusicMatchDialog("Esta é a música correta?", dialogDetails) { Owner = this };
            matchDialog.ShowDialog();
            if (!StillCurrent()) return;
            if (matchDialog.Choice == MusicMatchChoice.Create)
            {
                OpenManualLyricsEditor(expectedLyrics);
                return;
            }
            if (matchDialog.Choice != MusicMatchChoice.Yes)
            {
                StatusText.Text = "Letra não aplicada. Nenhuma frase foi substituída.";
                return;
            }

            if (!StageLyricsCatalogResult(
                selected.Track,
                selected.Artist,
                string.Join(Environment.NewLine, selected.Cues.Select(cue => cue.Text)),
                selected.Cues))
                return;
            StatusText.Text = $"Letra sincronizada de {selected.Track} — {selected.Artist} carregada no rascunho. Clique em Salvar cadastro para gravar.";
        }
        catch (TaskCanceledException) { StatusText.Text = "A busca de letras excedeu o tempo limite."; }
        catch (HttpRequestException ex) { StatusText.Text = "Falha na busca de letras: " + ex.Message; }
        catch (JsonException) { StatusText.Text = "Resposta inválida do catálogo de letras."; }
        catch (InvalidOperationException ex) { StatusText.Text = "Não foi possível interpretar os dados da letra: " + ex.Message; }
    }

    private async Task AddVideoToHistoryAsync(string videoId, string url, bool saveToHistory)
    {
        string title = "Vídeo do YouTube";
        string author = "";
        try
        {
            var endpoint = "https://www.youtube.com/oembed?url=" + Uri.EscapeDataString("https://www.youtube.com/watch?v=" + videoId) + "&format=json";
            using var response = await MetadataHttp.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (json.RootElement.TryGetProperty("title", out var titleElement))
                    title = titleElement.GetString() ?? title;
                if (json.RootElement.TryGetProperty("author_name", out var authorElement))
                    author = authorElement.GetString() ?? "";
            }
        }
        catch { title = "Vídeo do YouTube (" + videoId + ")"; }

        var displayTitle = string.IsNullOrWhiteSpace(author) ? title : title + " — " + author;
        if (_currentVideo?.VideoId == videoId)
        {
            _currentVideo.Title = displayTitle;
            _currentRawTitle = title;
            _currentRawChannel = author;
            // Nomes digitados/corrigidos pelo usuário são preservados. Só o que ainda é o título inteiro do YouTube
            // ("Intérprete - Música (Playback)") é separado automaticamente em intérprete e título da música.
            ParsedTrack? pendingNames = null;
            if (!title.StartsWith("Vídeo do YouTube", StringComparison.Ordinal))
            {
                if (TrackTitleParser.LooksUncorrected(_currentVideo.TrackName, title))
                {
                    var parsed = TrackTitleParser.Parse(title, author, KnownArtists());
                    _currentVideo.TrackName = parsed.Track;
                    _currentVideo.Artist = parsed.Artist;
                    if (!parsed.Confident) pendingNames = parsed;
                }
                else if (string.IsNullOrWhiteSpace(_currentVideo.Artist))
                    _currentVideo.Artist = TrackTitleParser.CleanChannel(author);
            }
            MusicTrackBox.Text = _currentVideo.TrackName;
            MusicArtistBox.Text = _currentVideo.Artist;
            _urlHintFor = videoId;
            if (pendingNames is not null) _ = RefineNamesAsync(videoId, pendingNames);
            else _ = CheckCurrentVideoLyricsAsync(videoId);
        }
        if (!saveToHistory) return;

        var existing = _history.FirstOrDefault(item => item.VideoId == videoId);
        if (existing is not null)
        {
            existing.Title = displayTitle;
            existing.TrackName = MusicTrackBox.Text.Trim();
            existing.Composer = MusicComposerBox.Text.Trim();
            existing.Artist = MusicArtistBox.Text.Trim();
            existing.Url = url;
            existing.LastUsed = DateTime.Now;
        }
        else _history.Insert(0, new VideoHistoryItem { VideoId = videoId, Title = displayTitle, TrackName = MusicTrackBox.Text.Trim(), Composer = MusicComposerBox.Text.Trim(), Artist = MusicArtistBox.Text.Trim(), Url = url, LastUsed = DateTime.Now });
        _history.Sort((a, b) => b.LastUsed.CompareTo(a.LastUsed));
        SaveHistory();
        RefreshHistory();
    }

    private void LoadHistory()
    {
        var backupFile = _historyFile + ".bak";
        try
        {
            var sourceFile = File.Exists(_historyFile) ? _historyFile : backupFile;
            if (File.Exists(sourceFile))
            {
                var loaded = JsonSerializer.Deserialize<List<VideoHistoryItem>>(File.ReadAllText(sourceFile)) ?? new();
                _history.AddRange(loaded.Where(item => item is not null &&
                    !string.IsNullOrWhiteSpace(item.VideoId) &&
                    !string.IsNullOrWhiteSpace(item.Url))
                    .GroupBy(item => item.VideoId, StringComparer.Ordinal)
                    .Select(group => group.OrderByDescending(item => item.LastUsed).First())
                    .OrderByDescending(item => item.LastUsed));
                if (sourceFile == backupFile)
                    StatusText.Text = "Histórico principal indisponível; cópia de segurança recuperada.";
            }
        }
        catch
        {
            _history.Clear();
            try
            {
                if (!File.Exists(backupFile)) throw new InvalidDataException("Cópia de segurança inexistente.");
                var recovered = JsonSerializer.Deserialize<List<VideoHistoryItem>>(File.ReadAllText(backupFile)) ?? new();
                _history.AddRange(recovered.Where(item => item is not null &&
                    !string.IsNullOrWhiteSpace(item.VideoId) &&
                    !string.IsNullOrWhiteSpace(item.Url))
                    .GroupBy(item => item.VideoId, StringComparer.Ordinal)
                    .Select(group => group.OrderByDescending(item => item.LastUsed).First())
                    .OrderByDescending(item => item.LastUsed));
                StatusText.Text = "Histórico recuperado da cópia de segurança. O arquivo principal foi preservado.";
            }
            catch
            {
                _history.Clear();
                StatusText.Text = "Não foi possível ler o histórico nem sua cópia. Os arquivos originais foram preservados.";
            }
        }
        RefreshHistory();
    }

    private void SaveHistory()
    {
        try
        {
            var directory = Path.GetDirectoryName(_historyFile)!;
            Directory.CreateDirectory(directory);
            var tempFile = _historyFile + ".tmp";
            var backupFile = _historyFile + ".bak";
            var json = JsonSerializer.Serialize(_history, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(tempFile, json);
            if (File.Exists(_historyFile))
                File.Copy(_historyFile, backupFile, true);
            File.Move(tempFile, _historyFile, true);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível salvar o histórico; o arquivo anterior foi preservado: " + ex.Message;
        }
    }

    private void RefreshHistory()
    {
        if (!IsInitialized) return;
        var search = HistorySearchBox?.Text?.Trim() ?? "";
        var filtered = string.IsNullOrWhiteSpace(search) ? _history : _history.Where(item => item.Title.Contains(search, StringComparison.OrdinalIgnoreCase) || item.TrackName.Contains(search, StringComparison.OrdinalIgnoreCase) || item.Composer.Contains(search, StringComparison.OrdinalIgnoreCase) || item.Artist.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        _historySelectionChanging = true;
        HistoryList.ItemsSource = null;
        HistoryList.ItemsSource = filtered;
        _historySelectionChanging = false;
    }

    private void HistorySearch_TextChanged(object sender, TextChangedEventArgs e) => RefreshHistory();
    private void HistorySearch_Click(object sender, RoutedEventArgs e) => RefreshHistory();

    private async void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_historySelectionChanging || HistoryList.SelectedItem is not VideoHistoryItem item) return;
        await LoadVideoAsync(item.Url, false);
        item.LastUsed = DateTime.Now;
        _history.Sort((a, b) => b.LastUsed.CompareTo(a.LastUsed));
        SaveHistory();
        RefreshHistory();
    }

    private void Player_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            using var message = JsonDocument.Parse(e.WebMessageAsJson);
            var root = message.RootElement;
            if (string.IsNullOrEmpty(_playerSessionId) ||
                !root.TryGetProperty("session", out var sessionElement) ||
                !string.Equals(sessionElement.GetString(), _playerSessionId, StringComparison.Ordinal))
                return; // Ignora eventos atrasados de um player/vídeo anterior.
            if (diagnosticTap != null) {
                try {
                    var kind219 = root.GetProperty("type").GetString();
                    if (kind219 is "time" or "state") {
                        var id219 = YouTubeLink.TryGetVideoId(root.GetProperty("videoUrl").GetString());
                        var wanted219 = YouTubeLink.TryGetVideoId(_currentVideo?.Url) ?? _currentVideo?.VideoId;
                        var st219 = root.GetProperty("state").GetInt32();
                        if (_pendingOnlineResume || _isLocalAudioPlaying || st219 != 1 ||
                            string.IsNullOrEmpty(id219) || id219 != wanted219 ||
                            e.Source != "https://lyravoxen.local/index.html") diagnosticTap.Stop();
                        else if (kind219 == "time")
                            diagnosticTap.Observe(id219,_playerSessionId,root.GetProperty("seconds").GetDouble(),st219,
                                YoutubePlayer.CoreWebView2.IsDocumentPlayingAudio && !YoutubePlayer.CoreWebView2.IsMuted);
                    } else if (kind219 is "ready" or "playerError") diagnosticTap.Stop();
                } catch { diagnosticTap.Stop(); }
            }
            if (root.TryGetProperty("type", out var type) && type.GetString() == "playerError")
            {
                var code = root.TryGetProperty("code", out var c) && c.TryGetInt32(out var parsedCode) ? parsedCode : 0;
                var detail = root.TryGetProperty("detail", out var detailValue) ? detailValue.GetString() : null;
                var explanation = code switch
                {
                    -1 => detail ?? "Não foi possível carregar a API oficial do YouTube. Verifique a conexão.",
                    2 => "O identificador do vídeo é inválido.",
                    5 => "O vídeo não pôde ser reproduzido no player HTML5.",
                    100 => "O vídeo não existe, foi removido ou está privado.",
                    101 or 150 => "O proprietário não permite a reprodução incorporada deste vídeo.",
                    153 => "O YouTube recusou o player por falta de identificação válida do cliente/referenciador. Atualize o WebView2 e tente novamente.",
                    _ => "O YouTube informou erro " + code + ". Confira a disponibilidade e as permissões de incorporação do vídeo."
                };
                ObserveYouTubeLab("error", 0, -1, code);
                Dispatcher.Invoke(() =>
                {
                    // The failing session is terminal. Ignore subsequent stale state/time messages.
                    InvalidateYoutubeBridge();
                    var failedQueueVideoId = string.Equals(_pendingQueueVideoId, _currentVideo?.VideoId, StringComparison.Ordinal)
                        ? _pendingQueueVideoId : null;
                    var failedQueueSelection = failedQueueVideoId is not null ? _pendingQueueOfflineSelection : null;
                    ClearPendingOnlineNext();
                    if (_pendingOnlineResume)
                    {
                        HandleOnlineResumeFailure(explanation, code is 100 or 101 or 150 or 153);
                        return;
                    }
                    var pendingFallback = _pendingOfflineFallbackVideo;
                    var fallbackMatch = pendingFallback is not null && _currentVideo is not null
                        ? OfflineLibraryMatcher.FindMatchingBackup(new[] { pendingFallback }, _currentVideo, DateTime.Now)
                        : FindOfflineBackupMatchForCurrentVideo();
                    var fallback = fallbackMatch?.Video;
                    var canUseFallback = fallback is not null &&
                        !string.IsNullOrWhiteSpace(fallback.LocalPath) &&
                        File.Exists(fallback.LocalPath) &&
                        (!fallback.OfflineExpiresAt.HasValue || fallback.OfflineExpiresAt.Value > DateTime.Now);

                    if (canUseFallback && _currentVideo is not null)
                    {
                        var fallbackPosition = _youtubePlaybackIntended ? GetPlaybackSeconds() : (double?)null;
                        BindOfflineBackupToCurrentRecording(fallback!, _currentVideo);
                        var offlinePlayback = CreateOfflinePlaybackCopy(_currentVideo, fallback!);
                        _pendingOfflineFallbackVideo = null;
                        _wasAutomaticallySwitchedToOffline = _youtubePlaybackIntended && (code is -1 or 5);
                        _retryOnlineAfterUtc = DateTime.UtcNow.AddSeconds(_wasAutomaticallySwitchedToOffline ? 0 : 30);
                        PlayLocalAudio(offlinePlayback, fallbackPosition, preserveProjection: true,
                            nextOfflineSelection: failedQueueSelection, nextOnlineVideoId: failedQueueVideoId);
                        StatusText.Text = "O YouTube não conseguiu reproduzir este vídeo (" + explanation +
                            "). A cópia local retomou do ponto em que a música estava.";
                        return;
                    }

                    _pendingOfflineFallbackVideo = null;
                    _youtubePlaybackIntended = false;
                    PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
                    StatusText.Text = "Falha no player: " + explanation + " A próxima música continua guardada na fila.";
                });
                return;
            }
            if (!root.TryGetProperty("type", out type)) return;
            if (type.GetString() == "autoplayBlocked")
            {
                ObserveYouTubeLab("autoplay_blocked", 0, -1);
                Dispatcher.Invoke(() =>
                {
                    if (_pendingOnlineResume)
                    {
                        HandleOnlineResumeFailure("O navegador bloqueou o início automático.", permanent: false);
                        return;
                    }
                    // Manual play can still succeed in this session. Keep the prepared track.
                    _lastPlayerState = -1;
                    _youtubePlaybackIntended = false;
                    _youtubePlaybackHealth.Reset();
                    StatusText.Text = "O navegador bloqueou o início automático. Clique em Play no próprio player; a próxima música permanece guardada até a confirmação.";
                });
                return;
            }
            if (type.GetString() == "ready")
            {
                _playerReady = true;
                ObserveYouTubeLab("ready", 0, -1);
                Dispatcher.Invoke(() => StatusText.Text = "Player do YouTube pronto. Aguardando reprodução.");
                return;
            }
            if (type.GetString() is "state" or "time")
            {
                var expectedVideo = _pendingOnlineResume ? _pendingOnlineResumeVideo : _currentVideo;
                var expectedId = YouTubeLink.TryGetVideoId(expectedVideo?.Url) ?? expectedVideo?.VideoId;
                var reportedId = root.TryGetProperty("videoUrl", out var videoUrl) && videoUrl.ValueKind == JsonValueKind.String
                    ? YouTubeLink.TryGetVideoId(videoUrl.GetString()) : null;
                // The session alone is insufficient: the iframe can load another video.
                if (string.IsNullOrWhiteSpace(expectedId) || string.IsNullOrWhiteSpace(reportedId))
                {
                    ObserveYouTubeLab("identity_missing", 0, -1);
                    return;
                }
                if (!string.Equals(expectedId, reportedId, StringComparison.Ordinal))
                {
                    ObserveYouTubeLab("identity_mismatch", 0, -1);
                    Dispatcher.Invoke(() =>
                    {
                        if (_pendingOnlineResume)
                        {
                            HandleOnlineResumeFailure("O player abriu outro vídeo.", permanent: false);
                            return;
                        }
                        InvalidateYoutubeBridge();
                        _youtubePlaybackIntended = false;
                        _autoSyncPending = false;
                        ClearPendingOnlineNext();
                        _pendingOfflineFallbackVideo = null;
                        if (_liveRecognition is not null) _ = StopAutoRecognitionAsync(savePartial: false);
                        _lastAutomaticCue = -1;
                        if (!_manualProjectionMode)
                        {
                            ClearHolyricsWordSlides();
                            PublishProjectionOnly("");
                            if (_holyricsEnabled && _holyrics.IsConfigured)
                                _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
                        }
                        PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
                        StatusText.Text = "O player abriu outro vídeo. A sincronização automática foi interrompida; carregue o link correto. A fila foi preservada.";
                    });
                    return;
                }
            }
            // During an online-resume probe the local player still owns the clock,
            // lyrics, volume and history. A valid iframe identity is necessary but
            // not sufficient to hand over those responsibilities.
            if (_pendingOnlineResume && type.GetString() is ("state" or "time"))
            {
                var probeState = root.TryGetProperty("state", out var probeStateValue) &&
                    probeStateValue.ValueKind == JsonValueKind.Number &&
                    probeStateValue.TryGetInt32(out var probeStateCode) ? probeStateCode : -1;
                if (probeState == 1)
                    _ = CompleteOnlineResumeAsync();
                else if (probeState == 0)
                    HandleOnlineResumeFailure("O vídeo não iniciou durante a retomada online.", permanent: false);
                return;
            }
            if (type.GetString() == "state")
            {
                var playerState = root.TryGetProperty("state", out var stateValue) ? stateValue.GetInt32() : -1;
                Dispatcher.Invoke(() =>
                {
                    _youtubePlaybackHealth.Observe(playerState, GetPlaybackSeconds(), DateTime.UtcNow);
                    if (playerState == 1)
                    {
                        // Explicit playing state permits replay; late time samples do not.
                        if (!_isLocalAudioPlaying && !_pendingLocalSeek && _playerReady) _playbackEnded = false;
                        if (_pendingOnlineResume)
                        {
                            _ = CompleteOnlineResumeAsync();
                            return;
                        }
                        _youtubePlaybackIntended = true;
                        CompletePreparedOnlineNextAfterPlaying();
                        OnPlaybackResumedOrStartedP35();
                    }
                    else if (playerState == 2 && !(_isLocalAudioPlaying && _wasAutomaticallySwitchedToOffline))
                        _youtubePlaybackIntended = false;
                    if (playerState == 0 && _pendingOnlineResume)
                    {
                        HandleOnlineResumeFailure("O vídeo não iniciou durante a retomada online.", permanent: false);
                        return;
                    }
                    if (playerState == 1 && _pendingOfflineFallbackVideo is { } startedBackup)
                    {
                        var startedBackupId = YouTubeLink.TryGetVideoId(startedBackup.Url) ?? startedBackup.VideoId;
                        if (string.Equals(startedBackupId, _currentVideo?.VideoId, StringComparison.Ordinal))
                            _pendingOfflineFallbackVideo = null;
                    }
                    if (playerState == 0)
                    {
                        var firstEnd = !_playbackEnded;
                        EndPlayback("Reprodução do YouTube finalizada. Projeção encerrada automaticamente.");
                        if (firstEnd) MaybeAutoAdvance();
                    }
                    else StatusText.Text = playerState == 1 ? "YouTube tocando." :
                        playerState == 2 ? "YouTube pausado." :
                        playerState == 3 ? "YouTube carregando áudio (buffering)..." : "YouTube aguardando.";
                });
                return;
            }
            if (type.GetString() != "time" || _playbackEnded || _isLocalAudioPlaying || _pendingLocalSeek) return;
            if (!root.TryGetProperty("seconds", out var secondsElement)) return;
            var seconds = secondsElement.GetDouble();
            if (!double.IsFinite(seconds) || seconds < 0) return;
            if (!_pendingOnlineResume && !_isLocalAudioPlaying && root.TryGetProperty("volume", out var volumeElement) &&
                volumeElement.TryGetDouble(out var volumePercent) && double.IsFinite(volumePercent))
            {
                _lastYoutubeVolume = Math.Clamp(volumePercent / 100d, 0d, 1d);
                if (root.TryGetProperty("muted", out var muteElement) && muteElement.ValueKind is (JsonValueKind.True or JsonValueKind.False))
                    _lastYoutubeMuted = muteElement.GetBoolean();
                if (_wasAutomaticallySwitchedToOffline && !_pendingOnlineResume &&
                    Math.Abs(OfflineVolumeSlider.Value - _lastYoutubeVolume) > 0.005d)
                    OfflineVolumeSlider.Value = _lastYoutubeVolume;
            }
            if(root.TryGetProperty("state",out var report390) && report390.TryGetInt32(out var code390) &&
                Handoff390.TransientReset(_lastKnownPlaybackSeconds,seconds,code390,_youtubePlaybackIntended)){
                _youtubePlaybackHealth.Observe(code390,_lastKnownPlaybackSeconds,DateTime.UtcNow);
                return;
            }
            _lastKnownPlaybackSeconds = seconds;
            PersistCurrentPlaybackPosition(seconds);
            var state = root.TryGetProperty("state", out var stateElement) ? stateElement.GetInt32() : -1;
            _youtubePlaybackHealth.Observe(state, seconds, DateTime.UtcNow);
            if (state == 1)
            {
                _youtubePlaybackIntended = true;
                if (!_pendingOnlineResume && !_isLocalAudioPlaying)
                    CompletePreparedOnlineNextAfterPlaying();
            }
            else if (state == 2 && !(_isLocalAudioPlaying && _wasAutomaticallySwitchedToOffline)) _youtubePlaybackIntended = false;
            if (root.TryGetProperty("duration", out var durationElement) && durationElement.TryGetDouble(out var durationValue))
            {
                _playerDurationSeconds = durationValue;
                var observedId = root.TryGetProperty("videoUrl", out var observedUrl) && observedUrl.ValueKind == JsonValueKind.String
                    ? YouTubeLink.TryGetVideoId(observedUrl.GetString()) : null;
                RememberObservedQueueDuration(_liveObservedDurations, _currentVideo?.VideoId, observedId,
                    durationValue, _isLocalAudioPlaying, _pendingOnlineResume);
                if (durationValue > 0)
                    _ = TryApplyCurrentValidatedProfileWhenDurationKnownAsync();
            }
            ObserveLiveClockShadow(seconds, state);
            LogSurfaceInput389(state,seconds);
            _ = ObserveSurface389(state,seconds);
            TickLiveAutoProjectionP35(state,seconds);
            if (state != _lastPlayerState)
            {
                _lastPlayerState = state;
                if (state == 1 && _autoSyncPending)
                {
                    _autoSyncPending = false;
                    Dispatcher.BeginInvoke(new Action(async () =>
                    {
                        try { await StartAutoRecognitionAsync(); }
                        catch (Exception ex) { StatusText.Text = "Não foi possível iniciar a sincronização automática: " + ex.Message; }
                    }));
                }
                if (state == 1) Dispatcher.Invoke(() => StatusText.Text = !_playerReady ? "YouTube tocando; aguardando confirmação do player." : _cues.Count > 0 ? "YouTube tocando. Sincronização de letras ativa." : "YouTube tocando. Nenhuma letra sincronizada foi carregada.");
                else if (state == 2) Dispatcher.Invoke(() => StatusText.Text = "YouTube pausado.");
                else if (state == 3) Dispatcher.Invoke(() => StatusText.Text = "YouTube em buffering...");
                else if (state == 0) Dispatcher.Invoke(() =>
                {
                    var firstEnd = !_playbackEnded;
                    EndPlayback("Reprodução do YouTube finalizada. Projeção encerrada automaticamente.");
                    if (firstEnd) MaybeAutoAdvance();
                });
            }
            ObserveYouTubeLab("time", seconds, state);
            if (state != 1 || _manualProjectionMode || _automaticLyricsActive) return;
            UpdateHolyricsWordSlide(seconds);
            if (_cues.Count == 0) return;
            var cueIndex = FindActiveCue(seconds);
            if (cueIndex == _lastAutomaticCue) return;
            _lastAutomaticCue = cueIndex;
            PublishCueBlock(cueIndex);
            ObserveLiveClockProjectionShadow(seconds, cueIndex);
            ObserveYouTubeLab("projection", seconds, state);
        }
        catch (JsonException) { }
        catch (InvalidOperationException) { }
    }

    private void QueueHolyricsUpdate(string text, long previewTimestamp = 0)
    {
        if (EffectiveLyricsHoldBlocksProjectionP35 || !_holyricsEnabled) return;
        if (_holyricsWordSlidesPreparing) return;
        if (_holyricsWordSlidesActive)
        {
            if (!_manualProjectionMode &&
                string.Equals(_holyricsWordSlidesVideoId, _currentVideo?.VideoId ?? "", StringComparison.Ordinal))
                return;
            _holyricsWordSlidesActive = false;
            _holyricsWordSlideSequence = null;
            _holyricsWordSlidesVideoId = "";
            _holyricsWordSlidesCueKey = "";
            _lastHolyricsWordSlideIndex = -1;
        }
        var startTs = previewTimestamp > 0 ? previewTimestamp : System.Diagnostics.Stopwatch.GetTimestamp();
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                var sendTs = System.Diagnostics.Stopwatch.GetTimestamp();
                var ackMs = await _holyrics.ShowTextAsync(text);
                var doneTs = System.Diagnostics.Stopwatch.GetTimestamp();
                double previewToSendMs = System.Diagnostics.Stopwatch.GetElapsedTime(startTs, sendTs).TotalMilliseconds;
                double totalLagMs = System.Diagnostics.Stopwatch.GetElapsedTime(startTs, doneTs).TotalMilliseconds;
                AppLog.Info($"V438-P35 [HolyricsTiming] preview_to_send_ms={previewToSendMs:F0} holyrics_ack_ms={ackMs:F0} total_lag_ms={totalLagMs:F0} chars={text.Length}");
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
        }
    }

    private Task QueueHolyricsCloseProjectionAsync()
    {
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                await _holyrics.CloseProjectionAsync();
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            return _holyricsSendQueue;
        }
    }

    private Task QueueHolyricsCloseQuickAsync()
    {
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                await _holyrics.CloseQuickPresentationAsync(() => version != Interlocked.Read(ref _holyricsUpdateVersion));
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
            return _holyricsSendQueue;
        }
    }

    private async Task ObserveHolyricsQueueAsync(Task queuedSend)
    {
        try { await queuedSend; }
        catch (Exception ex)
        {
            if (HolyricsClient.IsBenignNoPresentationMessage(ex.Message)) return;
            Dispatcher.BeginInvoke(new Action(() =>
                StatusText.Text = "Falha ao enviar a letra ao Holyrics: " + ex.Message));
        }
    }


    private async void HolyricsEnabled_Changed(object sender, RoutedEventArgs e)
    {
        if (_loadingPreferences || HolyricsEnabledBox is null) return;
        var enabled = HolyricsEnabledBox.IsChecked == true;
        if (_holyricsEnabled == enabled) return;
        _holyricsEnabled = enabled;
        Interlocked.Increment(ref _holyricsUpdateVersion);
        SaveHolyricsEnabledPreference(enabled);

        if (!enabled)
        {
            try
            {
                if (_holyrics.IsConfigured)
                    await QueueHolyricsCloseQuickAsync();
                StatusText.Text = "Integração Holyrics desativada. A apresentação rápida foi fechada; o programa Holyrics continua aberto.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Integração desativada, mas o fechamento não foi confirmado: " + ex.Message;
            }
            return;
        }

        StatusText.Text = "Integração Holyrics ativada.";
        if (!string.IsNullOrWhiteSpace(_currentProjectedLyric))
            QueueHolyricsUpdate(_currentProjectedLyric);
    }

    private void SaveHolyricsEnabledPreference(bool enabled)
    {
        try
        {
            var current = File.Exists(_preferencesFile)
                ? JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile)) ?? new()
                : new ProjectionPreferences();
            current.HolyricsEnabled = enabled;
            Directory.CreateDirectory(Path.GetDirectoryName(_preferencesFile)!);
            var temp = _preferencesFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, _preferencesFile, true);
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível salvar o estado do Holyrics: " + ex.Message; }
    }

    private async void HolyricsSettings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new HolyricsSettingsWindow(_holyrics) { Owner = this };
        dialog.ShowDialog();
        if (dialog.Saved) StatusText.Text = "Configuração do Holyrics salva. A conexão foi testada.";
    }

    private void LineCount_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LineCountBox?.SelectedItem is not ComboBoxItem item ||
            !int.TryParse(item.Content?.ToString(), out var count)) return;
        _maxProjectionLines = Math.Clamp(count, 1, 10);
        _projection?.SetMaxLines(_maxProjectionLines);
        if (!_loadingPreferences) SavePreferences(count);
        RefreshCurrentProjectionBlock();
    }

    private void LoadPreferences()
    {
        try
        {
            if (!File.Exists(_preferencesFile)) return;
            var preferences = JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile));
            if (preferences is null) return;
            _loadingPreferences = true;
            _holyricsEnabled = preferences.HolyricsEnabled ?? true;
            _geminiAutoSyncEnabled = preferences.GeminiAutoSyncEnabled ?? true;
            _selectedProjectionBackgroundPath = preferences.ProjectionBackgroundPath;
            HolyricsEnabledBox.IsChecked = _holyricsEnabled;
            _autoAdvance = preferences.AutoAdvance ?? false;
            AutoAdvanceBox.IsChecked = _autoAdvance;
            _maxProjectionLines = Math.Clamp(preferences.MaxLines ?? 4, 1, 10);
            SelectComboItem(LineCountBox, _maxProjectionLines.ToString(CultureInfo.InvariantCulture));
            _nextVideoUrl = YouTubeLink.TryGetVideoId(preferences.NextVideoUrl) is { } queuedId
                ? "https://www.youtube.com/watch?v=" + queuedId : null;
            _nextOfflineVideo = !string.IsNullOrWhiteSpace(preferences.NextOfflinePath)
                ? _library.SelectMany(folder => folder.Videos).FirstOrDefault(video => video.IsOffline &&
                    string.Equals(video.LocalPath, preferences.NextOfflinePath, StringComparison.OrdinalIgnoreCase))
                : null;
            if (_nextOfflineVideo is not null) _nextVideoUrl = null;
            if (YouTubeLink.TryGetVideoId(_nextVideoUrl) is { } restoredId)
                _nextHint = (restoredId, preferences.NextLabel ?? "");
            _queue.Clear();
            _queueRecovery.Clear();
            void RestoreEntries(IEnumerable<SavedNextQueueEntry>? entries, List<(string VideoId, string Label)> target, bool excludePrepared)
            {
                foreach (var entry in entries ?? Array.Empty<SavedNextQueueEntry>())
                {
                    if (entry is null || string.IsNullOrWhiteSpace(entry.VideoId) ||
                        YouTubeLink.TryGetVideoId("https://www.youtube.com/watch?v=" + entry.VideoId) != entry.VideoId ||
                        target.Any(item => item.VideoId == entry.VideoId) ||
                        (excludePrepared && (entry.VideoId == YouTubeLink.TryGetVideoId(_nextVideoUrl) || entry.VideoId == _nextOfflineVideo?.VideoId))) continue;
                    if (target.Count >= NextQueueCapacity) break;
                    target.Add((entry.VideoId, entry.Label ?? ""));
                }
            }
            RestoreEntries(preferences.NextQueue, _queue, true);
            RestoreEntries(preferences.NextRecovery, _queueRecovery, false);
            if (!HasPreparedNext && _queue.Count > 0) PromoteQueue();
            PlayNextButton.IsEnabled = HasPreparedNext;
            NextTrackText.Text = HasPreparedNext ? "Próxima faixa recuperada da sessão anterior." : "Pesquise e prepare a próxima música.";
            RefreshNextQueueButton();
            _loadingPreferences = false;
        }
        catch
        {
            _loadingPreferences = false;
            StatusText.Text = "Preferências não puderam ser carregadas; usando o padrão.";
        }
    }

    private static void SelectComboItem(System.Windows.Controls.ComboBox combo, string value)
    {
        foreach (var candidate in combo.Items.OfType<ComboBoxItem>())
            if (string.Equals(candidate.Content?.ToString(), value, StringComparison.OrdinalIgnoreCase))
            { combo.SelectedItem = candidate; return; }
    }

    private void SaveGeminiAutoSyncPreference(bool enabled)
    {
        try
        {
            var current = File.Exists(_preferencesFile)
                ? JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile)) ?? new()
                : new ProjectionPreferences();
            current.GeminiAutoSyncEnabled = enabled;
            Directory.CreateDirectory(Path.GetDirectoryName(_preferencesFile)!);
            var temp = _preferencesFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, _preferencesFile, true);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível salvar a preferência de IA automática: " + ex.Message;
        }
    }

    private void SavePreferences(int? maxLines)
    {
        try
        {
            var current = File.Exists(_preferencesFile)
                ? JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile)) ?? new()
                : new ProjectionPreferences();
            if (maxLines is not null) current.MaxLines = maxLines;
            var directory = Path.GetDirectoryName(_preferencesFile)!;
            Directory.CreateDirectory(directory);
            var temp = _preferencesFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, _preferencesFile, true);
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível salvar as preferências: " + ex.Message; }
    }

    private sealed class ProjectionPreferences
    {
        public int? MaxLines { get; set; } = 4;
        public bool? HolyricsEnabled { get; set; } = true;
        public string? ProjectionBackgroundPath { get; set; }
        public string? NextVideoUrl { get; set; }
        public string? NextOfflinePath { get; set; }
        public string? NextLabel { get; set; }
        public List<SavedNextQueueEntry>? NextQueue { get; set; }
        public List<SavedNextQueueEntry>? NextRecovery { get; set; }
        public bool? AutoAdvance { get; set; }
        public bool? GeminiAutoSyncEnabled { get; set; } = true;
    }

    private bool SaveNextVideoPreference()
    {
        try
        {
            var current = File.Exists(_preferencesFile)
                ? JsonSerializer.Deserialize<ProjectionPreferences>(File.ReadAllText(_preferencesFile)) ?? new()
                : new ProjectionPreferences();
            current.NextVideoUrl = _nextVideoUrl ?? (_nextOfflineVideo is { } offline && YouTubeLink.TryGetVideoId(offline.Url) is { } onlineId ? "https://www.youtube.com/watch?v=" + onlineId : null);
            current.NextOfflinePath = _nextOfflineVideo?.LocalPath;
            current.NextLabel = _nextHint is { } hint && hint.VideoId == YouTubeLink.TryGetVideoId(_nextVideoUrl) ? hint.Label : null;
            current.NextQueue = _queue.Select(item => new SavedNextQueueEntry(item.VideoId, item.Label)).ToList();
            current.NextRecovery = _queueRecovery.Select(item => new SavedNextQueueEntry(item.VideoId, item.Label)).ToList();
            var directory = Path.GetDirectoryName(_preferencesFile)!;
            Directory.CreateDirectory(directory);
            var temp = _preferencesFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, _preferencesFile, true);
            RefreshNextQueueButton();
            return true;
        }
        catch (Exception ex)
        {
            StatusText.Text = "A próxima música não pôde ser salva: " + ex.Message;
            return false;
        }
    }

    private async void ExitProjection_Click(object sender, RoutedEventArgs e)
    {
        NotifyManualControlOverrideP35("exit_projection");
        _resumeMusicProjectionAfterEnd = false;
        // A saída local nunca depende de o Holyrics estar conectado ou responder.
        try
        {
            if (_projection is { IsVisible: true }) _projection.Close();
            LocalProjectionToggleButton.Content = "Abrir projeção própria";
            await QueueHolyricsCloseProjectionAsync();
            StatusText.Text = "Projeção própria e apresentação do Holyrics encerradas. O Lyravoxen permanece aberto.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Projeção própria encerrada. O Holyrics não confirmou o fechamento: " + ex.Message;
        }
    }

    private AdaptivePhraseClock? _validatedPhrases;
    private LibraryVideo? _phraseOwner;
    private string? _phraseSession, _phraseSource, _phraseLyrics;
    private bool _phraseIsLocal;
    private void BindAdaptiveProfile(IReadOnlyList<WordCue> words)
    {
        _validatedPhrases = AdaptivePhraseClock.FromValidated(_cues,words);
        _phraseOwner = _currentVideo;
        _phraseSession = _playerSessionId;
        _phraseSource = _currentVideo?.VideoId;
        _phraseLyrics = _currentVideo?.FullLyrics;
        _phraseIsLocal = _isLocalAudioPlaying;
        if (_validatedPhrases!=null) _lastAutomaticCue = -2;
    }
    private AdaptivePhraseClock? ActivePhrases =>
        _currentVideo!=null && ReferenceEquals(_phraseOwner,_currentVideo) &&
        _phraseSource==_currentVideo.VideoId && _phraseSession==_playerSessionId &&
        _phraseIsLocal==_isLocalAudioPlaying && _phraseLyrics==_currentVideo.FullLyrics &&
        !_lyricsEditorHasUnsavedChanges && !SavedLyricsOptOutActiveForCurrentVideo
        ? _validatedPhrases : null;

    private int FindActiveCue(double playbackSeconds)
    {
        // A busca binária não guarda estado: funciona também após seek para trás.
        // Em blocos fixos sem mapa palavra-a-palavra, usa virada adaptativa que respeita
        // o ritmo da última linha do bloco antes de antecipar a próxima página.
        if (EffectiveLyricsHoldBlocksProjectionP35) return -1;
        var activePhrases = ActivePhrases;
        if (activePhrases is not null)
            return AdaptivePhraseClock.Active(_cues, playbackSeconds, activePhrases, ProjectionLeadSeconds);
        double holyricsLatency = (_holyricsEnabled && _holyrics.IsConfigured && !_manualProjectionMode)
            ? Math.Clamp(_holyrics.SmoothedShowTextLatencySeconds, 0.0, 0.60)
            : 0.0;
        return LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(
            _cues, playbackSeconds, _maxProjectionLines, holyricsLatencySeconds: holyricsLatency);
    }

    private void PublishProjectionOnly(string text)
    {
        var safeText = EffectiveLyricsHoldBlocksProjectionP35 ? "" : text ?? "";
        _currentProjectedLyric = safeText;
        if (ProjectionPreviewText is not null)
            ProjectionPreviewText.Text = string.IsNullOrWhiteSpace(safeText) ? "Aguardando a próxima frase..." : safeText;
        if (_projection is { IsVisible: true }) _projection.ShowLyric(safeText);
        var activeIndex = _manualProjectionMode ? _manualCueIndex : _lastAutomaticCue;
        if (NextProjectionPreviewText is not null)
        {
            if (!EffectiveLyricsHoldBlocksProjectionP35 && activeIndex >= 0 && activeIndex < _cues.Count)
            {
                var (_, _, nextPage) = LiveAutoProjectionEngine.BuildFixedPageBlock(
                    _cues.Select(c => c.Text ?? "").ToArray(), activeIndex, _maxProjectionLines);
                NextProjectionPreviewText.Text = "Próxima: " + nextPage;
            }
            else
            {
                NextProjectionPreviewText.Text = "Próxima: —";
            }
        }
    }

    private void PublishCueBlock(int activeCueIndex)
    {
        var block = _manualProjectionMode
            ? CueTimeline.BuildProjectionBlock(_cues, activeCueIndex, _maxProjectionLines)
            : AdaptivePhraseClock.Page(_cues, activeCueIndex, _maxProjectionLines, ActivePhrases);
        if (!_manualProjectionMode && string.IsNullOrWhiteSpace(block))
        {
            PublishProjectionOnly("");
            ClearHolyricsWordSlides();
            if (_holyricsEnabled && _holyrics.IsConfigured)
                _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
            return;
        }
        // Moving between lines inside the same fixed page must NOT re-emit a shifted/redundant block.
        if (!_manualProjectionMode &&
            !string.IsNullOrWhiteSpace(block) &&
            string.Equals(block, _currentProjectedLyric, StringComparison.Ordinal))
        {
            return;
        }
        PublishLyric(block);
    }

    private void RefreshCurrentProjectionBlock()
    {
        if (_cues.Count == 0) return;
        var activeIndex = _manualProjectionMode ? _manualCueIndex : FindActiveCue(GetPlaybackSeconds());
        if (activeIndex < 0)
        {
            if (!_manualProjectionMode && !_manualDraftProjectionActive && !_automaticLyricsActive)
            {
                _lastAutomaticCue = -1;
                PublishCueBlock(-1);
            }
            return;
        }
        _lastAutomaticCue = activeIndex;
        PublishCueBlock(activeIndex);
    }

    private void PublishLyric(string text)
    {
        if (_resumeMusicProjectionAfterEnd && !_playbackEnded && !EffectiveLyricsHoldBlocksProjectionP35 &&
            !string.IsNullOrWhiteSpace(text))
        {
            _resumeMusicProjectionAfterEnd = false;
            if (_projection is null || !_projection.IsVisible)
            {
                try
                {
                    EnsureProjectionWindow(activate: false, initializeLyric: false);
                    LocalProjectionToggleButton.Content = "Fechar projeção própria";
                }
                catch (Exception ex) { AppLog.Error("Não foi possível retomar a janela de projeção musical.", ex); }
            }
        }
        var previewTs = System.Diagnostics.Stopwatch.GetTimestamp();
        PublishProjectionOnly(text);
        if (!string.IsNullOrWhiteSpace(text))
            QueueHolyricsUpdate(text, previewTs);
    }

    private async void MarkCueAtCurrentTime_Click(object sender, RoutedEventArgs e)
    {
        var lyric = LyricTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(lyric))
        {
            StatusText.Text = "Digite uma frase ou selecione uma linha antes de marcar.";
            return;
        }

        try
        {
            double currentSeconds;
            if (_isLocalAudioPlaying)
                currentSeconds = LocalAudioPlayer.Position.TotalSeconds;
            else
            {
                var encoded = await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
                    "typeof player !== 'undefined' && player && typeof player.getCurrentTime === 'function' ? player.getCurrentTime() : null");
                if (!double.TryParse(encoded, NumberStyles.Float, CultureInfo.InvariantCulture, out currentSeconds) || currentSeconds < 0)
                {
                    StatusText.Text = "O player ainda não informou o tempo atual. Inicie a música e tente novamente.";
                    return;
                }
            }

            var cueSeconds = Math.Max(0, currentSeconds);
            if (_manualDraftCues.Count > 0 && cueSeconds <= _manualDraftCues[^1].Seconds)
            {
                StatusText.Text = "O tempo atual precisa ser posterior à última frase marcada. Retome a música e marque novamente.";
                return;
            }

            var addedCue = new LyricCue { Seconds = cueSeconds, Text = lyric, IsManual = true };
            _manualDraftCues.Add(addedCue);
            _manualDraftCuesPendingSave = true;
            _manualDraftProjectionActive = true;
            var normalizedLine = NormalizeMusicText(lyric);
            var matchingCard = _lyricsEditorCards.FirstOrDefault(card => !card.Seconds.HasValue &&
                card.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Any(line => NormalizeMusicText(line) == normalizedLine));
            if (matchingCard is not null)
            {
                matchingCard.Seconds = cueSeconds;
                matchingCard.Confidence = 1.0;
                matchingCard.NeedsReview = false;
                matchingCard.IsManual = true;
            }
            SetLyricsEditorDirty($"Marcação adicionada em {cueSeconds:0.00}s. A sincronização está no rascunho.");

            var draftBlock = CueTimeline.BuildProjectionBlock(_manualDraftCues, _manualDraftCues.Count - 1, _maxProjectionLines);
            PublishLyric(draftBlock);

            SecondsBox.Text = cueSeconds.ToString("0.00", CultureInfo.InvariantCulture);
            _manualDraftIndex++;
            if (_manualDraftActive && _manualDraftIndex < _manualDraftLines.Count)
            {
                LyricTextBox.Text = _manualDraftLines[_manualDraftIndex];
                ManualCurrentLineText.Text = _manualDraftLines[_manualDraftIndex];
                NextProjectionPreviewText.Text = "Próxima: " + _manualDraftLines[_manualDraftIndex];
                ManualSyncProgressText.Text = $"Sincronização ao vivo: frase {_manualDraftIndex + 1} de {_manualDraftLines.Count}. Última marcação: {cueSeconds:0.00}s.";
                StatusText.Text = $"Frase {_manualDraftIndex} marcada em {cueSeconds:0.00}s. Próxima frase pronta.";
            }
            else
            {
                _manualDraftActive = false;
                LyricTextBox.Clear();
                ManualCurrentLineText.Text = "Sincronização concluída no rascunho. Clique em Salvar cadastro para gravar.";
                ManualSyncProgressText.Text = $"{_manualDraftCues.Count} frases preparadas. A biblioteca ainda não foi alterada.";
                NextProjectionPreviewText.Text = "Próxima: —";
                StatusText.Text = $"Sincronização preparada com {_manualDraftCues.Count} frases. A música continuou no mesmo ponto; clique em Salvar cadastro para gravar.";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível marcar a frase: " + ex.Message;
        }
    }

    private async Task ClearHolyricsForLiveDraftAsync()
    {
        try { await QueueHolyricsCloseQuickAsync(); }
        catch (Exception ex)
        {
            Dispatcher.BeginInvoke(new Action(() =>
                StatusText.Text = "Sincronização iniciada, mas não foi possível limpar a projeção anterior: " + ex.Message));
        }
    }

    private void AddCue_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(SecondsBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) || seconds < 0 || string.IsNullOrWhiteSpace(LyricTextBox.Text))
        {
            System.Windows.MessageBox.Show("Informe o tempo em segundos (ex.: 12.5) e o texto da frase.", "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;
        _cues.Add(new LyricCue { Seconds = seconds, Text = LyricTextBox.Text.Trim(), IsManual = true });
        _cues.Sort((a, b) => a.Seconds.CompareTo(b.Seconds));
        RefreshCueList();
        LyricTextBox.Clear();
        _lastAutomaticCue = -1;
        StageLegacyCueChanges($"Frase adicionada em {seconds:0.0}s. Alteração pendente de Salvar cadastro.");
    }

    private void ImportLyrics_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null)
        {
            System.Windows.MessageBox.Show("Carregue primeiro um vídeo do YouTube ou selecione uma música offline.", "Importar letra", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;

        using var dialog = new System.Windows.Forms.OpenFileDialog
        {
            Title = "Selecione uma letra com marcações de tempo",
            Filter = "Letras sincronizadas (*.lrc;*.srt)|*.lrc;*.srt",
            Multiselect = false
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

        try
        {
            var content = File.ReadAllText(dialog.FileName);
            var imported = ParseTimedLyrics(content, Path.GetExtension(dialog.FileName));
            if (imported.Count == 0)
                throw new InvalidDataException("Não encontrei marcações de tempo válidas. Use um arquivo LRC ou SRT.");

            _manualDraftActive = false;
            _manualDraftLines.Clear();
            _manualDraftIndex = 0;
            _cues.Clear();
            _cues.AddRange(imported.OrderBy(cue => cue.Seconds));
            RefreshCueList();
            _lastAutomaticCue = -1;
            var importedLyrics = string.Join(Environment.NewLine, _cues.Select(cue => cue.Text));
            StageLegacyCueChanges(
                $"Letra importada: {_cues.Count} frases preparadas no rascunho. Clique em Salvar cadastro para gravar.",
                replacementLyrics: importedLyrics);
            StatusText.Text = $"Letra importada e preparada: {_cues.Count} frases. Ainda não foi gravada na biblioteca.";
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show("Não foi possível importar a letra: " + ex.Message, "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private static List<LyricCue> ParseTimedLyrics(string content, string extension)
    {
        var result = new List<LyricCue>();
        if (extension.Equals(".lrc", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var line in content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                var matches = Regex.Matches(line, @"\[(?<m>\d{1,2}):(?<s>\d{2})(?:[.:](?<f>\d{1,3}))?\]");
                if (matches.Count == 0) continue;
                var lyric = Regex.Replace(line, @"\[[^\]]+\]", "").Trim();
                if (string.IsNullOrWhiteSpace(lyric)) continue;
                foreach (Match match in matches)
                {
                    var minutes = int.Parse(match.Groups["m"].Value, CultureInfo.InvariantCulture);
                    var seconds = int.Parse(match.Groups["s"].Value, CultureInfo.InvariantCulture);
                    var fraction = match.Groups["f"].Success ? match.Groups["f"].Value.PadRight(3, '0') : "0";
                    var milliseconds = int.Parse(fraction, CultureInfo.InvariantCulture);
                    result.Add(new LyricCue { Seconds = minutes * 60 + seconds + milliseconds / 1000d, Text = lyric });
                }
            }
        }
        else if (extension.Equals(".srt", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var block in Regex.Split(content, @"\r?\n\s*\r?\n"))
            {
                var lines = block.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                var timeLine = lines.FirstOrDefault(line => line.Contains("-->", StringComparison.Ordinal));
                if (timeLine is null) continue;
                var match = Regex.Match(timeLine, @"(?<h>\d{2}):(?<m>\d{2}):(?<s>\d{2})[,.](?<f>\d{3})");
                if (!match.Success) continue;
                var textStart = Array.IndexOf(lines, timeLine) + 1;
                var lyric = string.Join(" ", lines.Skip(textStart)).Trim();
                if (string.IsNullOrWhiteSpace(lyric)) continue;
                var seconds = int.Parse(match.Groups["h"].Value, CultureInfo.InvariantCulture) * 3600
                    + int.Parse(match.Groups["m"].Value, CultureInfo.InvariantCulture) * 60
                    + int.Parse(match.Groups["s"].Value, CultureInfo.InvariantCulture)
                    + int.Parse(match.Groups["f"].Value, CultureInfo.InvariantCulture) / 1000d;
                result.Add(new LyricCue { Seconds = seconds, Text = lyric });
            }
        }
        return result;
    }

    private bool CanBeginLegacyCueEdit()
    {
        if (_currentVideo is null) return false;
        if (!_lyricsEditorHasUnsavedChanges || _legacyCueDraftPendingSave) return true;
        System.Windows.MessageBox.Show(this,
            "Há alterações não salvas no Cadastro de Letras. Salve ou descarte esse rascunho antes de editar pela lista antiga de frases.",
            "Cadastro de Letras — rascunho pendente",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private void StageLegacyCueChanges(string message, string? replacementLyrics = null)
    {
        if (_currentVideo is null) return;
        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is null) return;

        if (replacementLyrics is not null)
        {
            var wasLoading = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try { ManualLyricsBox.Text = replacementLyrics; }
            finally { _lyricsEditorLoadingDraft = wasLoading; }

            _lyricsStructureDraft = LyricsStructureAnalyzer.Analyze(replacementLyrics);
            _lyricsEditorDraft.Sections = CloneLyricsSections(_lyricsStructureDraft.Sections);
            _lyricsEditorDraft.ExecutionOrder = _lyricsStructureDraft.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
            {
                SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
                OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
                LineOrder = item.LineOrder.ToList()
            }).ToList();
        }

        _lyricsEditorDraft.TrackName = MusicTrackBox.Text.Trim();
        _lyricsEditorDraft.Artist = MusicArtistBox.Text.Trim();
        _lyricsEditorDraft.FullLyrics = ManualLyricsBox.Text.Trim();
        _lyricsEditorDraft.Cues = _cues.Select(CloneLyricCue).OrderBy(cue => cue.Seconds).ToList();
        _manualDraftCues.Clear();
        _manualDraftCues.AddRange(_cues.Select(CloneLyricCue));
        _manualDraftCuesPendingSave = _manualDraftCues.Count > 0;
        _manualDraftProjectionActive = false;
        _lyricsEditorCards.Clear();
        _lyricsEditorUndo.Clear();
        LyricsLineCardsList.SelectedIndex = -1;
        _legacyCueDraftPendingSave = false;
        SetLyricsEditorDirty(message);
        _legacyCueDraftPendingSave = true;
        LyricsEditorStatus.Text = message;
        UpdateLyricsSaveState();
    }

    private void CueList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue cue) return;
        SecondsBox.Text = cue.Seconds.ToString("0.00", CultureInfo.InvariantCulture);
        LyricTextBox.Text = cue.Text;
        StatusText.Text = $"Frase selecionada: {cue.Seconds:0.00}s. Use Editar, Atualizar ou Reproduzir para controlar a projeção.";
    }

    private void EditCue_Click(object sender, RoutedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue cue)
        {
            StatusText.Text = "Selecione uma frase na lista para editar.";
            return;
        }
        SecondsBox.Text = cue.Seconds.ToString("0.00", CultureInfo.InvariantCulture);
        LyricTextBox.Text = cue.Text;
        LyricTextBox.Focus();
        LyricTextBox.SelectAll();
    }

    private void UpdateCue_Click(object sender, RoutedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue selected ||
            !double.TryParse(SecondsBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ||
            seconds < 0 || string.IsNullOrWhiteSpace(LyricTextBox.Text))
        {
            StatusText.Text = "Selecione uma frase e informe um tempo e texto válidos.";
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;
        selected.Seconds = seconds;
        selected.Text = LyricTextBox.Text.Trim();
        selected.IsManual = true;
        _cues.Sort((a, b) => a.Seconds.CompareTo(b.Seconds));
        RefreshCueList(selected);
        StageLegacyCueChanges("Frase atualizada no rascunho. Clique em Salvar cadastro para gravar.");
        _lastAutomaticCue = -1;
        StatusText.Text = "Frase atualizada no rascunho; a biblioteca ainda não foi alterada.";
    }

    private void DeleteCue_Click(object sender, RoutedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue selected)
        {
            StatusText.Text = "Selecione uma frase para excluir.";
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;
        if (System.Windows.MessageBox.Show("Excluir esta frase sincronizada do rascunho?", "Lyravoxen", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        _cues.Remove(selected);
        RefreshCueList();
        StageLegacyCueChanges("Frase excluída do rascunho. Clique em Salvar cadastro para confirmar.");
        _lastAutomaticCue = -1;
        StatusText.Text = "Frase excluída do rascunho; a biblioteca ainda não foi alterada.";
    }

    private void MoveCue_Click(object sender, RoutedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue selected)
        {
            StatusText.Text = "Selecione uma frase para reordenar.";
            return;
        }
        var index = _cues.IndexOf(selected);
        var direction = (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Shift) != 0 ? 1 : -1;
        var target = index + direction;
        if (target < 0 || target >= _cues.Count)
        {
            StatusText.Text = direction < 0 ? "A frase já está no início." : "A frase já está no final.";
            return;
        }
        if (!CanBeginLegacyCueEdit()) return;
        var other = _cues[target];
        var temp = selected.Seconds;
        selected.Seconds = other.Seconds;
        other.Seconds = temp;
        _cues.Sort((a, b) => a.Seconds.CompareTo(b.Seconds));
        RefreshCueList(selected);
        StageLegacyCueChanges(direction < 0
            ? "Frase movida para cima no rascunho. Clique em Salvar cadastro para gravar."
            : "Frase movida para baixo no rascunho. Clique em Salvar cadastro para gravar.");
        _lastAutomaticCue = -1;
        StatusText.Text = direction < 0 ? "Frase movida para cima no rascunho." : "Frase movida para baixo no rascunho.";
    }

    private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        // A localização rápida consome Escape/Enter/setas antes dos atalhos globais da Bíblia.
        if (WorkspaceTabs.SelectedItem == BibleWorkspaceTab && HandleBibleQuickEntryKey(e)) return;

        // Esc limpa somente a projeção; não encerra a música nem fecha o Lyravoxen.
        if (e.Key == System.Windows.Input.Key.Escape)
        {
            PublishProjectionOnly("");
            _manualProjectionMode = false;
            SyncLyricsProjectionModeControl();
            _manualCueIndex = -1;
            _lastAutomaticCue = -1;
            if (_projection is { IsVisible: true }) _projection.ShowLyric("");
            if (_holyricsEnabled && _holyrics.IsConfigured)
                _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());
            StatusText.Text = "Projeção limpa. A reprodução continua; o aplicativo permanece aberto.";
            e.Handled = true;
            return;
        }

        // Voz (F4), confirmação da Bíblia e marcação por toque têm prioridade sobre os demais atalhos.
        if (HandleVoiceAndTapKeys(e)) return;

        // Tratar setas antes do TextBox interno invisível consumir os movimentos.
        if (WorkspaceTabs.SelectedItem == BibleWorkspaceTab && HandleBibleKeyboardNavigation(e)) return;

        // Não interceptar atalhos enquanto o operador digita ou navega no navegador incorporado.
        if (e.OriginalSource is System.Windows.Controls.TextBox or
            System.Windows.Controls.ComboBox or
            System.Windows.Controls.Primitives.TextBoxBase or
            Microsoft.Web.WebView2.Wpf.WebView2)
            return;

        if (ManualSyncTab.IsSelected)
        {
            switch (e.Key)
            {
                case System.Windows.Input.Key.F6:
                    NavigateLyricsEditorBlock(-1);
                    e.Handled = true;
                    return;
                case System.Windows.Input.Key.F7:
                    NavigateLyricsEditorBlock(1);
                    e.Handled = true;
                    return;
                case System.Windows.Input.Key.F8:
                    ProjectSelectedLyricsEditorCard();
                    e.Handled = true;
                    return;
                case System.Windows.Input.Key.F9:
                    ClearLyricsProjection_Click(this, new RoutedEventArgs());
                    e.Handled = true;
                    return;
            }
        }

        switch (e.Key)
        {
            case System.Windows.Input.Key.F6:
                NavigateCue(-1);
                e.Handled = true;
                break;
            case System.Windows.Input.Key.F7:
                NavigateCue(1);
                e.Handled = true;
                break;
            case System.Windows.Input.Key.F8:
                ProjectSelectedCue_Click(this, new RoutedEventArgs());
                e.Handled = true;
                break;
            case System.Windows.Input.Key.F9:
                ResumeAutomaticProjection_Click(this, new RoutedEventArgs());
                e.Handled = true;
                break;
        }
    }

    private void PreviousCue_Click(object sender, RoutedEventArgs e) => NavigateCue(-1);
    private void NextCue_Click(object sender, RoutedEventArgs e) => NavigateCue(1);

    private void NavigateCue(int direction)
    {
        NotifyManualControlOverrideP35("navigate_r1_r2");
        if (_cues.Count == 0) { StatusText.Text = "Nenhuma frase cadastrada."; return; }
        _manualProjectionMode = true;
        SyncLyricsProjectionModeControl();
        var current = _manualCueIndex >= 0
            ? _manualCueIndex
            : CueList.SelectedItem is LyricCue selected
                ? _cues.IndexOf(selected)
                : FindActiveCue(GetPlaybackSeconds());
        // Sem frase ativa ainda: "Próxima" começa na primeira; "Anterior" permanece na primeira.
        if (current < 0) current = direction > 0 ? -1 : 0;
        _manualCueIndex = Math.Clamp(current + direction, 0, _cues.Count - 1);
        CueList.SelectedItem = _cues[_manualCueIndex];
        ProjectSelectedCue_Click(this, new RoutedEventArgs());
    }

    private double GetPlaybackSeconds()
    {
        // Use o último relógio recebido pelo evento assíncrono do player.
        // Não bloquear a thread da interface aguardando JavaScript do WebView2.
        if (_isLocalAudioPlaying)
            return Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
        return Math.Max(0, _lastKnownPlaybackSeconds);
    }

    private void ProjectSelectedCue_Click(object sender, RoutedEventArgs e)
    {
        if (CueList.SelectedItem is not LyricCue cue) { StatusText.Text = "Selecione uma frase para projetar."; return; }
        NotifyManualControlOverrideP35("project_selected_cue");
        _manualProjectionMode = true;
        SyncLyricsProjectionModeControl();
        _manualCueIndex = _cues.IndexOf(cue);
        PublishCueBlock(_manualCueIndex);
        StatusText.Text = $"Projeção manual: frase {_manualCueIndex + 1} de {_cues.Count}. A sincronização automática está pausada até retomar o modo automático.";
    }

    private void ResumeAutomaticProjection_Click(object sender, RoutedEventArgs e)
    {
        _manualProjectionMode = false;
        ResumeAutoProjectionP35();
        SyncLyricsProjectionModeControl();
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        var currentIndex = FindActiveCue(GetPlaybackSeconds());
        _lastAutomaticCue = currentIndex;
        PublishCueBlock(currentIndex);
        StatusText.Text = "Modo automático retomado. A projeção foi alinhada à posição atual da música.";
    }

    private void RefreshCueList(LyricCue? selected = null)
    {
        CueList.ItemsSource = null;
        CueList.ItemsSource = _cues;
        if (selected is not null) CueList.SelectedItem = selected;
    }

    private void MusicMetadata_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null) return;
        SetLyricsEditorDirty("Título, autor ou intérprete alterado no rascunho. Clique em Salvar cadastro para gravar.");
    }

    private void UpdateCurrentHistoryMetadata()
    {
        if (_currentVideo is null) return;
        var item = _history.FirstOrDefault(entry => entry.VideoId == _currentVideo.VideoId);
        if (item is null) return;
        item.TrackName = MusicTrackBox.Text.Trim();
        item.Composer = MusicComposerBox.Text.Trim();
        item.Artist = MusicArtistBox.Text.Trim();
        item.LastUsed = DateTime.Now;
        _history.Sort((a, b) => b.LastUsed.CompareTo(a.LastUsed));
        SaveHistory();
        RefreshHistory();
    }

    private void SaveCurrentVideoMetadata()
    {
        if (_currentVideo is null || CurrentRecordingLyricsHeld) return;
        _currentVideo.TrackName = MusicTrackBox.Text.Trim();
        _currentVideo.Composer = MusicComposerBox.Text.Trim();
        _currentVideo.Artist = MusicArtistBox.Text.Trim();
        foreach (var saved in _library.SelectMany(folder => folder.Videos)
            .Where(item => item.IsOffline == _currentVideo.IsOffline &&
                (item.IsOffline
                    ? string.Equals(item.LocalPath, _currentVideo.LocalPath, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(item.VideoId, _currentVideo.VideoId, StringComparison.Ordinal))))
        {
            saved.Title = _currentVideo.Title;
            saved.TrackName = _currentVideo.TrackName;
            saved.Composer = _currentVideo.Composer;
            saved.CopyrightNotice = _currentVideo.CopyrightNotice;
            saved.CcliSongNumber = _currentVideo.CcliSongNumber;
            saved.Artist = _currentVideo.Artist;
            saved.Url = _currentVideo.Url;
            saved.FullLyrics = _currentVideo.FullLyrics;
            saved.TimelineAdjustments = CloneLyricsTimelineAdjustments(_currentVideo.TimelineAdjustments);
        }
        SaveLibrary();
        ArchiveCurrentLyrics();
        RefreshLibrarySongs();
    }

    private static List<LyricsSectionBlock> CloneLyricsSections(IEnumerable<LyricsSectionBlock>? sections) =>
        (sections ?? Enumerable.Empty<LyricsSectionBlock>()).Select(section => new LyricsSectionBlock
        {
            SectionId = section.SectionId, Label = section.Label, Kind = section.Kind,
            SourceIndex = section.SourceIndex, Lines = new List<string>(section.Lines),
            RepeatCount = section.RepeatCount, OccurrenceCount = section.OccurrenceCount,
            ExplicitlyLabeled = section.ExplicitlyLabeled, NeedsReview = section.NeedsReview
        }).ToList();

    private static List<LyricsExecutionOccurrence> CloneLyricsExecutionOrder(IEnumerable<LyricsExecutionOccurrence>? occurrences) =>
        (occurrences ?? Enumerable.Empty<LyricsExecutionOccurrence>()).Select(item => new LyricsExecutionOccurrence
        {
            SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
            OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
            LineOrder = new List<int>(item.LineOrder)
        }).ToList();

    private static List<LyricsTimelineAdjustment> CloneLyricsTimelineAdjustments(IEnumerable<LyricsTimelineAdjustment>? adjustments) =>
        (adjustments ?? Enumerable.Empty<LyricsTimelineAdjustment>()).Select(item => new LyricsTimelineAdjustment
        {
            SectionId = item.SectionId, OccurrenceIndex = item.OccurrenceIndex,
            SourceLineIndex = item.SourceLineIndex, AnchorOrderIndex = item.AnchorOrderIndex,
            DeltaSeconds = item.DeltaSeconds
        }).ToList();

    private void PersistCurrentCues() => TryPersistCurrentCues();

    private bool TryPersistCurrentCues()
    {
        if (_currentVideo is null || (CurrentRecordingLyricsHeld && !_savingHeldLyricsExplicitly)) return false;
        var rollback = new LyricsSaveRollback(_library, _currentVideo);
        string? addedFolderId = null;
        _currentVideo.TrackName = MusicTrackBox.Text.Trim();
        _currentVideo.Composer = MusicComposerBox.Text.Trim();
        _currentVideo.Artist = MusicArtistBox.Text.Trim();
        MarkLyricsRevision(_currentVideo);
        _currentVideo.Cues = _cues.Select(cue => CloneLyricCue(cue)).ToList();

        var savedItems = _library.SelectMany(folder => folder.Videos)
            .Where(item => item.IsOffline == _currentVideo.IsOffline &&
                (item.IsOffline
                    ? string.Equals(item.LocalPath, _currentVideo.LocalPath, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(item.VideoId, _currentVideo.VideoId, StringComparison.Ordinal)))
            .ToList();
        if (savedItems.Count == 0)
        {
            var folder = _library.FirstOrDefault(item =>
                string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
            if (folder is null)
            {
                folder = new LibraryFolder { Name = "Músicas sincronizadas" };
                _library.Add(folder);
                addedFolderId = folder.Id;
            }

            folder.Videos.Add(new LibraryVideo
            {
                VideoId = _currentVideo.VideoId,
                Title = _currentVideo.Title,
                TrackName = _currentVideo.TrackName,
                Composer = _currentVideo.Composer,
                CopyrightNotice = _currentVideo.CopyrightNotice,
                CcliSongNumber = _currentVideo.CcliSongNumber,
                Artist = _currentVideo.Artist,
                Url = _currentVideo.Url,
                IsOffline = _currentVideo.IsOffline,
                LocalPath = _currentVideo.LocalPath,
                Format = _currentVideo.Format,
                FullLyrics = _currentVideo.FullLyrics,
                SavedAt = DateTime.Now,
                Cues = _currentVideo.Cues.Select(cue => CloneLyricCue(cue)).ToList(),
                Sections = CloneLyricsSections(_currentVideo.Sections),
                ExecutionOrder = CloneLyricsExecutionOrder(_currentVideo.ExecutionOrder),
                TimelineAdjustments = CloneLyricsTimelineAdjustments(_currentVideo.TimelineAdjustments),
                LyricsRevision = _currentVideo.LyricsRevision,
                LyricsModifiedAtUtc = _currentVideo.LyricsModifiedAtUtc,
                LyricsModifiedByDevice = _currentVideo.LyricsModifiedByDevice
            });
        }
        else
        {
            foreach (var saved in savedItems)
            {
                saved.SavedAt = DateTime.Now;
                saved.Title = _currentVideo.Title;
                saved.TrackName = _currentVideo.TrackName;
                saved.Composer = _currentVideo.Composer;
                saved.CopyrightNotice = _currentVideo.CopyrightNotice;
                saved.CcliSongNumber = _currentVideo.CcliSongNumber;
                saved.Artist = _currentVideo.Artist;
                saved.Url = _currentVideo.Url;
                saved.FullLyrics = _currentVideo.FullLyrics;
                saved.Cues = _currentVideo.Cues.Select(cue => CloneLyricCue(cue)).ToList();
                saved.Sections = CloneLyricsSections(_currentVideo.Sections);
                saved.ExecutionOrder = CloneLyricsExecutionOrder(_currentVideo.ExecutionOrder);
                saved.TimelineAdjustments = CloneLyricsTimelineAdjustments(_currentVideo.TimelineAdjustments);
                saved.LyricsRevision = _currentVideo.LyricsRevision;
                saved.LyricsModifiedAtUtc = _currentVideo.LyricsModifiedAtUtc;
                saved.LyricsModifiedByDevice = _currentVideo.LyricsModifiedByDevice;
            }
        }
        // Save the recovery intent together with the actual library revision.
        var archiveIntent = _permanentLyrics?.PreparePendingWrite(_currentVideo);
        _currentVideo.PendingLyricsArchive = archiveIntent;
        if (!_currentVideo.IsOffline && !string.IsNullOrWhiteSpace(_currentVideo.VideoId))
            foreach (var record in _library.SelectMany(folder => folder.Videos).Where(record =>
                !record.IsOffline && string.Equals(record.VideoId, _currentVideo.VideoId, StringComparison.Ordinal)))
                record.PendingLyricsArchive = archiveIntent;
        var libraryPersisted = SaveLibrary();
        if (!libraryPersisted)
        {
            rollback.Restore(_library);
            return false;
        }
        UpdateCurrentHistoryMetadata();
        ArchiveCurrentLyrics();
        if (addedFolderId is not null) RefreshFolders(addedFolderId);
        else RefreshLibrarySongs();
        return true;
    }


    private void LoadLibrary()
    {
        var backupFile = _libraryFile + ".bak";
        var primaryLoaded = false;
        try
        {
            if (File.Exists(_libraryFile))
            {
                var primary = JsonSerializer.Deserialize<List<LibraryFolder>>(File.ReadAllText(_libraryFile))
                    ?? throw new InvalidDataException("Biblioteca vazia ou inválida.");
                _library.AddRange(primary);
                primaryLoaded = true;
            }
            else if (File.Exists(backupFile))
                _library.AddRange(JsonSerializer.Deserialize<List<LibraryFolder>>(File.ReadAllText(backupFile)) ?? new());
        }
        catch (Exception primaryException)
        {
            _library.Clear();
            AppLog.Error("A biblioteca principal não pôde ser carregada; tentando a cópia de segurança", primaryException);
            try
            {
                if (!File.Exists(backupFile)) throw;
                _library.AddRange(JsonSerializer.Deserialize<List<LibraryFolder>>(File.ReadAllText(backupFile)) ?? new());
                StatusText.Text = "A biblioteca principal apresentou erro; os dados foram recuperados da cópia de segurança.";
            }
            catch (Exception backupException)
            {
                _library.Clear();
                _libraryLoadFailed = true;
                AppLog.Error("A cópia de segurança da biblioteca também não pôde ser carregada; salvamento bloqueado para preservar os arquivos existentes", backupException);
                StatusText.Text = "Não foi possível ler a biblioteca nem sua cópia de segurança. Os arquivos originais foram preservados.";
            }
        }
        if (primaryLoaded) RecoverPendingLyricsArchives();
        CleanupExpiredOfflineCopies();
        RefreshFolders();
    }

    private void CleanupExpiredOfflineCopies()
    {
        var now = DateTime.Now;
        var changed = false;
        var expiredPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var video in _library.SelectMany(folder => folder.Videos)
                     .Where(video => video.IsOffline && video.OfflineExpiresAt.HasValue && video.OfflineExpiresAt.Value <= now))
        {
            if (!string.IsNullOrWhiteSpace(video.LocalPath)) expiredPaths.Add(video.LocalPath);
            video.LocalPath = null;
            video.OfflineExpiresAt = null;
            changed = true;
        }

        foreach (var request in _requests.Where(item => !string.IsNullOrWhiteSpace(item.OfflineLocalPath) &&
                     item.OfflineExpiresAt.HasValue && item.OfflineExpiresAt.Value <= now))
        {
            expiredPaths.Add(request.OfflineLocalPath);
            request.OfflineLocalPath = "";
            request.OfflineExpiresAt = null;
            request.OfflineFormat = "";
            changed = true;
        }

        // Só remove os bytes quando nenhum item da biblioteca ou pedido ainda referencia o mesmo arquivo.
        foreach (var path in expiredPaths)
        {
            var libraryReferences = _library.SelectMany(folder => folder.Videos)
                .Where(video => video.IsOffline).Select(video => video.LocalPath);
            var requestReferences = _requests
                .Where(request => !request.OfflineExpiresAt.HasValue || request.OfflineExpiresAt.Value > now)
                .Select(request => request.OfflineLocalPath);
            if (OfflineExpiryPolicy.CanDelete(path, libraryReferences, requestReferences))
            {
                try { if (File.Exists(path)) File.Delete(path); }
                catch (Exception ex) { AppLog.Error("Não foi possível remover uma cópia offline vencida", ex); }
            }
        }

        if (changed)
        {
            SaveLibrary();
            SongRequestStore.Save(_requests);
            RefreshRequestsWindow();
        }
    }

    private bool SaveLibrary()
    {
        if (!LibraryPersistenceSafetyPolicy.ShouldAllowSave(_libraryLoadFailed))
        {
            StatusText.Text = "A biblioteca não foi salva porque os arquivos existentes não puderam ser lidos. Recupere uma cópia válida antes de gravar.";
            return false;
        }
        try
        {
            var directory = Path.GetDirectoryName(_libraryFile)!;
            Directory.CreateDirectory(directory);
            var tempFile = _libraryFile + ".tmp";
            var backupFile = _libraryFile + ".bak";
            var json = JsonSerializer.Serialize(_library, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(tempFile, json);
            // Só substitui o arquivo principal depois que a nova versão foi gravada por completo.
            if (LibraryPersistenceSafetyPolicy.ShouldRotateBackup(
                File.Exists(_libraryFile), IsValidLibraryFile(_libraryFile)))
                File.Copy(_libraryFile, backupFile, true);
            File.Move(tempFile, _libraryFile, true);
            return true;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível salvar a biblioteca; o arquivo anterior foi preservado: " + ex.Message;
            AppLog.Error("Falha ao persistir a Biblioteca Offline", ex);
            return false;
        }
    }

    private static bool IsValidLibraryFile(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<List<LibraryFolder>>(File.ReadAllText(path)) is not null;
        }
        catch
        {
            return false;
        }
    }

    private void RefreshFolders(string? selectFolderId = null)
    {
        if (!IsInitialized) return;
        _librarySelectionChanging = true;
        LibraryFolderList.ItemsSource = null;
        LibraryFolderList.ItemsSource = _library;
        if (selectFolderId is not null)
            LibraryFolderList.SelectedItem = _library.FirstOrDefault(f => f.Id == selectFolderId);
        else if (LibraryFolderList.SelectedItem is null && _library.Count > 0)
            LibraryFolderList.SelectedIndex = 0;
        _librarySelectionChanging = false;
        RefreshLibrarySongs();
    }

    private void RefreshLibrarySongs()
    {
        if (!IsInitialized) return;
        var folder = LibraryFolderList.SelectedItem as LibraryFolder;
        var search = LibrarySearchBox?.Text?.Trim() ?? "";
        var songs = folder?.Videos ?? new List<LibraryVideo>();
        var filtered = string.IsNullOrWhiteSpace(search)
            ? songs
            : songs.Where(v =>
                v.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                v.TrackName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                v.Artist.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                v.Composer.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        if (_selectedLibraryVideo is not null && !filtered.Contains(_selectedLibraryVideo))
            _selectedLibraryVideo = null;
        _librarySelectionChanging = true;
        LibrarySongList.ItemsSource = null;
        LibrarySongList.ItemsSource = filtered;
        _librarySelectionChanging = false;
    }

    private void LibraryFolder_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_librarySelectionChanging) return;
        _selectedLibraryVideo = null;
        // A busca pertence à pasta anterior; não deixe o filtro esconder as faixas da nova coleção.
        if (LibrarySearchBox is not null) LibrarySearchBox.Clear();
        RefreshLibrarySongs();
    }
    private void LibrarySearch_TextChanged(object sender, TextChangedEventArgs e) => RefreshLibrarySongs();
    private void LibrarySearch_Click(object sender, RoutedEventArgs e) => RefreshLibrarySongs();

    private void CreateFolder_Click(object sender, RoutedEventArgs e)
    {
        var name = PromptForText("Criar pasta", "Nome da nova pasta:");
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_library.Any(f => string.Equals(f.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            System.Windows.MessageBox.Show("Já existe uma pasta com esse nome.", "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var folder = new LibraryFolder { Name = name.Trim() };
        _library.Add(folder);
        if (!SaveLibrary()) { _library.Remove(folder); return; }
        RefreshFolders(folder.Id);
        StatusText.Text = "Pasta criada: " + folder.Name;
    }

    private void RenameFolder_Click(object sender, RoutedEventArgs e)
    {
        if (LibraryFolderList.SelectedItem is not LibraryFolder folder) return;
        var name = PromptForText("Renomear pasta", "Novo nome:", folder.Name);
        if (string.IsNullOrWhiteSpace(name)) return;
        name = name.Trim();
        if (_library.Any(other => other.Id != folder.Id && string.Equals(other.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            System.Windows.MessageBox.Show(this, "Já existe uma pasta com esse nome.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var previous = folder.Name;
        folder.Name = name;
        if (!SaveLibrary()) { folder.Name = previous; return; }
        RefreshFolders(folder.Id);
        StatusText.Text = "Pasta renomeada: " + folder.Name;
    }

    private LibraryFolder? ChooseLibraryFolder(string title = "Escolher pasta da Biblioteca")
    {
        if (_library.Count == 0)
        {
            var name = PromptForText("Criar pasta", "Ainda não existe nenhuma pasta. Digite o nome da pasta:");
            if (string.IsNullOrWhiteSpace(name)) return null;
            var created = new LibraryFolder { Name = name.Trim() };
            _library.Add(created);
            if (!SaveLibrary()) { _library.Remove(created); return null; }
            RefreshFolders(created.Id);
            return created;
        }

        var combo = new System.Windows.Controls.ComboBox
        {
            ItemsSource = _library,
            DisplayMemberPath = "Name",
            SelectedIndex = 0,
            MinWidth = 300,
            Margin = new Thickness(0, 8, 0, 12)
        };
        var add = new System.Windows.Controls.Button { Content = "＋ Criar nova pasta", Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(10, 6, 10, 6) };
        var choose = new System.Windows.Controls.Button { Content = "Usar pasta selecionada", Padding = new Thickness(10, 6, 10, 6), MinWidth = 150 };
        var cancel = new System.Windows.Controls.Button { Content = "Cancelar", Padding = new Thickness(10, 6, 10, 6) };
        var buttons = new System.Windows.Controls.WrapPanel { HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        buttons.Children.Add(add); buttons.Children.Add(cancel); buttons.Children.Add(choose);
        var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new System.Windows.Controls.TextBlock { Text = "Selecione a pasta onde a música deve ficar.", Foreground = Hex("#F2F6F8"), TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(combo); panel.Children.Add(buttons);
        var dialog = new Window { Title = title, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner, SizeToContent = SizeToContent.WidthAndHeight, MinWidth = 390, Background = Hex("#071A32"), Content = panel };
        LibraryFolder? result = null;
        choose.Click += (_, _) => { result = combo.SelectedItem as LibraryFolder; dialog.DialogResult = result is not null; };
        cancel.Click += (_, _) => dialog.DialogResult = false;
        add.Click += (_, _) =>
        {
            var name = PromptForText("Criar pasta", "Nome da nova pasta:");
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            if (_library.Any(folder => string.Equals(folder.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                System.Windows.MessageBox.Show(dialog, "Já existe uma pasta com esse nome.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var created = new LibraryFolder { Name = name };
            _library.Add(created);
            if (!SaveLibrary()) { _library.Remove(created); return; }
            combo.ItemsSource = null; combo.ItemsSource = _library; combo.SelectedItem = created;
            RefreshFolders(created.Id);
        };
        dialog.ShowDialog();
        return result;
    }

    private void MoveLibrarySong_Click(object sender, RoutedEventArgs e)
    {
        var video = _selectedLibraryVideo;
        var source = LibraryFolderList.SelectedItem as LibraryFolder;
        if (video is null || source is null)
        {
            System.Windows.MessageBox.Show(this, "Selecione uma música da lista primeiro.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var target = ChooseLibraryFolder("Mover música para outra pasta");
        if (target is null || target.Id == source.Id) return;
        source.Videos.Remove(video);
        var duplicate = target.Videos.Any(item => video.IsOffline
            ? item.IsOffline && string.Equals(item.LocalPath, video.LocalPath, StringComparison.OrdinalIgnoreCase)
            : !item.IsOffline && string.Equals(item.VideoId, video.VideoId, StringComparison.Ordinal));
        if (!duplicate) target.Videos.Add(video);
        if (!SaveLibrary())
        {
            if (!source.Videos.Contains(video)) source.Videos.Add(video);
            return;
        }
        _selectedLibraryVideo = null;
        RefreshFolders(target.Id);
        StatusText.Text = duplicate ? "A música já existia na pasta de destino; o item duplicado foi removido da pasta anterior." : "Música movida para: " + target.Name;
    }

    private void RemoveLibrarySong_Click(object sender, RoutedEventArgs e)
    {
        var video = _selectedLibraryVideo;
        var folder = LibraryFolderList.SelectedItem as LibraryFolder;
        if (video is null || folder is null) return;
        var result = System.Windows.MessageBox.Show(this, "Remover esta música somente desta pasta? O arquivo de áudio não será apagado.", "Biblioteca", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes) return;
        folder.Videos.Remove(video);
        if (!SaveLibrary()) { folder.Videos.Add(video); return; }
        _selectedLibraryVideo = null;
        RefreshFolders(folder.Id);
        StatusText.Text = "Música removida desta pasta. O arquivo original foi preservado.";
    }

    private void DeleteFolder_Click(object sender, RoutedEventArgs e)
    {
        if (LibraryFolderList.SelectedItem is not LibraryFolder folder) return;
        var result = System.Windows.MessageBox.Show(
            $"Excluir a pasta '{folder.Name}' e os atalhos de vídeos guardados nela? Os vídeos originais não serão apagados.",
            "Confirmar exclusão", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;
        _library.Remove(folder);
        if (!SaveLibrary()) { _library.Add(folder); return; }
        RefreshFolders();
    }

    private void AddCurrentVideoToFolder_Click(object sender, RoutedEventArgs e)
    {
        if (LibraryFolderList.SelectedItem is not LibraryFolder folder)
        {
            System.Windows.MessageBox.Show("Crie ou selecione uma pasta primeiro.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_currentVideo is null)
        {
            System.Windows.MessageBox.Show("Carregue um vídeo do YouTube antes de adicioná-lo à pasta.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var video = folder.Videos.FirstOrDefault(v => _currentVideo.IsOffline
            ? v.IsOffline && string.Equals(v.LocalPath, _currentVideo.LocalPath, StringComparison.OrdinalIgnoreCase)
            : !v.IsOffline && string.Equals(v.VideoId, _currentVideo.VideoId, StringComparison.Ordinal));
        if (video is null)
        {
            video = new LibraryVideo
            {
                VideoId = _currentVideo.VideoId, Title = _currentVideo.Title, TrackName = MusicTrackBox.Text.Trim(), Artist = MusicArtistBox.Text.Trim(), Url = _currentVideo.Url,
                IsOffline = _currentVideo.IsOffline, LocalPath = _currentVideo.LocalPath, Format = _currentVideo.Format,
                OfflineExpiresAt = _currentVideo.OfflineExpiresAt, SavedAt = DateTime.Now,
                FullLyrics = _currentVideo.FullLyrics,
                Cues = _currentVideo.Cues.Select(cue => CloneLyricCue(cue)).ToList()
            };
            folder.Videos.Add(video);
        }
        else
        {
            video.Title = _currentVideo.Title;
            video.TrackName = MusicTrackBox.Text.Trim();
            video.Artist = MusicArtistBox.Text.Trim();
            video.Url = _currentVideo.Url;
            video.IsOffline = _currentVideo.IsOffline;
            video.LocalPath = _currentVideo.LocalPath;
            video.Format = _currentVideo.Format;
            video.OfflineExpiresAt = _currentVideo.OfflineExpiresAt;
            video.FullLyrics = _currentVideo.FullLyrics;
            video.Cues = _currentVideo.Cues.Select(cue => CloneLyricCue(cue)).ToList();
        }
        if (!SaveLibrary()) return;
        RefreshLibrarySongs();
        StatusText.Text = $"Vídeo adicionado à pasta '{folder.Name}'.";
    }

    private async void LibrarySong_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_librarySelectionChanging || LibrarySongList.SelectedItem is not LibraryVideo video) return;
        _selectedLibraryVideo = video;
        if (video.IsOffline)
        {
            var localBackupAvailable = IsOfflineBackupUsable(video);
            var originalVideoId = YouTubeLink.TryGetVideoId(video.Url) ?? video.VideoId;
            var sameAsCurrent = _currentVideo is not null &&
                OfflineLibraryMatcher.AreSameRecording(_currentVideo, video);
            var resumeAtSeconds = sameAsCurrent
                ? Math.Max(0, GetPlaybackSeconds())
                : OfflineLibraryMatcher.ResolveResumePosition(null, video.LastPlaybackPositionSeconds);

            if (sameAsCurrent)
            {
                // Selecionar a cópia da música que já está tocando não deve reiniciar o YouTube.
                if (_isLocalAudioPlaying || (_youtubePlaybackIntended && _lastPlayerState != 2))
                {
                    BindOfflineBackupToCurrentRecording(video, _currentVideo!);
                    StatusText.Text = "Esta música já está em reprodução. A cópia offline foi vinculada como reserva, sem reiniciar a faixa.";
                    return;
                }

                if (!localBackupAvailable)
                {
                    StatusText.Text = "A cópia offline selecionada não existe mais ou venceu.";
                    return;
                }

                BindOfflineBackupToCurrentRecording(video, _currentVideo!);
                var localVersion = CreateOfflinePlaybackCopy(_currentVideo!, video);
                WorkspaceTabs.SelectedIndex = 0;
                PlayLocalAudio(localVersion, resumeAtSeconds, preserveProjection: true);
                return;
            }

            // Para outra música, mantém a preferência online; quando sem internet, abre a cópia local.
            if (!string.IsNullOrWhiteSpace(originalVideoId) && await CanReachYoutubeAsync())
            {
                _pendingOfflineFallbackVideo = localBackupAvailable ? video : null;
                WorkspaceTabs.SelectedIndex = 0;
                if (await LoadVideoAsync("https://www.youtube.com/watch?v=" + originalVideoId, true))
                {
                    StatusText.Text = localBackupAvailable
                        ? "Internet disponível: abrindo o vídeo original do YouTube. A cópia offline válida permanece como reserva."
                        : "Internet disponível: abrindo o vídeo original do YouTube. A cópia offline venceu ou não está disponível.";
                    return;
                }

                _pendingOfflineFallbackVideo = null;
                if (!localBackupAvailable)
                {
                    StatusText.Text = "Não foi possível abrir o vídeo online e não há cópia offline válida.";
                    return;
                }
                StatusText.Text = "Não foi possível abrir o vídeo online. Usando a cópia offline salva.";
            }
            else if (!localBackupAvailable)
            {
                _pendingOfflineFallbackVideo = null;
                System.Windows.MessageBox.Show(this,
                    "O YouTube está sem conexão e a cópia offline venceu ou não está disponível. Os dados e a letra continuam salvos na biblioteca; importe novamente um arquivo autorizado para ouvir sem internet.",
                    "Cópia offline indisponível", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                _pendingOfflineFallbackVideo = null;
                StatusText.Text = "YouTube sem conexão ou cópia offline sem vídeo original. Retomando o último ponto salvo.";
            }

            WorkspaceTabs.SelectedIndex = 0;
            PlayLocalAudio(video);
            return;
        }

        _pendingOfflineFallbackVideo = null;
        await LoadVideoAsync(video.Url, true);
    }

    private void ChooseLibraryDownloadFolder_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Escolha a pasta onde o áudio autorizado será salvo.",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            SelectedPath = Directory.Exists(_manualDownloadDestination) ? _manualDownloadDestination : OfflineMediaFolder
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
        _manualDownloadDestination = Path.GetFullPath(dialog.SelectedPath);
        LibraryDownloadFolderText.Text = "Destino: " + _manualDownloadDestination;
    }

    private async void DownloadLibraryLink_Click(object sender, RoutedEventArgs e)
    {
        if (LibraryFolderList.SelectedItem is not LibraryFolder folder)
        {
            System.Windows.MessageBox.Show(this, "Selecione a coleção de destino na coluna Pastas e Coleções.", "Download manual", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var source = LibraryDownloadUrlBox.Text.Trim();
        if (!Uri.TryCreate(source, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            System.Windows.MessageBox.Show(this, "Cole um endereço HTTP ou HTTPS válido.", "Download manual", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (YouTubeLink.TryGetVideoId(source) is not null)
        {
            System.Windows.MessageBox.Show(this, "Este campo aceita links diretos de arquivos MP3/WAV, não páginas de vídeo. Para uma gravação do YouTube, use uma cópia que você tenha autorização para utilizar e importe o arquivo pela Biblioteca.", "Fonte não compatível", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var retentionText = PromptForText("Validade da cópia offline", "Por quantos dias manter esta cópia? (5, 7, 14 ou 30)", "30");
        if (retentionText is null) return;
        if (!int.TryParse(retentionText.Trim(), out var days) || days is not (5 or 7 or 14 or 30))
        {
            System.Windows.MessageBox.Show(this, "Escolha 5, 7, 14 ou 30 dias.", "Validade offline", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var destination = string.IsNullOrWhiteSpace(_manualDownloadDestination) ? OfflineMediaFolder : _manualDownloadDestination;
        try
        {
            Directory.CreateDirectory(destination);
            StatusText.Text = "Baixando e validando o arquivo MP3/WAV...";
            var result = await _offlineMedia.DownloadAsync(source, destination);
            var title = Path.GetFileNameWithoutExtension(uri.AbsolutePath);
            if (string.IsNullOrWhiteSpace(title)) title = "Áudio offline";
            AddOrUpdateOfflineLibraryItem(folder, result, title, DateTime.Now.AddDays(days));
            if (!SaveLibrary()) throw new IOException("O arquivo foi baixado, mas a Biblioteca não confirmou o salvamento. O arquivo foi preservado no destino escolhido.");
            RefreshFolders(folder.Id);
            LibraryDownloadUrlBox.Clear();
            StatusText.Text = "Download concluído e registrado na coleção '" + folder.Name + "'. Destino: " + destination;
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha no download manual da Biblioteca Offline.", ex);
            StatusText.Text = "Não foi possível concluir o download: " + ex.Message;
            System.Windows.MessageBox.Show(this, ex.Message, "Download manual", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void ImportAudio_Click(object sender, RoutedEventArgs e)
    {
        if (LibraryFolderList.SelectedItem is not LibraryFolder folder)
        {
            System.Windows.MessageBox.Show(this, "Crie ou selecione uma pasta primeiro.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var retention = PromptForText("Validade da cópia offline", "Por quantos dias manter esta cópia local? (5, 7, 14 ou 30)", "30");
        if (retention is null) return;
        if (!int.TryParse(retention.Trim(), out var days) || days is not (5 or 7 or 14 or 30))
        {
            System.Windows.MessageBox.Show(this, "Escolha 5, 7, 14 ou 30 dias.", "Validade offline", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var source = PromptForText("Preparar áudio offline",
            "Cole uma URL DIRETA de arquivo MP3/WAV autorizado. Se tiver um link do YouTube ou preferir, deixe vazio para escolher os arquivos no computador:");
        if (source is null) return;
        try
        {
            var expires = DateTime.Now.AddDays(days);
            var localFiles = new List<string>();
            OfflineMediaResult? downloaded = null;
            var isYouTube = !string.IsNullOrWhiteSpace(source) && YouTubeLink.TryGetVideoId(source.Trim()) is not null;

            if (!string.IsNullOrWhiteSpace(source) && !isYouTube)
            {
                try
                {
                    StatusText.Text = "Baixando e validando o áudio autorizado...";
                    downloaded = await _offlineMedia.DownloadAsync(source.Trim(), OfflineMediaFolder);
                }
                catch (Exception downloadError)
                {
                    var fallback = System.Windows.MessageBox.Show(this,
                        "Não consegui baixar essa URL como arquivo MP3/WAV direto.\n\nMotivo: " + downloadError.Message +
                        "\n\nDeseja selecionar um arquivo MP3/WAV que já esteja no computador?",
                        "Download direto não disponível", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (fallback != MessageBoxResult.Yes) return;
                }
            }
            else if (isYouTube)
            {
                System.Windows.MessageBox.Show(this,
                    "O endereço é uma página do YouTube, não um arquivo MP3/WAV direto. O Lyravoxen não extrai áudio nem remove anúncios do YouTube. Como alternativa, selecione uma gravação MP3/WAV que você tenha autorização para usar.",
                    "Selecionar áudio autorizado", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            if (downloaded is null)
            {
                using var dialog = new System.Windows.Forms.OpenFileDialog
                {
                    Title = "Selecione um ou mais áudios MP3/WAV autorizados",
                    Filter = "Áudios MP3 ou WAV (*.mp3;*.wav)|*.mp3;*.wav",
                    Multiselect = true
                };
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                localFiles.AddRange(dialog.FileNames);
                foreach (var file in localFiles)
                {
                    var imported = await _offlineMedia.ImportLocalAsync(file, OfflineMediaFolder);
                    AddOrUpdateOfflineLibraryItem(folder, imported, Path.GetFileNameWithoutExtension(file), expires);
                }
                if (!SaveLibrary()) throw new IOException("Os arquivos foram importados, mas a biblioteca não confirmou o salvamento. Os áudios foram preservados na pasta de mídia.");
                RefreshFolders(folder.Id);
                StatusText.Text = localFiles.Count + " áudio(s) importado(s) e salvo(s) na pasta '" + folder.Name + "'. Validade até " + expires.ToString("dd/MM/yyyy HH:mm") + ".";
                return;
            }

            var title = Uri.TryCreate(source.Trim(), UriKind.Absolute, out var uri)
                ? Path.GetFileNameWithoutExtension(uri.AbsolutePath)
                : "Áudio offline";
            if (string.IsNullOrWhiteSpace(title)) title = "Áudio offline";
            AddOrUpdateOfflineLibraryItem(folder, downloaded, title, expires);
            if (!SaveLibrary()) throw new IOException("O áudio foi baixado, mas a biblioteca não confirmou o salvamento. O arquivo foi preservado na pasta de mídia.");
            RefreshFolders(folder.Id);
            StatusText.Text = "Áudio baixado e salvo na pasta '" + folder.Name + "'. Validade até " + expires.ToString("dd/MM/yyyy HH:mm") + ".";
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao preparar áudio na Biblioteca Offline", ex);
            StatusText.Text = "Não foi possível preparar o áudio: " + ex.Message;
            System.Windows.MessageBox.Show(this, ex.Message, "Biblioteca Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void AddOrUpdateOfflineLibraryItem(LibraryFolder folder, OfflineMediaResult result, string title, DateTime expires)
    {
        var existing = _library.SelectMany(f => f.Videos)
            .FirstOrDefault(v => v.IsOffline && string.Equals(v.LocalPath, result.FilePath, StringComparison.OrdinalIgnoreCase));
        var inFolder = folder.Videos.FirstOrDefault(v => v.IsOffline &&
            string.Equals(v.LocalPath, result.FilePath, StringComparison.OrdinalIgnoreCase));
        if (inFolder is not null)
        {
            inFolder.OfflineExpiresAt = expires;
            inFolder.SavedAt = DateTime.Now;
            if (string.IsNullOrWhiteSpace(inFolder.Title)) inFolder.Title = title;
            return;
        }
        folder.Videos.Add(new LibraryVideo
        {
            VideoId = existing?.VideoId ?? "",
            Title = string.IsNullOrWhiteSpace(existing?.Title) ? title : existing.Title,
            TrackName = string.IsNullOrWhiteSpace(existing?.TrackName) ? title : existing.TrackName,
            Artist = existing?.Artist ?? "",
            Composer = existing?.Composer ?? "",
            Url = existing?.Url ?? "",
            IsOffline = true, LocalPath = result.FilePath,
            Format = result.Format, FullLyrics = existing?.FullLyrics ?? "",
            Cues = existing?.Cues.Select(cue => CloneLyricCue(cue)).ToList() ?? new(),
            SavedAt = DateTime.Now, OfflineExpiresAt = expires
        });
    }

    private void EditLibrarySong_Click(object sender, RoutedEventArgs e)
    {
        var video = _selectedLibraryVideo;
        if (video is null)
        {
            System.Windows.MessageBox.Show(this, "Selecione uma música na lista antes de editar.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var titleBox = new System.Windows.Controls.TextBox { Text = video.TrackName.Length > 0 ? video.TrackName : video.Title, Margin = new Thickness(0, 3, 0, 8), MinHeight = 32 };
        var artistBox = new System.Windows.Controls.TextBox { Text = video.Artist, Margin = new Thickness(0, 3, 0, 8), MinHeight = 32 };
        var lyricsBox = new System.Windows.Controls.TextBox
        {
            Text = video.FullLyrics, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 220, Margin = new Thickness(0, 3, 0, 8)
        };
        var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new System.Windows.Controls.TextBlock { Text = "Título da música", FontWeight = FontWeights.Bold });
        panel.Children.Add(titleBox);
        panel.Children.Add(new System.Windows.Controls.TextBlock { Text = "Intérprete", FontWeight = FontWeights.Bold });
        panel.Children.Add(artistBox);
        panel.Children.Add(new System.Windows.Controls.TextBlock { Text = "Letra completa", FontWeight = FontWeights.Bold });
        panel.Children.Add(lyricsBox);
        var buttons = new System.Windows.Controls.StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var save = new System.Windows.Controls.Button { Content = "Salvar alterações", MinWidth = 130, Margin = new Thickness(4), Padding = new Thickness(10, 7, 10, 7) };
        var cancel = new System.Windows.Controls.Button { Content = "Cancelar", MinWidth = 90, Margin = new Thickness(4), Padding = new Thickness(10, 7, 10, 7) };
        buttons.Children.Add(cancel);
        buttons.Children.Add(save);
        panel.Children.Add(buttons);
        var dialog = new Window
        {
            Title = "Editar música da Biblioteca",
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 560, Height = 480, MinWidth = 460, MinHeight = 400,
            ResizeMode = ResizeMode.CanResize,
            Background = Hex("#071A32"),
            Content = panel
        };
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(titleBox.Text))
            {
                System.Windows.MessageBox.Show(dialog, "Informe o título da música.", "Biblioteca", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var oldTitle = video.Title;
            var oldTrack = video.TrackName;
            var oldArtist = video.Artist;
            var oldLyrics = video.FullLyrics;
            var oldSavedAt = video.SavedAt;
            video.Title = titleBox.Text.Trim();
            video.TrackName = titleBox.Text.Trim();
            video.Artist = artistBox.Text.Trim();
            video.FullLyrics = lyricsBox.Text.Trim();
            video.SavedAt = DateTime.Now;
            var sameCurrentRecording = _currentVideo is not null &&
                (video.IsOffline
                    ? _currentVideo.IsOffline && string.Equals(_currentVideo.LocalPath, video.LocalPath, StringComparison.OrdinalIgnoreCase)
                    : !_currentVideo.IsOffline && string.Equals(_currentVideo.VideoId, video.VideoId, StringComparison.Ordinal));
            if (sameCurrentRecording && _currentVideo is not null)
            {
                _currentVideo.Title = video.Title;
                _currentVideo.TrackName = video.TrackName;
                _currentVideo.Artist = video.Artist;
                _currentVideo.FullLyrics = video.FullLyrics;
                MusicTrackBox.Text = video.TrackName;
                MusicArtistBox.Text = video.Artist;
                ManualLyricsBox.Text = video.FullLyrics;
            }
            if (!SaveLibrary())
            {
                video.Title = oldTitle;
                video.TrackName = oldTrack;
                video.Artist = oldArtist;
                video.FullLyrics = oldLyrics;
                video.SavedAt = oldSavedAt;
                if (sameCurrentRecording && _currentVideo is not null)
                {
                    _currentVideo.Title = oldTitle;
                    _currentVideo.TrackName = oldTrack;
                    _currentVideo.Artist = oldArtist;
                    _currentVideo.FullLyrics = oldLyrics;
                    MusicTrackBox.Text = oldTrack;
                    MusicArtistBox.Text = oldArtist;
                    ManualLyricsBox.Text = oldLyrics;
                }
                return;
            }
            RefreshLibrarySongs();
            StatusText.Text = "Dados e letra atualizados na Biblioteca.";
            dialog.DialogResult = true;
        };
        cancel.Click += (_, _) => { dialog.DialogResult = false; };
        dialog.ShowDialog();
    }

    private void PlayLocalAudio(LibraryVideo video, double? startSeconds = null, bool preserveProjection = false,
        bool consumePreparedNext = false, LibraryVideo? nextOfflineSelection = null, string? nextOnlineVideoId = null)
    {
        ClearPendingPreparedLocalNext();
        ClearPendingOnlineNext();
        var keepSameSongDraft = _currentVideo is not null &&
            OfflineLibraryMatcher.AreSameRecording(_currentVideo, video);
        if (keepSameSongDraft)
            CaptureLyricsEditorDraftBeforeMediaTransition();
        else
            StoreLyricsEditorSessionBeforeMediaTransition();
        if (!keepSameSongDraft)
            ClearHolyricsWordSlides();

        try
        {
            if (string.IsNullOrWhiteSpace(video.LocalPath) || !File.Exists(video.LocalPath))
                throw new FileNotFoundException("O arquivo de áudio offline não foi encontrado.", video.LocalPath);

            var targetSeconds = OfflineLibraryMatcher.ResolveResumePosition(startSeconds, video.LastPlaybackPositionSeconds);
            bool reuse402=Consume402(video,preserveProjection);
            // Hiding a WebView does not stop audio. Detach its session and document first.
            CancelPendingOnlineResume();
            StopYoutubeBridgeForLocalPlayback();
            _audioTimer.Stop();
            _isLocalAudioPlaying = false;
            _playbackEnded = false;
            if (!keepSameSongDraft)
            {
                _manualDraftActive = false;
                _manualDraftLines.Clear();
                _manualDraftIndex = 0;
                var wasLoadingDraft = _lyricsEditorLoadingDraft;
                _lyricsEditorLoadingDraft = true;
                try { ManualLyricsBox.Clear(); }
                finally { _lyricsEditorLoadingDraft = wasLoadingDraft; }
            }
            if (!preserveProjection) PublishProjectionOnly("");

            YoutubePlayer.Visibility = Visibility.Collapsed;
            LocalAudioPlayer.Visibility = Visibility.Visible;
            OfflinePlaybackBar.Visibility = Visibility.Visible;
            OfflinePlaybackTitle.Text = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title : video.TrackName;

            ++_linkCheckToken;
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            _currentVideo = video;
            if (consumePreparedNext || nextOfflineSelection is not null || nextOnlineVideoId is not null)
            {
                _pendingPreparedLocalNext = video;
                _pendingPreparedLocalNextSelection = consumePreparedNext ? video : nextOfflineSelection;
                _pendingPreparedLocalNextVideoId = nextOnlineVideoId;
            }
            if (keepSameSongDraft) _lyricsTimelineDraftOwner = video;
            SetPendingLocalPlaybackStart(targetSeconds);
            if(!reuse402){
                LocalAudioPlayer.Stop();
                LocalAudioPlayer.Source=null;
            }
            if (_wasAutomaticallySwitchedToOffline)
                OfflineVolumeSlider.Value = Math.Clamp(_lastYoutubeVolume, 0d, 1d);
            LocalAudioPlayer.Volume = Math.Clamp(OfflineVolumeSlider.Value, 0d, 1d);
            LocalAudioPlayer.IsMuted = _wasAutomaticallySwitchedToOffline && _lastYoutubeMuted;

            _lastAutomaticCue = -1;
            _manualCueIndex = -1;
            _lastKnownPlaybackSeconds = targetSeconds;
            // A reprodução offline usa os tempos salvos da faixa, nunca o rascunho aberto no editor.
            if(!preserveProjection || !keepSameSongDraft)_manualProjectionMode = false;
            if(!preserveProjection || !keepSameSongDraft)_manualDraftProjectionActive = false;
            SyncLyricsProjectionModeControl();

            if (!keepSameSongDraft)
            {
                var wasLoadingDraft = _lyricsEditorLoadingDraft;
                _lyricsEditorLoadingDraft = true;
                try
                {
                    MusicTrackBox.Text = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title : video.TrackName;
                    MusicArtistBox.Text = video.Artist;
                    MusicComposerBox.Text = video.Composer;
                    ManualLyricsBox.Text = video.FullLyrics ?? "";
                }
                finally { _lyricsEditorLoadingDraft = wasLoadingDraft; }
                ManualSyncProgressText.Text = string.IsNullOrWhiteSpace(video.FullLyrics)
                    ? "Esta música ainda não tem letra completa salva."
                    : "Letra completa carregada da biblioteca.";
            }
            _cues.Clear();
            if (!CurrentRecordingLyricsHeld)
            {
                _cues.AddRange(CueTimeline.Normalize(video.Cues));
            }
            else
            {
                video.SyncReviewMessage = RecordingLyricsHoldStore.ReviewMessage;
                PublishProjectionOnly("");
                ClearHolyricsWordSlides();
                if (_holyricsEnabled && _holyrics.IsConfigured)
                    _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());
            }
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            if (!keepSameSongDraft)
            {
                if (!RestoreLyricsEditorSessionForCurrentVideo())
                    ReloadLyricsCardsFromCurrentVideo();
            }
            else
            {
                UpdateLyricsSaveState();
            }

            // A posição só é aplicada depois de MediaOpened; Play() acontece no evento, após o seek.
            if(reuse402){
                AppLog.Info("STANDBY402 taking existing muted decoder");
                LocalAudioPlayer_MediaOpened(LocalAudioPlayer,new RoutedEventArgs());
            }else LocalAudioPlayer.Source = new Uri(video.LocalPath);
            StatusText.Text = targetSeconds > 0.05
                ? $"Carregando a cópia offline para retomar em {TimeSpan.FromSeconds(targetSeconds):mm\\:ss}..."
                : $"Carregando áudio offline: {video.Title}...";
            if (EffectiveLyricsHoldBlocksProjectionP35) StatusText.Text = RecordingLyricsHoldStore.ReviewMessage;
            AppLog.Info($"Solicitada reprodução offline: {video.TrackName} — {video.Artist}; ponto={TimeSpan.FromSeconds(targetSeconds):mm\\:ss}; frases={_cues.Count}; preservar projeção={preserveProjection}.");
        }
        catch (Exception ex)
        {
            _pendingLocalSeek = false;
            _isLocalAudioPlaying = false;
            _audioTimer.Stop();
            ClearPendingPreparedLocalNext();
            PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
            AppLog.Error("Não foi possível abrir o áudio local", ex);
            StatusText.Text = "Não foi possível reproduzir o áudio offline: " + ex.Message;
        }
    }

    private bool _offlinePositionSeeking;

    private void OfflinePlaybackToggle_Click(object sender, RoutedEventArgs e)
    {
        if(_pendingOnlineResume) {
            CancelPendingOnlineResume();
            YoutubePlayer.Visibility=Visibility.Collapsed;
        }
        if (_currentVideo is null || !_currentVideo.IsOffline) return;
        if (_isLocalAudioPlaying)
        {
            PersistCurrentPlaybackPosition(LocalAudioPlayer.Position.TotalSeconds, force: true);
            LocalAudioPlayer.Pause();
            _isLocalAudioPlaying = false;
            _audioTimer.Stop();
            StatusText.Text = "Reprodução offline pausada.";
        }
        else
        {
            LocalAudioPlayer.Play();
            _isLocalAudioPlaying = true;
            _playbackEnded = false;
            _audioTimer.Start();
            StatusText.Text = "Reprodução offline retomada.";
        }
    }

    private void OfflinePlaybackStop_Click(object sender, RoutedEventArgs e)
    {
        if (!_currentVideo?.IsOffline ?? true) return;
        LocalAudioPlayer.Stop();
        EndPlayback("Reprodução offline encerrada.");
        OfflinePlaybackBar.Visibility = Visibility.Collapsed;
        LocalAudioPlayer.Visibility = Visibility.Collapsed;
        YoutubePlayer.Visibility = Visibility.Visible;
    }

    private void OfflineVolumeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        var volume = Math.Clamp(e.NewValue, 0d, 1d);
        _lastYoutubeVolume = volume;
        if (LocalAudioPlayer is not null) LocalAudioPlayer.Volume = volume;
        if (_wasAutomaticallySwitchedToOffline || _isLocalAudioPlaying || _pendingOnlineResume ||
            YoutubePlayer.CoreWebView2 is null) return;
        _ = YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
            "if(typeof player !== 'undefined' && player && typeof player.setVolume === 'function') {" +
            "player.setVolume(" + Math.Round(volume * 100d).ToString(System.Globalization.CultureInfo.InvariantCulture) + ");}");
    }

    private void OfflinePositionSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_offlinePositionSeeking || LocalAudioPlayer is null || !_isLocalAudioPlaying) return;
        if (!LocalAudioPlayer.NaturalDuration.HasTimeSpan) return;
        LocalAudioPlayer.Position = TimeSpan.FromSeconds(LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds * e.NewValue / 100d);
    }

    private void UpdateOfflinePlaybackPosition()
    {
        if (!_isLocalAudioPlaying || !LocalAudioPlayer.NaturalDuration.HasTimeSpan) return;
        var duration = LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;
        if (duration <= 0) return;
        _offlinePositionSeeking = true;
        try { OfflinePositionSlider.Value = Math.Clamp(LocalAudioPlayer.Position.TotalSeconds / duration * 100d, 0d, 100d); }
        finally { _offlinePositionSeeking = false; }
    }

    private void ProcessAudioCue()
    {
        if (!_isLocalAudioPlaying) return;
        UpdateOfflinePlaybackPosition();
        var seconds = LocalAudioPlayer.Position.TotalSeconds;
        _lastKnownPlaybackSeconds = seconds;
        PersistCurrentPlaybackPosition(seconds);
        if (_cues.Count == 0 || _manualProjectionMode || _automaticLyricsActive || _manualDraftProjectionActive) return;
        var cueIndex = FindActiveCue(seconds);
        if (cueIndex < 0)
        {
            if (_lastAutomaticCue != -1)
            {
                _lastAutomaticCue = -1;
                PublishCueBlock(-1);
            }
            return;
        }
        if (cueIndex != _lastAutomaticCue)
        {
            _lastAutomaticCue = cueIndex;
            PublishCueBlock(cueIndex);
        }
        UpdateHolyricsWordSlide(seconds);
    }

    private void LocalAudioPlayer_MediaEnded(object sender, RoutedEventArgs e)
    {
        if(!_pendingLocalSeek && !_isLocalAudioPlaying && _currentVideo is { IsOffline:false }) {
            CancelWarm394();
            return;
        }
        var firstEnd = !_playbackEnded;
        PersistCurrentPlaybackPosition(0, force: true);
        _lastPlayerState = 0; // não deixar estado antigo do YouTube impedir o avanço automático do áudio local
        EndPlayback("Áudio offline finalizado. Projeção encerrada automaticamente.");
        if (firstEnd) MaybeAutoAdvance();
    }

    private void EndPlayback(string status)
    {
        CancelWarm394();
        if (_playbackEnded) return;
        ClearPendingOnlineNext();
        ClearPendingPreparedLocalNext();
        _pendingLocalSeek = false;
        PersistCurrentPlaybackPosition(0, force: true);
        _playbackEnded = true;
        ResetMediaFailoverState();
        _audioTimer.Stop();
        _isLocalAudioPlaying = false;
        FlushLearnedOcrCuesP35();
        OnPlaybackEndedP35();
        if (_liveRecognition is not null) _ = StopAutoRecognitionAsync(savePartial: true);
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        // End only the music output. The Bible may be using the same window.
        ClearHolyricsWordSlides();
        if (_projection is { IsVisible: true, IsBibleDisplaying: true })
        {
            _resumeMusicProjectionAfterEnd = false;
            _currentProjectedLyric = "";
        }
        else
        {
            var musicOutput = _projection is { IsVisible: true } ? _projection : null;
            PublishProjectionOnly("");
            if (musicOutput is not null)
            {
                try
                {
                    musicOutput.Close();
                    _resumeMusicProjectionAfterEnd = true;
                    LocalProjectionToggleButton.Content = "Abrir projeção própria";
                }
                catch (Exception ex) { AppLog.Error("Falha ao fechar automaticamente a projeção musical.", ex); }
            }
        }
        if (ProjectionPreviewText is not null) ProjectionPreviewText.Text = "Música encerrada. Projeção musical inativa.";
        if (NextProjectionPreviewText is not null) NextProjectionPreviewText.Text = "Próxima: —";
        StatusText.Text = status;
        OfflinePlaybackBar.Visibility = Visibility.Collapsed;
        if (_holyricsEnabled && _holyrics.IsConfigured) _ = CloseHolyricsQuickPresentationAsync();
    }

    private async Task CloseHolyricsQuickPresentationAsync()
    {
        try { await QueueHolyricsCloseQuickAsync(); }
        catch (Exception ex)
        {
            if (HolyricsClient.IsBenignNoPresentationMessage(ex.Message)) return;
            Dispatcher.BeginInvoke(new Action(() => StatusText.Text += " Não foi possível fechar a apresentação rápida do Holyrics: " + ex.Message));
        }
    }

    private async void EndPlaybackManually_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_isLocalAudioPlaying)
                LocalAudioPlayer.Stop();
            else if (YoutubePlayer.CoreWebView2 is not null)
                await YoutubePlayer.CoreWebView2.ExecuteScriptAsync("if(typeof player !== 'undefined' && player && typeof player.stopVideo === 'function') player.stopVideo();");
        }
        catch { /* A limpeza da projeção não depende de o player aceitar o comando de parada. */ }
        EndPlayback("Música encerrada manualmente. Projeção limpa; aplicativo pronto para a próxima faixa.");
    }

    private void LocalAudioPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
    {
        if(!_pendingLocalSeek && !_isLocalAudioPlaying && _currentVideo is { IsOffline:false }) {
            CancelWarm394();
            return;
        }
        _audioTimer.Stop();
        _isLocalAudioPlaying = false;
        _pendingLocalSeek = false;
        ClearPendingPreparedLocalNext();
        PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
        PublishProjectionOnly("");
        _lastAutomaticCue = -1;
        var detail = e.ErrorException?.Message ?? "Falha desconhecida ao abrir o arquivo.";
        StatusText.Text = "Não foi possível decodificar o áudio: " + detail; AppLog.Error("MediaFailed: HRESULT=" + (e.ErrorException?.HResult.ToString("X8") ?? "unknown") + "; " + detail, e.ErrorException);
    }

    private static string? PromptForText(string title, string label, string initialValue = "")
    {
        var dialog = new Window
        {
            Title = title, Width = 390, Height = 165, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize, Owner = System.Windows.Application.Current.MainWindow,
            Background = System.Windows.Media.Brushes.White
        };
        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 0, 0, 8) });
        var input = new System.Windows.Controls.TextBox { Text = initialValue, Height = 28, Padding = new Thickness(5) };
        panel.Children.Add(input);
        var buttons = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        var ok = new System.Windows.Controls.Button { Content = "Salvar", Width = 80, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new System.Windows.Controls.Button { Content = "Cancelar", Width = 80, IsCancel = true };
        ok.Click += (_, _) => dialog.DialogResult = true;
        buttons.Children.Add(ok); buttons.Children.Add(cancel); panel.Children.Add(buttons);
        dialog.Content = panel;
        dialog.Loaded += (_, _) => { input.Focus(); input.SelectAll(); };
        return dialog.ShowDialog() == true ? input.Text : null;
    }

    private sealed class VideoHistoryItem
    {
        public string VideoId { get; set; } = "";
        public string Title { get; set; } = "";
        public string TrackName { get; set; } = "";
        public string Composer { get; set; } = "";
        public string Artist { get; set; } = "";
        public string Url { get; set; } = "";
        public DateTime LastUsed { get; set; }
        public override string ToString()
        {
            var song = string.IsNullOrWhiteSpace(TrackName) ? Title : TrackName;
            var performer = string.IsNullOrWhiteSpace(Artist) ? "" : " — " + Artist;
            var composer = string.IsNullOrWhiteSpace(Composer) ? "" : " | Autor: " + Composer;
            return song + performer + composer;
        }
    }

    private void ThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        var useLight = !App.IsLightTheme;
        App.SetTheme(useLight);
        ThemeToggleButton.Content = useLight ? "☾" : "☀";
        ThemeToggleButton.ToolTip = useLight ? "Mudar para modo escuro" : "Mudar para modo claro";
    }

}
