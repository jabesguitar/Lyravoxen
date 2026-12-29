using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using Lyravoxen.Services;

namespace Lyravoxen.Integration;

public sealed class HolyricsClient
{
    private static readonly SemaphoreSlim QuickPresentationGate = new(1, 1);
    private const int MaxQuickPresentationsToClose = 24;
    private volatile bool _quickPresentationActive;
    private volatile bool _biblePresentationActive;
    private readonly object _settingsCacheLock = new();
    private Settings? _cachedSettings;
    private DateTime _cachedSettingsMtimeUtc = DateTime.MinValue;
    private double _smoothedShowTextLatencyMs;
    public double LastShowTextLatencyMs { get; private set; }
    public double SmoothedShowTextLatencySeconds => Math.Clamp(_smoothedShowTextLatencyMs / 1000.0, 0.0, 1.5);

    private static void ScheduleStopHolyricsFlash()
    {
        try { NativeWindows.StopFlashingHolyricsWindows(); } catch { }
        _ = Task.Run(async () =>
        {
            // Absolute offsets 50/200/500/800/1200 ms: ShowQuickPresentation can flash again on a delayed Swing repaint.
            foreach (var delayMs in new[] { 50, 150, 300, 300, 400 })
            {
                try
                {
                    await Task.Delay(delayMs).ConfigureAwait(false);
                    NativeWindows.StopFlashingHolyricsWindows();
                }
                catch { }
            }
        });
    }

    private static readonly HttpClient Http = new(new SocketsHttpHandler
    {
        UseProxy = false,
        AutomaticDecompression = DecompressionMethods.None,
        PooledConnectionLifetime = TimeSpan.FromMinutes(10)
    }) { Timeout = TimeSpan.FromSeconds(8) };

    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Lyravoxen", "holyrics.dat");

    public bool IsConfigured => File.Exists(_settingsPath);

    /// <summary>Salva a conexão. Devolve um aviso (ou null) quando o token não tem alguma permissão necessária.</summary>
    public async Task<string?> ConfigureAndTestAsync(string host, int port, string token)
    {
        if (string.IsNullOrWhiteSpace(host)) throw new ArgumentException("Informe o endereço do Holyrics.");
        if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
        if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Informe o token do Holyrics.");

        var settings = new Settings(host.Trim(), port, token.Trim());
        var denied = await CheckPermissionAsync(settings, string.Join(",", RequiredActions));
        Save(settings);
        return denied.Count == 0
            ? null
            : "Conexão salva, mas o token não permite: " + string.Join(", ", denied) +
              ". Marque essas permissões no token do Holyrics (API Server Local) para usar Bíblia e projeção.";
    }

    public async Task TestConnectionAsync()
    {
        var settings = Load();
        if (settings is null)
            throw new InvalidOperationException("Holyrics ainda não foi configurado. Abra as configurações e teste a conexão primeiro.");
        var denied = await CheckPermissionAsync(settings, string.Join(",", RequiredActions));
        if (denied.Count > 0)
            throw new InvalidOperationException("O token do Holyrics não permite: " + string.Join(", ", denied) + ".");
    }

    public async Task<IReadOnlyList<BibleVersionInfo>> GetBibleVersionsAsync()
    {
        var settings = Load();
        if (settings is null) throw new InvalidOperationException("Holyrics ainda não foi configurado.");
        using var response = await SendJsonAsync(BuildUrl(settings, "GetBibleVersionsV2"), JsonSerializer.SerializeToUtf8Bytes(new { }));
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode) throw HttpFailure("GetBibleVersionsV2", response.StatusCode, body);
        EnsureApiSuccess(body, allowStatusOk: true);
        using var json = JsonDocument.Parse(body);
        var result = new List<BibleVersionInfo>();
        foreach (var item in json.RootElement.GetProperty("data").EnumerateArray())
        {
            var version = item.TryGetProperty("version", out var v) ? v.GetString() : null;
            var title = item.TryGetProperty("title", out var t) ? t.GetString() : null;
            var language = item.TryGetProperty("language", out var l) && l.TryGetProperty("iso", out var iso) ? iso.GetString() : null;
            if (!string.IsNullOrWhiteSpace(version) && !string.IsNullOrWhiteSpace(title))
                result.Add(new BibleVersionInfo(version, title, language ?? ""));
        }
        return result;
    }

    public async Task ShowBibleVerseAsync(string reference, string version)
    {
        if (string.IsNullOrWhiteSpace(reference)) throw new ArgumentException("Informe uma referência bíblica.");
        if (string.IsNullOrWhiteSpace(version)) throw new ArgumentException("Selecione uma versão bíblica.");
        var settings = Load();
        if (settings is null) throw new InvalidOperationException("Holyrics ainda não foi configurado.");

        var total = Stopwatch.StartNew();
        var gateWait = Stopwatch.StartNew();
        await QuickPresentationGate.WaitAsync();
        gateWait.Stop();
        try
        {
            QuickPresentationCleanupResult cleanup;
            var nativeQuickOpen = NativeWindows.CountQuickPresentationWindows();
            if (!_quickPresentationActive && nativeQuickOpen == 0)
            {
                // Instant verse-to-verse transition: never close/blank the active Bible presentation.
                cleanup = new QuickPresentationCleanupResult("direct_verse_fast_path", 0, 0, 0, 0, 0, 0, 0, 0, true);
            }
            else
            {
                cleanup = await CloseAllQuickPresentationsAsync(settings, closeStandardPresentation: false);
                _quickPresentationActive = false;
            }
            var showTimer = Stopwatch.StartNew();
            var body = JsonSerializer.SerializeToUtf8Bytes(new
            {
                references = reference.Trim(),
                version = version.Trim(),
                // Bible workspace uses the normal presentation, not a temporary
                // popup that must be closed before the next verse.
                quick_presentation = false
            });
            using var response = await SendJsonAsync(BuildUrl(settings, "ShowVerse"), body);
            var responseBody = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw HttpFailure("ShowVerse", response.StatusCode, responseBody);
            if (!string.IsNullOrWhiteSpace(responseBody)) EnsureApiSuccess(responseBody, allowStatusOk: true);
            _biblePresentationActive = true;
            _quickPresentationActive = false;
            ScheduleStopHolyricsFlash();
            showTimer.Stop();
            total.Stop();
            AppLog.Info($"[Holyrics][BibleTiming] caminho={cleanup.Path}; gate_wait_ms={gateWait.Elapsed.TotalMilliseconds:0.0}; api_probe_ms={cleanup.ApiProbeMs:0.0}; api_close_ms={cleanup.ApiCloseMs:0.0}; native_close_ms={cleanup.NativeCloseMs:0.0}; native_drain_wait_ms={cleanup.NativeDrainWaitMs:0.0}; api_verify_ms={cleanup.ApiVerifyMs:0.0}; show_verse_ms={showTimer.Elapsed.TotalMilliseconds:0.0}; total_ms={total.Elapsed.TotalMilliseconds:0.0}; wm_close={cleanup.WmCloseRequested}; windows_before={cleanup.WindowsBefore}; windows_after={cleanup.WindowsAfter}; api_known={cleanup.ApiKnown}.");
        }
        finally
        {
            QuickPresentationGate.Release();
        }
    }

    private sealed record QuickPresentationCleanupResult(
        string Path, double ApiProbeMs, double ApiCloseMs, double NativeCloseMs,
        double NativeDrainWaitMs, double ApiVerifyMs, int WmCloseRequested,
        int WindowsBefore, int WindowsAfter, bool ApiKnown);

    private async Task<QuickPresentationCleanupResult> CloseAllQuickPresentationsAsync(Settings settings, bool closeStandardPresentation = true)
    {
        var nativeBefore = NativeWindows.CountQuickPresentationWindows();
        var probeTimer = Stopwatch.StartNew();
        var apiStateUnknown = false;
        var hasCurrent = false;
        try { hasCurrent = await HasCurrentQuickPresentationAsync(settings); }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            apiStateUnknown = true;
            AppLog.Info("[Holyrics] Consulta rápida sem permissão; aplicando limpeza nativa do Windows.");
        }
        probeTimer.Stop();

        // Fast path: somente API válida vazia + zero janelas nativas permite pular
        // CloseCurrentQuickPresentation, WM_CLOSE, 140 ms e a segunda consulta HTTP.
        if (!apiStateUnknown && !hasCurrent && nativeBefore == 0)
            return new QuickPresentationCleanupResult("empty_fast_path", probeTimer.Elapsed.TotalMilliseconds, 0, 0, 0, 0, 0, nativeBefore, 0, true);

        var apiCloseMs = 0d;
        var nativeCloseMs = 0d;
        var drainWaitMs = 0d;
        var apiVerifyMs = 0d;
        var wmCloseRequested = 0;
        var nativeAfter = nativeBefore;

        for (var attempt = 0; attempt < MaxQuickPresentationsToClose; attempt++)
        {
            if (hasCurrent && !apiStateUnknown)
            {
                var closeTimer = Stopwatch.StartNew();
                try { await CloseQuickPresentationAsync(settings, closeStandardPresentation); }
                catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                {
                    apiStateUnknown = true;
                    AppLog.Info("[Holyrics] Encerramento pela API sem permissão; aplicando WM_CLOSE às janelas rápidas.");
                }
                finally { closeTimer.Stop(); apiCloseMs += closeTimer.Elapsed.TotalMilliseconds; }
            }

            var nativeCloseTimer = Stopwatch.StartNew();
            wmCloseRequested += NativeWindows.CloseQuickPresentationWindows();
            nativeCloseTimer.Stop();
            nativeCloseMs += nativeCloseTimer.Elapsed.TotalMilliseconds;

            var drainTimer = Stopwatch.StartNew();
            await Task.Delay(140);
            drainTimer.Stop();
            drainWaitMs += drainTimer.Elapsed.TotalMilliseconds;
            nativeAfter = NativeWindows.CountQuickPresentationWindows();
            AppLog.Info($"[Holyrics] Limpeza rápida: API ativa={hasCurrent}, WM_CLOSE acumulado={wmCloseRequested}, janelas restantes={nativeAfter}.");

            if (nativeAfter > 0)
            {
                hasCurrent = false;
                continue;
            }
            if (apiStateUnknown)
                return new QuickPresentationCleanupResult("native_fallback", probeTimer.Elapsed.TotalMilliseconds, apiCloseMs, nativeCloseMs, drainWaitMs, apiVerifyMs, wmCloseRequested, nativeBefore, nativeAfter, false);

            var verifyTimer = Stopwatch.StartNew();
            try { hasCurrent = await HasCurrentQuickPresentationAsync(settings); }
            catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                apiStateUnknown = true;
                hasCurrent = false;
            }
            finally { verifyTimer.Stop(); apiVerifyMs += verifyTimer.Elapsed.TotalMilliseconds; }

            if (!hasCurrent)
                return new QuickPresentationCleanupResult("closed_verified", probeTimer.Elapsed.TotalMilliseconds, apiCloseMs, nativeCloseMs, drainWaitMs, apiVerifyMs, wmCloseRequested, nativeBefore, nativeAfter, !apiStateUnknown);
        }

        nativeAfter = NativeWindows.CountQuickPresentationWindows();
        if (nativeAfter > 0)
            throw new InvalidOperationException("O Windows ainda mantém " + nativeAfter +
                " janela(s) de Apresentação Rápida do Holyrics abertas. A nova referência não foi aberta para evitar acumular janelas.");
        return new QuickPresentationCleanupResult("api_state_uncertain", probeTimer.Elapsed.TotalMilliseconds, apiCloseMs, nativeCloseMs, drainWaitMs, apiVerifyMs, wmCloseRequested, nativeBefore, nativeAfter, false);
    }

    private static async Task<bool> HasCurrentQuickPresentationAsync(Settings settings)
    {
        using var response = await SendJsonAsync(
            BuildUrl(settings, "GetCurrentQuickPresentation"),
            JsonSerializer.SerializeToUtf8Bytes(new { }));
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw HttpFailure("GetCurrentQuickPresentation", response.StatusCode, responseBody);
        if (string.IsNullOrWhiteSpace(responseBody))
            throw new InvalidOperationException("O Holyrics não retornou o estado da apresentação rápida.");

        EnsureApiSuccess(responseBody, allowStatusOk: true);
        using var json = JsonDocument.Parse(responseBody);
        if (!json.RootElement.TryGetProperty("data", out var data) ||
            data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            return false;
        if (data.ValueKind != JsonValueKind.Object) return false;

        if (data.TryGetProperty("id", out var id) &&
            id.ValueKind == JsonValueKind.String &&
            !string.IsNullOrWhiteSpace(id.GetString()))
            return true;
        if (data.TryGetProperty("slide_number", out var slide) &&
            slide.TryGetInt32(out var slideNumber) && slideNumber > 0)
            return true;
        return data.TryGetProperty("slides", out var slides) &&
               slides.ValueKind == JsonValueKind.Array && slides.GetArrayLength() > 0;
    }

    public sealed record BibleVersionInfo(string Version, string Title, string Language);

    public async Task<double> ShowTextAsync(string text)
    {
        var settings = Load();
        if (settings is null || string.IsNullOrWhiteSpace(text)) return 0;

        var sw = Stopwatch.StartNew();
        var body = JsonSerializer.SerializeToUtf8Bytes(new { text });
        using var response = await SendJsonAsync(BuildUrl(settings, "ShowQuickPresentation"), body);
        var responseBody = await response.Content.ReadAsStringAsync();
        sw.Stop();
        if (!response.IsSuccessStatusCode)
            throw HttpFailure("ShowQuickPresentation", response.StatusCode, responseBody);
        if (!string.IsNullOrWhiteSpace(responseBody))
            EnsureApiSuccess(responseBody, allowStatusOk: true);
        double ackMs = sw.Elapsed.TotalMilliseconds;
        LastShowTextLatencyMs = ackMs;
        _smoothedShowTextLatencyMs = _smoothedShowTextLatencyMs <= 0
            ? Math.Clamp(ackMs, 0, 1500)
            : Math.Clamp(_smoothedShowTextLatencyMs * 0.65 + ackMs * 0.35, 0, 1500);
        _quickPresentationActive = true;
        _biblePresentationActive = false;
        ScheduleStopHolyricsFlash();
        return ackMs;
    }

    /// <summary>Word-level slide navigation is optional; phrase projection remains available without this permission.</summary>
    public async Task<bool> SupportsWordCueSlidesAsync()
    {
        var settings = Load();
        if (settings is null) return false;
        var denied = await CheckPermissionAsync(settings, "ActionGoToIndex");
        return denied.Count == 0;
    }

    /// <summary>Starts one Quick Presentation containing a full-phrase slide for every active word.</summary>
    public async Task ShowWordCueSequenceAsync(IReadOnlyList<string> styledSlides, int initialIndex = 0)
    {
        if (styledSlides is null || styledSlides.Count < 2)
            throw new ArgumentException("A sequência precisa conter pelo menos duas palavras.", nameof(styledSlides));
        if (styledSlides.Count > 1200)
            throw new ArgumentOutOfRangeException(nameof(styledSlides), "Limite de 1200 slides por música.");
        if (initialIndex < 0 || initialIndex >= styledSlides.Count)
            throw new ArgumentOutOfRangeException(nameof(initialIndex));

        var settings = Load();
        if (settings is null) throw new InvalidOperationException("Holyrics ainda não foi configurado.");
        var slides = styledSlides.Select(text => new { text }).ToArray();
        var body = JsonSerializer.SerializeToUtf8Bytes(new { slides, initial_index = initialIndex });
        using var response = await SendJsonAsync(BuildUrl(settings, "ShowQuickPresentation"), body);
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw HttpFailure("ShowQuickPresentation", response.StatusCode, responseBody);
        if (!string.IsNullOrWhiteSpace(responseBody))
            EnsureApiSuccess(responseBody, allowStatusOk: true);
        _quickPresentationActive = true;
        _biblePresentationActive = false;
        ScheduleStopHolyricsFlash();
    }

    /// <summary>Moves the current Holyrics Quick Presentation to the indexed word slide.</summary>
    public async Task GoToSlideAsync(int index)
    {
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        var settings = Load();
        if (settings is null) throw new InvalidOperationException("Holyrics ainda não foi configurado.");
        var body = JsonSerializer.SerializeToUtf8Bytes(new { index });
        using var response = await SendJsonAsync(BuildUrl(settings, "ActionGoToIndex"), body);
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw HttpFailure("ActionGoToIndex", response.StatusCode, responseBody);
        if (!string.IsNullOrWhiteSpace(responseBody))
            EnsureApiSuccess(responseBody, allowStatusOk: true);
        ScheduleStopHolyricsFlash();
    }

    public async Task CloseQuickPresentationAsync(Func<bool>? shouldAbortSecondary = null)
    {
        var settings = Load();
        if (settings is null) return;
        await CloseQuickPresentationAsync(settings, closeStandardPresentation: true, shouldAbortSecondary);
        _quickPresentationActive = false;
        _biblePresentationActive = false;
    }

    public static bool IsBenignNoPresentationMessage(string? message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        return message.Contains("No quick presentation available", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("No presentation available", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("nenhuma apresentação", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task CloseQuickPresentationAsync(Settings settings, bool closeStandardPresentation = true, Func<bool>? shouldAbortSecondary = null)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, string>());
        bool quickClosedOrAbsent = false;
        try
        {
            using var response = await SendJsonAsync(BuildUrl(settings, "CloseCurrentQuickPresentation"), body);
            var responseBody = await response.Content.ReadAsStringAsync();
            if (IsBenignNoPresentationMessage(responseBody))
            {
                quickClosedOrAbsent = true;
            }
            else if (!response.IsSuccessStatusCode)
            {
                throw HttpFailure("CloseCurrentQuickPresentation", response.StatusCode, responseBody);
            }
            else if (!string.IsNullOrWhiteSpace(responseBody))
            {
                EnsureApiSuccess(responseBody, allowStatusOk: true);
                quickClosedOrAbsent = true;
            }
            else
            {
                quickClosedOrAbsent = true;
            }
        }
        catch (Exception ex) when (IsBenignNoPresentationMessage(ex.Message))
        {
            quickClosedOrAbsent = true;
        }

        // Also close any standard presentation and native quick presentation windows so monitor 2 is always cleared.
        if (quickClosedOrAbsent)
        {
            if (shouldAbortSecondary?.Invoke() == true)
                return;
            if (closeStandardPresentation)
            {
                try
                {
                    using var resp2 = await SendJsonAsync(BuildUrl(settings, "CloseCurrentPresentation"), body);
                    _ = await resp2.Content.ReadAsStringAsync();
                }
                catch { /* benign fallback */ }
            }
            if (shouldAbortSecondary?.Invoke() == true)
                return;
            try { NativeWindows.CloseQuickPresentationWindows(); } catch { }
        }
        ScheduleStopHolyricsFlash();
    }

    public async Task CloseProjectionAsync()
    {
        var settings = Load();
        if (settings is null)
            throw new InvalidOperationException("Holyrics ainda não foi configurado. Conecte o aplicativo antes de encerrar a projeção.");

        // A API do Holyrics separa a apresentação rápida da apresentação convencional.
        // Tenta ambas mesmo que uma delas não esteja ativa ou não esteja disponível na versão instalada.
        var errors = new List<Exception>();
        foreach (var action in new[] { "CloseCurrentQuickPresentation", "CloseCurrentPresentation" })
        {
            try
            {
                using var response = await SendJsonAsync(BuildUrl(settings, action), JsonSerializer.SerializeToUtf8Bytes(new { }));
                var responseBody = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode) throw HttpFailure(action, response.StatusCode, responseBody);
                if (!string.IsNullOrWhiteSpace(responseBody)) EnsureApiSuccess(responseBody, allowStatusOk: true);
            }
            catch (Exception ex) { errors.Add(ex); }
        }
        _quickPresentationActive = false;
        _biblePresentationActive = false;
        ScheduleStopHolyricsFlash();
        if (errors.Count == 2) throw new AggregateException("O Holyrics não confirmou o encerramento de todas as apresentações. Verifique as permissões do token e a versão do Holyrics.", errors);
    }

    private async Task<List<string>> CheckPermissionAsync(Settings settings, string actions)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(new { actions });
        using var response = await SendJsonAsync(BuildUrl(settings, "CheckPermissions"), body);
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw HttpFailure("CheckPermissions", response.StatusCode, responseBody);
        if (string.IsNullOrWhiteSpace(responseBody))
            throw new InvalidOperationException("O Holyrics não retornou confirmação. Confira se o API Server Local está ativo.");

        EnsureApiSuccess(responseBody, allowStatusOk: true);
        return DeniedActions(responseBody);
    }

    /// <summary>Confere uma a uma as permissões do token e devolve um texto legível.</summary>
    public async Task<string> DiagnoseAsync()
    {
        var settings = Load();
        if (settings is null) return "Holyrics: ainda não configurado (use Conectar Holyrics).";
        var text = new StringBuilder();
        var actions = RequiredActions.Concat(new[] { "GetCurrentPresentation" });
        foreach (var action in actions)
        {
            try
            {
                var denied = await CheckPermissionAsync(settings, action);
                text.AppendLine((denied.Count == 0 ? "  OK      " : "  NEGADA  ") + action);
            }
            catch (Exception ex) { text.AppendLine("  ERRO    " + action + ": " + ex.Message); }
        }
        return text.ToString();
    }

    private static HttpRequestException HttpFailure(string action, HttpStatusCode status, string body)
    {
        if (status is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            return new HttpRequestException(
                "o token do Holyrics não tem permissão para a ação \"" + action + "\". " +
                "No Holyrics, abra as configurações do API Server Local, edite as permissões do token e marque: " +
                string.Join(", ", RequiredActions) + ". Depois use o botão ↻ Holyrics (não precisa reconectar).",
                null, status);
        return new HttpRequestException($"Holyrics respondeu HTTP {(int)status} na ação {action}: {body}");
    }

    private static readonly string[] RequiredActions =
    {
        "ShowQuickPresentation", "CloseCurrentQuickPresentation", "GetCurrentQuickPresentation", "CloseCurrentPresentation", "GetBibleVersionsV2", "ShowVerse"
    };

    /// <summary>Lê o retorno de CheckPermissions e devolve as ações que o token NÃO permite.</summary>
    private static List<string> DeniedActions(string body)
    {
        var denied = new List<string>();
        try
        {
            using var json = JsonDocument.Parse(body);
            if (!json.RootElement.TryGetProperty("data", out var data)) return denied;
            if (data.ValueKind == JsonValueKind.Object)
            {
                foreach (var item in data.EnumerateObject())
                    if (item.Value.ValueKind == JsonValueKind.False) denied.Add(item.Name);
            }
            else if (data.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in data.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String) denied.Add(item.GetString() ?? "");
            }
        }
        catch (JsonException) { }
        return denied;
    }

    private async Task<Settings?> LoadAsync()
    {
        if (!File.Exists(_settingsPath)) return null;
        var data = await File.ReadAllTextAsync(_settingsPath);
        return JsonSerializer.Deserialize<Settings>(data);
    }

    private Settings? Load()
    {
        try
        {
            if (!File.Exists(_settingsPath)) return null;
            var mtime = File.GetLastWriteTimeUtc(_settingsPath);
            lock (_settingsCacheLock)
            {
                if (_cachedSettings is not null && mtime == _cachedSettingsMtimeUtc)
                    return _cachedSettings;
            }
            var stored = File.ReadAllBytes(_settingsPath);
            byte[] plain;
            var wasProtected = true;
            try
            {
                plain = ProtectedData.Unprotect(stored, null, DataProtectionScope.CurrentUser);
            }
            catch (CryptographicException)
            {
                // Compatibilidade com builds intermediários que gravaram JSON sem DPAPI.
                // O arquivo legado é migrado para DPAPI depois de desserializado com sucesso.
                plain = stored;
                wasProtected = false;
            }

            try
            {
                var settings = JsonSerializer.Deserialize<Settings>(plain);
                if (settings is not null && !wasProtected)
                {
                    try { Save(settings); }
                    catch (Exception migrationError)
                    {
                        AppLog.Error("Configuração Holyrics carregada, mas a migração para DPAPI não pôde ser concluída", migrationError);
                    }
                }
                if (settings is not null)
                {
                    lock (_settingsCacheLock)
                    {
                        _cachedSettings = settings;
                        _cachedSettingsMtimeUtc = File.GetLastWriteTimeUtc(_settingsPath);
                    }
                }
                return settings;
            }
            finally
            {
                if (wasProtected) CryptographicOperations.ZeroMemory(plain);
                CryptographicOperations.ZeroMemory(stored);
            }
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha ao carregar configuração Holyrics", ex);
            return null;
        }
    }

    private void Save(Settings settings)
    {
        var folder = Path.GetDirectoryName(_settingsPath)!;
        Directory.CreateDirectory(folder);
        var plain = JsonSerializer.SerializeToUtf8Bytes(settings);
        try
        {
            var protectedBytes = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
            var temp = _settingsPath + ".tmp";
            try
            {
                File.WriteAllBytes(temp, protectedBytes);
                File.Move(temp, _settingsPath, true);
                lock (_settingsCacheLock)
                {
                    _cachedSettings = settings;
                    _cachedSettingsMtimeUtc = File.GetLastWriteTimeUtc(_settingsPath);
                }
            }
            finally
            {
                CryptographicOperations.ZeroMemory(protectedBytes);
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }

    private static async Task<HttpResponseMessage> SendJsonAsync(string url, byte[] body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Version = HttpVersion.Version11,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact,
            Content = new ByteArrayContent(body)
        };
        request.Content.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        // ByteArrayContent informa Content-Length explicitamente; não usa Transfer-Encoding: chunked.
        request.Content.Headers.ContentLength = body.Length;
        return await Http.SendAsync(request, HttpCompletionOption.ResponseContentRead);
    }

    private static string BuildUrl(Settings settings, string action) =>
        $"http://{settings.Host}:{settings.Port}/api/{action}?token={Uri.EscapeDataString(settings.Token)}";

    private static void EnsureApiSuccess(string body, bool allowStatusOk = false)
    {
        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;
        if (root.TryGetProperty("status", out var status) &&
            string.Equals(status.GetString(), "error", StringComparison.OrdinalIgnoreCase))
        {
            var detail = root.TryGetProperty("error", out var error) ? error.ToString() : "A API recusou a solicitação.";
            throw new InvalidOperationException("Holyrics: " + detail);
        }
        if (!root.TryGetProperty("status", out var ok) || ok.ValueKind != JsonValueKind.String ||
            (!string.Equals(ok.GetString(), "success", StringComparison.OrdinalIgnoreCase) &&
             !(allowStatusOk && string.Equals(ok.GetString(), "ok", StringComparison.OrdinalIgnoreCase))))
            throw new InvalidOperationException("Resposta inesperada do Holyrics: " + body);
    }

    private sealed record Settings(string Host, int Port, string Token);
}
