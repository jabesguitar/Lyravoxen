using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace Lyravoxen;

// Candidate only. Native MediaElement stays the default. No YouTube changes.
public sealed class ExperimentalLocalMedia : Grid
{
    private readonly MediaElement native = new() { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
    private WebView2? web;
    private Window? owner;
    private Uri? source;
    private string? tempDirectory;
    private long generation;
    private bool experimental;
    private double clock, duration, volume = 1;
    private Task commands = Task.CompletedTask;
    public event RoutedEventHandler? MediaOpened;
    public event RoutedEventHandler? MediaEnded;
    public event EventHandler<ExceptionRoutedEventArgs>? MediaFailed;
    public event EventHandler? ExperimentalFailed;
    public string ExperimentalError { get; private set; } = "";
    public ExperimentalLocalMedia()
    {
        Children.Add(native);
        native.MediaOpened += (_, e) => { if (!experimental) MediaOpened?.Invoke(this, e); };
        native.MediaEnded += (_, e) => { if (!experimental) MediaEnded?.Invoke(this, e); };
        native.MediaFailed += (_, e) => { if (!experimental) MediaFailed?.Invoke(this, e); };
        Loaded += (_, _) =>
        {
            var window = Window.GetWindow(this);
            if (window is null || window == owner) return;
            owner = window;
            window.Closed += (_, _) => { if (experimental) Close(); };
        };
    }
    public Uri? Source
    {
        get => source;
        set
        {
            Close();
            source = value;
            if (value is null) return;
            experimental = Environment.GetEnvironmentVariable("LYRAVOXEN_EXPERIMENTAL_LOCAL_WEBVIEW") == "1"
                && value.IsFile && string.Equals(Path.GetExtension(value.LocalPath), ".wav", StringComparison.OrdinalIgnoreCase);
            if (!experimental) { native.Source = value; return; }
            _ = OpenAsync(value, generation);
        }
    }
    public Duration NaturalDuration => experimental ? (duration > 0 ? new Duration(TimeSpan.FromSeconds(duration)) : Duration.Automatic) : native.NaturalDuration;
    public TimeSpan Position
    {
        get => experimental ? TimeSpan.FromSeconds(clock) : native.Position;
        set
        {
            if (!experimental) { native.Position = value; return; }
            double seconds = Math.Max(0, value.TotalSeconds);
            Queue("m.currentTime=" + JsonSerializer.Serialize(seconds));
        }
    }
    public double Volume
    {
        get => volume;
        set
        {
            volume = Math.Clamp(value, 0, 1);
            native.Volume = volume;
            if (experimental) Queue("m.volume=" + JsonSerializer.Serialize(volume));
        }
    }
    public void Play() { if (experimental) Queue("m.play().catch(()=>post('error'))"); else native.Play(); }
    public void Pause() { if (experimental) Queue("m.pause()"); else native.Pause(); }
    public void Stop() { if (experimental) Queue("m.pause();m.currentTime=0"); else native.Stop(); }
    public void Close()
    {
        generation++;
        experimental = false;
        source = null;
        clock = duration = 0;
        commands = Task.CompletedTask;
        native.Close();
        native.Source = null;
        if (web is not null)
        {
            Children.Remove(web);
            web.Dispose();
            web = null;
        }
        native.Visibility = Visibility.Visible;
        if (tempDirectory is not null)
        {
            try { Directory.Delete(tempDirectory, true); } catch (IOException) {} catch (UnauthorizedAccessException) {}
            tempDirectory = null;
        }
    }
    private void Fail(long session, string detail)
    {
        if (session != generation || !experimental) return;
        Close();
        ExperimentalError = detail;
        ExperimentalFailed?.Invoke(this, EventArgs.Empty);
    }
    private void Queue(string script)
    {
        var session = generation;
        var core = web?.CoreWebView2;
        if (core is null) return;
        commands = SendAsync(commands, core, session, script);
    }
    private async Task SendAsync(Task previous, CoreWebView2 core, long session, string script)
    {
        try
        {
            await previous;
            if (session != generation || !experimental) return;
            await core.ExecuteScriptAsync("(()=>{" + script + ";return true})()");
        }
        catch (Exception ex) { Fail(session, ex.Message); }
    }
    private async Task OpenAsync(Uri uri, long session)
    {
        try
        {
            // Only a single, explicitly selected local WAV is exposed to this local page.
            var dir = Path.Combine(Path.GetTempPath(), "lyravoxen-local-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            tempDirectory = dir;
            File.Copy(uri.LocalPath, Path.Combine(dir, "track.wav"));
            File.WriteAllText(Path.Combine(dir, "index.html"), """
<!doctype html><html><body style="margin:0;background:#080d12"><audio id="m" src="track.wav" preload="auto"></audio><script>
const m=document.getElementById('m');
function post(kind){chrome.webview.postMessage({kind,time:m.currentTime,duration:Number.isFinite(m.duration)?m.duration:0})}
m.addEventListener('loadedmetadata',()=>post('opened'));
m.addEventListener('ended',()=>post('ended'));
m.addEventListener('error',()=>post('error'));
setInterval(()=>post('clock'),80);
</script></body></html>
""");
            var view = new WebView2();
            web = view;
            native.Visibility = Visibility.Collapsed;
            Children.Add(view);
            await view.EnsureCoreWebView2Async();
            if (session != generation || web != view) return;
            var core = view.CoreWebView2;
            const string origin = "https://lyravoxen-offline.local/";
            core.SetVirtualHostNameToFolderMapping("lyravoxen-offline.local", dir, CoreWebView2HostResourceAccessKind.DenyCors);
            core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += (_, e) =>
            {
                if (e.Request.Uri != origin + "index.html" && e.Request.Uri != origin + "track.wav")
                    e.Response = core.Environment.CreateWebResourceResponse(null, 403, "Local only", "");
            };
            core.NavigationStarting += (_, e) => { if (e.Uri != origin + "index.html") e.Cancel = true; };
            core.NewWindowRequested += (_, e) => e.Handled = true;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.WebMessageReceived += (_, e) =>
            {
                if (session != generation || web != view || e.Source != origin + "index.html") return;
                try
                {
                    using var doc = JsonDocument.Parse(e.WebMessageAsJson);
                    var data = doc.RootElement;
                    var t = data.GetProperty("time").GetDouble();
                    var d = data.GetProperty("duration").GetDouble();
                    if (!double.IsFinite(t) || !double.IsFinite(d) || t < 0 || d < 0) return;
                    clock = t; duration = d;
                    switch (data.GetProperty("kind").GetString())
                    {
                        case "opened": Queue("m.volume=" + JsonSerializer.Serialize(volume)); MediaOpened?.Invoke(this, new RoutedEventArgs()); break;
                        case "ended": MediaEnded?.Invoke(this, new RoutedEventArgs()); break;
                        case "error": Fail(session, "Falha do mecanismo local experimental."); break;
                    }
                }
                catch (Exception ex) { Fail(session, ex.Message); }
            };
            core.Navigate(origin + "index.html");
        }
        catch (Exception ex) { Fail(session, ex.Message); }
    }
}
