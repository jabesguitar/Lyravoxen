using System.IO;
using System.Net.NetworkInformation;
using System.Windows.Threading;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly CancellationTokenSource _engineUpdateLifetime = new();
    private readonly SemaphoreSlim _engineUpdateScanGate = new(1, 1);
    private readonly DispatcherTimer _engineUpdateTimer = new() { Interval = TimeSpan.FromSeconds(30) };
    private static string EngineUpdateReviewPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Lyravoxen", "engine-update-review.json");
    private AiEngineUpdateReviewState _engineUpdateReview = new();
    private IReadOnlyList<AiEngineUpdate> _engineUpdateSnapshot = Array.Empty<AiEngineUpdate>();
    private DateTimeOffset _engineUpdateRetryAfter;
    private bool _engineUpdateAutoRunning;
    private CancellationTokenSource? _engineUpdateAutoCancellation;
    private bool _engineUpdateDownloadBusy;
    private event Action? EngineUpdatesChanged;

    private void InitializeEngineUpdateMonitor()
    {
        _engineUpdateReview = AiEngineUpdateReviewState.Load(EngineUpdateReviewPath);
        PublishEngineUpdateNotice();
        _engineUpdateTimer.Tick += async (_, _) => await TryAutomaticEngineScanAsync();
        Loaded += (_, _) => _engineUpdateTimer.Start();
        Closing += (_, _) => { _engineUpdateTimer.Stop(); _engineUpdateLifetime.Cancel(); };
    }

    private async Task TryAutomaticEngineScanAsync()
    {
        var now = DateTimeOffset.UtcNow;
        if (_aiPreparationMode == AiPreparationMode.Offline || _isLoadingVideo ||
            _lastPlayerState == 1 || _isLocalAudioPlaying)
        {
            _engineUpdateAutoCancellation?.Cancel();
            return;
        }
        if (_engineUpdateAutoRunning || _engineUpdateLifetime.IsCancellationRequested ||
            now < _engineUpdateRetryAfter ||
            (_engineUpdateReview.LastCompleteUtc <= now &&
             now - _engineUpdateReview.LastCompleteUtc < TimeSpan.FromHours(24))) return;
        try
        {
            if (!NetworkInterface.GetIsNetworkAvailable()) return;
            _engineUpdateAutoRunning = true;
            _engineUpdateRetryAfter = now.AddHours(1);
            using var scanCancellation = CancellationTokenSource.CreateLinkedTokenSource(_engineUpdateLifetime.Token);
            _engineUpdateAutoCancellation = scanCancellation;
            await ScanEngineUpdatesAsync(metadataOnly: true, scanToken: scanCancellation.Token);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { AppLog.Error("Consulta automática de tecnologias indisponível.", ex); }
        finally { _engineUpdateAutoCancellation = null; _engineUpdateAutoRunning = false; }
    }

    private async Task ScanEngineUpdatesAsync(bool metadataOnly, IProgress<string>? progress = null,
        CancellationToken scanToken = default)
    {
        var token = scanToken.CanBeCanceled ? scanToken : _engineUpdateLifetime.Token;
        await _engineUpdateScanGate.WaitAsync(token);
        try
        {
            if (metadataOnly && (_aiPreparationMode == AiPreparationMode.Offline ||
                _isLoadingVideo || _lastPlayerState == 1 || _isLocalAudioPlaying)) return;
            var updates = await _aiEngineCatalog.CheckAsync(progress, token, metadataOnly);
            token.ThrowIfCancellationRequested();
            foreach (var item in updates)
                if (IsAvailableEngineVersion(item))
                    _engineUpdateReview.Observe(item.Id, EngineUpdateIdentity(item),
                        AiEngineUpdateReviewState.IsAtLeastCurrent(item.InstalledVersion, item.Version));
            if (updates.Count > 0 && updates.All(IsAvailableEngineVersion))
                _engineUpdateReview.LastCompleteUtc = DateTimeOffset.UtcNow;
            try { _engineUpdateReview.Save(EngineUpdateReviewPath); }
            catch
            {
                _engineUpdateReview = AiEngineUpdateReviewState.Load(EngineUpdateReviewPath);
                throw;
            }
            // Do not replace detailed manual metadata with the reduced snapshot for
            // the same revision. A newer revision must be reviewed separately.
            var detailed = _engineUpdateSnapshot.ToDictionary(item => item.Id, StringComparer.Ordinal);
            _engineUpdateSnapshot = updates.Select(item =>
                metadataOnly && detailed.TryGetValue(item.Id, out var previous) &&
                EngineUpdateIdentity(item) == EngineUpdateIdentity(previous) ? previous : item).ToArray();
            PublishEngineUpdateNotice();
        }
        finally { _engineUpdateScanGate.Release(); }
    }

    private static bool IsAvailableEngineVersion(AiEngineUpdate item) =>
        !string.IsNullOrWhiteSpace(item.Version) && item.Version != "Indisponível" &&
        item.Version != "unknown";

    private static string EngineUpdateIdentity(AiEngineUpdate item) =>
        item.Version + "|" + item.Url + "|" + (item.Sha256 ?? "");

    private bool IsObservedEngineUpdate(AiEngineUpdate item) =>
        IsAvailableEngineVersion(item) && _engineUpdateReview.Observed.TryGetValue(item.Id, out var version) &&
        version == EngineUpdateIdentity(item);

    private bool TryReviewEngineUpdate(AiEngineUpdate item, string decision)
    {
        if (!IsObservedEngineUpdate(item) ||
            (decision == "staged" && _engineUpdateReview.GetDecision(item.Id, EngineUpdateIdentity(item)) != "accepted") ||
            !_engineUpdateReview.Review(item.Id, EngineUpdateIdentity(item), decision)) return false;
        try { _engineUpdateReview.Save(EngineUpdateReviewPath); }
        catch (Exception ex)
        {
            AppLog.Error("Não foi possível salvar decisão de atualização.", ex);
            _engineUpdateReview = AiEngineUpdateReviewState.Load(EngineUpdateReviewPath);
            PublishEngineUpdateNotice();
            return false;
        }
        PublishEngineUpdateNotice();
        return true;
    }

    private string EngineUpdateSummary() =>
        _engineUpdateReview.PendingCount + " revisão(ões) a analisar. " +
        (_engineUpdateReview.LastCompleteUtc == default ? "Sem consulta integral registrada." :
            "Última consulta integral: " + _engineUpdateReview.LastCompleteUtc.ToLocalTime().ToString("g")) +
        (_engineUpdateSnapshot.Count == 0 && _engineUpdateReview.PendingCount > 0
            ? " Use a pesquisa manual para recarregar os detalhes." : "") +
        " Nenhum motor é instalado ou ativado automaticamente.";

    private void PublishEngineUpdateNotice()
    {
        var pending = _engineUpdateReview.PendingCount;
        AiWorkspaceTab.Header = pending > 0 ? "✨ Assistente IA (" + pending + ")" : "✨ Assistente IA";
        AiWorkspaceTab.ToolTip = EngineUpdateSummary();
        EngineUpdatesChanged?.Invoke();
    }
}
