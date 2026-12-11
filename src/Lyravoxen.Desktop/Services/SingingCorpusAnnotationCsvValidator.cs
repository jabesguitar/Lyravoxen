using System.IO;
using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Lyravoxen.Services;

public sealed record SingingCorpusAnnotationCsvValidation(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>
/// Validates the CSV word-annotation format consumed by annotations_to_json.py and evaluate_alignment.py.
/// Required columns are word,start,end,section_id,occurrence_id,layer; score is optional.
/// This checks structure and timeline order only, not whether a human annotation is acoustically correct.
/// </summary>
public static class SingingCorpusAnnotationCsvValidator
{
    private static readonly string[] RequiredColumns = ["word", "start", "end"];
    private static readonly string[] RequiredIdentityColumns = ["section_id", "occurrence_id", "layer"];

    public static SingingCorpusAnnotationCsvValidation Validate(string path)
    {
        var errors = new List<string>();
        try
        {
            using var parser = new TextFieldParser(path, new UTF8Encoding(false, true));
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = false;

            var headers = parser.ReadFields()?.Select(value => value.Trim()).ToArray();
            if (headers is null || headers.Length == 0)
                return new(false, new[] { "annotation_csv_header_missing" });
            if (headers.Distinct(StringComparer.Ordinal).Count() != headers.Length)
                errors.Add("annotation_csv_header_duplicate");
            foreach (var required in RequiredColumns)
                if (!headers.Contains(required, StringComparer.Ordinal))
                    errors.Add("annotation_csv_header_missing");
            if (errors.Count > 0)
                return new(false, errors.Distinct(StringComparer.Ordinal).ToArray());
            if (RequiredIdentityColumns.Any(required => !headers.Contains(required, StringComparer.Ordinal)))
            {
                errors.Add("annotation_csv_identity_header_missing");
                return new(false, errors.Distinct(StringComparer.Ordinal).ToArray());
            }

            var wordIndex = Array.IndexOf(headers, "word");
            var startIndex = Array.IndexOf(headers, "start");
            var endIndex = Array.IndexOf(headers, "end");
            var scoreIndex = Array.IndexOf(headers, "score");
            var sectionIndex = Array.IndexOf(headers, "section_id");
            var occurrenceIndex = Array.IndexOf(headers, "occurrence_id");
            var layerIndex = Array.IndexOf(headers, "layer");
            var lastIntervals = new Dictionary<(string Section, string Occurrence, string Layer), (double Start, double End)>();
            var rowCount = 0;

            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields();
                if (fields is null || fields.Length != headers.Length)
                {
                    errors.Add("annotation_csv_row_shape_invalid");
                    continue;
                }
                rowCount++;
                if (string.IsNullOrWhiteSpace(fields[wordIndex]))
                    errors.Add("annotation_csv_word_missing");

                var section = fields[sectionIndex].Trim();
                var occurrence = fields[occurrenceIndex].Trim();
                var layer = fields[layerIndex].Trim();
                if (string.IsNullOrWhiteSpace(section) ||
                    string.IsNullOrWhiteSpace(occurrence) ||
                    string.IsNullOrWhiteSpace(layer))
                    errors.Add("annotation_csv_identity_missing");

                var start = 0d;
                var end = 0d;
                var startIsFinite = TryFinite(fields[startIndex], out start);
                var endIsFinite = TryFinite(fields[endIndex], out end);
                var validInterval = startIsFinite && endIsFinite && start >= 0 && end > start;
                if (!validInterval)
                {
                    errors.Add("annotation_csv_interval_invalid");
                }
                else if (!string.IsNullOrWhiteSpace(section) &&
                         !string.IsNullOrWhiteSpace(occurrence) &&
                         !string.IsNullOrWhiteSpace(layer))
                {
                    var key = (section, occurrence, layer);
                    if (lastIntervals.TryGetValue(key, out var previous) &&
                        (start < previous.Start || end < previous.End))
                        errors.Add("annotation_csv_timeline_non_monotonic");
                    lastIntervals[key] = (start, end);
                }

                if (scoreIndex >= 0 && !string.IsNullOrWhiteSpace(fields[scoreIndex]) &&
                    (!TryFinite(fields[scoreIndex], out var score) || score < 0 || score > 1))
                    errors.Add("annotation_csv_score_invalid");
            }

            if (rowCount == 0)
                errors.Add("annotation_csv_empty");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or DecoderFallbackException or MalformedLineException)
        {
            errors.Add("annotation_csv_unreadable");
        }

        return new(errors.Count == 0, errors.Distinct(StringComparer.Ordinal).ToArray());
    }

    private static bool TryFinite(string value, out double number) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) &&
        double.IsFinite(number);
}
