using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;

internal static class YouTubeNativeLab
{
    internal static void Run(Window window, string output)
    {
        var rows = new List<object>();
        var ids = new[] {"M7lc1UVf-VE","M0phH2a8iFw","FQMVePi6vjw","4VhaVaBa__s"};
        foreach (var id in ids)
        {
            try
            {
                var url = window.FindFirstDescendant(cf => cf.ByAutomationId("YoutubeUrlBox"))?.AsTextBox()
                    ?? throw new InvalidOperationException("YouTube URL field missing");
                var load = window.FindFirstDescendant(cf => cf.ByAutomationId("LoadYoutubeButton"))?.AsButton()
                    ?? throw new InvalidOperationException("Load YouTube button missing");
                var started = DateTime.UtcNow;
                url.Text = "https://www.youtube.com/watch?v=" + id;
                load.Invoke();
                var deadline = DateTime.UtcNow.AddSeconds(35);
                var path = Path.Combine(output, "player-samples.jsonl");
                var stages = new HashSet<string>(StringComparer.Ordinal);
                var samples = new List<(double Time, double Duration)>();
                int? error = null;
                while (DateTime.UtcNow < deadline)
                {
                    Thread.Sleep(1000);
                    samples.Clear();
                    if (!File.Exists(path)) continue;
                    foreach (var line in File.ReadAllLines(path))
                    {
                        try
                        {
                            using var json = JsonDocument.Parse(line);
                            var r=json.RootElement;
                            if (r.GetProperty("videoId").GetString()!=id || r.GetProperty("utc").GetDateTime()<started) continue;
                            var kind = r.GetProperty("kind").GetString() ?? "";
                            stages.Add(kind);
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
                        Math.Abs(samples[^1].Duration-samples[0].Duration)<.25))break;
                }
                var verified=error is null&&samples.Count>=3&&samples[^1].Time-samples[0].Time>2&&Math.Abs(samples[^1].Duration-samples[0].Duration)<.25;
                rows.Add(new {id, clockVerified=verified, error, samples=samples.Count, stages=stages.OrderBy(x=>x).ToArray(), acousticVerified=false, lyricsVerified=false});
            }
            catch(Exception ex){rows.Add(new {id,clockVerified=false,errorType=ex.GetType().Name,acousticVerified=false,lyricsVerified=false});}
            File.WriteAllText(Path.Combine(output,"native-youtube-summary.json"),JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));
        }
        Console.WriteLine("NATIVE_YOUTUBE_LAB " + JsonSerializer.Serialize(rows));
    }
}
