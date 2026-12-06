using System.Text.Json;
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

    public static async Task SaveAsync(
        string directory,
        SyncProfile profile,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(profile);

        if (!Guid.TryParseExact(profile.ProfileId, "N", out _))
            throw new InvalidOperationException("O identificador do perfil de sincronização é inválido.");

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
