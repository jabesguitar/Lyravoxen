using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

/// <summary>
/// Strict JSON codec for the research-grade authorized corpus manifest.
/// It serializes metadata only; callers must still run
/// AuthorizedSingingCorpusManifestValidator against a private corpus root.
/// </summary>
public static class AuthorizedSingingCorpusManifestJson
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = false,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            WriteIndented = true
        };

        options.Converters.Add(
            new JsonStringEnumConverter<SingingCorpusSplit>(
                JsonNamingPolicy.CamelCase,
                allowIntegerValues: false));

        return options;
    }

    public static string Serialize(AuthorizedSingingCorpusManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return JsonSerializer.Serialize(manifest, Options);
    }

    public static AuthorizedSingingCorpusManifest Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        using var document = JsonDocument.Parse(json);
        if (AcousticAnchorEvidenceArtifactValidator.ContainsDuplicateJsonMembers(document.RootElement))
            throw new JsonException("Authorized corpus manifest contains duplicate JSON members.");
        var manifest = document.RootElement.Deserialize<AuthorizedSingingCorpusManifest>(Options);
        if (manifest is null)
            throw new JsonException("Authorized corpus manifest cannot be null.");

        if (manifest.Recordings is null)
            throw new JsonException("Authorized corpus manifest requires recordings.");

        if (manifest.Recordings.Any(recording => recording is null))
            throw new JsonException("Authorized corpus manifest cannot contain null recordings.");

        if (manifest.Recordings.Any(recording => recording.Annotations is null))
            throw new JsonException("Every authorized corpus recording requires an annotations array.");

        if (manifest.Recordings.Any(recording => recording.Annotations.Any(annotation => annotation is null)))
            throw new JsonException("Authorized corpus annotations cannot contain null entries.");

        return manifest;
    }
}
