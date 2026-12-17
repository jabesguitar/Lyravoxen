using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>Operator-authorized local catalogue. No upload, online extraction or change to the library file.
/// Copy once by raw file SHA-256 so the selected recording remains independently verifiable.</summary>
internal static class FastSyncCatalogueService
{
    private const long MaxBytes = 60_000_000;
    private static readonly SemaphoreSlim Gate = new(1, 1);
    internal static string DirectoryPath => Path.Combine(FastSyncRuntimeSetup.Root, "catalogue");
    internal static string IndexPath => Path.Combine(DirectoryPath, "index.json");
    internal static bool IsKey(string? key) => key is not null && Regex.IsMatch(key, @"^(?:[A-Za-z0-9_-]{11}|local-[0-9a-f]{64})$");
    internal sealed record Line(string id, string text);
    internal sealed record Registration(string Path, string Role, string Title, string Artist, string Composer, string? SourceVideoId, double Duration, IReadOnlyList<Line> Lyrics);

    private static string Hash(Stream input) => Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant();

    internal static string LocalId(string path)
    {
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length <= 0 || file.Length > MaxBytes) throw new InvalidDataException("FastSync: tamanho do arquivo fora do limite.");
        return "local-" + Hash(file);
    }

    internal static async Task<string> RegisterAsync(Registration item, CancellationToken ct = default)
    {
        if (item.Role is not ("playback" or "sung") || !Path.IsPathFullyQualified(item.Path) ||
            !File.Exists(item.Path) || !double.IsFinite(item.Duration) || item.Duration < 54 || item.Duration > 330)
            throw new InvalidDataException("FastSync: gravação local de 54 a 330 segundos necessária para esta versão.");
        if (item.Role == "sung" && (item.Lyrics.Count is < 1 or > 256 ||
            item.Lyrics.Select(x => x.id).Distinct(StringComparer.Ordinal).Count() != item.Lyrics.Count ||
            item.Lyrics.Any(x => string.IsNullOrWhiteSpace(x.id) || string.IsNullOrWhiteSpace(x.text))))
            throw new InvalidDataException("FastSync: confira os cartões da letra exata da referência cantada.");
        await Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            return await Task.Run(() => Register(item, ct), ct).ConfigureAwait(false);
        }
        finally { Gate.Release(); }
    }

    private static string Register(Registration item, CancellationToken ct)
    {
        var root = DirectoryPath;
        Directory.CreateDirectory(root);
        var index = IndexPath;
        JsonObject doc;
        if (File.Exists(index))
        {
            if (new FileInfo(index).Length > 2_000_000) throw new InvalidDataException("Catálogo muito grande.");
            doc = JsonNode.Parse(File.ReadAllText(index)) as JsonObject ?? throw new InvalidDataException("Catálogo inválido.");
            if (doc["authorized_local_inputs"]?.GetValue<bool>() != true) throw new InvalidDataException("Catálogo não autorizado.");
        }
        else doc = new JsonObject
        {
            ["authorized_local_inputs"] = true, ["online_metadata"] = false, ["allow_direct_media"] = false,
            ["entries"] = new JsonArray()
        };
        if (doc["entries"] is not JsonArray entries || entries.Count > 500) throw new InvalidDataException("Catálogo inválido.");
        using var input = new FileStream(item.Path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length <= 0 || input.Length > MaxBytes) throw new InvalidDataException("Tamanho de mídia não suportado.");
        var hash = Hash(input);
        var id = "local-" + hash;
        var duplicate = entries.OfType<JsonObject>().Where(x => x["sha256"]?.GetValue<string>() == hash).ToArray();
        if (duplicate.Length > 1 || duplicate.Any(x => x["role"]?.GetValue<string>() != item.Role))
            throw new InvalidDataException("Esta gravação já está cadastrada com outra identidade ou função.");
        if (duplicate.Length == 1 && duplicate[0]["id"]?.GetValue<string>() != id)
            throw new InvalidDataException("A gravação já possui uma identidade no catálogo; registro anterior preservado.");
        if (duplicate.Length == 0 && entries.Count >= 500) throw new InvalidDataException("Limite do catálogo FastSync atingido.");

        var assets = Path.Combine(root, "assets");
        Directory.CreateDirectory(assets);
        var media = Path.Combine(assets, hash + ".media");
        if (File.Exists(media))
        {
            using var old = File.OpenRead(media);
            if (Hash(old) != hash) throw new InvalidDataException("Cópia local FastSync alterada.");
        }
        else
        {
            var temp = media + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                input.Position = 0;
                using (var output = File.Create(temp)) input.CopyTo(output);
                ct.ThrowIfCancellationRequested();
                using (var copied = File.OpenRead(temp))
                    if (Hash(copied) != hash) throw new InvalidDataException("Cópia local divergente.");
                File.Move(temp, media, overwrite: false);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        var entry = new JsonObject
        {
            ["id"] = id, ["role"] = item.Role, ["authorized"] = true,
            ["path"] = "assets/" + hash + ".media", ["sha256"] = hash,
            ["title"] = item.Title, ["artist"] = item.Artist, ["composer"] = item.Composer,
            ["duration"] = item.Duration
        };
        // Only a lookup hint, never authority that the local bytes equal a remote stream.
        if (!string.IsNullOrWhiteSpace(item.SourceVideoId) && Regex.IsMatch(item.SourceVideoId, "^[A-Za-z0-9_-]{11}$"))
            entry["video_id"] = item.SourceVideoId;
        if (item.Role == "sung")
            entry["lyrics"] = JsonSerializer.SerializeToNode(item.Lyrics);
        if (duplicate.Length == 1)
        {
            var old = duplicate[0];
            if (item.Role == "sung" && JsonNode.DeepEquals(old["lyrics"], entry["lyrics"]))
                foreach (var name in new[] { "reference_annotations", "annotations_sha256", "isolated_melody" })
                    if (old[name] is { } v) entry[name] = v.DeepClone();
            entries[entries.IndexOf(old)] = entry;
        }
        else entries.Add(entry);
        var encoded = JsonSerializer.Serialize(doc);
        if (System.Text.Encoding.UTF8.GetByteCount(encoded) > 2_000_000) throw new InvalidDataException("Catálogo muito grande.");
        var staging = index + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            ct.ThrowIfCancellationRequested();
            File.WriteAllText(staging, encoded);
            File.Move(staging, index, overwrite: true);
        }
        finally { if (File.Exists(staging)) File.Delete(staging); }
        return id;
    }
}
