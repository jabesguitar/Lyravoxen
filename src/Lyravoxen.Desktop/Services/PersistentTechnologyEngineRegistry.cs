using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record TechnologyEngineRegistrySnapshot(int SchemaVersion, long Revision,
    IReadOnlyList<TechnologyEngineManifest> Engines, IReadOnlyList<TechnologyEngineManifest> History);

/// <summary>Atomic local manifest history. Updating model payloads is a separate approved operation.</summary>
public sealed class PersistentTechnologyEngineRegistry
{
    public const int CurrentSchemaVersion = 1;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _path;
    private readonly JsonSerializerOptions _json = new() { WriteIndented = true };

    public PersistentTechnologyEngineRegistry(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = Path.GetFullPath(path);
    }

    public async Task<TechnologyEngineRegistrySnapshot> ReadAsync(CancellationToken token = default)
    {
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try { return await ReadCoreAsync(token).ConfigureAwait(false); }
        finally { _gate.Release(); }
    }

    public async Task<TechnologyEngineRegistrySnapshot> RegisterAsync(TechnologyEngineManifest manifest,
        CancellationToken token = default)
    {
        var validation = TechnologyEngineRegistry.Validate(manifest);
        if (!validation.IsValid) throw new InvalidDataException(string.Join(" ", validation.Errors));
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            var current = await ReadCoreAsync(token).ConfigureAwait(false);
            var engines = current.Engines.ToDictionary(item => item.EngineId, StringComparer.Ordinal);
            var history = current.History.ToList();
            if (engines.TryGetValue(manifest.EngineId, out var previous)) history.Add(previous);
            engines[manifest.EngineId] = manifest;
            var next = new TechnologyEngineRegistrySnapshot(CurrentSchemaVersion, checked(current.Revision + 1),
                engines.Values.OrderBy(item => item.EngineId, StringComparer.Ordinal).ToArray(), history.ToArray());
            await WriteAtomicAsync(next, token).ConfigureAwait(false);
            return next;
        }
        finally { _gate.Release(); }
    }

    public async Task<TechnologyEngineRegistrySnapshot> RollbackManifestAsync(string engineId,
        CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(engineId);
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            var current = await ReadCoreAsync(token).ConfigureAwait(false);
            var history = current.History.ToList();
            var index = history.FindLastIndex(item => item.EngineId == engineId);
            if (index < 0) throw new InvalidOperationException("No previous manifest exists for this engine.");
            var restore = history[index]; history.RemoveAt(index);
            var engines = current.Engines.ToDictionary(item => item.EngineId, StringComparer.Ordinal);
            var displaced = engines.GetValueOrDefault(engineId);
            engines[engineId] = restore;
            if (displaced is not null) history.Add(displaced);
            var next = new TechnologyEngineRegistrySnapshot(CurrentSchemaVersion, checked(current.Revision + 1),
                engines.Values.OrderBy(item => item.EngineId, StringComparer.Ordinal).ToArray(), history.ToArray());
            await WriteAtomicAsync(next, token).ConfigureAwait(false);
            return next;
        }
        finally { _gate.Release(); }
    }

    private async Task<TechnologyEngineRegistrySnapshot> ReadCoreAsync(CancellationToken token)
    {
        if (!File.Exists(_path)) return new(CurrentSchemaVersion, 0,
            Array.Empty<TechnologyEngineManifest>(), Array.Empty<TechnologyEngineManifest>());
        await using var stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read,
            16_384, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var snapshot = await JsonSerializer.DeserializeAsync<TechnologyEngineRegistrySnapshot>(stream, _json, token)
            .ConfigureAwait(false) ?? throw new InvalidDataException("Registry is empty or invalid.");
        if (snapshot.SchemaVersion != CurrentSchemaVersion || snapshot.Revision < 0)
            throw new InvalidDataException("Unsupported registry schema or revision.");
        foreach (var item in snapshot.Engines.Concat(snapshot.History))
            if (!TechnologyEngineRegistry.Validate(item).IsValid)
                throw new InvalidDataException("Stored registry contains an invalid engine manifest.");
        return snapshot;
    }

    private async Task WriteAtomicAsync(TechnologyEngineRegistrySnapshot snapshot, CancellationToken token)
    {
        var directory = Path.GetDirectoryName(_path) ?? throw new InvalidOperationException("Registry path has no parent.");
        Directory.CreateDirectory(directory);
        var temp = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                16_384, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, snapshot, _json, token).ConfigureAwait(false);
                await stream.FlushAsync(token).ConfigureAwait(false);
            }
            File.Move(temp, _path, overwrite: true);
        }
        finally { try { if (File.Exists(temp)) File.Delete(temp); } catch (IOException) { } }
    }
}
