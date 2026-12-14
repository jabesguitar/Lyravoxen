using System.IO;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Local, recording-scoped operator decision. A hold never deletes or edits a
/// library record, a profile, an audio file, or another recording's lyrics.
/// The first rejected record is retained locally for recovery, even after release.
/// </summary>
internal sealed class RecordingLyricsHoldStore
{
    internal sealed record Entry(bool Held, DateTimeOffset ChangedUtc, string OriginalSnapshot);
    private readonly string _path;
    private readonly object _gate = new();
    private Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private bool _readFailed;
    internal static RecordingLyricsHoldStore Shared { get; } = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Lyravoxen", "recording-lyrics-holds.json"));
    internal const string ReviewMessage =
        "Letra desta gravação suspensa para conferência. A música pode tocar; projeção de letra bloqueada.";

    internal RecordingLyricsHoldStore(string path)
    {
        _path = Path.GetFullPath(path);
        try
        {
            if (File.Exists(_path))
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, Entry>>(File.ReadAllText(_path));
                if (loaded is null || loaded.Any(pair => string.IsNullOrWhiteSpace(pair.Key) || pair.Value is null))
                    throw new InvalidDataException("Registro de suspensão inválido.");
                _entries = new(loaded, StringComparer.Ordinal);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            _readFailed = true;
            AppLog.Error("Não foi possível ler as suspensões de letras; aplicação automática bloqueada até recuperação.", ex);
        }
    }

    internal bool IsHeld(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        lock (_gate) return _readFailed || (_entries.TryGetValue(id, out var entry) && entry.Held);
    }

    // Never replay older cache results for a recording that has been held, even
    // after release. Keep the original audit entry rather than deleting the key.
    internal bool WasHeld(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        lock (_gate) return _readFailed || _entries.ContainsKey(id);
    }

    internal bool SetHeld(string id, bool held, LibraryVideo? original = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        lock (_gate)
        {
            if (_readFailed) throw new InvalidOperationException("Arquivo de suspensão precisa ser recuperado; não será sobrescrito.");
            if (!held && !_entries.ContainsKey(id)) return false;
            var previous = _entries.TryGetValue(id, out var existing) ? existing : null;
            var snapshot = previous?.OriginalSnapshot ?? (original is null ? "" : JsonSerializer.Serialize(original));
            var next = new Dictionary<string, Entry>(_entries, StringComparer.Ordinal)
            {
                [id] = new(held, DateTimeOffset.UtcNow, snapshot)
            };
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            var temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonSerializer.Serialize(next));
                File.Move(temporary, _path, overwrite: true);
                _entries = next;
                return true;
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
