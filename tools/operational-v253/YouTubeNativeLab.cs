using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;

internal static class YouTubeNativeLab
{
    internal static void Run(Window window, string output)
    {
        var rows = new List<object>();
        var ids = new[] {"M0phH2a8iFw","FQMVePi6vjw","4VhaVaBa__s"};
        foreach (var id in ids)
        {
            try
            {
                var url = window.FindFirstDescendant(cf => cf.ByAutomationId("YoutubeUrlBox"))?.AsTextBox()
                    ?? throw new InvalidOperationException("YouTube URL field missing");
                var load = window.FindFirstDescendant(cf => cf.ByAutomationId("LoadYoutubeButton"))?.AsButton()
                    ?? throw new InvalidOperationException("Load YouTube button missing");
                var loadDeadline = DateTime.UtcNow.AddSeconds(30);
                while (!load.IsEnabled && DateTime.UtcNow < loadDeadline) Thread.Sleep(500);
                if (!load.IsEnabled) throw new TimeoutException("Previous media load has not completed");
                var started = DateTime.UtcNow;
                url.Text = "https://www.youtube.com/watch?v=" + id;
                load.Invoke();
                var deadline = DateTime.UtcNow.AddSeconds(35);
                var path = Path.Combine(output, "player-samples.jsonl");
                var stages = new HashSet<string>(StringComparer.Ordinal);
                var samples = new List<(double Time, double Duration)>();
                var states = new HashSet<int>();
                var projectionLeads = new List<double>();
                var observedCueCount = 0;
                var timeSamples = 0;
                var totalSamples = 0;
                int? error = null;
                while (DateTime.UtcNow < deadline)
                {
                    Thread.Sleep(1000);
                    samples.Clear();
                    projectionLeads.Clear();
                    observedCueCount = 0;
                    if (!File.Exists(path)) continue;
                    string[] lines;
                    try { lines = File.ReadAllLines(path); } catch (IOException) { continue; }
                    timeSamples = 0;
                    totalSamples = 0;
                    foreach (var line in lines)
                    {
                        try
                        {
                            using var json = JsonDocument.Parse(line);
                            var r=json.RootElement;
                            if (r.GetProperty("videoId").GetString()!=id || r.GetProperty("utc").GetDateTime()<started) continue;
                            var kind = r.GetProperty("kind").GetString() ?? "";
                            stages.Add(kind);
                            totalSamples++;
                            if (r.TryGetProperty("cueCount", out var count) && count.TryGetInt32(out var number))
                                observedCueCount = Math.Max(observedCueCount, number);
                            if (TryReadProjectionLead(r, out var lead)) projectionLeads.Add(lead);
                            if (kind=="time") { timeSamples++; states.Add(r.GetProperty("state").GetInt32()); }
                            if (kind=="error")
                            { if(r.GetProperty("error").TryGetInt32(out var code)) error=code; continue; }
                            if (kind=="time" && r.GetProperty("state").GetInt32()==1 && r.GetProperty("ready").GetBoolean())
                            {
                                var seconds=r.GetProperty("seconds").GetDouble();
                                var duration=r.GetProperty("duration").GetDouble();
                                if(duration>0 && seconds>=0 && seconds<=duration+.25) samples.Add((seconds,duration));
                            }
                        }
                        catch(JsonException) { }
                    }
                    if(error.HasValue || (samples.Count>=3 && samples[^1].Time-samples[0].Time>2 &&
                        Math.Abs(samples[^1].Duration-samples[0].Duration)<.25 &&
                        (observedCueCount == 0 || projectionLeads.Count >= 2)))break;
                }
                var verified=error is null&&samples.Count>=3&&samples[^1].Time-samples[0].Time>2&&Math.Abs(samples[^1].Duration-samples[0].Duration)<.25;
                rows.Add(new {id, clockVerified=verified, error, samples=samples.Count, timeSamples, totalSamples,
                    cueCount=observedCueCount, observedStates=states.OrderBy(x=>x).ToArray(), stages=stages.OrderBy(x=>x).ToArray(),
                    firstPlayingSeconds=samples.Count>0 ? (double?)samples[0].Time : null,
                    lastPlayingSeconds=samples.Count>0 ? (double?)samples[^1].Time : null,
                    projectionTransitionsObserved=projectionLeads.Count,
                    minObservedClockLeadSeconds=projectionLeads.Count>0 ? (double?)projectionLeads.Min() : null,
                    maxObservedClockLeadSeconds=projectionLeads.Count>0 ? (double?)projectionLeads.Max() : null,
                    acousticVerified=false, lyricsVerified=false});
            }
            catch(Exception ex){rows.Add(new {id,clockVerified=false,errorType=ex.GetType().Name,acousticVerified=false,lyricsVerified=false});}
            try { using var shot=FlaUI.Core.Capturing.Capture.Element(window);shot.ToFile(Path.Combine(output,"live-"+id+".png")); } catch(Exception ex){Console.WriteLine("V253 screenshot "+ex.GetType().Name);}
            File.WriteAllText(Path.Combine(output,"native-youtube-summary.json"),JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));
        }
        Console.WriteLine("NATIVE_YOUTUBE_LAB " + JsonSerializer.Serialize(rows));
    }

    // A clock/preview diagnostic, not proof of audio onset, lyrics identity or physical projection.
    internal static bool TryReadProjectionLead(JsonElement row, out double lead)
    {
        lead = 0;
        if (!row.TryGetProperty("kind", out var kind) || kind.ValueKind != JsonValueKind.String ||
            kind.GetString() != "projection" ||
            !row.TryGetProperty("projectionObserved", out var observed) || observed.ValueKind != JsonValueKind.True ||
            !row.TryGetProperty("state", out var state) || state.ValueKind != JsonValueKind.Number ||
            !state.TryGetInt32(out var playerState) || playerState != 1 ||
            !row.TryGetProperty("ready", out var ready) || ready.ValueKind != JsonValueKind.True ||
            !row.TryGetProperty("activeCue", out var cue) || cue.ValueKind != JsonValueKind.Number ||
            !cue.TryGetInt32(out var cueIndex) || cueIndex < 0 ||
            !row.TryGetProperty("cueStartSeconds", out var start) || start.ValueKind != JsonValueKind.Number ||
            !start.TryGetDouble(out var cueStart) || !double.IsFinite(cueStart) || cueStart < 0 ||
            !row.TryGetProperty("seconds", out var seconds) || seconds.ValueKind != JsonValueKind.Number ||
            !seconds.TryGetDouble(out var playback) || !double.IsFinite(playback) || playback < 0) return false;
        lead = cueStart - playback;
        return double.IsFinite(lead);
    }

    internal static void VerifyProjectionDiagnostic()
    {
        bool Read(string json, out double value)
        {
            using var doc = JsonDocument.Parse(json);
            return TryReadProjectionLead(doc.RootElement, out value);
        }
        var actual = """{"kind":"projection","projectionObserved":true,"state":1,"ready":true,"activeCue":2,"cueStartSeconds":10.0,"seconds":9.2}""";
        if (!Read(actual, out var lead) || Math.Abs(lead - .8) > 1e-9 ||
            Read(actual.Replace("\"projection\"", "\"time\""), out _) ||
            Read(actual.Replace("\"projectionObserved\":true", "\"projectionObserved\":false"), out _) ||
            Read(actual.Replace("\"state\":1", "\"state\":2"), out _) ||
            Read(actual.Replace("\"cueStartSeconds\":10.0", "\"cueStartSeconds\":null"), out _) ||
            !Read(actual.Replace("\"seconds\":9.2", "\"seconds\":10.5"), out var late) || late != -.5)
            throw new InvalidOperationException("Projection evidence must distinguish post-publish observations and preserve late transitions.");
        Console.WriteLine("PASS: native projection transition parser reports real signed clock lead; rejects stale, paused and incomplete rows.");
    }
}
