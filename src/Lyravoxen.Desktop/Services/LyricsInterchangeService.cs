using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record LyricsInterchangeDocument(string Title, string Artist, string FullLyrics, List<LyricCue> Cues);

/// <summary>Importa/exporta OpenLyrics XML, LRC e TXT sem dependências externas.</summary>
public static class LyricsInterchangeService
{
    public const string OpenLyricsNamespace = "http://openlyrics.info/namespace/2009/song";
    private static readonly Regex LrcTimestamp = new(@"\[(?<minute>\d{1,3}):(?<second>\d{1,2}(?:[.,]\d{1,3})?)\]", RegexOptions.Compiled);

    public static LyricsInterchangeDocument Import(string path, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(content);
        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".lrc" => ImportLrc(content),
            ".xml" => ImportOpenLyrics(content),
            ".txt" => new LyricsInterchangeDocument("", "", NormalizeText(content), new List<LyricCue>()),
            _ => throw new NotSupportedException("Formato não suportado. Use OpenLyrics (.xml), LRC (.lrc) ou texto (.txt).")
        };
    }

    public static LyricsInterchangeDocument ImportLrc(string content)
    {
        var cues = new List<LyricCue>();
        var title = "";
        var artist = "";
        foreach (var raw in (content ?? "").Replace("\r", "").Split('\n'))
        {
            var trimmed = raw.Trim();
            if (trimmed.StartsWith("[ti:", StringComparison.OrdinalIgnoreCase))
            {
                title = trimmed[4..].TrimEnd(']');
                continue;
            }
            if (trimmed.StartsWith("[ar:", StringComparison.OrdinalIgnoreCase))
            {
                artist = trimmed[4..].TrimEnd(']');
                continue;
            }
            var tags = LrcTimestamp.Matches(raw);
            if (tags.Count == 0) continue;
            var lyric = LrcTimestamp.Replace(raw, "").Trim();
            if (lyric.Length == 0) continue;
            foreach (Match tag in tags)
            {
                var minutes = int.Parse(tag.Groups["minute"].Value, CultureInfo.InvariantCulture);
                var seconds = double.Parse(tag.Groups["second"].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
                if (seconds >= 60) continue;
                cues.Add(new LyricCue
                {
                    Seconds = minutes * 60 + seconds,
                    Text = lyric,
                    IsManual = false
                });
            }
        }
        cues = cues.OrderBy(cue => cue.Seconds).ToList();
        var full = cues.Count > 0
            ? string.Join(Environment.NewLine, cues.Select(cue => cue.Text))
            : NormalizeText(content);
        return new LyricsInterchangeDocument(title, artist, full, cues);
    }

    public static LyricsInterchangeDocument ImportOpenLyrics(string content)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var stringReader = new StringReader(content ?? "");
        using var xmlReader = XmlReader.Create(stringReader, settings);
        var document = XDocument.Load(xmlReader, LoadOptions.None);
        var root = document.Root ?? throw new InvalidDataException("O XML não contém uma música OpenLyrics.");
        if (!root.Name.LocalName.Equals("song", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("O arquivo XML não parece ser uma música OpenLyrics.");

        var properties = root.Elements().FirstOrDefault(element => element.Name.LocalName == "properties");
        var title = properties?.Descendants().FirstOrDefault(element => element.Name.LocalName == "title")?.Value.Trim() ?? "";
        var artist = properties?.Descendants().FirstOrDefault(element => element.Name.LocalName == "comment" &&
            element.Value.Trim().StartsWith("Intérprete:", StringComparison.OrdinalIgnoreCase))?.Value.Trim() ?? "";
        if (artist.StartsWith("Intérprete:", StringComparison.OrdinalIgnoreCase))
            artist = artist["Intérprete:".Length..].Trim();

        var lyrics = root.Elements().FirstOrDefault(element => element.Name.LocalName == "lyrics");
        if (lyrics is null) throw new InvalidDataException("O OpenLyrics não contém a seção <lyrics>.");

        var blocks = lyrics.Elements()
            .Where(element => element.Name.LocalName == "verse")
            .Select(element => new OpenVerse(
                (string?)element.Attribute("name") ?? "",
                string.Join(Environment.NewLine, element.Elements()
                    .Where(lines => lines.Name.LocalName == "lines")
                    .SelectMany(ReadOpenLines))))
            .Where(block => !string.IsNullOrWhiteSpace(block.Text))
            .ToList();
        if (blocks.Count == 0) throw new InvalidDataException("Não encontrei versos com texto no arquivo OpenLyrics.");

        var byName = blocks.Where(block => block.Name.Length > 0)
            .GroupBy(block => block.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var orderText = properties?.Descendants().FirstOrDefault(element => element.Name.LocalName == "verseOrder")?.Value ?? "";
        var order = orderText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var execution = order.Length > 0
            ? order.Where(byName.ContainsKey).Select(name => byName[name]).ToList()
            : blocks;
        if (execution.Count == 0) execution = blocks;

        var sections = new List<string>();
        var occurrence = 0;
        foreach (var block in execution)
        {
            occurrence++;
            var label = SectionLabel(block.Name, occurrence);
            sections.Add(label.Length == 0 ? block.Text : "[" + label + "]" + Environment.NewLine + block.Text);
        }

        return new LyricsInterchangeDocument(title, artist, string.Join(Environment.NewLine + Environment.NewLine, sections), new List<LyricCue>());
    }

    public static string ExportOpenLyrics(string title, string artist, string fullLyrics)
    {
        var analysis = LyricsStructureAnalyzer.Analyze(fullLyrics);
        if (analysis.Sections.Count == 0)
            throw new InvalidDataException("Digite a letra antes de exportar.");
        var ns = XNamespace.Get(OpenLyricsNamespace);
        var safeTitle = string.IsNullOrWhiteSpace(title) ? "Sem título" : title.Trim();
        var properties = new XElement(ns + "properties",
            new XElement(ns + "titles", new XElement(ns + "title", safeTitle)));
        if (!string.IsNullOrWhiteSpace(artist))
            properties.Add(new XElement(ns + "comments",
                new XElement(ns + "comment", "Intérprete: " + artist.Trim())));

        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        var counters = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var section in analysis.Sections)
        {
            var code = section.Kind switch
            {
                LyricsSectionKind.Intro => "i",
                LyricsSectionKind.Chorus => "c",
                LyricsSectionKind.Bridge => "b",
                LyricsSectionKind.Outro => "e",
                LyricsSectionKind.Verse => "v",
                _ => "o"
            };
            counters.TryGetValue(code, out var count);
            count++;
            counters[code] = count;
            names[section.SectionId] = code + count.ToString(CultureInfo.InvariantCulture);
        }

        var verseOrder = analysis.ExecutionOrder
            .Where(item => names.ContainsKey(item.SectionId))
            .Select(item => names[item.SectionId]);
        properties.Add(new XElement(ns + "verseOrder", string.Join(" ", verseOrder)));

        var lyricNodes = new List<XElement>();
        foreach (var section in analysis.Sections)
        {
            var lineNodes = new List<object>();
            for (var index = 0; index < section.Lines.Count; index++)
            {
                if (index > 0) lineNodes.Add(new XElement(ns + "br"));
                lineNodes.Add(new XText(section.Lines[index]));
            }
            var lineElement = new XElement(ns + "lines", lineNodes);
            lyricNodes.Add(new XElement(ns + "verse",
                new XAttribute("name", names[section.SectionId]),
                lineElement));
        }

        var song = new XElement(ns + "song",
            new XAttribute("version", "0.9"),
            new XAttribute(XNamespace.Xml + "lang", "pt-BR"),
            new XAttribute("createdIn", "Lyravoxen"),
            new XAttribute("modifiedIn", "Lyravoxen"),
            new XAttribute("modifiedDate", DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture)),
            properties,
            new XElement(ns + "lyrics", lyricNodes));
        var document = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), song);
        return document.ToString();
    }

    public static string ExportLrc(IEnumerable<LyricCue> cues)
    {
        var ordered = (cues ?? Enumerable.Empty<LyricCue>())
            .Where(cue => cue.Seconds >= 0 && !string.IsNullOrWhiteSpace(cue.Text))
            .OrderBy(cue => cue.Seconds)
            .ToList();
        if (ordered.Count == 0) throw new InvalidDataException("Ainda não existem frases com tempo para exportar em LRC.");
        var output = new StringBuilder();
        foreach (var cue in ordered)
        {
            var totalCentiseconds = (long)Math.Round(cue.Seconds * 100, MidpointRounding.AwayFromZero);
            var minutes = totalCentiseconds / 6000;
            var seconds = totalCentiseconds % 6000 / 100d;
            output.Append('[')
                .Append(minutes.ToString("00", CultureInfo.InvariantCulture))
                .Append(':')
                .Append(seconds.ToString("00.00", CultureInfo.InvariantCulture))
                .Append(']')
                .Append(cue.Text.Replace("\r", "").Replace("\n", " / "))
                .AppendLine();
        }
        return output.ToString();
    }

    public static string ExportText(string fullLyrics) => NormalizeText(fullLyrics);

    private static IEnumerable<string> ReadOpenLines(XElement element)
    {
        var lines = new List<string>();
        var current = new StringBuilder();
        void Flush()
        {
            var line = current.ToString().Trim();
            if (line.Length > 0) lines.Add(line);
            current.Clear();
        }
        foreach (var node in element.Nodes())
        {
            if (node is XElement child && child.Name.LocalName == "br")
            {
                Flush();
            }
            else if (node is XText text)
            {
                var parts = text.Value.Replace("\r", "").Split('\n');
                for (var i = 0; i < parts.Length; i++)
                {
                    if (i > 0) Flush();
                    current.Append(parts[i]);
                }
            }
        }
        Flush();
        return lines;
    }

    private static string SectionLabel(string name, int occurrence)
    {
        var prefix = new string((name ?? "").TakeWhile(char.IsLetter).ToArray()).ToLowerInvariant();
        var number = new string((name ?? "").SkipWhile(char.IsLetter).ToArray());
        return prefix switch
        {
            "c" => "Coro",
            "v" => "Verso " + (number.Length > 0 ? number : occurrence.ToString(CultureInfo.InvariantCulture)),
            "b" => "Ponte",
            "i" => "Introdução",
            "e" or "o" => "Final",
            "p" => "Pré-refrão",
            _ => ""
        };
    }

    private static string NormalizeText(string? value) =>
        string.Join(Environment.NewLine,
            (value ?? "").Replace("\r\n", "\n").Replace('\r', '\n')
                .Split('\n').Select(line => line.TrimEnd())).Trim();
    private sealed record OpenVerse(string Name, string Text);
}
