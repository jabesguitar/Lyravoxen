using System.Diagnostics;
using System.Text.Json;
using Lyravoxen.Services;

// Real published recordings, controlled known delay, not a production gate.
internal static class GospelRealPairDiagnostic
{
    public static void Run(string folder)
    {
        var watch = Stopwatch.StartNew();
        var vocal = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"vocal.wav"));
        var guitar = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"guitar.wav"));
        var mix = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"mix.wav"));
        var target = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"target.wav"));
        // Fixed windows chosen before inference. Target is guitar with exactly 2s digital prefix.
        var results = new List<object>();
        var global = new List<object>();
        foreach (var (label, frames) in new[] { ("vocal_only",vocal), ("vocal_plus_guitar",mix), ("guitar_control",guitar) })
        {
            var clock=GlobalChromaClockCandidate.Find(frames,target);
            var checks=new List<object>();
            foreach(var t in new[]{8d,24d,40d,56d,72d,88d,104d,120d,136d,152d})
                checks.Add(new {start=t,supported=GlobalChromaClockCandidate.SupportsInterval(clock,frames,target,t,t+8)});
            global.Add(new {source=label,clock,offset_error_ms=clock.Comparable?(double?)((clock.OffsetSeconds-2)*1000):null,checks});
        }
        var accepted = 0;
        var within = 0;
        foreach (var (name,frames) in new[] { ("vocal_only",vocal), ("vocal_plus_guitar",mix), ("guitar_control",guitar) })
        foreach (var start in new[] { 8d, 24d, 40d, 56d, 72d, 88d, 104d, 120d, 136d, 152d })
        {
            var end = start + 8;
            var clip = frames.Where(x=>x.StartSeconds>=start && x.EndSeconds<=end).ToArray();
            if (clip.Length<6) continue;
            var match = ChromaSubsequenceAligner.AlignTempoWarped(clip,target);
            var expectedStart = clip[0].StartSeconds+2;
            var expectedEnd = clip[^1].EndSeconds+2;
            double? startError = match.Best is null ? null : 1000*(match.Best.PlaybackStartSeconds-expectedStart);
            double? endError = match.Best is null ? null : 1000*(match.Best.PlaybackEndSeconds-expectedEnd);
            var good = match.IsComparable && startError.HasValue && endError.HasValue &&
                Math.Abs(startError.Value)<=250 && Math.Abs(endError.Value)<=250 &&
                match.Best!.TranspositionSemitones==0;
            if (match.IsComparable) accepted++;
            if (good) within++;
            results.Add(new {source=name,reference_start=clip[0].StartSeconds,reference_end=clip[^1].EndSeconds,
                expected_start=expectedStart,expected_end=expectedEnd,accepted=match.IsComparable,
                start_error_ms=startError,end_error_ms=endError,within_one_frame=good,
                reason=match.ReasonCode,match.Best,match.Margin});
        }
        var report = new { status="real_audio_diagnostic_executed", song="What Child is This?",
            artist="Admiral Bob", year=2011, source="https://ccmixter.org/files/admiralbob77/34685",
            license="CC BY 3.0", scope="same_session_stems_with_controlled_two_second_delay",
            delay_seconds=2, elapsed_ms=watch.Elapsed.TotalMilliseconds, trials=results.Count,
            accepted, within_one_frame=within, gate_6_eligible=false, automatic_projection=false,
            lyric_alignment_measured=false, global, results };
        var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(folder,"report.json"),json);
        Console.WriteLine(json);
    }
}
