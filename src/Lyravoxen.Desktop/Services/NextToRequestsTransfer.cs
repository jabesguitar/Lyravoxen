using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>
/// V438-P33: monta um pedido local a partir da Próxima Música ("Enviar p/ Pedidos"),
/// para que a música possa usar o "Baixar offline" da janela Pedidos.
/// Função pura: não lê nem grava arquivos; quem chama decide salvar a lista.
/// </summary>
internal static class NextToRequestsTransfer
{
    public const string RequesterLabel = "Próxima Música";
    public const string OnlineRequestsUrl = "https://lyravoxen-pedidos.ferkt319.workers.dev/";

    public enum Outcome { Added, Duplicate, Empty }

    public sealed record Result(Outcome Outcome, SongRequest? Request, string Message);

    /// <summary>
    /// Escolhe o link da Próxima Música: a próxima preparada (YouTube), senão a cópia offline
    /// preparada quando ela guarda um link http(s), senão o vídeo aberto no navegador da aba.
    /// </summary>
    public static string ChooseSourceUrl(string? nextVideoUrl, string? nextOfflineUrl, string? browserUrl)
    {
        if (!string.IsNullOrWhiteSpace(nextVideoUrl) && YouTubeLink.TryGetVideoId(nextVideoUrl) is not null)
            return nextVideoUrl.Trim();
        if (IsHttpUrl(nextOfflineUrl)) return nextOfflineUrl!.Trim();
        if (!string.IsNullOrWhiteSpace(browserUrl) && YouTubeLink.TryGetVideoId(browserUrl) is not null)
            return browserUrl.Trim();
        return "";
    }

    private static bool IsHttpUrl(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private static string CleanText(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var text = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(part => new string(part.Where(c => !char.IsControl(c)).ToArray()))
            .Where(part => part.Length > 0));
        return text.Length > max ? text[..max] : text;
    }

    /// <summary>
    /// Cria o pedido preservando o link exato (e, portanto, o VideoId exato, com maiúsculas e minúsculas)
    /// e o título/intérprete informados. Ignora entrada vazia ou sem link válido e não duplica
    /// um pedido que já está na lista (mesmo VideoId exato ou mesmo link).
    /// </summary>
    public static Result Build(string? url, string? title, string? artist, IEnumerable<SongRequest> existing, DateTime now)
    {
        var link = (url ?? "").Trim();
        if (link.Length == 0)
            return new Result(Outcome.Empty, null,
                "Nenhuma música na Próxima Música para enviar a Pedidos. Prepare a próxima ou abra o vídeo na aba.");
        if (!link.Contains("://", StringComparison.Ordinal)) link = "https://" + link;
        if (!IsHttpUrl(link) || !Uri.TryCreate(link, UriKind.Absolute, out var uri) || !uri.Host.Contains('.'))
            return new Result(Outcome.Empty, null,
                "A Próxima Música não tem um link válido para enviar a Pedidos.");

        var videoId = YouTubeLink.TryGetVideoId(link);
        // Guarda o link exatamente como veio (sem normalizar pelo Uri), para manter o VideoId exato.
        var storedUrl = link;
        var list = existing?.ToList() ?? new List<SongRequest>();
        var duplicate = list.FirstOrDefault(r =>
            (videoId is not null && string.Equals(YouTubeLink.TryGetVideoId(r.Url), videoId, StringComparison.Ordinal)) ||
            (videoId is null && string.Equals((r.Url ?? "").Trim(), storedUrl, StringComparison.OrdinalIgnoreCase)) ||
            (videoId is null && string.Equals((r.Url ?? "").Trim(), uri.ToString(), StringComparison.OrdinalIgnoreCase)));
        if (duplicate is not null)
            return new Result(Outcome.Duplicate, duplicate,
                "Esta música já está em Pedidos" +
                (string.IsNullOrWhiteSpace(duplicate.Name) ? "" : ": " + duplicate.Name) +
                ". Use ⬇ Baixar offline no cartão dela.");

        var name = CleanText(title, 80);
        var performer = CleanText(artist, 80);
        var request = new SongRequest
        {
            Id = Guid.NewGuid().ToString("N"),
            Group = RequesterLabel,
            Name = name,
            SubmittedName = name,
            Artist = performer,
            Url = storedUrl,
            ReceivedAt = now
        };
        return new Result(Outcome.Added, request,
            "📥 Enviada para Pedidos: " + (name.Length > 0 ? name : storedUrl) +
            (videoId is null ? "" : " (" + videoId + ")") +
            ". Abra 📥 Pedidos e use ⬇ Baixar offline no cartão dela.");
    }

    /// <summary>Serializa um pedido como a página de pedidos faria (usado só em testes de compatibilidade).</summary>
    internal static string ToRequestJson(string name, string link) =>
        JsonSerializer.Serialize(new { grupo = RequesterLabel, itens = new[] { new { nome = name, link } } });
}
