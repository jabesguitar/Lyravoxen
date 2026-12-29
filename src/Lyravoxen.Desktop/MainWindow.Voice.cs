using System.IO;
using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// Central Bíblica por voz: apertar para falar, escolher o dispositivo, medidor de nível
// e confirmação "Entendi: João 3:16" antes de projetar.
public partial class MainWindow
{
    private static readonly string MicSettingPath = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "microfone.txt");

    private MicrophoneReferenceService? _micService;
    private bool _micRecording;
    private bool _micBusy;
    private bool _micDevicesLoading;

    private const string MicIdleText = "🎙 Segure para falar (F4)";

    private void BibleMicDeviceBox_Loaded(object sender, RoutedEventArgs e)
    {
        if (BibleMicDeviceBox.Items.Count == 0) RefreshMicrophoneDevices();
    }

    private void RefreshMicDevices_Click(object sender, RoutedEventArgs e) => RefreshMicrophoneDevices();

    private void RefreshMicrophoneDevices()
    {
        _micDevicesLoading = true;
        try
        {
            string? savedName = null;
            try { if (File.Exists(MicSettingPath)) savedName = File.ReadAllText(MicSettingPath).Trim(); }
            catch { }
            if (string.IsNullOrWhiteSpace(savedName) && BibleMicDeviceBox.SelectedItem is MicrophoneDevice current)
                savedName = current.Name;

            var devices = new List<MicrophoneDevice>
            {
                new MicrophoneDevice(BibleVoiceDetectorService.AutoDetectDeviceNumber, "Automático (detectar dispositivo com voz)")
            };
            devices.AddRange(MicrophoneReferenceService.ListDevices());
            BibleMicDeviceBox.ItemsSource = devices;
            BibleMicDeviceBox.SelectedItem = devices.FirstOrDefault(d => d.Name == savedName) ?? devices[0];
            SetBibleStatus(devices.Count > 1
                ? "Microfones encontrados: " + (devices.Count - 1) + ". Escolha o dispositivo e segure o botão (ou F4) para falar."
                : "Nenhum microfone dedicado encontrado; será usado o padrão do Windows.");
        }
        catch (Exception ex)
        {
            SetBibleStatus("Não foi possível listar os microfones: " + ex.Message);
        }
        finally
        {
            _micDevicesLoading = false;
        }
    }

    private void BibleMicDeviceBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_micDevicesLoading || BibleMicDeviceBox.SelectedItem is not MicrophoneDevice device) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(MicSettingPath)!);
            File.WriteAllText(MicSettingPath, device.Name);
        }
        catch { }
    }

    private MicrophoneReferenceService GetMicService()
    {
        if (_micService is not null) return _micService;
        var service = new MicrophoneReferenceService();
        service.LevelChanged += (_, level) => Dispatcher.BeginInvoke(new Action(() => BibleMicLevelBar.Value = level));
        service.StatusChanged += (_, message) => Dispatcher.BeginInvoke(new Action(() => SetBibleStatus(message)));
        service.MaxDurationReached += (_, _) => Dispatcher.BeginInvoke(new Action(async () => await EndVoiceCaptureAsync()));
        _micService = service;
        return service;
    }

    private void BibleMicButton_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => BeginVoiceCapture();

    private async void BibleMicButton_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => await EndVoiceCaptureAsync();

    private void BeginVoiceCapture()
    {
        if (_micRecording || _micBusy) return;
        try
        {
            var device = BibleMicDeviceBox.SelectedItem as MicrophoneDevice;
            GetMicService().StartRecording(device?.Number ?? -1);
        }
        catch (Exception ex)
        {
            SetBibleStatus(ex.Message);
            return;
        }

        _micRecording = true;
        HideVoiceConfirmation();
        BibleMicButton.Content = "● Gravando… solte para enviar";
        SetBibleStatus("Ouvindo… diga, por exemplo: “João 3:16” ou “Salmos 23”. Solte o botão (ou F4) ao terminar.");
        // Carrega o modelo em segundo plano enquanto o operador fala.
        _ = GetMicService().PrepareAsync().ContinueWith(t => { _ = t.Exception; }, TaskScheduler.Default);
    }

    private async Task EndVoiceCaptureAsync()
    {
        if (!_micRecording || _micService is null) return;
        _micRecording = false;
        _micBusy = true;
        BibleMicButton.IsEnabled = false;
        BibleMicButton.Content = "Reconhecendo…";
        try
        {
            var samples = _micService.StopRecording();
            if (samples.Length < 8000)
            {
                SetBibleStatus("Gravação muito curta. Segure o botão (ou F4) enquanto fala a referência inteira.");
                return;
            }

            SetBibleStatus("Reconhecendo a fala… (na primeira vez o modelo de voz é baixado)");
            var heard = await _micService.TranscribeAsync(samples);
            if (string.IsNullOrWhiteSpace(heard))
            {
                SetBibleStatus("Não ouvi nada. Aproxime-se do microfone, confira o medidor de nível e tente de novo.");
                return;
            }

            AppLog.Info("[voz] ouvi: " + heard);
            var command = VoiceBibleCommandInterpreter.TryInterpret(heard);
            if (command is not null && await ExecuteVoiceCommandAsync(command, heard)) return;

            var parsed = VoiceBibleReferenceParser.TryParse(heard);
            if (parsed is null)
            {
                SetBibleStatus("Ouvi “" + heard + "”, mas não identifiquei uma referência. Tente: “João três dezesseis”.");
                return;
            }

            BibleSearchBox.Text = parsed.ToString();
            await LocateBibleReferenceAsync(project: false);
            ShowVoiceConfirmation(parsed, heard);
        }
        catch (Exception ex)
        {
            SetBibleStatus("Falha no reconhecimento por voz: " + ex.Message);
        }
        finally
        {
            _micBusy = false;
            BibleMicButton.IsEnabled = true;
            BibleMicButton.Content = MicIdleText;
            BibleMicLevelBar.Value = 0;
        }
    }

    private BibleReference EnsureProjectableVerse(BibleReference reference)
    {
        var clamped = BibleReferenceParser.ClampReference(
            reference,
            _bibleVoiceMatcher is not null ? _bibleVoiceMatcher.GetMaxVerse : null);
        if (clamped.VerseStart is int vs && vs >= 1) return clamped;
        return new BibleReference(clamped.Book, clamped.Chapter, 1, null);
    }

    private void ShowVoiceConfirmation(BibleReference reference, string heard)
    {
        try
        {
            var projectable = EnsureProjectableVerse(reference);
            BibleVoiceHeardText.Text = $"Entendi: {projectable}";
            BibleVoiceHintText.Text = "Enter confirma e projeta · Esc descarta";
            BibleVoiceConfirmButton.IsEnabled = true;
            BibleVoiceConfirmPanel.Visibility = Visibility.Visible;
            SetBibleStatus("Confira a referência entendida antes de projetar.");
        }
        catch (Exception ex) { AppLog.Error("ShowVoiceConfirmation", ex); }
    }

    private void HideVoiceConfirmation()
    {
        try
        {
            if (BibleVoiceConfirmPanel is not null)
                BibleVoiceConfirmPanel.Visibility = Visibility.Collapsed;
            StopBibleTabPulse();
        }
        catch (Exception ex) { AppLog.Error("HideVoiceConfirmation", ex); }
    }

    private async void BibleVoiceConfirm_Click(object sender, RoutedEventArgs e)
    {
        try { await ConfirmVoiceProjectionAsync(); }
        catch (Exception ex) { AppLog.Error("BibleVoiceConfirm_Click", ex); SetBibleStatus("Erro ao projetar versículo por voz."); }
    }

    private void BibleVoiceDiscard_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            HideVoiceConfirmation();
            SetBibleStatus("Referência por voz descartada.");
        }
        catch (Exception ex) { AppLog.Error("BibleVoiceDiscard_Click", ex); }
    }

    private async Task ConfirmVoiceProjectionAsync()
    {
        try
        {
            if (BibleVoiceConfirmPanel.Visibility != Visibility.Visible || !BibleVoiceConfirmButton.IsEnabled) return;
            HideVoiceConfirmation();
            await ProjectBibleSelectionAsync();
        }
        catch (Exception ex) { AppLog.Error("ConfirmVoiceProjectionAsync", ex); SetBibleStatus("Erro ao projetar versículo por voz."); }
    }

    private void MainWindow_PreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.F4) return;
        e.Handled = true;
        _ = EndVoiceCaptureAsync();
    }

    /// <summary>Atalhos da voz (F4, Enter/Esc na confirmação) e da marcação por toque (Espaço/Backspace).</summary>
    private bool HandleVoiceAndTapKeys(System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.F1)
        {
            e.Handled = true;
            ShowHelp(WorkspaceTabs.SelectedItem);
            return true;
        }

        if (HandleBibleNavigationKeys(e)) return true;

        var typing = e.OriginalSource is System.Windows.Controls.TextBox or
            System.Windows.Controls.Primitives.TextBoxBase or
            System.Windows.Controls.ComboBox;

        if (WorkspaceTabs.SelectedItem == BibleWorkspaceTab &&
            (e.Key == System.Windows.Input.Key.F2 || e.Key == System.Windows.Input.Key.F3))
        {
            e.Handled = true;
            if (!e.IsRepeat) _ = StepBibleVerseAsync(e.Key == System.Windows.Input.Key.F3 ? 1 : -1);
            return true;
        }

        if (!typing && BibleVoiceConfirmPanel.Visibility == Visibility.Visible &&
            WorkspaceTabs.SelectedItem == BibleWorkspaceTab)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;
                _ = ConfirmVoiceProjectionAsync();
                return true;
            }
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                e.Handled = true;
                HideVoiceConfirmation();
                SetBibleStatus("Referência por voz descartada.");
                return true;
            }
        }

        if (_tapActive && !typing && e.OriginalSource is not Microsoft.Web.WebView2.Wpf.WebView2)
        {
            if (e.Key == System.Windows.Input.Key.Space)
            {
                e.Handled = true;
                if (!e.IsRepeat) TapMarkStanza();
                return true;
            }
            if (e.Key == System.Windows.Input.Key.Back)
            {
                e.Handled = true;
                if (!e.IsRepeat) TapUndo();
                return true;
            }
        }

        return false;
    }

    /// <summary>Executa um comando falado. Devolve false se o comando não se aplica (cai na referência).</summary>
    private async Task<bool> ExecuteVoiceCommandAsync(VoiceBibleCommand command, string heard)
    {
        var confirmationOpen = BibleVoiceConfirmPanel.Visibility == Visibility.Visible && BibleVoiceConfirmButton.IsEnabled;
        switch (command.Kind)
        {
            case VoiceBibleCommandKind.Confirm:
                if (!confirmationOpen) return false;
                await ConfirmVoiceProjectionAsync();
                return true;
            case VoiceBibleCommandKind.Cancel:
                HideVoiceConfirmation();
                SetBibleStatus("Cancelado por voz.");
                return true;
            case VoiceBibleCommandKind.Next:
                await StepBibleVerseAsync(1);
                return true;
            case VoiceBibleCommandKind.Previous:
                await StepBibleVerseAsync(-1);
                return true;
            case VoiceBibleCommandKind.Project:
                HideVoiceConfirmation();
                await ProjectBibleSelectionAsync();
                return true;
            case VoiceBibleCommandKind.Clear:
                ClearBibleProjection_Click(this, new RoutedEventArgs());
                return true;
            case VoiceBibleCommandKind.Verse:
                if (_bibleVerses.Count == 0)
                {
                    SetBibleStatus("Abra um capítulo antes de pedir um versículo (ouvi: “" + heard + "”).");
                    return true;
                }
                SelectBibleVerses(command.VerseStart!.Value, command.VerseEnd);
                BibleVoiceHeardText.Text = "Entendi: versículo" + (command.VerseEnd.HasValue ? "s " + command.VerseStart + " a " + command.VerseEnd : " " + command.VerseStart)
                    + "    (ouvi: “" + heard + "”)";
                BibleVoiceHintText.Text = "Enter confirma e projeta · Esc descarta";
                BibleVoiceConfirmButton.IsEnabled = true;
                BibleVoiceConfirmPanel.Visibility = Visibility.Visible;
                return true;
        }
        return false;
    }

    // === Escuta contínua local da Bíblia por voz (microfone ou mesa de som) ===
    private BibleVoiceMatcher? _bibleVoiceMatcher;
    private BibleVoiceDetectorService? _bibleVoiceDetector;
    private System.Windows.Threading.DispatcherTimer? _bibleTabPulseTimer;
    private bool _bibleTabPulseOn;
    private (BibleVoiceDetection Detection, string Transcript, long InferenceMs)? _pendingVoiceBibleDetection;
    private readonly List<(BibleVoiceDetection Detection, string Transcript, long InferenceMs)> _recentVoiceBibleCaptures = new();

    private BibleVoiceMatcher GetBibleVoiceMatcher()
    {
        if (_bibleVoiceMatcher is not null) return _bibleVoiceMatcher;
        var matcher = new BibleVoiceMatcher(seedCommonVerses: true);
        var cacheRoot = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "BibleCache");
        _ = Task.Run(() => matcher.LoadCachedChaptersFromDirectory(cacheRoot));
        _bibleVoiceMatcher = matcher;
        return matcher;
    }

    private void BibleContinuousVoice_Click(object sender, RoutedEventArgs e)
    {
        if (_bibleVoiceDetector is { IsRunning: true })
            StopContinuousBibleVoice();
        else
            StartContinuousBibleVoice();
    }

    private void StartContinuousBibleVoice()
    {
        try
        {
            if (BibleMicDeviceBox.Items.Count == 0) RefreshMicrophoneDevices();
            var device = BibleMicDeviceBox.SelectedItem as MicrophoneDevice;
            _bibleVoiceDetector ??= CreateBibleVoiceDetector();
            _bibleVoiceDetector.Start(device?.Number ?? BibleVoiceDetectorService.AutoDetectDeviceNumber);
            BibleContinuousVoiceButton.Content = "● Ouvindo voz";
            BibleContinuousVoiceButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x12, 0x7A, 0x4E));
            BibleVoiceMuteButton.IsEnabled = true;
            BibleVoiceMuteButton.Content = "🔇 Mutar";
            BibleVoiceMuteButton.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
            BibleVoiceStatusPill.Text = "Ouvindo...";
            BibleVoiceStatusPill.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x9E, 0xF5, 0xC8));
            SetBibleStatus($"Escuta de voz ativada ({_bibleVoiceDetector.ActiveDeviceLabel}). Fale uma referência ou trecho.");
        }
        catch (Exception ex)
        {
            SetBibleStatus("Não foi possível iniciar a escuta de voz: " + ex.Message);
            BibleVoiceStatusPill.Text = "Erro";
        }
    }

    private void StopContinuousBibleVoice()
    {
        try { _bibleVoiceDetector?.Stop(); } catch { }
        BibleContinuousVoiceButton.Content = "🎙 Ouvir voz";
        BibleContinuousVoiceButton.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
        BibleVoiceMuteButton.IsEnabled = false;
        BibleVoiceMuteButton.Content = "🔇 Mutar";
        BibleVoiceMuteButton.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
        BibleVoiceStatusPill.Text = "Desligado";
        BibleVoiceStatusPill.Foreground = (System.Windows.Media.Brush)FindResource("TextMuted");
        BibleMicLevelBar.Value = 0;
        SetBibleStatus("Escuta de voz da Bíblia desligada.");
    }

    private void BibleVoiceMute_Click(object sender, RoutedEventArgs e)
    {
        if (_bibleVoiceDetector is not { IsRunning: true }) return;
        bool nowMuted = !_bibleVoiceDetector.IsMuted;
        _bibleVoiceDetector.IsMuted = nowMuted;
        if (nowMuted)
        {
            BibleVoiceMuteButton.Content = "🔊 Desmutar";
            BibleVoiceMuteButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x8C, 0x4A, 0x10));
            SetBibleStatus("Escuta de voz mutada. Clique em 🔊 Desmutar para voltar a ouvir.");
        }
        else
        {
            BibleVoiceMuteButton.Content = "🔇 Mutar";
            BibleVoiceMuteButton.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
            SetBibleStatus($"Escuta de voz reativada ({_bibleVoiceDetector.ActiveDeviceLabel}).");
        }
    }

    private BibleVoiceDetectorService CreateBibleVoiceDetector()
    {
        // When the user explicitly enabled Voice Bible ("Ouvir voz"), never silently block the mic
        // for background Pedidos pre-preparation.
        var detector = new BibleVoiceDetectorService(
            GetBibleVoiceMatcher(),
            () => false);
        detector.LevelChanged += (_, level) =>
            Dispatcher.BeginInvoke(new Action(() => BibleMicLevelBar.Value = level));
        detector.StatusChanged += (_, status) =>
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (status.StartsWith("Ouvindo", StringComparison.OrdinalIgnoreCase) &&
                    (BibleVoiceStatusPill.Text.StartsWith("Ouviu:", StringComparison.OrdinalIgnoreCase) ||
                     BibleVoiceStatusPill.Text.StartsWith("Detectado:", StringComparison.OrdinalIgnoreCase)))
                    return;
                BibleVoiceStatusPill.Text = status;
                if (status.StartsWith("Pausado", StringComparison.OrdinalIgnoreCase))
                    BibleVoiceStatusPill.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xFF, 0xB0, 0x20));
                else if (status.StartsWith("Ouvindo", StringComparison.OrdinalIgnoreCase) || status.StartsWith("Processando", StringComparison.OrdinalIgnoreCase))
                    BibleVoiceStatusPill.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x9E, 0xF5, 0xC8));
                else
                    BibleVoiceStatusPill.Foreground = (System.Windows.Media.Brush)FindResource("TextMuted");
            }));
        detector.TranscriptHeard += (_, payload) =>
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var snippet = payload.Transcript.Length > 34 ? payload.Transcript[..31] + "..." : payload.Transcript;
                BibleVoiceStatusPill.Text = $"Ouviu: “{snippet}” ({payload.InferenceMs / 1000.0:F1}s)";
                BibleVoiceStatusPill.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x9E, 0xF5, 0xC8));
            }));
        detector.VerseDetected += (_, payload) =>
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                try
                {
                    var projectable = EnsureProjectableVerse(payload.Detection.Reference);
                    BibleVoiceStatusPill.Text = $"Detectado: {projectable}";
                    BibleVoiceStatusPill.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x6C, 0xFF, 0xA8));
                    await OnContinuousBibleVerseDetectedAsync(payload.Detection, payload.Transcript, payload.InferenceMs);
                }
                catch (Exception ex) { AppLog.Error("VerseDetected UI", ex); }
            }));
        return detector;
    }

    private async Task OnContinuousBibleVerseDetectedAsync(BibleVoiceDetection detection, string transcript, long inferenceMs)
    {
        try
        {
            if (WorkspaceTabs.SelectedItem == BibleWorkspaceTab)
            {
                _pendingVoiceBibleDetection = null;
                StopBibleTabPulse();
                await PresentVoiceBibleDetectionAsync(detection, transcript, inferenceMs);
            }
            else
            {
                _pendingVoiceBibleDetection = (detection, transcript, inferenceMs);
                StartBibleTabPulse();
            }
        }
        catch (Exception ex) { AppLog.Error("OnContinuousBibleVerseDetectedAsync", ex); }
    }

    private async Task PresentVoiceBibleDetectionAsync(BibleVoiceDetection detection, string transcript, long inferenceMs)
    {
        try
        {
            var effectiveRef = EnsureProjectableVerse(detection.Reference);
            bool defaultedToVerse1 = !detection.Reference.VerseStart.HasValue || detection.Reference.VerseStart.Value <= 0;
            BibleSearchBox.Text = effectiveRef.ToString();
            await LocateBibleReferenceAsync(project: false);

            int pct = (int)Math.Round(detection.Confidence * 100);
            string preview = detection.PreviewSnippet;
            if (string.IsNullOrWhiteSpace(preview) && effectiveRef.VerseStart is int vs && vs >= 1 && vs <= _bibleVerses.Count)
                preview = _bibleVerses[vs - 1].Text;
            if (preview.Length > 130) preview = preview[..127] + "...";

            string timingStr = inferenceMs < 1000 ? $"{inferenceMs}ms" : $"{inferenceMs / 1000.0:F1}s";
            BibleVoiceHeardText.Text = string.IsNullOrWhiteSpace(preview)
                ? $"{effectiveRef} ({pct}%)"
                : $"{effectiveRef} ({pct}%) — “{preview}”";
            BibleVoiceHintText.Text =
                $"Captado por voz ({detection.SourceKind}, {timingStr}) · ouvi: “{transcript}”" +
                (defaultedToVerse1 ? " · verso 1 pronto (Enter projeta · Esc ignora · ou clique outro verso)" : " · Enter projeta · Esc ignora");
            BibleVoiceConfirmButton.IsEnabled = true;
            BibleVoiceConfirmPanel.Visibility = Visibility.Visible;
            RecordRecentVoiceBibleCapture(detection, transcript, inferenceMs);
            SetBibleStatus($"Versículo captado por voz: {effectiveRef}. Clique em ▶ Projetar ou ✕ Ignorar.");
        }
        catch (Exception ex) { AppLog.Error("PresentVoiceBibleDetectionAsync", ex); }
    }

    private void RecordRecentVoiceBibleCapture(BibleVoiceDetection detection, string transcript, long inferenceMs)
    {
        var key = EnsureProjectableVerse(detection.Reference).ToString();
        _recentVoiceBibleCaptures.RemoveAll(x => string.Equals(EnsureProjectableVerse(x.Detection.Reference).ToString(), key, StringComparison.Ordinal));
        _recentVoiceBibleCaptures.Insert(0, (detection, transcript, inferenceMs));
        while (_recentVoiceBibleCaptures.Count > 5) _recentVoiceBibleCaptures.RemoveAt(_recentVoiceBibleCaptures.Count - 1);

        if (BibleVoiceRecentPanel is null) return;
        BibleVoiceRecentPanel.Children.Clear();
        if (_recentVoiceBibleCaptures.Count <= 1)
        {
            BibleVoiceRecentPanel.Visibility = Visibility.Collapsed;
            return;
        }
        var lbl = new System.Windows.Controls.TextBlock
        {
            Text = "Recentes:",
            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x9E, 0xD5, 0xF5)),
            FontSize = 10.5,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 6, 0)
        };
        BibleVoiceRecentPanel.Children.Add(lbl);
        foreach (var item in _recentVoiceBibleCaptures)
        {
            var captured = item;
            var rText = EnsureProjectableVerse(captured.Detection.Reference).ToString();
            var btn = new System.Windows.Controls.Button
            {
                Content = rText,
                FontSize = 10.5,
                Padding = new Thickness(7, 2, 7, 2),
                Margin = new Thickness(0, 0, 5, 2),
                MinHeight = 22,
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x0E, 0x35, 0x5C)),
                Foreground = System.Windows.Media.Brushes.White,
                ToolTip = $"Selecionar {rText} para projetar"
            };
            btn.Click += async (_, _) => await PresentVoiceBibleDetectionAsync(captured.Detection, captured.Transcript, captured.InferenceMs);
            BibleVoiceRecentPanel.Children.Add(btn);
        }
        BibleVoiceRecentPanel.Visibility = Visibility.Visible;
    }

    private void OnBibleTabActivatedForVoice()
    {
        StopBibleTabPulse();
        if (_pendingVoiceBibleDetection is { } pending)
        {
            _pendingVoiceBibleDetection = null;
            _ = PresentVoiceBibleDetectionAsync(pending.Detection, pending.Transcript, pending.InferenceMs);
        }
    }

    private void ApplyBibleTabPulseVisual(bool on)
    {
        // Pulse the ENTIRE Bíblia tab button in a vibrant harmonious teal/gold glow (no tiny dot).
        var bg = on
            ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xD9, 0x77, 0x06))
            : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x0F, 0x76, 0x6E));
        var border = on
            ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xFB, 0xBF, 0x24))
            : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x38, 0xBD, 0xF8));
        var iconBg = on
            ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF5, 0x9E, 0x0B))
            : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x14, 0xB8, 0xA6));

        if (BibleWorkspaceTab is not null)
        {
            BibleWorkspaceTab.Background = bg;
            BibleWorkspaceTab.BorderBrush = border;
        }
        if (BibleTabPulseBorder is not null)
        {
            BibleTabPulseBorder.Background = System.Windows.Media.Brushes.Transparent;
            BibleTabPulseBorder.BorderBrush = System.Windows.Media.Brushes.Transparent;
        }
        if (BibleVoiceTabIconBorder is not null)
        {
            BibleVoiceTabIconBorder.Background = iconBg;
            BibleVoiceTabIconBorder.BorderBrush = border;
        }
        if (BibleTabHeaderText is not null)
            BibleTabHeaderText.Foreground = System.Windows.Media.Brushes.White;
    }

    private void StartBibleTabPulse()
    {
        if (BibleVoiceAlertDot is not null)
            BibleVoiceAlertDot.Visibility = Visibility.Collapsed;
        _bibleTabPulseOn = true;
        ApplyBibleTabPulseVisual(true);
        if (_bibleTabPulseTimer is null)
        {
            _bibleTabPulseTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(520)
            };
            _bibleTabPulseTimer.Tick += (_, _) =>
            {
                _bibleTabPulseOn = !_bibleTabPulseOn;
                ApplyBibleTabPulseVisual(_bibleTabPulseOn);
            };
        }
        _bibleTabPulseTimer.Start();
    }

    private void StopBibleTabPulse()
    {
        _bibleTabPulseTimer?.Stop();
        _bibleTabPulseOn = false;
        if (BibleVoiceAlertDot is not null)
        {
            BibleVoiceAlertDot.Visibility = Visibility.Collapsed;
            BibleVoiceAlertDot.Opacity = 1.0;
        }
        if (BibleWorkspaceTab is not null)
        {
            BibleWorkspaceTab.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
            BibleWorkspaceTab.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
        }
        if (BibleTabPulseBorder is not null)
        {
            BibleTabPulseBorder.Background = System.Windows.Media.Brushes.Transparent;
            BibleTabPulseBorder.BorderBrush = System.Windows.Media.Brushes.Transparent;
        }
        if (BibleVoiceTabIconBorder is not null)
        {
            BibleVoiceTabIconBorder.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x0B, 0x42, 0x6B));
            BibleVoiceTabIconBorder.BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xA8, 0xEF, 0xFF));
        }
        if (BibleTabHeaderText is not null)
            BibleTabHeaderText.ClearValue(System.Windows.Controls.TextBlock.ForegroundProperty);
    }

    private void DisposeContinuousBibleVoice()
    {
        StopBibleTabPulse();
        try { _bibleVoiceDetector?.Dispose(); } catch { }
        _bibleVoiceDetector = null;
    }
}
