using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record AiStudioAttachment(
    string Id,
    string OriginalFileName,
    string StoredFileName,
    string FilePath,
    string MediaType,
    string Category,
    long SizeBytes,
    string Sha256,
    DateTimeOffset ImportedAtUtc);

/// <summary>
/// Safe, local-only intake for AI Studio source files and generated artifacts.
/// This service stores bytes and verified metadata; it does not execute or render attachments.
/// </summary>
public static class AiStudioAttachmentStore
{
    public const long DefaultMaximumFileBytes = 512L * 1024 * 1024;
    private const int BufferSize = 128 * 1024;

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp", ".tif", ".tiff" };
    private static readonly HashSet<string> AudioExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".wav", ".mp3", ".flac", ".ogg", ".opus", ".m4a", ".aac" };
    private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".mp4", ".mov", ".m4v", ".mkv", ".webm", ".avi" };
    private static readonly HashSet<string> DocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".docx", ".xlsx", ".pptx", ".rtf" };
    private static readonly HashSet<string> DataExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".txt", ".md", ".csv", ".json", ".xml", ".yaml", ".yml", ".log", ".srt", ".vtt", ".lrc", ".ini", ".toml", ".sql" };
    private static readonly HashSet<string> CodeExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".cs", ".py", ".js", ".ts", ".html", ".css", ".sh" };

    public static async Task<AiStudioAttachment> ImportAsync(
        string sourcePath,
        string storageRoot,
        long maximumFileBytes = DefaultMaximumFileBytes,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
            throw new ArgumentException("Informe o caminho do arquivo.", nameof(sourcePath));
        var info = new FileInfo(sourcePath);
        if (!info.Exists)
            throw new FileNotFoundException("O arquivo selecionado não existe.", sourcePath);
        if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Links simbólicos e pontos de reparse não são aceitos como anexos.");
        if (info.Length > maximumFileBytes)
            throw new InvalidDataException("O arquivo ultrapassa o limite permitido de " + maximumFileBytes + " bytes.");

        await using var input = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read,
            BufferSize, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return await ImportStreamAsync(input, info.Name, storageRoot, maximumFileBytes, cancellationToken)
            .ConfigureAwait(false);
    }

    public static async Task<AiStudioAttachment> ImportStreamAsync(
        Stream input,
        string originalFileName,
        string storageRoot,
        long maximumFileBytes = DefaultMaximumFileBytes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!input.CanRead) throw new ArgumentException("O fluxo não permite leitura.", nameof(input));
        if (maximumFileBytes <= 0) throw new ArgumentOutOfRangeException(nameof(maximumFileBytes));
        if (string.IsNullOrWhiteSpace(storageRoot)) throw new ArgumentException("Informe a pasta de armazenamento.", nameof(storageRoot));

        var safeName = SanitizeFileName(originalFileName);
        var extension = Path.GetExtension(safeName);
        var prefix = new byte[32];
        // Streams may return fewer bytes than requested without reaching EOF.
        // Fill the signature buffer before format detection, preserving every byte.
        var prefixLength = 0;
        while (prefixLength < prefix.Length)
        {
            var read = await input.ReadAsync(prefix.AsMemory(prefixLength), cancellationToken).ConfigureAwait(false);
            if (read == 0) break;
            prefixLength += read;
            if (prefixLength > maximumFileBytes)
                throw new InvalidDataException("O arquivo ultrapassa o limite permitido.");
        }
        var (category, mediaType) = DetectType(extension, prefix.AsSpan(0, prefixLength));

        var id = Guid.NewGuid().ToString("N");
        var directory = Path.GetFullPath(storageRoot);
        Directory.CreateDirectory(directory);
        var storedName = id + "_" + safeName;
        var destination = Path.Combine(directory, storedName);
        var temporary = destination + ".partial";
        var manifestPath = destination + ".json";
        long total = prefixLength;

        try
        {
            if (total > maximumFileBytes)
                throw new InvalidDataException("O arquivo ultrapassa o limite permitido.");
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                BufferSize, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                if (prefixLength > 0)
                {
                    await output.WriteAsync(prefix.AsMemory(0, prefixLength), cancellationToken).ConfigureAwait(false);
                    hash.AppendData(prefix.AsSpan(0, prefixLength));
                }

                var buffer = new byte[BufferSize];
                while (true)
                {
                    var read = await input.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
                    if (read == 0) break;
                    total += read;
                    if (total > maximumFileBytes)
                        throw new InvalidDataException("O arquivo ultrapassa o limite permitido de " + maximumFileBytes + " bytes.");
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                    hash.AppendData(buffer.AsSpan(0, read));
                }
                await output.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            var attachment = new AiStudioAttachment(id, safeName, storedName, destination, mediaType,
                category, total, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(), DateTimeOffset.UtcNow);
            var manifestTemporary = manifestPath + ".partial";
            await File.WriteAllTextAsync(manifestTemporary, JsonSerializer.Serialize(attachment), Encoding.UTF8, cancellationToken)
                .ConfigureAwait(false);
            File.Move(temporary, destination, overwrite: false);
            File.Move(manifestTemporary, manifestPath, overwrite: false);
            return attachment;
        }
        catch
        {
            TryDelete(temporary);
            TryDelete(manifestPath + ".partial");
            TryDelete(destination);
            TryDelete(manifestPath);
            throw;
        }
    }

    public static bool IsSupportedExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName ?? "");
        return ImageExtensions.Contains(extension) || AudioExtensions.Contains(extension) ||
            VideoExtensions.Contains(extension) || DocumentExtensions.Contains(extension) ||
            DataExtensions.Contains(extension) || CodeExtensions.Contains(extension) ||
            extension.Equals(".mid", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".midi", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".zip", StringComparison.OrdinalIgnoreCase);
    }

    private static (string Category, string MediaType) DetectType(string extension, ReadOnlySpan<byte> bytes)
    {
        if (!IsSupportedExtension(extension))
            throw new InvalidDataException("Formato não permitido para anexos: " + extension);

        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase) &&
            bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            return ("image", "image/png");
        if ((extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)) &&
            bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return ("image", "image/jpeg");
        if (extension.Equals(".gif", StringComparison.OrdinalIgnoreCase) &&
            (Encoding.ASCII.GetString(bytes[..Math.Min(bytes.Length, 6)]) is "GIF87a" or "GIF89a"))
            return ("image", "image/gif");
        if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase) && IsRiff(bytes, "WEBP"))
            return ("image", "image/webp");
        if (extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase) && bytes.Length >= 2 && bytes[0] == 0x42 && bytes[1] == 0x4D)
            return ("image", "image/bmp");
        if ((extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) || extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase)) &&
            (bytes.StartsWith(new byte[] { 0x49, 0x49, 0x2A, 0x00 }) || bytes.StartsWith(new byte[] { 0x4D, 0x4D, 0x00, 0x2A })))
            return ("image", "image/tiff");

        if (extension.Equals(".wav", StringComparison.OrdinalIgnoreCase) && IsRiff(bytes, "WAVE"))
            return ("audio", "audio/wav");
        if (extension.Equals(".flac", StringComparison.OrdinalIgnoreCase) && bytes.StartsWith("fLaC"u8))
            return ("audio", "audio/flac");
        if ((extension.Equals(".ogg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".opus", StringComparison.OrdinalIgnoreCase)) &&
            bytes.StartsWith("OggS"u8))
            return ("audio", extension.Equals(".opus", StringComparison.OrdinalIgnoreCase) ? "audio/opus" : "audio/ogg");
        if (extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase) &&
            (bytes.StartsWith("ID3"u8) || (bytes.Length >= 2 && bytes[0] == 0xFF && (bytes[1] & 0xE0) == 0xE0)))
            return ("audio", "audio/mpeg");
        if ((extension.Equals(".m4a", StringComparison.OrdinalIgnoreCase) || extension.Equals(".aac", StringComparison.OrdinalIgnoreCase)) &&
            (HasFtyp(bytes) || (bytes.Length >= 2 && bytes[0] == 0xFF && (bytes[1] & 0xF6) == 0xF0)))
            return ("audio", extension.Equals(".m4a", StringComparison.OrdinalIgnoreCase) ? "audio/mp4" : "audio/aac");

        if ((extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase) || extension.Equals(".mov", StringComparison.OrdinalIgnoreCase) ||
             extension.Equals(".m4v", StringComparison.OrdinalIgnoreCase)) && HasFtyp(bytes))
            return ("video", extension.Equals(".mov", StringComparison.OrdinalIgnoreCase) ? "video/quicktime" : "video/mp4");
        if ((extension.Equals(".mkv", StringComparison.OrdinalIgnoreCase) || extension.Equals(".webm", StringComparison.OrdinalIgnoreCase)) &&
            bytes.StartsWith(new byte[] { 0x1A, 0x45, 0xDF, 0xA3 }))
            return ("video", extension.Equals(".webm", StringComparison.OrdinalIgnoreCase) ? "video/webm" : "video/x-matroska");
        if (extension.Equals(".avi", StringComparison.OrdinalIgnoreCase) && IsRiff(bytes, "AVI "))
            return ("video", "video/x-msvideo");

        if (extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase) && bytes.StartsWith("%PDF-"u8))
            return ("document", "application/pdf");
        if ((extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) ||
             extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) ||
             extension.Equals(".pptx", StringComparison.OrdinalIgnoreCase) ||
             extension.Equals(".zip", StringComparison.OrdinalIgnoreCase)) &&
            bytes.StartsWith(new byte[] { 0x50, 0x4B, 0x03, 0x04 }))
            return (extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) ? "archive" : "document",
                extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) ? "application/zip" :
                extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document" :
                extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" :
                "application/vnd.openxmlformats-officedocument.presentationml.presentation");
        if (extension.Equals(".mid", StringComparison.OrdinalIgnoreCase) || extension.Equals(".midi", StringComparison.OrdinalIgnoreCase))
        {
            if (bytes.StartsWith("MThd"u8)) return ("audio-data", "audio/midi");
            throw new InvalidDataException("O conteúdo não corresponde a um arquivo MIDI.");
        }
        if (extension.Equals(".rtf", StringComparison.OrdinalIgnoreCase) && bytes.StartsWith("{\\rtf"u8))
            return ("document", "application/rtf");

        if (DataExtensions.Contains(extension) || CodeExtensions.Contains(extension))
        {
            if (bytes.Contains((byte)0))
                throw new InvalidDataException("O arquivo textual contém bytes nulos e não será tratado como texto.");
            try
            {
                // The 32-byte signature prefix can end in the middle of a valid UTF-8 code point.
                // A non-flushing decoder validates complete sequences without rejecting that boundary;
                // the full file is decoded strictly by AiStudioTextAttachmentReader before model use.
                var decoder = new UTF8Encoding(false, true).GetDecoder();
                var prefixBytes = bytes.ToArray();
                var prefixChars = new char[prefixBytes.Length];
                decoder.Convert(prefixBytes, 0, prefixBytes.Length, prefixChars, 0, prefixChars.Length,
                    flush: false, out _, out _, out _);
            }
            catch (DecoderFallbackException) { throw new InvalidDataException("O arquivo textual não contém um cabeçalho UTF-8 válido."); }
            return (CodeExtensions.Contains(extension) ? "code" : "text", "text/plain");
        }

        throw new InvalidDataException("A assinatura do arquivo não corresponde ao formato informado.");
    }

    private static bool IsRiff(ReadOnlySpan<byte> bytes, string kind) =>
        bytes.Length >= 12 && bytes[..4].SequenceEqual("RIFF"u8) &&
        bytes.Slice(8, 4).SequenceEqual(Encoding.ASCII.GetBytes(kind));

    private static bool HasFtyp(ReadOnlySpan<byte> bytes) =>
        bytes.Length >= 8 && bytes.Slice(4, 4).SequenceEqual("ftyp"u8);

    private static string SanitizeFileName(string fileName)
    {
        var name = Path.GetFileName(fileName ?? "").Trim();
        if (name.Length == 0 || name is "." or "..")
            throw new InvalidDataException("Nome de arquivo inválido.");
        var invalid = Path.GetInvalidFileNameChars().ToHashSet();
        var safe = new string(name.Select(ch => invalid.Contains(ch) || char.IsControl(ch) ? '_' : ch).ToArray());
        if (safe.Length > 120) safe = safe[^120..];
        if (!IsSupportedExtension(safe))
            throw new InvalidDataException("Extensão não permitida para anexos: " + Path.GetExtension(safe));
        return safe;
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
