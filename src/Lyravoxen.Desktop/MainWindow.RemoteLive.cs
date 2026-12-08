using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// Aba Ao vivo do celular: limpar telão, descartar/criar letra, marcação por toque e rascunho de tempos pelo celular.
public partial class MainWindow
{
    private string? _nextRejectedVideoId;
    private readonly AudioMonitorService _audioMonitor = new();

    private bool _reopenProjectionAfterClear;

    /// <summary>Mesma ação do "Limpar telão" da Bíblia (fecha a tela própria e limpa o Holyrics), mais congelar a letra automática
    /// para ela não voltar sozinha. "Voltar ao automático" reabre a tela própria e retoma.</summary>
    private string ClearLiveProjectionForRemote()
    {
        if (_tapActive) return "A marcação por toque está ativa. Conclua ou cancele antes de limpar o telão.";
        _reopenProjectionAfterClear = _projection is { IsVisible: true };
        _manualProjectionMode = true;
        _manualCueIndex = -1;
        _lastAutomaticCue = -1;
        PublishProjectionOnly("");
        ClearBibleProjection_Click(this, new RoutedEventArgs());
        return "Telão do PC limpo. Toque em \"Voltar ao automático\" para retomar a letra.";
    }

    private void ReopenProjectionAfterLiveClear()
    {
        if (!_reopenProjectionAfterClear) return;
        _reopenProjectionAfterClear = false;
        EnsureProjectionWindow();
        LocalProjectionToggleButton.Content = "Fechar projeção própria";
    }

    /// <summary>Capítulo anterior/próximo pelo celular: carrega e projeta o versículo 1 do capítulo de destino.</summary>
    private async Task ChangeBibleChapterForRemoteAsync(int direction)
    {
        if (direction is not (-1 or 1)) return;
        if (BibleBooksList.SelectedItem is not BibleBookInfo book ||
            BibleChaptersList.SelectedItem is not int currentChapter)
        {
            SetBibleStatus("Escolha um livro e um capítulo antes de navegar.");
            return;
        }

        var books = BibleReferenceParser.Books;
        var bookIndex = books.ToList().FindIndex(item => item.Number == book.Number);
        var targetBook = book;
        var targetChapter = currentChapter + direction;

        if (targetChapter < 1)
        {
            if (bookIndex <= 0)
            {
                SetBibleStatus("Este é o primeiro capítulo da Bíblia.");
                return;
            }
            targetBook = books[bookIndex - 1];
            targetChapter = targetBook.Chapters;
        }
        else if (targetChapter > book.Chapters)
        {
            if (bookIndex < 0 || bookIndex >= books.Count - 1)
            {
                SetBibleStatus("Este é o último capítulo da Bíblia.");
                return;
            }
            targetBook = books[bookIndex + 1];
            targetChapter = 1;
        }

        await SelectBibleChapterForRemoteAsync(targetBook, targetChapter);
    }

    /// <summary>Seleciona capítulo digitado no controle e projeta seu primeiro versículo.</summary>
    private async Task SelectBibleChapterForRemoteAsync(string rawChapter)
    {
        if (!int.TryParse(rawChapter.Trim(), out var chapter))
        {
            SetBibleStatus("Digite o número do capítulo.");
            return;
        }
        if (BibleBooksList.SelectedItem is not BibleBookInfo book)
        {
            SetBibleStatus("Escolha primeiro um livro na aba Bíblia do computador.");
            return;
        }
        if (chapter < 1 || chapter > book.Chapters)
        {
            SetBibleStatus(book.Name + " possui capítulos de 1 a " + book.Chapters + ".");
            return;
        }

        await SelectBibleChapterForRemoteAsync(book, chapter);
    }

    private async Task SelectBibleChapterForRemoteAsync(BibleBookInfo book, int chapter, bool project = true)
    {
        if (project && BibleSourceBox.SelectedItem is not BibleSourceOption)
        {
            SetBibleStatus("Escolha uma versão da Bíblia no computador antes de projetar.");
            return;
        }

        ResetBibleKeyboardSearch();
        _bibleUiUpdating = true;
        try
        {
            BibleBooksList.SelectedItem = book;
            BibleBooksList.ScrollIntoView(book);
            BibleChaptersList.ItemsSource = Enumerable.Range(1, book.Chapters).ToList();
            BibleChaptersList.SelectedItem = chapter;
            BibleChaptersList.ScrollIntoView(chapter);
        }
        finally
        {
            _bibleUiUpdating = false;
        }

        // Define a referência mesmo se o catálogo local ainda estiver indisponível:
        // nesse caso o Holyrics ainda pode receber o endereço do versículo.
        _bibleTypedReference = project ? new BibleReference(book, chapter, 1, null) : new BibleReference(book, chapter, null, null);
        await _bibleLocalCatalogLoadTask;
        await ReloadBibleChapterTextAsync(project ? 1 : null, null);
        if (project) await ProjectBibleSelectionAsync();
        else { RememberBibleHistory(); SetBibleStatus(book.Name + " " + chapter + " selecionado. Escolha o versículo e toque em Projetar."); }
    }

    private async Task SelectBibleBookForRemoteAsync(string rawBook)
    {
        if (!int.TryParse(rawBook, out var number)) { SetBibleStatus("Selecione um livro válido."); return; }
        var book = BibleReferenceParser.Books.FirstOrDefault(item => item.Number == number);
        if (book is null) { SetBibleStatus("Livro não encontrado."); return; }
        await SelectBibleChapterForRemoteAsync(book, 1, project: false);
    }

    private async Task SelectBibleVerseForRemoteAsync(string rawVerse)
    {
        if (!int.TryParse(rawVerse, out var number) || number < 1) { SetBibleStatus("Selecione um versículo válido."); return; }
        if (BibleBooksList.SelectedItem is not BibleBookInfo book || BibleChaptersList.SelectedItem is not int chapter) { SetBibleStatus("Escolha primeiro o livro e o capítulo."); return; }
        await _bibleLocalCatalogLoadTask;
        var verse = _bibleVerses.FirstOrDefault(item => item.Number == number);
        if (verse is null) { SetBibleStatus("O versículo " + number + " não está disponível no texto local deste capítulo."); return; }
        _bibleUiUpdating = true;
        try { BibleVersesList.SelectedItems.Clear(); BibleReadingList.SelectedItems.Clear(); BibleVersesList.SelectedItems.Add(verse); BibleReadingList.SelectedItems.Add(verse); _bibleTypedReference = new BibleReference(book, chapter, number, null); }
        finally { _bibleUiUpdating = false; }
        UpdateBiblePreview(); RememberBibleHistory();
        SetBibleStatus(book.Name + " " + chapter + ":" + number + " selecionado. Toque em Projetar para enviar ao telão.");
    }

    private string RejectNextLyricsForRemote()
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Não há próxima música preparada.";
        _nextRejectedVideoId = videoId;
        NextLyricsText.Text = "Sugestão de letra descartada. Verifique com outros nomes ou crie a letra.";
        return "Sugestão descartada. Digite música e autor e toque em Verificar, ou toque em Criar letra.";
    }

    private (string Track, string Artist) NextNames(string videoId)
    {
        var typedTrack = _nextTyped is { } typed && typed.VideoId == videoId ? typed.Track : "";
        var typedArtist = _nextTyped is { } typedBoth && typedBoth.VideoId == videoId ? typedBoth.Artist : "";
        if (typedTrack.Length > 0) return (typedTrack, typedArtist);
        var preview = _nextLyricsVideoId == videoId ? _nextLyrics : null;
        var track = FirstFilled(preview?.FoundTrack, preview?.GuessTrack, _nextHint is { } hint && hint.VideoId == videoId ? hint.Label : "");
        var artist = FirstFilled(preview?.FoundArtist, preview?.GuessArtist);
        return (track, artist);
    }

    private LibraryFolder EnsureSyncedFolder()
    {
        var folder = _library.FirstOrDefault(item => string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
        if (folder is null)
        {
            folder = new LibraryFolder { Name = "Músicas sincronizadas" };
            _library.Add(folder);
            RefreshFolders(folder.Id);
        }
        return folder;
    }

    private static string? ValidateLyricsText(string? raw, out string cleaned)
    {
        cleaned = "";
        if (string.IsNullOrWhiteSpace(raw)) return "Cole a letra completa primeiro.";
        if (raw.Length > 20000) return "Texto grande demais para ser uma letra.";
        cleaned = LyricsTextCleaner.Clean(raw);
        return LyricsTextCleaner.LooksLikeLyrics(cleaned) ? null : "Isso não parece uma letra (poucas linhas). Cole a letra completa.";
    }

    private static string DescribeLyrics(string cleaned) =>
        cleaned.Split('\n').Count(line => line.Trim().Length > 0) + " linhas em " + TapSyncPlanner.SplitStanzas(cleaned).Count + " estrofes";

    /// <summary>Letra colada no celular para a PRÓXIMA música: fica salva (sem tempos) na biblioteca.</summary>
    private string LyricsTextForNextFromRemote(string text)
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Prepare uma próxima música antes.";
        var problem = ValidateLyricsText(text, out var cleaned);
        if (problem is not null) return problem;

        var (track, artist) = NextNames(videoId);
        var folder = EnsureSyncedFolder();
        var video = _library.SelectMany(item => item.Videos).FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        if (video is null)
        {
            video = new LibraryVideo
            {
                VideoId = videoId,
                Url = _nextVideoUrl ?? "",
                Title = artist.Length > 0 ? track + " — " + artist : track
            };
            folder.Videos.Add(video);
        }
        if (track.Length > 0) video.TrackName = track;
        if (artist.Length > 0) video.Artist = artist;
        video.FullLyrics = cleaned;
        video.SavedAt = DateTime.Now;
        MarkLyricsRevision(video);
        SaveLibrary();
        RefreshLibrarySongs();
        _nextRejectedVideoId = null;
        RefreshNextLyricsPreview(force: true);
        AppLog.Info("Letra colada pelo celular para a próxima (" + videoId + "): " + DescribeLyrics(cleaned));
        return "✅ Letra salva para a próxima (" + DescribeLyrics(cleaned) + "), sem tempos. Toque em Tocar próxima e depois em Estimar tempos ou Marcar por toque.";
    }

    /// <summary>Letra colada no celular para a música que está TOCANDO agora.</summary>
    private string LyricsTextForNowFromRemote(string text)
    {
        if (_currentVideo is null) return "Nenhuma música carregada.";
        if (_lyricsEditorHasUnsavedChanges)
        {
            StoreLyricsEditorSessionBeforeMediaTransition();
            return "O rascunho atual do Cadastro foi preservado. O controle não substituiu a edição pendente nem alterou a projeção ao vivo; salve/cancele esse rascunho no computador antes de preparar outra letra para esta faixa.";
        }
        var problem = ValidateLyricsText(text, out var cleaned);
        if (problem is not null) return problem;
        ManualLyricsBox.Text = cleaned;
        StageLegacyCueChanges("Letra colada pelo controle remoto preparada no rascunho. Clique em Salvar cadastro para gravar.", replacementLyrics: cleaned);
        return "✅ Letra preparada (" + DescribeLyrics(cleaned) + "). Está no rascunho; use Salvar cadastro no PC para gravar.";
    }

    /// <summary>Rascunho de tempos em segundos (ver TapSyncPlanner.EstimateStarts). Se a música está tocando e já passou dos
    /// 3 s, esse instante é usado como o começo da 1ª estrofe.</summary>
    private string EstimateTimings()
    {
        if (_currentVideo is null) return "Carregue uma música primeiro.";
        var text = ManualLyricsBox.Text.Trim();
        if (text.Length == 0) return "Cole a letra primeiro.";
        var stanzas = TapSyncPlanner.SplitStanzas(text);
        if (stanzas.Count == 0) return "Não encontrei estrofes na letra.";
        if (_playerDurationSeconds <= 0) return "A duração da música ainda não chegou. Dê play, espere alguns segundos e tente de novo.";

        var playing = _isLocalAudioPlaying || _lastPlayerState == 1;
        var position = GetPlaybackSeconds();
        var first = playing && position >= 3 ? position : -1;
        var starts = TapSyncPlanner.EstimateStarts(stanzas, _playerDurationSeconds, first);
        var cues = TapSyncPlanner.BuildCues(stanzas, starts, 3.0);
        if (cues.Count == 0) return "Não foi possível estimar.";

        if (_tapActive) TapFinish(save: false);
        _cues.Clear();
        _cues.AddRange(CueTimeline.Normalize(cues));
        RefreshCueList();
        _lastAutomaticCue = -1;
        _manualProjectionMode = false;
        _manualCueIndex = -1;
        StageLegacyCueChanges("Tempos estimados pelo controle remoto preparados no rascunho. Clique em Salvar cadastro para gravar.", replacementLyrics: text);
        var origin = first >= 0 ? "a 1ª estrofe começa em " + TimeSpan.FromSeconds(first).ToString(@"m\:ss") : "introdução estimada";
        var message = "⏱ Tempos estimados (rascunho): " + _cues.Count + " frases, " + origin + ". Ainda não foram gravados; use Salvar cadastro.";
        StatusText.Text = message;
        return message;
    }

    private void EstimateTimings_Click(object sender, RoutedEventArgs e) => StatusText.Text = EstimateTimings();

    private async Task<string> TapCommandForRemoteAsync(string command)
    {
        switch (command)
        {
            case "tapstart":
                if (_currentVideo is null) return "Nenhuma música carregada.";
                if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text)) return "Cole a letra primeiro.";
                TapStart_Click(this, new RoutedEventArgs());
                await Task.Delay(250);
                return _tapActive ? "Marcação por toque iniciada. Toque no botão quando cada estrofe começar." : StatusText.Text;
            case "tapmark":
                TapMarkStanza();
                return StatusText.Text;
            case "tapundo":
                TapUndo();
                return StatusText.Text;
            case "tapfinish":
                TapFinish(save: true);
                return StatusText.Text;
            default:
                TapFinish(save: false);
                return StatusText.Text;
        }
    }

    /// <summary>Estado extra enviado ao celular: marcação por toque, músicas salvas recentemente e o que falta na música atual.</summary>
    private void EnsureRemoteLyricsCards()
    {
        if (_lyricsEditorCards.Count == 0 && !string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            BuildLyricsCards_Click(this, new RoutedEventArgs());
    }

    private string RebuildRemoteLyricsCards()
    {
        if (_lyricsEditorHasUnsavedChanges)
        {
            StoreLyricsEditorSessionBeforeMediaTransition();
            return "O rascunho atual foi preservado. A reconstrução pelo controle não substituirá uma edição pendente; retome ou salve o cadastro no computador primeiro.";
        }
        if (CurrentVideoHasSavedSynchronization())
            return "Esta gravação já tem letra sincronizada salva. Os cartões continuam disponíveis para projeção, mas não podem ser reconstruídos ou editados.";
        if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            return "Cole ou pesquise uma letra no computador antes de gerar os cartões.";

        BuildLyricsCards_Click(this, new RoutedEventArgs());
        return _lyricsEditorCards.Count > 0
            ? $"{_lyricsEditorCards.Count} cartões atualizados no computador. Selecione um cartão para projetar ou marque seu início durante a reprodução."
            : "Não consegui dividir esta letra em cartões. Separe as partes com linhas em branco e tente novamente.";
    }

    private string BuildRemoteLyricsStateJson()
    {
        EnsureRemoteLyricsCards();
        var selected = LyricsLineCardsList?.SelectedIndex ?? -1;
        var playing = _isLocalAudioPlaying || _lastPlayerState == 1;
        var current = _currentProjectedLyric ?? "";
        var items = _lyricsEditorCards.Select((card, index) => new
        {
            index,
            section = card.SectionLabel,
            text = card.Text,
            time = card.TimeLabel,
            status = card.StatusLabel,
            marked = card.Seconds.HasValue,
            selected = index == selected
        }).ToList();
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            track = _currentVideo is null ? "" : LibraryLabel(_currentVideo),
            title = _lyricsEditorDraft?.TrackName ?? "",
            composer = _lyricsEditorDraft?.Composer ?? "",
            artist = _lyricsEditorDraft?.Artist ?? "",
            playing,
            mode = _manualProjectionMode ? "manual" : "automatic",
            selected,
            preview = current,
            canMark = playing && selected >= 0,
            hasSourceText = !string.IsNullOrWhiteSpace(ManualLyricsBox.Text),
            unsaved = _lyricsEditorHasUnsavedChanges,
            // A proteção remota vale enquanto a faixa está ativa; EndPlayback libera o cadastro sem apagar a sincronização salva.
            synchronized = CurrentVideoHasSavedSynchronization() && !_playbackEnded,
            items
        });
    }

    private string ProjectRemoteLyricsBlock(string argument)
    {
        EnsureRemoteLyricsCards();
        if (_lyricsEditorCards.Count == 0) return "A música atual ainda não tem letra em cartões.";
        if (!int.TryParse(argument, out var requested)) return "Índice do bloco inválido.";
        var index = ((requested % _lyricsEditorCards.Count) + _lyricsEditorCards.Count) % _lyricsEditorCards.Count;
        _manualProjectionMode = true;
        SyncLyricsProjectionModeControl();
        LyricsLineCardsList.SelectedIndex = index;
        LyricsLineCardsList.ScrollIntoView(LyricsLineCardsList.SelectedItem);
        if (LyricsLineCardsList.SelectedItem is LyricsEditorCard card)
            ProjectLyricsEditorCard(card);
        return "Bloco " + (index + 1) + " de " + _lyricsEditorCards.Count + " projetado.";
    }

    private string StepRemoteLyricsBlock(string argument)
    {
        EnsureRemoteLyricsCards();
        if (_lyricsEditorCards.Count == 0) return "A música atual ainda não tem letra em cartões.";
        var direction = int.TryParse(argument, out var value) && value < 0 ? -1 : 1;
        var next = LyricsNavigation.WrapIndex(LyricsLineCardsList.SelectedIndex, direction, _lyricsEditorCards.Count);
        return ProjectRemoteLyricsBlock(next.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    private async Task<string> SetRemoteLyricsModeAsync(string argument)
    {
        var automatic = !string.Equals(argument, "manual", StringComparison.OrdinalIgnoreCase);
        if (!automatic)
        {
            if (AutoLyricsProjectionToggle is not null) AutoLyricsProjectionToggle.IsChecked = false;
            else _manualProjectionMode = true;
            if (_liveRecognition is not null)
                await StopAutoRecognitionAsync(savePartial: true);
            return "Modo manual ativado. Toque em qualquer bloco para projetá-lo; anterior/próximo percorrem toda a sequência sem barreira.";
        }

        if (AutoLyricsProjectionToggle is not null) AutoLyricsProjectionToggle.IsChecked = true;
        else _manualProjectionMode = false;
        if (_currentVideo is null) return "Carregue uma música primeiro.";
        if (CurrentVideoHasSavedSynchronization())
            return "A letra sincronizada salva desta gravação já está ativa. O modo automático acompanha os tempos existentes sem iniciar reconhecimento ou alterar o rascunho.";
        if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text) && !string.IsNullOrWhiteSpace(_currentVideo.FullLyrics))
        {
            var wasLoading = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try { ManualLyricsBox.Text = _currentVideo.FullLyrics; }
            finally { _lyricsEditorLoadingDraft = wasLoading; }
        }
        if (_cues.Count > 0 && !_lyricsEditorCards.Any(card => !card.Seconds.HasValue))
            return "Modo automático ativado. A letra acompanha os tempos já salvos.";
        if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
            return "Esta música ainda não tem letra. Pesquise ou cole o texto no Cadastro de Letras.";
        EnsureRemoteLyricsCards();
        if (_isLocalAudioPlaying || _lastPlayerState == 1)
        {
            await StartAutoRecognitionAsync();
            return "Reconhecimento automático iniciado. O áudio não foi reiniciado.";
        }
        _autoSyncPending = true;
        return "Modo automático preparado. Ao iniciar a música, o reconhecimento e a sincronização começam sem reiniciar a faixa.";
    }

    private object BuildTapState() => new
    {
        active = _tapActive,
        marked = _tapMarkedCards.Count,
        total = _lyricsEditorCards.Count,
        nextLine = _tapActive
            ? _lyricsEditorCards.FirstOrDefault(card => !card.Seconds.HasValue)?.Text ?? ""
            : ""
    };

    private object BuildRecentSaved() => _library.SelectMany(folder => folder.Videos)
        .Where(video => !video.IsOffline && !string.IsNullOrWhiteSpace(video.VideoId) && (video.Cues.Count > 0 || !string.IsNullOrWhiteSpace(video.FullLyrics)))
        .GroupBy(video => video.VideoId)
        .Select(group => group.First())
        .OrderByDescending(video => video.SavedAt)
        .ThenBy(video => LibraryLabel(video), StringComparer.CurrentCultureIgnoreCase)
        .Take(8)
        .Select(video => new { id = video.VideoId, title = LibraryLabel(video), lyrics = video.Cues.Count > 0 ? "sync" : "text" })
        .ToList();

    private string MarkRemoteLyricsCard()
    {
        EnsureRemoteLyricsCards();
        if (CurrentVideoHasSavedSynchronization())
            return "Esta música já tem sincronização salva. A marcação de tempo está protegida; use os cartões apenas para projetar.";
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard card)
            return "Selecione um bloco antes de marcar o início.";
        if (!_isLocalAudioPlaying && _lastPlayerState != 1)
            return "Dê play na música antes de marcar o início da frase.";
        MarkLyricsCard(card);
        return StatusText.Text;
    }

    private string SaveRemoteLyricsDraft()
    {
        if (_currentVideo is null) return "Carregue uma música antes de salvar a letra.";
        if (CurrentVideoHasSavedSynchronization())
            return "A sincronização salva está protegida. O celular pode projetar os blocos, mas não editar ou substituir esta letra.";
        if (!_lyricsEditorHasUnsavedChanges) return "Não há alterações pendentes no Cadastro de Letras.";
        SaveLyricsEditor_Click(this, new System.Windows.RoutedEventArgs());
        return StatusText.Text;
    }

    private string DiscardRemoteLyricsDraft()
    {
        if (CurrentVideoHasSavedSynchronization())
            return "A letra sincronizada desta gravação está protegida; nenhum rascunho foi descartado.";
        if (!_lyricsEditorHasUnsavedChanges) return "Não há rascunho pendente para descartar.";
        DiscardLyricsEditorDraft();
        return "Rascunho descartado. " + StatusText.Text;
    }

    private string RepeatRemoteLyricsOccurrence()
    {
        EnsureRemoteLyricsCards();
        if (CurrentVideoHasSavedSynchronization())
            return "Esta música já tem sincronização salva. Repetição/edição de blocos está protegida.";
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard)
            return "Selecione um bloco antes de repetir.";
        RepeatLyricsBlock_Click(this, new System.Windows.RoutedEventArgs());
        return StatusText.Text;
    }

    private string MoveRemoteLyricsOccurrence(string argument)
    {
        EnsureRemoteLyricsCards();
        if (CurrentVideoHasSavedSynchronization())
            return "Esta música já tem sincronização salva. A ordem dos blocos está protegida.";
        if (LyricsLineCardsList.SelectedItem is not LyricsEditorCard)
            return "Selecione um bloco antes de mover.";
        var direction = int.TryParse(argument, out var value) && value < 0 ? -1 : 1;
        MoveSelectedLyricsCard(direction);
        return StatusText.Text;
    }

}
