using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Lyravoxen.Services;
using WpfButton = System.Windows.Controls.Button;
using WpfPoint = System.Windows.Point;

namespace Lyravoxen;

// A bare WPF ContentControl does not expose its own UI Automation peer.
// Keep its inherited template and layout; expose the actual queue host as a group.
public sealed class LiveQueueHostControl : System.Windows.Controls.ContentControl
{
    protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer()
        => new LiveQueueHostPeer(this);
    private sealed class LiveQueueHostPeer : System.Windows.Automation.Peers.FrameworkElementAutomationPeer
    {
        internal LiveQueueHostPeer(LiveQueueHostControl owner) : base(owner) { }
        protected override string GetClassNameCore() => nameof(LiveQueueHostControl);
        protected override System.Windows.Automation.Peers.AutomationControlType GetAutomationControlTypeCore()
            => System.Windows.Automation.Peers.AutomationControlType.Group;
        protected override bool IsControlElementCore() => true;
        protected override bool IsContentElementCore() => true;
    }
}

public partial class MainWindow
{
    private const string NextQueueDragFormat = "Lyravoxen.NextQueue.VideoId";
    private Popup? _nextQueuePopup;
    private bool _nextQueueRefreshScheduled;
    private bool _nextQueueDragging;
    private string? OnlineQueueHeadId => _nextOfflineVideo is null ? YouTubeLink.TryGetVideoId(_nextVideoUrl) : null;

    private void ToggleNextQueuePopup()
    {
        if (_nextQueuePopup is { IsOpen: true } open)
        {
            open.IsOpen = false;
            return;
        }
        var popup = new Popup
        {
            PlacementTarget = NextQueueButton,
            Placement = PlacementMode.Bottom,
            AllowsTransparency = true,
            StaysOpen = false,
            PopupAnimation = PopupAnimation.Fade
        };
        _nextQueuePopup = popup;
        popup.Closed += (_, _) =>
        {
            if (ReferenceEquals(_nextQueuePopup, popup)) _nextQueuePopup = null;
        };
        popup.Child = BuildNextQueuePanel();
        popup.IsOpen = true;
    }

    private void ScheduleOpenNextQueueRefresh()
    {
        if (_nextQueueRefreshScheduled || _nextQueueDragging) return;
        _nextQueueRefreshScheduled = true;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            _nextQueueRefreshScheduled = false;
            RefreshEmbeddedQueue();
            if (_nextQueuePopup is { IsOpen: true } popup && !_nextQueueDragging)
                popup.Child = BuildNextQueuePanel();
        }));
    }

    private FrameworkElement BuildNextQueuePanel(bool embedded = false)
    {
        var surface = new Border
        {
            Width = embedded ? double.NaN : 390, Padding = new Thickness(embedded ? 4 : 12), CornerRadius = new CornerRadius(14),
            BorderThickness = new Thickness(1)
        };
        surface.SetResourceReference(Border.BackgroundProperty, "Panel");
        surface.SetResourceReference(Border.BorderBrushProperty, "Brush_267DA8");
        var stack = new StackPanel();
        surface.Child = stack;
        surface.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && _nextQueuePopup is { } p) { p.IsOpen = false; e.Handled = true; }
        };
        var header = new DockPanel { Margin = new Thickness(2, 1, 2, 8) };
        var count = QueueText((_queue.Count + (HasPreparedNext ? 1 : 0)) + "/" + (NextQueueCapacity + 1), 11, true);
        DockPanel.SetDock(count, Dock.Right);
        header.Children.Add(count);
        header.Children.Add(QueueText("Próximas músicas", 15, false, true));
        stack.Children.Add(header);
        var rows = new StackPanel();
        var scroll = new ScrollViewer { MaxHeight = embedded ? 180 : 390, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Content = rows };
        stack.Children.Add(scroll);
        var head = OnlineQueueHeadId;
        if (HasPreparedNext)
        {
            var title = CurrentQueueHeadLabel();
            rows.Children.Add(BuildNextQueueRow(head, title, 0, true));
        }
        foreach (var (entry, i) in _queue.Select((entry, i) => (entry, i)).ToArray())
            rows.Children.Add(BuildNextQueueRow(entry.VideoId, QueueLabel(entry), i + (HasPreparedNext ? 1 : 0), false));
        if (!HasPreparedNext && _queue.Count == 0)
            rows.Children.Add(QueueText("Nenhuma música preparada. Adicione um link ou pedido.", 12, true));
        stack.Children.Add(new Separator { Margin = new Thickness(0, 8, 0, 5) });
        stack.Children.Add(QueueAction("＋ Adicionar link à fila", "Adicionar link à fila", () =>
        {
            var id = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
            StatusText.Text = id is null ? "Cole um link válido do YouTube no campo Música." : EnqueueNextOnline(id, "").Message;
            ScheduleOpenNextQueueRefresh();
        }, true, false));
        stack.Children.Add(QueueAction("↶ Recuperar última música retirada", "Recuperar última música retirada", () =>
        {
            StatusText.Text = RecoverNextForRemote();
            ScheduleOpenNextQueueRefresh();
        }, _queueRecovery.Any(x => !IsQueuedVideo(x.VideoId)), false));
        return surface;
    }

    private static TextBlock QueueText(string text, double size, bool muted, bool bold = false)
    {
        var block = new TextBlock { Text = text, FontSize = size, VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal };
        block.SetResourceReference(TextBlock.ForegroundProperty, muted ? "TextMuted" : "Brush_F2F6F8");
        return block;
    }

    private WpfButton QueueAction(string glyph, string label, Action action, bool enabled, bool compact = true)
    {
        var button = new WpfButton
        {
            Content = glyph, ToolTip = label, IsEnabled = enabled, FontSize = compact ? 13 : 12,
            Padding = new Thickness(4, 2, 4, 2), Margin = new Thickness(1), MinHeight = 29,
            HorizontalAlignment = compact ? System.Windows.HorizontalAlignment.Center : System.Windows.HorizontalAlignment.Stretch
        };
        if (compact) button.Width = 29;
        if (TryFindResource(typeof(WpfButton)) is Style style) button.Style = style;
        AutomationProperties.SetName(button, label);
        button.Click += (_, _) => action();
        return button;
    }

    private FrameworkElement BuildNextQueueRow(string? id, string title, int index, bool first)
    {
        var border = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(4),
            Margin = new Thickness(0, 2, 0, 2), BorderThickness = new Thickness(0, 0, 0, 1) };
        border.SetResourceReference(Border.BorderBrushProperty, "Brush_245B88");
        if (first) border.SetResourceReference(Border.BackgroundProperty, "Brush_123A66");
        var grid = new Grid();
        border.Child = grid;
        foreach (var width in new[] { 22d, 25d }) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(width) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var grip = QueueText("⠿", 17, true);
        grip.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
        grip.ToolTip = "Arrastar para reorganizar";
        grid.Children.Add(grip);
        if (id is not null && (!first || !NextSelectionBusy)) WireNextQueueDrag(grip, border, id);
        else grip.Opacity = 0.35;
        var number = QueueText((index + 1).ToString("00"), 12, true, true);
        Grid.SetColumn(number, 1); grid.Children.Add(number);
        var info = new StackPanel { Margin = new Thickness(1, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center };
        var name = QueueText(title, 12, false, true); name.ToolTip = title;
        info.Children.Add(name);
        var duration = QueueDurationLabel(id);
        info.Children.Add(QueueText((first ? "Próxima a tocar" : "Na fila") + " · " + duration, 10, true));
        Grid.SetColumn(info, 2); grid.Children.Add(info);
        var actions = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        var total = _queue.Count + (HasPreparedNext ? 1 : 0);
        actions.Children.Add(QueueAction("▶", "Tocar " + title, () => PlayQueuedNow(id, first), !NextSelectionBusy && (first || _nextOfflineVideo is null)));
        actions.Children.Add(QueueAction("↑", "Subir " + title, () => MoveNextQueueByDirection(id, -1), id is not null && index > 0 && !(index == 1 && (_nextOfflineVideo is not null || NextSelectionBusy))));
        actions.Children.Add(QueueAction("↓", "Descer " + title, () => MoveNextQueueByDirection(id, 1), id is not null && index < total - 1 && !(first && NextSelectionBusy)));
        actions.Children.Add(QueueAction("×", "Retirar " + title, () =>
        {
            if (id is not null && !first) StatusText.Text = QueueRemoveForRemote(id);
            ScheduleOpenNextQueueRefresh();
        }, !first && id is not null));
        Grid.SetColumn(actions, 3); grid.Children.Add(actions);
        return border;
    }

    private void WireNextQueueDrag(TextBlock grip, Border target, string id)
    {
        WpfPoint origin = default;
        grip.Cursor = System.Windows.Input.Cursors.SizeAll;
        grip.PreviewMouseLeftButtonDown += (_, e) => origin = e.GetPosition(grip);
        grip.PreviewMouseMove += (_, e) =>
        {
            if (e.LeftButton != MouseButtonState.Pressed || _nextQueueDragging) return;
            var now = e.GetPosition(grip);
            if (Math.Abs(now.X - origin.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(now.Y - origin.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            var popup = _nextQueuePopup;
            if (popup is not { IsOpen: true } && !LiveQueueHost.IsVisible) return;
            _nextQueueDragging = true;
            if (popup is not null) popup.StaysOpen = true;
            try
            {
                var data = new System.Windows.DataObject(NextQueueDragFormat, id);
                System.Windows.DragDrop.DoDragDrop(grip, data, System.Windows.DragDropEffects.Move);
            }
            finally
            {
                _nextQueueDragging = false;
                if (popup is not null && ReferenceEquals(_nextQueuePopup, popup) && popup.IsOpen) popup.StaysOpen = false;
                ScheduleOpenNextQueueRefresh();
            }
        };
        target.AllowDrop = true;
        target.DragOver += (_, e) =>
        {
            e.Effects = e.Data.GetDataPresent(NextQueueDragFormat) ? System.Windows.DragDropEffects.Move : System.Windows.DragDropEffects.None;
            e.Handled = true;
        };
        target.Drop += (_, e) =>
        {
            if (e.Data.GetData(NextQueueDragFormat) is string source)
                StatusText.Text = MoveNextQueueItem(source, id);
            e.Handled = true;
        };
    }

    private void MoveNextQueueByDirection(string? id, int direction)
    {
        if (id is null) return;
        var ordered = new List<string>();
        if (HasPreparedNext) ordered.Add(OnlineQueueHeadId ?? "");
        ordered.AddRange(_queue.Select(x => x.VideoId));
        var index = ordered.IndexOf(id);
        var to = index + direction;
        if (index >= 0 && to >= 0 && to < ordered.Count && ordered[to].Length > 0)
            StatusText.Text = MoveNextQueueItem(id, ordered[to]);
        ScheduleOpenNextQueueRefresh();
    }

    private string MoveNextQueueItem(string source, string target)
    {
        if (source == target) return "Ordem mantida.";
        var head = OnlineQueueHeadId;
        var from = _queue.FindIndex(x => x.VideoId == source);
        var to = _queue.FindIndex(x => x.VideoId == target);
        if (head == source || head == target)
        {
            if (NextSelectionBusy || _nextOfflineVideo is not null) return "A primeira música está protegida.";
            if (head == target && from >= 0)
            {
                var item = _queue[from];
                return PrepareNextForRemote(item.VideoId, item.Label, replace: true).Message;
            }
            if (head == source && to >= 0)
            {
                var item = _queue[0];
                return PrepareNextForRemote(item.VideoId, item.Label, replace: true, previousPosition: to).Message;
            }
            return "A fila mudou; tente novamente.";
        }
        if (from < 0 || to < 0) return "A fila mudou; tente novamente.";
        var moving = _queue[from];
        _queue.RemoveAt(from);
        _queue.Insert(to, moving);
        if (SaveNextVideoPreference()) return "Ordem atualizada.";
        _queue.RemoveAt(to);
        _queue.Insert(from, moving);
        ScheduleOpenNextQueueRefresh();
        return "Não foi possível salvar a ordem; a fila foi preservada.";
    }

    private void PlayQueuedNow(string? id, bool first)
    {
        if (NextSelectionBusy) return;
        if (!first)
        {
            if (_nextOfflineVideo is not null || id is null) return;
            var index = _queue.FindIndex(x => x.VideoId == id);
            if (index < 0) return;
            var entry = _queue[index];
            var prepared = PrepareNextForRemote(entry.VideoId, entry.Label, replace: true);
            if (!prepared.Ok) { StatusText.Text = prepared.Message; return; }
        }
        else if (!HasPreparedNext || (id is not null && id != OnlineQueueHeadId)) return;
        if (_nextQueuePopup is { } popup) popup.IsOpen = false;
        PlayNextPrepared_Click(this, new RoutedEventArgs());
    }
    private string CurrentQueueHeadLabel()
    {
        var head = OnlineQueueHeadId;
        return _nextOfflineVideo is { } offline ? LibraryLabel(offline) :
            head is not null ? QueueLabel((head, _nextHint is { } hint && hint.VideoId == head ? hint.Label : "")) : "Próxima música";
    }
    private static string FormatQueueDuration(double? seconds)
    {
        if (seconds is not double value || !double.IsFinite(value) || value <= 0 || value >= 86400) return "—:—";
        var duration = TimeSpan.FromSeconds(Math.Floor(value));
        return duration.TotalHours >= 1 ? duration.ToString(@"h\:mm\:ss") : duration.ToString(@"mm\:ss");
    }
    private string QueueDurationLabel(string? id) =>
        FormatQueueDuration(id is not null && _liveObservedDurations.TryGetValue(id, out var seconds) ? seconds : null);
    // Only a session- and identity-checked YouTube time event may populate this cache.
    private static bool RememberObservedQueueDuration(Dictionary<string,double> observations, string? currentId,
        string? reportedId, double seconds, bool localPlaying, bool resumeProbe)
    {
        if (localPlaying || resumeProbe || string.IsNullOrWhiteSpace(currentId) ||
            !string.Equals(currentId, reportedId, StringComparison.Ordinal) ||
            !double.IsFinite(seconds) || seconds <= 0 || seconds >= 86400) return false;
        observations[currentId] = seconds;
        return true;
    }
    private readonly Dictionary<string,double> _liveObservedDurations = new(StringComparer.Ordinal);
    private string _embeddedQueueSignature = "";
    private bool _embeddedHistoryMode;
    private void RefreshEmbeddedQueue()
    {
        if (LiveQueueHost is null || !LiveQueueHost.IsVisible || _nextQueueDragging) return;
        var signature = string.Join("|", _queue.Select(x => x.VideoId + ":" + QueueLabel(x))) +
            "|" + OnlineQueueHeadId + "|" + (HasPreparedNext ? CurrentQueueHeadLabel() : "") +
            "|" + HasPreparedNext + "|" + NextSelectionBusy + "|" + _queueRecovery.Count + ":" + _queueRecovery.Any(x => !IsQueuedVideo(x.VideoId)) + "|" +
            string.Join("|", _history.Take(20).Select(x => x.VideoId + ":" + x.Title + ":" + x.LastUsed.Ticks)) +
            "|" + string.Join("|", _liveObservedDurations.OrderBy(x => x.Key).Select(x => x.Key + ":" + x.Value)) +
            "|" + _embeddedHistoryMode;
        if (signature == _embeddedQueueSignature && LiveQueueHost.Content is not null) return;
        _embeddedQueueSignature = signature;
        var dock = new DockPanel();
        var header = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
        header.Children.Add(QueueAction("Fila", "Mostrar próximas músicas", () => { _embeddedHistoryMode = false; RefreshEmbeddedQueue(); }, !_embeddedHistoryMode ? false : true, false));
        header.Children.Add(QueueAction("Histórico", "Mostrar histórico", () => { _embeddedHistoryMode = true; RefreshEmbeddedQueue(); }, !_embeddedHistoryMode, false));
        DockPanel.SetDock(header,Dock.Top);dock.Children.Add(header);
        if (!_embeddedHistoryMode)
            dock.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = BuildNextQueuePanel(true) });
        else
        {
            var rows = new StackPanel();
            int i=0;
            foreach(var entry in _history.Take(20))
            {
                var row = new DockPanel { Margin = new Thickness(2) };
                var id = entry.VideoId;
                var duration = QueueDurationLabel(id);
                var recover = QueueAction("＋", "Preparar novamente " + entry.Title, () => { StatusText.Text = EnqueueNextOnline(id,entry.Title).Message; RefreshEmbeddedQueue(); },true);
                DockPanel.SetDock(recover,Dock.Right);row.Children.Add(recover);
                var label = QueueText((++i) + ". " + entry.Title + " · " + duration,12,false);label.ToolTip=entry.Title;row.Children.Add(label);rows.Children.Add(row);
            }
            if(i==0)rows.Children.Add(QueueText("Nenhuma música no histórico.",12,true));
            dock.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = rows });
        }
        LiveQueueHost.Content = dock;
    }

}

