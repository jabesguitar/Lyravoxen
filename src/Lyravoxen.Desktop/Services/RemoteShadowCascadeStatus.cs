using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

// V438-P8: one entry-point line of the read-only shadow cascade status shown by the Remote Control.
// Informational only. Projection and voice authority are constant false.
internal sealed record RemoteShadowCascadeEntry(
    [property: JsonPropertyName("entryPoint")] string EntryPoint,
    [property: JsonPropertyName("entryLabel")] string EntryLabel,
    [property: JsonPropertyName("evaluated")] bool Evaluated,
    [property: JsonPropertyName("videoId")] string? VideoId,
    [property: JsonPropertyName("scenario")] string Scenario,
    [property: JsonPropertyName("scenarioLabel")] string ScenarioLabel,
    [property: JsonPropertyName("confidenceBand")] string ConfidenceBand,
    [property: JsonPropertyName("confidenceScore")] double ConfidenceScore,
    [property: JsonPropertyName("detectedSemitoneShift")] int? DetectedSemitoneShift,
    [property: JsonPropertyName("blocks")] IReadOnlyList<string> Blocks,
    [property: JsonPropertyName("diagnosticReason")] string DiagnosticReason,
    [property: JsonPropertyName("cacheFound")] bool CacheFound,
    [property: JsonPropertyName("evaluatedAtUtc")] string? EvaluatedAtUtc,
    [property: JsonPropertyName("operatorHint")] string OperatorHint = "",
    // V438-P29: where the lyric came from ("preparation_cache",
    // "letras_permanentes_somente_leitura" or "nenhuma"). Informational only.
    [property: JsonPropertyName("lyricSource")] string LyricSource = "nenhuma")
{
    [JsonPropertyName("projectionAuthority")] public bool ProjectionAuthority => false;
    [JsonPropertyName("voiceAuthority")] public bool VoiceAuthority => false;
}

internal sealed record RemoteShadowCascadePayload(
    [property: JsonPropertyName("readOnly")] bool ReadOnly,
    [property: JsonPropertyName("shadowMode")] bool ShadowMode,
    [property: JsonPropertyName("mode")] string Mode,
    [property: JsonPropertyName("hasEvaluation")] bool HasEvaluation,
    [property: JsonPropertyName("latest")] RemoteShadowCascadeEntry? Latest,
    [property: JsonPropertyName("entries")] IReadOnlyList<RemoteShadowCascadeEntry> Entries,
    [property: JsonPropertyName("summary")] string Summary,
    [property: JsonPropertyName("operatorHint")] string OperatorHint = "",
    [property: JsonPropertyName("recentHistory")] IReadOnlyList<RemoteShadowCascadeEntry>? RecentHistory = null,
    [property: JsonPropertyName("recentHistoryLimit")] int RecentHistoryLimit = SyncCascadeShadowTracker.RecentHistoryVideoLimit)
{
    [JsonPropertyName("projectionAuthority")] public bool ProjectionAuthority => false;
    [JsonPropertyName("voiceAuthority")] public bool VoiceAuthority => false;
}

// V438-P8: builds the read-only Remote Control payload from the V438-P7 shadow tracker.
// Reads in-memory snapshots only (never touches the disk or the library), never throws, and
// never changes the player, the projection or R1/R2. No song, artist or VideoId is special-cased.
internal static class RemoteShadowCascadeStatus
{
    internal const string Command = "cascadeshadow";
    internal const string Mode = "diagnostico_em_sombra";
    internal const string NotEvaluated = "not_evaluated";

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = false };

    internal static string BuildJson()
    {
        try
        {
            return JsonSerializer.Serialize(Build(), Options);
        }
        catch
        {
            return JsonSerializer.Serialize(Empty(), Options);
        }
    }

    internal static RemoteShadowCascadePayload Build()
    {
        try
        {
            var byEntry = SyncCascadeShadowTracker.ReadOnlySnapshotByEntryPoint();
            var latest = SyncCascadeShadowTracker.Latest;
            var entries = SyncCascadeShadowTracker.KnownEntryPoints
                .Select(entry => byEntry.TryGetValue(entry, out var snap) ? FromSnapshot(snap) : NotEvaluatedEntry(entry))
                .ToArray();
            var latestEntry = latest is null ? null : FromSnapshot(latest);
            var history = CollapseHistoryByVideo(SyncCascadeShadowTracker.ReadOnlyRecentHistory()).Select(FromSnapshot).ToArray();
            var hint = BuildOperatorHint(entries, history);
            return new RemoteShadowCascadePayload(true, true, Mode, latestEntry is not null, latestEntry, entries,
                BuildSummary(entries, history, hint), hint, history, SyncCascadeShadowTracker.RecentHistoryVideoLimit);
        }
        catch
        {
            return Empty();
        }
    }

    internal static RemoteShadowCascadePayload Empty()
    {
        var entries = SyncCascadeShadowTracker.KnownEntryPoints.Select(NotEvaluatedEntry).ToArray();
        return new RemoteShadowCascadePayload(true, true, Mode, false, null, entries, BuildSummary(entries),
            "", Array.Empty<RemoteShadowCascadeEntry>(), SyncCascadeShadowTracker.RecentHistoryVideoLimit);
    }

    internal static string EntryLabel(string? entryPoint) => entryPoint switch
    {
        SyncCascadeShadowTracker.EntryPedidos => "Pedidos",
        SyncCascadeShadowTracker.EntryProximaMusica => "Próxima Música",
        SyncCascadeShadowTracker.EntryAoVivoYouTube => "Carregar YouTube no Ao Vivo",
        _ => "Outra entrada"
    };

    internal static string ScenarioLabel(string? scenario) => scenario switch
    {
        nameof(SyncCascadeScenario.RegisteredVerifiedSync) => "Letra verificada",
        nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync) => "Sincronização incompleta ou fora do tempo",
        nameof(SyncCascadeScenario.RegisteredLyricMismatch) => "Letra incompatível (em quarentena)",
        nameof(SyncCascadeScenario.NoRegisteredLyric) => "Música sem letra cadastrada",
        NotEvaluated => "Ainda não avaliado",
        _ => "Diagnóstico indisponível"
    };

    internal static string BlockLabel(string? block) => block switch
    {
        "visual_opt_out" => "leitura visual desligada pelo operador",
        "text_budget_exhausted" => "limite diário de pesquisa de letra atingido",
        null or "" => "",
        _ => block
    };


    // V438-P29: plain-Portuguese origin of the lyric, shown only for the read-only permanent archive.
    internal static string LyricSourceSummary(string? lyricSource) =>
        string.Equals(lyricSource, PermanentLyricsShadowReader.SourcePermanentReadOnly, StringComparison.Ordinal)
            ? "letra lida das letras permanentes (somente leitura)"
            : "";

    internal static string SemitoneSummary(int shift)
    {
        if (shift == 0) return "tom original (0 semitons)";
        var abs = Math.Abs(shift);
        var direction = shift < 0 ? "abaixo" : "acima";
        var sign = shift > 0 ? "+" : "";
        var unit = abs == 1 ? "semitom" : "semitons";
        var text = "tom: " + sign + shift.ToString(CultureInfo.InvariantCulture) + " " + unit;
        if (abs % 2 == 0)
        {
            var tones = abs / 2;
            text += " (" + tones.ToString(CultureInfo.InvariantCulture) + (tones == 1 ? " tom " : " tons ") + direction + ")";
        }
        else
        {
            text += " (" + abs.ToString(CultureInfo.InvariantCulture) + " " + unit + " " + direction + ")";
        }
        return text;
    }

    internal static string BlockSummary(string? block) => block switch
    {
        "visual_opt_out" => "visual_opt_out (leitura visual desligada pelo operador)",
        "text_budget_exhausted" => "limite diário de busca atingido",
        "local_daily_budget" => "limite diário de busca atingido",
        null or "" => "",
        _ => BlockLabel(block)
    };

    // V438-P21: the operator history shows each exact case-sensitive VideoId once, at the entry
    // point where it was evaluated most recently (Pedidos -> Próxima Música -> Ao Vivo updates the
    // same row instead of repeating the song). Input is newest evaluation first. Read-only.
    internal static IReadOnlyList<SyncCascadeShadowSnapshot> CollapseHistoryByVideo(IReadOnlyList<SyncCascadeShadowSnapshot> history)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<SyncCascadeShadowSnapshot>();
        foreach (var s in history ?? Array.Empty<SyncCascadeShadowSnapshot>())
        {
            if (string.IsNullOrWhiteSpace(s.VideoId)) continue;
            if (!seen.Add(s.VideoId)) continue;
            rows.Add(s);
        }
        return rows;
    }

    private static RemoteShadowCascadeEntry FromSnapshot(SyncCascadeShadowSnapshot s)
    {
        var blocks = (s.Blocks ?? Array.Empty<string>()).ToArray();
        var reason = s.DiagnosticReason ?? "";
        return new RemoteShadowCascadeEntry(s.EntryPoint, EntryLabel(s.EntryPoint), true, s.VideoId, s.Scenario, ScenarioLabel(s.Scenario),
            s.ConfidenceBand, double.IsFinite(s.ConfidenceScore) ? s.ConfidenceScore : 0d, s.DetectedSemitoneShift,
            blocks, reason, s.CacheFound,
            s.EvaluatedAtUtc.ToString("o", CultureInfo.InvariantCulture),
            OperatorHintFor(s.Scenario, blocks, reason, s.CacheFound, string.IsNullOrWhiteSpace(s.VideoId),
                s.TextBudgetExhaustedTodayUtc, s.LyricSource),
            string.IsNullOrWhiteSpace(s.LyricSource) ? "nenhuma" : s.LyricSource);
    }

    // V438-P16: plain-Portuguese next step for a non-programmer operator. Informational only:
    // it never releases a block, never changes the daily budget and never re-enables visual reading.
    internal const string HintTextBudget =
        "Cota diária local de texto esgotada hoje — aguarde a virada do dia: a cota zera às 00h00 UTC, que é 21h00 no horário de Fortaleza. " +
        "Enquanto isso, use uma letra já salva deste mesmo vídeo ou cole a letra manualmente. O diagnóstico em sombra não libera essa cota.";
    internal const string HintVisualOptOut =
        "Leitura visual pausada para este vídeo (registro em recording-lyrics-holds) — reative a leitura visual deste vídeo somente se quiser usar o texto da tela.";
    internal const string HintQuarantined =
        "Letra em cache de outro artista ou de outra gravação foi colocada em quarentena para evitar projeção errada — confira a letra certa deste mesmo vídeo antes de usar.";
    // V438-P26: the block text_budget_exhausted is kept, but when today's UTC quota still has
    // balance the record is from an earlier day (before the 00h00 UTC / 21h00 Fortaleza reset).
    internal const string HintTextBudgetEarlierDay =
        "Houve esgotamento da cota diária de texto em um registro de um dia anterior, mas a cota de hoje ainda tem saldo " +
        "(a cota zera às 00h00 UTC, que é 21h00 no horário de Fortaleza). Você pode tentar preparar a letra deste vídeo de novo " +
        "ou usar uma letra já salva deste mesmo vídeo. O diagnóstico em sombra não altera essa cota.";
    // V438-P26: Scenario 2 with no active block previously left "O que fazer" empty.
    internal const string HintIncompleteSync =
        "Letra salva encontrada, mas com marcações de tempo incompletas ou fora do tempo — use a projeção manual (R1/R2) " +
        "enquanto o diagnóstico visual e harmônico roda em sombra.";
    // V438-P28: the lyric used by the shadow diagnosis came from the permanent lyrics archive
    // (read-only, exact case-sensitive VideoId) because the PreparationCache had none.
    internal const string HintPermanentLyric =
        "A letra deste vídeo foi lida do arquivo de letras permanentes (somente leitura, mesmo ID exato do vídeo), " +
        "porque o cache de preparação não tinha letra dele; nada foi alterado nem projetado automaticamente.";
    internal const string HintNoLyric =
        "Não há letra salva para este vídeo — cadastre ou prepare a letra deste mesmo vídeo; até lá nada é projetado automaticamente.";

    internal static string OperatorHintFor(string? scenario, IReadOnlyList<string>? blocks, string? reason, bool cacheFound, bool videoIdMissing,
        bool? textBudgetExhaustedTodayUtc = null, string? lyricSource = null)
    {
        var hints = new List<string>();
        var fromPermanent = string.Equals(lyricSource, PermanentLyricsShadowReader.SourcePermanentReadOnly, StringComparison.Ordinal);
        var list = blocks ?? Array.Empty<string>();
        var why = reason ?? "";
        if (list.Any(b => string.Equals(b, "text_budget_exhausted", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(b, "local_daily_budget", StringComparison.OrdinalIgnoreCase)) ||
            why.Contains("text_budget_exhausted", StringComparison.Ordinal) ||
            why.Contains("local_daily_budget", StringComparison.Ordinal))
            hints.Add(textBudgetExhaustedTodayUtc == false ? HintTextBudgetEarlierDay : HintTextBudget);
        if (list.Any(b => string.Equals(b, "visual_opt_out", StringComparison.OrdinalIgnoreCase)) ||
            why.Contains("visual_opt_out", StringComparison.Ordinal))
            hints.Add(HintVisualOptOut);
        if (string.Equals(scenario, nameof(SyncCascadeScenario.RegisteredLyricMismatch), StringComparison.Ordinal) ||
            list.Any(b => string.Equals(b, "quarantined", StringComparison.OrdinalIgnoreCase)))
            hints.Add(HintQuarantined);
        else if (!videoIdMissing && !fromPermanent &&
                 (string.Equals(scenario, nameof(SyncCascadeScenario.NoRegisteredLyric), StringComparison.Ordinal) ||
                  !cacheFound ||
                  why.Contains("no_lyric_in_cache", StringComparison.Ordinal)))
            hints.Add(HintNoLyric);
        if (fromPermanent && !videoIdMissing)
            hints.Add(HintPermanentLyric);
        // V438-P26: Scenario 2 (saved lyric, incomplete or drifted timing) with no active block.
        // V438-P29: also when the only other guidance is the permanent-lyrics origin note (P28),
        // so a permanent lyric without reliable timing still tells the operator to keep R1/R2.
        if ((hints.Count == 0 || (fromPermanent && hints.Count == 1 && hints[0] == HintPermanentLyric)) &&
            !videoIdMissing && list.Count == 0 &&
            string.Equals(scenario, nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync), StringComparison.Ordinal))
            hints.Add(HintIncompleteSync);
        return string.Join(" ", hints);
    }

    private static string BuildOperatorHint(IReadOnlyList<RemoteShadowCascadeEntry> entries, IReadOnlyList<RemoteShadowCascadeEntry> history)
    {
        var parts = new List<string>();
        foreach (var e in entries.Concat(history))
        {
            if (!e.Evaluated || string.IsNullOrWhiteSpace(e.OperatorHint)) continue;
            var text = e.EntryLabel + " (vídeo " + (string.IsNullOrEmpty(e.VideoId) ? "não identificado" : e.VideoId) + "): " + e.OperatorHint;
            if (!parts.Contains(text, StringComparer.Ordinal)) parts.Add(text);
        }
        return string.Join(" | ", parts);
    }

    private static RemoteShadowCascadeEntry NotEvaluatedEntry(string entry) =>
        new(entry, EntryLabel(entry), false, null, NotEvaluated, ScenarioLabel(NotEvaluated),
            "", 0d, null, Array.Empty<string>(), "shadow_not_evaluated_yet", false, null);

    private static string BuildSummary(IReadOnlyList<RemoteShadowCascadeEntry> entries,
        IReadOnlyList<RemoteShadowCascadeEntry>? history = null, string? operatorHint = null)
    {
        var inv = CultureInfo.InvariantCulture;
        var parts = entries.Select(e =>
        {
            if (!e.Evaluated) return e.EntryLabel + ": ainda não avaliado";
            var text = e.EntryLabel + ": " + e.ScenarioLabel +
                " · vídeo " + (string.IsNullOrEmpty(e.VideoId) ? "não identificado" : e.VideoId) +
                " · confiança " + e.ConfidenceScore.ToString("0.000", inv);
            if (e.DetectedSemitoneShift.HasValue)
                text += " · " + SemitoneSummary(e.DetectedSemitoneShift.Value);
            if (e.Blocks.Count > 0)
                text += " · bloqueios: " + string.Join(", ", e.Blocks.Select(BlockSummary));
            var origin = LyricSourceSummary(e.LyricSource);
            if (origin.Length > 0) text += " · " + origin;
            return text;
        });
        var summary = "Diagnóstico em sombra (somente leitura; não projeta e não usa voz): " + string.Join(" | ", parts);
        if (history is not null && history.Count > 0)
        {
            var recent = history.Select(h =>
                h.EntryLabel + " · vídeo " + (string.IsNullOrEmpty(h.VideoId) ? "não identificado" : h.VideoId) +
                " · " + h.ScenarioLabel +
                (h.Blocks.Count > 0 ? " · bloqueios: " + string.Join(", ", h.Blocks.Select(BlockSummary)) : "") +
                (LyricSourceSummary(h.LyricSource).Length > 0 ? " · " + LyricSourceSummary(h.LyricSource) : ""));
            summary += " || Histórico recente (até " + SyncCascadeShadowTracker.RecentHistoryVideoLimit.ToString(inv) +
                " vídeos diferentes, do mais novo para o mais antigo): " + string.Join(" | ", recent);
        }
        if (!string.IsNullOrWhiteSpace(operatorHint))
            summary += " || O que fazer: " + operatorHint;
        return summary;
    }
}
