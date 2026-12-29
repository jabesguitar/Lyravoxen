using System.IO;
using System.Text.Json;
namespace Lyravoxen.Services;

// Observations are not installed versions or permission to run executable code.
public sealed class AiEngineUpdateReviewState
{
    public Dictionary<string, string> Observed { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Reviewed { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Decisions { get; set; } = new(StringComparer.Ordinal);
    public DateTimeOffset LastCompleteUtc { get; set; }
    public int PendingCount => Observed.Count(pair =>
        !Reviewed.TryGetValue(pair.Key, out var reviewed) || reviewed != pair.Value);

    public void Observe(string id, string versionIdentity, bool alreadyCurrent = false)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(versionIdentity)) return;
        Observed[id] = versionIdentity;
        if (alreadyCurrent) { Reviewed[id] = versionIdentity; Decisions[id] = "current"; }
    }

    public bool Review(string id, string versionIdentity, string decision)
    {
        if (decision is not ("accepted" or "deferred" or "staged")) return false;
        if (!Observed.TryGetValue(id, out var observed) || observed != versionIdentity) return false;
        if (decision == "staged" && GetDecision(id, versionIdentity) != "accepted") return false;
        Reviewed[id] = observed;
        Decisions[id] = decision;
        return true;
    }

    public string? GetDecision(string id, string versionIdentity) =>
        Reviewed.TryGetValue(id, out var reviewed) && reviewed == versionIdentity &&
        Decisions.TryGetValue(id, out var decision) ? decision : null;

    public bool IsPending(string id, string versionIdentity) =>
        Observed.TryGetValue(id, out var observed) && observed == versionIdentity &&
        (!Reviewed.TryGetValue(id, out var reviewed) || reviewed != observed);

    public static bool IsAtLeastCurrent(string? installed, string latest) =>
        Version.TryParse(installed, out var local) && Version.TryParse(latest, out var remote) &&
        NormalizeVersion(local) >= NormalizeVersion(remote);

    private static Version NormalizeVersion(Version value) =>
        new(value.Major, value.Minor, Math.Max(0, value.Build), Math.Max(0, value.Revision));

    public static AiEngineUpdateReviewState Load(string path)
    {
        try
        {
            if (!File.Exists(path)) return new();
            var state = JsonSerializer.Deserialize<AiEngineUpdateReviewState>(File.ReadAllText(path));
            return state is { Observed: not null, Reviewed: not null, Decisions: not null } ? state : new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(this));
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
