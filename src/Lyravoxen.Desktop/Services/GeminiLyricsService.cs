using System.Net.Http;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal sealed record GeminiTimedLine(int Index, string Text, double Seconds, double Confidence);
internal sealed record GeminiPlaybackCandidate(string PlaybackVideoId, string SungVideoId, string Model,
    IReadOnlyList<LyricCue> Cues, string State, string ReviewReason, DateTime CreatedUtc);

/// <summary>Builds timing candidates from a sung reference video to an instrumental playback. Its own output is never independent validation.</summary>
internal sealed class GeminiLyricsService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(4) };
    private readonly string _key;
    private readonly string _model;
    public GeminiLyricsService(string key, string model) { _key = key; _model = model; }

    public static async Task<string> FindAvailableFlashModelAsync(string key, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://generativelanguage.googleapis.com/v1beta/models");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", key);
        using var response = await Http.SendAsync(request, token);
        var body = await response.Content.ReadAsStringAsync(token);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Falha ao listar modelos Gemini (HTTP " + (int)response.StatusCode + ").");
        using var json = JsonDocument.Parse(body);
        if (!json.RootElement.TryGetProperty("models", out var models) || models.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("A resposta Gemini não contém modelos.");
        var name = models.EnumerateArray()
            .Where(item => item.TryGetProperty("supportedGenerationMethods", out var methods) &&
                methods.ValueKind == JsonValueKind.Array &&
                methods.EnumerateArray().Any(method => method.GetString() == "generateContent"))
            .Select(item => item.TryGetProperty("name", out var value) ? value.GetString() ?? "" : "")
            .Where(value => value.Length > 0)
            .Select(value => value.StartsWith("models/", StringComparison.Ordinal) ? value[7..] : value)
            .FirstOrDefault(value => value.Contains("flash", StringComparison.OrdinalIgnoreCase));
        return string.IsNullOrWhiteSpace(name)
            ? throw new InvalidOperationException("Nenhum modelo Flash com generateContent disponível para esta chave.")
            : name;
    }

    public async Task<GeminiPlaybackCandidate> AlignPlaybackAsync(string playbackId, string playbackUrl,
        string sungId, string sungUrl, string track, string artist, IReadOnlyList<string> lyricLines,
        IReadOnlyList<LyricCue> independentPlaybackReference, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(playbackId) || string.IsNullOrWhiteSpace(sungId) ||
            playbackId == sungId || string.IsNullOrWhiteSpace(playbackUrl) || string.IsNullOrWhiteSpace(sungUrl))
            throw new ArgumentException("Dois links válidos e diferentes são necessários.");
        var lines = lyricLines.Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => Regex.Replace(value.Trim(), @"\s+", " ")).ToList();
        if (lines.Count < 2 || lines.Count > 120)
            throw new InvalidOperationException("A letra precisa conter de 2 a 120 linhas.");
        var prompt = new StringBuilder();
        prompt.AppendLine("Compare os dois vídeos: o primeiro é a versão cantada de referência; o segundo é o playback instrumental de destino.");
        prompt.AppendLine("Transfira a ordem e a estrutura musical da versão cantada e encontre o tempo inicial de cada linha da letra no playback.");
        prompt.AppendLine("Os tempos devem ser segundos decimais a partir do início do vídeo de playback, nunca do vídeo cantado.");
        prompt.AppendLine("Preserve texto e ordem; não invente linhas nem tempos. Omita linhas sem correspondência segura.");
        prompt.AppendLine("Responda somente JSON: {\"lines\":[{\"index\":0,\"text\":\"texto exato\",\"seconds\":12.34,\"confidence\":0.95}],\"unresolved\":[1]}");
        prompt.AppendLine("Música: " + track + ". Intérprete: " + artist + ". Letra:");
        for (var i = 0; i < lines.Count; i++) prompt.AppendLine(i.ToString(CultureInfo.InvariantCulture) + ": " + lines[i]);
        var payload = new
        {
            contents = new[] { new { role = "user", parts = new object[] {
                new { text = "VÍDEO 1 — VERSÃO CANTADA (referência):" },
                new { file_data = new { file_uri = sungUrl } },
                new { text = "VÍDEO 2 — PLAYBACK INSTRUMENTAL (destino):" },
                new { file_data = new { file_uri = playbackUrl } },
                new { text = prompt.ToString() }
            }}},
            generationConfig = new { temperature = 0.1, responseMimeType = "application/json", maxOutputTokens = 8192 }
        };
        using var request = new HttpRequestMessage(HttpMethod.Post,
            "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(_model) + ":generateContent");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", _key);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await Http.SendAsync(request, token);
        var body = await response.Content.ReadAsStringAsync(token);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Gemini não analisou os vídeos (HTTP " + (int)response.StatusCode + "). Verifique se são públicos e se o modelo aceita vídeo.");
        using var root = JsonDocument.Parse(body);
        var answer = string.Join("\n", root.RootElement.GetProperty("candidates")[0].GetProperty("content")
            .GetProperty("parts").EnumerateArray().Where(part => part.TryGetProperty("text", out _))
            .Select(part => part.GetProperty("text").GetString() ?? ""));
        var start = answer.IndexOf('{'); var end = answer.LastIndexOf('}');
        if (start < 0 || end <= start) throw new InvalidOperationException("Gemini não devolveu JSON com tempos.");
        using var parsed = JsonDocument.Parse(answer[start..(end + 1)]);
        if (!parsed.RootElement.TryGetProperty("lines", out var resultLines) || resultLines.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("A resposta Gemini não contém 'lines'.");
        var indices = new HashSet<int>();
        var timed = new List<GeminiTimedLine>();
        foreach (var item in resultLines.EnumerateArray())
        {
            if (!item.TryGetProperty("index", out var indexNode) || !indexNode.TryGetInt32(out var index) ||
                index < 0 || index >= lines.Count || !indices.Add(index) ||
                !item.TryGetProperty("seconds", out var secondsNode) || !secondsNode.TryGetDouble(out var seconds) ||
                !double.IsFinite(seconds) || seconds < 0 || seconds > 7200) continue;
            var returnedText = item.TryGetProperty("text", out var textNode) ? textNode.GetString() ?? "" : "";
            if (Normalize(returnedText) != Normalize(lines[index])) continue;
            var confidence = item.TryGetProperty("confidence", out var confidenceNode) &&
                confidenceNode.TryGetDouble(out var c) && double.IsFinite(c) ? Math.Clamp(c, 0, 1) : 0;
            timed.Add(new GeminiTimedLine(index, lines[index], seconds, confidence));
        }
        timed = timed.OrderBy(item => item.Index).ToList();
        for (var i = 1; i < timed.Count; i++)
            if (timed[i].Seconds <= timed[i - 1].Seconds) throw new InvalidOperationException("Os tempos Gemini não estão em ordem crescente.");
        var candidate = timed.Select(item => new LyricCue {
            Seconds = item.Seconds, Text = item.Text, Confidence = item.Confidence,
            NeedsReview = true, IsManual = false
        }).ToList();
        var validation = ValidateIndependent(candidate, independentPlaybackReference);
        var accepted = validation.Ready
            ? candidate.Select(item => new LyricCue { Seconds = item.Seconds, Text = item.Text,
                Confidence = item.Confidence, NeedsReview = false, IsManual = false }).ToList()
            : candidate;
        return new GeminiPlaybackCandidate(playbackId, sungId, _model, accepted,
            validation.Ready ? "Pronta" : "Revisar", validation.Reason, DateTime.UtcNow);
    }

    private static (bool Ready, string Reason) ValidateIndependent(IReadOnlyList<LyricCue> candidate, IReadOnlyList<LyricCue> independent)
    {
        if (candidate.Count < 2) return (false, "Menos de duas linhas receberam tempo.");
        if (candidate.Any(item => item.Confidence is null || item.Confidence < 0.75))
            return (false, "Há linhas com confiança menor que 0,75.");
        if (independent.Count < 2) return (false, "Falta uma segunda fonte temporizada independente.");
        var diffs = new List<double>();
        foreach (var line in candidate)
        {
            var match = independent.Where(source => Normalize(source.Text) == Normalize(line.Text))
                .OrderBy(source => Math.Abs(source.Seconds - line.Seconds)).FirstOrDefault();
            if (match is not null) diffs.Add(Math.Abs(match.Seconds - line.Seconds));
        }
        if (diffs.Count < Math.Max(2, (int)Math.Ceiling(candidate.Count * 0.8)))
            return (false, "As fontes independentes não concordam em linhas suficientes.");
        diffs.Sort();
        var median = diffs.Count % 2 == 0 ? (diffs[diffs.Count/2-1] + diffs[diffs.Count/2]) / 2 : diffs[diffs.Count/2];
        var p95 = diffs[Math.Clamp((int)Math.Ceiling(diffs.Count * 0.95) - 1, 0, diffs.Count - 1)];
        return median <= 1.5 && p95 <= 1.5
            ? (true, "Fontes independentes concordaram: mediana e P95 até 1,5 s.")
            : (false, "Divergência acima de 1,5 s (mediana " + median.ToString("0.00", CultureInfo.InvariantCulture) +
                " s; P95 " + p95.ToString("0.00", CultureInfo.InvariantCulture) + " s).");
    }

    private static string Normalize(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var ch in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                builder.Append(char.ToLowerInvariant(ch));
        return Regex.Replace(builder.ToString(), @"[^a-z0-9]+", "");
    }
}
