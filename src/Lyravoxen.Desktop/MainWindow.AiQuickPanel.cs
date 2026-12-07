using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using TextBox = System.Windows.Controls.TextBox;
using Button = System.Windows.Controls.Button;
using TabControl = System.Windows.Controls.TabControl;
using ListBox = System.Windows.Controls.ListBox;
using WpfHorizontalAlignment = System.Windows.HorizontalAlignment;
using Microsoft.Web.WebView2.Wpf;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private bool _aiWorkspaceInitialized;

    private sealed record AiLocalSearchResult(LibraryVideo Video, string DisplayTitle, string Detail);

    private void OpenAiQuickPanel_Click(object sender, RoutedEventArgs e)
    {
        if (_aiWorkspaceInitialized)
        {
            WorkspaceTabs.SelectedItem = AiWorkspaceTab;
            return;
        }

        // The assistant is hosted inside the active Lyravoxen workspace, never in a detached legacy window.
        var background = Brushes.Transparent;
        var inputSurface = TryFindResource("Brush_071A3B") as Brush ?? new SolidColorBrush(Color.FromRgb(7, 26, 59));
        var previewSurface = TryFindResource("Brush_020A18") as Brush ?? new SolidColorBrush(Color.FromRgb(2, 10, 24));
        var accent = TryFindResource("Accent") as Brush ?? new SolidColorBrush(Color.FromRgb(0, 217, 245));
        var muted = TryFindResource("TextMuted") as Brush ?? new SolidColorBrush(Color.FromRgb(177, 194, 205));
        var border = TryFindResource("Brush_245B88") as Brush ?? new SolidColorBrush(Color.FromRgb(36, 91, 136));
        var textBrush = TryFindResource("Brush_F2F6F8") as Brush ?? Brushes.White;

        var root = new Grid { Margin = new Thickness(16) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var heading = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
        heading.Children.Add(new TextBlock
        {
            Text = "✨ ASSISTENTE IA",
            FontSize = 21,
            FontWeight = FontWeights.Bold,
            Foreground = accent
        });
        heading.Children.Add(new TextBlock
        {
            Text = "Pesquise na sua biblioteca sem internet ou consulte fontes online sem sair do Lyravoxen.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 3, 0, 0)
        });

        var aiModeRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, Margin = new Thickness(0, 9, 0, 0) };
        aiModeRow.Children.Add(new TextBlock
        {
            Text = "PREPARAÇÃO IA",
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.Bold,
            Foreground = accent,
            Margin = new Thickness(0, 0, 10, 0)
        });
        var aiModeSelector = new System.Windows.Controls.ComboBox
        {
            Width = 290,
            MinHeight = 30,
            Background = inputSurface,
            Foreground = Brushes.White,
            ToolTip = "Escolha onde a IA pode procurar letras e sincronizações."
        };
        aiModeSelector.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "Offline — somente biblioteca e perfis locais" });
        aiModeSelector.Items.Add(new ComboBoxItem { Content = "Híbrido — local primeiro, internet se necessário" });
        aiModeSelector.Items.Add(new ComboBoxItem { Content = "Online — descoberta externa permitida" });
        aiModeRow.Children.Add(aiModeSelector);
        heading.Children.Add(aiModeRow);
        var aiPreparationStatus = new TextBlock
        {
            Text = _lastAiPreparationMessage,
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 5, 0, 0)
        };
        heading.Children.Add(aiPreparationStatus);
        AttachAiPreparationControls(aiModeSelector, aiPreparationStatus);
        root.Children.Add(heading);

        var searchRow = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var query = new TextBox
        {
            MinHeight = 40,
            FontSize = 15,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Música, intérprete, trecho da letra ou assunto para pesquisa geral"
        };
        var searchScopeSelector = new System.Windows.Controls.ComboBox
        {
            MinHeight = 40,
            Width = 148,
            FontSize = 12,
            VerticalContentAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 2, 4, 2),
            ToolTip = "Escopo da pesquisa online: preserve a busca musical ou pesquise assuntos gerais."
        };
        searchScopeSelector.Items.Add("Música e letras");
        searchScopeSelector.Items.Add("Pesquisa geral");
        searchScopeSelector.SelectedIndex = 0;
        var localSearch = new Button
        {
            Content = "⌕ Buscar offline",
            MinHeight = 40,
            Margin = new Thickness(6, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6),
            Background = accent
        };
        var onlineSearch = new Button
        {
            Content = "🌐 Buscar online",
            MinHeight = 40,
            Margin = new Thickness(4, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6)
        };
        Grid.SetColumn(searchScopeSelector, 1);
        Grid.SetColumn(localSearch, 2);
        Grid.SetColumn(onlineSearch, 3);
        searchRow.Children.Add(query);
        searchRow.Children.Add(searchScopeSelector);
        searchRow.Children.Add(localSearch);
        searchRow.Children.Add(onlineSearch);
        Grid.SetRow(searchRow, 1);
        root.Children.Add(searchRow);

        var tabs = new TabControl { Background = background, BorderThickness = new Thickness(0) };
        var offlineTab = new TabItem { Header = "◉ Biblioteca offline" };
        var offlineGrid = new Grid { Margin = new Thickness(8) };
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var modelReady = LiveAudioTranscriptionService.IsModelInstalled;
        var offlineStatus = new TextBlock
        {
            Text = modelReady
                ? "● Modelo Whisper de transcrição local instalado. O alinhador musical WhisperX pt-BR é preparado separadamente no botão abaixo."
                : "○ Modelo Whisper de transcrição ainda não instalado. Ele é separado do alinhador musical WhisperX pt-BR, preparado pelo botão abaixo.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 0, 0, 8)
        };
        var setupButton = new Button
        {
            Content = WhisperXSetupService.IsPrepared ? "↻ Verificar / reparar IA de canto" : "⚙ Preparar IA de canto automaticamente",
            MinHeight = 38,
            Padding = new Thickness(14, 6, 14, 6),
            HorizontalAlignment = WpfHorizontalAlignment.Left,
            Background = accent
        };
        var setupHint = new TextBlock
        {
            Text = WhisperXSetupService.IsPrepared
                ? "Ambiente e modelo local encontrados. Você pode verificar novamente."
                : "Prepara Python, FFmpeg, WhisperX e o modelo português. A primeira preparação exige internet.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 4, 0, 0)
        };
        var setupStatus = new TextBlock
        {
            Text = "A preparação ainda não foi iniciada.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = textBrush,
            Margin = new Thickness(0, 8, 0, 6),
            Visibility = Visibility.Collapsed
        };
        var setupBar = new System.Windows.Controls.ProgressBar
        {
            Height = 12,
            IsIndeterminate = true,
            Margin = new Thickness(0, 0, 0, 8),
            Visibility = Visibility.Collapsed
        };
        var cancelSetup = new Button
        {
            Content = "Cancelar preparação",
            MinHeight = 34,
            HorizontalAlignment = WpfHorizontalAlignment.Right,
            Visibility = Visibility.Collapsed
        };
        var setupPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        setupPanel.Children.Add(offlineStatus);
        setupPanel.Children.Add(setupButton);
        setupPanel.Children.Add(setupHint);
        setupPanel.Children.Add(setupStatus);
        setupPanel.Children.Add(setupBar);
        setupPanel.Children.Add(cancelSetup);
        offlineGrid.Children.Add(setupPanel);

        RoutedEventHandler? closeSetupHandler = null;
        setupButton.Click += async (_, _) =>
        {
            var confirmation = System.Windows.MessageBox.Show(
                "O Lyravoxen vai preparar o ambiente local de IA. Na primeira vez, o Windows poderá instalar Python e FFmpeg para o usuário e baixar PyTorch, WhisperX e o modelo de alinhamento em português. Isso pode consumir vários gigabytes e levar algum tempo. Deseja continuar?",
                "Preparar IA de canto",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Information);
            if (confirmation != MessageBoxResult.Yes) return;

            using var setupCancellation = new CancellationTokenSource();
            if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
            closeSetupHandler = null;
            setupStatus.Text = "Iniciando preparação automática...";
            setupStatus.Visibility = Visibility.Visible;
            setupBar.IsIndeterminate = true;
            setupBar.Value = 0;
            setupBar.Visibility = Visibility.Visible;
            cancelSetup.Content = "Cancelar preparação";
            cancelSetup.Visibility = Visibility.Visible;
            cancelSetup.IsEnabled = true;
            RoutedEventHandler cancelHandler = (_, _) => setupCancellation.Cancel();
            cancelSetup.Click += cancelHandler;
            setupButton.IsEnabled = false;

            var setupProgress = new Progress<string>(message => setupStatus.Text = message);
            try
            {
                await WhisperXSetupService.PrepareAsync(setupProgress, setupCancellation.Token);
                setupStatus.Text = "Concluído. Ambiente e modelo português verificados em modo offline.";
                setupBar.IsIndeterminate = false;
                setupBar.Value = 100;
                offlineStatus.Text = "● IA de canto pronta: WhisperX pt-BR configurado para processamento local. Os resultados continuam NeedsReview.";
                setupHint.Text = "Preparação concluída. Não será necessário abrir o PowerShell nas próximas utilizações.";
                setupButton.Content = "↻ Verificar / reparar IA de canto";
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            catch (OperationCanceledException)
            {
                setupStatus.Text = "Preparação cancelada. Execute novamente quando desejar; arquivos temporários incompletos serão descartados.";
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            catch (Exception ex)
            {
                setupStatus.Text = "Não foi possível concluir a preparação: " + ex.Message;
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            finally
            {
                setupButton.IsEnabled = true;
            }
        };

        var results = new ListBox
        {
            Background = previewSurface,
            Foreground = Brushes.White,
            BorderBrush = border,
            DisplayMemberPath = nameof(AiLocalSearchResult.DisplayTitle),
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(results, 1);
        offlineGrid.Children.Add(results);

        var loadLocal = new Button
        {
            Content = "Carregar música selecionada",
            MinHeight = 38,
            Padding = new Thickness(16, 6, 16, 6),
            HorizontalAlignment = WpfHorizontalAlignment.Right,
            Background = accent
        };
        Grid.SetRow(loadLocal, 2);
        offlineGrid.Children.Add(loadLocal);
        offlineTab.Content = offlineGrid;

        var onlineTab = new TabItem { Header = "🌐 Pesquisa online" };
        var onlineGrid = new Grid { Margin = new Thickness(8) };
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var onlineHint = new TextBlock
        {
            Text = "Navegador integrado: pesquise assuntos gerais ou músicas e letras, ou digite um endereço HTTP/HTTPS. A navegação exige conexão.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(onlineHint, 0);
        onlineGrid.Children.Add(onlineHint);

        var navigationRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var backButton = new Button { Content = "Voltar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var forwardButton = new Button { Content = "Avançar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var refreshButton = new Button { Content = "Atualizar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var addressBar = new TextBox
        {
            MinHeight = 34,
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Digite um endereço HTTP/HTTPS ou termos para pesquisar na web."
        };
        var goButton = new Button { Content = "Ir", MinHeight = 34, Padding = new Thickness(14, 4, 14, 4), Margin = new Thickness(4, 0, 0, 0) };
        Grid.SetColumn(backButton, 0);
        Grid.SetColumn(forwardButton, 1);
        Grid.SetColumn(refreshButton, 2);
        Grid.SetColumn(addressBar, 3);
        Grid.SetColumn(goButton, 4);
        navigationRow.Children.Add(backButton);
        navigationRow.Children.Add(forwardButton);
        navigationRow.Children.Add(refreshButton);
        navigationRow.Children.Add(addressBar);
        navigationRow.Children.Add(goButton);
        Grid.SetRow(navigationRow, 1);
        onlineGrid.Children.Add(navigationRow);

        var browser = new WebView2 { DefaultBackgroundColor = System.Drawing.Color.FromArgb(2, 10, 24) };
        Grid.SetRow(browser, 2);
        onlineGrid.Children.Add(browser);
        onlineTab.Content = onlineGrid;

        var imageTab = new TabItem { Header = "🎨 Imagem" };
        imageTab.Content = CreateVisualAiPanel(isVideo: false, accent, muted, border, textBrush);
        var videoTab = new TabItem { Header = "🎬 Vídeo" };
        videoTab.Content = CreateVisualAiPanel(isVideo: true, accent, muted, border, textBrush);

        tabs.Items.Add(offlineTab);
        tabs.Items.Add(onlineTab);
        tabs.Items.Add(imageTab);
        tabs.Items.Add(videoTab);
        Grid.SetRow(tabs, 2);
        root.Children.Add(tabs);

        var footer = new TextBlock
        {
            Text = "Modo híbrido: use a internet para descobrir; salve letras, referências e sincronizações para reutilizar localmente.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(2, 10, 2, 0)
        };
        Grid.SetRow(footer, 3);
        root.Children.Add(footer);

        void SearchOffline()
        {
            var term = query.Text.Trim();
            if (term.Length == 0)
            {
                results.ItemsSource = null;
                offlineStatus.Text = "Digite o nome, intérprete ou trecho da letra para pesquisar na biblioteca local.";
                return;
            }

            var matches = _library
                .SelectMany(folder => folder.Videos)
                .Where(video =>
                    (video.TrackName + " " + video.Artist + " " + video.Title + " " + video.FullLyrics)
                    .Contains(term, StringComparison.CurrentCultureIgnoreCase))
                .Take(100)
                .Select(video => new AiLocalSearchResult(
                    video,
                    LibraryLabel(video) + " — " +
                    (video.IsOffline ? "Áudio local" : "Vídeo") +
                    (video.Cues.Count > 0 ? " · letra sincronizada" :
                     !string.IsNullOrWhiteSpace(video.FullLyrics) ? " · letra salva" : " · sem letra salva"),
                    string.IsNullOrWhiteSpace(video.FullLyrics) ? "Sem letra cadastrada" :
                        video.FullLyrics[..Math.Min(120, video.FullLyrics.Length)]))
                .ToList();

            results.ItemsSource = matches;
            offlineStatus.Text = matches.Count == 0
                ? "Nenhuma correspondência na biblioteca local. A busca offline consulta apenas músicas, letras e dados já salvos neste computador."
                : matches.Count + " resultado(s) local(is). Nenhuma conexão com a internet foi usada.";
        }

        var browserEventsAttached = false;
        async Task EnsureBrowserAsync()
        {
            await browser.EnsureCoreWebView2Async();
            if (browserEventsAttached) return;
            browserEventsAttached = true;
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            browser.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                addressBar.Text = browser.Source?.ToString() ?? addressBar.Text;
                backButton.IsEnabled = browser.CoreWebView2.CanGoBack;
                forwardButton.IsEnabled = browser.CoreWebView2.CanGoForward;
                refreshButton.IsEnabled = true;
                if (!args.IsSuccess)
                    onlineHint.Text = "A navegação não foi concluída: " + args.WebErrorStatus + ".";
            };
        }

        async Task NavigateAddressAsync(string value)
        {
            var target = value.Trim();
            if (target.Length == 0) return;
            await EnsureBrowserAsync();
            if (Uri.TryCreate(target, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                addressBar.Text = uri.ToString();
                browser.CoreWebView2.Navigate(uri.ToString());
                return;
            }

            addressBar.Text = target;
            browser.CoreWebView2.Navigate("https://www.google.com/search?q=" + Uri.EscapeDataString(target));
        }

        async Task SearchOnlineAsync()
        {
            var term = query.Text.Trim();
            if (term.Length == 0) return;
            var suffix = searchScopeSelector.SelectedIndex == 0 ? " música letra" : "";
            tabs.SelectedItem = onlineTab;
            try
            {
                await NavigateAddressAsync(term + suffix);
            }
            catch (Exception ex)
            {
                onlineHint.Text = "Não foi possível abrir a pesquisa online: " + ex.Message;
            }
        }

        localSearch.Click += (_, _) => SearchOffline();
        onlineSearch.Click += async (_, _) => await SearchOnlineAsync();
        goButton.Click += async (_, _) => await NavigateAddressAsync(addressBar.Text);
        addressBar.KeyDown += async (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            args.Handled = true;
            await NavigateAddressAsync(addressBar.Text);
        };
        backButton.Click += (_, _) =>
        {
            if (browser.CoreWebView2?.CanGoBack == true) browser.CoreWebView2.GoBack();
        };
        forwardButton.Click += (_, _) =>
        {
            if (browser.CoreWebView2?.CanGoForward == true) browser.CoreWebView2.GoForward();
        };
        refreshButton.Click += (_, _) => browser.CoreWebView2?.Reload();
        query.KeyDown += async (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            args.Handled = true;
            if (tabs.SelectedItem == onlineTab) await SearchOnlineAsync();
            else SearchOffline();
        };
        loadLocal.Click += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            WorkspaceTabs.SelectedIndex = 0;
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };
        results.MouseDoubleClick += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            WorkspaceTabs.SelectedIndex = 0;
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };

        AiWorkspaceHost.Children.Clear();
        AiWorkspaceHost.Children.Add(root);
        _aiWorkspaceInitialized = true;
        WorkspaceTabs.SelectedItem = AiWorkspaceTab;
        query.Focus();

    private static Grid CreateVisualAiPanel(bool isVideo, Brush accent, Brush muted, Brush border, Brush textBrush)
    {
        var task = isVideo ? VisualAiTask.TextToVideo : VisualAiTask.TextToImage;
        var workflow = VisualAiWorkflowService.CreateDefault(task);
        var grid = new Grid { Margin = new Thickness(8) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var intro = new TextBlock
        {
            Text = isVideo
                ? "Geração de vídeo por texto ou a partir de uma imagem. A qualidade e a resolução dependem da GPU e dos modelos instalados."
                : "Geração e edição de imagens. A qualidade máxima depende da GPU, memória e modelo instalados.",
            TextWrapping = TextWrapping.Wrap, Foreground = muted, Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(intro, 0); grid.Children.Add(intro);

        var actions = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
        var verify = new Button { Content = "Verificar motor local", MinHeight = 34, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 0, 6, 0) };
        var import = new Button { Content = "Importar fluxo (JSON)", MinHeight = 34, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 0, 6, 0) };
        var export = new Button { Content = "Exportar fluxo (JSON)", MinHeight = 34, Padding = new Thickness(12, 5, 12, 5) };
        actions.Children.Add(verify); actions.Children.Add(import); actions.Children.Add(export);
        Grid.SetRow(actions, 1); grid.Children.Add(actions);

        var prompt = new TextBox
        {
            Text = workflow.Prompt, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 100, FontSize = 14,
            Padding = new Thickness(10), ToolTip = "Descreva com detalhes o que deseja criar."
        };
        Grid.SetRow(prompt, 2); grid.Children.Add(prompt);

        var footer = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
        var model = new TextBlock
        {
            Text = isVideo
                ? "Modelo proposto: Wan2.2 TI2V-5B · texto/imagem para vídeo · até 720p/24 fps conforme hardware."
                : "Modelo proposto: FLUX.2 Klein 4B · texto para imagem e edição · VRAM recomendada depende do checkpoint.",
            TextWrapping = TextWrapping.Wrap, Foreground = muted, Margin = new Thickness(0, 0, 0, 5)
        };
        var status = new TextBlock { Text = "Motor visual ainda não verificado.", TextWrapping = TextWrapping.Wrap, Foreground = textBrush, Margin = new Thickness(0, 0, 0, 5) };
        var generate = new Button
        {
            Content = isVideo ? "Gerar vídeo" : "Gerar imagem",
            MinHeight = 38, Padding = new Thickness(18, 6, 18, 6), Background = accent,
            HorizontalAlignment = WpfHorizontalAlignment.Left, IsEnabled = false,
            ToolTip = "Será habilitado quando runtime, modelo e GPU compatível forem verificados."
        };
        footer.Children.Add(model); footer.Children.Add(status); footer.Children.Add(generate);
        Grid.SetRow(footer, 3); grid.Children.Add(footer);

        verify.Click += async (_, _) =>
        {
            verify.IsEnabled = false;
            try
            {
                var runtime = await VisualAiRuntimeService.InspectAsync();
                status.Text = runtime.Message;
                status.Foreground = runtime.State == VisualAiBackendState.Ready ? accent : muted;
                generate.IsEnabled = false;
            }
            catch (Exception ex) { status.Text = "Verificação não concluída: " + ex.Message; }
            finally { verify.IsEnabled = true; }
        };

        import.Click += async (_, _) =>
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Importar fluxo de criação", Filter = "Fluxo Lyravoxen (*.json)|*.json",
                CheckFileExists = true, Multiselect = false
            };
            if (dialog.ShowDialog() != true) return;
            var result = await VisualAiWorkflowService.ImportAsync(dialog.FileName);
            if (!result.Success || result.Workflow is null)
            {
                System.Windows.MessageBox.Show(result.Message, "Importação de fluxo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if ((isVideo && result.Workflow.Task is not (VisualAiTask.TextToVideo or VisualAiTask.ImageToVideo)) ||
                (!isVideo && result.Workflow.Task is not (VisualAiTask.TextToImage or VisualAiTask.ImageToImage)))
            {
                System.Windows.MessageBox.Show("Este fluxo pertence à outra área (Imagem/Vídeo).", "Importação de fluxo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            workflow = result.Workflow;
            prompt.Text = workflow.Prompt;
            status.Text = $"Fluxo '{workflow.Title}' importado e validado. JSON guarda as configurações; não é a mídia gerada.";
        };

        export.Click += async (_, _) =>
        {
            workflow = workflow with { Prompt = prompt.Text };
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Exportar fluxo de criação", Filter = "Fluxo Lyravoxen (*.json)|*.json",
                DefaultExt = ".json", AddExtension = true, FileName = workflow.Id + ".json"
            };
            if (dialog.ShowDialog() != true) return;
            try
            {
                await VisualAiWorkflowService.ExportAsync(workflow, dialog.FileName);
                status.Text = "Fluxo exportado. Ele guarda prompt e configurações, não exporta imagem ou vídeo.";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "Exportação de fluxo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        return grid;
    }

    }
}
