using System.IO;
using System.Text;

namespace Lyravoxen.Services;

public sealed record AiStudioTextAttachmentContent(string FileName, string Text, bool Truncated);

/// <summary>Reads bounded UTF-8 text/code attachments for the text-only local chat model.</summary>
public static class AiStudioTextAttachmentReader
{
    public const int DefaultMaximumCharacters = 12_000;
    public const long DefaultMaximumBytes = 96 * 1024;
    private static readonly HashSet<string> TextExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".md", ".csv", ".json", ".xml", ".yaml", ".yml", ".log",
        ".srt", ".vtt", ".lrc", ".ini", ".toml", ".sql",
        ".cs", ".py", ".js", ".ts", ".html", ".css", ".sh"
    };

    public static async Task<AiStudioTextAttachmentContent> ReadAsync(
        AiStudioAttachment attachment,
        int maximumCharacters = DefaultMaximumCharacters,
        long maximumBytes = DefaultMaximumBytes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        if (maximumCharacters < 1) throw new ArgumentOutOfRangeException(nameof(maximumCharacters));
        if (maximumBytes < 1) throw new ArgumentOutOfRangeException(nameof(maximumBytes));

        var extension = Path.GetExtension(attachment.OriginalFileName);
        if (!TextExtensions.Contains(extension) || attachment.Category is not ("text" or "code"))
            throw new InvalidDataException("Este tipo de anexo não pode ser enviado como texto ao modelo local.");
        var info = new FileInfo(attachment.FilePath);
        if (!info.Exists) throw new FileNotFoundException("O anexo não foi encontrado no armazenamento local.", attachment.FilePath);
        if (info.Length > maximumBytes)
            throw new InvalidDataException("O anexo textual ultrapassa o limite de leitura para o chat local.");

        var bytes = await File.ReadAllBytesAsync(attachment.FilePath, cancellationToken).ConfigureAwait(false);
        string text;
        try { text = new UTF8Encoding(false, true).GetString(bytes); }
        catch (DecoderFallbackException) { throw new InvalidDataException("O anexo textual não está codificado em UTF-8 válido."); }
        if (text.Length > 0 && text[0] == '\uFEFF') text = text[1..];
        var truncated = text.Length > maximumCharacters;
        if (truncated) text = text[..maximumCharacters] + Environment.NewLine + "[conteúdo truncado pelo limite de segurança]";
        return new AiStudioTextAttachmentContent(attachment.OriginalFileName, text, truncated);
    }
}
