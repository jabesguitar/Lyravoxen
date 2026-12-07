using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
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
    private Window? _aiQuickPanel;

    private sealed record AiLocalSearchResult(LibraryVideo Video, string DisplayTitle, string Detail);

    private void OpenAiQuickPanel_Click(object sender, RoutedEventArgs e)
    {
        if (_aiQuickPanel is { IsVisible: true })
        {
            _aiQuickPanel.Activate();
            return;
        }

        var background = new SolidColorBrush(Color.FromRgb(16, 27, 37));
        var panel = new Window
        {
            Title = "Lyravoxen · Assistente IA",
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 820,
            Height = 640,
            MinWidth = 680,
            MinHeight = 500,
            Background = background,
            Foreground = Brushes.White,
            ShowInTaskbar = false
        };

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
            Foreground = new SolidColorBrush(Color.FromRgb(38, 198, 184))
        });
        heading.Children.Add(new TextBlock
        {
            Text = "Pesquise na sua biblioteca sem internet ou consulte fontes online sem sair do Lyravoxen.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.FromRgb(177, 194, 205)),
            Margin = new Thickness(0, 3, 0, 0)
        });

        var aiModeRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, Margin = new Thickness(0, 9, 0, 0) };
        aiModeRow.Children.Add(new TextBlock
        {
            Text = "PREPARAÇÃO IA",
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Color.FromRgb(38, 198, 184)),
            Margin = new Thickness(0, 0, 10, 0)
        });
        var aiModeSelector = new System.Windows.Controls.ComboBox
        {
            Width = 290,
            MinHeight = 30,
            Background = new SolidColorBrush(Color.FromRgb(28, 43, 55)),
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
            Foreground = new SolidColorBrush(Color.FromRgb(177, 194, 205)),
            Margin = new Thickness(0, 5, 0, 0)
        };
        heading.Children.Add(aiPreparationStatus);
        AttachAiPreparationControls(aiModeSelector, aiPreparationStatus);
        root.Children.Add(heading);

        var searchRow = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var query = new TextBox
        {
            MinHeight = 40,
            FontSize = 15,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Nome da música, intérprete ou trecho da letra"
        };
        var localSearch = new Button
        {
            Content = "⌕ Buscar offline",
            MinHeight = 40,
            Margin = new Thickness(6, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6),
            Background = new SolidColorBrush(Color.FromRgb(23, 110, 104))
        };
        var onlineSearch = new Button
        {
            Content = "🌐 Buscar online",
            MinHeight = 40,
            Margin = new Thickness(4, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6)
        };
        Grid.SetColumn(localSearch, 1);
        Grid.SetColumn(onlineSearch, 2);
        searchRow.Children.Add(query);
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
            Foreground = new SolidColorBrush(Color.FromRgb(177, 194, 205)),
            Margin = new Thickness(0, 0, 0, 8)
        };
        var setupButton = new Button
        {
            Content = WhisperXSetupService.IsPrepared ? "↻ Verificar / reparar IA de canto" : "⚙ Preparar IA de canto automaticamente",
            MinHeight = 38,
            Padding = new Thickness(14, 6, 14, 6),
            HorizontalAlignment = WpfHorizontalAlignment.Left,
            Background = new SolidColorBrush(Color.FromRgb(23, 110, 104))
        };
        var setupHint = new TextBlock
        {
            Text = WhisperXSetupService.IsPrepared
                ? "Ambiente e modelo local encontrados. Você pode verificar novamente."
                : "Prepara Python, FFmpeg, WhisperX e o modelo português. A primeira preparação exige internet.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.FromRgb(151, 176, 190)),
            Margin = new Thickness(0, 4, 0, 0)
        };
        var setupPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        setupPanel.Children.Add(offlineStatus);
        setupPanel.Children.Add(setupButton);
        setupPanel.Children.Add(setupHint);
        offlineGrid.Children.Add(setupPanel);

        setupButton.Click += async (_, _) =>
        {
            var confirmation = System.Windows.MessageBox.Show(
                "O Lyravoxen vai preparar o ambiente local de IA. Na primeira vez, o Windows poderá instalar Python e FFmpeg para o usuário e baixar PyTorch, WhisperX e o modelo de alinhamento em português. Isso pode consumir vários gigabytes e levar algum tempo. Deseja continuar?",
                "Preparar IA de canto",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Information);
            if (confirmation != MessageBoxResult.Yes) return;

            using var setupCancellation = new CancellationTokenSource();
            var setupDialog = new Window
            {
                Title = "Preparação da IA de canto",
                Owner = panel,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 560,
                Height = 230,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                Background = background,
                Foreground = Brushes.White
            };
            var setupRoot = new StackPanel { Margin = new Thickness(18) };
            var setupStatus = new TextBlock
            {
                Text = "Iniciando preparação automática...",
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 12)
            };
            var setupBar = new System.Windows.Controls.ProgressBar
            {
                Height = 12,
                IsIndeterminate = true,
                Margin = new Thickness(0, 0, 0, 14)
            };
            var cancelSetup = new Button
            {
                Content = "Cancelar preparação",
                MinHeight = 36,
                HorizontalAlignment = WpfHorizontalAlignment.Right
            };
            RoutedEventHandler cancelHandler = (_, _) => setupCancellation.Cancel();
            cancelSetup.Click += cancelHandler;
            setupRoot.Children.Add(setupStatus);
            setupRoot.Children.Add(setupBar);
            setupRoot.Children.Add(cancelSetup);
            setupDialog.Content = setupRoot;
            setupButton.IsEnabled = false;
            setupDialog.Show();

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
                cancelSetup.Click += (_, _) => setupDialog.Close();
            }
            catch (OperationCanceledException)
            {
                setupStatus.Text = "Preparação cancelada. Execute novamente quando desejar; arquivos temporários incompletos serão descartados.";
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                cancelSetup.Click += (_, _) => setupDialog.Close();
            }
            catch (Exception ex)
            {
                setupStatus.Text = "Não foi possível concluir a preparação: " + ex.Message;
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                cancelSetup.Click += (_, _) => setupDialog.Close();
            }
            finally
            {
                setupButton.IsEnabled = true;
            }
        };

        var results = new ListBox
        {
            Background = new SolidColorBrush(Color.FromRgb(9, 17, 24)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(53, 80, 100)),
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
            Background = new SolidColorBrush(Color.FromRgb(23, 110, 104))
        };
        Grid.SetRow(loadLocal, 2);
        offlineGrid.Children.Add(loadLocal);
        offlineTab.Content = offlineGrid;

        var onlineTab = new TabItem { Header = "🌐 Pesquisa online" };
        var onlineGrid = new Grid { Margin = new Thickness(8) };
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var onlineHint = new TextBlock
        {
            Text = "A pesquisa online usa o navegador incorporado. Ela exige conexão; os resultados que você salvar na biblioteca poderão ser reutilizados offline.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.FromRgb(177, 194, 205)),
            Margin = new Thickness(0, 0, 0, 8)
        };
        onlineGrid.Children.Add(onlineHint);
        var browser = new WebView2 { DefaultBackgroundColor = System.Drawing.Color.FromArgb(9, 17, 24) };
        Grid.SetRow(browser, 1);
        onlineGrid.Children.Add(browser);
        onlineTab.Content = onlineGrid;

        tabs.Items.Add(offlineTab);
        tabs.Items.Add(onlineTab);
        Grid.SetRow(tabs, 2);
        root.Children.Add(tabs);

        var footer = new TextBlock
        {
            Text = "Modo híbrido: use a internet para descobrir; salve letras, referências e sincronizações para reutilizar localmente.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.FromRgb(177, 194, 205)),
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

        async Task SearchOnlineAsync()
        {
            var term = query.Text.Trim();
            if (term.Length == 0) return;
            tabs.SelectedItem = onlineTab;
            try
            {
                await browser.EnsureCoreWebView2Async();
                browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
                browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
                browser.CoreWebView2.Navigate("https://www.google.com/search?q=" + Uri.EscapeDataString(term + " música letra"));
            }
            catch (Exception ex)
            {
                onlineHint.Text = "Não foi possível abrir a pesquisa online: " + ex.Message;
            }
        }

        localSearch.Click += (_, _) => SearchOffline();
        onlineSearch.Click += async (_, _) => await SearchOnlineAsync();
        query.KeyDown += async (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            args.Handled = true;
            SearchOffline();
        };
        loadLocal.Click += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            panel.Close();
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };
        results.MouseDoubleClick += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            panel.Close();
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };

        panel.Content = root;
        panel.Closed += (_, _) =>
        {
            if (ReferenceEquals(_aiQuickPanel, panel)) _aiQuickPanel = null;
            try { browser.Dispose(); } catch { }
        };
        _aiQuickPanel = panel;
        panel.Show();
        query.Focus();
    }
}
