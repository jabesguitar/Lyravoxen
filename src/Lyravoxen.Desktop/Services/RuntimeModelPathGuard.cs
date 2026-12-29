using System;
using System.IO;
using System.Linq;

namespace Lyravoxen.Services;

/// <summary>Resolves a model snapshot only when every path segment stays inside DataRoot.</summary>
public static class RuntimeModelPathGuard
{
    public static string ResolveContainedDirectory(string dataRoot, string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);

        if (Path.IsPathRooted(relativePath) || relativePath.StartsWith("/", StringComparison.Ordinal) ||
            relativePath.StartsWith("\\", StringComparison.Ordinal))
            throw new InvalidDataException("O caminho do modelo precisa ser relativo à pasta de dados.");

        var segments = relativePath.Replace('\\', '/').Split('/');
        if (segments.Length == 0 || segments.Any(segment =>
            string.IsNullOrWhiteSpace(segment) || segment == "." || segment == ".." ||
            segment.Contains(':') || segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
            throw new InvalidDataException("O caminho do modelo contém segmento inválido ou tentativa de traversal.");

        var root = Path.GetFullPath(dataRoot)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("A pasta de dados do Lyravoxen não existe.");

        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("A pasta de dados não pode ser um link/reparse point.");

        var full = Path.GetFullPath(Path.Combine(new[] { root }.Concat(segments).ToArray()));
        var prefix = root + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!full.StartsWith(prefix, comparison))
            throw new InvalidDataException("Caminho do modelo sai da pasta de dados do Lyravoxen.");

        var current = root;
        foreach (var segment in segments)
        {
            current = Path.Combine(current, segment);
            if (!Directory.Exists(current))
                throw new DirectoryNotFoundException("Uma pasta do snapshot do modelo não existe.");
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("O caminho do modelo atravessa um link/reparse point não permitido.");
        }
        return full;
    }
}
