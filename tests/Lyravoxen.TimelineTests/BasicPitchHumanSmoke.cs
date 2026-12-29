using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Services;

// Diagnostic execution of the actual existing adapter against upstream neural output.
// Human solo voice only. No independent playback, no accuracy claim or cue promotion.
internal static class BasicPitchHumanSmoke
{
    public static void Run(string folder)
    {
        using var input = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "inference-report.json")));
        var report = input.RootElement;
        if (report.GetProperty("status").GetString() != "inference_completed")
            throw new InvalidDataException("Neural inference did not complete.");
        var rows = new List<object>();
        var errors = new List<string>();
        foreach (var recording in report.GetProperty("recordings").EnumerateArray())
        {
            var id = recording.GetProperty("id").GetString();
            if (id is not ("vocadito_10" or "vocadito_14"))
                throw new InvalidDataException("Unexpected research fixture.");
            try
            {
                var path = Path.Combine(folder, id + ".csv");
                var bytes = File.ReadAllBytes(path);
                var actual = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
                if (actual != recording.GetProperty("csv_sha256").GetString())
                    throw new InvalidDataException("Neural CSV hash mismatch.");
                var duration = recording.GetProperty("duration_seconds").GetDouble();
                var frames = BasicPitchNoteEvidenceAdapter.Parse(File.ReadAllText(path), duration);
                var active = frames.Count(x => x.Values.Any(v => v > 0));
                if (active < 6) throw new InvalidDataException("Insufficient active note frames.");
                rows.Add(new { id, csv_sha256 = actual, frame_count = frames.Count, active_frames = active,
                    duration_seconds = duration, status = "adapter_completed" });
            }
            catch (Exception ex)
            {
                errors.Add(id + ": " + ex.Message);
            }
        }
        var passed = rows.Count == 2 && errors.Count == 0;
        File.WriteAllText(Path.Combine(folder, "adapter-report.json"), JsonSerializer.Serialize(new
        {
            scope = "human_solo_vocal_runtime_diagnostic",
            status = passed ? "passed" : "failed",
            gate_6_eligible = false, accuracy_measured = false, automatic_projection = false,
            independent_vocal_instrumental_pairs = 0, recordings = rows, errors
        }, new JsonSerializerOptions { WriteIndented = true }));
        if (!passed) throw new InvalidDataException("Basic Pitch human vocal adapter smoke failed: " + string.Join("; ", errors));
        Console.WriteLine("PASS: two human singing recordings -> neural note CSV -> existing C# adapter; no acoustic acceptance.");
    }
}
