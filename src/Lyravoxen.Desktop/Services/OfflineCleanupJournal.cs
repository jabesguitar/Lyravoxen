using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

internal readonly record struct OfflineCleanupResult(
    int DeletedCount,
    int FailedCount,
    int RetainedCount,
    bool JournalUnavailable);

internal sealed class OfflineCleanupJournal
{
    private static readonly StringComparer PathComparer = StringComparer.OrdinalIgnoreCase;
    private readonly string _filePath;
    private List<string> _pendingPaths = new();
    private bool _isAvailable = true;

    internal OfflineCleanupJournal(string filePath)
    {
        _filePath = filePath;
        if (!File.Exists(filePath)) return;

        try
        {
            var loaded = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(filePath));
            if (loaded is null || loaded.Any(string.IsNullOrWhiteSpace))
                throw new InvalidDataException("A lista de caminhos pendentes está inválida.");
            _pendingPaths = loaded.Distinct(PathComparer).ToList();
        }
        catch (Exception ex)
        {
            _isAvailable = false;
            AppLog.Error("Não foi possível ler a fila de limpeza offline; nenhum áudio será removido.", ex);
        }
    }

    internal IReadOnlyList<string> PendingPaths => _pendingPaths.ToArray();

    internal bool TryRemember(IEnumerable<string> paths)
    {
        if (!_isAvailable) return false;
        var next = _pendingPaths
            .Concat(paths.Where(path => !string.IsNullOrWhiteSpace(path)))
            .Distinct(PathComparer)
            .ToList();
        if (next.Count == _pendingPaths.Count) return true;
        return Persist(next);
    }

    internal bool TryRemove(string path)
    {
        if (!_isAvailable) return false;
        var next = _pendingPaths
            .Where(pending => !PathComparer.Equals(pending, path))
            .ToList();
        return next.Count == _pendingPaths.Count || Persist(next);
    }

    internal OfflineCleanupResult ProcessPending(
        Func<string, bool> canDelete,
        Func<string, bool> delete)
    {
        if (!_isAvailable)
            return new OfflineCleanupResult(0, 0, _pendingPaths.Count, JournalUnavailable: true);

        var deletedCount = 0;
        var failedCount = 0;
        var retainedCount = 0;
        foreach (var path in _pendingPaths.ToArray())
        {
            try
            {
                if (!canDelete(path))
                {
                    retainedCount++;
                    continue;
                }

                if (!delete(path))
                {
                    failedCount++;
                    continue;
                }

                if (TryRemove(path))
                    deletedCount++;
                else
                    failedCount++;
            }
            catch (Exception ex)
            {
                failedCount++;
                AppLog.Error("Não foi possível remover uma cópia offline vencida; o caminho continua na fila de retry.", ex);
            }
        }

        return new OfflineCleanupResult(deletedCount, failedCount, retainedCount, JournalUnavailable: false);
    }

    internal static bool DeleteFileIfExists(string path)
    {
        if (File.Exists(path)) File.Delete(path);
        return !File.Exists(path);
    }

    private bool Persist(List<string> paths)
    {
        var temporaryPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, paths, new JsonSerializerOptions { WriteIndented = true });
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporaryPath, _filePath, overwrite: true);
            _pendingPaths = paths;
            return true;
        }
        catch (Exception ex)
        {
            AppLog.Error("Não foi possível atualizar a fila durável de limpeza offline.", ex);
            try
            {
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
            }
            catch (Exception cleanupException)
            {
                AppLog.Error("Não foi possível limpar o temporário da fila de limpeza offline.", cleanupException);
            }
            return false;
        }
    }
}
