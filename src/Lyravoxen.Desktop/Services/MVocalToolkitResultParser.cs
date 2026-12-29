using System.IO;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record MVocalToolkitPhonemeCue(string Text, double StartSeconds, double EndSeconds, double? Confidence);

public sealed record MVocalToolkitAlignmentPreview(
    string Engine, string Model, string Version,
    bool ItemOk, bool AudioIdentityMatched, bool LexicallyMatched, bool TimelineValid,
    bool CanReview, bool ProductionGateEnabled, bool NeedsReview,
    IReadOnlyList<WordCue> Words, IReadOnlyList<MVocalToolkitPhonemeCue> Phonemes,
    IReadOnlyList<string> Issues, double? AudioDurationSeconds,
    double? Agreement, double? Confidence, double? Determinacy, double? Monotonicity,
    int SkippedPhonemes);

/// <summary>
/// Parses completed mVocalToolkit jobs into a review-only preview.
/// No production gate or automatic projection is enabled until a human PT-BR singing benchmark is approved.
/// </summary>
public static class MVocalToolkitResultParser
{
    private const int MaximumWords = 10_000;
    private const int MaximumPhonemes = 50_000;

    public static MVocalToolkitAlignmentPreview Parse(
        string rawJson, string expectedAudioPath, string expectedLyrics, double? expectedAudioDurationSeconds = null)
    {
        using var document = JsonDocument.Parse(rawJson);
        var root = document.RootElement;
        var result = GetObject(root, "result");
        var items = GetArray(result, "items");
        if (items.ValueKind != JsonValueKind.Array) items = GetArray(root, "items");
        if (items.ValueKind != JsonValueKind.Array || items.GetArrayLength() != 1)
            throw new InvalidDataException("O resultado mVocalToolkit deve conter exatamente um item de áudio.");

        var item = items[0];
        var issues = new List<string>();
        var itemOk = GetBool(item, "ok");
        if (!itemOk) issues.Add(GetString(item, "error") ?? "O motor mVocalToolkit não concluiu o item.");

        var audioMatches = PathsEqual(GetString(item, "audio"), expectedAudioPath);
        if (!audioMatches) issues.Add("O caminho de áudio retornado não corresponde ao arquivo enviado neste job.");

        var label = GetObject(item, "label");
        var duration = expectedAudioDurationSeconds ?? GetNullableDouble(label, "duration");
        if (duration is null || !double.IsFinite(duration.Value) || duration.Value <= 0)
            issues.Add("A duração do áudio não foi informada ou é inválida.");

        var tiers = GetObject(label, "tiers");
        var words = ParseWords(GetArray(tiers, "words"), duration, issues);
        var phonemes = ParsePhonemes(GetArray(tiers, "phones"), duration, issues);

        var expectedOccurrences = LyricOccurrenceIndexer.Index(expectedLyrics);
        var expectedTokens = expectedOccurrences.Select(x => x.NormalizedText).ToArray();
        var returnedTextTokens = LyricOccurrenceIndexer.Index(GetString(item, "text") ?? "").Select(x => x.NormalizedText).ToArray();
        var returnedWordTokens = LyricOccurrenceIndexer.Index(string.Join(" ", words.Select(x => x.Text)))
            .Select(x => x.NormalizedText).ToArray();
        var lexicalSequenceMatch = expectedTokens.Length > 0 &&
            expectedTokens.SequenceEqual(returnedTextTokens) &&
            expectedTokens.SequenceEqual(returnedWordTokens);
        var occurrenceMappingValid = lexicalSequenceMatch && expectedOccurrences.Count == words.Count;
        var lexicalMatch = lexicalSequenceMatch && occurrenceMappingValid;
        if (!lexicalMatch)
            issues.Add("A letra enviada, o texto retornado e as palavras alinhadas não coincidem em sequência e quantidade de cues.");
        var layer = GetString(item, "layer") ?? GetString(GetObject(item, "data"), "layer") ?? "lead";
        if (string.IsNullOrWhiteSpace(layer)) layer = "lead";
        if (occurrenceMappingValid)
        {
            for (var index = 0; index < words.Count; index++)
            {
                words[index].SectionId = expectedOccurrences[index].SectionId;
                words[index].OccurrenceId = expectedOccurrences[index].OccurrenceId;
                words[index].Layer = layer.Trim();
            }
        }
        foreach (var word in words) word.Confidence = lexicalMatch ? 1.0 : 0.0;

        var wordTimelineValid = words.Count > 0 && WordCueTimelineValidator.IsValid(words);
        var phonemeTimelineValid = IsPhonemeTimelineValid(phonemes, duration);
        var timelineValid = wordTimelineValid && phonemeTimelineValid &&
            duration is not null && double.IsFinite(duration.Value) && duration.Value > 0;
        if (!wordTimelineValid) issues.Add("A camada de palavras está vazia ou contém intervalos inválidos.");
        if (!phonemeTimelineValid) issues.Add("A camada fonética está vazia ou contém intervalos inválidos.");

        var data = GetObject(item, "data");
        var diagnosis = GetObject(data, "diagnosis");
        var engineInfo = GetObject(data, "engine");
        var engine = GetString(result, "engine") ?? GetString(engineInfo, "id") ??
            GetString(engineInfo, "name") ?? GetString(item, "engine") ?? "mVocalToolkit";
        var model = GetString(result, "model") ?? GetString(engineInfo, "model") ??
            GetString(item, "model") ?? GetString(item, "model_id") ?? "n/d";
        var version = GetString(engineInfo, "version") ?? GetString(root, "version") ?? "n/d";
        var agreement = GetNullableDouble(diagnosis, "agreement");
        var confidence = GetNullableDouble(diagnosis, "confidence") ?? GetNullableDouble(label, "confidence");
        var determinacy = GetNullableDouble(diagnosis, "determinacy");
        var monotonicity = GetNullableDouble(diagnosis, "monotonicity");
        var skippedPhonemes = GetNullableInt(diagnosis, "skipped_phonemes") ?? 0;
        if (skippedPhonemes > 0) issues.Add($"O diagnóstico registrou {skippedPhonemes} fonemas ignorados.");
        if (diagnosis.ValueKind != JsonValueKind.Object)
            issues.Add("Diagnóstico acústico estruturado ausente; revisão manual reforçada.");

        var unknownWords = GetArray(item, "unknown_words");
        var unknownWordCount = unknownWords.ValueKind == JsonValueKind.Array ? unknownWords.GetArrayLength() : 0;
        if (unknownWordCount > 0) issues.Add($"O motor sinalizou {unknownWordCount} palavra(s) desconhecida(s).");

        var canReview = itemOk && audioMatches && lexicalMatch && timelineValid &&
            unknownWordCount == 0 && skippedPhonemes == 0;
        return new MVocalToolkitAlignmentPreview(
            engine, model, version, itemOk, audioMatches, lexicalMatch, timelineValid,
            canReview, false, true, words, phonemes, issues, duration,
            agreement, confidence, determinacy, monotonicity, skippedPhonemes);
    }

    private static List<WordCue> ParseWords(JsonElement intervals, double? duration, List<string> issues)
    {
        var words = new List<WordCue>();
        if (intervals.ValueKind != JsonValueKind.Array || intervals.GetArrayLength() > MaximumWords)
        {
            issues.Add("Camada de palavras ausente ou acima do limite de segurança.");
            return words;
        }
        foreach (var interval in intervals.EnumerateArray())
        {
            var text = GetString(interval, "text")?.Trim();
            if (string.IsNullOrWhiteSpace(text)) continue;
            var start = GetNullableDouble(interval, "start");
            var end = GetNullableDouble(interval, "end");
            if (start is null || end is null || !double.IsFinite(start.Value) || !double.IsFinite(end.Value) ||
                start.Value < 0 || end.Value <= start.Value || (duration is not null && end.Value > duration.Value + 0.05))
            {
                issues.Add($"Intervalo inválido na camada de palavras: {text}.");
                continue;
            }
            words.Add(new WordCue
            {
                Text = text, StartSeconds = start.Value, EndSeconds = end.Value,
                Confidence = 0.0,
                AlignmentScore = GetNullableDouble(interval, "confidence")
            });
        }
        return words;
    }

    private static List<MVocalToolkitPhonemeCue> ParsePhonemes(JsonElement intervals, double? duration, List<string> issues)
    {
        var phonemes = new List<MVocalToolkitPhonemeCue>();
        if (intervals.ValueKind != JsonValueKind.Array || intervals.GetArrayLength() > MaximumPhonemes)
        {
            issues.Add("Camada fonética ausente ou acima do limite de segurança.");
            return phonemes;
        }
        foreach (var interval in intervals.EnumerateArray())
        {
            var text = GetString(interval, "text")?.Trim();
            if (string.IsNullOrWhiteSpace(text)) continue;
            var start = GetNullableDouble(interval, "start");
            var end = GetNullableDouble(interval, "end");
            if (start is null || end is null || !double.IsFinite(start.Value) || !double.IsFinite(end.Value) ||
                start.Value < 0 || end.Value <= start.Value || (duration is not null && end.Value > duration.Value + 0.05))
            {
                issues.Add($"Intervalo fonético inválido: {text}.");
                continue;
            }
            phonemes.Add(new MVocalToolkitPhonemeCue(text, start.Value, end.Value,
                GetNullableDouble(interval, "confidence")));
        }
        return phonemes;
    }

    private static bool IsPhonemeTimelineValid(IReadOnlyList<MVocalToolkitPhonemeCue> phonemes, double? duration)
    {
        if (phonemes.Count == 0) return false;
        var previousStart = -1d;
        foreach (var phoneme in phonemes)
        {
            if (phoneme.StartSeconds < previousStart - 0.001 || phoneme.EndSeconds <= phoneme.StartSeconds ||
                (duration is not null && phoneme.EndSeconds > duration.Value + 0.05)) return false;
            previousStart = phoneme.StartSeconds;
        }
        return true;
    }

    private static bool PathsEqual(string? actual, string expected)
    {
        if (string.IsNullOrWhiteSpace(actual) || string.IsNullOrWhiteSpace(expected)) return false;
        try
        {
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return string.Equals(Path.GetFullPath(actual), Path.GetFullPath(expected), comparison);
        }
        catch { return false; }
    }

    private static JsonElement GetObject(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.Object ? value : default;
    private static JsonElement GetArray(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.Array ? value : default;
    private static string? GetString(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    private static bool GetBool(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.True;
    private static double? GetNullableDouble(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number) ? number : null;
    private static int? GetNullableInt(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) &&
           value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : null;
}
