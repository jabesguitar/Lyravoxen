using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record LyricsInterchangeDocument(
    string Title, string Composer, string Artist, string FullLyrics, List<LyricCue> Cues)
{
    public string CopyrightNotice { get; init; } = "";
    public string CcliSongNumber { get; init; } = "";
}

/// <summary>Intercâmbio aberto: OpenLyrics XML, OpenSong XML, LRC, SRT e TXT.</summary>
public static class LyricsInterchangeService
{
    public const string OpenLyricsNamespace = "http://openlyrics.info/namespace/2009/song";
    private static readonly Regex LrcTimestamp = new(@"\[(?<minute>\d{1,3}):(?<second>\d{1,2}(?:[.,]\d{1,3})?)\]", RegexOptions.Compiled);
    private static readonly Regex SrtBlock = new(
        @"(?m)^\s*(?:\d+\s*\r?\n)?(?<start>\d{2}:\d{2}:\d{2}[,.]\d{3})\s*-->\s*(?<end>\d{2}:\d{2}:\d{2}[,.]\d{3})[^\r\n]*\r?\n(?<text>.*?)(?=\r?\n\s*\r?\n|\z)",
        RegexOptions.Compiled | RegexOptions.Singleline);

    public static LyricsInterchangeDocument Import(string path, string content, string requestedTrack = "", string requestedArtist = "")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(content);
        var extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension == ".xml" || extension == ".song")
        {
            using var stringReader = new StringReader(content);
            using var reader = XmlReader.Create(stringReader, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            });
            var root = XDocument.Load(reader).Root
                ?? throw new InvalidDataException("O arquivo XML não contém uma música.");
            return root.Elements().Any(element => element.Name.LocalName == "properties")
                ? ImportOpenLyricsDocument(root)
                : ImportOpenSongDocument(root);
        }

        return extension switch
        {
            ".lrc" => ImportLrc(content),
            ".srt" => ImportSrt(content),
            ".usr" or ".bin" => ImportCcliUsr(content),
            ".txt" when LooksLikeCcliText(content) => ImportCcliText(content),
            ".txt" => new LyricsInterchangeDocument("", "", "", NormalizeText(content), new List<LyricCue>()),
            ".json" => ImportPublicDomainJson(content, requestedTrack, requestedArtist),
            _ => throw new NotSupportedException("Use OpenLyrics/OpenSong XML, SongSelect .USR/.BIN/.TXT, LRC, SRT ou TXT.")
        };
    }

    /// <summary>Interpreta um arquivo oficial CCLI SongSelect USR/BIN, sem login ou download automatizado.</summary>
    public static LyricsInterchangeDocument ImportCcliUsr(string content)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var text = (content ?? "").TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            var separator = line.IndexOf('=');
            if (separator <= 0) continue;
            var key = line[..separator].Trim();
            if (key is "Title" or "Author" or "Copyright" or "Admin" or "Fields" or "Words" or "Themes")
                values[key] = line[(separator + 1)..].Trim();
        }

        string Read(string key) => values.TryGetValue(key, out var value) ? value : "";
        var title = Read("Title");
        var author = Read("Author");
        var copyright = Read("Copyright");
        var fieldsRaw = Read("Fields");
        var wordsRaw = Read("Words");
        var ccliMatch = Regex.Match(text, @"(?m)^\[S\s+A?(?<number>\d+)\]\s*$");
        var ccliNumber = ccliMatch.Success ? ccliMatch.Groups["number"].Value : "";

        if (title.Length == 0 || fieldsRaw.Length == 0 || wordsRaw.Length == 0)
            throw new InvalidDataException("O arquivo SongSelect .USR/.BIN está incompleto: precisa conter Title, Fields e Words.");

        var fields = SplitCcliParts(fieldsRaw);
        var words = SplitCcliParts(wordsRaw);
        if (fields.Count == 0 || words.Count == 0)
            throw new InvalidDataException("O arquivo SongSelect não contém estrofes/versos importáveis.");

        var sections = new List<string>();
        var count = Math.Min(fields.Count, words.Count);
        for (var index = 0; index < count; index++)
        {
            var label = NormalizeCcliSection(fields[index]);
            var verseText = DecodeCcliLyrics(words[index]);
            if (verseText.Length == 0) continue;

            // Alguns USR antigos colocam um marcador entre parênteses na primeira linha.
            var firstLine = verseText.Split('\n', 2)[0].Trim();
            if (firstLine.StartsWith("(PRE-CHORUS", StringComparison.OrdinalIgnoreCase))
            {
                label = "Pré-refrão";
                verseText = verseText.Contains('\n') ? verseText[(verseText.IndexOf('\n') + 1)..].Trim() : "";
            }
            else if (firstLine.StartsWith("(BRIDGE", StringComparison.OrdinalIgnoreCase))
            {
                label = "Ponte";
                verseText = verseText.Contains('\n') ? verseText[(verseText.IndexOf('\n') + 1)..].Trim() : "";
            }
            else if (firstLine.StartsWith('(') && verseText.Contains('\n'))
            {
                verseText = verseText[(verseText.IndexOf('\n') + 1)..].Trim();
            }

            if (verseText.Length == 0) continue;
            sections.Add("[" + label + "]" + Environment.NewLine + verseText);
        }

        if (sections.Count == 0)
            throw new InvalidDataException("Não consegui extrair os versos do arquivo SongSelect.");

        return new LyricsInterchangeDocument(title, author, "", string.Join(Environment.NewLine + Environment.NewLine, sections),
            new List<LyricCue>())
        {
            CopyrightNotice = copyright,
            CcliSongNumber = ccliNumber
        };
    }

    /// <summary>Importa o TXT oficial do SongSelect: título, descritores de seção, letra e rodapé de direitos.</summary>
    public static LyricsInterchangeDocument ImportCcliText(string content)
    {
        var lines = (content ?? "").TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n')
            .Split('\n').Select(line => line.Trim()).ToList();
        while (lines.Count > 0 && lines[0].Length == 0) lines.RemoveAt(0);
        if (lines.Count < 3) throw new InvalidDataException("O TXT SongSelect não contém título e seções suficientes.");

        var title = lines[0];
        var footerIndex = lines.FindIndex(1, line => line.StartsWith("CCLI", StringComparison.OrdinalIgnoreCase));
        if (footerIndex < 0) footerIndex = lines.Count;

        var sections = new List<string>();
        var cursor = 1;
        while (cursor < footerIndex)
        {
            while (cursor < footerIndex && lines[cursor].Length == 0) cursor++;
            if (cursor >= footerIndex) break;

            var heading = lines[cursor++];
            if (heading.StartsWith("CCLI", StringComparison.OrdinalIgnoreCase)) break;

            // Formato oficial usa Verse 1 / Chorus 1 / Bridge 1; mantém também rótulos localizados.
            var label = NormalizeCcliSection(heading);
            var body = new List<string>();
            while (cursor < footerIndex && lines[cursor].Length > 0)
                body.Add(lines[cursor++]);
            if (body.Count > 0)
                sections.Add("[" + label + "]" + Environment.NewLine + string.Join(Environment.NewLine, body));
        }

        var footer = lines.Skip(Math.Min(footerIndex, lines.Count))
            .Where(line => line.Length > 0)
            .ToList();
        var number = footer.FirstOrDefault(line => line.StartsWith("CCLI", StringComparison.OrdinalIgnoreCase)) ?? "";
        var ccliMatch = Regex.Match(number, @"(?i)CCLI[^0-9]*(?<number>\d+)");
        var ccliNumber = ccliMatch.Success ? ccliMatch.Groups["number"].Value : "";

        var metadata = footer.Where(line => !line.StartsWith("CCLI", StringComparison.OrdinalIgnoreCase) &&
                                            !line.Contains("All rights reserved", StringComparison.OrdinalIgnoreCase) &&
                                            !line.Contains("For use solely", StringComparison.OrdinalIgnoreCase) &&
                                            !line.Contains("SongSelect Terms", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var copyright = "";
        var author = "";
        if (metadata.Count > 0 && (metadata[0].StartsWith("©", StringComparison.Ordinal) ||
            metadata[0].StartsWith("(c)", StringComparison.OrdinalIgnoreCase)))
        {
            copyright = metadata[0];
            if (metadata.Count > 1) author = metadata[1];
        }
        else
        {
            if (metadata.Count > 0) author = metadata[0];
            if (metadata.Count > 1) copyright = metadata[1];
        }

        if (sections.Count == 0)
            throw new InvalidDataException("Não encontrei os blocos de letra no TXT SongSelect.");
        return new LyricsInterchangeDocument(title, author, "", string.Join(Environment.NewLine + Environment.NewLine, sections),
            new List<LyricCue>())
        {
            CopyrightNotice = copyright,
            CcliSongNumber = ccliNumber
        };
    }

    private static bool LooksLikeCcliText(string content)
    {
        var lines = (content ?? "").Replace("\r", "").Split('\n');
        return lines.Any(line => line.TrimStart().StartsWith("CCLI", StringComparison.OrdinalIgnoreCase)) &&
               lines.Any(line => Regex.IsMatch(line.Trim(), @"^(Verse|Vers|Chorus|Ch|Bridge|Br|Pre-Chorus|Pré-refrão)\b",
                   RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
    }

    private static List<string> SplitCcliParts(string value)
    {
        // Official SongSelect USR encodes field separators as /t; tolerate real tabs too.
        return Regex.Split(value ?? "", @"/t|\t", RegexOptions.IgnoreCase)
            .Select(part => part.Trim())
            .ToList();
    }

    private static string DecodeCcliLyrics(string value) =>
        (value ?? "").Replace("/n/t", "\n", StringComparison.OrdinalIgnoreCase)
            .Replace("/n", "\n", StringComparison.OrdinalIgnoreCase)
            .Replace(" | ", "\n")
            .Replace("\\n", "\n")
            .Trim();

    private static string NormalizeCcliSection(string raw)
    {
        var value = (raw ?? "").Trim().Trim('[', ']', ':');
        var normalized = Regex.Replace(value.Normalize(NormalizationForm.FormD), @"\p{Mn}", "")
            .ToLowerInvariant();
        var number = Regex.Match(normalized, @"\d+").Value;
        if (normalized.StartsWith("pre-chorus") || normalized.StartsWith("pre chorus") ||
            normalized.StartsWith("pre-refrao") || normalized.StartsWith("pre refrao"))
            return "Pré-refrão";
        if (normalized.StartsWith("chorus") || normalized.StartsWith("ch") || normalized.StartsWith("coro") || normalized.StartsWith("refrao"))
            return "Coro";
        if (normalized.StartsWith("bridge") || normalized.StartsWith("br") || normalized.StartsWith("ponte"))
            return "Ponte";
        if (normalized.StartsWith("verse") || normalized.StartsWith("vers") || normalized.StartsWith("estrofe"))
            return "Verso " + (number.Length > 0 ? number : "");
        if (normalized.StartsWith("intro")) return "Introdução";
        if (normalized.StartsWith("outro") || normalized.StartsWith("ending") || normalized.StartsWith("final"))
            return "Final";
        return value.Length > 0 ? value : "Parte";
    }

    /// <summary>Importa um registo ou um conjunto JSON de letras por correspondência com a música atual.</summary>
    public static LyricsInterchangeDocument ImportPublicDomainJson(string content, string requestedTrack, string requestedArtist = "")
    {
        using var document = JsonDocument.Parse(content ?? "");
        var root = document.RootElement;
        var candidates = new List<(int Score, int ArtistScore, string Title, string Author, string Lyrics)>();

        IEnumerable<JsonElement> Items()
        {
            if (root.ValueKind == JsonValueKind.Array) return root.EnumerateArray().ToArray();
            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("songs", out var songs) && songs.ValueKind == JsonValueKind.Array)
                return songs.EnumerateArray().ToArray();
            if (root.ValueKind == JsonValueKind.Object) return new[] { root };
            return Array.Empty<JsonElement>();
        }

        foreach (var item in Items())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            string Read(string key) =>
                item.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                    ? value.GetString() ?? "" : "";
            var title = Read("title");
            var author = Read("author");
            var lyrics = Read("lyrics");
            if (title.Length == 0 || lyrics.Length == 0) continue;
            var score = LyricsCatalogRanking.GetNameMatchScore(requestedTrack, title);
            var artistScore = string.IsNullOrWhiteSpace(requestedArtist)
                ? 0 : LyricsCatalogRanking.GetNameMatchScore(requestedArtist, author);
            candidates.Add((score, artistScore, title, author, lyrics.Trim()));
        }

        if (candidates.Count == 0)
            throw new InvalidDataException("O arquivo JSON não contém músicas com título, autor e letra.");

        if (string.IsNullOrWhiteSpace(requestedTrack))
        {
            if (candidates.Count != 1)
                throw new InvalidDataException("Este arquivo contém várias músicas. Carregue a música desejada e informe o título no Cadastro de Letras antes de importar o catálogo.");
            var single = candidates[0];
            return new LyricsInterchangeDocument(single.Title, "", single.Author, single.Lyrics, new List<LyricCue>());
        }

        var ranked = candidates.OrderByDescending(item => item.Score)
            .ThenByDescending(item => item.ArtistScore)
            .ToList();
        var best = ranked[0];
        if (best.Score < 65)
            throw new InvalidDataException("Não encontrei uma correspondência confiável para '" + requestedTrack + "' neste JSON. Confira o título ou pesquise a música no próprio repositório.");
        var ties = ranked.Where(item => item.Score == best.Score && item.ArtistScore == best.ArtistScore).ToList();
        if (ties.Count > 1)
            throw new InvalidDataException("Encontrei mais de uma música com título parecido neste JSON. Refine o título ou o intérprete antes de importar.");
        return new LyricsInterchangeDocument(best.Title, "", best.Author, best.Lyrics, new List<LyricCue>());
    }

    public static LyricsInterchangeDocument ImportLrc(string content)
    {
        var cues = new List<LyricCue>();
        var title = "";
        var artist = "";
        var composer = "";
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
            if (trimmed.StartsWith("[au:", StringComparison.OrdinalIgnoreCase))
            {
                composer = trimmed[4..].TrimEnd(']');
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
                cues.Add(new LyricCue { Seconds = minutes * 60 + seconds, Text = lyric, IsManual = false });
            }
        }

        cues = cues.OrderBy(cue => cue.Seconds).ToList();
        var full = cues.Count > 0
            ? string.Join(Environment.NewLine, cues.Select(cue => cue.Text))
            : NormalizeText(content);
        return new LyricsInterchangeDocument(title, composer, artist, full, cues);
    }

    public static LyricsInterchangeDocument ImportSrt(string content)
    {
        var cues = new List<LyricCue>();
        foreach (Match match in SrtBlock.Matches((content ?? "").Replace("\r\n", "\n").Replace('\r', '\n')))
        {
            if (!TimeSpan.TryParseExact(match.Groups["start"].Value.Replace(',', '.'),
                    @"hh\:mm\:ss\.fff", CultureInfo.InvariantCulture, out var start))
                continue;
            var text = string.Join(Environment.NewLine,
                match.Groups["text"].Value.Split('\n')
                    .Select(line => Regex.Replace(line, "<[^>]+>", "").Trim())
                    .Where(line => line.Length > 0));
            if (text.Length == 0) continue;
            cues.Add(new LyricCue { Seconds = start.TotalSeconds, Text = text, IsManual = false });
        }
        cues = cues.OrderBy(cue => cue.Seconds).ToList();
        return new LyricsInterchangeDocument("", "", "",
            string.Join(Environment.NewLine, cues.Select(cue => cue.Text)), cues);
    }

    public static LyricsInterchangeDocument ImportOpenLyrics(string content)
    {
        using var stringReader = new StringReader(content ?? "");
        using var reader = XmlReader.Create(stringReader, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var root = XDocument.Load(reader, LoadOptions.None).Root
            ?? throw new InvalidDataException("O XML não contém uma música OpenLyrics.");
        return ImportOpenLyricsDocument(root);
    }

    private static LyricsInterchangeDocument ImportOpenLyricsDocument(XElement root)
    {
        if (!root.Name.LocalName.Equals("song", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("O arquivo XML não parece ser uma música OpenLyrics.");

        var properties = root.Elements().FirstOrDefault(element => element.Name.LocalName == "properties");
        var title = properties?.Descendants().FirstOrDefault(element => element.Name.LocalName == "title")?.Value.Trim() ?? "";
        string Author(string type) => properties?.Descendants()
            .FirstOrDefault(element => element.Name.LocalName == "author" &&
                string.Equals((string?)element.Attribute("type"), type, StringComparison.OrdinalIgnoreCase))?.Value.Trim() ?? "";
        var composer = Author("words");
        if (composer.Length == 0) composer = Author("music");
        var artist = properties?.Descendants().FirstOrDefault(element =>
            element.Name.LocalName == "comment" &&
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

        return new LyricsInterchangeDocument(title, composer, artist,
            string.Join(Environment.NewLine + Environment.NewLine, sections), new List<LyricCue>());
    }

    public static LyricsInterchangeDocument ImportOpenSong(string content)
    {
        using var stringReader = new StringReader(content ?? "");
        using var reader = XmlReader.Create(stringReader, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var root = XDocument.Load(reader, LoadOptions.None).Root
            ?? throw new InvalidDataException("O arquivo XML não contém uma música OpenSong.");
        return ImportOpenSongDocument(root);
    }

    private static LyricsInterchangeDocument ImportOpenSongDocument(XElement root)
    {
        if (!root.Name.LocalName.Equals("song", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("O XML não parece ser uma música OpenSong.");
        var title = root.Elements().FirstOrDefault(element => element.Name.LocalName == "title")?.Value.Trim() ?? "";
        var composer = root.Elements().FirstOrDefault(element => element.Name.LocalName == "author")?.Value.Trim() ?? "";
        var lyrics = root.Elements().FirstOrDefault(element => element.Name.LocalName == "lyrics")?.Value ?? "";
        if (string.IsNullOrWhiteSpace(lyrics))
            throw new InvalidDataException("O OpenSong não contém letra.");

        var normalized = lyrics.Replace("\r\n", "\n").Replace('\r', '\n');
        var output = new List<string>();
        var current = new List<string>();
        void Flush()
        {
            if (current.Count == 0) return;
            output.Add(string.Join(Environment.NewLine, current));
            current.Clear();
        }

        foreach (var raw in normalized.Split('\n'))
        {
            var line = raw.Trim();
            if (line == "||")
            {
                Flush();
                continue;
            }
            if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
            {
                Flush();
                var code = line[1..^1].Trim().ToLowerInvariant();
                var marker = Regex.Match(code, @"^(?<type>[a-z]+)\s*(?<number>\d+)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                var markerType = marker.Success ? marker.Groups["type"].Value.ToLowerInvariant() : code;
                var markerNumber = marker.Success ? marker.Groups["number"].Value : "";
                string WithNumber(string name) => markerNumber.Length == 0 ? name : name + " " + markerNumber;
                var label = markerType switch
                {
                    "c" or "chorus" => WithNumber("Coro"),
                    "b" or "bridge" => WithNumber("Ponte"),
                    "p" or "prechorus" or "pre-chorus" => WithNumber("Pré-refrão"),
                    "t" or "tag" or "e" or "ending" => WithNumber("Final"),
                    "i" or "intro" or "introduction" => WithNumber("Introdução"),
                    "v" or "verse" => WithNumber("Verso"),
                    _ when int.TryParse(code, out _) => "Verso " + code,
                    _ => code
                };
                if (label.Length > 0) output.Add("[" + label + "]");
                continue;
            }
            // Linhas de cifra OpenSong começam com ponto e não devem virar parte da letra.
            if (line.StartsWith(".", StringComparison.Ordinal)) continue;
            if (line.Length > 0) current.Add(line);
        }
        Flush();
        return new LyricsInterchangeDocument(title, composer, "",
            string.Join(Environment.NewLine + Environment.NewLine, output), new List<LyricCue>());
    }

    public static string ExportOpenLyrics(
        string title, string composer, string artist, string fullLyrics,
        IEnumerable<LyricsExecutionOccurrence>? customExecutionOrder = null)
    {
        var analysis = LyricsStructureAnalyzer.Analyze(fullLyrics);
        if (analysis.Sections.Count == 0)
            throw new InvalidDataException("Digite a letra antes de exportar.");

        var sections = analysis.Sections.ToDictionary(section => section.SectionId, StringComparer.Ordinal);
        var execution = (customExecutionOrder ?? analysis.ExecutionOrder)
            .Where(item => sections.ContainsKey(item.SectionId))
            .ToList();
        if (execution.Count == 0)
            execution = analysis.ExecutionOrder.Where(item => sections.ContainsKey(item.SectionId)).ToList();

        var ns = XNamespace.Get(OpenLyricsNamespace);
        var safeTitle = string.IsNullOrWhiteSpace(title) ? "Sem título" : title.Trim();
        var properties = new XElement(ns + "properties",
            new XElement(ns + "titles", new XElement(ns + "title", safeTitle)));
        if (!string.IsNullOrWhiteSpace(composer))
            properties.Add(new XElement(ns + "authors", new XElement(ns + "author",
                new XAttribute("type", "words"), composer.Trim())));
        if (!string.IsNullOrWhiteSpace(artist))
            properties.Add(new XElement(ns + "comments",
                new XElement(ns + "comment", "Intérprete: " + artist.Trim())));

        var counters = new Dictionary<string, int>(StringComparer.Ordinal);
        var lyricNodes = new List<XElement>();
        var verseOrder = new List<string>();
        foreach (var occurrence in execution)
        {
            var section = sections[occurrence.SectionId];
            var code = section.Kind switch
            {
                LyricsSectionKind.Intro => "i",
                LyricsSectionKind.Chorus => "c",
                LyricsSectionKind.Bridge => "b",
                LyricsSectionKind.Outro => "e",
                LyricsSectionKind.Verse => "v",
                _ => "v"
            };
            counters.TryGetValue(code, out var count);
            count++;
            counters[code] = count;
            var verseName = code + count.ToString(CultureInfo.InvariantCulture);
            verseOrder.Add(verseName);

            var orderedLines = new List<string>();
            var starts = occurrence.LineOrder
                .Where(index => index >= 0 && index < section.Lines.Count)
                .Distinct()
                .ToList();
            if (starts.Count == 0)
            {
                orderedLines.AddRange(section.Lines);
            }
            else
            {
                var boundaries = starts.Append(section.Lines.Count).Distinct().OrderBy(index => index).ToList();
                var chunks = new Dictionary<int, List<string>>();
                for (var index = 0; index < boundaries.Count - 1; index++)
                {
                    var from = boundaries[index];
                    var to = boundaries[index + 1];
                    chunks[from] = section.Lines.Skip(from).Take(Math.Max(0, to - from)).ToList();
                }
                foreach (var from in starts)
                    if (chunks.TryGetValue(from, out var chunk)) orderedLines.AddRange(chunk);
            }

            var lineNodes = new List<object>();
            for (var index = 0; index < orderedLines.Count; index++)
            {
                if (index > 0) lineNodes.Add(new XElement(ns + "br"));
                lineNodes.Add(new XText(orderedLines[index]));
            }
            lyricNodes.Add(new XElement(ns + "verse",
                new XAttribute("name", verseName),
                new XElement(ns + "lines", lineNodes)));
        }

        properties.Add(new XElement(ns + "verseOrder", string.Join(" ", verseOrder)));
        var song = new XElement(ns + "song",
            new XAttribute("version", "0.9"),
            new XAttribute(XNamespace.Xml + "lang", "pt-BR"),
            new XAttribute("createdIn", "Lyravoxen"),
            new XAttribute("modifiedIn", "Lyravoxen"),
            new XAttribute("modifiedDate", DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture)),
            properties,
            new XElement(ns + "lyrics", lyricNodes));
        return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), song).ToString();
    }

    public static string ExportLrc(IEnumerable<LyricCue> cues, string title = "", string artist = "", string composer = "")
    {
        var ordered = (cues ?? Enumerable.Empty<LyricCue>())
            .Where(cue => cue.Seconds >= 0 && !string.IsNullOrWhiteSpace(cue.Text))
            .OrderBy(cue => cue.Seconds)
            .ToList();
        if (ordered.Count == 0) throw new InvalidDataException("Ainda não existem frases com tempo para exportar em LRC.");
        var output = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(title)) output.AppendLine("[ti:" + title.Trim() + "]");
        if (!string.IsNullOrWhiteSpace(artist)) output.AppendLine("[ar:" + artist.Trim() + "]");
        if (!string.IsNullOrWhiteSpace(composer)) output.AppendLine("[au:" + composer.Trim() + "]");
        foreach (var cue in ordered)
        {
            var centiseconds = (long)Math.Round(cue.Seconds * 100, MidpointRounding.AwayFromZero);
            output.Append('[')
                .Append((centiseconds / 6000).ToString("00", CultureInfo.InvariantCulture))
                .Append(':')
                .Append((centiseconds % 6000 / 100d).ToString("00.00", CultureInfo.InvariantCulture))
                .Append(']')
                .Append(cue.Text.Replace("\r", "").Replace("\n", " / "))
                .AppendLine();
        }
        return output.ToString();
    }

    public static string ExportSrt(IEnumerable<LyricCue> cues)
    {
        var ordered = (cues ?? Enumerable.Empty<LyricCue>())
            .Where(cue => cue.Seconds >= 0 && !string.IsNullOrWhiteSpace(cue.Text))
            .OrderBy(cue => cue.Seconds)
            .ToList();
        if (ordered.Count == 0) throw new InvalidDataException("Ainda não existem frases com tempo para exportar em SRT.");
        var output = new StringBuilder();
        for (var index = 0; index < ordered.Count; index++)
        {
            var start = TimeSpan.FromSeconds(ordered[index].Seconds);
            var endSeconds = index + 1 < ordered.Count
                ? Math.Max(ordered[index].Seconds + 0.5, ordered[index + 1].Seconds - 0.05)
                : ordered[index].Seconds + 3.0;
            var end = TimeSpan.FromSeconds(endSeconds);
            output.AppendLine((index + 1).ToString(CultureInfo.InvariantCulture));
            output.Append(FormatSrtTime(start)).Append(" --> ").AppendLine(FormatSrtTime(end));
            output.AppendLine(ordered[index].Text);
            output.AppendLine();
        }
        return output.ToString();
    }

    public static string ExportText(string fullLyrics) => NormalizeText(fullLyrics);

    private static string FormatSrtTime(TimeSpan time) =>
        $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00},{time.Milliseconds:000}";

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
            if (node is XElement child && child.Name.LocalName == "br") Flush();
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
                .Split('\n').Select(line => line.Trim())).Trim();

    private sealed record OpenVerse(string Name, string Text);
}
