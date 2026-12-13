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

/// <summary>Builds timing candidates from two independent single-video analyses. Its own output is never independent validation.</summary>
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
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Falha ao listar modelos Gemini (HTTP " +
                (int)response.StatusCode + "): " + ReadGeminiError(body));
        using var json = JsonDocument.Parse(body);
        if (!json.RootElement.TryGetProperty("models", out var models) || models.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("A resposta Gemini não contém modelos.");
        var available = models.EnumerateArray()
            .Where(item => item.TryGetProperty("supportedGenerationMethods", out var methods) &&
                methods.ValueKind == JsonValueKind.Array &&
                methods.EnumerateArray().Any(method => method.GetString() == "generateContent"))
            .Select(item => item.TryGetProperty("name", out var value) ? value.GetString() ?? "" : "")
            .Where(value => value.Length > 0)
            .Select(value => value.StartsWith("models/", StringComparison.Ordinal) ? value[7..] : value)
            .ToArray();
        return GeminiVideoModelSelectionPolicy.Select(available)
            ?? throw new InvalidOperationException("Nenhum modelo Gemini Flash compatível com generateContent disponível para esta chave.");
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

        // Gemini video understanding accepts one YouTube video per request. Analyze the sung
        // reference first, then the instrumental playback in a second independent request.
        var sungPrompt = BuildPrompt(track, artist, lines,
            "Analise somente este vídeo cantado. Encontre o início aproximado de cada linha da letra, em segundos desde o início deste vídeo. " +
            "Preserve a ordem, omita linhas sem evidência audível e devolva somente JSON com lines: " +
            "[{index:0,text:\"texto exato\",seconds:12.34,confidence:0.8}].");
        var sungEvidence = await AnalyzeSingleVideoAsync(sungUrl, sungPrompt, lines, token);
        if (sungEvidence.Count < 2)
            throw new InvalidOperationException("A referência cantada não forneceu pelo menos duas linhas temporizadas; nenhum tempo foi transferido.");

        var reference = string.Join("\n", sungEvidence.Select(item =>
            item.Index.ToString(CultureInfo.InvariantCulture) + ": " +
            item.Seconds.ToString("0.00", CultureInfo.InvariantCulture) + " s — " + item.Text));
        var playbackPrompt = BuildPrompt(track, artist, lines,
            "Analise somente este vídeo de playback instrumental. Use a sequência abaixo, extraída separadamente da versão cantada, " +
            "apenas como guia estrutural. Localize novamente cada linha no playback pela estrutura musical, entradas, pausas e seções; " +
            "NÃO copie os segundos da referência. Todos os tempos devem ser segundos desde o início deste vídeo instrumental. " +
            "Omita correspondências incertas. Referência cantada (tempos pertencem a outro vídeo):\n" + reference +
            "\nResponda somente JSON com lines:[{index:0,text:\"texto exato\",seconds:12.34,confidence:0.8}].");
        var timed = await AnalyzeSingleVideoAsync(playbackUrl, playbackPrompt, lines, token);
        var candidate = timed.Select(item => new LyricCue {
            Seconds = item.Seconds, Text = item.Text, Confidence = item.Confidence,
            NeedsReview = true, IsManual = false
        }).ToList();
        var validation = ValidateIndependent(candidate, independentPlaybackReference);
        var result = validation.Ready
            ? candidate.Select(item => new LyricCue { Seconds = item.Seconds, Text = item.Text,
                Confidence = item.Confidence, NeedsReview = false, IsManual = false }).ToList()
            : candidate;
        return new GeminiPlaybackCandidate(playbackId, sungId, _model, result,
            validation.Ready ? "Pronta" : "Revisar", validation.Reason, DateTime.UtcNow);
    }

    private async Task<IReadOnlyList<GeminiTimedLine>> AnalyzeSingleVideoAsync(
        string videoUrl, string prompt, IReadOnlyList<string> expectedLines, CancellationToken token)
    {
        var payload = new
        {
            contents = new[] { new { role = "user", parts = GeminiSingleVideoRequestPolicy.CreateParts(videoUrl, prompt) } },
            generationConfig = new { temperature = 0.1, responseMimeType = "application/json", maxOutputTokens = 8192 }
        };
        using var request = new HttpRequestMessage(HttpMethod.Post,
            "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(_model) + ":generateContent");
        request.Headers.TryAddWithoutValidation("x-goog-api-key", _key);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await Http.SendAsync(request, token);
        var body = await response.Content.ReadAsStringAsync(token);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Gemini não analisou um dos vídeos (HTTP " + (int)response.StatusCode + "). Verifique se o vídeo é público e se o modelo aceita vídeo.");
        using var root = JsonDocument.Parse(body);
        if (!root.RootElement.TryGetProperty("candidates", out var candidates) ||
            candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0)
        {
            var blockReason = root.RootElement.TryGetProperty("promptFeedback", out var feedback) &&
                feedback.TryGetProperty("blockReason", out var reason) ? reason.ToString() : "";
            throw new InvalidOperationException("Gemini não retornou candidatos para a análise do vídeo." +
                (string.IsNullOrWhiteSpace(blockReason) ? "" : " Motivo: " + blockReason) + " " +
                ReadGeminiError(body));
        }
        var candidate = candidates[0];
        if (!candidate.TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts) || parts.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("Gemini retornou candidato sem partes de conteúdo. " + ReadGeminiError(body));
        var answer = string.Join("\n", parts.EnumerateArray()
            .Where(part => part.TryGetProperty("text", out _))
            .Select(part => part.GetProperty("text").GetString() ?? ""));
        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidOperationException("Gemini não retornou texto para a análise do vídeo. " + ReadGeminiError(body));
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
                index < 0 || index >= expectedLines.Count || !indices.Add(index) ||
                !item.TryGetProperty("seconds", out var secondsNode) || !secondsNode.TryGetDouble(out var seconds) ||
                !double.IsFinite(seconds) || seconds < 0 || seconds > 7200) continue;
            var returnedText = item.TryGetProperty("text", out var textNode) ? textNode.GetString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(returnedText) || returnedText.Length > 500 || Normalize(returnedText) != Normalize(expectedLines[index])) continue;
            var confidence = item.TryGetProperty("confidence", out var confidenceNode) &&
                confidenceNode.TryGetDouble(out var c) && double.IsFinite(c) ? Math.Clamp(c, 0, 1) : 0;
            timed.Add(new GeminiTimedLine(index, returnedText.Trim(), seconds, confidence));
        }
        timed = timed.OrderBy(item => item.Index).ToList();
        for (var i = 1; i < timed.Count; i++)
            if (timed[i].Seconds <= timed[i - 1].Seconds)
                throw new InvalidOperationException("Os tempos Gemini não estão em ordem crescente.");
        return timed;
    }

    private static string ReadGeminiError(string body)
    {
        try
        {
            using var json = JsonDocument.Parse(body);
            if (json.RootElement.TryGetProperty("error", out var error) &&
                error.TryGetProperty("message", out var message))
                return message.GetString() ?? "O Google não forneceu detalhes adicionais.";
        }
        catch (JsonException) { }
        return "O Google não forneceu detalhes adicionais.";
    }

    private static string BuildPrompt(string track, string artist, IReadOnlyList<string> lines, string instruction)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine(instruction);
        prompt.AppendLine("Música: " + track + ". Intérprete: " + artist + ". Letra:");
        for (var i = 0; i < lines.Count; i++)
            prompt.AppendLine(i.ToString(CultureInfo.InvariantCulture) + ": " + lines[i]);
        return prompt.ToString();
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
