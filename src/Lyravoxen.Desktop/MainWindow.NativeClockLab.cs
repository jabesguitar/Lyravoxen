using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Web.WebView2.Wpf;

namespace Lyravoxen;
public partial class MainWindow
{
    private bool _nativeClockLabBusy;
    private async Task ObserveNativeSearchClockAsync(WebView2 browser, string url)
    {
        if (Environment.GetEnvironmentVariable("LYRAVOXEN_NATIVE_CLOCK_LAB") != "1" ||
            string.IsNullOrWhiteSpace(_youTubeLabDirectory) || _nativeClockLabBusy ||
            !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            (uri.Host != "www.youtube.com" && uri.Host != "youtube.com") || uri.AbsolutePath != "/watch") return;
        var id = YouTubeLink.TryGetVideoId(url);
        if (string.IsNullOrWhiteSpace(id)) return;
        _nativeClockLabBusy = true;
        try
        {
            Directory.CreateDirectory(_youTubeLabDirectory);
            var path = Path.Combine(_youTubeLabDirectory,"native-clock.jsonl");
            var watch = Stopwatch.StartNew();
            const string script = "(function(){const u=new URL(location.href),v=document.querySelector('video.html5-main-video')||document.querySelector('video');return {id:u.searchParams.get('v'),hasVideo:!!v,seconds:v&&Number.isFinite(v.currentTime)?v.currentTime:null,duration:v&&Number.isFinite(v.duration)?v.duration:null,paused:v?v.paused:null,ready:v?v.readyState:null,volume:v?v.volume:null,muted:v?v.muted:null,rate:v?v.playbackRate:null,ad:!!document.querySelector('.ad-showing')};})()";
            for (int i=0;i<12;i++)
            {
                if (!ReferenceEquals(browser, ActiveBrowserView) || browser.CoreWebView2 is null) break;
                var raw = await browser.CoreWebView2.ExecuteScriptAsync(script);
                using var doc = JsonDocument.Parse(raw);
                var sample=doc.RootElement;
                if (sample.ValueKind != JsonValueKind.Object) break;
                if (!sample.TryGetProperty("id",out var got) || got.ValueKind != JsonValueKind.String || got.GetString()!=id) break;
                File.AppendAllText(path,JsonSerializer.Serialize(new{expected=id,elapsedMs=watch.Elapsed.TotalMilliseconds,sample})+Environment.NewLine);
                await Task.Delay(800);
            }
        }
        catch(Exception ex)
        {
            try { File.AppendAllText(Path.Combine(_youTubeLabDirectory,"native-clock-errors.jsonl"),JsonSerializer.Serialize(new{type=ex.GetType().Name,hresult=ex.HResult})+Environment.NewLine); }catch{}
        }
        finally { _nativeClockLabBusy=false; }
    }
}
