using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record AiEngineSource(string Id, string Name, string Repository, string Purpose, string LicenseReview);
public sealed record HuggingFaceModelFile(string Path, long Size, string? LfsSha256, string? GitOid, bool HasVerifiedLfsDigest);
public sealed record AiEngineUpdate(string Id, string Name, string Repository, string Purpose, string Version,
    string Summary, string Url, DateTimeOffset? PublishedAt, bool IsRelease, string? AssetName,
    string? AssetUrl, string? Sha256, string LicenseReview, string Status,
    IReadOnlyList<HuggingFaceModelFile>? ModelFiles = null, string? InstalledVersion = null);

/// <summary>
/// Checks curated upstream repositories. It never executes downloaded files. Only GitHub release assets
/// with a publisher-provided SHA-256 digest can be staged, and the digest is verified before the file is kept.
/// </summary>
public sealed class AiEngineUpdateCatalogService
{
    private static readonly HttpClient Http = CreateClient();
    private static readonly HttpClient DownloadHttp = CreateDownloadClient();
    private readonly HttpClient _downloadHttp;
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> DownloadLocks = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object CacheLock = new();
    private static IReadOnlyList<AiEngineUpdate>? CachedSnapshot;
    private static DateTimeOffset CachedSnapshotAt;

    public AiEngineUpdateCatalogService(HttpClient? downloadHttp = null)
    {
        _downloadHttp = downloadHttp ?? DownloadHttp;
    }
    public static IReadOnlyList<AiEngineSource> ModelSources { get; } = new[]
    {
        new AiEngineSource("qwen3-asr-model", "Qwen3-ASR 0.6B", "Qwen/Qwen3-ASR-0.6B-hf", "Pesos ASR para fala, música e canto; Portuguese listado pelo upstream", "Verificar licença e hash LFS de cada arquivo"),
        new AiEngineSource("qwen3-aligner-model", "Qwen3-ForcedAligner 0.6B", "Qwen/Qwen3-ForcedAligner-0.6B-hf", "Alinhador forçado de texto-fala com timestamps; validar separadamente antes de usar em áudio cantado", "Model card declara Apache-2.0; validar arquivo e runtime"),
        new AiEngineSource("moss-music-model", "MOSS-Music 8B Instruct", "OpenMOSS-Team/MOSS-Music-8B-Instruct", "Modelo grande de compreensão musical e ASR cantado", "Auditar licença de pesos, tamanho e requisitos de hardware"),
        new AiEngineSource("wav2vec2-ptbr", "wav2vec2 XLSR Português", "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", "Modelo acústico de alinhamento/português", "Verificar model card, licença e compatibilidade"),
        new AiEngineSource("music-lyrics-ctc-model", "W2V-BERT Music Lyrics CTC", "mrfakename/w2v-bert-2.0-music-lyrics-ctc", "Reconhecimento de canto em mistura musical; candidato experimental", "MIT declarado; revisar pesos e qualificar português antes de ativação"),
        new AiEngineSource("wan21-comfy-models", "Wan 2.1 ComfyUI models", "Comfy-Org/Wan_2.1_ComfyUI_repackaged", "Pesos oficiais empacotados para workflows nativos do ComfyUI", "Validar licença, tamanho, quantização e hash por arquivo")
    };

    public static IReadOnlyList<AiEngineSource> Sources { get; } = new[]
    {
        new AiEngineSource("qwen3-asr", "Qwen3-ASR + ForcedAligner", "QwenLM/Qwen3-ASR", "ASR multilíngue para fala/música/canto e alinhamento forçado com timestamps; candidato PT-BR", "Código Apache-2.0; revisar licenças dos pesos e testar canto/português brasileiro antes de produção"),
        new AiEngineSource("mvocaltoolkit", "mVocalToolkit", "Megageorgio/mVocalToolkit", "API local modular: WhisperX, SOFA, HubertFA, TIFA, VAD, refinamento, separação e catálogo dinâmico de modelos", "Código MIT; revisar licença de cada engine, dataset e peso antes de instalar"),
        new AiEngineSource("usk-maker", "UltraStarKaraokeMaker", "walterfr/UltraStarKaraokeMaker", "Pipeline local Windows de forced alignment, separação vocal, BPM, pitch e editor waveform", "Código MIT; MMS_FA padrão CC-BY-NC, usar outro alinhador ou obter autorização para distribuição comercial"),
        new AiEngineSource("ufpalign", "UFPAlign / FalaBrasil", "falabrasil/ufpalign", "Referência brasileira de alinhamento fonético e fonemas PT-BR", "MIT; upstream documenta Linux apenas, não instalar no Windows sem portar e testar"),
        new AiEngineSource("singhouse", "Singhouse / lyricsync", "singhouse/singhouse", "Alinhamento CTC Fusion de palavras cantadas", "Auditar licença MIT/AGPL por componente antes de incorporar"),
        new AiEngineSource("turbo-lyrics", "Turbo Lyrics", "LoggeL/turbo-lyrics", "Alinhamento CTC local de letra conhecida sobre vocal stem; runner CPU opcional, shadow e revisão humana", "Código MIT v0.1.0 fixado por commit; checkpoint PT-BR Apache-2.0 reutilizado do WhisperX; benchmark de canto ainda pendente"),
        new AiEngineSource("sherpa-onnx", "sherpa-onnx", "k2-fsa/sherpa-onnx", "Runtime local multiplataforma, ASR, VAD e forced alignment", "Apache-2.0 no código; conferir licença de cada modelo"),
        new AiEngineSource("moss-music", "MOSS-Music", "OpenMOSS/MOSS-Music", "Análise musical e ASR de canto como segunda opinião", "Auditar licença de pesos e custo de hardware"),
        new AiEngineSource("chromaprint", "Chromaprint / AcoustID", "acoustid/chromaprint", "Fingerprint para gravações quase idênticas", "Licença do código e termos do serviço devem ser revistos"),
        new AiEngineSource("roformer", "MelBand-RoFormer Infer", "openmirlab/melband-roformer-infer", "Separação vocal para pré-processamento", "Licenças variam por checkpoint"),
        new AiEngineSource("comfyui", "ComfyUI", "Comfy-Org/ComfyUI", "Backend modular de geração e edição visual", "Auditar licença do código, custom nodes e modelos"),
        new AiEngineSource("wan", "Wan 2.1", "Wan-Video/Wan2.1", "Geração de vídeo e animação", "Auditar licença e termos de distribuição de cada peso"),
        new AiEngineSource("comfy-workflows", "ComfyUI workflow templates", "Comfy-Org/workflow_templates", "Workflows oficiais versionados para imagem, vídeo e áudio", "Auditar licença de cada workflow e dependências/custom nodes"),
        new AiEngineSource("ffmpeg", "FFmpeg", "FFmpeg/FFmpeg", "Decodificação, áudio, legendas e filtro Whisper quando compilado", "Revisar LGPL/GPL e configuração do binário; não substituir em uso"),
        new AiEngineSource("whisper-cpp", "Whisper.cpp", "ggml-org/whisper.cpp", "Transcrição local CPU", "MIT código; conferir pesos e plataforma"),
        new AiEngineSource("synctoolbox", "Sync Toolbox", "meinardmueller/synctoolbox", "Alinhamento musical multirresolução", "MIT código; revisar dependências e regressões"),
        new AiEngineSource("librosa", "Librosa", "librosa/librosa", "Melodia, harmonia e andamento", "ISC código; validar dependências"),
        new AiEngineSource("tesseract", "Tesseract", "tesseract-ocr/tesseract", "OCR local português", "Apache-2.0; conferir dados de idioma"),
        new AiEngineSource("onnxruntime", "ONNX Runtime", "microsoft/onnxruntime", "Inferência local de modelos acústicos", "MIT código; validar plataforma e modelos"),
        new AiEngineSource("basic-pitch", "Basic Pitch", "spotify/basic-pitch", "Extração de notas musicais", "Apache-2.0 código; validar modelos e dependências"),
        new AiEngineSource("ctc-segmentation", "CTC Segmentation", "lumaku/ctc-segmentation", "Alinhamento de letra conhecida; candidato", "Revisar licença e comprovar canto; não instalar automaticamente"),
        new AiEngineSource("tuf", "The Update Framework", "theupdateframework/python-tuf", "Base de segurança para catálogo e atualização de motores", "MIT/Apache-2.0")
    };

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(18) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen-AI-Engine-Updater/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        return client;
    }

    private static HttpClient CreateDownloadClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen-AI-Engine-Updater/1.0");
        return client;
    }

    public async Task<IReadOnlyList<AiEngineUpdate>> CheckAsync(IProgress<string>? progress = null, CancellationToken token = default, bool metadataOnly = false)
    {
        lock (CacheLock)
        {
            if (!metadataOnly && CachedSnapshot is not null && DateTimeOffset.UtcNow - CachedSnapshotAt < TimeSpan.FromMinutes(15))
            {
                progress?.Report("Usando consulta recente (cache de 15 minutos).");
                return CachedSnapshot!;
            }
        }
        var results = new List<AiEngineUpdate>();
        foreach (var source in Sources)
        {
            token.ThrowIfCancellationRequested();
            progress?.Report("Consultando " + source.Name + "...");
            try { results.Add(await CheckOneAsync(source, token).ConfigureAwait(false)); }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or InvalidDataException or OverflowException)
            {
                results.Add(new AiEngineUpdate(source.Id, source.Name, source.Repository, source.Purpose, "Indisponível",
                    ex.Message, "https://github.com/" + source.Repository, null, false, null, null, null,
                    source.LicenseReview, "Falha na consulta; nenhum componente foi alterado."));
            }
        }
        foreach (var model in ModelSources)
        {
            token.ThrowIfCancellationRequested();
            progress?.Report("Consultando pesos no Hugging Face: " + model.Name + "...");
            try
            {
                var modelResult = await CheckHuggingFaceModelAsync(model, token, metadataOnly).ConfigureAwait(false);
                results.Add(modelResult);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or InvalidDataException or OverflowException)
            {
                results.Add(new AiEngineUpdate(model.Id, model.Name, model.Repository, model.Purpose,
                    "Indisponível", ex.Message, "https://huggingface.co/" + model.Repository, null, false,
                    null, null, null, model.LicenseReview, "Consulta de metadados do modelo falhou; nenhum peso foi alterado."));
            }
        }
        results.AddRange(await CheckInstalledNuGetPackagesAsync(progress, token).ConfigureAwait(false));
        lock (CacheLock)
        {
            // A metadata scan may find a newer version than the last detailed query.
            // Invalidate that snapshot rather than offering acceptance of stale data.
            CachedSnapshot = metadataOnly ? null : results.ToArray();
            CachedSnapshotAt = DateTimeOffset.UtcNow;
        }
        return results;
    }

    // Only direct, curated packaged dependencies are compared here. Read actual
    // package versions from the published .deps.json, not guessed release tags.
    private static readonly string[] PackagedNuGetIds =
    [
        "Microsoft.Web.WebView2", "NAudio", "System.Speech", "QRCoder",
        "System.Security.Cryptography.ProtectedData", "Whisper.net",
        "Whisper.net.Runtime", "Whisper.net.Runtime.NoAvx"
    ];

    private static async Task<IReadOnlyList<AiEngineUpdate>> CheckInstalledNuGetPackagesAsync(
        IProgress<string>? progress, CancellationToken token)
    {
        var result = new List<AiEngineUpdate>();
        var manifest = Path.Combine(AppContext.BaseDirectory, "Lyravoxen.deps.json");
        Dictionary<string, string> installed = new(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(manifest, token).ConfigureAwait(false));
            foreach (var item in doc.RootElement.GetProperty("libraries").EnumerateObject())
            {
                var separator = item.Name.LastIndexOf('/');
                if (separator <= 0 || GetString(item.Value, "type") != "package") continue;
                var id = item.Name[..separator];
                if (PackagedNuGetIds.Contains(id, StringComparer.OrdinalIgnoreCase))
                    installed[id] = item.Name[(separator + 1)..];
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException)
        {
            result.Add(new AiEngineUpdate("nuget-inventory", "Inventário NuGet", "nuget.org",
                "Versões empacotadas", "Indisponível", "Não foi possível ler o manifesto de dependências.",
                "https://www.nuget.org", null, false, null, null, null,
                "Verificar manifesto publicado", "Nenhuma versão instalada foi presumida."));
            return result;
        }

        foreach (var id in PackagedNuGetIds)
        {
            token.ThrowIfCancellationRequested();
            var key = "nuget-" + id.ToLowerInvariant();
            var page = "https://www.nuget.org/packages/" + id;
            installed.TryGetValue(id, out var local);
            if (local is null)
            {
                result.Add(new AiEngineUpdate(key, id, "nuget.org", "Dependência empacotada",
                    "Indisponível", "Pacote não identificado no manifesto publicado.", page, null, false,
                    null, null, null, "Revisar licença", "Versão instalada desconhecida."));
                continue;
            }
            progress?.Report("Consultando dependência " + id + "...");
            try
            {
                var url = "https://api.nuget.org/v3-flatcontainer/" + id.ToLowerInvariant() + "/index.json";
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Accept.Clear();
                request.Headers.Accept.ParseAdd("application/json");
                using var response = await Http.SendAsync(request, token).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
                var versions = doc.RootElement.GetProperty("versions").EnumerateArray()
                    .Select(item => item.GetString() ?? "")
                    .Where(value => !value.Contains('-') && Version.TryParse(value, out _))
                    .OrderByDescending(value => Version.Parse(value)).ToList();
                if (versions.Count == 0) throw new InvalidDataException("Nenhuma versão estável identificada.");
                var latest = versions[0];
                result.Add(new AiEngineUpdate(key, id, "nuget.org", "Dependência empacotada", latest,
                    "Instalada: " + local + " | Estável publicada: " + latest,
                    page + "/" + latest, null, false, null, null, null, "Revisar licença e compatibilidade",
                    "Atualização exige recompilar, testar e publicar o Lyravoxen; não substituir DLLs.", InstalledVersion: local));
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or InvalidDataException or KeyNotFoundException)
            {
                result.Add(new AiEngineUpdate(key, id, "nuget.org", "Dependência empacotada",
                    "Indisponível", "Consulta NuGet indisponível.", page, null, false, null, null, null,
                    "Revisar licença", "Nenhum componente foi alterado.", InstalledVersion: local));
            }
        }
        return result;
    }

    private static async Task<AiEngineUpdate> CheckHuggingFaceModelAsync(AiEngineSource model, CancellationToken token, bool metadataOnly)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://huggingface.co/api/models/" + model.Repository);
        request.Headers.Accept.Clear();
        request.Headers.Accept.ParseAdd("application/json");
        using var response = await Http.SendAsync(request, token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        var root = doc.RootElement;
        var sha = GetString(root, "sha") ?? "unknown";
        var modified = DateTimeOffset.TryParse(GetString(root, "lastModified"), out var date) ? date : (DateTimeOffset?)null;
        var license = model.LicenseReview;
        if (root.TryGetProperty("cardData", out var card) && card.ValueKind == JsonValueKind.Object)
        {
            var declaredLicense = GetString(card, "license");
            if (!string.IsNullOrWhiteSpace(declaredLicense)) license += " | model card: " + declaredLicense;
        }
        if (!IsValidGitCommitSha(sha))
            throw new InvalidDataException("O Hugging Face não retornou um commit SHA imutável válido.");

        if (metadataOnly)
            return new AiEngineUpdate(model.Id, model.Name, model.Repository, model.Purpose, sha[..12],
                "Revisão upstream identificada; abra a pesquisa manual para inspecionar a árvore e os digests.",
                "https://huggingface.co/" + model.Repository + "/tree/" + sha, modified, false,
                null, null, null, license, "Somente metadados; nenhum arquivo foi baixado.");

        var initialTreeUri = new Uri("https://huggingface.co/api/models/" + model.Repository +
            "/tree/" + sha + "?recursive=true&expand=true");
        var pageJson = await FetchHuggingFaceTreePagesAsync(Http, initialTreeUri, token).ConfigureAwait(false);

        var files = ParseHuggingFaceTreePages(pageJson);
        var verified = files.Count(file => file.HasVerifiedLfsDigest);
        long totalBytes = 0;
        try
        {
            foreach (var file in files) totalBytes = checked(totalBytes + file.Size);
        }
        catch (OverflowException ex)
        {
            throw new InvalidDataException("A soma dos tamanhos do snapshot excedeu o limite Int64.", ex);
        }
        var shortSha = sha[..12];
        return new AiEngineUpdate(model.Id, model.Name, model.Repository, model.Purpose, shortSha,
            "Snapshot imutável; " + files.Count + " arquivo(s), " + verified + " com SHA-256 LFS verificado; " +
            totalBytes + " bytes declarados.",
            "https://huggingface.co/" + model.Repository + "/tree/" + sha, modified, false,
            null, null, null, license,
            verified == files.Count && files.Count > 0
                ? "Árvore imutável completa inspecionada em " + pageJson.Count + " página(s). Cada arquivo LFS possui digest SHA-256; pesos continuam sem download automático."
                : "Árvore imutável completa inspecionada em " + pageJson.Count + " página(s). Arquivos sem digest LFS SHA-256 permanecem inelegíveis para download/instalação automática.",
            files);
    }

    public static async Task<IReadOnlyList<string>> FetchHuggingFaceTreePagesAsync(
        HttpClient client, Uri firstPage, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(firstPage);
        if (!IsHuggingFaceTreePageUri(firstPage))
            throw new InvalidDataException("A URI inicial não pertence ao endpoint HTTPS de árvore do Hugging Face.");

        var pageUri = firstPage;
        var visitedPages = new HashSet<string>(StringComparer.Ordinal);
        var pageJson = new List<string>();
        const int maximumTreePages = 1000;
        while (true)
        {
            token.ThrowIfCancellationRequested();
            if (pageJson.Count >= maximumTreePages)
                throw new InvalidDataException("O snapshot Hugging Face excedeu o limite seguro de páginas.");
            if (!visitedPages.Add(pageUri.AbsoluteUri))
                throw new InvalidDataException("A paginação da árvore Hugging Face repetiu uma página.");

            using var request = new HttpRequestMessage(HttpMethod.Get, pageUri);
            request.Headers.Accept.Clear();
            request.Headers.Accept.ParseAdd("application/json");
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var effectiveUri = response.RequestMessage?.RequestUri;
            if (effectiveUri is null || !IsHuggingFaceTreePageUri(effectiveUri) ||
                !string.Equals(effectiveUri.AbsolutePath, pageUri.AbsolutePath, StringComparison.Ordinal) ||
                !string.Equals(effectiveUri.Query, pageUri.Query, StringComparison.Ordinal))
                throw new InvalidDataException("A resposta da árvore Hugging Face veio de redirecionamento/rota inesperada.");

            pageJson.Add(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            var linkHeader = response.Headers.TryGetValues("Link", out var linkValues)
                ? string.Join(", ", linkValues)
                : null;
            var nextPage = GetNextHuggingFaceTreePageUri(linkHeader, pageUri);
            if (nextPage is null) return pageJson;
            pageUri = nextPage;
        }
    }

    private static bool IsHuggingFaceTreePageUri(Uri uri) =>
        string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(uri.Host, "huggingface.co", StringComparison.OrdinalIgnoreCase) &&
        uri.Port == 443 && string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Fragment) &&
        uri.AbsolutePath.StartsWith("/api/models/", StringComparison.Ordinal) &&
        uri.AbsolutePath.Contains("/tree/", StringComparison.Ordinal);

    public static bool IsValidGitCommitSha(string? value) =>
        value is { Length: 40 } && value.All(Uri.IsHexDigit);

    public static Uri? GetNextHuggingFaceTreePageUri(string? linkHeader, Uri currentPage)
    {
        if (!IsHuggingFaceTreePageUri(currentPage))
            throw new InvalidDataException("A página atual não pertence ao endpoint HTTPS de árvore do Hugging Face.");
        if (string.IsNullOrWhiteSpace(linkHeader)) return null;
        Uri? next = null;
        foreach (System.Text.RegularExpressions.Match match in
                 System.Text.RegularExpressions.Regex.Matches(linkHeader, @"<(?<url>[^>]+)>(?<parameters>[^,]*)"))
        {
            var parameters = match.Groups["parameters"].Value;
            if (!System.Text.RegularExpressions.Regex.IsMatch(parameters,
                    @"\brel\s*=\s*""?next""?", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                continue;
            if (next is not null)
                throw new InvalidDataException("O cabeçalho Link contém mais de uma página seguinte.");

            var target = match.Groups["url"].Value;
            if (!Uri.TryCreate(currentPage, target, out var candidate) ||
                !string.Equals(candidate.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(candidate.Host, currentPage.Host, StringComparison.OrdinalIgnoreCase) ||
                candidate.Port != 443 ||
                !string.Equals(candidate.AbsolutePath, currentPage.AbsolutePath, StringComparison.Ordinal) ||
                !string.IsNullOrEmpty(candidate.Fragment))
                throw new InvalidDataException("O cabeçalho Link apontou para uma origem ou rota inesperada.");
            next = candidate;
        }

        if (next is null && System.Text.RegularExpressions.Regex.IsMatch(linkHeader,
                @"\brel\s*=\s*""?next""?", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            throw new InvalidDataException("O cabeçalho Link contém uma referência next malformada.");
        return next;
    }

    public static IReadOnlyList<HuggingFaceModelFile> ParseHuggingFaceTreePages(IEnumerable<string> pages)
    {
        ArgumentNullException.ThrowIfNull(pages);
        var files = new List<HuggingFaceModelFile>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var page in pages)
        {
            foreach (var file in ParseHuggingFaceTree(page))
            {
                if (!seen.Add(file.Path))
                    throw new InvalidDataException("A árvore paginada contém caminho duplicado: " + file.Path);
                files.Add(file);
            }
        }
        return files;
    }

    public static IReadOnlyList<HuggingFaceModelFile> ParseHuggingFaceTree(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Árvore Hugging Face inválida.");
        var files = new List<HuggingFaceModelFile>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("A árvore contém uma entrada que não é objeto.");
            if (!string.Equals(GetString(item, "type"), "file", StringComparison.OrdinalIgnoreCase)) continue;
            var path = GetString(item, "path");
            if (string.IsNullOrWhiteSpace(path) || path.StartsWith("/", StringComparison.Ordinal) ||
                path.Contains('\\') || path.Split('/').Any(part => part is "" or "." or "..") ||
                path.Any(char.IsControl) || !seen.Add(path))
                throw new InvalidDataException("A árvore contém caminho de arquivo inválido ou duplicado.");
            if (!item.TryGetProperty("size", out var sizeElement) ||
                !sizeElement.TryGetInt64(out var size) || size < 0)
                throw new InvalidDataException("Tamanho de arquivo ausente ou inválido: " + path);

            var gitOid = GetString(item, "oid");
            string? lfsSha256 = null;
            if (item.TryGetProperty("lfs", out var lfs) && lfs.ValueKind == JsonValueKind.Object)
            {
                var lfsOid = GetString(lfs, "oid");
                var rawSha256 = GetString(lfs, "sha256");
                string? oidSha256 = null;
                string? fieldSha256 = null;
                if (!string.IsNullOrWhiteSpace(lfsOid))
                {
                    if (!lfsOid.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) ||
                        !IsValidSha256(lfsOid[7..]))
                        throw new InvalidDataException("Digest LFS OID SHA-256 inválido: " + path);
                    oidSha256 = lfsOid[7..].ToLowerInvariant();
                }
                if (!string.IsNullOrWhiteSpace(rawSha256))
                {
                    var digest = rawSha256.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
                        ? rawSha256[7..]
                        : rawSha256;
                    if (!IsValidSha256(digest))
                        throw new InvalidDataException("Campo LFS sha256 inválido: " + path);
                    fieldSha256 = digest.ToLowerInvariant();
                }
                if (oidSha256 is not null && fieldSha256 is not null &&
                    !string.Equals(oidSha256, fieldSha256, StringComparison.Ordinal))
                    throw new InvalidDataException("Os campos LFS oid e sha256 divergem: " + path);
                if (lfs.TryGetProperty("size", out var lfsSizeElement) &&
                    (!lfsSizeElement.TryGetInt64(out var lfsSize) || lfsSize < 0 || lfsSize != size))
                    throw new InvalidDataException("Tamanho LFS diverge do tamanho do arquivo: " + path);
                lfsSha256 = oidSha256 ?? fieldSha256;
            }
            files.Add(new HuggingFaceModelFile(path, size, lfsSha256, gitOid, lfsSha256 is not null));
        }
        return files;
    }

    private static async Task<AiEngineUpdate> CheckOneAsync(AiEngineSource source, CancellationToken token)
    {
        var releaseUrl = "https://api.github.com/repos/" + source.Repository + "/releases/latest";
        using var releaseResponse = await Http.GetAsync(releaseUrl, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
        if (releaseResponse.IsSuccessStatusCode)
        {
            using var doc = JsonDocument.Parse(await releaseResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            var root = doc.RootElement;
            var tag = GetString(root, "tag_name");
            if (string.IsNullOrWhiteSpace(tag))
                throw new InvalidDataException("Release sem versão identificada.");
            var page = GetString(root, "html_url") ?? "https://github.com/" + source.Repository + "/releases";
            var published = DateTimeOffset.TryParse(GetString(root, "published_at"), out var date) ? date : (DateTimeOffset?)null;
            string? assetName = null, assetUrl = null, digest = null;
            if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            {
                foreach (var asset in assets.EnumerateArray())
                {
                    var candidateUrl = GetString(asset, "browser_download_url");
                    if (string.IsNullOrWhiteSpace(candidateUrl)) continue;
                    assetName = GetString(asset, "name");
                    assetUrl = candidateUrl;
                    digest = GetString(asset, "digest");
                    if (!string.IsNullOrWhiteSpace(digest)) break;
                }
            }
            var sha = digest?.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) == true ? digest[7..] : null;
            var releaseNotes = GetString(root, "body");
            var summary = GetString(root, "name") ?? "Nova versão publicada";
            if (!string.IsNullOrWhiteSpace(releaseNotes))
                summary += Environment.NewLine + (releaseNotes.Length > 1600 ? releaseNotes[..1600] + "…" : releaseNotes);
            return new AiEngineUpdate(source.Id, source.Name, source.Repository, source.Purpose, tag,
                summary, page, published, true,
                assetName, assetUrl, sha, source.LicenseReview,
                sha is null ? "Versão encontrada; sem digest SHA-256 verificável para download automático." :
                    "Versão encontrada; artefato com SHA-256 disponível para preparação verificada.");
        }

        if (releaseResponse.StatusCode is not (HttpStatusCode.NotFound or HttpStatusCode.NoContent))
            releaseResponse.EnsureSuccessStatusCode();

        var branchUrl = "https://api.github.com/repos/" + source.Repository;
        using var repoResponse = await Http.GetAsync(branchUrl, token).ConfigureAwait(false);
        repoResponse.EnsureSuccessStatusCode();
        using var repoDoc = JsonDocument.Parse(await repoResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        var branch = GetString(repoDoc.RootElement, "default_branch") ?? "main";
        var commitUrl = "https://api.github.com/repos/" + source.Repository + "/commits/" + Uri.EscapeDataString(branch);
        using var commitResponse = await Http.GetAsync(commitUrl, token).ConfigureAwait(false);
        commitResponse.EnsureSuccessStatusCode();
        using var commitDoc = JsonDocument.Parse(await commitResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        var commit = commitDoc.RootElement;
        var shaCommit = GetString(commit, "sha") ?? "unknown";
        if (!IsValidGitCommitSha(shaCommit))
            throw new InvalidDataException("O GitHub não retornou um SHA de commit válido.");
        var message = commit.TryGetProperty("commit", out var commitData) ? GetString(commitData, "message") ?? "Atualização do repositório" : "Atualização do repositório";
        var commitDate = commit.TryGetProperty("commit", out commitData) && commitData.TryGetProperty("committer", out var committer) &&
                         DateTimeOffset.TryParse(GetString(committer, "date"), out var parsed) ? parsed : (DateTimeOffset?)null;
        var commitPage = "https://github.com/" + source.Repository + "/commit/" + shaCommit;
        return new AiEngineUpdate(source.Id, source.Name, source.Repository, source.Purpose, shaCommit[..Math.Min(12, shaCommit.Length)],
            message, commitPage, commitDate, false, null, null, null, source.LicenseReview,
            "Último commit consultado; não é pacote instalável. Exige build, revisão e testes antes de upgrade.");
    }

    public static bool IsValidSha256(string? value) =>
        value is { Length: 64 } && value.All(ch =>
            ch is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');

    public static string GetSafeAssetFileName(string? assetName)
    {
        if (string.IsNullOrWhiteSpace(assetName) || assetName is "." or ".." ||
            assetName != Path.GetFileName(assetName) ||
            assetName.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch is '.' or '-' or '_')))
            throw new InvalidDataException("Nome de artefato inválido ou fora do padrão permitido.");
        return assetName;
    }

    public async Task<string> DownloadVerifiedAssetAsync(AiEngineUpdate update, string stagingDirectory,
        IProgress<long>? bytesProgress = null, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(update);
        if (update.AssetName is null || update.Sha256 is null || !IsValidSha256(update.Sha256))
            throw new InvalidOperationException("Este motor não publicou um artefato com SHA-256 verificável.");
        var lockKey = Path.Combine(Path.GetFullPath(stagingDirectory), GetSafeAssetFileName(update.AssetName) + "." + update.Sha256.ToLowerInvariant()[..12]);
        var gate = DownloadLocks.GetOrAdd(lockKey, static _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            return await DownloadVerifiedAssetCoreAsync(update, stagingDirectory, bytesProgress, token).ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<string> DownloadVerifiedAssetCoreAsync(AiEngineUpdate update, string stagingDirectory,
        IProgress<long>? bytesProgress, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(update);
        if (update.AssetUrl is null || update.Sha256 is null || update.AssetName is null || !IsValidSha256(update.Sha256))
            throw new InvalidOperationException("Este motor não publicou um artefato com SHA-256 verificável.");
        if (!Uri.TryCreate(update.AssetUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !(uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Origem do artefato fora da lista permitida.");
        var safeName = GetSafeAssetFileName(update.AssetName);
        Directory.CreateDirectory(stagingDirectory);
        var expectedHash = update.Sha256.ToLowerInvariant();
        var completed = Path.Combine(stagingDirectory, safeName + "." + expectedHash[..12]);
        if (File.Exists(completed))
        {
            await using var existing = new FileStream(completed, FileMode.Open, FileAccess.Read, FileShare.Read,
                1024 * 128, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var existingHash = Convert.ToHexString(await SHA256.HashDataAsync(existing, token).ConfigureAwait(false)).ToLowerInvariant();
            if (!string.Equals(existingHash, expectedHash, StringComparison.Ordinal))
                throw new InvalidDataException("O arquivo de staging existente não corresponde ao digest esperado.");
            return completed;
        }
        var temporary = Path.Combine(stagingDirectory, safeName + "." + Guid.NewGuid().ToString("N") + ".partial");
        try
        {
            using var response = await _downloadHttp.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength is > 2_147_483_648)
                throw new InvalidOperationException("Artefato excede o limite de 2 GiB desta preparação.");
            await using (var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false))
            await using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1024 * 128, true))
            {
                var buffer = new byte[1024 * 128];
                long total = 0;
                int read;
                while ((read = await input.ReadAsync(buffer, token).ConfigureAwait(false)) > 0)
                {
                    total += read;
                    if (total > 2_147_483_648) throw new InvalidOperationException("Download excedeu o limite de 2 GiB.");
                    await output.WriteAsync(buffer.AsMemory(0, read), token).ConfigureAwait(false);
                    bytesProgress?.Report(total);
                }
                await output.FlushAsync(token).ConfigureAwait(false);
            }
            string actual;
            await using (var verify = File.OpenRead(temporary))
            {
                actual = Convert.ToHexString(await SHA256.HashDataAsync(verify, token).ConfigureAwait(false)).ToLowerInvariant();
            }
            if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actual), Convert.FromHexString(expectedHash)))
                throw new InvalidDataException("SHA-256 não confere. O artefato foi descartado.");
            token.ThrowIfCancellationRequested();
            try
            {
                File.Move(temporary, completed, overwrite: false);
            }
            catch (IOException) when (File.Exists(completed))
            {
                await using var raced = new FileStream(completed, FileMode.Open, FileAccess.Read, FileShare.Read,
                    1024 * 128, FileOptions.Asynchronous | FileOptions.SequentialScan);
                var racedHash = Convert.ToHexString(await SHA256.HashDataAsync(raced, token).ConfigureAwait(false)).ToLowerInvariant();
                if (!string.Equals(racedHash, expectedHash, StringComparison.Ordinal)) throw;
            }
            return completed;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); } catch (IOException) { }
        }
    }
    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
