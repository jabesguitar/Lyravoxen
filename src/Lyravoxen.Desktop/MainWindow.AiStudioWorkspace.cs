using System.IO;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using Color = System.Windows.Media.Color;
using ListBox = System.Windows.Controls.ListBox;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using Orientation = System.Windows.Controls.Orientation;
using TextBox = System.Windows.Controls.TextBox;
using Microsoft.Web.WebView2.Wpf;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private bool _aiWorkspaceInitialized;
    private readonly AiEngineUpdateCatalogService _aiEngineCatalog = new();

    private Action<string>? _showAiStudioPanel;

    private void ShowLocalPlaybackRehearsal(string playbackPath,
        IReadOnlyList<(double Start, double End, string Text)> lines, int expectedLines)
    {
        // This player is deliberately isolated from all stage/remote players.
        var player = new System.Windows.Media.MediaPlayer();
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        var window = new Window { Owner = this, Title = "Ensaio local — NÃO É PROJEÇÃO",
            Width = 640, Height = 330, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var panel = new StackPanel { Margin = new Thickness(16) };
        var status = new TextBlock { Text = $"Candidato não validado — {lines.Count}/{expectedLines} linhas. Antecipação de 1 s.",
            TextWrapping = TextWrapping.Wrap };
        var text = new TextBlock { Text = "Aguardando reprodução…", FontSize = 30,
            TextWrapping = TextWrapping.Wrap, MinHeight = 115, Margin = new Thickness(0, 16, 0, 12) };
        var position = new TextBlock();
        var controls = new StackPanel { Orientation = Orientation.Horizontal };
        var play = new Button { Content = "Reproduzir", IsEnabled = false, Padding = new Thickness(10) };
        var pause = new Button { Content = "Pausar", IsEnabled = false, Padding = new Thickness(10) };
        var restart = new Button { Content = "Reiniciar", IsEnabled = false, Padding = new Thickness(10) };
        controls.Children.Add(play); controls.Children.Add(pause); controls.Children.Add(restart);
        panel.Children.Add(status); panel.Children.Add(text); panel.Children.Add(position); panel.Children.Add(controls);
        window.Content = panel;
        bool playing = false;
        player.MediaOpened += (_, _) => { play.IsEnabled = true; restart.IsEnabled = true; };
        player.MediaFailed += (_, e) => { timer.Stop(); playing = false; play.IsEnabled = false; pause.IsEnabled = false;
            restart.IsEnabled = false; status.Text = "Não foi possível reproduzir o WAV: " + e.ErrorException.Message; };
        player.MediaEnded += (_, _) => { playing = false; timer.Stop(); text.Text = "Fim do ensaio."; play.IsEnabled = false; pause.IsEnabled = false; };
        timer.Tick += (_, _) =>
        {
            if (!playing) return;
            var seconds = player.Position.TotalSeconds;
            position.Text = $"Posição: {seconds:0.00} s";
            var displayTime = seconds + 1.0;
            var line = lines.LastOrDefault(item => item.Start <= displayTime && item.End > displayTime);
            text.Text = string.IsNullOrEmpty(line.Text) ? "…" : line.Text;
        };
        play.Click += (_, _) => { player.Play(); playing = true; play.IsEnabled = false; pause.IsEnabled = true; timer.Start(); };
        pause.Click += (_, _) => { player.Pause(); playing = false; timer.Stop(); play.IsEnabled = true; pause.IsEnabled = false; };
        restart.Click += (_, _) => { player.Pause(); player.Position = TimeSpan.Zero; playing = false;
            timer.Stop(); text.Text = "Aguardando reprodução…"; position.Text = "Posição: 0,00 s"; play.IsEnabled = true; pause.IsEnabled = false; };
        try { player.Open(new Uri(playbackPath, UriKind.Absolute)); window.ShowDialog(); }
        finally { timer.Stop(); player.Close(); }
    }

    private void OpenAiStudioWorkspace(string initialPanel = "music")
    {
        if (_aiWorkspaceInitialized)
        {
            WorkspaceTabs.SelectedItem = AiWorkspaceTab;
            if (initialPanel == "updates") _showAiStudioPanel?.Invoke(initialPanel);
            return;
        }

        var accent = TryFindResource("Accent") as Brush ?? new SolidColorBrush(Color.FromRgb(0, 217, 245));
        var muted = TryFindResource("TextMuted") as Brush ?? new SolidColorBrush(Color.FromRgb(177, 194, 205));
        var border = TryFindResource("Brush_245B88") as Brush ?? new SolidColorBrush(Color.FromRgb(36, 91, 136));
        var surface = TryFindResource("Brush_071A3B") as Brush ?? new SolidColorBrush(Color.FromRgb(7, 26, 59));
        var preview = TryFindResource("Brush_020A18") as Brush ?? new SolidColorBrush(Color.FromRgb(2, 10, 24));
        var foreground = TryFindResource("Brush_F2F6F8") as Brush ?? Brushes.White;

        var root = new Grid { Margin = new Thickness(6) };
        // Preserve the application's outer navigation. Inside the Studio,
        // allocate nine tenths of the width to the selected workspace.
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(9, GridUnitType.Star) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 82 });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var header = new DockPanel { LastChildFill = true, Margin = new Thickness(4, 0, 4, 6) };
        var title = new TextBlock { Text = "Estúdio de Inteligência Artificial", FontSize = 20, FontWeight = FontWeights.Bold, Foreground = accent };
        System.Windows.Automation.AutomationProperties.SetAutomationId(title, "AiStudioReady");
        var subtitle = new TextBlock { Text = "Pesquisa, música, criação e motores atualizáveis — em português brasileiro.", Foreground = muted, Margin = new Thickness(0, 4, 0, 0) };
        var heading = new StackPanel();
        heading.Children.Add(title);
        heading.Children.Add(subtitle);
        var aiModeSelector = new System.Windows.Controls.ComboBox
        {
            Width = 330, MinHeight = 30, Margin = new Thickness(0, 4, 0, 0),
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Escolha como a IA prepara músicas e letras."
        };
        aiModeSelector.Items.Add("Offline — somente biblioteca e perfis locais");
        aiModeSelector.Items.Add("Híbrido — local primeiro, internet se necessário");
        aiModeSelector.Items.Add("Online — descoberta externa permitida");
        aiModeSelector.SelectedIndex = 1;
        var aiPreparationStatus = new TextBlock
        {
            Text = _lastAiPreparationMessage,
            Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0)
        };
        AttachAiPreparationControls(aiModeSelector, aiPreparationStatus);
        heading.Children.Add(aiModeSelector);
        heading.Children.Add(aiPreparationStatus);
        header.Children.Add(heading);
        Grid.SetColumnSpan(header, 2);
        root.Children.Add(header);

        var sidebar = new StackPanel { Background = surface, Margin = new Thickness(0, 0, 0, 4) };
        var contextualActions = new StackPanel { Margin = new Thickness(2, 4, 2, 2) };
        void AddSideActions(params Button[] buttons)
        {
            foreach (var button in buttons)
            {
                if (button.Content is string label)
                {
                    button.ToolTip ??= label;
                    System.Windows.Automation.AutomationProperties.SetName(button, label);
                    button.Content = new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center };
                }
                button.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
                button.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Stretch;
                button.Padding = new Thickness(3, 5, 3, 5);
                button.Margin = new Thickness(0, 0, 0, 4);
                contextualActions.Children.Add(button);
            }
        }
        var previewImage = new System.Windows.Shapes.Rectangle { Fill = Brushes.Black, Stretch = Stretch.Uniform };
        var previewCaption = new TextBlock { Text = "Telão fechado", FontSize = 10, Foreground = muted, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center };
        System.Windows.Automation.AutomationProperties.SetAutomationId(previewCaption, "AiStudioProjectionPreview");
        var outputPreview = new StackPanel { Margin = new Thickness(2, 4, 2, 0) };
        outputPreview.Children.Add(new TextBlock { Text = "PROJEÇÃO", FontSize = 10, Foreground = accent, TextAlignment = TextAlignment.Center });
        outputPreview.Children.Add(previewImage);
        outputPreview.Children.Add(previewCaption);
        outputPreview.SizeChanged += (_, _) => previewImage.Height = Math.Max(1, outputPreview.ActualWidth * 9 / 16);
        void RefreshProjectionMirror()
        {
            if (_projection is { IsVisible: true, Content: System.Windows.Media.Visual actual })
            {
                if (previewImage.Fill is not VisualBrush brush || !ReferenceEquals(brush.Visual, actual))
                    previewImage.Fill = new VisualBrush(actual) { Stretch = Stretch.Uniform };
                previewCaption.Text = "Saída própria";
            }
            else
            {
                previewImage.Fill = Brushes.Black;
                previewCaption.Text = "Telão fechado";
            }
        }
        var mirrorTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        mirrorTimer.Tick += (_, _) => RefreshProjectionMirror();
        AiWorkspaceHost.IsVisibleChanged += (_, _) =>
        {
            if (AiWorkspaceHost.IsVisible) { RefreshProjectionMirror(); mirrorTimer.Start(); }
            else { mirrorTimer.Stop(); previewImage.Fill = Brushes.Black; }
        };
        Closed += (_, _) => mirrorTimer.Stop();
        var nav = new Dictionary<string, Button>(StringComparer.Ordinal);
        var workspace = new Grid { Background = Brushes.Transparent };
        var status = new TextBlock { Text = "Estúdio pronto. Selecione uma área de trabalho.", Foreground = muted, Margin = new Thickness(4, 8, 4, 0), TextWrapping = TextWrapping.Wrap };
        System.Windows.Automation.AutomationProperties.SetAutomationId(status, "AiStudioStatus");
        var modules = new (string Id, string Label, string Hint)[]
        {
            ("music", "♫  IA MUSICAL", "Identificar, preparar e sincronizar gravações"),
            ("chat", "✦  CHAT LOCAL", "Conversar com modelo instalado neste computador"),
            ("research", "⌕  PESQUISA", "Pesquisa inteligente e fontes da internet"),
            ("images", "▧  IMAGENS", "Criação e edição de imagens com motores locais"),
            ("video", "▣  VÍDEOS", "Vídeos, animações e clipes"),
            ("projects", "▤  PROJETOS", "Histórico, filas e trabalhos"),
            ("engines", "⚙  MOTORES", "Modelos, runtimes, licenças e compatibilidade"),
            ("updates", "↻  ATUALIZAÇÕES", "Pesquisar versões e preparar upgrades verificados")
        };

        void ShowPanel(string id)
        {
            workspace.Children.Clear();
            contextualActions.Children.Clear();
            var panel = new Grid { Margin = new Thickness(3) };
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            var selected = modules.First(x => x.Id == id);
            var panelTitle = new TextBlock { Text = selected.Label, FontSize = 19, FontWeight = FontWeights.Bold, Foreground = accent };
            var panelHint = new TextBlock { Text = selected.Hint, Foreground = muted, Margin = new Thickness(0, 3, 0, 10) };
            var top = new StackPanel();
            top.Children.Add(panelTitle);
            top.Children.Add(panelHint);
            panel.Children.Add(top);

            UIElement body = id switch
            {
                "music" => BuildMusicPanel(),
                "chat" => BuildChatPanel(),
                "research" => BuildResearchPanel(),
                "images" => BuildGenerationPanel("IMAGENS", "Descreva a imagem em português. O conector ComfyUI será detectado e exibirá os workflows disponíveis.", "ComfyUI"),
                "video" => BuildGenerationPanel("VÍDEOS E ANIMAÇÕES", "Descreva o vídeo, duração e proporção. O motor Wan será avaliado conforme CPU, GPU e memória disponíveis.", "Wan 2.1"),
                "projects" => BuildProjectsPanel(),
                "engines" => BuildEnginePanel(),
                "updates" => BuildUpdatesPanel(),
                _ => new TextBlock { Text = "Área não disponível.", Foreground = foreground }
            };
            Grid.SetRow(body, 1);
            panel.Children.Add(body);
            workspace.Children.Add(panel);
            status.Text = selected.Hint;
            foreach (var item in nav)
                item.Value.BorderBrush = item.Key == id ? accent : border;
        }

        UIElement BuildMusicPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var url = new TextBox { MinHeight = 42, FontSize = 15, Padding = new Thickness(10), ToolTip = "Cole o link do YouTube ou informe título e intérprete." };
            Grid.SetRow(url, 0);
            grid.Children.Add(url);
            var open = new Button { Content = new TextBlock { Text = "Preparar música", TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center }, Padding = new Thickness(3, 6, 3, 6), Margin = new Thickness(0, 0, 0, 4), Background = accent, ToolTip = "Preparar música" };
            var local = new Button { Content = new TextBlock { Text = "Pesquisar biblioteca", TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center }, Padding = new Thickness(3, 6, 3, 6), ToolTip = "Pesquisar biblioteca" };
            System.Windows.Automation.AutomationProperties.SetAutomationId(open, "AiMusicPrepareAction");
            System.Windows.Automation.AutomationProperties.SetAutomationId(local, "AiMusicLibraryAction");
            contextualActions.Children.Add(open);
            contextualActions.Children.Add(local);
            var results = new ListBox { Background = preview, Foreground = foreground, BorderBrush = border };
            System.Windows.Automation.AutomationProperties.SetAutomationId(results, "AiMusicResults");
            Grid.SetRow(results, 2);
            grid.Children.Add(results);
            var setupPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 6) };
            var setupButton = new Button
            {
                Content = WhisperXSetupService.IsPrepared ? "Verificar / reparar IA de canto" : "Preparar IA de canto automaticamente",
                Padding = new Thickness(12, 7, 12, 7), Background = accent
            };
            var setupStatus = new TextBlock
            {
                Text = WhisperXSetupService.IsPrepared ? "WhisperX pt-BR preparado." : "WhisperX ainda não preparado.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center
            };
            var setupBar = new System.Windows.Controls.ProgressBar { Height = 10, Width = 140, IsIndeterminate = true, Visibility = Visibility.Collapsed, Margin = new Thickness(8, 0, 0, 0) };
            var cancelSetup = new Button { Content = "Cancelar", Padding = new Thickness(8, 5, 8, 5), Visibility = Visibility.Collapsed, Margin = new Thickness(8, 0, 0, 0) };
            setupPanel.Children.Add(setupButton);
            setupPanel.Children.Add(setupStatus);
            setupPanel.Children.Add(setupBar);
            setupPanel.Children.Add(cancelSetup);
            Grid.SetRow(setupPanel, 3);
            grid.Children.Add(setupPanel);
            CancellationTokenSource? setupCancellation = null;
            cancelSetup.Click += CancelSetup;
            setupButton.Click += async (_, _) =>
            {
                if (System.Windows.MessageBox.Show("Preparar ou reparar o ambiente local de IA de canto? A primeira instalação baixa dependências e modelos.", "Preparar IA de canto", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
                setupCancellation?.Dispose();
                setupCancellation = new CancellationTokenSource();
                setupStatus.Visibility = Visibility.Visible;
                setupBar.Visibility = Visibility.Visible;
                cancelSetup.Visibility = Visibility.Visible;
                setupButton.IsEnabled = false;
                setupStatus.Text = "Preparando Python, FFmpeg e alinhador...";
                try
                {
                    await WhisperXSetupService.PrepareAsync(new Progress<string>(message => setupStatus.Text = message), setupCancellation.Token);
                    setupStatus.Text = "IA de canto preparada e verificada.";
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                }
                catch (OperationCanceledException) { setupStatus.Text = "Preparação cancelada. Nenhum motor ativo foi substituído."; }
                catch (Exception ex) { setupStatus.Text = "Falha na preparação: " + ex.Message; }
                finally { setupButton.IsEnabled = true; setupBar.Visibility = Visibility.Collapsed; cancelSetup.Visibility = Visibility.Collapsed; }
            };
            void CancelSetup(object? sender, RoutedEventArgs e) => setupCancellation?.Cancel();
            var mvtPanel = new StackPanel { Margin = new Thickness(0, 8, 0, 6) };
            mvtPanel.Children.Add(new TextBlock { Text = "Alinhamento experimental com mVocalToolkit — áudio local", Foreground = accent, FontWeight = FontWeights.SemiBold });
            var mvtLyrics = new TextBox { MinHeight = 68, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(8), Margin = new Thickness(0, 6, 0, 6), ToolTip = "Cole a letra exata da gravação selecionada." };
            mvtPanel.Children.Add(mvtLyrics);
            var mvtLyricsSource = new TextBlock { Text = "Letra digitada ou colada manualmente.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) };
            mvtPanel.Children.Add(mvtLyricsSource);
            var mvtActions = new WrapPanel();
            var mvtModelSelector = new System.Windows.Controls.ComboBox { Width = 250, MinHeight = 34, IsEnabled = false, DisplayMemberPath = nameof(MVocalToolkitModel.Name), ToolTip = "Modelo anunciado pelo catálogo Portuguese do serviço local." };
            var mvtCheck = new Button { Content = "Verificar modelos", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0) };
            var mvtChooseAudio = new Button { Content = "Selecionar áudio", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0) };
            var mvtImportLyrics = new Button { Content = "Importar letra/legenda", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0) };
            var mvtAlign = new Button { Content = "Alinhar letra", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0), Background = accent };
            var mvtRefresh = new Button { Content = "Consultar tarefa", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0), IsEnabled = false };
            var mvtCancel = new Button { Content = "Cancelar tarefa", Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(6, 0, 0, 0), IsEnabled = false };
            mvtActions.Children.Add(mvtModelSelector);
            mvtActions.Children.Add(mvtCheck);
            mvtActions.Children.Add(mvtChooseAudio);
            mvtActions.Children.Add(mvtImportLyrics);
            mvtActions.Children.Add(mvtAlign);
            mvtActions.Children.Add(mvtRefresh);
            mvtActions.Children.Add(mvtCancel);
            mvtPanel.Children.Add(mvtActions);
            var mvtFilePath = new TextBlock { Text = "Nenhum áudio local selecionado.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0) };
            var mvtStatus = new TextBlock { Text = "Este teste não envia nada à projeção. Para comparar motores, use o mesmo vocal stem WAV e a mesma letra.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) };
            mvtPanel.Children.Add(mvtFilePath);
            mvtPanel.Children.Add(mvtStatus);
            var mvtPreview = new TextBox
            {
                MinHeight = 48, MaxHeight = 112, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(6), Text = "O resultado estruturado de palavras e fonemas aparecerá aqui após concluir o job."
            };
            mvtPanel.Children.Add(mvtPreview);
            var turboPanel = new System.Windows.Controls.Border
            {
                Margin = new Thickness(0, 8, 0, 0), Padding = new Thickness(8),
                BorderBrush = accent, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8)
            };
            var turboStack = new StackPanel();
            turboStack.Children.Add(new TextBlock
            {
                Text = "Turbo-Lyrics CTC PT-BR — experimental / CPU", Foreground = accent,
                FontWeight = FontWeights.SemiBold
            });
            var turboActions = new WrapPanel { Margin = new Thickness(0, 6, 0, 4) };
            var turboPrepare = new Button
            {
                Content = TurboLyricsLocalService.IsPrepared ? "Verificar/Reparar motor CTC" : "Preparar motor CTC (CPU)",
                Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 6, 0)
            };
            var turboChooseStem = new Button
            {
                Content = "Selecionar vocal stem WAV", Padding = new Thickness(8, 6, 8, 6),
                Margin = new Thickness(0, 0, 6, 0)
            };
            var turboLayerBox = new System.Windows.Controls.ComboBox
            {
                MinWidth = 150, MinHeight = 32, Margin = new Thickness(0, 0, 6, 0),
                ToolTip = "Escolha a camada correspondente ao stem selecionado. Use um WAV isolado por camada para criar âncoras independentes."
            };
            turboLayerBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "Voz principal", Tag = "lead" });
            turboLayerBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "Backing vocal", Tag = "backing" });
            turboLayerBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "Ad-lib", Tag = "adlib" });
            turboLayerBox.SelectedIndex = 0;
            var turboAlign = new Button
            {
                Content = "Alinhar em modo sombra", Padding = new Thickness(8, 6, 8, 6),
                Background = accent, IsEnabled = false, Margin = new Thickness(0, 0, 6, 0)
            };
            var turboCancel = new Button
            {
                Content = "Cancelar", Padding = new Thickness(8, 6, 8, 6), IsEnabled = false
            };
            var turboChoosePlayback = new Button
            {
                Content = "Selecionar instrumental WAV", Padding = new Thickness(8, 6, 8, 6),
                Margin = new Thickness(6, 0, 6, 0)
            };
            var turboAlignPlayback = new Button
            {
                Content = "Comparar vocal × playback", Padding = new Thickness(8, 6, 8, 6),
                IsEnabled = false
            };
            turboActions.Children.Add(turboPrepare);
            turboActions.Children.Add(turboChooseStem);
            turboActions.Children.Add(turboLayerBox);
            turboActions.Children.Add(turboAlign);
            turboActions.Children.Add(turboChoosePlayback);
            turboActions.Children.Add(turboAlignPlayback);
            turboActions.Children.Add(turboCancel);
            var turboRehearse = new Button { Content = "Ensaiar letra com playback (local)", IsEnabled = false, Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 4, 0, 4) };
            var turboAudioLabel = new TextBlock
            {
                Text = "Nenhum vocal stem WAV selecionado.", Foreground = muted,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 3)
            };
            var turboStatus = new TextBlock
            {
                Text = "Modelo PT-BR de fala, não treinado em canto. Requer voz isolada. Resultado sempre NeedsReview; não altera a projeção.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 5)
            };
            var turboPreview = new TextBox
            {
                MinHeight = 72, MaxHeight = 140, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(6), Text = "A prévia de palavras e os motivos do gate aparecerão aqui."
            };
            var turboPlaybackLabel = new TextBlock
            {
                Text = "Nenhum instrumental WAV selecionado.", Foreground = muted,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 3)
            };
            var turboPlaybackStatus = new TextBlock
            {
                Text = "A comparação vocal → instrumental será somente diagnóstica, uma camada por execução, e exigirá revisão humana.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 5)
            };
            var turboPlaybackPreview = new TextBox
            {
                MinHeight = 56, MaxHeight = 150, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(6), Text = "Offsets, similaridade e segmentos serão exibidos aqui."
            };
            turboStack.Children.Add(turboActions);
            turboStack.Children.Add(turboAudioLabel);
            turboStack.Children.Add(turboStatus);
            turboStack.Children.Add(turboPreview);
            turboStack.Children.Add(turboPlaybackLabel);
            turboStack.Children.Add(turboPlaybackStatus);
            turboStack.Children.Add(turboPlaybackPreview);
            turboStack.Children.Add(turboRehearse);
            turboPanel.Child = turboStack;
            mvtPanel.Children.Add(turboPanel);
            // The experimental engines remain available, but must not consume
            // the music search/results area when their controls are not needed.
            var advancedScroll = new ScrollViewer
            {
                Content = mvtPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MaxHeight = 100,
                CanContentScroll = false
            };
            // Size the optional controls from the actual viewport, reserving
            // room for the main music result list even while expanded.
            grid.SizeChanged += (_, _) => advancedScroll.MaxHeight = Math.Clamp(grid.ActualHeight * 0.18, 36, 180);
            var advanced = new Expander
            {
                Header = "Motores complementares — alinhamento e diagnóstico local",
                IsExpanded = false,
                Content = advancedScroll,
                Foreground = foreground,
                Margin = new Thickness(0, 4, 0, 2)
            };
            System.Windows.Automation.AutomationProperties.SetAutomationId(advanced, "AiMusicAdvancedEngines");
            Grid.SetRow(advanced, 4);
            grid.Children.Add(advanced);
            var mvtClient = new MVocalToolkitClient();
            string? mvtAudioPath = null;
            string? mvtJobId = null;
            string? mvtJobAudioPath = null;
            string? mvtJobLyrics = null;
            string? mvtJobAudioSha256 = null;
            string? mvtJobLyricsSha256 = null;
            string? turboAudioPath = null;
            string? turboJobAudioPath = null;
            string? turboPlaybackAudioPath = null;
            string? turboJobAudioSha256 = null;
            string? turboJobLyricsSha256 = null;
            MVocalToolkitAlignmentPreview? latestMvtPreview = null;
            TurboLyricsAlignmentPreview? latestTurboPreview = null;
            CancellationTokenSource? turboOperationCancellation = null;
            bool turboOperationBusy = false;
            Func<Task>? rehearseAction = null;
            void ClearRehearsal() { rehearseAction = null; turboRehearse.IsEnabled = false; }

            void RefreshTurboControls()
            {
                var idle = !turboOperationBusy;
                turboPrepare.IsEnabled = idle;
                turboChooseStem.IsEnabled = idle;
                turboChoosePlayback.IsEnabled = idle;
                turboLayerBox.IsEnabled = idle;
                turboAlign.IsEnabled = idle && TurboLyricsLocalService.IsPrepared &&
                    !string.IsNullOrWhiteSpace(turboAudioPath);
                var selectedLayer = (turboLayerBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "lead";
                turboAlignPlayback.IsEnabled = idle &&
                    latestTurboPreview is { CanApply: true, NeedsReview: true } &&
                    !string.IsNullOrWhiteSpace(turboPlaybackAudioPath) &&
                    string.Equals(selectedLayer, latestTurboPreview.OccurrenceCues.FirstOrDefault()?.Layer ?? "lead", StringComparison.Ordinal) &&
                    string.Equals(turboJobLyricsSha256, ComputeLyricsSha256(mvtLyrics.Text.Trim()), StringComparison.OrdinalIgnoreCase);
                turboCancel.IsEnabled = turboOperationBusy && turboOperationCancellation is not null;
                turboRehearse.IsEnabled = idle && rehearseAction is not null;
            }

            bool TryBeginTurboOperation(bool cancellable)
            {
                if (turboOperationBusy) return false;
                ClearRehearsal();
                turboOperationBusy = true;
                turboOperationCancellation = cancellable ? new CancellationTokenSource() : null;
                RefreshTurboControls();
                return true;
            }

            void EndTurboOperation()
            {
                turboOperationCancellation?.Dispose();
                turboOperationCancellation = null;
                turboOperationBusy = false;
                RefreshTurboControls();
            }

            turboLayerBox.SelectionChanged += (_, _) =>
            {
                ClearRehearsal();
                var selectedLayer = (turboLayerBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "lead";
                var previewLayer = latestTurboPreview?.OccurrenceCues.FirstOrDefault()?.Layer ?? "lead";
                if (!string.Equals(selectedLayer, previewLayer, StringComparison.Ordinal))
                {
                    turboAlignPlayback.IsEnabled = false;
                    turboPlaybackStatus.Text = "A camada selecionada mudou. Execute novamente o alinhamento do vocal stem antes de comparar.";
                }
                else
                {
                    RefreshTurboControls();
                }
            };
            mvtLyrics.TextChanged += (_, _) =>
            {
                ClearRehearsal();
                if (latestTurboPreview is not null &&
                    !string.Equals(turboJobLyricsSha256, ComputeLyricsSha256(mvtLyrics.Text.Trim()), StringComparison.OrdinalIgnoreCase))
                {
                    latestTurboPreview = null;
                    turboPlaybackPreview.Clear();
                    turboPlaybackStatus.Text = "A letra mudou; execute novamente o alinhamento vocal.";
                    turboPreview.Text = "Prévia anterior obsoleta; execute novamente o CTC.";
                    turboStatus.Text = "Prévia anterior obsoleta; execute novamente o CTC.";
                }
                RefreshTurboControls();
            };

            static async Task<string> ComputeAudioSha256Async(
                string path, CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                    1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(
                    System.Security.Cryptography.HashAlgorithmName.SHA256);
                var buffer = new byte[1024 * 1024];
                int read;
                while ((read = await stream.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false)) > 0)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    hash.AppendData(buffer, 0, read);
                }
                cancellationToken.ThrowIfCancellationRequested();
                return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
            }

            static string ComputeLyricsSha256(string lyrics) =>
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(lyrics))).ToLowerInvariant();

            void RenderPairedShadowComparison()
            {
                if (latestMvtPreview is null || latestTurboPreview is null)
                    return;
                if (!latestMvtPreview.CanReview || !latestTurboPreview.CanApply)
                {
                    turboStatus.Text = "Comparação pareada bloqueada: pelo menos um motor não passou seu gate individual. Ambos permanecem em NeedsReview.";
                    return;
                }
                if (string.IsNullOrWhiteSpace(mvtJobAudioSha256) ||
                    string.IsNullOrWhiteSpace(mvtJobLyricsSha256) ||
                    string.IsNullOrWhiteSpace(turboJobAudioSha256) ||
                    string.IsNullOrWhiteSpace(turboJobLyricsSha256))
                {
                    turboStatus.Text = "Comparação bloqueada: fingerprint de áudio/letra ausente.";
                    return;
                }

                var report = LyricEngineShadowComparisonService.Compare(
                    new LyricEngineShadowEvidence(latestMvtPreview.Engine, latestMvtPreview.Version,
                        mvtJobAudioSha256, mvtJobLyricsSha256, latestMvtPreview.Words),
                    new LyricEngineShadowEvidence(latestTurboPreview.Engine, latestTurboPreview.Version,
                        turboJobAudioSha256, turboJobLyricsSha256, latestTurboPreview.Words));
                var lines = new List<string>
                {
                    "",
                    "COMPARAÇÃO PAREADA — mVocalToolkit × Turbo-Lyrics",
                    "Áudio idêntico: " + (string.Equals(mvtJobAudioSha256, turboJobAudioSha256, StringComparison.OrdinalIgnoreCase) ? "SIM" : "NÃO"),
                    "Letra idêntica: " + (string.Equals(mvtJobLyricsSha256, turboJobLyricsSha256, StringComparison.OrdinalIgnoreCase) ? "SIM" : "NÃO"),
                    "Comparável: " + (report.IsComparable ? "SIM" : "NÃO"),
                    "NeedsReview: SIM | Promoção automática: NÃO"
                };
                if (report.TimingComparison is { } comparison)
                    lines.Add($"Palavras correspondentes: {comparison.MatchedWordCount} | faltantes: {comparison.MissingFromVocalCount} | extras: {comparison.ExtraInVocalCount} | drift: {comparison.CumulativeDriftMilliseconds?.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) ?? "n/d"} ms");
                if (report.ShadowReport?.Observations.FirstOrDefault() is { } observation)
                    lines.Add($"Divergência lexical: {observation.HasLexicalDivergence} | divergência temporal: {observation.HasTimingDivergence}");
                lines.AddRange(report.Issues);
                turboPreview.Text += Environment.NewLine + string.Join(Environment.NewLine, lines);
                turboStatus.Text = report.IsComparable
                    ? "Comparação concluída. Resultado apenas diagnóstico; revisão humana obrigatória e timeline original preservada."
                    : "Comparação bloqueada por identidade ou validação. Nenhum resultado foi aplicado.";
            }

            void RenderMvtResult(MVocalToolkitJob job)
            {
                if (!string.Equals(job.Status, "done", StringComparison.OrdinalIgnoreCase)) return;
                if (string.IsNullOrWhiteSpace(mvtJobAudioPath) || string.IsNullOrWhiteSpace(mvtJobLyrics))
                {
                    mvtStatus.Text = "Snapshot do áudio/letra ausente; resultado bloqueado."; return;
                }
                try
                {
                    var preview = MVocalToolkitResultParser.Parse(job.RawJson, mvtJobAudioPath, mvtJobLyrics);
                    latestMvtPreview = preview;
                    RenderPairedShadowComparison();
                    var lines = new List<string>
                    {
                        $"Motor: {preview.Engine} | modelo: {preview.Model} | versão: {preview.Version}",
                        $"Item: {(preview.ItemOk ? "OK" : "FALHOU")} | caminho do arquivo: {(preview.AudioIdentityMatched ? "CONFIRMADO" : "DIVERGENTE")} (sem fingerprint acústico)",
                        $"Letra: {(preview.LexicallyMatched ? "EXATA" : "DIVERGENTE")} | timeline: {(preview.TimelineValid ? "VÁLIDA" : "INVÁLIDA")} | candidato para revisão: {(preview.CanReview ? "SIM" : "NÃO")}",
                        "Gate de produção: DESABILITADO até benchmark humano/acústico PT-BR cantado. Revisão humana obrigatória.",
                        $"Diagnóstico: agreement={preview.Agreement?.ToString("0.000") ?? "n/d"} | confidence={preview.Confidence?.ToString("0.000") ?? "n/d"} | determinacy={preview.Determinacy?.ToString("0.000") ?? "n/d"} | monotonicity={preview.Monotonicity?.ToString("0.000") ?? "n/d"} | skipped_phonemes={preview.SkippedPhonemes}",
                        "", "Palavras (máximo 24):"
                    };
                    lines.AddRange(preview.Words.Take(24).Select(word =>
                        $"{word.StartSeconds:0.000}–{word.EndSeconds:0.000}  {word.Text}  score={word.AlignmentScore?.ToString("0.000") ?? "n/d"}"));
                    lines.Add(""); lines.Add("Fonemas (máximo 40):");
                    lines.AddRange(preview.Phonemes.Take(40).Select(phone =>
                        $"{phone.StartSeconds:0.000}–{phone.EndSeconds:0.000}  {phone.Text}  conf={phone.Confidence?.ToString("0.000") ?? "n/d"}"));
                    if (preview.Issues.Count > 0) { lines.Add(""); lines.Add("Avisos/pendências:"); lines.AddRange(preview.Issues); }
                    mvtPreview.Text = string.Join(Environment.NewLine, lines);
                    mvtStatus.Text = preview.CanReview
                        ? "Resultado mVocalToolkit elegível para revisão humana. Não aplicado à timeline nem à projeção."
                        : "Resultado bloqueado por validação estrutural/lexical. Timeline e projeção preservadas.";
                }
                catch (Exception ex) { mvtStatus.Text = "Falha ao interpretar mVocalToolkit: " + ex.Message; mvtPreview.Text = ex.ToString(); }
            }
            mvtCheck.Click += async (_, _) =>
            {
                mvtCheck.IsEnabled = false;
                try
                {
                    var check = await mvtClient.CheckAsync();
                    mvtStatus.Text = check.Message + Environment.NewLine + "Versão: " + check.Version + " | GPU: " + check.Gpu;
                    mvtModelSelector.ItemsSource = check.PortugueseModels;
                    mvtModelSelector.IsEnabled = check.PortugueseModels.Count > 0;
                    mvtModelSelector.SelectedIndex = check.PortugueseModels.Count > 0 ? 0 : -1;
                }
                finally { mvtCheck.IsEnabled = true; }
            };
            mvtChooseAudio.Click += async (_, _) =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Selecione a gravação para alinhar",
                    Filter = "Áudio compatível|*.wav;*.mp3;*.flac;*.ogg;*.opus;*.m4a;*.aac|Todos os arquivos|*.*",
                    CheckFileExists = true,
                    Multiselect = false
                };
                if (dialog.ShowDialog() != true) return;
                try
                {
                    var imported = await AiStudioAttachmentStore.ImportAsync(
                        dialog.FileName, Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments"));
                    mvtAudioPath = imported.FilePath;
                    latestMvtPreview = null;
                    mvtJobAudioSha256 = null;
                    mvtJobLyricsSha256 = null;
                    mvtFilePath.Text = imported.OriginalFileName + " | " +
                        (imported.SizeBytes / 1024) + " KiB | SHA-256 " + imported.Sha256[..12];
                    mvtStatus.Text = "Áudio importado e validado no armazenamento comum da Aba IA. O alinhamento usa a cópia local.";
                }
                catch (Exception ex)
                {
                    mvtStatus.Text = "Não foi possível importar o áudio: " + ex.Message;
                }
            };
            mvtImportLyrics.Click += async (_, _) =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Importar letra ou legenda",
                    Filter = "Letras e legendas|*.txt;*.lrc;*.srt;*.vtt|Todos os arquivos|*.*",
                    CheckFileExists = true, Multiselect = false
                };
                if (dialog.ShowDialog() != true) return;
                try
                {
                    var imported = await AiStudioAttachmentStore.ImportAsync(
                        dialog.FileName, Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments"),
                        AiStudioTextAttachmentReader.DefaultMaximumBytes);
                    var extracted = await AiStudioTextAttachmentReader.ReadAsync(imported);
                    if (extracted.Truncated)
                    {
                        mvtStatus.Text = "A letra/legenda excede o limite de 12.000 caracteres e não foi aplicada. Divida o arquivo para preservar o conteúdo integral.";
                        return;
                    }
                    mvtLyrics.Text = extracted.Text;
                    mvtLyricsSource.Text = "Fonte importada: " + imported.OriginalFileName +
                        " | SHA-256 " + imported.Sha256[..12];
                    mvtStatus.Text = "Letra/legenda importada integralmente. Confira se corresponde exatamente à gravação antes de alinhar.";
                }
                catch (Exception ex)
                {
                    mvtStatus.Text = "Não foi possível importar a letra/legenda: " + ex.Message;
                }
            };
            mvtAlign.Click += async (_, _) =>
            {
                if (mvtAudioPath is null || mvtModelSelector.SelectedItem is not MVocalToolkitModel model)
                {
                    mvtStatus.Text = "Verifique os modelos Portuguese, selecione um modelo e escolha um áudio local.";
                    return;
                }
                if (!model.Installed && System.Windows.MessageBox.Show("O mVocalToolkit pode baixar o modelo selecionado na primeira execução. Deseja continuar?", "Baixar modelo de alinhamento", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
                mvtAlign.IsEnabled = false;
                try
                {
                    mvtJobAudioPath = Path.GetFullPath(mvtAudioPath);
                    mvtJobLyrics = mvtLyrics.Text;
                    latestMvtPreview = null;
                    mvtJobAudioSha256 = await ComputeAudioSha256Async(mvtJobAudioPath);
                    mvtJobLyricsSha256 = ComputeLyricsSha256(mvtJobLyrics.Trim());
                    mvtPreview.Text = "Job enviado. Aguarde a conclusão e consulte o status para carregar palavras/fonemas.";
                    var job = await mvtClient.AlignAsync(mvtJobAudioPath, mvtJobLyrics, model.Id, "pt");
                    mvtJobId = job.Id;
                    mvtStatus.Text = "Tarefa enviada. ID: " + job.Id + " | " + job.Status;
                    mvtRefresh.IsEnabled = true;
                    mvtCancel.IsEnabled = true;
                }
                catch (Exception ex) { mvtStatus.Text = "Alinhamento não iniciado: " + ex.Message; }
                finally { mvtAlign.IsEnabled = true; }
            };
            mvtRefresh.Click += async (_, _) =>
            {
                if (mvtJobId is null) return;
                try
                {
                    var job = await mvtClient.GetJobAsync(mvtJobId);
                    mvtStatus.Text = "Tarefa " + job.Id + " | Estado: " + job.Status + " | Etapa: " + job.Stage + " | Progresso: " + (job.Progress <= 1 ? job.Progress * 100 : job.Progress).ToString("N0") + "% | " + job.Message;
                    if (string.Equals(job.Status, "done", StringComparison.OrdinalIgnoreCase)) RenderMvtResult(job);
                    if (job.Status is "done" or "failed" or "cancelled")
                    {
                        mvtRefresh.IsEnabled = false;
                        mvtCancel.IsEnabled = false;
                        mvtStatus.Text += Environment.NewLine + "Resultado bruto disponível para inspeção; ainda não importado à timeline do palco.";
                    }
                }
                catch (Exception ex) { mvtStatus.Text = "Não foi possível consultar a tarefa: " + ex.Message; }
            };
            mvtCancel.Click += async (_, _) =>
            {
                if (mvtJobId is null) return;
                try
                {
                    await mvtClient.CancelJobAsync(mvtJobId);
                    mvtStatus.Text = "Solicitação de cancelamento enviada para " + mvtJobId + ".";
                }
                catch (Exception ex) { mvtStatus.Text = "Falha ao cancelar tarefa: " + ex.Message; }
            };
            turboChooseStem.Click += async (_, _) =>
            {
                if (turboOperationBusy) return;
                var dialog = new OpenFileDialog
                {
                    Title = "Selecione a voz isolada (vocal stem) em WAV PCM",
                    Filter = "Vocal stem WAV|*.wav", CheckFileExists = true, Multiselect = false
                };
                if (dialog.ShowDialog() != true || !TryBeginTurboOperation(cancellable: false)) return;
                try
                {
                    var imported = await AiStudioAttachmentStore.ImportAsync(
                        dialog.FileName, Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments"));
                    if (imported.MediaType != "audio/wav")
                        throw new InvalidDataException("O vocal stem precisa ser WAV PCM válido.");
                    _ = WaveAudioMetadataReader.Read(imported.FilePath);
                    turboAudioPath = imported.FilePath;
                    latestTurboPreview = null;
                    turboPreview.Text = "Novo vocal stem selecionado. Execute o alinhamento CTC.";
                    turboAlignPlayback.IsEnabled = false;
                    turboPlaybackPreview.Clear();
                    turboPlaybackStatus.Text = "Selecione/alinha novamente o vocal stem antes de comparar com o instrumental.";
                    turboJobAudioSha256 = null;
                    turboJobLyricsSha256 = null;
                    turboAudioLabel.Text = imported.OriginalFileName + " | " +
                        (imported.SizeBytes / 1024) + " KiB | SHA-256 " + imported.Sha256[..12];
                    turboStatus.Text = "Vocal stem importado e validado no armazenamento comum. O resultado continuará NeedsReview.";
                }
                catch (Exception ex)
                {
                    turboStatus.Text = "Não foi possível importar o vocal stem: " + ex.Message +
                        " A seleção anterior, se existente, foi preservada.";
                }
                finally { EndTurboOperation(); }
            };
            turboCancel.Click += (_, _) => turboOperationCancellation?.Cancel();
            turboPrepare.Click += async (_, _) =>
            {
                if (turboOperationBusy) return;
                if (!WhisperXSetupService.IsPrepared)
                {
                    turboStatus.Text = "Prepare primeiro a IA de canto WhisperX pt-BR. O motor CTC reutiliza o modelo já instalado."; return;
                }
                if (System.Windows.MessageBox.Show(
                    "Preparar turbo-lyrics v0.1.0 em ambiente Python separado? Instala PyTorch CPU e dependências, reutiliza o checkpoint português já baixado pelo WhisperX e não altera o ambiente WhisperX. O checkpoint é de fala, não foi treinado em canto. Continuar?",
                    "Preparar alinhador CTC experimental", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
                if (!TryBeginTurboOperation(cancellable: true)) return;
                turboPreview.Text = "Preparando ambiente CPU isolado...";
                try
                {
                    await TurboLyricsLocalService.PrepareAsync(new Progress<string>(message => turboStatus.Text = message), turboOperationCancellation!.Token);
                    turboStatus.Text = "Motor CTC preparado. Selecione um vocal stem WAV para executar em modo sombra.";
                    turboPrepare.Content = "Verificar/Reparar motor CTC";
                }
                catch (OperationCanceledException) { turboStatus.Text = "Preparação cancelada. Nenhuma versão ativa foi substituída."; }
                catch (Exception ex) { turboStatus.Text = "Falha ao preparar turbo-lyrics: " + ex.Message; }
                finally { EndTurboOperation(); }
            };
            turboAlign.Click += async (_, _) =>
            {
                if (turboOperationBusy) return;
                if (!TurboLyricsLocalService.IsPrepared || string.IsNullOrWhiteSpace(turboAudioPath)) { turboStatus.Text = "Prepare o motor e selecione um vocal stem WAV."; return; }
                if (string.IsNullOrWhiteSpace(mvtLyrics.Text)) { turboStatus.Text = "Cole a letra exata da gravação no campo de letra acima."; return; }
                if (System.Windows.MessageBox.Show(
                    "Confirma que o arquivo selecionado contém voz isolada (vocal stem), e não a mixagem completa? O resultado será somente uma prévia para revisão; nada será enviado à projeção.",
                    "Confirmar vocal stem", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
                if (!TryBeginTurboOperation(cancellable: true)) return;
                var expectedLayer = (turboLayerBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "lead";
                var capturedLyrics = mvtLyrics.Text;
                turboPlaybackPreview.Clear();
                turboPreview.Text = "Executando CTC em CPU para a camada " + expectedLayer + ". A timeline original permanece intacta...";
                try
                {
                    turboJobAudioPath = Path.GetFullPath(turboAudioPath);
                    latestTurboPreview = null;
                    turboJobAudioSha256 = await ComputeAudioSha256Async(turboJobAudioPath, turboOperationCancellation!.Token);
                    turboJobLyricsSha256 = ComputeLyricsSha256(capturedLyrics.Trim());
                    var preview = await TurboLyricsLocalService.AlignReferenceAsync(turboJobAudioPath, capturedLyrics,
                        new Progress<string>(message => turboStatus.Text = message), turboOperationCancellation!.Token, expectedLayer);
                    turboOperationCancellation!.Token.ThrowIfCancellationRequested();
                    if (!string.Equals(turboJobLyricsSha256, ComputeLyricsSha256(mvtLyrics.Text.Trim()), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("A letra mudou durante o CTC; a prévia obsoleta não será exibida.");
                    latestTurboPreview = preview;
                    var lines = new List<string>
                    {
                        "Gate: " + (preview.GatePassed ? "APROVADO" : "REPROVADO"),
                        "Correspondência lexical: " + (preview.LexicallyMatched ? "EXATA" : "DIVERGENTE"),
                        "Caminho do arquivo: " + (preview.AudioIdentityMatched ? "CONFIRMADO (sem fingerprint acústico)" : "DIVERGENTE"),
                        "Timeline: " + (preview.TimelineValid ? "VÁLIDA" : "INVÁLIDA"),
                        "Elegível para revisão: " + (preview.CanApply ? "SIM" : "NÃO"),
                        "Revisão humana obrigatória: " + (preview.NeedsReview ? "SIM" : "NÃO"),
                        "Camada vocal: " + (preview.OccurrenceCues.FirstOrDefault()?.Layer ?? expectedLayer),
                        "Palavras: " + preview.Words.Count,
                        "Score médio do gate: " + (preview.MeanGateScore?.ToString("0.000") ?? "n/d"), "", "Prévia (máximo 30 palavras):"
                    };
                    if (preview.OccurrenceCues.Count == preview.Words.Count)
                        lines.AddRange(preview.OccurrenceCues.Take(30).Select(cue =>
                            $"W{cue.WordIndex + 1}/occ{cue.OccurrenceNumber}/S{cue.SectionIndex}:{cue.SectionLabel ?? "sem seção"}/LAYER={cue.Layer}/L{cue.LineIndex + 1}  {cue.StartSeconds:0.000}–{cue.EndSeconds:0.000}  {cue.Text}  CTC={cue.CtcScore?.ToString("0.000") ?? "n/d"}"));
                    else
                        lines.AddRange(preview.Words.Take(30).Select(word =>
                            $"{word.StartSeconds:0.000}–{word.EndSeconds:0.000}  {word.Text}  CTC={word.AlignmentScore?.ToString("0.000") ?? "n/d"}"));
                    if (preview.Issues.Count > 0) { lines.Add(""); lines.Add("Pendências:"); lines.AddRange(preview.Issues); }
                    turboPreview.Text = string.Join(Environment.NewLine, lines);
                    RenderPairedShadowComparison();
                    turboStatus.Text = preview.CanApply
                        ? "Gate aprovado. Resultado disponível somente para revisão humana; não foi aplicado à timeline."
                        : "Resultado bloqueado pelo gate ou pelas validações. A timeline do palco não foi alterada.";
                }
                catch (OperationCanceledException) { turboStatus.Text = "Alinhamento cancelado. A timeline original foi preservada."; }
                catch (Exception ex) { turboStatus.Text = "Falha no alinhamento CTC: " + ex.Message; }
                finally { EndTurboOperation(); }
            };
            turboChoosePlayback.Click += async (_, _) =>
            {
                if (turboOperationBusy) return;
                var dialog = new OpenFileDialog
                {
                    Title = "Selecione o áudio instrumental de playback em WAV PCM",
                    Filter = "Playback WAV|*.wav", CheckFileExists = true, Multiselect = false
                };
                if (dialog.ShowDialog() != true || !TryBeginTurboOperation(cancellable: false)) return;
                try
                {
                    var imported = await AiStudioAttachmentStore.ImportAsync(
                        dialog.FileName, Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments"));
                    if (imported.MediaType != "audio/wav")
                        throw new InvalidDataException("O playback precisa ser um arquivo WAV válido.");
                    _ = WaveAudioMetadataReader.Read(imported.FilePath);
                    turboPlaybackAudioPath = imported.FilePath;
                    turboPlaybackLabel.Text = imported.OriginalFileName + " | " +
                        (imported.SizeBytes / 1024) + " KiB | SHA-256 " + imported.Sha256[..12];
                    turboPlaybackPreview.Clear();
                    turboPlaybackStatus.Text = "Instrumental importado. A comparação só será liberada após um vocal stem alinhado e elegível para revisão.";
                }
                catch (Exception ex)
                {
                    turboPlaybackStatus.Text = "Não foi possível importar o instrumental: " + ex.Message +
                        " A seleção anterior, se existente, foi preservada.";
                }
                finally { EndTurboOperation(); }
            };
            turboRehearse.Click += async (_, _) =>
            {
                var action = rehearseAction;
                if (turboOperationBusy || action is null) return;
                turboRehearse.IsEnabled = false;
                try { await action(); }
                catch (Exception ex) { ClearRehearsal(); turboPlaybackStatus.Text = "Ensaio indisponível: " + ex.Message; }
                finally { RefreshTurboControls(); }
            };
            turboAlignPlayback.Click += async (_, _) =>
            {
                if (turboOperationBusy) return;
                if (latestTurboPreview is not { CanApply: true, NeedsReview: true } preview ||
                    string.IsNullOrWhiteSpace(turboJobAudioPath) ||
                    string.IsNullOrWhiteSpace(turboPlaybackAudioPath) ||
                    preview.OccurrenceCues.Count != preview.Words.Count)
                {
                    turboPlaybackStatus.Text = "Conclua um alinhamento vocal elegível e selecione um instrumental WAV. A correspondência lexical/temporal precisa estar íntegra.";
                    return;
                }

                var selectedLayer = (turboLayerBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "lead";
                var previewLayer = preview.OccurrenceCues.FirstOrDefault()?.Layer ?? "lead";
                if (!string.Equals(selectedLayer, previewLayer, StringComparison.Ordinal))
                {
                    turboPlaybackStatus.Text = "A camada selecionada não corresponde à prévia. Execute novamente o CTC para esta camada.";
                    return;
                }
                var segmentBuild = VocalReferenceSegmentBuilder.Build(preview.OccurrenceCues
                    .Select(cue => new VocalPlaybackOccurrenceSpan(
                        cue.SectionIndex, cue.StanzaIndex, cue.StartSeconds, cue.EndSeconds, cue.Layer))
                    .ToArray());
                if (!segmentBuild.IsValid)
                {
                    turboPlaybackStatus.Text = "Segmentação vocal bloqueada: " + segmentBuild.ReasonCode +
                        ". Revise os cabeçalhos [Verso], [Refrão] e a separação das estrofes.";
                    turboPlaybackPreview.Clear();
                    return;
                }
                var segments = segmentBuild.Segments.ToArray();

                var currentLyricsHash = ComputeLyricsSha256(mvtLyrics.Text.Trim());
                if (string.IsNullOrWhiteSpace(turboJobLyricsSha256) ||
                    !string.Equals(currentLyricsHash, turboJobLyricsSha256, StringComparison.OrdinalIgnoreCase))
                {
                    turboPlaybackStatus.Text = "A letra foi alterada depois do alinhamento vocal. Execute novamente o CTC antes de comparar o instrumental.";
                    return;
                }

                var vocalPath = Path.GetFullPath(turboJobAudioPath);
                var playbackPath = Path.GetFullPath(turboPlaybackAudioPath);
                if (string.Equals(vocalPath, playbackPath,
                    OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                {
                    turboPlaybackStatus.Text = "A referência vocal e o instrumental precisam ser arquivos independentes.";
                    return;
                }

                if (!TryBeginTurboOperation(cancellable: true)) return;
                var token = turboOperationCancellation!.Token;
                turboPlaybackPreview.Text = "Extraindo características temporais do vocal e do instrumental. Nenhuma timeline será alterada...";
                try
                {
                    var vocalHashBefore = await ComputeAudioSha256Async(vocalPath, token);
                    var playbackHashBefore = await ComputeAudioSha256Async(playbackPath, token);
                    if (string.Equals(vocalHashBefore, playbackHashBefore, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("O vocal e o instrumental têm conteúdo idêntico; selecione fontes independentes.");
                    var vocalPcmReason = AcousticAnchorCandidateProducer.ValidateWavPcm(vocalPath, token);
                    var playbackPcmReason = AcousticAnchorCandidateProducer.ValidateWavPcm(playbackPath, token);
                    if (vocalPcmReason is not null || playbackPcmReason is not null)
                        throw new InvalidDataException("WAV PCM inválido: vocal=" + (vocalPcmReason ?? "ok") +
                            "; instrumental=" + (playbackPcmReason ?? "ok"));
                    if (string.IsNullOrWhiteSpace(turboJobAudioSha256) ||
                        !string.Equals(vocalHashBefore, turboJobAudioSha256, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("O vocal stem foi alterado depois do alinhamento CTC; execute o alinhamento novamente.");
                    var vocalFrames = await Task.Run(
                        () => LocalAudioFingerprintService.ExtractTemporalChromaFrames(vocalPath, cancellationToken: token), token);
                    var playbackFrames = await Task.Run(
                        () => LocalAudioFingerprintService.ExtractTemporalChromaFrames(playbackPath, cancellationToken: token), token);
                    token.ThrowIfCancellationRequested();
                    var vocalHashAfter = await ComputeAudioSha256Async(vocalPath, token);
                    var playbackHashAfter = await ComputeAudioSha256Async(playbackPath, token);
                    if (!string.Equals(vocalHashBefore, vocalHashAfter, StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(playbackHashBefore, playbackHashAfter, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Um dos arquivos de áudio mudou durante a extração; comparação cancelada.");

                    var vocalProvenance = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(vocalFrames, token);
                    var playbackProvenance = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(playbackFrames, token);
                    // Keep the original revision; edits during async work invalidate this diagnostic.
                    var lyricRevisionId = currentLyricsHash;
                    if (!string.Equals(ComputeLyricsSha256(mvtLyrics.Text.Trim()), lyricRevisionId, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("A letra foi alterada durante a extração; execute o alinhamento novamente.");
                    var cancellationGenerationId = Guid.NewGuid().ToString("N");
                    var vocalSourceId = "vocal:" + vocalHashBefore;
                    var playbackSourceId = "playback:" + playbackHashBefore;
                    var trackIdentity = "track:" + playbackHashBefore;
                    var session = new AiSyncIncrementalSessionContract.Session(
                        Guid.NewGuid().ToString("N"), playbackHashBefore, 1,
                        AiSyncIncrementalSessionContract.State.Queued, 0, 0)
                    {
                        Binding = new AiSyncIncrementalSessionContract.SourceBinding(
                            vocalSourceId, playbackSourceId, trackIdentity, lyricRevisionId,
                            cancellationGenerationId, vocalProvenance, playbackProvenance)
                        {
                            VocalAudioSha256 = vocalHashBefore,
                            PlaybackAudioSha256 = playbackHashBefore
                        }
                    };
                    var orchestrator = new VocalPlaybackIncrementalSessionOrchestrator((sourcePath, cancellationToken) =>
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if (string.Equals(sourcePath, vocalPath, StringComparison.Ordinal))
                            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocalFrames);
                        if (string.Equals(sourcePath, playbackPath, StringComparison.Ordinal))
                            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(playbackFrames);
                        throw new InvalidOperationException("O orquestrador solicitou uma fonte de áudio não vinculada.");
                    });
                    var result = await orchestrator.AlignAsync(
                        session, 1, playbackHashBefore, trackIdentity, lyricRevisionId,
                        cancellationGenerationId, vocalSourceId, playbackSourceId,
                        vocalPath, playbackPath, segments, token);

                    var evidence = result.CandidateEvidence;
                    var evidenceArtifactEmitted = evidence is { EvidenceArtifactSha256.Length: > 0 };
                    var lines = new List<string>
                    {
                        "Estado da sessão: " + result.Session.CurrentState,
                        "Resultado: " + result.ReasonCode,
                        "Candidato comparável: " + (result.IsComparable ? "SIM" : "NÃO"),
                        "Revisão humana obrigatória: " + (result.NeedsReview ? "SIM" : "NÃO"),
                        "Promoção para timeline: " + (result.CanPromoteToTimeline ? "PERMITIDA" : "BLOQUEADA — sem evidência assinada"),
                        "Âncoras diagnósticas: " + (result.Map?.Anchors.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0"),
                        "Segmentos comparáveis: " + result.Segments.Count(segment => segment.IsComparable) + "/" + segments.Length,
                        "SHA vocal: " + vocalHashBefore[..12] + " | SHA playback: " + playbackHashBefore[..12],
                        "Proveniência vocal: " + vocalProvenance[..12] + " | playback: " + playbackProvenance[..12],
                        "Artefato acústico: " + (evidenceArtifactEmitted ? "UNSIGNED" : "NÃO EMITIDO"),
                        "SHA-256 do artefato: " + (evidenceArtifactEmitted ? evidence!.EvidenceArtifactSha256 : "n/d"),
                        "Produtor: " + (evidence?.ProducerId ?? "n/d") + " | versão: " + (evidence?.ProducerVersion ?? "n/d"),
                        "Método: " + (evidence?.MethodId ?? "n/d"),
                        "Resultado do produtor: " + (evidence?.ReasonCode ?? result.ReasonCode),
                        "Evidência do produtor comparável: " + (evidence?.IsComparable == true ? "SIM" : "NÃO"),
                        "Revisão humana da evidência: " + (evidence?.NeedsReview == true ? "OBRIGATÓRIA" : "NÃO DISPONÍVEL"),
                        "Assinatura/confiança: " + (evidenceArtifactEmitted
                            ? "UNSIGNED; sem assinatura independente; não elegível para VocalToInstrumentalAnchorMapper."
                            : "sem artefato assinado; não elegível para VocalToInstrumentalAnchorMapper."),
                        "A timeline, as cues ativas e a projeção permaneceram intactas."
                    };
                    lines.AddRange(result.Segments.Select(segment =>
                        segment.SectionId + "/" + segment.OccurrenceId + " | playback " +
                        (segment.PlaybackStartSeconds?.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) ?? "n/d") +
                        " s | similaridade " +
                        (segment.Similarity?.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) ?? "n/d") +
                        " | margem " +
                        (segment.Margin?.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) ?? "n/d") +
                        " | " + segment.ReasonCode));

                    var localGroundTruth = await Task.Run(
                        () => LocalVocalInstrumentalGroundTruthRepository.LoadMatchingFromDefaultDirectory(
                            vocalHashBefore, playbackHashBefore), token);
                    lines.Add("Ground truth local: " + localGroundTruth.ReasonCode);
                    lines.Add("Manifest SHA-256: " + (localGroundTruth.ManifestSha256.Length == 64
                        ? localGroundTruth.ManifestSha256 : "n/d"));
                    lines.Add("Evidências de direitos/consentimento schema 2: " +
                        (localGroundTruth.RightsEvidenceComplete ? "SIM" : "NÃO"));
                    lines.Add("Trust anchor do host: " +
                        (localGroundTruth.TrustEstablished ? "VERIFICADO" : "NÃO PROVISIONADO — diagnóstico apenas"));
                    if (evidence is not null && localGroundTruth.GroundTruth is { IsSuccess: true } groundTruth)
                    {
                        var transferEvaluation = await Task.Run(
                            () => VocalInstrumentalTransferEvaluator.Evaluate(evidence, groundTruth, cancellationToken: token), token);
                        lines.Add("Avaliação contra ground truth: " + transferEvaluation.ReasonCode);
                        if (transferEvaluation.IsComparable)
                        {
                            var culture = System.Globalization.CultureInfo.InvariantCulture;
                            lines.Add("Cobertura adjudicada: " + transferEvaluation.CoveragePercent.ToString("0.0", culture) +
                                "% (" + transferEvaluation.MatchedEventCount + "/" + transferEvaluation.GroundTruthEventCount + ")");
                            lines.Add("Omissões: " + transferEvaluation.OmissionCount +
                                " | extras: " + transferEvaluation.ExtraCount);
                            lines.Add("Erro alvo P50/P95/máximo (ms): " +
                                (transferEvaluation.MedianAbsoluteTargetErrorMilliseconds?.ToString("0.0", culture) ?? "n/d") + " / " +
                                (transferEvaluation.P95AbsoluteTargetErrorMilliseconds?.ToString("0.0", culture) ?? "n/d") + " / " +
                                (transferEvaluation.MaximumAbsoluteTargetErrorMilliseconds?.ToString("0.0", culture) ?? "n/d"));
                            lines.Add("Drift (ms/min): " +
                                (transferEvaluation.DriftMillisecondsPerMinute?.ToString("0.0", culture) ?? "n/d"));
                            lines.AddRange(VocalInstrumentalTransferDiagnostics.DescribeMatches(transferEvaluation));
                            lines.Add("Sessão candidata: " + transferEvaluation.CandidateSessionId +
                                " | artefato: " + transferEvaluation.CandidateArtifactSha256);
                        }
                        else
                        {
                            lines.Add("Avaliação bloqueada: " + string.Join(", ", transferEvaluation.ValidationErrors));
                        }
                    }
                    else
                    {
                        lines.Add(VocalInstrumentalTransferDiagnostics.DescribeUnavailable(localGroundTruth));
                    }
                    lines.Add("Aceite 6/9: NÃO PROMOVIDO — diagnóstico somente; sem trust anchor e sem revisão humana final.");

                    token.ThrowIfCancellationRequested();
                    if (!string.Equals(ComputeLyricsSha256(mvtLyrics.Text.Trim()), lyricRevisionId, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("A letra foi alterada durante a comparação; o diagnóstico obsoleto não será exibido.");
                    // Local rehearsal only: transfer the start/end of each lyric line
                    // strictly within its own occurrence's two diagnostic anchors.
                    // No WordCue, active timeline, Holyrics, remote or projection call.
                    if (result.IsComparable && result.Map is { IsComparable: true, NeedsReview: true } candidateMap &&
                        PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(candidateMap, out var transfer, token))
                    {
                        var rehearsalLines = new List<(double Start, double End, string Text)>();
                        var culture = System.Globalization.CultureInfo.InvariantCulture;
                        foreach (var group in preview.OccurrenceCues.GroupBy(cue =>
                            (cue.SectionIndex, cue.StanzaIndex, cue.LineIndex)))
                        {
                            var sectionId = "section-" + group.Key.SectionIndex.ToString("D3", culture) +
                                (previewLayer == "lead" ? "" : "-layer-" + previewLayer);
                            var occurrenceId = sectionId + "-stanza-" + group.Key.StanzaIndex.ToString("D3", culture);
                            var start = group.Min(cue => cue.StartSeconds);
                            var end = group.Max(cue => cue.EndSeconds);
                            if (!transfer!(sectionId, occurrenceId,
                                start, end, out var mappedStart, out var mappedEnd)) continue;
                            rehearsalLines.Add((mappedStart, mappedEnd,
                                string.Join(" ", group.OrderBy(cue => cue.WordIndex).Select(cue => cue.Text))));
                        }
                        var expectedLines = preview.OccurrenceCues.Select(cue =>
                            (cue.SectionIndex, cue.StanzaIndex, cue.LineIndex)).Distinct().Count();
                        lines.Add($"Ensaio local: {rehearsalLines.Count}/{expectedLines} linhas mapeadas, sem extrapolação.");
                        if (rehearsalLines.Count > 0)
                        {
                            var capturedLines = rehearsalLines.OrderBy(line => line.Start).ToArray();
                            rehearseAction = async () =>
                            {
                                if (!ReferenceEquals(latestTurboPreview, preview) ||
                                    !string.Equals(ComputeLyricsSha256(mvtLyrics.Text.Trim()), lyricRevisionId, StringComparison.OrdinalIgnoreCase) ||
                                    !string.Equals(turboPlaybackAudioPath, playbackPath, StringComparison.OrdinalIgnoreCase))
                                    throw new InvalidDataException("A referência mudou; execute a comparação novamente.");
                                if (!TryBeginTurboOperation(cancellable: true)) return;
                                try
                                {
                                    var reviewToken = turboOperationCancellation!.Token;
                                    var hash = await ComputeAudioSha256Async(playbackPath, reviewToken);
                                    if (!string.Equals(hash, playbackHashBefore, StringComparison.OrdinalIgnoreCase) ||
                                        !string.Equals(ComputeLyricsSha256(mvtLyrics.Text.Trim()), lyricRevisionId, StringComparison.OrdinalIgnoreCase) ||
                                        !ReferenceEquals(latestTurboPreview, preview))
                                        throw new InvalidDataException("Áudio ou letra mudou; refaça a comparação.");
                                    reviewToken.ThrowIfCancellationRequested();
                                    ShowLocalPlaybackRehearsal(playbackPath, capturedLines, expectedLines);
                                }
                                finally { EndTurboOperation(); }
                            };
                        }
                    }
                    turboPlaybackPreview.Text = string.Join(Environment.NewLine, lines);
                    turboPlaybackStatus.Text = result.IsComparable
                        ? "Mapa vocal → instrumental produzido somente como candidato. Revisão humana obrigatória; nada foi aplicado ao palco."
                        : "A comparação se absteve ou foi bloqueada. Consulte os motivos; nenhuma timeline foi alterada.";
                }
                catch (OperationCanceledException)
                {
                    turboPlaybackStatus.Text = "Comparação vocal → instrumental cancelada. Timeline e projeção preservadas.";
                }
                catch (Exception ex)
                {
                    turboPlaybackStatus.Text = "Falha na comparação vocal → instrumental: " + ex.Message;
                    turboPlaybackPreview.Text = ex.ToString();
                }
                finally { EndTurboOperation(); }
            };
            var note = new TextBlock { Text = "Regra de palco: o caminho do arquivo não equivale a fingerprint acústico. Sem validação real da gravação e revisão humana, não projetar letra. mVocalToolkit e Turbo-Lyrics permanecem em modo sombra.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            Grid.SetRow(note, 5);
            grid.Children.Add(note);
            void SearchLibrary()
            {
                var term = url.Text.Trim();
                results.ItemsSource = _library.SelectMany(f => f.Videos)
                    .Where(v => (v.TrackName + " " + v.Artist + " " + v.Title + " " + v.FullLyrics).Contains(term, StringComparison.CurrentCultureIgnoreCase))
                    .Take(100)
                    .Select(v => LibraryLabel(v) + (v.Cues.Count > 0 ? " · " + v.Cues.Count + " frases" : " · sem sincronização"))
                    .ToList();
                status.Text = "Pesquisa local concluída. Nenhuma conexão foi usada.";
            }
            local.Click += (_, _) => SearchLibrary();
            open.Click += async (_, _) =>
            {
                var value = url.Text.Trim();
                if (value.Length < 5) { status.Text = "Cole um link ou informe música e intérprete."; return; }
                if (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
                {
                    status.Text = "Abrindo música e iniciando preparação preventiva...";
                    WorkspaceTabs.SelectedIndex = 0;
                    await LoadVideoAsync(value, true);
                }
                else status.Text = "Para carregar automaticamente, cole o link da gravação. A busca por título será integrada ao catálogo de música.";
            };
            return grid;
        }

        UIElement BuildChatPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var status = new TextBlock
            {
                Text = LocalChatRuntimeService.IsInstalled
                    ? "Modelo local verificado. Inicie o chat para conversar sem internet."
                    : "O motor local ainda não foi instalado. A primeira preparação baixa runtime e modelo (aprox. 420 MB).",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
            };
            grid.Children.Add(status);

            var conversation = new TextBox
            {
                IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontSize = 14,
                Padding = new Thickness(10), Background = preview, Foreground = foreground,
                BorderBrush = border
            };
            Grid.SetRow(conversation, 1);
            grid.Children.Add(conversation);

            var input = new TextBox
            {
                MinHeight = 82, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontSize = 14,
                Padding = new Thickness(10), Margin = new Thickness(0, 8, 0, 8),
                ToolTip = "Escreva sua pergunta. Ctrl+Enter envia."
            };
            Grid.SetRow(input, 2);

            grid.Children.Add(input);

            var pendingAttachments = new List<AiStudioAttachment>();
            var attachmentList = new ListBox
            {
                Height = 64, MinWidth = 220, Margin = new Thickness(0, 4, 8, 4),
                Background = preview, Foreground = foreground, BorderBrush = border,
                DisplayMemberPath = nameof(AiStudioAttachment.OriginalFileName)
            };
            var attachmentButtons = new WrapPanel { Margin = new Thickness(0, 2, 0, 4) };
            var attach = new Button
            {
                Content = "Anexar arquivos", Padding = new Thickness(10, 6, 10, 6),
                Margin = new Thickness(0, 0, 8, 0)
            };
            var removeAttachment = new Button
            {
                Content = "Remover anexo", Padding = new Thickness(10, 6, 10, 6),
                IsEnabled = false
            };
            var attachmentStatus = new TextBlock
            {
                Text = "Até 8 arquivos por envio. O modelo local atual lê texto/código; mídia binária fica guardada, mas requer motor visual/áudio próprio.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 4)
            };
            attachmentButtons.Children.Add(attach);
            attachmentButtons.Children.Add(removeAttachment);
            var attachmentPanel = new StackPanel();
            attachmentPanel.Children.Add(attachmentButtons);
            attachmentPanel.Children.Add(attachmentList);
            attachmentPanel.Children.Add(attachmentStatus);
            Grid.SetRow(attachmentPanel, 3);
            grid.Children.Add(attachmentPanel);

            void RefreshAttachmentList()
            {
                attachmentList.ItemsSource = null;
                attachmentList.ItemsSource = pendingAttachments.ToArray();
                removeAttachment.IsEnabled = attachmentList.SelectedItem is AiStudioAttachment;
                attachmentStatus.Text = pendingAttachments.Count == 0
                    ? "Até 8 arquivos por envio. O modelo local atual lê texto/código; mídia binária fica guardada, mas requer motor visual/áudio próprio."
                    : "Anexos preparados: " + pendingAttachments.Count + "/8. Texto/código será incluído no contexto; imagem/áudio/vídeo/documentos binários ficam guardados e identificados, mas não são interpretados pelo Qwen3 textual.";
            }
            attachmentList.SelectionChanged += (_, _) =>
                removeAttachment.IsEnabled = attachmentList.SelectedItem is AiStudioAttachment;
            attach.Click += async (_, _) =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Anexar arquivos à conversa",
                    Multiselect = true,
                    Filter = "Arquivos suportados|*.png;*.jpg;*.jpeg;*.gif;*.webp;*.bmp;*.tif;*.tiff;*.wav;*.mp3;*.flac;*.ogg;*.opus;*.m4a;*.aac;*.mp4;*.mov;*.m4v;*.mkv;*.webm;*.avi;*.pdf;*.docx;*.xlsx;*.pptx;*.rtf;*.txt;*.md;*.csv;*.json;*.xml;*.yaml;*.yml;*.log;*.srt;*.vtt;*.lrc;*.ini;*.toml;*.sql;*.cs;*.py;*.js;*.ts;*.html;*.css;*.sh;*.mid;*.midi;*.zip|Todos os arquivos|*.*"
                };
                if (dialog.ShowDialog() != true) return;
                var storage = Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments");
                var added = 0;
                var errors = new List<string>();
                foreach (var file in dialog.FileNames)
                {
                    if (pendingAttachments.Count >= 8)
                    {
                        errors.Add("Limite de 8 anexos por mensagem atingido.");
                        break;
                    }
                    try
                    {
                        var imported = await AiStudioAttachmentStore.ImportAsync(file, storage);
                        pendingAttachments.Add(imported);
                        added++;
                    }
                    catch (Exception ex) { errors.Add(Path.GetFileName(file) + ": " + ex.Message); }
                }
                RefreshAttachmentList();
                attachmentStatus.Text = (added > 0 ? added + " arquivo(s) anexado(s). " : "") +
                    (errors.Count > 0 ? string.Join(" | ", errors.Take(3)) : attachmentStatus.Text);
            };
            removeAttachment.Click += (_, _) =>
            {
                if (attachmentList.SelectedItem is AiStudioAttachment selected)
                    pendingAttachments.RemoveAll(item => item.Id == selected.Id);
                RefreshAttachmentList();
            };

            var buttons = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
            var install = new Button
            {
                Content = "Preparar motor e modelo local",
                Padding = new Thickness(12, 8, 12, 8), Background = accent,
                Margin = new Thickness(0, 0, 8, 0)
            };
            var send = new Button
            {
                Content = "Enviar mensagem",
                Padding = new Thickness(12, 8, 12, 8), Background = accent,
                Margin = new Thickness(0, 0, 8, 0)
            };
            var stop = new Button
            {
                Content = "Parar motor",
                Padding = new Thickness(12, 8, 12, 8),
                IsEnabled = LocalChatRuntimeService.IsRunning
            };
            System.Windows.Automation.AutomationProperties.SetAutomationId(send, "AiChatSendAction");
            AddSideActions(install, send, stop);

            async Task RefreshConversationAsync()
            {
                var history = await LocalChatRuntimeService.LoadHistoryAsync();
                conversation.Clear();
                foreach (var message in history)
                {
                    var role = message.Role == "assistant" ? "LYRAVOXEN" : "VOCÊ";
                    conversation.AppendText("[" + message.CreatedAt.ToLocalTime().ToString("HH:mm") + "] " +
                        role + Environment.NewLine + message.Content + Environment.NewLine + Environment.NewLine);
                }
                conversation.ScrollToEnd();
            }

            install.Click += async (_, _) =>
            {
                install.IsEnabled = false;
                send.IsEnabled = false;
                status.Text = "Preparando runtime CPU e modelo GGUF. O download inicial precisa de internet; depois o chat funciona localmente.";
                try
                {
                    var progress = new Progress<LocalChatProgress>(value =>
                    {
                        var percent = value.Percent.HasValue ? " " + value.Percent.Value.ToString("N0") + "%" : "";
                        status.Text = value.Stage + percent +
                            (value.TotalBytes.HasValue ? " (" + (value.BytesReceived / (1024d * 1024d)).ToString("N0") +
                                " / " + (value.TotalBytes.Value / (1024d * 1024d)).ToString("N0") + " MB)" : "");
                    });
                    await LocalChatRuntimeService.EnsureInstalledAsync(progress);
                    status.Text = "Runtime e modelo verificados por SHA-256. Iniciando inferência local...";
                    await LocalChatRuntimeService.StartAsync();
                    stop.IsEnabled = true;
                    status.Text = "Chat local ativo. As mensagens são processadas em 127.0.0.1; nenhuma API externa é chamada.";
                }
                catch (Exception ex)
                {
                    status.Text = "Não foi possível preparar/iniciar o chat local: " + ex.Message;
                }
                finally
                {
                    install.IsEnabled = true;
                    send.IsEnabled = true;
                }
            };

            async Task SendMessageAsync()
            {
                var message = input.Text.Trim();
                if (message.Length == 0 && pendingAttachments.Count == 0) return;
                if (message.Length == 0) message = "Analise os arquivos anexados e explique o que é possível concluir.";
                var prompt = new System.Text.StringBuilder(message);
                foreach (var attachment in pendingAttachments)
                {
                    if (attachment.Category is "text" or "code")
                    {
                        AiStudioTextAttachmentContent extracted;
                        try { extracted = await AiStudioTextAttachmentReader.ReadAsync(attachment); }
                        catch (Exception ex)
                        {
                            status.Text = "Não foi possível ler o anexo " + attachment.OriginalFileName + ": " + ex.Message;
                            return;
                        }
                        prompt.AppendLine().AppendLine().Append("[Arquivo: ").Append(extracted.FileName).AppendLine("]");
                        prompt.AppendLine(extracted.Text);
                    }
                    else
                    {
                        prompt.AppendLine().AppendLine()
                            .Append("[Anexo armazenado: ").Append(attachment.OriginalFileName)
                            .Append("; categoria=").Append(attachment.Category)
                            .Append("; tipo=").Append(attachment.MediaType)
                            .Append("; tamanho=").Append(attachment.SizeBytes).AppendLine(" bytes]");
                        prompt.Append("O modelo Qwen3 local desta conversa é somente textual e não interpretou os bytes deste anexo.");
                    }
                }
                if (prompt.Length > 48_000)
                {
                    status.Text = "O conteúdo combinado ultrapassa o limite de segurança do chat. Remova anexos ou reduza os arquivos.";
                    return;
                }
                send.IsEnabled = false;
                install.IsEnabled = false;
                status.Text = "Gerando resposta no modelo local...";
                try
                {
                    await LocalChatRuntimeService.SendAsync(prompt.ToString());
                    input.Clear();
                    pendingAttachments.Clear();
                    RefreshAttachmentList();
                    await RefreshConversationAsync();
                    status.Text = "Resposta produzida localmente. Internet não utilizada.";
                    stop.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    status.Text = "Falha no chat local: " + ex.Message;
                }
                finally
                {
                    send.IsEnabled = true;
                    install.IsEnabled = true;
                }
            }

            send.Click += async (_, _) => await SendMessageAsync();
            input.KeyDown += async (_, e) =>
            {
                if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
                {
                    e.Handled = true;
                    await SendMessageAsync();
                }
            };
            stop.Click += async (_, _) =>
            {
                stop.IsEnabled = false;
                await LocalChatRuntimeService.StopAsync();
                status.Text = "Motor local encerrado. O histórico permanece salvo neste computador.";
            };

            _ = RefreshConversationAsync();
            return grid;
        }

        UIElement BuildResearchPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            var row = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var query = new TextBox { MinHeight = 38, FontSize = 14, Padding = new Thickness(8), ToolTip = "Pesquise músicas, letras, Bíblia, referências ou assuntos gerais." };
            var searchScopeSelector = new System.Windows.Controls.ComboBox
            {
                MinHeight = 38, Width = 156, Margin = new Thickness(8, 0, 0, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                ToolTip = "Escolha o tipo de pesquisa."
            };
            searchScopeSelector.Items.Add("Pesquisa geral");
            searchScopeSelector.Items.Add("Música e letras");
            searchScopeSelector.Items.Add("Referências bíblicas");
            searchScopeSelector.SelectedIndex = 0;
            var search = new Button { Content = "Pesquisar na internet", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(8, 0, 0, 0) };
            Grid.SetColumn(searchScopeSelector, 1);
            row.Children.Add(query);
            row.Children.Add(searchScopeSelector);
            System.Windows.Automation.AutomationProperties.SetAutomationId(search, "AiResearchSearchAction");
            AddSideActions(search);
            grid.Children.Add(row);

            var navigationRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var backButton = new Button { Content = "Voltar", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
            var forwardButton = new Button { Content = "Avançar", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
            var refreshButton = new Button { Content = "Atualizar", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
            var addressBar = new TextBox { MinHeight = 34, Padding = new Thickness(8), ToolTip = "Digite um endereço HTTP/HTTPS ou termos para pesquisar." };
            var goButton = new Button { Content = "Ir", Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(4, 0, 0, 0) };
            var youtubeButton = new Button { Content = "YouTube", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(4, 0, 0, 0) };
            navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(youtubeButton, 5);
            AddSideActions(youtubeButton);
            Grid.SetColumn(backButton, 0);
            Grid.SetColumn(forwardButton, 1);
            Grid.SetColumn(refreshButton, 2);
            Grid.SetColumn(addressBar, 3);
            Grid.SetColumn(goButton, 4);
            navigationRow.Children.Add(addressBar);
            AddSideActions(backButton, forwardButton, refreshButton, goButton);
            Grid.SetRow(navigationRow, 1);
            grid.Children.Add(navigationRow);

            var researchAttachments = new List<AiStudioAttachment>();
            var sourceList = new ListBox
            {
                Height = 64, Margin = new Thickness(0, 4, 0, 4),
                Background = preview, Foreground = foreground, BorderBrush = border,
                DisplayMemberPath = nameof(AiStudioAttachment.OriginalFileName)
            };
            var sourcePreview = new TextBox
            {
                MinHeight = 44, MaxHeight = 80, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(8), ToolTip = "Prévia limitada do arquivo textual selecionado."
            };
            var sourceQuestion = new TextBox
            {
                MinHeight = 48, MaxHeight = 72, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(8),
                ToolTip = "Pergunte sobre os arquivos locais selecionados."
            };
            var sourceAnswer = new TextBox
            {
                MinHeight = 54, MaxHeight = 104, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(8), Margin = new Thickness(0, 4, 0, 0)
            };
            var sourceStatus = new TextBlock
            {
                Text = "Até 8 fontes textuais locais. A consulta usa Qwen3 local e não envia os arquivos à internet.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 4)
            };
            var sourceButtons = new WrapPanel();
            var attachSources = new Button { Content = "Anexar fontes locais", Padding = new Thickness(9, 5, 9, 5), Margin = new Thickness(0, 0, 6, 0) };
            var removeSource = new Button { Content = "Remover fonte", Padding = new Thickness(9, 5, 9, 5), IsEnabled = false, Margin = new Thickness(0, 0, 6, 0) };
            var askSources = new Button { Content = "Perguntar à IA local", Padding = new Thickness(9, 5, 9, 5), Background = accent };
            sourceButtons.Children.Add(attachSources);
            sourceButtons.Children.Add(removeSource);
            sourceButtons.Children.Add(askSources);
            var sourceContent = new StackPanel { Margin = new Thickness(6, 2, 6, 6) };
            sourceContent.Children.Add(sourceStatus);
            sourceContent.Children.Add(sourceButtons);
            sourceContent.Children.Add(sourceList);
            sourceContent.Children.Add(new TextBlock { Text = "Prévia da fonte selecionada", Foreground = muted, Margin = new Thickness(0, 2, 0, 2) });
            sourceContent.Children.Add(sourcePreview);
            sourceContent.Children.Add(sourceQuestion);
            sourceContent.Children.Add(sourceAnswer);
            var sourceExpander = new Expander
            {
                Header = "Fontes locais e IA (0/8)", IsExpanded = false,
                Content = sourceContent, Margin = new Thickness(0, 0, 0, 8)
            };
            Grid.SetRow(sourceExpander, 2);
            grid.Children.Add(sourceExpander);

            void RefreshResearchSources()
            {
                sourceList.ItemsSource = null;
                sourceList.ItemsSource = researchAttachments.ToArray();
                removeSource.IsEnabled = sourceList.SelectedItem is AiStudioAttachment;
                sourceExpander.Header = "Fontes locais e IA (" + researchAttachments.Count + "/8)";
            }
            sourceList.SelectionChanged += async (_, _) =>
            {
                if (sourceList.SelectedItem is not AiStudioAttachment selected)
                {
                    removeSource.IsEnabled = false;
                    sourcePreview.Clear();
                    return;
                }
                removeSource.IsEnabled = true;
                try
                {
                    var previewContent = await AiStudioTextAttachmentReader.ReadAsync(
                        selected, maximumCharacters: 350,
                        maximumBytes: AiStudioTextAttachmentReader.DefaultMaximumBytes);
                    sourcePreview.Text = previewContent.Text;
                }
                catch (Exception ex)
                {
                    sourcePreview.Text = "Prévia indisponível: " + ex.Message;
                }
            };
            attachSources.Click += async (_, _) =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Anexar fontes textuais à Pesquisa",
                    Filter = "Fontes textuais|*.txt;*.md;*.csv;*.json;*.xml;*.yaml;*.yml;*.log;*.srt;*.vtt;*.lrc;*.ini;*.toml;*.sql;*.cs;*.py;*.js;*.ts;*.html;*.css;*.sh|Todos os arquivos|*.*",
                    CheckFileExists = true, Multiselect = true
                };
                if (dialog.ShowDialog() != true) return;
                var storage = Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments");
                var added = 0;
                var errors = new List<string>();
                foreach (var file in dialog.FileNames)
                {
                    if (researchAttachments.Count >= 8) break;
                    try
                    {
                        var imported = await AiStudioAttachmentStore.ImportAsync(
                            file, storage, AiStudioTextAttachmentReader.DefaultMaximumBytes);
                        researchAttachments.Add(imported);
                        added++;
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                    {
                        errors.Add(Path.GetFileName(file) + ": " + ex.Message);
                    }
                }
                RefreshResearchSources();
                sourceStatus.Text = (added > 0 ? added + " fonte(s) adicionada(s). " : "") +
                    (researchAttachments.Count >= 8 ? "Limite de 8 fontes atingido. " : "") +
                    (errors.Count > 0 ? string.Join(" | ", errors.Take(3)) : "Fontes guardadas localmente; nenhum arquivo foi enviado à internet.");
            };
            removeSource.Click += (_, _) =>
            {
                if (sourceList.SelectedItem is AiStudioAttachment selected)
                    researchAttachments.RemoveAll(item => item.Id == selected.Id);
                RefreshResearchSources();
            };
            askSources.Click += async (_, _) =>
            {
                if (researchAttachments.Count == 0)
                {
                    sourceStatus.Text = "Anexe pelo menos uma fonte textual antes de perguntar.";
                    return;
                }
                if (string.IsNullOrWhiteSpace(sourceQuestion.Text))
                {
                    sourceStatus.Text = "Digite uma pergunta sobre as fontes locais.";
                    return;
                }
                askSources.IsEnabled = false;
                attachSources.IsEnabled = false;
                removeSource.IsEnabled = false;
                sourceStatus.Text = "Lendo fontes e preparando contexto local...";
                try
                {
                    var extracted = new List<AiStudioTextAttachmentContent>();
                    foreach (var attachment in researchAttachments)
                        extracted.Add(await AiStudioTextAttachmentReader.ReadAsync(
                            attachment, maximumCharacters: 350,
                            maximumBytes: AiStudioTextAttachmentReader.DefaultMaximumBytes));
                    var prompt = AiStudioResearchContextBuilder.BuildPrompt(sourceQuestion.Text, extracted);
                    sourceStatus.Text = "Consultando Qwen3 local. Nenhum arquivo ou pergunta será enviado a serviço remoto...";
                    sourceAnswer.Text = await LocalChatRuntimeService.SendResearchAsync(prompt);
                    sourceStatus.Text = "Resposta local concluída. Fontes e pergunta permaneceram neste computador.";
                }
                catch (Exception ex)
                {
                    sourceStatus.Text = "Não foi possível consultar as fontes: " + ex.Message;
                }
                finally
                {
                    askSources.IsEnabled = true;
                    attachSources.IsEnabled = true;
                    removeSource.IsEnabled = sourceList.SelectedItem is AiStudioAttachment;
                }
            };

            var browser = new WebView2 { DefaultBackgroundColor = System.Drawing.Color.FromArgb(2, 10, 24) };
            Grid.SetRow(browser, 3);
            grid.Children.Add(browser);
            var browserReady = false;
            async Task EnsureBrowserAsync()
            {
                await browser.EnsureCoreWebView2Async();
                if (browserReady) return;
                browserReady = true;
                browser.CoreWebView2.NavigationCompleted += (_, args) =>
                {
                    addressBar.Text = browser.Source?.ToString() ?? addressBar.Text;
                    backButton.IsEnabled = browser.CoreWebView2.CanGoBack;
                    forwardButton.IsEnabled = browser.CoreWebView2.CanGoForward;
                    refreshButton.IsEnabled = true;
                    if (!args.IsSuccess) status.Text = "Pesquisa não concluída: " + args.WebErrorStatus;
                };
            }
            async Task NavigateAsync(string target)
            {
                if (string.IsNullOrWhiteSpace(target)) return;
                await EnsureBrowserAsync();
                if (Uri.TryCreate(target.Trim(), UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    addressBar.Text = uri.ToString();
                    browser.CoreWebView2.Navigate(uri.ToString());
                }
                else
                {
                    addressBar.Text = target;
                    browser.CoreWebView2.Navigate("https://www.google.com/search?q=" + Uri.EscapeDataString(target));
                }
            }
            async Task Run()
            {
                if (string.IsNullOrWhiteSpace(query.Text)) return;
                var suffix = searchScopeSelector.SelectedIndex switch
                {
                    1 => " música letra",
                    2 => " referência bíblica",
                    _ => ""
                };
                await NavigateAsync(query.Text + suffix);
            }
            youtubeButton.Click += async (_, _) => await NavigateAsync(string.IsNullOrWhiteSpace(query.Text) ? "https://www.youtube.com/" : "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(query.Text));
            search.Click += async (_, _) => await Run();
            query.KeyDown += async (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; await Run(); } };
            goButton.Click += async (_, _) => await NavigateAsync(addressBar.Text);
            addressBar.KeyDown += async (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; await NavigateAsync(addressBar.Text); } };
            backButton.Click += async (_, _) => { await EnsureBrowserAsync(); if (browser.CoreWebView2.CanGoBack) browser.CoreWebView2.GoBack(); };
            forwardButton.Click += async (_, _) => { await EnsureBrowserAsync(); if (browser.CoreWebView2.CanGoForward) browser.CoreWebView2.GoForward(); };
            refreshButton.Click += async (_, _) => { await EnsureBrowserAsync(); browser.CoreWebView2?.Reload(); };
            return grid;
        }

        UIElement BuildGenerationPanel(string headingText, string help, string engine)
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var prompt = new TextBox { MinHeight = 110, MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontSize = 14, Padding = new Thickness(10), ToolTip = "Descreva o que deseja criar em português brasileiro." };
            grid.Children.Add(prompt);
            var checkpointSelector = new System.Windows.Controls.ComboBox
            {
                MinHeight = 36, Width = 420, Margin = new Thickness(0, 8, 0, 8),
                VerticalContentAlignment = VerticalAlignment.Center,
                ToolTip = "Checkpoint instalado no ComfyUI."
            };
            checkpointSelector.Visibility = engine.Contains("Wan", StringComparison.OrdinalIgnoreCase) ? Visibility.Collapsed : Visibility.Visible;
            checkpointSelector.IsEnabled = false;
            Grid.SetRow(checkpointSelector, 1);
            grid.Children.Add(checkpointSelector);
            var buttons = new WrapPanel { Margin = new Thickness(0, 8, 0, 8) };
            var detect = new Button { Content = "Verificar motor " + engine, Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 0) };
            var create = new Button { Content = "Gerar / enviar para fila", Padding = new Thickness(12, 7, 12, 7), Background = accent };
            System.Windows.Automation.AutomationProperties.SetAutomationId(create, "AiGenerationCreateAction");
            AddSideActions(detect, create);
            var output = new TextBlock { Text = help + Environment.NewLine + Environment.NewLine + "A execução só será habilitada quando o motor local, o modelo e o workflow real forem verificados.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(8) };
            Grid.SetRow(output, 3);
            grid.Children.Add(output);
            string? lastPromptId = null;
            string? currentProjectJobId = null;
            var artifactList = new ListBox
            {
                Height = 96, Margin = new Thickness(0, 6, 0, 0),
                Background = preview, Foreground = foreground, BorderBrush = border,
                DisplayMemberPath = nameof(ComfyUiGeneratedArtifact.FileName)
            };
            var artifactButtons = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            var retrieve = new Button
            {
                Content = "Recuperar arquivo gerado",
                Padding = new Thickness(10, 6, 10, 6), IsEnabled = false,
                Margin = new Thickness(0, 0, 8, 0)
            };
            var saveArtifact = new Button
            {
                Content = "Baixar / salvar arquivo",
                Padding = new Thickness(10, 6, 10, 6), IsEnabled = false
            };
            AddSideActions(retrieve, saveArtifact);
            var artifactPanel = new StackPanel();
            artifactPanel.Children.Add(artifactList);
            Grid.SetRow(artifactPanel, 4);
            grid.Children.Add(artifactPanel);
            artifactList.SelectionChanged += (_, _) =>
                saveArtifact.IsEnabled = artifactList.SelectedItem is ComfyUiGeneratedArtifact;

            retrieve.Click += async (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(lastPromptId)) return;
                retrieve.IsEnabled = false;
                output.Text = "Consultando histórico do ComfyUI e recuperando os bytes finais...";
                try
                {
                    var storage = Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments");
                    var artifacts = await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(lastPromptId, storage);
                    artifactList.ItemsSource = artifacts;
                    saveArtifact.IsEnabled = false;
                    string? historyWarning = null;
                    if (artifacts.Count > 0 && currentProjectJobId is not null)
                    {
                        try
                        {
                            await AiStudioJobStore.UpdateAsync(currentProjectJobId, "completed",
                                "Artefatos recuperados e validados no armazenamento local.",
                                artifacts.Select(item => item.FilePath).ToArray());
                        }
                        catch (Exception persistenceError)
                        {
                            historyWarning = "Histórico não atualizado: " + persistenceError.Message;
                        }
                    }
                    output.Text = artifacts.Count == 0
                        ? "Ainda não há arquivo final no histórico desta tarefa. Aguarde o ComfyUI concluir e tente recuperar novamente."
                        : "Arquivos recuperados e validados: " + artifacts.Count + ". Selecione um item e use Baixar / salvar arquivo.";
                    if (!string.IsNullOrWhiteSpace(historyWarning)) output.Text += Environment.NewLine + historyWarning;
                }
                catch (Exception ex) { output.Text = "Falha ao recuperar o arquivo gerado: " + ex.Message; }
                finally { retrieve.IsEnabled = !string.IsNullOrWhiteSpace(lastPromptId); }
            };
            saveArtifact.Click += (_, _) =>
            {
                if (artifactList.SelectedItem is not ComfyUiGeneratedArtifact selected) return;
                var dialog = new SaveFileDialog
                {
                    Title = "Salvar arquivo gerado",
                    FileName = selected.FileName,
                    Filter = "Arquivo gerado|*" + Path.GetExtension(selected.FileName) + "|Todos os arquivos|*.*",
                    AddExtension = false,
                    OverwritePrompt = true
                };
                if (dialog.ShowDialog() != true) return;
                try
                {
                    File.Copy(selected.FilePath, dialog.FileName, overwrite: true);
                    output.Text = "Arquivo salvo em: " + dialog.FileName;
                }
                catch (Exception ex) { output.Text = "Não foi possível salvar o arquivo: " + ex.Message; }
            };

            detect.Click += async (_, _) =>
            {
                detect.IsEnabled = false;
                output.Text = "Verificando o serviço local...";
                try
                {
                    var requireWan = engine.Contains("Wan", StringComparison.OrdinalIgnoreCase);
                    var result = await ComfyUiLocalService.CheckAsync(requireWan);
                    var totalVram = result.VramTotalBytes.HasValue ? (result.VramTotalBytes.Value / (1024d * 1024d * 1024d)).ToString("N1") + " GB" : "não informado";
                    var freeVram = result.VramFreeBytes.HasValue ? (result.VramFreeBytes.Value / (1024d * 1024d * 1024d)).ToString("N1") + " GB" : "não informado";
                    output.Text = result.Message + Environment.NewLine +
                        "Python: " + result.PythonVersion + " | PyTorch: " + result.TorchVersion + Environment.NewLine +
                        "Dispositivo: " + result.DeviceName + " | VRAM total/livre: " + totalVram + " / " + freeVram +
                        (requireWan ? Environment.NewLine + "Nós Wan disponíveis: " + (result.WanNodesAvailable ? "sim" : "não") : "");
                    if (requireWan && result.Available)
                    {
                        var wan = await ComfyUiLocalService.CheckWanModelsAsync();
                        output.Text += Environment.NewLine + wan.Message;
                    }
                    if (!requireWan && result.Available)
                    {
                        var checkpoints = await ComfyUiLocalService.GetCheckpointNamesAsync();
                        checkpointSelector.ItemsSource = checkpoints;
                        checkpointSelector.IsEnabled = checkpoints.Count > 0;
                        checkpointSelector.SelectedIndex = checkpoints.Count > 0 ? 0 : -1;
                        if (checkpoints.Count == 0) output.Text += Environment.NewLine + "Nenhum checkpoint instalado foi encontrado.";
                    }
                }
                catch (Exception ex) { output.Text = "Falha ao verificar motor local: " + ex.Message; }
                finally { detect.IsEnabled = true; }
            };
            create.Click += async (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(prompt.Text))
                {
                    output.Text = "Escreva uma descrição em português antes de gerar.";
                    return;
                }
                create.IsEnabled = false;
                currentProjectJobId = null;
                lastPromptId = null;
                try
                {
                    var isVideo = engine.Contains("Wan", StringComparison.OrdinalIgnoreCase);
                    var checkpoint = isVideo ? "Wan 2.1 1.3B" : checkpointSelector.SelectedItem as string;
                    if (string.IsNullOrWhiteSpace(checkpoint))
                    {
                        output.Text = "Verifique o motor e selecione um checkpoint instalado antes de gerar.";
                        return;
                    }
                    var description = prompt.Text;
                    retrieve.IsEnabled = false;
                    artifactList.ItemsSource = null;
                    saveArtifact.IsEnabled = false;
                    var reserved = await AiStudioJobStore.ReserveSubmissionAsync(isVideo ? "video" : "image",
                        "ComfyUI", checkpoint, description);
                    currentProjectJobId = reserved.Id;
                    ComfyUiImageJobResult job;
                    try
                    {
                        job = isVideo
                            ? await ComfyUiLocalService.QueueWanTextToVideoAsync(description, reservationId: reserved.Id)
                            : await ComfyUiLocalService.QueueImageGenerationAsync(description, checkpoint, reservationId: reserved.Id);
                    }
                    catch (Exception ex)
                    {
                        try { await AiStudioJobStore.UpdateAsync(reserved.Id, "submission_unknown",
                            "Resposta do motor não confirmada; confira a fila antes de repetir."); }
                        catch (Exception persistenceError) { AppLog.Error("Falha ao registrar envio incerto.", persistenceError); }
                        output.Text = "Envio não confirmado. Confira a fila local antes de repetir. " + ex.Message;
                        return;
                    }
                    lastPromptId = job.PromptId;
                    retrieve.IsEnabled = true;
                    artifactList.ItemsSource = null;
                    saveArtifact.IsEnabled = false;
                    output.Text = (isVideo ? "Vídeo" : "Imagem") + " enviado à fila local do ComfyUI. ID: " + job.PromptId +
                        Environment.NewLine + job.Message +
                        (isVideo ? Environment.NewLine + "Configuração inicial: Wan 2.1 1.3B, 832x480, 33 quadros a 16 FPS." : "") +
                        Environment.NewLine + "O arquivo será salvo na pasta de saída configurada no ComfyUI.";
                    try { await AiStudioJobStore.BindSubmissionAsync(reserved.Id, job.PromptId); }
                    catch (Exception persistenceError)
                    {
                        output.Text += Environment.NewLine + "ID não vinculado ao histórico: " + persistenceError.Message +
                            ". Preserve este ID e confira a fila; não repita automaticamente.";
                    }
                }
                catch (Exception ex) { output.Text = "Geração não iniciada: " + ex.Message; }
                finally { create.IsEnabled = true; }
            };
            return grid;
        }

        UIElement BuildProjectsPanel()
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "Histórico de preparações e atualizações", FontSize = 16, Foreground = foreground, FontWeight = FontWeights.SemiBold });
            stack.Children.Add(new TextBlock { Text = "Tarefas locais de imagem/vídeo são persistidas com motor, modelo, prompt, estado, ID externo, artefatos e logs. O cancelamento atua somente sobre itens ainda pendentes.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) });
            var actions = new WrapPanel { Margin = new Thickness(0, 8, 0, 8) };
            var refresh = new Button { Content = "Atualizar histórico", Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 8, 0) };
            var retry = new Button { Content = "Repetir tarefa", Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 8, 0), IsEnabled = false };
            var cancel = new Button { Content = "Cancelar pendente", Padding = new Thickness(10, 6, 10, 6), IsEnabled = false };
            var retrieveArtifacts = new Button { Content = "Recuperar arquivos", Padding = new Thickness(10, 6, 10, 6), IsEnabled = false };
            System.Windows.Automation.AutomationProperties.SetAutomationId(refresh, "AiProjectsRefreshAction");
            AddSideActions(refresh, retry, cancel, retrieveArtifacts);
            var jobs = new ListBox { Height = 180, Background = preview, Foreground = foreground, BorderBrush = border,
                DisplayMemberPath = nameof(AiStudioProjectJob.DisplayName) };
            var details = new TextBox { MinHeight = 120, MaxHeight = 220, IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = preview, Foreground = foreground, BorderBrush = border, Margin = new Thickness(0, 8, 0, 0) };
            stack.Children.Add(jobs);
            stack.Children.Add(details);

            async Task RefreshJobsAsync()
            {
                refresh.IsEnabled = false;
                try
                {
                    var snapshot = await AiStudioJobStore.ListAsync();
                    foreach (var item in snapshot.Where(job =>
                        job.Status is "queued" or "running" or "submitting" or "submission_unknown").Take(10))
                    {
                        try
                        {
                            var job = item;
                            if (job.Status is "submitting" or "submission_unknown")
                            {
                                var recovered = await ComfyUiLocalService.FindPromptForReservationAsync(job.Id);
                                if (recovered is null) continue;
                                job = await AiStudioJobStore.BindSubmissionAsync(job.Id, recovered);
                            }
                            if (string.IsNullOrWhiteSpace(job.ExternalJobId)) continue;
                            var state = await ComfyUiLocalService.GetPromptStateAsync(job.ExternalJobId);
                            var status = state switch
                            {
                                ComfyUiPromptState.Pending => "queued",
                                ComfyUiPromptState.Running => "running",
                                ComfyUiPromptState.Completed => "completed",
                                ComfyUiPromptState.Failed => "failed",
                                ComfyUiPromptState.Cancelled => "cancelled",
                                _ => job.Status
                            };
                            if (status != job.Status)
                                await AiStudioJobStore.UpdateAsync(job.Id, status,
                                    "Estado consultado no ComfyUI: " + state + ".");
                        }
                        catch { /* Keep the last persisted state when ComfyUI is offline. */ }
                    }
                    jobs.ItemsSource = await AiStudioJobStore.ListAsync();
                    details.Text = jobs.Items.Count == 0
                        ? "Nenhuma tarefa persistida ainda. Gere uma imagem ou vídeo nas abas correspondentes."
                        : "Selecione uma tarefa para ver prompt, logs, artefatos e ações disponíveis.";
                }
                catch (Exception ex) { details.Text = "Falha ao ler histórico local: " + ex.Message; }
                finally { refresh.IsEnabled = true; }
            }

            jobs.SelectionChanged += (_, _) =>
            {
                if (jobs.SelectedItem is not AiStudioProjectJob selected)
                {
                    retry.IsEnabled = false;
                    cancel.IsEnabled = false;
                    retrieveArtifacts.IsEnabled = false;
                    return;
                }
                retry.IsEnabled = (selected.Kind is "image" or "video") &&
                    (selected.Status is "completed" or "failed" or "cancelled");
                cancel.IsEnabled = !string.IsNullOrWhiteSpace(selected.ExternalJobId) &&
                    selected.Status == "queued";
                retrieveArtifacts.IsEnabled = !string.IsNullOrWhiteSpace(selected.ExternalJobId) &&
                    selected.Status == "completed";
                details.Text = "Tipo: " + selected.Kind + Environment.NewLine +
                    "Motor: " + selected.Engine + " | modelo: " + selected.Model + Environment.NewLine +
                    "Estado: " + selected.Status + " | ID: " + selected.ExternalJobId + Environment.NewLine +
                    "Prompt: " + selected.Prompt + Environment.NewLine +
                    "Artefatos: " + string.Join(Environment.NewLine, selected.OutputPaths) + Environment.NewLine +
                    "Logs:" + Environment.NewLine + string.Join(Environment.NewLine, selected.Logs);
            };
            refresh.Click += async (_, _) => await RefreshJobsAsync();
            retry.Click += async (_, _) =>
            {
                if (jobs.SelectedItem is not AiStudioProjectJob selected) return;
                retry.IsEnabled = false;
                try
                {
                    if (selected.Kind is not ("image" or "video") ||
                        selected.Status is not ("completed" or "failed" or "cancelled"))
                    {
                        details.Text = "Tarefa ativa, envio incerto ou tipo não suportado.";
                        return;
                    }
                    var reserved = await AiStudioJobStore.ReserveSubmissionAsync(selected.Kind, selected.Engine,
                        selected.Model, selected.Prompt);
                    ComfyUiImageJobResult queued;
                    try
                    {
                        queued = selected.Kind == "image"
                            ? await ComfyUiLocalService.QueueImageGenerationAsync(selected.Prompt, selected.Model, reservationId: reserved.Id)
                            : await ComfyUiLocalService.QueueWanTextToVideoAsync(selected.Prompt, reservationId: reserved.Id);
                    }
                    catch
                    {
                        await AiStudioJobStore.UpdateAsync(reserved.Id, "submission_unknown",
                            "Resposta do motor não confirmada; confira a fila antes de repetir.");
                        throw;
                    }
                    try { await AiStudioJobStore.BindSubmissionAsync(reserved.Id, queued.PromptId); }
                    catch (Exception ex)
                    {
                        details.Text = "Motor aceitou o ID " + queued.PromptId + ", mas histórico não vinculado: " + ex.Message;
                        return;
                    }
                    await RefreshJobsAsync();
                    details.Text = "Nova tentativa enviada à fila local do ComfyUI. ID: " + queued.PromptId;
                }
                catch (Exception ex) { details.Text = "Não foi possível repetir a tarefa: " + ex.Message; }
                finally { retry.IsEnabled = jobs.SelectedItem is AiStudioProjectJob selectedJob &&
                    (selectedJob.Status is "completed" or "failed" or "cancelled"); }
            };
            cancel.Click += async (_, _) =>
            {
                if (jobs.SelectedItem is not AiStudioProjectJob selected ||
                    string.IsNullOrWhiteSpace(selected.ExternalJobId)) return;
                cancel.IsEnabled = false;
                try
                {
                    var cancelled = await ComfyUiLocalService.CancelPendingPromptAsync(selected.ExternalJobId);
                    if (cancelled)
                    {
                        await AiStudioJobStore.UpdateAsync(selected.Id, "cancelled",
                            "Tarefa removida da fila pendente do ComfyUI.");
                        await RefreshJobsAsync();
                    }
                    else
                        details.Text = "Cancelamento não confirmado: a tarefa pode ter iniciado/concluído entre a consulta e o POST, ou o ComfyUI não registrou estado cancelado. O Lyravoxen não interrompe globalmente outro workflow; atualize o histórico antes de repetir.";
                }
                catch (Exception ex) { details.Text = "Falha ao cancelar tarefa pendente: " + ex.Message; }
                finally { cancel.IsEnabled = jobs.SelectedItem is AiStudioProjectJob selectedJob &&
                    !string.IsNullOrWhiteSpace(selectedJob.ExternalJobId) && selectedJob.Status == "queued"; }
            };
            retrieveArtifacts.Click += async (_, _) =>
            {
                if (jobs.SelectedItem is not AiStudioProjectJob selected ||
                    string.IsNullOrWhiteSpace(selected.ExternalJobId)) return;
                retrieveArtifacts.IsEnabled = false;
                try
                {
                    var storage = Path.Combine(WhisperXSetupService.DataRoot, "AIStudio", "Attachments");
                    var artifacts = await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(selected.ExternalJobId, storage);
                    await AiStudioJobStore.UpdateAsync(selected.Id, "completed",
                        "Artefatos recuperados pela aba Projetos: " + artifacts.Count + ".",
                        artifacts.Select(item => item.FilePath).ToArray());
                    details.Text = artifacts.Count == 0
                        ? "Nenhum arquivo seguro foi encontrado no histórico desta tarefa."
                        : "Arquivos recuperados: " + artifacts.Count + Environment.NewLine +
                          string.Join(Environment.NewLine, artifacts.Select(item => item.FilePath));
                    await RefreshJobsAsync();
                }
                catch (Exception ex) { details.Text = "Falha ao recuperar artefatos: " + ex.Message; }
                finally { retrieveArtifacts.IsEnabled = jobs.SelectedItem is AiStudioProjectJob selectedJob &&
                    selectedJob.Status == "completed" && !string.IsNullOrWhiteSpace(selectedJob.ExternalJobId); }
            };
            stack.Loaded += async (_, _) => await RefreshJobsAsync();
            return stack;
        }

        UIElement BuildEnginePanel()
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "IA NATIVA — DIAGNÓSTICO OFFLINE", FontSize = 16, Foreground = accent, FontWeight = FontWeights.Bold });
            var offlineAiStatus = new TextBlock
            {
                Text = "A verificação consulta somente componentes locais. Não usa internet nem instala modelos.",
                Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8)
            };
            var offlineAiButton = new Button
            {
                Content = "Verificar recursos disponíveis sem internet",
                Padding = new Thickness(12, 8, 12, 8), Background = accent,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left
            };
            offlineAiButton.Click += async (_, _) =>
            {
                offlineAiButton.IsEnabled = false;
                offlineAiStatus.Text = "Verificando runtimes e modelos locais...";
                try
                {
                    var snapshot = await OfflineAiCapabilityService.InspectAsync();
                    var lines = snapshot.Capabilities.Select(item =>
                        (item.Ready ? "✓ " : "○ ") + item.Name + ": " + item.Detail);
                    offlineAiStatus.Text =
                        "Verificação local concluída em " + snapshot.CheckedAtUtc.ToLocalTime().ToString("HH:mm:ss") +
                        ". Recursos com pré-requisitos presentes: " + snapshot.ReadyCount + "/" + snapshot.TotalCount +
                        Environment.NewLine + snapshot.Hardware.RecommendedProfile +
                        Environment.NewLine + string.Join(Environment.NewLine, lines) +
                        Environment.NewLine + "Pasta de modelos: " + snapshot.DataRoot;
                }
                catch (Exception ex)
                {
                    offlineAiStatus.Text = "Falha ao verificar os componentes locais: " + ex.Message;
                }
                finally { offlineAiButton.IsEnabled = true; }
            };
            System.Windows.Automation.AutomationProperties.SetAutomationId(offlineAiButton, "AiEnginesOfflineAction");
            AddSideActions(offlineAiButton);
            stack.Children.Add(offlineAiStatus);
            stack.Children.Add(new TextBlock { Text = "Diagnóstico deste computador", FontSize = 16, Foreground = foreground, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 0) });
            var hardwareStatus = new TextBlock { Text = "Clique para identificar CPU, memória e instruções suportadas.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8) };
            var hardwareButton = new Button { Content = "Analisar compatibilidade", Padding = new Thickness(12, 8, 12, 8), Background = accent, HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
            hardwareButton.Click += async (_, _) =>
            {
                var profile = await Task.Run(HardwareCapabilityService.GetLocalProfile);
                hardwareStatus.Text = profile.CpuIdentifier + Environment.NewLine +
                    profile.OperatingSystem + " | " + profile.Architecture + Environment.NewLine +
                    "Processadores lógicos: " + profile.LogicalProcessors + " | Memória disponível ao runtime: " +
                    (profile.AvailableMemoryBytes / (1024d * 1024d * 1024d)).ToString("N1") + " GB" + Environment.NewLine +
                    "AVX: " + (profile.Avx ? "sim" : "não") + " | AVX2: " + (profile.Avx2 ? "sim" : "não") +
                    " | FMA: " + (profile.Fma ? "sim" : "não") + Environment.NewLine +
                    "Perfil recomendado: " + profile.RecommendedProfile;
            };
            AddSideActions(hardwareButton);
            stack.Children.Add(hardwareStatus);
            stack.Children.Add(new TextBlock { Text = "Motores candidatos registrados", FontSize = 16, Foreground = foreground, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 4) });
            foreach (var source in AiEngineUpdateCatalogService.Sources)
                stack.Children.Add(new TextBlock { Text = "• " + source.Name + " — " + source.Purpose, Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0) });
            var mvtStatus = new TextBlock { Text = "mVocalToolkit: diagnóstico não executado.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            var mvtButton = new Button { Content = "Verificar mVocalToolkit local", Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
            mvtButton.Click += async (_, _) =>
            {
                mvtButton.IsEnabled = false;
                try
                {
                    var mvt = await new MVocalToolkitClient().CheckAsync();
                    mvtStatus.Text = mvt.Message + Environment.NewLine +
                        "Versão: " + mvt.Version + " | GPU: " + mvt.Gpu + Environment.NewLine +
                        "Modelos Portuguese: " + (mvt.PortugueseModels.Count == 0 ? "nenhum anunciado" :
                            string.Join(", ", mvt.PortugueseModels.Select(model => model.Name + (model.Installed ? " (instalado)" : " (sob demanda)"))));
                }
                finally { mvtButton.IsEnabled = true; }
            };
            AddSideActions(mvtButton);
            stack.Children.Add(mvtStatus);
            var run = new Button { Content = "Pesquisar versões e melhorias", Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 12, 0, 0), Background = accent, HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
            run.Click += async (_, _) => { ShowPanel("updates"); };
            AddSideActions(run);
            return stack;
        }

        UIElement BuildUpdatesPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var run = new Button { Content = "↻ Pesquisar atualizações na internet", Padding = new Thickness(14, 9, 14, 9), Background = accent, HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
            AddSideActions(run);
            var progress = new TextBlock { Text = EngineUpdateSummary(), Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 8) };
            Grid.SetRow(progress, 1);
            grid.Children.Add(progress);
            var results = new ListBox { Background = preview, Foreground = foreground, BorderBrush = border, FontSize = 13, DisplayMemberPath = nameof(AiEngineUpdate.Name) };
            Grid.SetRow(results, 2);
            grid.Children.Add(results);
            var details = new TextBlock { Text = "Selecione um motor para ver versão, changelog, licença e disponibilidade de artefato.", Foreground = muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 8) };
            Grid.SetRow(details, 3);
            grid.Children.Add(details);
            var download = new Button { Content = "Baixar e verificar artefato (sem ativar)", Padding = new Thickness(12, 8, 12, 8), Background = accent, HorizontalAlignment = System.Windows.HorizontalAlignment.Left, IsEnabled = false };
            var actions = new WrapPanel { Orientation = Orientation.Horizontal };
            var accept = new Button { Content = "Aceitar preparação automática", Padding = new Thickness(10, 8, 10, 8), IsEnabled = false };
            var defer = new Button { Content = "Adiar esta versão", Padding = new Thickness(10, 8, 10, 8), IsEnabled = false };
            System.Windows.Automation.AutomationProperties.SetAutomationId(accept, "EngineUpdateAccept");
            System.Windows.Automation.AutomationProperties.SetAutomationId(defer, "EngineUpdateDefer");
            System.Windows.Automation.AutomationProperties.SetAutomationId(download, "EngineUpdateDownload");
            AddSideActions(accept, defer, download);

            void ShowResults()
            {
                var previousId = (results.SelectedItem as AiEngineUpdate)?.Id;
                results.ItemsSource = _engineUpdateSnapshot;
                if (previousId is not null)
                    results.SelectedItem = _engineUpdateSnapshot.FirstOrDefault(item => item.Id == previousId);
                progress.Text = EngineUpdateSummary();
                RefreshReview();
            }
            void RefreshReview()
            {
                if (results.SelectedItem is not AiEngineUpdate selected)
                {
                    accept.IsEnabled = defer.IsEnabled = download.IsEnabled = false;
                    return;
                }
                var known = IsObservedEngineUpdate(selected);
                var decision = _engineUpdateReview.GetDecision(selected.Id, EngineUpdateIdentity(selected));
                var current = AiEngineUpdateReviewState.IsAtLeastCurrent(selected.InstalledVersion, selected.Version);
                accept.IsEnabled = defer.IsEnabled = !_engineUpdateDownloadBusy && known && !current;
                download.IsEnabled = !_engineUpdateDownloadBusy && known && decision == "accepted" && selected.AssetUrl is not null &&
                    AiEngineUpdateCatalogService.IsValidSha256(selected.Sha256);
                var decisionText = decision switch
                {
                    "accepted" => "Aceita para preparação (não instalada)",
                    "deferred" => "Adiada nesta revisão",
                    "staged" => "Artefato preparado, sem ativação",
                    "current" => "Versão empacotada já atual",
                    _ => "Aguardando revisão"
                };
                details.Text = selected.Name + " | " + selected.Version + Environment.NewLine +
                    (selected.InstalledVersion is null ? "Versão instalada não comprovada; informação upstream." :
                        "Instalada: " + selected.InstalledVersion) + Environment.NewLine +
                    "Decisão: " + decisionText + Environment.NewLine + selected.Summary + Environment.NewLine +
                    selected.Status + Environment.NewLine + "Licença: " + selected.LicenseReview + Environment.NewLine +
                    selected.Url + (selected.AssetName is null ? "" : Environment.NewLine + "Artefato: " + selected.AssetName) +
                    (selected.Sha256 is null ? Environment.NewLine + "Sem artefato com SHA-256; instalação não autorizada." :
                        Environment.NewLine + "SHA-256 publicado: " + selected.Sha256);
            }
            grid.Loaded += (_, _) => { EngineUpdatesChanged += ShowResults; ShowResults(); };
            grid.Unloaded += (_, _) => EngineUpdatesChanged -= ShowResults;
            results.SelectionChanged += (_, _) =>
            {
                RefreshReview();
            };
            run.Click += async (_, _) =>
            {
                run.IsEnabled = false;
                download.IsEnabled = false;
                var reporter = new Progress<string>(message => progress.Text = message);
                try
                {
                    await ScanEngineUpdatesAsync(metadataOnly: false, reporter);
                    ShowResults();
                }
                catch (OperationCanceledException) { progress.Text = "Consulta cancelada."; }
                catch (Exception ex) { progress.Text = "Falha na consulta: " + ex.Message; }
                finally { run.IsEnabled = true; RefreshReview(); }
            };
            accept.Click += (_, _) =>
            {
                if (results.SelectedItem is AiEngineUpdate selected &&
                    TryReviewEngineUpdate(selected, "accepted"))
                    RefreshReview();
                else progress.Text = "Não foi possível registrar a decisão. Faça uma nova consulta.";
            };
            defer.Click += (_, _) =>
            {
                if (results.SelectedItem is AiEngineUpdate selected &&
                    TryReviewEngineUpdate(selected, "deferred"))
                    RefreshReview();
                else progress.Text = "Não foi possível registrar a decisão. Faça uma nova consulta.";
            };
            download.Click += async (_, _) =>
            {
                if (_engineUpdateDownloadBusy || results.SelectedItem is not AiEngineUpdate selected ||
                    !IsObservedEngineUpdate(selected) ||
                    _engineUpdateReview.GetDecision(selected.Id, EngineUpdateIdentity(selected)) != "accepted") return;
                _engineUpdateDownloadBusy = true;
                download.IsEnabled = false;
                accept.IsEnabled = defer.IsEnabled = false;
                var reporter = new Progress<long>(bytes => progress.Text = "Baixando e verificando: " + (bytes / (1024d * 1024d)).ToString("N1") + " MB");
                try
                {
                    var staging = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "EngineStaging");
                    var path = await _aiEngineCatalog.DownloadVerifiedAssetAsync(selected, staging, reporter, _engineUpdateLifetime.Token);
                    var decisionSaved = TryReviewEngineUpdate(selected, "staged");
                    progress.Text = "Artefato verificado e guardado em staging: " + path + ". Nenhum motor foi ativado." +
                        (decisionSaved ? "" : " A decisão não pôde ser persistida ou a versão mudou.");
                    details.Text += Environment.NewLine + "Download validado por SHA-256. A ativação aguarda o adaptador, licença, compatibilidade e health check.";
                }
                catch (Exception ex) { progress.Text = "Download rejeitado ou interrompido: " + ex.Message; }
                finally { _engineUpdateDownloadBusy = false; RefreshReview(); }
            };
            return grid;
        }

        foreach (var item in modules)
        {
            var button = new Button
            {
                Content = new TextBlock { Text = item.Label, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center },
                Tag = item.Id,
                HorizontalContentAlignment = System.Windows.HorizontalAlignment.Stretch,
                Padding = new Thickness(2, 5, 2, 5),
                Margin = new Thickness(2, 2, 2, 1),
                Background = surface,
                BorderBrush = border,
                BorderThickness = new Thickness(1),
                Foreground = foreground,
                FontSize = 13,
                ToolTip = item.Hint
            };
            button.Click += (_, _) => ShowPanel((string)button.Tag);
            System.Windows.Automation.AutomationProperties.SetAutomationId(button, item.Id switch
            {
                "music" => "AiMusicNav",
                "updates" => "AiEngineUpdatesNav",
                _ => "AiStudioNav_" + item.Id
            });
            nav[item.Id] = button;
            sidebar.Children.Add(button);
        }
        sidebar.Children.Add(contextualActions);
        var sidebarScroll = new ScrollViewer { Content = sidebar, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        var rail = new DockPanel { LastChildFill = true, Margin = new Thickness(3, 0, 0, 0) };
        DockPanel.SetDock(outputPreview, Dock.Bottom);
        rail.Children.Add(outputPreview);
        rail.Children.Add(sidebarScroll);
        Grid.SetColumn(rail, 1);
        Grid.SetRow(rail, 1);
        root.Children.Add(rail);
        Grid.SetColumn(workspace, 0);
        Grid.SetRow(workspace, 1);
        root.Children.Add(workspace);
        Grid.SetRow(status, 2);
        Grid.SetColumnSpan(status, 2);
        root.Children.Add(status);

        AiWorkspaceHost.Children.Clear();
        AiWorkspaceHost.Children.Add(root);
        _aiWorkspaceInitialized = true;
        _showAiStudioPanel = ShowPanel;
        WorkspaceTabs.SelectedItem = AiWorkspaceTab;
        ShowPanel(initialPanel);
        if (AiWorkspaceHost.IsVisible) { RefreshProjectionMirror(); mirrorTimer.Start(); }
    }
}
