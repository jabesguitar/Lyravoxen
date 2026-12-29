using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Services;

// One public vocal/live accompaniment pair. Disagreement is not accuracy.
internal static class PublicPairDiagnostic
{
    // Fixed, score-independent windows on the original 250 ms clock.
    internal static (double Start, double End)[] PlanWindows(double duration, double start, double end)
    {
        if (!double.IsFinite(duration) || !double.IsFinite(start) || !double.IsFinite(end) ||
            duration < 5 || duration > 120 || start < 0 || end > duration || end <= start)
            throw new InvalidDataException("Invalid diagnostic window.");
        var fullFrames = (int)Math.Floor(duration * 4);
        var windows = new List<(double Start, double End)> { (start, end) };
        const int width = 16;
        foreach (var offset in new[] { 0, (fullFrames - width) / 2, fullFrames - width })
        {
            var window = (Start: offset / 4d, End: (offset + width) / 4d);
            if (!windows.Contains(window)) windows.Add(window);
        }
        return windows.ToArray();
    }

    internal static void SelfTest()
    {
        var windows = PlanWindows(32.2, 8, 18);
        if (windows.Length != 4 || windows[0] != (8d, 18d) ||
            windows[1] != (0d, 4d) || windows[2] != (14d, 18d) ||
            windows[3] != (28d, 32d))
            throw new InvalidDataException("Fixed window regression.");
        var shortWindows = PlanWindows(5, 0, 4);
        if (shortWindows.Length != 3 || shortWindows.Distinct().Count() != 3 ||
            shortWindows.Any(w => w.Start < 0 || w.End > 5 || w.End <= w.Start))
            throw new InvalidDataException("Short window/dedup regression.");
        var accepted = new SubsequenceAlignmentResult(true, true,
            new SubsequenceMatchCandidate(0, 15, 56, 71, 1, 1, 0, 14, 18), 0, 1, "test");
        var exact = ControlErrors(accepted, 14, 18);
        var abstained = ControlErrors(accepted with { IsComparable = false, Best = null }, 14, 18);
        var transposed = accepted.Best ?? throw new InvalidDataException("Missing fixture candidate.");
        if (exact.StartError != 0d || exact.EndError != 0d || exact.Outcome != "within_one_frame" ||
            ControlErrors(accepted, 12, 16).Outcome != "outside_known_interval_or_pitch" ||
            ControlErrors(accepted with { Best = transposed with { TranspositionSemitones = 1 } }, 14, 18).Outcome != "outside_known_interval_or_pitch" ||
            abstained.StartError.HasValue || abstained.EndError.HasValue || abstained.Outcome != "abstained")
            throw new InvalidDataException("Known interval control regression.");
        try { PlanWindows(double.NaN, 0, 4); }
        catch (InvalidDataException) { return; }
        throw new InvalidDataException("Non-finite duration accepted.");
    }

    private static object Coverage(IEnumerable<TemporalChromaFrame> frames)
    {
        int total = 0, active = 0, longest = 0, streak = 0;
        foreach (var frame in frames)
        {
            total++;
            if (frame.Values.Any(value => value > 0))
            {
                active++;
                longest = Math.Max(longest, ++streak);
            }
            else streak = 0;
        }
        return new { total_frames = total, active_frames = active,
            zero_frames = total - active, longest_active_run_frames = longest };
    }

    // Real same-recording control: known interval, no claim of cross-recording accuracy.
    // Both the unconstrained search and the known-start search retain normal score/margin.
    private static object SameRecordingControl(
        IReadOnlyList<TemporalChromaFrame> source, double start, double end)
    {
        var excerpt = source.Where(f => f.StartSeconds >= start && f.EndSeconds <= end).ToArray();
        if (excerpt.Length == 0)
            throw new InvalidDataException("Missing control excerpt.");
        var expectedStart = excerpt[0].StartSeconds;
        var expectedEnd = excerpt[^1].EndSeconds;
        var unrestricted = ChromaSubsequenceAligner.AlignTempoWarped(excerpt, source);
        var knownStart = ChromaSubsequenceAligner.AlignTempoWarped(excerpt, source,
            minimumPlaybackStartSeconds: expectedStart, maximumPlaybackStartSeconds: expectedStart);
        return new
        {
            scope = "same_recording_control_not_cross_recording_accuracy",
            expected_start_seconds = expectedStart, expected_end_seconds = expectedEnd,
            frame_coverage = Coverage(excerpt),
            unrestricted = MeasureControl(unrestricted, expectedStart, expectedEnd),
            known_start = MeasureControl(knownStart, expectedStart, expectedEnd)
        };
    }

    private static (double? StartError, double? EndError, string Outcome) ControlErrors(
        SubsequenceAlignmentResult match, double expectedStart, double expectedEnd)
    {
        if (!match.IsComparable || match.Best is null)
            return (null, null, "abstained");
        var startError = (match.Best.PlaybackStartSeconds - expectedStart) * 1000;
        var endError = (match.Best.PlaybackEndSeconds - expectedEnd) * 1000;
        return (startError, endError, Math.Abs(startError) <= 250 && Math.Abs(endError) <= 250 &&
            match.Best.TranspositionSemitones == 0 ? "within_one_frame" : "outside_known_interval_or_pitch");
    }

    private static object MeasureControl(SubsequenceAlignmentResult match, double expectedStart, double expectedEnd)
    {
        var errors = ControlErrors(match, expectedStart, expectedEnd);
        return new { result = match, start_error_ms = errors.StartError,
            end_error_ms = errors.EndError, outcome = errors.Outcome };
    }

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
        SelfTest();
        var duration = items[0].GetProperty("duration_seconds").GetDouble();
        var targetDuration = items[1].GetProperty("duration_seconds").GetDouble();
        var referenceCsv = File.ReadAllText(vocalCsv);
        var targetCsv = File.ReadAllText(playbackCsv);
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
        var referenceNotes = BasicPitchNoteEvidenceAdapter.Parse(referenceCsv, duration);
        var targetNotes = BasicPitchNoteEvidenceAdapter.Parse(targetCsv, targetDuration);
        var windows = PlanWindows(duration, start, end);
        var diagnostics = new List<object>();
        foreach (var window in windows)
        {
            var fftExcerpt = baselineFrames.Where(x => x.StartSeconds >= window.Start && x.EndSeconds <= window.End).ToArray();
            var noteExcerpt = referenceNotes.Where(x => x.StartSeconds >= window.Start && x.EndSeconds <= window.End).ToArray();
            var original = window == windows[0];
            watch.Restart();
            var fftResult = original ? baseline : ChromaSubsequenceAligner.AlignTempoWarped(fftExcerpt, baselineTarget);
            var fftMs = original ? baselineMs : watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            var neuralResult = original ? neural : BasicPitchNoteEvidenceAdapter.AlignExcerpt(
                referenceCsv, duration, targetCsv, targetDuration, window.Start, window.End);
            var noteMs = original ? neuralMs : watch.Elapsed.TotalMilliseconds;
            diagnostics.Add(new { start_seconds = window.Start, end_seconds = window.End,
                reference_fft_coverage = Coverage(fftExcerpt), reference_note_coverage = Coverage(noteExcerpt),
                baseline = fftResult, neural = neuralResult,
                baseline_match_ms = fftMs, neural_adapter_ms = noteMs,
                baseline_timing_includes_extraction = original });
        }
        // Use the predeclared middle window, never a score-selected winner.
        var fullFrames = (int)Math.Floor(duration * 4);
        var controlStart = ((fullFrames - 16) / 2) / 4d;
        var controlEnd = controlStart + 4;
        var controls = new
        {
            vocal_fft = SameRecordingControl(baselineFrames, controlStart, controlEnd),
            vocal_neural = SameRecordingControl(referenceNotes, controlStart, controlEnd)
        };
        var result = new
        {
            scope = "jacrc_human_vocal_live_jinghu_diagnostic", status = "comparison_executed",
            pair_id = input.GetProperty("pair_id").GetString(),
            source_start_seconds = start, source_end_seconds = end,
            baseline, neural, baseline_elapsed_ms = baselineMs, neural_adapter_elapsed_ms = neuralMs,
            window_policy = "original_plus_fixed_four_seconds_start_middle_end_v1",
            playback_fft_coverage = Coverage(baselineTarget),
            playback_note_coverage = Coverage(targetNotes),
            window_diagnostics = diagnostics,
            same_recording_controls = controls,
            accuracy_measured = false, gate_6_eligible = false, automatic_projection = false, needs_review = true
        };
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(folder, "pair-comparison.json"), json);
        Console.WriteLine(json);
        Console.WriteLine("PASS: both existing matchers executed; abstention allowed; no accuracy claim.");
    }
}
