using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Services;

// One public vocal/live accompaniment pair. Disagreement is not accuracy.
internal static class PublicPairDiagnostic
{
    public static void Run(string folder)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "pair-inference.json")));
        var input = document.RootElement;
        if (input.GetProperty("status").GetString() != "inference_completed")
            throw new InvalidDataException("Pair inference incomplete.");
        var items = input.GetProperty("recordings").EnumerateArray().ToArray();
        if (items.Length != 2 || items[0].GetProperty("role").GetString() != "vocal" ||
            items[1].GetProperty("role").GetString() != "instrumental")
            throw new InvalidDataException("Unexpected pair roles.");
        string CheckedPath(JsonElement item, string role, string extension, string property)
        {
            var path = Path.Combine(folder, role + extension);
            using var stream = File.OpenRead(path);
            var sha = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (sha != item.GetProperty(property).GetString())
                throw new InvalidDataException("Pair input hash mismatch.");
            return path;
        }
        var vocal = CheckedPath(items[0], "vocal", ".wav", "audio_sha256");
        var playback = CheckedPath(items[1], "instrumental", ".wav", "audio_sha256");
        var vocalCsv = CheckedPath(items[0], "vocal", ".csv", "csv_sha256");
        var playbackCsv = CheckedPath(items[1], "instrumental", ".csv", "csv_sha256");
        var start = input.GetProperty("reference_start").GetDouble();
        var end = input.GetProperty("reference_end").GetDouble();
        var watch = Stopwatch.StartNew();
        var baselineFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(vocal);
        var baselineTarget = LocalAudioFingerprintService.ExtractTemporalChromaFrames(playback);
        var excerpt = baselineFrames.Where(x => x.StartSeconds >= start && x.EndSeconds <= end).ToArray();
        var baseline = ChromaSubsequenceAligner.AlignTempoWarped(excerpt, baselineTarget);
        var baselineMs = watch.Elapsed.TotalMilliseconds;
        watch.Restart();
        var neural = BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            File.ReadAllText(vocalCsv), items[0].GetProperty("duration_seconds").GetDouble(),
            File.ReadAllText(playbackCsv), items[1].GetProperty("duration_seconds").GetDouble(), start, end);
        var neuralMs = watch.Elapsed.TotalMilliseconds;
        var result = new
        {
            scope = "jacrc_human_vocal_live_jinghu_diagnostic", status = "comparison_executed",
            pair_id = input.GetProperty("pair_id").GetString(),
            source_start_seconds = start, source_end_seconds = end,
            baseline, neural, baseline_elapsed_ms = baselineMs, neural_adapter_elapsed_ms = neuralMs,
            accuracy_measured = false, gate_6_eligible = false, automatic_projection = false, needs_review = true
        };
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(folder, "pair-comparison.json"), json);
        Console.WriteLine(json);
        Console.WriteLine("PASS: both existing matchers executed; abstention allowed; no accuracy claim.");
    }
}
