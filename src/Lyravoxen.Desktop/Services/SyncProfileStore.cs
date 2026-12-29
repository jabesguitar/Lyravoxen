using System.IO;
using System.Text.Json;
using System.Globalization;
using System.Text;
using System.Security.Cryptography;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Atomic local persistence for AI word-sync profiles.
/// Callers choose the Windows application-data directory; this service never touches Android paths.
/// </summary>
public static class SyncProfileStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string BuildCompositionKey(string? track, string? artist, string? composer = null)
    {
        static string NormalizePart(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var decomposed = value.Normalize(NormalizationForm.FormD);
            var chars = decomposed
                .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                .ToArray();
            return System.Text.RegularExpressions.Regex.Replace(
                new string(chars).ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
        }

        var primary = NormalizePart(track);
        var performer = NormalizePart(artist);
        var author = NormalizePart(composer);
        return string.Join("|", new[] { primary, performer, author }.Where(part => part.Length > 0));
    }

    public static string ComputeLyricsRevision(string? lyrics)
    {
        if (string.IsNullOrWhiteSpace(lyrics)) return "";
        var normalized = lyrics.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized))).ToLowerInvariant();
        return "sha256:" + hash;
    }

    public static string DefaultDirectory => Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "SyncProfiles");

    private const double MinimumWordCoverage = 0.90;

    private static bool HasSufficientWordCoverage(SyncProfile profile)
    {
        if (profile.ExpectedWordCount <= 0) return true; // legacy validated profiles remain readable
        var words = profile.Words ?? new List<WordCue>();
        return words.Count >= Math.Ceiling(profile.ExpectedWordCount * MinimumWordCoverage);
    }

    private static bool HasDraftWordCoverage(SyncProfile profile, out string reason)
    {
        if (profile.ExpectedWordCount <= 0)
        {
            reason = "A quantidade de palavras esperada não foi registrada; gere um novo rascunho.";
            return false;
        }
        var words = profile.Words ?? new List<WordCue>();
        var minimumWords = (int)Math.Ceiling(profile.ExpectedWordCount * MinimumWordCoverage);
        if (words.Count < minimumWords)
        {
            var coverage = words.Count / (double)profile.ExpectedWordCount;
            reason = $"Cobertura insuficiente ({coverage:P0}); são exigidos pelo menos {MinimumWordCoverage:P0} ({minimumWords}/{profile.ExpectedWordCount} palavras).";
            return false;
        }
        reason = "";
        return true;
    }

    /// <summary>
    /// Returns local profiles for the exact normalized composition key.
    /// Candidates are not auto-applied unless the caller also confirms arrangement identity.
    /// </summary>
    public static async Task<IReadOnlyList<SyncProfile>> FindCandidatesAsync(
        string directory,
        string compositionKey,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(compositionKey);
        if (!Directory.Exists(directory)) return Array.Empty<SyncProfile>();

        var matches = new List<SyncProfile>();
        foreach (var path in Directory.EnumerateFiles(directory, "*.sync.json"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await using var stream = new FileStream(
                    path, FileMode.Open, FileAccess.Read, FileShare.Read,
                    32 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                var profile = await JsonSerializer.DeserializeAsync<SyncProfile>(
                    stream, JsonOptions, cancellationToken);
                if (profile is null ||
                    !Guid.TryParseExact(profile.ProfileId, "N", out _) ||
                    !string.Equals(BuildCompositionKey(profile.CompositionKey, ""), BuildCompositionKey(compositionKey, ""), StringComparison.OrdinalIgnoreCase))
                    continue;

                // Preserve invalid entries so validation can fail closed instead of silently dropping words.
                profile.Words = (profile.Words ?? new List<WordCue>()).ToList();
                if (profile.Words.Count > 0) matches.Add(profile);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // One damaged profile must not prevent discovery of the remaining local profiles.
            }
        }

        return matches
            .OrderBy(profile => profile.Status == SyncProfileStatus.Validated ? 0 :
                                profile.Status == SyncProfileStatus.NeedsReview ? 1 : 2)
            .ThenByDescending(profile => profile.Confidence)
            .ThenByDescending(profile => profile.UpdatedAtUtc)
            .ToList();
    }

    /// <summary>
    /// Returns a profile only when composition, arrangement fingerprint and a non-empty lyrics revision match exactly.
    /// This strict method prevents applying timings from a different recording.
    /// </summary>
    public static async Task<SyncProfile?> FindBestExactArrangementAsync(
        string directory,
        string compositionKey,
        string arrangementFingerprint,
        string lyricsRevision = "",
        bool requireValidated = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(arrangementFingerprint);
        if (string.IsNullOrWhiteSpace(lyricsRevision)) return null;
        var candidates = await FindCandidatesAsync(directory, compositionKey, cancellationToken);
        return candidates
            .Where(profile =>
                (!requireValidated || profile.Status == SyncProfileStatus.Validated) &&
                string.Equals(profile.ArrangementFingerprint, arrangementFingerprint, StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrWhiteSpace(lyricsRevision) ||
                 string.Equals(profile.LyricsRevision, lyricsRevision, StringComparison.Ordinal) &&
                HasSufficientWordCoverage(profile)))
            .OrderBy(profile => profile.Status == SyncProfileStatus.Validated ? 0 :
                                profile.Status == SyncProfileStatus.NeedsReview ? 1 : 2)
            .ThenByDescending(profile => profile.Confidence)
            .FirstOrDefault();
    }

    /// <summary>
    /// Finds a Validated profile for the same exact YouTube video ID and duration when no local audio hash exists.
    /// This is a separate identity path; it never matches by title, artist or arrangement similarity.
    /// </summary>
    public static async Task<SyncProfile?> FindBestExactSourceVideoAsync(
        string directory, string compositionKey, string sourceVideoId,
        double sourceDurationSeconds, string lyricsRevision,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourceVideoId) || !double.IsFinite(sourceDurationSeconds) ||
            sourceDurationSeconds <= 0 || string.IsNullOrWhiteSpace(lyricsRevision))
            return null;
        var candidates = await FindCandidatesAsync(directory, compositionKey, cancellationToken);
        return candidates
            .Where(profile => IsExactValidatedSourceVideoProfile(
                profile, compositionKey, sourceVideoId, sourceDurationSeconds, lyricsRevision))
            .OrderByDescending(profile => profile.Confidence)
            .ThenByDescending(profile => profile.UpdatedAtUtc)
            .FirstOrDefault();
    }

    public static bool CanValidateDraftForSourceVideo(
        SyncProfile profile, string expectedCompositionKey, string expectedSourceVideoId,
        double expectedDurationSeconds, string expectedLyricsRevision,
        double minimumConfidence, out string reason)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.Status != SyncProfileStatus.NeedsReview)
        {
            reason = "Somente rascunhos NeedsReview podem ser aprovados.";
            return false;
        }
        if (!MatchesSourceVideoIdentity(profile, expectedSourceVideoId, expectedDurationSeconds))
        {
            reason = "O ID e a duração do vídeo de origem não correspondem exatamente.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(expectedCompositionKey) ||
            !string.Equals(BuildCompositionKey(profile.CompositionKey, ""), BuildCompositionKey(expectedCompositionKey, ""),
                StringComparison.OrdinalIgnoreCase))
        {
            reason = "A composição não corresponde à música atual.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(expectedLyricsRevision) ||
            !string.Equals(profile.LyricsRevision, expectedLyricsRevision, StringComparison.Ordinal))
        {
            reason = "A revisão da letra mudou; gere um novo rascunho.";
            return false;
        }
        if (!double.IsFinite(minimumConfidence) || minimumConfidence < 0 || minimumConfidence > 1 ||
            !double.IsFinite(profile.Confidence) || profile.Confidence < minimumConfidence || profile.Confidence > 1)
        {
            reason = $"Confiança abaixo do mínimo exigido ({minimumConfidence:P0}).";
            return false;
        }
        if (!HasDraftWordCoverage(profile, out reason)) return false;
        var words = profile.Words ?? new List<WordCue>();
        if (words.Count == 0 || words.Any(word => word is null || !word.IsValid) ||
            words.Any(word => word.Confidence < 0.82) || !WordCueTimelineValidator.IsValid(words))
        {
            reason = "O rascunho contém palavras inválidas, baixa similaridade textual ou tempos inconsistentes.";
            return false;
        }
        reason = "Perfil elegível para revisão manual do mesmo vídeo de origem.";
        return true;
    }

    public static bool TryValidateDraftForSourceVideo(
        SyncProfile profile, string expectedCompositionKey, string expectedSourceVideoId,
        double expectedDurationSeconds, string expectedLyricsRevision,
        double minimumConfidence, out string reason)
    {
        if (!CanValidateDraftForSourceVideo(profile, expectedCompositionKey, expectedSourceVideoId,
            expectedDurationSeconds, expectedLyricsRevision, minimumConfidence, out reason))
            return false;
        profile.Words = (profile.Words ?? new List<WordCue>())
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .ToList();
        profile.Status = SyncProfileStatus.Validated;
        profile.ReferenceDescription = (profile.ReferenceDescription + " | Validado manualmente para o mesmo ID de vídeo e duração").Trim();
        profile.UpdatedAtUtc = DateTime.UtcNow;
        reason = "Perfil validado para o mesmo vídeo de origem, duração e revisão da letra.";
        return true;
    }

    public static bool IsExactValidatedSourceVideoProfile(
        SyncProfile profile, string expectedCompositionKey, string expectedSourceVideoId,
        double expectedDurationSeconds, string expectedLyricsRevision, double minimumConfidence = 0.90)
    {
        if (profile.Status != SyncProfileStatus.Validated ||
            !MatchesSourceVideoIdentity(profile, expectedSourceVideoId, expectedDurationSeconds) ||
            string.IsNullOrWhiteSpace(expectedCompositionKey) ||
            !string.Equals(BuildCompositionKey(profile.CompositionKey, ""), BuildCompositionKey(expectedCompositionKey, ""),
                StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(expectedLyricsRevision) ||
            !string.Equals(profile.LyricsRevision, expectedLyricsRevision, StringComparison.Ordinal) ||
            !double.IsFinite(minimumConfidence) || minimumConfidence < 0 || minimumConfidence > 1 ||
            !double.IsFinite(profile.Confidence) || profile.Confidence < minimumConfidence || profile.Confidence > 1)
            return false;
        var words = profile.Words ?? new List<WordCue>();
        return words.Count > 0 && HasSufficientWordCoverage(profile) &&
               words.All(word => word is not null && word.IsValid && word.Confidence >= 0.82) &&
               WordCueTimelineValidator.IsValid(words);
    }

    private static bool MatchesSourceVideoIdentity(
        SyncProfile profile, string expectedSourceVideoId, double expectedDurationSeconds) =>
        !string.IsNullOrWhiteSpace(expectedSourceVideoId) &&
        string.IsNullOrWhiteSpace(profile.ArrangementFingerprint) &&
        string.Equals(profile.SourceVideoId, expectedSourceVideoId, StringComparison.Ordinal) &&
        double.IsFinite(expectedDurationSeconds) && expectedDurationSeconds > 0 &&
        double.IsFinite(profile.SourceDurationSeconds) && profile.SourceDurationSeconds > 0 &&
        Math.Abs(profile.SourceDurationSeconds - expectedDurationSeconds) <= 0.5;

    public static bool CanValidateDraft(
        SyncProfile profile, string expectedCompositionKey, string expectedArrangementFingerprint,
        string expectedLyricsRevision, double minimumConfidence, out string reason)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.Status != SyncProfileStatus.NeedsReview)
        {
            reason = "Somente rascunhos NeedsReview podem ser aprovados.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(expectedCompositionKey) ||
            !string.Equals(BuildCompositionKey(profile.CompositionKey, ""), BuildCompositionKey(expectedCompositionKey, ""),
                StringComparison.OrdinalIgnoreCase))
        {
            reason = "A composição não corresponde à música atual.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(expectedArrangementFingerprint) ||
            !string.Equals(profile.ArrangementFingerprint, expectedArrangementFingerprint, StringComparison.Ordinal))
        {
            reason = "O fingerprint exato do áudio não corresponde.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(expectedLyricsRevision) ||
            !string.Equals(profile.LyricsRevision, expectedLyricsRevision, StringComparison.Ordinal))
        {
            reason = "A revisão da letra mudou; gere um novo rascunho.";
            return false;
        }
        if (!double.IsFinite(minimumConfidence) || minimumConfidence < 0 || minimumConfidence > 1 ||
            !double.IsFinite(profile.Confidence) || profile.Confidence < minimumConfidence || profile.Confidence > 1)
        {
            reason = $"Confiança abaixo do mínimo exigido ({minimumConfidence:P0}).";
            return false;
        }
        if (!HasDraftWordCoverage(profile, out reason)) return false;
        var sourceWords = profile.Words ?? new List<WordCue>();
        if (sourceWords.Count == 0 || sourceWords.Any(word => word is null || !word.IsValid))
        {
            reason = "O rascunho contém palavra sem intervalo temporal válido.";
            return false;
        }
        var validWords = sourceWords.OrderBy(word => word.StartSeconds).ToList();
        if (validWords.Any(word => word.Confidence < 0.82))
        {
            reason = "Há palavras com similaridade textual individual abaixo de 82%; gere novo alinhamento ou revise manualmente.";
            return false;
        }
        if (!WordCueTimelineValidator.IsValid(validWords.OrderBy(word => word.StartSeconds).ToList()))
        {
            reason = "Os tempos de palavra estão fora de ordem ou têm sobreposição excessiva.";
            return false;
        }

        reason = "Perfil elegível para revisão manual.";
        return true;
    }

    public static bool TryValidateDraft(
        SyncProfile profile, string expectedCompositionKey, string expectedArrangementFingerprint,
        string expectedLyricsRevision, double minimumConfidence, out string reason)
    {
        if (!CanValidateDraft(profile, expectedCompositionKey, expectedArrangementFingerprint,
            expectedLyricsRevision, minimumConfidence, out reason))
            return false;

        profile.Words = (profile.Words ?? new List<WordCue>())
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .ToList();
        profile.Status = SyncProfileStatus.Validated;
        profile.ReferenceDescription = (profile.ReferenceDescription + " | Validado manualmente pelo operador").Trim();
        profile.UpdatedAtUtc = DateTime.UtcNow;
        reason = "Perfil validado com composição, áudio, letra e confiança correspondentes.";
        return true;
    }

    public static Task SaveAsync(SyncProfile profile, CancellationToken cancellationToken = default) =>
        SaveAsync(DefaultDirectory, profile, cancellationToken);

    public static Task<SyncProfile?> LoadAsync(string profileId, CancellationToken cancellationToken = default) =>
        LoadAsync(DefaultDirectory, profileId, cancellationToken);

    // Serialize read/validate/replace transactions within one application process.
    // An atomic file move alone cannot prevent concurrent writers from both
    // passing the identity guard on the same previous revision.
    private static readonly SemaphoreSlim SaveGate = new(1,1);

    public static async Task SaveAsync(
        string directory,
        SyncProfile profile,
        CancellationToken cancellationToken = default)
    {
        await SaveGate.WaitAsync(cancellationToken);
        try { await SaveCoreAsync(directory,profile,cancellationToken); }
        finally { SaveGate.Release(); }
    }

    private static async Task SaveCoreAsync(
        string directory,
        SyncProfile profile,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(profile);

        if (!Guid.TryParseExact(profile.ProfileId, "N", out _))
            throw new InvalidOperationException("O identificador do perfil de sincronização é inválido.");

        var existing = await LoadAsync(directory, profile.ProfileId, cancellationToken);
        if (existing?.Status == SyncProfileStatus.Validated &&
            (profile.Status != SyncProfileStatus.Validated || profile.Confidence < existing.Confidence))
            throw new InvalidOperationException("Um perfil Validated não pode ser substituído por uma sincronização de menor confiança.");

        // A validated profile ID is bound to its recording, arrangement and lyrics revision.
        // A new identity must be written under a new profile ID, regardless of confidence.
        if (existing?.Status == SyncProfileStatus.Validated &&
            (!string.Equals(BuildCompositionKey(existing.CompositionKey, ""), BuildCompositionKey(profile.CompositionKey, ""), StringComparison.OrdinalIgnoreCase) ||
             !string.Equals(existing.SourceVideoId, profile.SourceVideoId, StringComparison.Ordinal) ||
             !string.Equals(existing.ArrangementFingerprint, profile.ArrangementFingerprint, StringComparison.Ordinal) ||
             !string.Equals(existing.LyricsRevision, profile.LyricsRevision, StringComparison.Ordinal) ||
             !existing.SourceDurationSeconds.Equals(profile.SourceDurationSeconds)))
            throw new InvalidOperationException("A identidade de um perfil Validated não pode ser substituída; crie um novo perfil.");

        profile.Words = (profile.Words ?? new List<WordCue>())
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .ToList();
        profile.UpdatedAtUtc = DateTime.UtcNow;

        Directory.CreateDirectory(directory);
        var target = Path.Combine(directory, profile.ProfileId + ".sync.json");
        var temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await using (var stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                64 * 1024, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, profile, JsonOptions, cancellationToken);
                await stream.FlushAsync(cancellationToken);
            }

            File.Move(temporary, target, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch { /* Preserve the original write error; stale temp files are harmless. */ }
        }
    }

    public static async Task<SyncProfile?> LoadAsync(
        string directory,
        string profileId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        if (!Guid.TryParseExact(profileId, "N", out _))
            throw new ArgumentException("Identificador de perfil inválido.", nameof(profileId));

        var path = Path.Combine(directory, profileId + ".sync.json");
        if (!File.Exists(path)) return null;

        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read,
            64 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);

        var profile = await JsonSerializer.DeserializeAsync<SyncProfile>(stream, JsonOptions, cancellationToken);
        if (profile is null || !string.Equals(profile.ProfileId, profileId, StringComparison.Ordinal))
            return null;

        profile.Words = (profile.Words ?? new List<WordCue>())
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .ToList();
        return profile;
    }
}
