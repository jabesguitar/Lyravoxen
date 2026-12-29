using System.IO;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record TurboLyricsOccurrenceCue(
    int WordIndex,
    int OccurrenceNumber,
    int LineIndex,
    int StanzaIndex,
    int SectionIndex,
    string Text,
    double StartSeconds,
    double EndSeconds,
    double? CtcScore,
    string? SectionLabel = null,
    string Layer = "lead");

public sealed record TurboLyricsAlignmentPreview(
    string Engine,
    string Version,
    bool GatePassed,
    bool LexicallyMatched,
    bool AudioIdentityMatched,
    bool TimelineValid,
    bool CanApply,
    bool NeedsReview,
    IReadOnlyList<WordCue> Words,
    IReadOnlyList<TurboLyricsOccurrenceCue> OccurrenceCues,
    IReadOnlyList<string> Issues,
    double? AudioDurationSeconds,
    double? MeanGateScore);

/// <summary>
/// Parses the turbo-lyrics WhisperX-compatible result into a non-destructive candidate.
/// It never mutates the live timeline and always requires human review.
/// </summary>
public static class TurboLyricsAlignmentParser
{
    private const int MaximumWords = 10_000;
    private const double DurationToleranceSeconds = 0.05;

    public static TurboLyricsAlignmentPreview Parse(
        string json,
        string expectedLyrics,
        string expectedAudioPath,
        double? expectedAudioDurationSeconds = null,
        string? expectedAudioSha256 = null,
        string? expectedLayer = null)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException("Resultado turbo-lyrics vazio.");
        if (string.IsNullOrWhiteSpace(expectedLyrics))
            throw new ArgumentException("A letra de referência é obrigatória.", nameof(expectedLyrics));
        if (string.IsNullOrWhiteSpace(expectedAudioPath) || !Path.IsPathFullyQualified(expectedAudioPath))
            throw new ArgumentException("O caminho do áudio esperado deve ser absoluto.", nameof(expectedAudioPath));

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Resultado turbo-lyrics deve ser um objeto JSON.");

        var issues = new List<string>();
        var engine = GetString(root, "engine");
        var version = GetString(root, "version");
        var returnedAudio = GetString(root, "audio_path");
        var audioPathMatches = PathsEqual(returnedAudio, expectedAudioPath);
        var returnedAudioSha256 = GetString(root, "audio_sha256");
        var audioHashMatches = expectedAudioSha256 is null ||
            (IsSha256(expectedAudioSha256) && IsSha256(returnedAudioSha256) &&
             string.Equals(returnedAudioSha256, expectedAudioSha256, StringComparison.OrdinalIgnoreCase));
        var audioMatches = audioPathMatches && audioHashMatches;
        if (!audioPathMatches)
            issues.Add("A identidade do caminho de áudio retornado não corresponde à gravação selecionada.");
        if (!audioHashMatches)
            issues.Add("O SHA-256 do áudio retornado não corresponde ao arquivo validado antes do alinhamento.");

        var data = GetObject(root, "data");
        var source = GetString(data, "source");
        var alignment = GetString(data, "alignment");
        var referenceModeValid = source == "reference" && alignment == "ctc-reference";
        if (!referenceModeValid)
            issues.Add("O resultado não identifica o fluxo de alinhamento CTC por letra de referência.");

        var gate = GetObject(data, "gate");
        var gatePassed = GetBoolean(gate, "passed");
        if (!gatePassed)
            issues.Add("O gate de qualidade do alinhador não foi aprovado.");

        var duration = expectedAudioDurationSeconds;
        if (duration is null)
        {
            var vad = GetObject(data, "vad");
            duration = GetNullableDouble(vad, "duration_s");
        }
        if (duration is not null && (!double.IsFinite(duration.Value) || duration.Value <= 0))
        {
            issues.Add("A duração do áudio é inválida.");
            duration = null;
        }
        if (duration is null)
            issues.Add("A duração do áudio não foi informada nem pôde ser verificada.");

        var wordsElement = GetArray(root, "words");
        if (wordsElement.ValueKind != JsonValueKind.Array)
            wordsElement = GetArray(data, "words");
        if (wordsElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Resultado turbo-lyrics não contém words[].");
        if (wordsElement.GetArrayLength() is 0 or > MaximumWords)
            throw new InvalidDataException("Quantidade de palavras fora do limite aceito.");

        var words = new List<WordCue>(wordsElement.GetArrayLength());
        foreach (var item in wordsElement.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                issues.Add("Um item de palavra não é um objeto.");
                continue;
            }

            var text = GetString(item, "word");
            var start = GetNullableDouble(item, "start");
            var end = GetNullableDouble(item, "end");
            var score = GetNullableDouble(item, "score");
            if (string.IsNullOrWhiteSpace(text) || start is null || end is null ||
                !double.IsFinite(start.Value) || !double.IsFinite(end.Value) ||
                start.Value < 0 || end.Value <= start.Value)
            {
                issues.Add("Foi encontrado intervalo de palavra vazio ou temporalmente inválido.");
                continue;
            }
            if (score is not null && (!double.IsFinite(score.Value) || score.Value < 0 || score.Value > 1))
            {
                issues.Add("Foi encontrado score CTC fora do intervalo normalizado [0,1].");
                score = null;
            }
            if (duration is not null && end.Value > duration.Value + DurationToleranceSeconds)
                issues.Add("Uma palavra ultrapassa a duração do áudio.");

            words.Add(new WordCue
            {
                Text = text,
                StartSeconds = start.Value,
                EndSeconds = end.Value,
                AlignmentScore = score
            });
        }

        var expectedOccurrences = LyricOccurrenceIndexer.Index(expectedLyrics);
        var expectedTokens = expectedOccurrences.Select(token => token.NormalizedText).ToArray();
        var actualTokens = LyricOccurrenceIndexer.Index(string.Join(" ", words.Select(word => word.Text)))
            .Select(token => token.NormalizedText).ToArray();
        var lexicalMatch = expectedTokens.Length > 0 && expectedTokens.SequenceEqual(actualTokens, StringComparer.Ordinal);
        if (!lexicalMatch)
            issues.Add("A sequência de palavras alinhada não corresponde exatamente à letra de referência.");

        foreach (var word in words)
            word.Confidence = lexicalMatch ? 1.0 : 0.0;

        var occurrenceMappingValid = lexicalMatch && expectedOccurrences.Count == words.Count;
        if (lexicalMatch && !occurrenceMappingValid)
            issues.Add("A quantidade de cues não corresponde às ocorrências lexicais da letra.");
        var layer = !string.IsNullOrWhiteSpace(expectedLayer)
            ? expectedLayer.Trim().ToLowerInvariant()
            : GetString(data, "layer");
        if (string.IsNullOrWhiteSpace(layer)) layer = GetString(root, "layer");
        if (string.IsNullOrWhiteSpace(layer)) layer = "lead";
        layer = layer.Trim().ToLowerInvariant();
        if (layer is not ("lead" or "backing" or "adlib"))
        {
            issues.Add("Camada vocal inválida. Use lead, backing ou adlib.");
            layer = "lead";
        }
        if (occurrenceMappingValid)
        {
            for (var index = 0; index < words.Count; index++)
            {
                words[index].SectionId = expectedOccurrences[index].SectionId;
                words[index].OccurrenceId = expectedOccurrences[index].OccurrenceId;
                words[index].Layer = layer;
            }
        }
        var occurrenceCues = occurrenceMappingValid
            ? expectedOccurrences.Select((occurrence, index) => new TurboLyricsOccurrenceCue(
                occurrence.WordIndex, occurrence.OccurrenceNumber, occurrence.LineIndex,
                occurrence.StanzaIndex, occurrence.SectionIndex, occurrence.Text,
                words[index].StartSeconds, words[index].EndSeconds, words[index].AlignmentScore, occurrence.SectionLabel, words[index].Layer)).ToArray()
            : Array.Empty<TurboLyricsOccurrenceCue>();

        var timelineValid = duration is not null &&
            words.Count == wordsElement.GetArrayLength() &&
            WordCueTimelineValidator.IsValid(words) &&
            words.All(word => word.EndSeconds <= duration.Value + DurationToleranceSeconds);
        if (!timelineValid)
            issues.Add("A timeline contém ordem, sobreposição, duração ou intervalos inválidos.");

        var meanScore = GetNullableDouble(GetObject(gate, "metrics"), "mean_score");
        if (meanScore is not null && (meanScore.Value < 0 || meanScore.Value > 1))
        {
            issues.Add("A média do score CTC está fora do intervalo normalizado [0,1].");
            meanScore = null;
        }
        var canApply = referenceModeValid && gatePassed && lexicalMatch && audioMatches && timelineValid && issues.Count == 0;
        return new TurboLyricsAlignmentPreview(
            string.IsNullOrWhiteSpace(engine) ? "turbo-lyrics" : engine,
            version,
            gatePassed,
            lexicalMatch,
            audioMatches,
            timelineValid,
            canApply,
            true,
            words,
            occurrenceCues,
            issues,
            duration,
            meanScore);
    }

    private static bool IsSha256(string value) =>
        value.Length == 64 && value.All(Uri.IsHexDigit);

    private static bool PathsEqual(string actual, string expected)
    {
        if (string.IsNullOrWhiteSpace(actual)) return false;
        try
        {
            return string.Equals(
                Path.GetFullPath(actual),
                Path.GetFullPath(expected),
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        catch { return false; }
    }

    private static JsonElement GetObject(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.Object ? value : default;

    private static JsonElement GetArray(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.Array ? value : default;

    private static string GetString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";

    private static bool GetBoolean(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.True;

    private static double? GetNullableDouble(JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Object ||
            !element.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.Number ||
            !value.TryGetDouble(out var number))
            return null;
        return number;
    }
}
