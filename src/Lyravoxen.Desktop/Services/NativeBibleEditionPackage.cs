using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

// Metadata only. A listed edition is not a downloaded or licensed edition.
public static class NativeBibleEditionCatalog
{
    public const string PreferredEdition = "arc-2009";
    public static IReadOnlyList<string> RequestedIds { get; } = Array.AsReadOnly(new[]
    {
        PreferredEdition, "acf-2011", "ara-1993", "ara-strong", "nvi", "nvt", "kja", "bkj-1611", "naa-2017"
    });
}

// The caller must obtain this descriptor from a separately verified, authorized source.
// A matching hash checks integrity, not the truth of a license or the accuracy of an edition.
public sealed record NativeBibleApproval(string EditionId, string Revision, string ExpectedSha256,
    string SourceUrl, string PermissionReference, bool OfflineProjectionAllowed, bool StrongAlignmentAllowed);

public sealed record NativeBibleStrongLink(int Offset, int Length, string Word, string Number);
public sealed record NativeBibleVerse(int Number, string Text, NativeBibleStrongLink[]? Strong);
public sealed record NativeBibleChapter(int Book, int Chapter, NativeBibleVerse[] Verses);
public sealed record NativeBiblePayload(string EditionId, string Revision, string Copyright,
    NativeBibleChapter[] Chapters);

/// <summary>Strict, in-memory, edition-specific index. No network, no text substitution,
/// no automatic promotion. Full chapter coverage is structural, not textual certification.</summary>
public sealed class NativeBibleEditionPackage
{
    private readonly Dictionary<(int Book, int Chapter), Dictionary<int, NativeBibleVerse>> _index;
    public string EditionId { get; }
    public string Revision { get; }
    public string Copyright { get; }
    private NativeBibleEditionPackage(NativeBiblePayload payload,
        Dictionary<(int, int), Dictionary<int, NativeBibleVerse>> index)
    {
        EditionId = payload.EditionId;
        Revision = payload.Revision;
        Copyright = payload.Copyright;
        _index = index;
    }

    public static NativeBibleEditionPackage Load(byte[] bytes, NativeBibleApproval approval)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        ArgumentNullException.ThrowIfNull(approval);
        if (!NativeBibleEditionCatalog.RequestedIds.Contains(approval.EditionId, StringComparer.Ordinal) ||
            string.IsNullOrWhiteSpace(approval.Revision) || string.IsNullOrWhiteSpace(approval.PermissionReference) ||
            !approval.OfflineProjectionAllowed ||
            !Uri.TryCreate(approval.SourceUrl, UriKind.Absolute, out var source) || source.Scheme != Uri.UriSchemeHttps)
            throw new InvalidDataException("Edição ou autorização offline não qualificada.");
        if (bytes.Length == 0 || bytes.Length > 128 * 1024 * 1024 ||
            string.IsNullOrWhiteSpace(approval.ExpectedSha256) ||
            !string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), approval.ExpectedSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Integridade do pacote bíblico não confirmada.");
        // No lossy decoding or normalization of Scripture.
        var json = new UTF8Encoding(false, true).GetString(bytes);
        var payload = JsonSerializer.Deserialize<NativeBiblePayload>(json, new JsonSerializerOptions
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidDataException("Pacote vazio.");
        if (!string.Equals(payload.EditionId, approval.EditionId, StringComparison.Ordinal) ||
            !string.Equals(payload.Revision, approval.Revision, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(payload.Copyright) || payload.Chapters is null)
            throw new InvalidDataException("Identidade ou crédito editorial divergente.");

        var index = new Dictionary<(int, int), Dictionary<int, NativeBibleVerse>>();
        var strongCount = 0;
        foreach (var chapter in payload.Chapters)
        {
            if (chapter is null || chapter.Book < 1 || chapter.Book > BibleReferenceParser.Books.Count ||
                chapter.Chapter < 1 || chapter.Chapter > BibleReferenceParser.Books[chapter.Book - 1].Chapters ||
                chapter.Verses is null || chapter.Verses.Length == 0)
                throw new InvalidDataException("Livro ou capítulo inválido.");
            var verses = new Dictionary<int, NativeBibleVerse>();
            var previous = 0;
            foreach (var verse in chapter.Verses)
            {
                // Missing verse numbers are kept missing, never renumbered or filled from another edition.
                if (verse is null || verse.Number <= previous || verse.Number > 999 ||
                    string.IsNullOrWhiteSpace(verse.Text) || verse.Text.Contains('\uFFFD') ||
                    verse.Text.Any(c => char.IsControl(c) && c is not '\n' and not '\r' and not '\t'))
                    throw new InvalidDataException("Versículo inválido, duplicado ou fora da ordem editorial.");
                previous = verse.Number;
                foreach (var link in verse.Strong ?? Array.Empty<NativeBibleStrongLink>())
                {
                    if (!approval.StrongAlignmentAllowed || link is null || link.Offset < 0 || link.Length <= 0 ||
                        link.Offset > verse.Text.Length - link.Length || link.Word is null ||
                        !verse.Text.AsSpan(link.Offset, link.Length).SequenceEqual(link.Word.AsSpan()) ||
                        link.Number is null || !Regex.IsMatch(link.Number, @"\A[HG][1-9][0-9]{0,4}\z", RegexOptions.CultureInvariant))
                        throw new InvalidDataException("Vínculo Strong sem autorização ou incompatível com o texto.");
                    strongCount++;
                }
                verses.Add(verse.Number, verse);
            }
            if (!index.TryAdd((chapter.Book, chapter.Chapter), verses))
                throw new InvalidDataException("Capítulo duplicado.");
        }
        foreach (var book in BibleReferenceParser.Books)
            for (var chapter = 1; chapter <= book.Chapters; chapter++)
                if (!index.ContainsKey((book.Number, chapter)))
                    throw new InvalidDataException("Pacote sem cobertura dos capítulos esperados.");
        if (approval.EditionId == "ara-strong" && strongCount == 0)
            throw new InvalidDataException("Edição Strong sem vínculos editoriais.");
        return new NativeBibleEditionPackage(payload, index);
    }

    // Reader/projection adapters consume explicit editorial verse numbers.
    // No array index is treated as a verse number and no range is clamped.
    public IReadOnlyList<(int Number, string Text)> GetChapter(int book, int chapter) =>
        _index.TryGetValue((book, chapter), out var verses)
            ? Array.AsReadOnly(verses.Values.OrderBy(item => item.Number)
                .Select(item => (item.Number, item.Text)).ToArray())
            : Array.Empty<(int, string)>();

    public bool TryGetRange(int book, int chapter, int first, int last,
        out IReadOnlyList<(int Number, string Text)> selection)
    {
        selection = Array.Empty<(int, string)>();
        if (first < 1 || last < first || last > 999 ||
            !_index.TryGetValue((book, chapter), out var verses)) return false;
        var result = new List<(int, string)>(last - first + 1);
        for (var number = first; number <= last; number++)
        {
            if (!verses.TryGetValue(number, out var item)) return false;
            result.Add((item.Number, item.Text));
        }
        selection = result.AsReadOnly();
        return true;
    }

    public string? GetText(int book, int chapter, int verse) =>
        _index.TryGetValue((book, chapter), out var verses) && verses.TryGetValue(verse, out var item)
            ? item.Text : null;

    public IReadOnlyList<NativeBibleStrongLink> GetStrong(int book, int chapter, int verse) =>
        _index.TryGetValue((book, chapter), out var verses) && verses.TryGetValue(verse, out var item)
            ? Array.AsReadOnly(item.Strong ?? Array.Empty<NativeBibleStrongLink>())
            : Array.Empty<NativeBibleStrongLink>();
}
