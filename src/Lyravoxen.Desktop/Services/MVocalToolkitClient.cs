using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record MVocalToolkitModel(string Id, string Name, string Engine, bool Installed);
public sealed record MVocalToolkitStatus(bool Available, string Version, string Gpu, bool SupportsPortuguese,
    IReadOnlyList<MVocalToolkitModel> PortugueseModels, string Message);
public sealed record MVocalToolkitJob(string Id, string Status, string Message, double Progress, string Stage, string RawJson);

/// <summary>Local-only adapter for the open-source mVocalToolkit singing-label API.</summary>
public sealed class MVocalToolkitClient
{
    private readonly HttpClient _http;
    private readonly Uri _baseUri;

    public MVocalToolkitClient(string baseUrl = "http://127.0.0.1:8765/")
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttp ||
            !uri.IsLoopback)
            throw new ArgumentException("mVocalToolkit must use an HTTP loopback address.", nameof(baseUrl));
        _baseUri = uri;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen-mVocalToolkit-Adapter/1.0");
    }

    public async Task<MVocalToolkitStatus> CheckAsync(CancellationToken token = default)
    {
        try
        {
            using var healthResponse = await _http.GetAsync(new Uri(_baseUri, "health"), token).ConfigureAwait(false);
            healthResponse.EnsureSuccessStatusCode();
            using var health = JsonDocument.Parse(await healthResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            var version = GetString(health.RootElement, "version");
            var gpu = GetString(health.RootElement, "gpu");
            using var languageResponse = await _http.GetAsync(new Uri(_baseUri, "languages?task=align"), token).ConfigureAwait(false);
            languageResponse.EnsureSuccessStatusCode();
            using var languages = JsonDocument.Parse(await languageResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            var pt = FindPortugueseLanguage(languages.RootElement);
            var models = pt.ValueKind == JsonValueKind.Object && pt.TryGetProperty("models", out var modelArray) && modelArray.ValueKind == JsonValueKind.Array
                ? modelArray.EnumerateArray().Select(item => new MVocalToolkitModel(
                    GetString(item, "id"), GetString(item, "name"), GetString(item, "engine"),
                    GetBool(item, "installed"))).Where(item => !string.IsNullOrWhiteSpace(item.Id)).ToArray()
                : Array.Empty<MVocalToolkitModel>();
            return new MVocalToolkitStatus(true, version, gpu, models.Length > 0, models,
                models.Length > 0
                    ? "mVocalToolkit ativo; modelos de alinhamento para Portuguese foram anunciados pelo servidor. Validar sotaque/canto PT-BR antes de produção."
                    : "mVocalToolkit ativo, mas o catálogo atual não anunciou modelos para Portuguese. Nenhum alinhamento será iniciado.");
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidOperationException ||
            ex is TaskCanceledException && !token.IsCancellationRequested)
        {
            return new MVocalToolkitStatus(false, "", "", false, Array.Empty<MVocalToolkitModel>(),
                "mVocalToolkit não respondeu em 127.0.0.1:8765. Instale/inicie o serviço local e tente novamente. " + ex.Message);
        }
    }

    public async Task<MVocalToolkitJob> AlignAsync(string audioPath, string lyrics, string modelId,
        string language = "pt", CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(audioPath) || !Path.IsPathFullyQualified(audioPath) || !File.Exists(audioPath))
            throw new FileNotFoundException("Selecione um arquivo de áudio local existente.", audioPath);
        if (string.IsNullOrWhiteSpace(lyrics) || lyrics.Trim().Length < 10)
            throw new ArgumentException("Informe a letra completa para alinhamento.", nameof(lyrics));
        if (string.IsNullOrWhiteSpace(modelId))
            throw new ArgumentException("Selecione um modelo de alinhamento.", nameof(modelId));
        var payload = new
        {
            input = new
            {
                items = new[] { new { path = Path.GetFullPath(audioPath), text = lyrics.Trim() } }
            },
            model = modelId,
            language,
            output = new
            {
                formats = new[] { "htk", "textgrid", "json" },
                return_labels = true
            }
        };
        using var response = await _http.PostAsJsonAsync(new Uri(_baseUri, "align"), payload, token).ConfigureAwait(false);
        var raw = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("mVocalToolkit recusou o alinhamento: HTTP " + (int)response.StatusCode + " " + raw);
        using var doc = JsonDocument.Parse(raw);
        var id = GetString(doc.RootElement, "id");
        if (string.IsNullOrWhiteSpace(id)) id = GetString(doc.RootElement, "job_id");
        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidDataException("mVocalToolkit não devolveu o identificador da tarefa.");
        return new MVocalToolkitJob(id, GetString(doc.RootElement, "status"), "Tarefa enviada ao mVocalToolkit.", GetProgress(doc.RootElement), GetString(doc.RootElement, "stage"), raw);
    }

    public async Task<MVocalToolkitJob> GetJobAsync(string jobId, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(jobId) || jobId.Length > 128)
            throw new ArgumentException("Identificador de tarefa inválido.", nameof(jobId));
        using var response = await _http.GetAsync(new Uri(_baseUri, "jobs/" + Uri.EscapeDataString(jobId) + "?wait=1"), token).ConfigureAwait(false);
        var raw = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(raw);
        return new MVocalToolkitJob(jobId, GetString(doc.RootElement, "status"),
            GetString(doc.RootElement, "message"), GetProgress(doc.RootElement), GetString(doc.RootElement, "stage"), raw);
    }

    public async Task CancelJobAsync(string jobId, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(jobId) || jobId.Length > 128)
            throw new ArgumentException("Identificador de tarefa inválido.", nameof(jobId));
        using var response = await _http.PostAsync(new Uri(_baseUri, "jobs/" + Uri.EscapeDataString(jobId) + "/cancel"),
            null, token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private static JsonElement FindPortugueseLanguage(JsonElement root)
    {
        if (!root.TryGetProperty("languages", out var languages) || languages.ValueKind != JsonValueKind.Array)
            return default;
        foreach (var language in languages.EnumerateArray())
        {
            var code = GetString(language, "code");
            if (code.Equals("pt", StringComparison.OrdinalIgnoreCase) ||
                code.Equals("pt-BR", StringComparison.OrdinalIgnoreCase) ||
                code.Equals("por", StringComparison.OrdinalIgnoreCase))
                return language;
        }
        return default;
    }

    private static string GetString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";

    private static bool GetBool(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.True;

    private static double GetProgress(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty("progress", out var value))
            return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var direct))
            return direct;
        if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("progress", out var nested) && nested.TryGetDouble(out var progress))
            return progress;
        return 0;
    }
}
