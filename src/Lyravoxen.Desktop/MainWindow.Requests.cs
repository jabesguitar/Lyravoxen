using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using Lyravoxen.Models;
using Lyravoxen.Offline;
using Lyravoxen.Services;

namespace Lyravoxen;

// 📥 Pedidos: músicas enviadas pelas pessoas pela página de pedidos (/pedido) ficam numa lista de espera.
public partial class MainWindow
{
    private sealed class RequestLyricsWorkspace
    {
        public string Track { get; set; } = "";
        public string Artist { get; set; } = "";
        public string ManualText { get; set; } = "";
        public string Status { get; set; } = "";
        public bool IsExpanded { get; set; }
        public bool IsSearching { get; set; }
        public bool IsTrackManuallyEdited { get; set; }
        public bool IsArtistManuallyEdited { get; set; }
        public int SearchGeneration { get; set; }
        public List<LyricsPreview> Candidates { get; set; } = new();
        public string StagedVideoId { get; set; } = "";
        public List<List<string>> Stanzas { get; set; } = new();
        public List<double> StanzaStarts { get; set; } = new();
    }

    private readonly Dictionary<string, RequestLyricsWorkspace> _requestLyricsWorkspaces =
        new(StringComparer.Ordinal);

    private List<SongRequest> _requests = new();
    private readonly Dictionary<string, string> _blockedRequestSenders = LoadBlockedRequestSenders();
    private static string BlockedSendersFile => Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "pedidos-bloqueados.json");
    private static Dictionary<string, string> LoadBlockedRequestSenders()
    {
        try
        {
            var loaded = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(System.IO.File.ReadAllText(BlockedSendersFile));
            return loaded is null
                ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(loaded, StringComparer.OrdinalIgnoreCase);
        }
        catch { return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); }
    }
    private bool IsRequestSenderBlocked(string ip) => !string.IsNullOrWhiteSpace(ip) && _blockedRequestSenders.ContainsKey(ip);
    private void SaveBlockedRequestSenders()
    {
        try { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(BlockedSendersFile)!); System.IO.File.WriteAllText(BlockedSendersFile, System.Text.Json.JsonSerializer.Serialize(_blockedRequestSenders, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })); }
        catch (Exception ex) { AppLog.Error("Não foi possível salvar os remetentes bloqueados", ex); }
    }
    private async void ManageBlockedSenders()
    {
        var ip = PromptForText("Bloquear remetente", "IP do remetente (local ou público):");
        if (string.IsNullOrWhiteSpace(ip)) return;
        if (!IPAddress.TryParse(ip.Trim(), out var parsedIp))
        {
            System.Windows.MessageBox.Show(_requestsWindow ?? this, "Informe um endereço IPv4 ou IPv6 válido.", "Bloquear remetente", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        ip = parsedIp.ToString();
        var label = PromptForText("Identificar remetente", "Nome para identificar este IP:", ip) ?? ip;
        _blockedRequestSenders[ip] = label.Trim(); SaveBlockedRequestSenders();
        if (CloudConfigured)
        {
            var cloud = await CloudRequestClient.SetBlockedAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken, ip, label.Trim(), true);
            StatusText.Text = cloud.Ok ? "Remetente bloqueado localmente e na internet: " + label : "Bloqueado localmente. Bloqueio na internet não sincronizado: " + cloud.Message;
        }
        else StatusText.Text = "Remetente bloqueado localmente: " + label + ". Configure pedidos na nuvem para bloquear o link público.";
        RefreshRequestsWindow();
    }
    private async void BlockSender(string ip, string name)
    {
        if (!IPAddress.TryParse(ip, out var parsed)) return;
        ip = parsed.ToString();
        _blockedRequestSenders[ip] = name;
        SaveBlockedRequestSenders();
        if (CloudConfigured)
        {
            var cloud = await CloudRequestClient.SetBlockedAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken, ip, name, true);
            StatusText.Text = cloud.Ok ? "IP bloqueado na internet e neste computador: " + ip : "IP bloqueado neste computador, mas a nuvem não confirmou: " + cloud.Message;
        }
        else StatusText.Text = "IP bloqueado apenas neste computador. Configure a conexão com a nuvem para bloquear o formulário público.";
        RefreshRequestsWindow();
    }

    private async void UnblockSender(string ip)
    {
        var cloudOk = !CloudConfigured;
        if (CloudConfigured)
        {
            var cloud = await CloudRequestClient.SetBlockedAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken, ip, "", false);
            cloudOk = cloud.Ok;
        }
        _blockedRequestSenders.Remove(ip);
        SaveBlockedRequestSenders();
        StatusText.Text = cloudOk ? "Bloqueio removido: " + ip : "Bloqueio removido localmente, mas ainda pode estar ativo no Worker: " + ip;
        RefreshRequestsWindow();
    }

    private async Task RefreshCloudBlockedSendersAsync()
    {
        if (!CloudConfigured) return;
        var result = await CloudRequestClient.GetBlockedAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken);
        if (!result.Ok)
        {
            StatusText.Text = "Não foi possível atualizar bloqueios do Worker: " + result.Message;
            return;
        }
        foreach (var sender in result.Items)
            if (IPAddress.TryParse(sender.Ip, out var parsed))
                _blockedRequestSenders[parsed.ToString()] = sender.Name;
        SaveBlockedRequestSenders();
        RefreshRequestsWindow();
    }


    private Window? _requestsWindow;
    private System.Windows.Controls.ScrollViewer? _requestsScrollViewer;
    private System.Windows.Controls.StackPanel? _requestsPanel;
    private bool _requestsRefreshPending;
    private string _requestsLastRenderFingerprint = "";
    private readonly Dictionary<string, System.Windows.Controls.Border> _requestCardCache = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _requestCardFingerprints = new(StringComparer.Ordinal);
    private bool _requestsRefreshQueuedAgain;
    private bool _requestsPostProcessingScheduled;
    private WhatsAppSettings _whatsApp = new();
    private DispatcherTimer? _clipTimer;
    private string _lastClip = "";

    private void InitializeRequests()
    {
        _requests = SongRequestStore.Load();
        _whatsApp = WhatsAppSettings.Load();
        Loaded += (_, _) =>
        {
            UpdateRequestsButton();
            StartClipboardWatch();
            StartCloudPolling();
        };
    }

    // Pedidos que chegam por um grupo do WhatsApp: o operador seleciona e copia as mensagens no WhatsApp Web/Desktop
    // e o Lyravoxen importa sozinho (só textos que parecem pedido; links soltos copiados para outro fim são ignorados).
    private void StartClipboardWatch()
    {
        try { _lastClip = System.Windows.Clipboard.ContainsText() ? System.Windows.Clipboard.GetText() : ""; } catch { _lastClip = ""; }
        _clipTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
        _clipTimer.Tick += (_, _) => ClipboardTick();
        _clipTimer.Start();
    }

    private void ClipboardTick()
    {
        if (!_whatsApp.WatchClipboard) return;
        string? text;
        try { text = System.Windows.Clipboard.ContainsText() ? System.Windows.Clipboard.GetText() : null; }
        catch { return; } // a área de transferência pode estar em uso por outro programa; tenta no próximo ciclo
        if (string.IsNullOrEmpty(text) || text == _lastClip) return;
        _lastClip = text;
        if (!SongRequestStore.LooksLikeRequest(text)) return;
        var (added, _) = ImportMessageText(text);
        if (added > 0)
        {
            StatusText.Text = "📥 Pedido copiado do WhatsApp importado: " + added + (added == 1 ? " música." : " músicas.");
            AppLog.Info("Pedido importado da área de transferência: " + added);
        }
    }

    // ----- Pedidos pela internet (serviço gratuito na nuvem; ver CloudWorker) -----
    private DispatcherTimer? _cloudTimer;
    private string _cloudVersion = "";
    private bool _cloudBusy;
    private bool _cloudFailureLogged;
    private readonly HashSet<string> _cloudSeenIds = new();

    private void StartCloudPolling()
    {
        _cloudTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
        _cloudTimer.Tick += async (_, _) => await CloudTickAsync();
        _cloudTimer.Start();
        _ = CloudTickAsync();
    }

    private bool CloudConfigured => _whatsApp.CloudUrl.Length > 0 && _whatsApp.CloudToken.Length > 0;

    /// <summary>Busca os pedidos que chegaram ao serviço e importa os que este computador ainda não viu.</summary>
    private async Task CloudTickAsync(bool force = false)
    {
        if (_cloudBusy || !CloudConfigured || (!_whatsApp.CloudAuto && !force)) return;
        _cloudBusy = true;
        try
        {
            var result = await CloudRequestClient.FetchAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken, force ? "" : _cloudVersion);
            if (!result.Ok)
            {
                _cloudVersion = "";
                if (!_cloudFailureLogged) { AppLog.Info("Pedidos pela internet: " + result.Message); _cloudFailureLogged = true; }
                return;
            }
            _cloudFailureLogged = false;
            if (result.Items.Count == 0) { _cloudVersion = result.Version; return; }

            // Não apaga nada do serviço: assim vários computadores (casa, igreja) recebem os mesmos pedidos.
            // O serviço descarta sozinho depois de algumas horas; cada computador lembra o que já importou.
            var total = 0;
            foreach (var item in result.Items)
                if (_cloudSeenIds.Add(item.Id) && !IsRequestSenderBlocked(item.SenderIp)) total += ImportMessageText(item.Text, item.SenderIp, deferUiRefresh: true).Added;
            _cloudVersion = result.Version;
            if (total > 0)
            {
                SongRequestStore.Save(_requests);
                UpdateRequestsButton();
                ScheduleRequestsRefreshAndPrecheck();
                StatusText.Text = "📥 Pedido recebido pela internet: " + total + (total == 1 ? " música." : " músicas.");
                AppLog.Info("Pedidos pela internet: " + total + " música(s) de " + result.Items.Count + " mensagem(ns).");
            }
        }
        catch (Exception ex) { AppLog.Error("Pedidos pela internet falharam", ex); }
        finally { _cloudBusy = false; }
    }

    /// <summary>Importa pedidos de um texto (mensagem, várias mensagens ou conversa inteira). Devolve quantas músicas entraram.</summary>
    private (int Added, string Message) ImportMessageText(string text, string senderIp = "", bool deferUiRefresh = false)
    {
        var jsons = SongRequestStore.MessagesToJson(text);
        if (jsons.Count == 0) return (0, "Não encontrei links nessa mensagem.");
        var total = 0;
        var lastMessage = "";
        foreach (var json in jsons)
        {
            var (added, ok, message) = SongRequestStore.Parse(json, _requests, DateTime.Now);
            if (ok) { foreach (var request in added) request.SenderIp = senderIp; _requests.AddRange(added); total += added.Count; }
            else lastMessage = message;
        }
        if (total > 0 && !deferUiRefresh)
        {
            SongRequestStore.Save(_requests);
            UpdateRequestsButton();
            ScheduleRequestsRefreshAndPrecheck();
        }
        return (total, total > 0 ? "" : lastMessage);
    }

    private void UpdateRequestsButton() => RequestsButton.Content = "📥 Pedidos (" + _requests.Count + ")";

    
    private void ScheduleRequestsRefreshAndPrecheck()
    {
        if (_requestsPostProcessingScheduled) return;
        _requestsPostProcessingScheduled = true;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            _requestsPostProcessingScheduled = false;
            RefreshRequestsWindow();
            PrecheckRequestLyrics();
        }));
    }

    private Task<(bool Ok, string Message)> HandleSongRequestAsync(string json, string ip)
    {
        return Dispatcher.InvokeAsync(() =>
        {
            var (added, ok, message) = SongRequestStore.Parse(json, _requests, DateTime.Now);
            if (ok)
            {
                foreach (var request in added) request.SenderIp = ip;
                _requests.AddRange(added);
                SongRequestStore.Save(_requests);
                UpdateRequestsButton();
                var who = string.IsNullOrWhiteSpace(added[0].Group) ? "alguém" : added[0].Group;
                StatusText.Text = "📥 Novo pedido de " + who + ": " + added.Count + (added.Count == 1 ? " música." : " músicas.");
                AppLog.Info("Pedido recebido de " + who + " (" + ip + "): " + added.Count);
                ScheduleRequestsRefreshAndPrecheck();
            }
            return (ok, message);
        }).Task;
    }

    private void Requests_Click(object sender, RoutedEventArgs e)
    {
        V147Stage("requests_click");
        if (_requestsWindow is not null)
        {
            _requestsWindow.Activate();
            RefreshRequestsWindow();
            return;
        }

        _requestsPanel = new System.Windows.Controls.StackPanel { Margin = new Thickness(12) };
        var window = new Window
        {
            Title = "Lyravoxen — Pedidos recebidos",
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = Math.Min(1120, SystemParameters.WorkArea.Width - 24),
            Height = Math.Min(680, SystemParameters.WorkArea.Height - 24),
            MinWidth = 680,
            MinHeight = 500,
            Background = Hex("#06172F"),
            Content = _requestsScrollViewer = new System.Windows.Controls.ScrollViewer
            {
                Content = _requestsPanel,
                CanContentScroll = false,
                VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Disabled,
                Focusable = true,
                IsTabStop = true,
                PanningMode = System.Windows.Controls.PanningMode.VerticalOnly
            }
        };
        _requestsScrollViewer.PreviewMouseWheel += RequestsScrollViewer_PreviewMouseWheel;
        window.Closed += (_, _) =>
        {
            _requestsWindow = null;
            _requestsScrollViewer = null;
            _requestsPanel = null;
            _requestCardCache.Clear();
            _requestCardFingerprints.Clear();
            _requestsLastRenderFingerprint = "";
            _requestsRefreshPending = false;
            _requestsRefreshQueuedAgain = false;
        };
        _requestsWindow = window;
        RefreshRequestsWindow();
        window.Show();
        V147Stage("requests_window_show"); if (!string.IsNullOrWhiteSpace(_youTubeLabDirectory)) { try { File.WriteAllText(Path.Combine(_youTubeLabDirectory,"requests-hwnd.txt"),new System.Windows.Interop.WindowInteropHelper(window).Handle.ToInt64().ToString(System.Globalization.CultureInfo.InvariantCulture)); } catch { } }
        _ = RefreshCloudBlockedSendersAsync();
    }

    private static void RequestsScrollViewer_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
        if (sender is not System.Windows.Controls.ScrollViewer scroll) return;
        scroll.ScrollToVerticalOffset(scroll.VerticalOffset - e.Delta);
        e.Handled = true;
    }

    private System.Windows.Controls.TextBlock RequestText(string value, double size, bool bold = false, string color = "#EAF4FF") => new()
    {
        Text = value,
        FontSize = size,
        FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
        TextWrapping = TextWrapping.Wrap,
        Foreground = Hex(color),
        Margin = new Thickness(0, 0, 0, 5)
    };

    private System.Windows.Controls.Button RequestButton(string label, Action action)
    {
        var button = new System.Windows.Controls.Button
        {
            Content = label,
            Padding = new Thickness(13, 7, 13, 7),
            Margin = new Thickness(0, 5, 8, 0),
            MinHeight = 36,
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Foreground = Hex("#FFFFFF"),
            Background = Hex("#123E68"),
            BorderBrush = Hex("#168EB8"),
            BorderThickness = new Thickness(1),
            Cursor = System.Windows.Input.Cursors.Hand
        };
        button.Click += (_, _) => action();
        return button;
    }

    private void RefreshRequestsWindow()
    {
        if (_requestsPanel is null) return;
        if (_requestsScrollViewer is null)
        {
            RebuildRequestsWindowContent();
            return;
        }
        if (_requestsRefreshPending)
        {
            _requestsRefreshQueuedAgain = true;
            return;
        }
        _requestsRefreshPending = true;
        var scroll = _requestsScrollViewer;
        var window = _requestsWindow;
        var panel = _requestsPanel;
        var offset = scroll.VerticalOffset;
        var focused = System.Windows.Input.Keyboard.FocusedElement as FrameworkElement;
        var focusedRequestId = focused?.Tag as string;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            try
            {
                RebuildRequestsWindowContent();
                Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
                {
                    if (!ReferenceEquals(_requestsWindow, window) ||
                        !ReferenceEquals(_requestsScrollViewer, scroll) ||
                        !ReferenceEquals(_requestsPanel, panel))
                    {
                        _requestsRefreshPending = false;
                        _requestsRefreshQueuedAgain = false;
                        return;
                    }
                    scroll.UpdateLayout();
                    scroll.ScrollToVerticalOffset(offset);
                    if (!string.IsNullOrWhiteSpace(focusedRequestId))
                    {
                        var replacement = FindVisualChildByRequestTag(panel, focusedRequestId);
                        replacement?.Focus();
                    }
                    _requestsRefreshPending = false;
                    if (_requestsRefreshQueuedAgain)
                    {
                        _requestsRefreshQueuedAgain = false;
                        RefreshRequestsWindow();
                    }
                }));
            }
            catch
            {
                _requestsRefreshPending = false;
                if (_requestsRefreshQueuedAgain)
                {
                    _requestsRefreshQueuedAgain = false;
                    RefreshRequestsWindow();
                }
                throw;
            }
        }));
    }

        private static FrameworkElement? FindVisualChildByRequestTag(DependencyObject parent, string requestId)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is FrameworkElement element &&
                string.Equals(element.Tag as string, requestId, StringComparison.Ordinal))
                return element;
            var nested = FindVisualChildByRequestTag(child, requestId);
            if (nested is not null) return nested;
        }
        return null;
    }

    private string RequestTextState415(SongRequest request,bool queueIfMissing=true)
    {
        var original=RequestLyricsLine(request,queueIfMissing:queueIfMissing);
        var id=YouTubeLink.TryGetVideoId(request.Url);
        if(id==null||_aiPreparationMode==AiPreparationMode.Offline)return original;
        if(_replacementResults.TryGetValue(id,out var found)&&found.Result.TextAlternatives.Count>0&&
           RecordingLyricsHoldStore.Shared.IsHeld(id))return "Alternativa encontrada. Confira em Consultar fontes musicais.";
        if(!_automaticMusic.TryGetValue(id,out var item)||DateTime.UtcNow-item.Created>TimeSpan.FromMinutes(5)
            ||RecordingLyricsHoldStore.Shared.IsHeld(id))return original;
        return item.Result.State switch{
            "text_review_ready"=>"Letra encontrada para revisão. Tempos pendentes.",
            "text_review_conflict"=>"Versões diferentes. Confira a letra antes de sincronizar.",
            "text_fetch_incomplete"=>"Não foi possível ler todas as fontes.",
            "text_budget_exhausted"=>"Limite diário da pesquisa atingido.",
            _=>original};
    }
    private string RequestPreparationStateLabel(SongRequest request)
    {
        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        return string.IsNullOrWhiteSpace(videoId) ? "IA: link sem identificação de vídeo" : PreparationStateText(videoId);
    }

    private string ComputeRequestCardFingerprint(SongRequest request)
    {
        var workspace = GetRequestLyricsWorkspace(request);
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            request.Id, request.Name, request.SubmittedName, request.Artist, request.Group,
            request.Url, request.ReceivedAt, request.SenderIp, request.MetadataChecked,
            request.MetadataResolved, request.OfflineLocalPath, request.OfflineExpiresAt,
            IsBlocked = IsRequestSenderBlocked(request.SenderIp),
            PreparationState = RequestPreparationStateLabel(request),
            LyricsState = RequestTextState415(request, queueIfMissing: false),
            WorkspaceTrack = workspace.Track, WorkspaceArtist = workspace.Artist,
            WorkspaceManualText = workspace.ManualText, WorkspaceStatus = workspace.Status,
            workspace.IsExpanded, workspace.IsSearching, workspace.IsTrackManuallyEdited,
            workspace.IsArtistManuallyEdited, workspace.SearchGeneration, workspace.StagedVideoId,
            workspace.Stanzas, workspace.StanzaStarts,
            FreshnessDay = DateTime.Today, // V438-P34: a cor muda quando o dia vira
            CandidateState = workspace.Candidates.Select(candidate => new
            {
                candidate.FoundTrack, candidate.FoundArtist, candidate.Preview,
                candidate.CueCount, candidate.Availability, candidate.ArtistMatches
            }).ToArray()
        });
    }

    private System.Windows.Controls.Border BuildRequestCard(SongRequest request)
    {
        
                    var card = new System.Windows.Controls.Border
                    {
                        Tag = request.Id,
                        Background = Hex("#0B2548"),
                        BorderBrush = Hex("#167BA3"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(5, 3, 5, 3),
                        Margin = new Thickness(2)
                    };
                    // V438-P34: verde discreto = pedido ativo (recebido hoje / dentro da validade);
                    // vermelho discreto = pedido expirado (recebido em dia anterior).
                    var freshness = Lyravoxen.Services.RequestCardFreshness.Classify(request.ReceivedAt, DateTime.Today);
                    card.Background = Hex(freshness.Background);
                    card.BorderBrush = Hex(freshness.Border);
                    var normalBackground437=card.Background;
                    var normalBorder437=card.BorderBrush;
                    var hoverBackground437=Hex(freshness.HoverBackground);
                    var hoverBorder437=Hex(freshness.HoverBorder);
                    card.MouseEnter+=(_,_)=>{card.Background=hoverBackground437;card.BorderBrush=hoverBorder437;};
                    card.MouseLeave+=(_,_)=>{card.Background=normalBackground437;card.BorderBrush=normalBorder437;};
                    // V438-P33: cartão mais achatado — rótulo e valor na mesma linha, margens menores,
                    // mesmas informações, mesmos botões e mesmo comportamento de antes.
                    var content = new System.Windows.Controls.StackPanel();
                    System.Windows.Controls.TextBlock CompactText(string value, double size, bool bold = false, string color = "#EAF4FF")
                    {
                        var block = RequestText(value, size, bold, color);
                        block.Margin = new Thickness(0, 0, 0, 1);
                        return block;
                    }
                    System.Windows.Controls.TextBlock CompactPair(string label, string value, double size, string valueColor)
                    {
                        var block = CompactText("", size, false, "#35DDF5");
                        block.FontWeight = FontWeights.Bold;
                        block.Inlines.Add(new System.Windows.Documents.Run(label + " ") { Foreground = Hex("#35DDF5") });
                        block.Inlines.Add(new System.Windows.Documents.Run(value) { Foreground = Hex(valueColor) });
                        return block;
                    }
                    content.Children.Add(CompactText(string.IsNullOrWhiteSpace(request.Name) ? "MÚSICA SEM TÍTULO IDENTIFICADO" : request.Name, 15, true, "#FFFFFF"));
                    if (!string.IsNullOrWhiteSpace(request.SubmittedName) &&
                        !string.Equals(request.SubmittedName, request.Name, StringComparison.OrdinalIgnoreCase))
                        content.Children.Add(CompactText("TÍTULO INFORMADO: " + request.SubmittedName, 10, false, "#AFC8DF"));
                    var artistAndSender = new System.Windows.Controls.WrapPanel { Margin = new Thickness(0, 0, 0, 1) };
                    var artistPair = CompactPair("INTÉRPRETE:", string.IsNullOrWhiteSpace(request.Artist) ? "Aguardando identificação pelo link" : request.Artist, 13, "#F3C969");
                    artistPair.Margin = new Thickness(0, 0, 14, 0);
                    artistAndSender.Children.Add(artistPair);
                    var senderPair = CompactPair("PEDIDO POR:", string.IsNullOrWhiteSpace(request.Group) ? "Não informado" : request.Group, 12, "#D5E6F5");
                    senderPair.Margin = new Thickness(0);
                    artistAndSender.Children.Add(senderPair);
                    content.Children.Add(artistAndSender);
                    if (request.MetadataChecked && !request.MetadataResolved)
                        content.Children.Add(CompactText("⚠ Título e intérprete não puderam ser separados com segurança. Confira os campos antes da busca.", 10, false, "#F3C969"));
                    else if (!request.MetadataChecked)
                        content.Children.Add(CompactText("Identificando título e intérprete pelo link do vídeo…", 10, false, "#9BC7E1"));
                    var linkRow = new System.Windows.Controls.DockPanel { Margin = new Thickness(0, 1, 0, 1), LastChildFill = true };
                    var linkLabel = CompactPair("LINK:", "", 10, "#35DDF5");
                    linkLabel.Margin = new Thickness(0, 0, 6, 0);
                    linkLabel.VerticalAlignment = System.Windows.VerticalAlignment.Center;
                    System.Windows.Controls.DockPanel.SetDock(linkLabel, System.Windows.Controls.Dock.Left);
                    linkRow.Children.Add(linkLabel);
                    var urlText = new System.Windows.Controls.TextBox
                    {
                        Text = request.Url,
                        IsReadOnly = true,
                        TextWrapping = TextWrapping.NoWrap,
                        FontSize = 11,
                        Foreground = Hex("#9DD9F5"),
                        Background = Hex("#06172F"),
                        BorderBrush = Hex("#245B88"),
                        Padding = new Thickness(3, 1, 3, 1),
                        Margin = new Thickness(0),
                        ToolTip = "LINK ENVIADO: " + request.Url
                    };
                    linkRow.Children.Add(urlText);
                    content.Children.Add(linkRow);
                    content.Children.Add(CompactText("Recebido em " + request.ReceivedAt.ToString("dd/MM/yyyy 'às' HH:mm") +
                        (string.IsNullOrWhiteSpace(request.SenderIp) ? "" : " · IP " + request.SenderIp), 10, false, "#AFC8DF"));
                    content.Children.Add(CompactText(RequestPreparationStateLabel(request), 11, true, "#35DDF5"));
                    content.Children.Add(CompactText(RequestTextState415(request), 11, false, "#EAF4FF"));
                    content.Children.Add(BuildRequestLyricsExpander(request));
                    if (!string.IsNullOrWhiteSpace(request.OfflineLocalPath))
                        content.Children.Add(RequestText(File.Exists(request.OfflineLocalPath) && (!request.OfflineExpiresAt.HasValue || request.OfflineExpiresAt.Value > DateTime.Now)
                            ? "✓ CÓPIA OFFLINE PRONTA · válida até " + request.OfflineExpiresAt?.ToString("dd/MM/yyyy")
                            : "⚠ CÓPIA OFFLINE EXPIRADA OU AUSENTE", 11, true, "#43E0B1"));
        
                    if (!string.IsNullOrWhiteSpace(request.SenderIp))
                    {
                        var ipAction = _blockedRequestSenders.ContainsKey(request.SenderIp)
                            ? RequestButton("Desbloquear IP", () => UnblockSender(request.SenderIp))
                            : RequestButton("Bloquear IP", () => BlockSender(request.SenderIp, request.Group));
                        ipAction.FontSize = 10;
                        ipAction.MinHeight = 24;
                        ipAction.Padding = new Thickness(6, 1, 6, 1);
                        ipAction.Margin = new Thickness(0, 1, 0, 0);
                        content.Children.Add(ipAction);
                    }
        
                    var buttons = new System.Windows.Controls.WrapPanel { Margin = new Thickness(0, 1, 0, 0) };
                    var item = request;
                    var prepareNextButton = RequestButton("▶ Preparar próxima", () => PrepareRequestAsNext(item));
                    prepareNextButton.Tag = item.Id;
                    buttons.Children.Add(prepareNextButton);
                    buttons.Children.Add(RequestButton("⬇ Baixar offline", () => ImportOfflineForRequest(item)));
                    buttons.Children.Add(RequestButton("Abrir link", () => OpenRequest(item)));
                    // V438-P34: rótulo curto para o botão caber na mesma linha dos outros três.
                    var discardButton = RequestButton("Descartar", () => RemoveRequest(item));
                    discardButton.ToolTip = "Descartar pedido";
                    buttons.Children.Add(discardButton);
                    foreach(var control412 in buttons.Children.OfType<System.Windows.Controls.Button>()){
                        control412.MinHeight=23;control412.Padding=new Thickness(4,1,4,1);
                        control412.Margin=new Thickness(1,0,1,0);control412.FontSize=11;
                    }
                    content.Children.Add(buttons);
                    card.Child = content;
                    return card;
    }

private string ComputeRequestsRenderFingerprint()
    {
        // Refreshes can arrive repeatedly from cloud polling and AI status events.
        // Keep the existing WPF visual tree when the underlying displayed state is unchanged.
        var requestState = _requests
            .OrderBy(r => r.Id, StringComparer.Ordinal)
            .Select(r => new
            {
                r.Id, r.Name, r.SubmittedName, r.Artist, r.Group, r.Url, r.ReceivedAt,
                r.SenderIp, r.MetadataChecked, r.MetadataResolved, r.OfflineLocalPath, r.OfflineExpiresAt,
                PreparationState = RequestPreparationStateLabel(r),
                LyricsState = RequestTextState415(r, queueIfMissing: false)
            })
            .ToArray();
        var workspaceState = _requestLyricsWorkspaces
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => new
            {
                Id = pair.Key,
                pair.Value.Track,
                pair.Value.Artist,
                pair.Value.ManualText,
                pair.Value.Status,
                pair.Value.IsExpanded,
                pair.Value.IsSearching,
                pair.Value.IsTrackManuallyEdited,
                pair.Value.IsArtistManuallyEdited,
                pair.Value.SearchGeneration,
                pair.Value.StagedVideoId,
                pair.Value.Stanzas,
                pair.Value.StanzaStarts,
                CandidateState = pair.Value.Candidates.Select(candidate => new
                {
                    candidate.FoundTrack, candidate.FoundArtist, candidate.Preview,
                    candidate.CueCount, candidate.Availability, candidate.ArtistMatches
                }).ToArray()
            })
            .ToArray();
        var blockedState = _blockedRequestSenders.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToArray();
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            FreshnessDay = DateTime.Today, // V438-P34
            Requests = requestState,
            Workspaces = workspaceState,
            Blocked = blockedState,
            _whatsApp.CloudUrl,
            _whatsApp.OnlineRequestLink,
            _whatsApp.GroupName,
            _whatsApp.WatchClipboard
        });
    }

    private void RebuildRequestsWindowContent()
    {
        if (_requestsPanel is null) return;
        var renderFingerprint = ComputeRequestsRenderFingerprint();
        if (string.Equals(renderFingerprint, _requestsLastRenderFingerprint, StringComparison.Ordinal))
            return;
        _requestsPanel.Children.Clear();

        var header = new System.Windows.Controls.Border
        {
            Background = Hex("#0B2B50"),
            BorderBrush = Hex("#087F9E"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(16),
            Margin = new Thickness(0, 0, 0, 12)
        };
        header.Padding=new Thickness(8,3,8,3);
        header.Margin=new Thickness(0,0,0,4);
        header.Child=RequestText("PEDIDOS RECEBIDOS  ·  "+_requests.Count,15,true,"#FFFFFF");
        _requestsPanel.Children.Add(header);

        var toolbar = new System.Windows.Controls.WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
        toolbar.Children.Add(RequestButton("🛡 IPs bloqueados", ManageBlockedSenders));
        toolbar.Children.Add(RequestButton("↻ Atualizar bloqueios", () => _ = RefreshCloudBlockedSendersAsync()));
        _requestsPanel.Children.Add(toolbar);

        var settings = new System.Windows.Controls.StackPanel { Margin = new Thickness(8, 5, 8, 8) };
        var urls = _remote?.LocalUrls().Select(u => u + "pedido").ToList() ?? new List<string>();
        var link = urls.FirstOrDefault(u => u.Contains("//192.168.", StringComparison.Ordinal)) ?? urls.FirstOrDefault();
        settings.Children.Add(RequestText(link is null
            ? "Sem rede local encontrada. Conecte o computador ao Wi-Fi para receber pedidos na mesma rede."
            : "LINK DA REDE LOCAL — compartilhe com quem estiver no mesmo Wi-Fi", 12, true, "#35DDF5"));
        if (link is not null)
        {
            settings.Children.Add(new System.Windows.Controls.TextBox { Text = string.Join("\n", urls), IsReadOnly = true, FontSize = 13, Margin = new Thickness(0, 2, 0, 6), Padding = new Thickness(8) });
            settings.Children.Add(RequestButton("Copiar link da rede local", () =>
            {
                try { System.Windows.Clipboard.SetText(link); StatusText.Text = "Link de pedidos copiado: " + link; }
                catch (Exception ex) { StatusText.Text = "Não foi possível copiar: " + ex.Message; }
            }));
        }

        var cloudLink = _whatsApp.OnlineRequestLink;
        settings.Children.Add(RequestText("PEDIDOS PELA INTERNET — funciona em qualquer rede", 12, true, "#35DDF5"));
        var qrImage = MakeQrImage(cloudLink);
        if (qrImage is not null)
            settings.Children.Add(new System.Windows.Controls.Image { Source = qrImage, Width = 130, Height = 130, HorizontalAlignment = System.Windows.HorizontalAlignment.Left, Margin = new Thickness(0, 3, 0, 4) });
        settings.Children.Add(new System.Windows.Controls.TextBox { Text = cloudLink, IsReadOnly = true, FontSize = 13, Margin = new Thickness(0, 2, 0, 6), Padding = new Thickness(8) });
        settings.Children.Add(RequestButton("Copiar link da internet", () =>
        {
            try { System.Windows.Clipboard.SetText(cloudLink); StatusText.Text = "Link copiado: " + cloudLink; }
            catch (Exception ex) { StatusText.Text = "Não foi possível copiar: " + ex.Message; }
        }));

        settings.Children.Add(RequestText("WHATSAPP — " + (!string.IsNullOrWhiteSpace(_whatsApp.GroupName) ? _whatsApp.GroupName : "configuração de grupo"), 12, true, "#35DDF5"));
        settings.Children.Add(RequestText("Copie as mensagens no WhatsApp Web/Desktop (Ctrl+C) para importar automaticamente " +
            (_whatsApp.WatchClipboard ? "— recurso ligado." : "— importação automática desligada nas configurações."), 11, false, "#B8D5EA"));
        var setupButtons = new System.Windows.Controls.WrapPanel();
        setupButtons.Children.Add(RequestButton("Configurar internet", CloudSettingsDialog));
        setupButtons.Children.Add(RequestButton("Configurar WhatsApp", WhatsAppSettingsDialog));
        setupButtons.Children.Add(RequestButton("Colar pedido", ImportRequestDialog));
        setupButtons.Children.Add(RequestButton("Importar conversa .txt", ImportChatFile));
        settings.Children.Add(setupButtons);

        var settingsExpander = new System.Windows.Controls.Expander
        {
            Header = "⚙ Configurar recebimento de pedidos e links",
            IsExpanded = false,
            Foreground = Hex("#35DDF5"),
            FontSize = 13,
            FontWeight = FontWeights.Bold,
            Background = Hex("#0A2342"),
            BorderBrush = Hex("#245B88"),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(12),
            Margin = new Thickness(0, 0, 0, 14),
            Content = settings
        };
        _requestsPanel.Children.Add(settingsExpander);

        if (_blockedRequestSenders.Count > 0)
        {
            var blockedPanel = new System.Windows.Controls.StackPanel { Margin = new Thickness(8, 4, 8, 8) };
            foreach (var blocked in _blockedRequestSenders.ToList())
            {
                var row = new System.Windows.Controls.WrapPanel();
                row.Children.Add(RequestText("Bloqueado: " + blocked.Value + " · " + blocked.Key, 12, false, "#FF9BAE"));
                row.Children.Add(RequestButton("Desbloquear", () => UnblockSender(blocked.Key)));
                blockedPanel.Children.Add(row);
            }
            _requestsPanel.Children.Add(new System.Windows.Controls.Expander
            {
                Header = "Remetentes bloqueados (" + _blockedRequestSenders.Count + ")",
                Foreground = Hex("#FF9BAE"),
                Content = blockedPanel,
                Margin = new Thickness(0, 0, 0, 10)
            });
        }

        _requestsPanel.Children.Add(RequestText("LISTA DE PEDIDOS", 14, true, "#35DDF5"));
        if (_requests.Count == 0)
        {
            var empty = new System.Windows.Controls.Border
            {
                Background = Hex("#0B2341"),
                BorderBrush = Hex("#245B88"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18),
                Margin = new Thickness(0, 8, 0, 0),
                Child = RequestText("Nenhum pedido aguardando no momento.", 14, false, "#B8D5EA")
            };
            _requestsPanel.Children.Add(empty);
            _requestCardCache.Clear();
            _requestCardFingerprints.Clear();
            _requestLyricsWorkspaces.Clear();
            _requestsLastRenderFingerprint = ComputeRequestsRenderFingerprint();
            return;
        }

        // Numeração PEDIDO N continua pela ordem de chegada (mais antigo = 01), mesmo com outra ordem visual.
        var arrivalOrder = _requests.OrderBy(r => r.ReceivedAt).ThenBy(r => r.Id, StringComparer.Ordinal).ToList();
        var arrivalNumbers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int arrivalIndex = 0; arrivalIndex < arrivalOrder.Count; arrivalIndex++)
            arrivalNumbers[arrivalOrder[arrivalIndex].Id] = arrivalIndex + 1;
        // Pedidos ativos (ATIVO · HOJE) sempre no topo, mais novos primeiro; expirados abaixo, também mais novos primeiro.
        var pedidosToday = DateTime.Today;
        var orderedRequests = arrivalOrder
            .OrderByDescending(r => !Lyravoxen.Services.RequestCardFreshness.Classify(r.ReceivedAt, pedidosToday).IsExpired)
            .ThenByDescending(r => r.ReceivedAt)
            .ThenByDescending(r => r.Id, StringComparer.Ordinal)
            .ToList();
        var cardsGrid = new System.Windows.Controls.WrapPanel { ItemWidth = 480 };
        cardsGrid.SizeChanged += (_, _) => { double w = cardsGrid.ActualWidth; if (w > 0) { int cols = w >= 825 ? 3 : 2; double tile = Math.Floor(w / cols); if (Math.Abs(cardsGrid.ItemWidth - tile) >= 1) cardsGrid.ItemWidth = tile; } };
        _requestsPanel.Children.Add(cardsGrid);
        var activeRequestIds = new HashSet<string>(orderedRequests.Select(r => r.Id), StringComparer.Ordinal);
        foreach (var request in orderedRequests)
        {
            var cardFingerprint = ComputeRequestCardFingerprint(request);
            if (!_requestCardCache.TryGetValue(request.Id, out var card) ||
                !_requestCardFingerprints.TryGetValue(request.Id, out var previousFingerprint) ||
                !string.Equals(previousFingerprint, cardFingerprint, StringComparison.Ordinal))
            {
                card = BuildRequestCard(request);
                _requestCardCache[request.Id] = card;
                _requestCardFingerprints[request.Id] = cardFingerprint;
            }
            if (card.Parent is System.Windows.Controls.Panel oldParent) oldParent.Children.Remove(card);
            if (card.Child is System.Windows.Controls.StackPanel cardContent)
            {
                if (cardContent.Children.Count > 0 && cardContent.Children[0] is FrameworkElement previousNumber && Equals(previousNumber.Tag, "ArrivalNumber")) cardContent.Children.RemoveAt(0);
                var number = RequestText("PEDIDO " + arrivalNumbers[request.Id].ToString("00"), 10, true, "#35DDF5");
                number.Margin = new Thickness(0);
                number.VerticalAlignment = System.Windows.VerticalAlignment.Center;
                // V438-P34: número do pedido e selo de validade (ATIVO · HOJE / EXPIRADO) na mesma linha.
                var freshnessHeader = Lyravoxen.Services.RequestCardFreshness.Classify(request.ReceivedAt, DateTime.Today);
                var headerRow = new System.Windows.Controls.DockPanel { Margin = new Thickness(0, 0, 0, 1), LastChildFill = false, Tag = "ArrivalNumber" };
                System.Windows.Controls.DockPanel.SetDock(number, System.Windows.Controls.Dock.Left);
                headerRow.Children.Add(number);
                var freshnessBadge = new System.Windows.Controls.Border
                {
                    Background = Hex(freshnessHeader.BadgeBackground),
                    BorderBrush = Hex(freshnessHeader.Border),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(5, 0, 5, 0),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    ToolTip = freshnessHeader.IsExpired
                        ? "Pedido recebido em dia anterior: expirado."
                        : "Pedido recebido hoje: ativo, dentro da validade.",
                    Child = new System.Windows.Controls.TextBlock
                    {
                        Text = freshnessHeader.Badge,
                        FontSize = 9,
                        FontWeight = FontWeights.Bold,
                        Foreground = Hex(freshnessHeader.BadgeForeground)
                    }
                };
                System.Windows.Controls.DockPanel.SetDock(freshnessBadge, System.Windows.Controls.Dock.Right);
                headerRow.Children.Add(freshnessBadge);
                cardContent.Children.Insert(0, headerRow);
            }
            card.Margin = new Thickness(2); // V438-P33 cartões mais juntos
            cardsGrid.Children.Add(card);
        }
        foreach (var staleId in _requestCardCache.Keys.Where(id => !activeRequestIds.Contains(id)).ToList())
        {
            _requestCardCache.Remove(staleId);
            _requestCardFingerprints.Remove(staleId);
            _requestLyricsWorkspaces.Remove(staleId);
        }
        _requestsLastRenderFingerprint = ComputeRequestsRenderFingerprint();
    }

    private RequestLyricsWorkspace GetRequestLyricsWorkspace(SongRequest request)
    {
        if (_requestLyricsWorkspaces.TryGetValue(request.Id, out var existing)) return existing;
        var created = new RequestLyricsWorkspace
        {
            Track = request.Name,
            Artist = request.Artist
        };
        if (YouTubeLink.TryGetVideoId(request.Url) is { } videoId &&
            _permanentLyrics?.Find(videoId, request.Url) is { } archived &&
            (!string.IsNullOrWhiteSpace(archived.FullLyrics) || archived.Cues.Count > 0))
        {
            if (!string.IsNullOrWhiteSpace(archived.TrackName)) created.Track = archived.TrackName;
            if (!string.IsNullOrWhiteSpace(archived.Artist)) created.Artist = archived.Artist;
            created.ManualText = archived.FullLyrics ?? "";
            if (archived.Cues.Count == 0 && !string.IsNullOrWhiteSpace(archived.FullLyrics))
            {
                created.StagedVideoId = videoId;
                created.Stanzas = TapSyncPlanner.SplitStanzas(archived.FullLyrics);
                created.Status = "Texto deste pedido já está salvo sem tempos. Marque cada estrofe quando o vídeo exato estiver tocando.";
            }
            else
            {
                created.Status = "Este pedido já tem letra sincronizada salva no arquivo permanente (" +
                    archived.Cues.Count + " tempos).";
            }
        }
        _requestLyricsWorkspaces[request.Id] = created;
        return created;
    }

    private System.Windows.Controls.Expander BuildRequestLyricsExpander(SongRequest request)
    {
        var workspace = GetRequestLyricsWorkspace(request);
        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        var expander = new System.Windows.Controls.Expander
        {
            Header = "🔎 Buscar ou preparar letra",
            IsExpanded = workspace.IsExpanded,
            Foreground = Hex("#35DDF5"),
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Background = Hex("#081D38"),
            BorderBrush = Hex("#245B88"),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(6, 1, 6, 1),
            Margin = new Thickness(0, 1, 0, 0)
        };
        expander.Expanded += (_, _) => workspace.IsExpanded = true;
        expander.Collapsed += (_, _) => workspace.IsExpanded = false;

        var body = new System.Windows.Controls.StackPanel();
        body.Children.Add(RequestText(
            "Pesquise uma versão e confira a prévia. A letra ficará vinculada a este pedido, sem alterar a lista de músicas.",
            11, false, "#B8D5EA"));

        var names = new System.Windows.Controls.Grid { Margin = new Thickness(0, 5, 0, 3) };
        names.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        names.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var trackBox = new System.Windows.Controls.TextBox
        {
            Text = workspace.Track,
            Height = 34,
            Padding = new Thickness(8, 5, 8, 5),
            Margin = new Thickness(0, 0, 5, 0),
            FontSize = 12,
            ToolTip = "Título da música"
        };
        trackBox.TextChanged += (_, _) =>
        {
            workspace.Track = trackBox.Text;
            workspace.IsTrackManuallyEdited = true;
        };
        var artistBox = new System.Windows.Controls.TextBox
        {
            Text = workspace.Artist,
            Height = 34,
            Padding = new Thickness(8, 5, 8, 5),
            Margin = new Thickness(5, 0, 0, 0),
            FontSize = 12,
            ToolTip = "Conjunto ou intérprete"
        };
        artistBox.TextChanged += (_, _) =>
        {
            workspace.Artist = artistBox.Text;
            workspace.IsArtistManuallyEdited = true;
        };
        System.Windows.Controls.Grid.SetColumn(trackBox, 0);
        System.Windows.Controls.Grid.SetColumn(artistBox, 1);
        names.Children.Add(trackBox);
        names.Children.Add(artistBox);
        body.Children.Add(names);

        var searchActions = new System.Windows.Controls.WrapPanel { Margin = new Thickness(0, 2, 0, 5) };
        var searchButton = RequestButton(workspace.IsSearching ? "Pesquisando..." : "🔍 Buscar versões", () => _ = SearchRequestLyricsAsync(request, workspace));
        searchButton.IsEnabled = !workspace.IsSearching && !string.IsNullOrWhiteSpace(workspace.Track);
        searchActions.Children.Add(searchButton);
        var refreshState = RequestButton("↻ Atualizar estado da música", () => RefreshRequestsWindow());
        searchActions.Children.Add(refreshState);
        body.Children.Add(searchActions);

        if (!string.IsNullOrWhiteSpace(workspace.Status))
            body.Children.Add(RequestText(workspace.Status, 11, true, "#F3C969"));

        if (workspace.Candidates.Count > 0)
        {
            body.Children.Add(RequestText("VERSÕES ENCONTRADAS — escolha uma depois de conferir", 10, true, "#35DDF5"));
            for (var index = 0; index < workspace.Candidates.Count; index++)
            {
                var candidate = workspace.Candidates[index];
                var card = new System.Windows.Controls.Border
                {
                    Background = Hex("#0B2548"),
                    BorderBrush = Hex(candidate.Availability == LyricsAvailability.Synced ? "#168E91" : "#8A6B35"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(9),
                    Margin = new Thickness(0, 4, 0, 4)
                };
                var candidateContent = new System.Windows.Controls.StackPanel();
                var candidateNeedsReview = LyricsPreviewService.RequiresSyncReviewForVideo(
                    candidate, YouTubeLink.TryGetVideoId(request.Url));
                var state = candidateNeedsReview
                    ? "⚠ NEEDS REVIEW · " + candidate.CueCount + " tempos"
                    : candidate.Availability == LyricsAvailability.Synced
                        ? "✅ SINCRONIZADA · identidade exata"
                        : "🟡 SOMENTE TEXTO · sem tempos";
                candidateContent.Children.Add(RequestText(state, 10, true,
                    candidateNeedsReview ? "#F3C969" :
                    candidate.Availability == LyricsAvailability.Synced ? "#43E0B1" : "#F3C969"));
                if (candidateNeedsReview)
                    candidateContent.Children.Add(RequestText(
                        LyricsPreviewService.BuildSyncReviewMessage(candidate, YouTubeLink.TryGetVideoId(request.Url)),
                        10, true, "#F3C969"));
                candidateContent.Children.Add(RequestText(candidate.FoundTrack +
                    (string.IsNullOrWhiteSpace(candidate.FoundArtist) ? "" : " — " + candidate.FoundArtist),
                    13, true, "#FFFFFF"));
                if (!candidate.ArtistMatches)
                    candidateContent.Children.Add(RequestText("⚠ O intérprete não confere com o pedido. Confira a gravação antes de usar.",
                        10, true, "#F3C969"));
                candidateContent.Children.Add(RequestText(candidate.Preview, 11, false, "#D9E8F5"));
                var candidateActions = new System.Windows.Controls.WrapPanel();
                var selectedCandidate = candidate;
                candidateActions.Children.Add(RequestButton(
                    candidateNeedsReview
                        ? "Revisar candidata e salvar neste pedido"
                        : candidate.Availability == LyricsAvailability.Synced
                            ? "Usar sincronização de identidade exata"
                            : "Salvar texto e sincronizar por estrofe",
                    () => SaveRequestLyricsCandidate(request, workspace, selectedCandidate)));
                candidateContent.Children.Add(candidateActions);
                card.Child = candidateContent;
                body.Children.Add(card);
            }
        }

        body.Children.Add(RequestText("OU COLE UMA LETRA AUTORIZADA", 10, true, "#35DDF5"));
        var manualText = new System.Windows.Controls.TextBox
        {
            Text = workspace.ManualText,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
            MinHeight = 82,
            MaxHeight = 150,
            Padding = new Thickness(8),
            FontSize = 12,
            Background = Hex("#06172F"),
            Foreground = Hex("#EAF4FF")
        };
        manualText.TextChanged += (_, _) => workspace.ManualText = manualText.Text;
        body.Children.Add(manualText);
        var pasteActions = new System.Windows.Controls.WrapPanel();
        pasteActions.Children.Add(RequestButton("Salvar texto sem tempos", () =>
            SaveRequestPlainLyrics(request, workspace, workspace.Track, workspace.Artist, workspace.ManualText)));
        body.Children.Add(pasteActions);

        if (!string.IsNullOrWhiteSpace(workspace.StagedVideoId) && workspace.StagedVideoId == videoId)
            AddRequestStanzaSyncControls(body, request, workspace, videoId);

        if (videoId is null)
            body.Children.Add(RequestText("A associação automática exige um link do YouTube com ID identificável. Para outros links, use Baixar offline e associe o arquivo pela Biblioteca Offline.",
                10, false, "#F3C969"));

        expander.Content = body;
        return expander;
    }

    private async Task SearchRequestLyricsAsync(SongRequest request, RequestLyricsWorkspace workspace)
    {
        if (workspace.IsSearching) return;
        if (string.IsNullOrWhiteSpace(workspace.Track))
        {
            workspace.Status = "Informe o título da música para pesquisar.";
            RefreshRequestsWindow();
            return;
        }

        var generation = ++workspace.SearchGeneration;
        workspace.IsSearching = true;
        workspace.IsExpanded = true;
        workspace.Status = "Consultando o catálogo gratuito de letras...";
        workspace.Candidates.Clear();
        RefreshRequestsWindow();

        try
        {
            await _lyricsGate.WaitAsync();
            LyricsCandidateSearchResult result;
            try { result = await LyricsPreviewService.SearchCandidatesAsync(workspace.Track, workspace.Artist); }
            finally { _lyricsGate.Release(); }
            if (generation != workspace.SearchGeneration) return;
            workspace.Candidates = result.Candidates;
            workspace.Status = result.Message;
        }
        catch (Exception ex)
        {
            AppLog.Error("Busca de letra no cartão de Pedidos falhou", ex);
            workspace.Status = "Não foi possível concluir a busca. Confira a internet ou cole uma letra manualmente.";
        }
        finally
        {
            if (generation == workspace.SearchGeneration)
            {
                workspace.IsSearching = false;
                RefreshRequestsWindow();
            }
        }
    }

    private bool CanStoreRequestLyrics(SongRequest request, out string videoId, out string message)
    {
        videoId = YouTubeLink.TryGetVideoId(request.Url) ?? "";
        if (videoId.Length == 0)
        {
            message = "Este pedido não contém um link de YouTube identificável. Não é possível vincular a letra a um vídeo com segurança.";
            return false;
        }
        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId))
        {
            message = "Esta gravação possui histórico de suspensão. Edite e confira a ficha pelo Cadastro de Letras no computador.";
            return false;
        }
        if (_permanentLyrics is null)
        {
            message = "O arquivo permanente de letras ainda não está disponível. Confira a configuração da Biblioteca Offline.";
            return false;
        }
        message = "";
        return true;
    }

    private LibraryVideo CreateRequestLyricsArchiveVideo(
        SongRequest request, string videoId, string track, string artist)
    {
        var existing = _permanentLyrics?.Find(videoId, request.Url);
        return existing ?? new LibraryVideo
        {
            VideoId = videoId,
            Url = request.Url,
            Title = string.IsNullOrWhiteSpace(request.Name) ? track : request.Name,
            TrackName = track,
            Artist = artist
        };
    }

    private void SaveRequestLyricsCandidate(SongRequest request, RequestLyricsWorkspace workspace, LyricsPreview candidate)
    {
        if (!CanStoreRequestLyrics(request, out var videoId, out var message))
        {
            workspace.Status = message;
            RefreshRequestsWindow();
            return;
        }

        if (RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId))
        {
            workspace.Status = "A candidata possui origem com histórico de suspensão. Pesquise outra candidata ou confira pelo Cadastro.";
            RefreshRequestsWindow();
            return;
        }

        if (!candidate.ArtistMatches &&
            System.Windows.MessageBox.Show(_requestsWindow ?? this,
                "O intérprete retornado pelo catálogo não corresponde claramente ao intérprete informado no pedido. Deseja usar esta versão mesmo assim?",
                "Conferir versão da letra", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        var candidateNeedsReview = LyricsPreviewService.RequiresSyncReviewForVideo(candidate, videoId);
        if (candidateNeedsReview &&
            System.Windows.MessageBox.Show(_requestsWindow ?? this,
                LyricsPreviewService.BuildSyncReviewMessage(candidate, videoId) +
                "\n\nSe confirmar, será criada uma ficha independente para este vídeo. A ficha original e perfis Validated não serão alterados.",
                "Revisão de sincronização", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        // Recheck after modal dialogs (which may pump dispatcher events).
        if (!CanStoreRequestLyrics(request, out var currentId, out message) ||
            !string.Equals(currentId, videoId, StringComparison.Ordinal) ||
            RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId))
        {
            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade ou a conferência da candidata mudou. Pesquise novamente." : message;
            RefreshRequestsWindow();
            return;
        }

        var librarySync = LyricsPreviewService.LibraryMatch(videoId, _library);
        if (candidate.Cues.Count >= 2 &&
            (candidate.Availability == LyricsAvailability.Synced || candidateNeedsReview ||
             LyricsPreviewService.IsExactSavedTimelineForVideo(candidate, videoId)))
        {
            if (librarySync is { CueCount: > 0 })
            {
                workspace.Status = "A Biblioteca já contém " + librarySync.CueCount +
                    " tempos sincronizados para este vídeo. A sincronização existente foi preservada.";
                RefreshRequestsWindow();
                return;
            }
            var existing = _permanentLyrics?.Find(videoId, request.Url);
            if (existing is { Cues.Count: > 0 })
            {
                workspace.Status = "Este vídeo já tem sincronização salva (" + existing.Cues.Count +
                    " tempos). A versão existente foi preservada e não será substituída automaticamente.";
                RefreshRequestsWindow();
                return;
            }

            var track = string.IsNullOrWhiteSpace(candidate.FoundTrack) ? workspace.Track.Trim() : candidate.FoundTrack;
            var artist = string.IsNullOrWhiteSpace(candidate.FoundArtist) ? workspace.Artist.Trim() : candidate.FoundArtist;
            var archived = CreateRequestLyricsArchiveVideo(request, videoId, track, artist);
            archived.VideoId = videoId;
            archived.Url = request.Url;
            archived.TrackName = track;
            archived.Artist = artist;
            archived.FullLyrics = string.IsNullOrWhiteSpace(candidate.PlainText)
                ? string.Join(Environment.NewLine, candidate.Cues.Select(cue => cue.Text))
                : candidate.PlainText;
            archived.Cues = LyricsPreviewService.CopyCuesForSavedTarget(candidate, videoId);
            try
            {
                _permanentLyrics!.Save(archived);
                workspace.StagedVideoId = "";
                workspace.Status = archived.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue))
                    ? "Candidata salva no arquivo permanente para revisão. Tempos provisórios não serão projetados automaticamente."
                    : "✅ Letra sincronizada salva no arquivo permanente deste pedido (" +
                        archived.Cues.Count + " tempos). O pedido permanece na lista.";
                AppLog.Info("Letra sincronizada associada ao pedido " + request.Id + " / vídeo " + videoId +
                    " sem alterar a Biblioteca.");
                RefreshRequestsWindow();
            }
            catch (Exception ex)
            {
                AppLog.Error("Falha ao salvar letra sincronizada do pedido", ex);
                workspace.Status = "Não foi possível salvar no arquivo permanente: " + ex.Message;
                RefreshRequestsWindow();
            }
            return;
        }

        SaveRequestPlainLyrics(request, workspace,
            string.IsNullOrWhiteSpace(candidate.FoundTrack) ? workspace.Track : candidate.FoundTrack,
            string.IsNullOrWhiteSpace(candidate.FoundArtist) ? workspace.Artist : candidate.FoundArtist,
            candidate.PlainText);
    }

    private void SaveRequestPlainLyrics(SongRequest request, RequestLyricsWorkspace workspace, string track, string artist, string plainText)
    {
        if (!CanStoreRequestLyrics(request, out var videoId, out var message))
        {
            workspace.Status = message;
            RefreshRequestsWindow();
            return;
        }

        plainText = (plainText ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        if (plainText.Length < 20)
        {
            workspace.Status = "A letra está muito curta. Confira o texto e tente novamente.";
            RefreshRequestsWindow();
            return;
        }

        var librarySync = LyricsPreviewService.LibraryMatch(videoId, _library);
        if (librarySync is { CueCount: > 0 })
        {
            workspace.Status = "A Biblioteca já contém sincronização para este vídeo. A versão existente foi preservada.";
            RefreshRequestsWindow();
            return;
        }
        var existing = _permanentLyrics?.Find(videoId, request.Url);
        if (existing is { Cues.Count: > 0 })
        {
            workspace.Status = "Este vídeo já tem letra sincronizada salva. O texto novo não substituirá os tempos existentes.";
            RefreshRequestsWindow();
            return;
        }
        if (existing is not null && !string.IsNullOrWhiteSpace(existing.FullLyrics) &&
            !string.Equals(existing.FullLyrics.Trim(), plainText, StringComparison.Ordinal) &&
            System.Windows.MessageBox.Show(_requestsWindow ?? this,
                "Já existe uma letra em texto para este vídeo. Deseja substituí-la por esta versão?",
                "Letra do pedido", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        if (!CanStoreRequestLyrics(request, out var currentId, out message) ||
            !string.Equals(currentId, videoId, StringComparison.Ordinal))
        {
            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade do pedido mudou. Confira novamente." : message;
            RefreshRequestsWindow();
            return;
        }

        track = string.IsNullOrWhiteSpace(track) ? request.Name.Trim() : track.Trim();
        artist = string.IsNullOrWhiteSpace(artist) ? request.Group.Trim() : artist.Trim();
        workspace.Track = track;
        workspace.Artist = artist;
        workspace.ManualText = plainText;
        var archived = CreateRequestLyricsArchiveVideo(request, videoId, track, artist);
        archived.VideoId = videoId;
        archived.Url = request.Url;
        archived.TrackName = track;
        archived.Artist = artist;
        archived.FullLyrics = plainText;
        archived.Cues.Clear();

        try
        {
            _permanentLyrics!.Save(archived);
            workspace.StagedVideoId = videoId;
            workspace.Stanzas = TapSyncPlanner.SplitStanzas(plainText);
            workspace.StanzaStarts.Clear();
            workspace.Status = "🟡 Texto salvo sem tempos (" + workspace.Stanzas.Count +
                " estrofes). A sincronização começa quando este vídeo estiver tocando.";
            AppLog.Info("Texto sem tempos associado ao pedido " + request.Id + " / vídeo " + videoId +
                " no arquivo permanente, sem alterar a Biblioteca.");
            RefreshRequestsWindow();
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao salvar texto do pedido", ex);
            workspace.Status = "Não foi possível salvar o texto: " + ex.Message;
            RefreshRequestsWindow();
        }
    }

    private static LyricCue CloneRequestCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds,
        Text = cue.Text,
        SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex,
        SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence,
        NeedsReview = cue.NeedsReview,
        IsManual = cue.IsManual
    };

    private bool IsRequestVideoPlaying(string videoId) =>
        _currentVideo is not null &&
        string.Equals(_currentVideo.VideoId, videoId, StringComparison.Ordinal) &&
        (_isLocalAudioPlaying || _lastPlayerState == 1);

    private void PrepareRequestForLyricsSync(SongRequest request, RequestLyricsWorkspace workspace, string videoId)
    {
        if (IsRequestVideoPlaying(videoId))
        {
            workspace.Status = "Este vídeo já está tocando. Você pode começar a marcar as estrofes agora, sem preparar a faixa novamente.";
            RefreshRequestsWindow();
            return;
        }

        var nextId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        var offlineNextId = _nextOfflineVideo?.VideoId ?? "";
        var alreadyPrepared = nextId == videoId || offlineNextId == videoId;
        if (!alreadyPrepared && (!string.IsNullOrWhiteSpace(_nextVideoUrl) || _nextOfflineVideo is not null))
        {
            workspace.Status = "Outra música já está preparada como próxima. Ela foi preservada; toque-a ou encerre essa preparação antes de preparar este pedido.";
            RefreshRequestsWindow();
            return;
        }

        if (!alreadyPrepared)
        {
            var prepared = PrepareNextForRemote(videoId, request.Name, replace: false);
            if (!prepared.Ok)
            {
                workspace.Status = prepared.Message;
                RefreshRequestsWindow();
                return;
            }
        }

        workspace.Status = "Próxima preparada sem remover este pedido. Use o botão Tocar próxima na tela principal. A marcação ficará disponível quando este vídeo estiver tocando.";
        RefreshRequestsWindow();
    }

    private void MarkRequestStanzaStart(SongRequest request, RequestLyricsWorkspace workspace, string videoId)
    {
        if (!IsRequestVideoPlaying(videoId))
        {
            workspace.Status = "A marcação só funciona quando o vídeo deste pedido estiver carregado e tocando. Nenhum comando foi enviado ao player.";
            RefreshRequestsWindow();
            return;
        }
        if (workspace.Stanzas.Count == 0)
        {
            workspace.Status = "Não há estrofes para marcar. Salve primeiro uma letra em texto.";
            RefreshRequestsWindow();
            return;
        }
        if (workspace.StanzaStarts.Count >= workspace.Stanzas.Count)
        {
            workspace.Status = "Todas as estrofes já têm marcação. Use Concluir sincronização ou desfaça a última marcação.";
            RefreshRequestsWindow();
            return;
        }

        var seconds = _isLocalAudioPlaying
            ? LocalAudioPlayer.Position.TotalSeconds
            : _lastKnownPlaybackSeconds;
        if (!double.IsFinite(seconds) || seconds < 0)
        {
            workspace.Status = "O tempo atual ainda não está disponível. Aguarde a reprodução estabilizar.";
            RefreshRequestsWindow();
            return;
        }
        if (workspace.StanzaStarts.Count > 0 && seconds <= workspace.StanzaStarts[^1] + 0.15)
        {
            workspace.Status = "A nova marcação precisa acontecer depois da anterior. Use Desfazer última se marcou cedo demais.";
            RefreshRequestsWindow();
            return;
        }

        workspace.StanzaStarts.Add(seconds);
        var marked = workspace.StanzaStarts.Count;
        workspace.Status = "Marcação " + marked + "/" + workspace.Stanzas.Count + " registrada em " +
            TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss") +
            ". O player não foi pausado nem reposicionado.";
        RefreshRequestsWindow();
    }

    private void UndoRequestStanzaStart(SongRequest request, RequestLyricsWorkspace workspace)
    {
        if (workspace.StanzaStarts.Count == 0) return;
        workspace.StanzaStarts.RemoveAt(workspace.StanzaStarts.Count - 1);
        workspace.Status = "Última marcação removida. Restam " + workspace.StanzaStarts.Count +
            "/" + workspace.Stanzas.Count + ".";
        RefreshRequestsWindow();
    }

    private void CompleteRequestLyricsSync(SongRequest request, RequestLyricsWorkspace workspace, string videoId)
    {
        if (!CanStoreRequestLyrics(request, out var currentId, out var message) ||
            !string.Equals(currentId, videoId, StringComparison.Ordinal))
        {
            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade do pedido mudou. Confira novamente." : message;
            RefreshRequestsWindow();
            return;
        }
        if (!IsRequestVideoPlaying(videoId))
        {
            workspace.Status = "O vídeo deste pedido não está tocando agora. Nenhuma sincronização foi concluída.";
            RefreshRequestsWindow();
            return;
        }
        if (workspace.StanzaStarts.Count != workspace.Stanzas.Count || workspace.Stanzas.Count == 0)
        {
            workspace.Status = "Marque o início de todas as " + workspace.Stanzas.Count + " estrofes antes de concluir.";
            RefreshRequestsWindow();
            return;
        }

        var starts = workspace.StanzaStarts.ToList();
        var stanzas = workspace.Stanzas.Select(stanza => (IReadOnlyList<string>)stanza).ToList();
        var cues = TapSyncPlanner.BuildCues(stanzas, starts, secondsPerLineForLast: 3.0);
        if (cues.Count == 0)
        {
            workspace.Status = "Não foi possível gerar os tempos a partir das marcações.";
            RefreshRequestsWindow();
            return;
        }

        for (var i = 0; i < cues.Count; i++)
        {
            cues[i].IsManual = true;
            cues[i].NeedsReview = true;
            cues[i].SourceLineIndex = i;
        }

        var librarySync = LyricsPreviewService.LibraryMatch(videoId, _library);
        if (librarySync is { CueCount: > 0 })
        {
            workspace.Status = "A Biblioteca já contém uma sincronização para este vídeo. A versão existente foi preservada.";
            RefreshRequestsWindow();
            return;
        }
        var existing = _permanentLyrics?.Find(videoId, request.Url);
        if (existing is { Cues.Count: > 0 })
        {
            workspace.Status = "Uma sincronização já foi salva para este vídeo. A versão existente foi preservada.";
            RefreshRequestsWindow();
            return;
        }

        var archived = CreateRequestLyricsArchiveVideo(request, videoId, workspace.Track, workspace.Artist);
        archived.VideoId = videoId;
        archived.Url = request.Url;
        archived.TrackName = workspace.Track;
        archived.Artist = workspace.Artist;
        archived.FullLyrics = string.IsNullOrWhiteSpace(workspace.ManualText)
            ? string.Join("\n\n", workspace.Stanzas.Select(stanza => string.Join("\n", stanza)))
            : workspace.ManualText;
        archived.Cues = cues.Select(CloneRequestCue).ToList();

        try
        {
            _permanentLyrics!.Save(archived);
            // Atualiza apenas a timeline em memória. Não altera a ficha da Biblioteca nem o player.
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(cues));
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            _lastAutomaticCue = -1;
            _manualProjectionMode = false;
            _manualDraftProjectionActive = false;
            SyncLyricsProjectionModeControl();
            workspace.StagedVideoId = "";
            workspace.StanzaStarts.Clear();
            workspace.Status = "✅ Sincronização concluída: " + cues.Count +
                " linhas receberam tempos estimados entre " + starts.Count +
                " marcações. Revise os tempos depois; a música e a saída de áudio não foram alteradas.";
            AppLog.Info("Sincronização por estrofe concluída para pedido " + request.Id + " / vídeo " + videoId +
                "; estrofes=" + starts.Count + ", cues=" + cues.Count + ".");
            RefreshRequestsWindow();
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao concluir sincronização do pedido", ex);
            workspace.Status = "Não foi possível salvar a sincronização: " + ex.Message;
            RefreshRequestsWindow();
        }
    }

    private void AddRequestStanzaSyncControls(
        System.Windows.Controls.Panel body, SongRequest request, RequestLyricsWorkspace workspace, string videoId)
    {
        var currentlyPlaying = IsRequestVideoPlaying(videoId);
        var completed = workspace.StanzaStarts.Count == workspace.Stanzas.Count && workspace.Stanzas.Count > 0;
        body.Children.Add(RequestText("SINCRONIZAÇÃO SIMPLIFICADA · " + workspace.Stanzas.Count + " estrofes",
            10, true, "#35DDF5"));
        body.Children.Add(RequestText(
            currentlyPlaying
                ? "Este é o vídeo atual. Toque em Marcar início da estrofe no começo de cada parte. Os tempos das linhas intermediárias serão estimados."
                : "Para marcar, este vídeo precisa estar tocando. Prepare como próxima sem remover o pedido e use Tocar próxima; depois volte aqui e atualize o estado.",
            10, false, currentlyPlaying ? "#43E0B1" : "#F3C969"));
        var actions = new System.Windows.Controls.WrapPanel();
        var markButton = RequestButton(
            currentlyPlaying
                ? "⏱ Marcar estrofe " + Math.Min(workspace.StanzaStarts.Count + 1, workspace.Stanzas.Count) + "/" + workspace.Stanzas.Count
                : "⏱ Marcar indisponível",
            () => MarkRequestStanzaStart(request, workspace, videoId));
        markButton.IsEnabled = currentlyPlaying && !completed;
        actions.Children.Add(markButton);
        var undo = RequestButton("↶ Desfazer última marcação", () => UndoRequestStanzaStart(request, workspace));
        undo.IsEnabled = workspace.StanzaStarts.Count > 0;
        actions.Children.Add(undo);
        var complete = RequestButton("Concluir sincronização", () => CompleteRequestLyricsSync(request, workspace, videoId));
        complete.IsEnabled = completed && currentlyPlaying;
        actions.Children.Add(complete);
        if (!currentlyPlaying)
            actions.Children.Add(RequestButton("Preparar como próxima (manter pedido)", () =>
                PrepareRequestForLyricsSync(request, workspace, videoId)));
        body.Children.Add(actions);
        body.Children.Add(RequestText("Marcações: " + workspace.StanzaStarts.Count + "/" + workspace.Stanzas.Count +
            " · cada toque marca o começo de uma estrofe; os intervalos internos são aproximados.",
            10, false, "#B8D5EA"));
    }

    private bool EnsureYoutubeDownloadConsent()
    {
        var consentFile = Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "youtube-audio-consent.json");
        try
        {
            if (File.Exists(consentFile) &&
                System.Text.Json.JsonDocument.Parse(File.ReadAllText(consentFile)).RootElement.TryGetProperty("authorizedUseConfirmed", out var saved) &&
                saved.ValueKind == System.Text.Json.JsonValueKind.True) return true;
        }
        catch { /* consentimento corrompido: solicita novamente */ }

        var answer = System.Windows.MessageBox.Show(_requestsWindow ?? this,
            "O download integrado usa o yt-dlp oficial para obter a faixa de áudio pública em M4A. Use somente em gravações próprias, de domínio público ou para as quais você tenha autorização. O Lyravoxen não usa cookies, não acessa contas, não contorna DRM, paywalls nem anúncios; a disponibilidade depende do vídeo e do YouTube. O componente é gratuito e terá seu SHA-256 verificado antes do uso.\n\nVocê confirma que tem autorização para baixar e armazenar o áudio deste tipo de conteúdo?",
            "Uso autorizado de áudio", MessageBoxButton.YesNo, MessageBoxImage.Information);
        if (answer != MessageBoxResult.Yes) return false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(consentFile)!);
            File.WriteAllText(consentFile, "{ \"authorizedUseConfirmed\": true }");
            return true;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(_requestsWindow ?? this, "Não foi possível registrar a confirmação: " + ex.Message, "Download offline", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private LibraryFolder GetOrCreateRequestsOfflineFolder()
    {
        var folder = _library.FirstOrDefault(f => string.Equals(f.Name, "Pedidos recebidos", StringComparison.OrdinalIgnoreCase));
        if (folder is not null) return folder;
        folder = new LibraryFolder { Name = "Pedidos recebidos" };
        _library.Add(folder);
        if (!SaveLibrary())
        {
            _library.Remove(folder);
            throw new IOException("Não foi possível criar a pasta Pedidos recebidos na Biblioteca Offline.");
        }
        RefreshFolders(folder.Id);
        return folder;
    }

    /// <summary>Importa um arquivo autorizado e o associa ao pedido e ao ID exato do vídeo quando disponível.</summary>
    private async void ImportOfflineForRequest(SongRequest request)
    {
        var retention = PromptForText("Validade da cópia offline", "Por quantos dias manter esta cópia local? (5, 7, 14 ou 30)", "30");
        if (retention is null) return;
        if (!int.TryParse(retention.Trim(), out var days) || days is not (5 or 7 or 14 or 30))
        {
            System.Windows.MessageBox.Show(_requestsWindow ?? this, "Escolha 5, 7, 14 ou 30 dias.", "Validade offline", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            OfflineMediaResult result = null!;
            var isYouTube = YouTubeLink.TryGetVideoId(request.Url) is not null;
            var importLocal = false;
            if (isYouTube)
            {
                if (!EnsureYoutubeDownloadConsent()) return;
                try
                {
                    StatusText.Text = "Preparando componente gratuito e baixando áudio autorizado do YouTube...";
                    result = await _youtubeAudio.DownloadAuthorizedAudioAsync(request.Url, OfflineMediaFolder);
                }
                catch (Exception downloadError)
                {
                    var fallback = System.Windows.MessageBox.Show(_requestsWindow ?? this,
                        "Não foi possível obter a faixa de áudio M4A deste vídeo.\n\nMotivo: " + downloadError.Message +
                        "\n\nDeseja associar um arquivo MP3/WAV que você já possui e tem autorização para usar?",
                        "Download indisponível", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (fallback != MessageBoxResult.Yes) return;
                    importLocal = true;
                }
            }
            else
            {
                try
                {
                    StatusText.Text = "Baixando o arquivo de áudio direto do endereço do pedido...";
                    result = await _offlineMedia.DownloadAsync(request.Url, OfflineMediaFolder);
                }
                catch (Exception downloadError)
                {
                    var fallback = System.Windows.MessageBox.Show(_requestsWindow ?? this,
                        "O endereço do pedido não entregou um arquivo MP3/WAV direto.\n\nMotivo: " + downloadError.Message +
                        "\n\nDeseja escolher um MP3/WAV autorizado no computador?",
                        "Download direto indisponível", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (fallback != MessageBoxResult.Yes) return;
                    importLocal = true;
                }
            }
            if (importLocal)
            {
                using var dialog = new System.Windows.Forms.OpenFileDialog
                {
                    Title = "Selecione um áudio autorizado para este pedido",
                    Filter = "Áudios MP3 ou WAV (*.mp3;*.wav)|*.mp3;*.wav",
                    Multiselect = false
                };
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                result = await _offlineMedia.ImportLocalAsync(dialog.FileName, OfflineMediaFolder);
            }

            var videoId = YouTubeLink.TryGetVideoId(request.Url) ?? "";
            var expires = DateTime.Now.AddDays(days);
            var title = string.IsNullOrWhiteSpace(request.Name) ? Path.GetFileNameWithoutExtension(result.FilePath) : request.Name;
            var folder = GetOrCreateRequestsOfflineFolder();
            var existing = _library.SelectMany(f => f.Videos)
                .FirstOrDefault(v => v.IsOffline && string.Equals(v.LocalPath, result.FilePath, StringComparison.OrdinalIgnoreCase));
            var inFolder = folder.Videos.FirstOrDefault(v => v.IsOffline &&
                string.Equals(v.LocalPath, result.FilePath, StringComparison.OrdinalIgnoreCase));
            if (inFolder is null)
            {
                inFolder = new LibraryVideo
                {
                    VideoId = videoId,
                    Title = string.IsNullOrWhiteSpace(existing?.Title) ? title : existing.Title,
                    TrackName = string.IsNullOrWhiteSpace(existing?.TrackName) ? title : existing.TrackName,
                    Artist = existing?.Artist ?? "",
                    Composer = existing?.Composer ?? "",
                    Url = string.IsNullOrWhiteSpace(existing?.Url) ? request.Url : existing.Url,
                    IsOffline = true, LocalPath = result.FilePath, Format = result.Format,
                    FullLyrics = existing?.FullLyrics ?? "",
                    Cues = existing?.Cues.Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text }).ToList() ?? new(),
                    SavedAt = DateTime.Now, OfflineExpiresAt = expires
                };
                folder.Videos.Add(inFolder);
            }
            else
            {
                inFolder.OfflineExpiresAt = expires;
                if (string.IsNullOrWhiteSpace(inFolder.Url)) inFolder.Url = request.Url;
            }
            request.OfflineLocalPath = result.FilePath;
            request.OfflineVideoId = videoId;
            request.OfflineExpiresAt = expires;
            request.OfflineFormat = result.Format;
            if (!SaveLibrary()) throw new IOException("A Biblioteca não confirmou a gravação no disco. O arquivo de áudio foi preservado na pasta de mídia; tente salvar novamente.");
            SongRequestStore.Save(_requests);
            RefreshFolders(folder.Id);
            StatusText.Text = "Cópia offline validada e associada ao pedido. Validade até " + expires.ToString("dd/MM/yyyy HH:mm") + ".";
            RefreshRequestsWindow();
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao preparar áudio offline para pedido", ex);
            System.Windows.MessageBox.Show(_requestsWindow ?? this, "Não foi possível preparar o áudio: " + ex.Message, "Biblioteca Offline", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }


    // V438-P33: envia a música da aba Próxima Música para a lista local de Pedidos,
    // para que ela possa usar o "⬇ Baixar offline" de Pedidos. Não prepara, não toca,
    // não projeta e não remove a próxima música.
    private async void SendNextToRequests_Click(object sender, RoutedEventArgs e)
    {
        var browserUrl = "";
        if (string.IsNullOrWhiteSpace(_nextVideoUrl) && _nextOfflineVideo is null)
        {
            var browser = ActiveBrowserView;
            if (browser?.CoreWebView2 is not null)
            {
                try
                {
                    var encodedUrl = await browser.CoreWebView2.ExecuteScriptAsync("window.location.href");
                    browserUrl = System.Text.Json.JsonSerializer.Deserialize<string>(encodedUrl) ?? "";
                }
                catch { browserUrl = browser.Source?.ToString() ?? ""; }
            }
        }
        var url = Lyravoxen.Services.NextToRequestsTransfer.ChooseSourceUrl(_nextVideoUrl, _nextOfflineVideo?.Url, browserUrl);
        var id = YouTubeLink.TryGetVideoId(url);
        var song = _nextOfflineVideo ?? (string.IsNullOrWhiteSpace(id) ? null :
            _library.SelectMany(f => f.Videos).FirstOrDefault(x => x.VideoId == id) ?? _permanentLyrics?.Find(id, url));
        var automatic = id != null && _automaticMusic.TryGetValue(id, out var entry) && !RecordingLyricsHoldStore.Shared.IsHeld(id)
            ? entry.Result.Text : null;
        var title = !string.IsNullOrWhiteSpace(song?.TrackName) ? song!.TrackName : automatic?.FoundTrack ?? "";
        var artist = !string.IsNullOrWhiteSpace(song?.Artist) ? song!.Artist : automatic?.FoundArtist ?? "";
        if (string.IsNullOrWhiteSpace(title) && id != null && _nextHint is { } hint && hint.VideoId == id) title = hint.Label;
        if (string.IsNullOrWhiteSpace(title) && id != null && ActiveBrowserView?.CoreWebView2 is { } web &&
            YouTubeLink.TryGetVideoId(web.Source) == id)
            title = web.DocumentTitle ?? "";

        var result = Lyravoxen.Services.NextToRequestsTransfer.Build(url, title, artist, _requests, DateTime.Now);
        if (result.Outcome == Lyravoxen.Services.NextToRequestsTransfer.Outcome.Added && result.Request is { } added)
        {
            _requests.Add(added);
            SongRequestStore.Save(_requests);
            UpdateRequestsButton();
            ScheduleRequestsRefreshAndPrecheck();
            AppLog.Info("Próxima Música enviada para Pedidos: " + added.Url);
        }
        StatusText.Text = result.Message;
    }
    private void RemoveRequest(SongRequest request)
    {
        _requestLyricsWorkspaces.Remove(request.Id);
        _requests.RemoveAll(r => r.Id == request.Id);
        SongRequestStore.Save(_requests);
        UpdateRequestsButton();
        RefreshRequestsWindow();
    }

    private void PrepareRequestAsNext(SongRequest request)
    {
        var requestedVideoId = YouTubeLink.TryGetVideoId(request.Url) ?? "";
        var offlineMatch = !string.IsNullOrWhiteSpace(request.OfflineLocalPath) && File.Exists(request.OfflineLocalPath) &&
            (!request.OfflineExpiresAt.HasValue || request.OfflineExpiresAt.Value > DateTime.Now)
            ? _library.SelectMany(folder => folder.Videos).FirstOrDefault(video =>
                video.IsOffline && video.LocalPath == request.OfflineLocalPath &&
                (requestedVideoId.Length == 0 || video.VideoId == requestedVideoId))
            : null;
        // A request without its own offline file must never be matched to another recording by title alone.
        if (offlineMatch is not null)
        {
            if (HasPreparedNext || _queue.Count > 0 || NextSelectionBusy)
            {
                // Do not lose the exact offline selection. The original request stays available.
                if (requestedVideoId.Length > 0)
                {
                    var queued = EnqueueNextOnline(requestedVideoId, request.Name);
                    StatusText.Text = queued.Ok ? queued.Message + " Pedido offline preservado." : queued.Message;
                }
                else StatusText.Text = "Pedido offline preservado. Aguarde a próxima faixa antes de preparar esta cópia.";
                return;
            }
            _nextVideoUrl = null;
            _nextOfflineVideo = offlineMatch;
            var savedOfflineNext = SaveNextVideoPreference();
            NextLyricsText.Text = "";
            NextLyricsText.Visibility = Visibility.Collapsed;
            NextTrackText.Text = "Próxima faixa offline preparada: " + (offlineMatch.TrackName.Length > 0 ? offlineMatch.TrackName : offlineMatch.Title) +
                                 ". Será reproduzida localmente, sem internet, quando você tocar em Tocar próxima.";
            PlayNextButton.IsEnabled = true;
            StatusText.Text = "Pedido associado a uma cópia offline válida. A música atual continua tocando.";
            if (savedOfflineNext) RemoveRequest(request);
            else StatusText.Text = "Próxima offline preparada nesta sessão; pedido preservado porque não foi possível salvar.";
            return;
        }

        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        if (videoId is null)
        {
            System.Windows.MessageBox.Show(_requestsWindow ?? this,
                "Este link não é de um vídeo do YouTube. Use \"Abrir\" para ver a página e escolher o vídeo.",
                "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (HasPreparedNext || _queue.Count > 0 || NextSelectionBusy)
        {
            var queued = EnqueueNextOnline(videoId, request.Name);
            StatusText.Text = queued.Message;
            if (queued.Ok) RemoveRequest(request);
            return;
        }

        var (prepared, message) = EnqueueNextOnline(videoId, request.Name);
        if (!prepared)
        {
            StatusText.Text = message;
            return;
        }

        // O pedido pode apontar para outra gravação da mesma música. Entrega a ficha salva
        // inequívoca diretamente ao carregamento da próxima faixa, sem depender de consulta tardia.
        var requestSavedPreview = LyricsPreviewService.LibraryMatch(videoId, _library);
        if (requestSavedPreview is null &&
            !string.IsNullOrWhiteSpace(request.Name) &&
            !string.IsNullOrWhiteSpace(request.Artist))
        {
            var savedVideos = _library.SelectMany(folder => folder.Videos)
                .Where(video => !video.IsOffline && video.Cues.Count > 0)
                .ToList();
            var libraryEquivalent = LyricsPreviewService.FindEquivalentSavedVideo(
                request.Name, request.Artist, savedVideos);
            var archiveEquivalent = _permanentLyrics?.FindEquivalentSavedVideo(request.Name, request.Artist);
            var equivalentCandidates = new[] { libraryEquivalent, archiveEquivalent }
                .Where(item => item is { Cues.Count: > 0 })
                .Cast<LibraryVideo>()
                .GroupBy(item => item.VideoId, StringComparer.Ordinal)
                .Select(group => group.First())
                .ToList();
            // Biblioteca e arquivo permanente contam juntos: duas fichas distintas são ambíguas.
            var equivalentSaved = equivalentCandidates.Count == 1 ? equivalentCandidates[0] : null;
            if (equivalentCandidates.Count > 1)
                AppLog.Info("Pedido não recebeu sincronização automática: mais de uma ficha salva corresponde a '" +
                    request.Name + "' — '" + request.Artist + "'.");
            if (equivalentSaved is { Cues.Count: > 0 })
                requestSavedPreview = LyricsPreviewService.FromSavedVideo(equivalentSaved, request.Name);
        }

        var requestNeedsReview = requestSavedPreview is not null &&
            LyricsPreviewService.RequiresSyncReviewForVideo(requestSavedPreview, videoId);
        if (requestSavedPreview is { CueCount: > 0, Availability: LyricsAvailability.Library })
        {
            _nextLyricsToken++;
            _nextLyrics = requestSavedPreview;
            _nextLyricsVideoId = videoId;
            _nextLyricsLookupVideoId = videoId;
            _nextLyricsLookupTask = null;
            NextLyricsText.Visibility = Visibility.Visible;
            NextLyricsText.Text = requestSavedPreview.Headline +
                (requestNeedsReview
                    ? "\n\n" + LyricsPreviewService.BuildSyncReviewMessage(requestSavedPreview, videoId)
                    : "\n\n✅ Sincronização salva de identidade exata pronta. Será projetada automaticamente ao tocar.");
            message = requestNeedsReview
                ? "Próxima preparada com candidata de outra gravação; exige NeedsReview."
                : "Próxima preparada: sincronização salva encontrada por identidade exata.";
        }

        StatusText.Text = "Próxima música preparada a partir do pedido" +
                          (string.IsNullOrWhiteSpace(request.Group) ? "." : " de " + request.Group + ".") +
                          (requestNeedsReview
                              ? "\n" + LyricsPreviewService.BuildSyncReviewMessage(requestSavedPreview!, videoId)
                              : message.Contains("sincronizada salva reconhecida", StringComparison.OrdinalIgnoreCase)
                                  ? " A letra sincronizada já está pronta para tocar."
                                  : "");
        RemoveRequest(request);
    }

    private void OpenRequest(SongRequest request)
    {
        try
        {
            var tab = WorkspaceTabs.Items.OfType<System.Windows.Controls.TabItem>()
                .FirstOrDefault(t => t.Header is string header && header.Contains("Próxima", StringComparison.Ordinal));
            var view = ActiveBrowserView;
            if (tab is not null && view?.CoreWebView2 is not null)
            {
                WorkspaceTabs.SelectedItem = tab;
                view.CoreWebView2.Navigate(request.Url);
                return;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(request.Url) { UseShellExecute = true });
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível abrir o link: " + ex.Message; }
    }

    private void ImportRequestDialog()
    {
        var box = new System.Windows.Controls.TextBox
        {
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
            Height = 240,
            Margin = new Thickness(0, 6, 0, 8)
        };
        try
        {
            if (System.Windows.Clipboard.ContainsText())
            {
                var clip = System.Windows.Clipboard.GetText();
                if (SongRequestStore.LooksLikeRequest(clip)) box.Text = clip;
            }
        }
        catch { /* sem acesso à área de transferência: o campo fica vazio */ }

        var import = new System.Windows.Controls.Button { Content = "Importar", Padding = new Thickness(18, 6, 18, 6), HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(RequestText("Cole aqui a mensagem do WhatsApp — de uma pessoa, várias mensagens ou o trecho do grupo (do formulário ou texto com links):", 13));
        panel.Children.Add(box);
        panel.Children.Add(import);
        var dialog = new Window
        {
            Title = "Importar pedido",
            Owner = _requestsWindow ?? this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 540,
            SizeToContent = SizeToContent.Height,
            Background = Hex("#F5F7FA"),
            Content = panel
        };
        import.Click += (_, _) =>
        {
            var (added, message) = ImportMessageText(box.Text);
            if (added > 0)
            {
                StatusText.Text = "📥 Pedido importado: " + added + (added == 1 ? " música." : " músicas.");
                dialog.Close();
            }
            else System.Windows.MessageBox.Show(dialog, message, "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
        };
        dialog.Show();
        box.Focus();
    }

    private void ImportChatFile()
    {
        var open = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Conversa exportada do WhatsApp (sem mídia)",
            Filter = "Conversa do WhatsApp (*.txt)|*.txt|Todos os arquivos (*.*)|*.*"
        };
        if (open.ShowDialog(_requestsWindow ?? this) != true) return;
        try
        {
            var text = System.IO.File.ReadAllText(open.FileName, System.Text.Encoding.UTF8);
            var (added, message) = ImportMessageText(text);
            StatusText.Text = added > 0 ? "📥 Conversa importada: " + added + (added == 1 ? " música." : " músicas.") : message;
            System.Windows.MessageBox.Show(_requestsWindow ?? this,
                added > 0
                    ? added + (added == 1 ? " música entrou" : " músicas entraram") + " na lista de espera (lidas as últimas 40 mensagens com pedidos; links já recebidos nos últimos 2 dias são ignorados)."
                    : message,
                "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { StatusText.Text = "Não foi possível ler a conversa: " + ex.Message; }
    }

    private void WhatsAppSettingsDialog()
    {
        System.Windows.Controls.TextBox Field(string value) => new() { Text = value, Margin = new Thickness(0, 4, 0, 10), FontSize = 14 };
        var number = Field(_whatsApp.Number);
        var groupName = Field(_whatsApp.GroupName);
        var groupLink = Field(_whatsApp.GroupLink);
        var watch = new System.Windows.Controls.CheckBox
        {
            Content = "Importar sozinho os pedidos copiados do WhatsApp Web/Desktop",
            IsChecked = _whatsApp.WatchClipboard,
            Margin = new Thickness(0, 0, 0, 10)
        };
        var status = RequestText("", 12, false, "#B3261E");

        var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(RequestText("WhatsApp: número e/ou grupo", 18, true));
        panel.Children.Add(RequestText("Seu número, com país e DDD (ex.: 5582999999999). Deixe em branco se só for usar o grupo:", 12));
        panel.Children.Add(number);
        panel.Children.Add(RequestText("Nome do grupo (aparece no formulário):", 12));
        panel.Children.Add(groupName);
        panel.Children.Add(RequestText("Link de convite do grupo (no WhatsApp: Dados do grupo → Convidar via link). Opcional, só serve para abrir o grupo:", 12));
        panel.Children.Add(groupLink);
        panel.Children.Add(watch);
        panel.Children.Add(status);

        var dialog = new Window
        {
            Title = "WhatsApp — número e grupo",
            Owner = _requestsWindow ?? this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 560,
            SizeToContent = SizeToContent.Height,
            Background = Hex("#F5F7FA"),
            Content = panel
        };

        bool Apply()
        {
            var link = WhatsAppSettings.NormalizeGroupLink(groupLink.Text);
            if (!string.IsNullOrWhiteSpace(groupLink.Text) && link.Length == 0)
            {
                status.Text = "Esse link não é de convite de grupo. Deve ser parecido com https://chat.whatsapp.com/AbCdEfGhIjK";
                return false;
            }
            _whatsApp.Number = WhatsAppSettings.DigitsOnly(number.Text);
            _whatsApp.GroupName = WhatsAppSettings.SafeName(groupName.Text);
            _whatsApp.GroupLink = link;
            _whatsApp.WatchClipboard = watch.IsChecked == true;
            _whatsApp.Save();
            RefreshRequestsWindow();
            return true;
        }

        var buttons = new System.Windows.Controls.WrapPanel();
        buttons.Children.Add(RequestButton("Salvar", () =>
        {
            if (Apply()) { StatusText.Text = "Configuração do WhatsApp salva."; dialog.Close(); }
        }));
        buttons.Children.Add(RequestButton("📄 Gerar formulário (.html)", () =>
        {
            if (!Apply()) return;
            var save = new Microsoft.Win32.SaveFileDialog { FileName = "Pedido-de-musicas.html", Filter = "Página HTML (*.html)|*.html" };
            if (save.ShowDialog(dialog) != true) return;
            try
            {
                System.IO.File.WriteAllText(save.FileName, OfflineRequestForm.Build(_whatsApp, _whatsApp.SendUrl), new System.Text.UTF8Encoding(false));
                StatusText.Text = "Formulário salvo em " + save.FileName + ". Envie esse arquivo pelo WhatsApp.";
                status.Foreground = Hex("#1A6B3A");
                status.Text = "Salvo. No celular, se o arquivo abrir num visualizador, use ⋮ → Abrir com → Chrome. O formulário simples funciona mesmo sem isso.";
            }
            catch (Exception ex) { status.Text = "Não foi possível salvar o formulário: " + ex.Message; }
        }));
        buttons.Children.Add(RequestButton("💬 Copiar texto de convite para o grupo", () =>
        {
            try
            {
                System.Windows.Clipboard.SetText(OfflineRequestForm.GroupInvitationText());
                status.Foreground = Hex("#1A6B3A");
                status.Text = "Copiado. Cole no grupo: as pessoas respondem ali e você copia as respostas para o Lyravoxen importar.";
            }
            catch (Exception ex) { status.Text = "Não foi possível copiar: " + ex.Message; }
        }));
        panel.Children.Add(buttons);
        dialog.Show();
    }

    /// <summary>Usado pelo celular: prepara o pedido mais antigo com link do YouTube como próxima música, sem janelas no PC.</summary>
    private string PrepareOldestRequestForRemote(bool replace)
    {
        var request = _requests.OrderBy(r => r.ReceivedAt).FirstOrDefault(r => YouTubeLink.TryGetVideoId(r.Url) is not null);
        if (request is null) return _requests.Count == 0 ? "Nenhum pedido na lista." : "Os pedidos da lista não têm link de vídeo do YouTube.";
        return RequestPickForRemote(request.Id + "|" + (replace ? "1" : "0"));
    }

    private void CloudSettingsDialog()
    {
        System.Windows.Controls.TextBox Field(string value) => new() { Text = value, Margin = new Thickness(0, 4, 0, 10), FontSize = 14 };
        var url = Field(_whatsApp.CloudUrl);
        var token = Field(_whatsApp.CloudToken.Length > 0 ? _whatsApp.CloudToken : WhatsAppSettings.NewToken());
        var auto = new System.Windows.Controls.CheckBox { Content = "Buscar pedidos da internet sozinho (a cada 20 s)", IsChecked = _whatsApp.CloudAuto, Margin = new Thickness(0, 0, 0, 10) };
        var status = RequestText("", 12, false, "#B3261E");

        var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(RequestText("☁ Pedidos pela internet", 18, true));
        panel.Children.Add(RequestText(
            "Um serviço gratuito (Cloudflare) guarda os pedidos enviados de qualquer rede até o Lyravoxen buscá-los. " +
            "Faça uma vez: 1) clique em \"Gerar código do serviço\" e siga o LEIA-ME que ele cria junto; 2) cole abaixo o endereço que o Cloudflare der; 3) Testar conexão.", 12));
        panel.Children.Add(RequestText("Endereço do serviço (ex.: https://lyravoxen-pedidos.seunome.workers.dev):", 12));
        panel.Children.Add(url);
        panel.Children.Add(RequestText("Senha (só o Lyravoxen e o serviço conhecem; não envie a ninguém):", 12));
        panel.Children.Add(token);
        panel.Children.Add(auto);
        panel.Children.Add(status);

        var dialog = new Window
        {
            Title = "Pedidos pela internet",
            Owner = _requestsWindow ?? this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 600,
            SizeToContent = SizeToContent.Height,
            Background = Hex("#F5F7FA"),
            Content = panel
        };

        bool Apply()
        {
            var normalized = WhatsAppSettings.NormalizeCloudUrl(url.Text);
            if (!string.IsNullOrWhiteSpace(url.Text) && normalized.Length == 0)
            {
                status.Foreground = Hex("#B3261E");
                status.Text = "Endereço inválido. Deve começar com https:// e ser o endereço do serviço (termina em .workers.dev).";
                return false;
            }
            var newToken = WhatsAppSettings.SafeToken(token.Text);
            if (newToken.Length < 12)
            {
                status.Foreground = Hex("#B3261E");
                status.Text = "A senha precisa ter pelo menos 12 letras/números (use \"Nova senha\").";
                return false;
            }
            if (normalized != _whatsApp.CloudUrl || newToken != _whatsApp.CloudToken) _cloudVersion = "";
            _whatsApp.CloudUrl = normalized;
            _whatsApp.CloudToken = newToken;
            _whatsApp.CloudAuto = auto.IsChecked == true;
            _whatsApp.Save();
            RefreshRequestsWindow();
            return true;
        }

        var buttons = new System.Windows.Controls.WrapPanel();
        buttons.Children.Add(RequestButton("Salvar", () =>
        {
            if (!Apply()) return;
            StatusText.Text = "Pedidos pela internet: configuração salva.";
            dialog.Close();
        }));
        buttons.Children.Add(RequestButton("🧪 Testar conexão", async () =>
        {
            if (!Apply()) return;
            if (!CloudConfigured) { status.Foreground = Hex("#B3261E"); status.Text = "Cole o endereço do serviço primeiro."; return; }
            status.Foreground = Hex("#4A5A6B");
            status.Text = "Testando…";
            var (ok, message) = await CloudRequestClient.PingAsync(_whatsApp.CloudUrl, _whatsApp.CloudToken);
            status.Foreground = Hex(ok ? "#1A6B3A" : "#B3261E");
            status.Text = ok ? "✅ Conectado. Os pedidos enviados de qualquer rede chegarão aqui." : message;
            if (ok) _ = CloudTickAsync(force: true);
        }));
        buttons.Children.Add(RequestButton("📄 Gerar código do serviço (worker.js)", () =>
        {
            if (!Apply()) return;
            var save = new Microsoft.Win32.SaveFileDialog { FileName = "worker.js", Filter = "Código do serviço (*.js)|*.js" };
            if (save.ShowDialog(dialog) != true) return;
            try
            {
                var folder = System.IO.Path.GetDirectoryName(save.FileName)!;
                System.IO.File.WriteAllText(save.FileName, CloudWorker.Build(_whatsApp), new System.Text.UTF8Encoding(false));
                System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "LEIA-ME-nuvem.txt"),
                    CloudWorker.Readme(System.IO.Path.GetFileName(save.FileName)), new System.Text.UTF8Encoding(true));
                status.Foreground = Hex("#1A6B3A");
                status.Text = "Salvei " + System.IO.Path.GetFileName(save.FileName) + " e LEIA-ME-nuvem.txt em " + folder + ". Siga o LEIA-ME.";
            }
            catch (Exception ex) { status.Foreground = Hex("#B3261E"); status.Text = "Não foi possível salvar: " + ex.Message; }
        }));
        buttons.Children.Add(RequestButton("🔑 Nova senha", () => { token.Text = WhatsAppSettings.NewToken(); status.Foreground = Hex("#4A5A6B"); status.Text = "Nova senha gerada. Salve e coloque a mesma no Cloudflare (ADMIN_TOKEN)."; }));
        buttons.Children.Add(RequestButton("Copiar senha", () =>
        {
            try { System.Windows.Clipboard.SetText(token.Text); status.Foreground = Hex("#1A6B3A"); status.Text = "Senha copiada."; }
            catch (Exception ex) { status.Foreground = Hex("#B3261E"); status.Text = "Não foi possível copiar: " + ex.Message; }
        }));
        panel.Children.Add(buttons);
        dialog.Show();
    }
}
