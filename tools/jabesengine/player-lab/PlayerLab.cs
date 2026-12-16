using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Lyravoxen;

internal static class PlayerLab
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--selftest")
        {
            const string id = "iMVVcwvyiPI";
            var url = "https://www.youtube.com/watch?v=" + id + "&list=RD" + id + "&start_radio=1";
            if (YouTubeLink.TryGetVideoId(url) != id ||
                YouTubeLink.TryGetVideoId("https://example.org/watch?v=" + id) is not null)
                return 1;
            var page = YouTubePlayerPage.Build(id, "lab-session", autoplay:false);
            if (!page.Contains("videoId:'"+id+"'") ||
                !page.Contains("const resumeAutoplay = false;") ||
                !page.Contains("origin:'https://lyravoxen.local'") ||
                !page.Contains("if(terminalError")) return 2;
            Console.WriteLine("PLAYER_LAB_SELFTEST_OK");
            return 0;
        }
        var app = new Application();
        app.Run(new LabWindow());
        return 0;
    }
}
internal sealed class LabWindow : Window
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "Lyravoxen-PlayerLab", Guid.NewGuid().ToString("N"));
    private readonly TextBox url = new() { Text="https://www.youtube.com/watch?v=iMVVcwvyiPI", MinWidth=380, Margin=new Thickness(4) };
    private readonly Button load = new() { Content="Carregar link", Margin=new Thickness(4), Padding=new Thickness(10,4,10,4) };
    private readonly TextBlock status = new() { Text="Carregue o link e clique no Play visível do vídeo.", Margin=new Thickness(8), TextWrapping=TextWrapping.Wrap };
    private readonly WebView2 player = new() { MinHeight=240 };
    private readonly TextBox output = new() { IsReadOnly=true, TextWrapping=TextWrapping.Wrap, VerticalScrollBarVisibility=ScrollBarVisibility.Auto, MaxHeight=140, Margin=new Thickness(8) };
    private string session="", expected="";
    private bool terminal;
    private bool ready;
    private double? last;
    private int advances;
    private DateTime lastSample;
    public LabWindow()
    {
        Title="Lyravoxen | Laboratório independente de reprodução";
        Width=980;Height=700;MinWidth=640;MinHeight=460;
        var dock=new DockPanel();
        var bar=new WrapPanel();
        bar.Children.Add(url);bar.Children.Add(load);
        DockPanel.SetDock(bar,Dock.Top);dock.Children.Add(bar);
        DockPanel.SetDock(status,Dock.Top);dock.Children.Add(status);
        DockPanel.SetDock(output,Dock.Bottom);dock.Children.Add(output);
        dock.Children.Add(player);Content=dock;
        Directory.CreateDirectory(Path.Combine(root,"page"));
        output.Text="Relatório local: "+Path.Combine(root,"player-evidence.jsonl")+Environment.NewLine;
        load.Click+=async (_,_)=>await LoadAsync();
        Closed+=(_,_)=>player.Dispose();
    }
    private void Log(string kind,double? seconds=null,int? state=null,int? error=null)
    {
        var row=new {utc=DateTime.UtcNow,videoId=expected,kind,seconds,state,error,ready,
            verifiedClock=advances>=3&&!terminal, runtime=player.CoreWebView2?.Environment.BrowserVersionString};
        var line=JsonSerializer.Serialize(row);
        File.AppendAllText(Path.Combine(root,"player-evidence.jsonl"),line+Environment.NewLine);
        if(kind!="time"){output.AppendText(line+Environment.NewLine);output.ScrollToEnd();}
    }
    private async System.Threading.Tasks.Task LoadAsync()
    {
        var id=YouTubeLink.TryGetVideoId(url.Text);
        if(id is null){status.Text="Link inválido.";return;}
        load.IsEnabled=false;
        try {
            if(player.CoreWebView2 is null){
                var env=await CoreWebView2Environment.CreateAsync(userDataFolder:Path.Combine(root,"webview"));
                await player.EnsureCoreWebView2Async(env);
                player.CoreWebView2.SetVirtualHostNameToFolderMapping("lyravoxen.local",Path.Combine(root,"page"),CoreWebView2HostResourceAccessKind.Allow);
                player.CoreWebView2.WebMessageReceived+=OnMessage;
            }
            session=Guid.NewGuid().ToString("N");expected=id;terminal=false;ready=false;last=null;advances=0;lastSample=DateTime.MinValue;
            File.WriteAllText(Path.Combine(root,"page","index.html"),YouTubePlayerPage.Build(id,session,autoplay:false));
            status.Text="Aguardando o player. Clique no Play dentro do vídeo quando aparecer.";
            Log("load");player.CoreWebView2.Navigate("https://lyravoxen.local/index.html");
        }catch(Exception ex){status.Text="Falha de inicialização: "+ex.GetType().Name;Log("initialization_failed");}
        finally{load.IsEnabled=true;}
    }
    private void OnMessage(object? sender,CoreWebView2WebMessageReceivedEventArgs e)
    {
        try {
            if(e.Source!="https://lyravoxen.local/index.html")return;
            using var doc=JsonDocument.Parse(e.WebMessageAsJson);var r=doc.RootElement;
            if(!r.TryGetProperty("session",out var s)||s.GetString()!=session||terminal)return;
            var kind=r.GetProperty("type").GetString();
            if(kind=="playerError"){
                terminal=true;var error=r.GetProperty("code").GetInt32();Log("player_error",error:error);
                status.Text="YouTube recusou ou falhou na reprodução. Código "+error+". Nenhum relógio artificial será utilizado.";return;
            }
            if(kind=="ready"){ready=true;Log("ready");status.Text="Player pronto. Clique no Play dentro do vídeo.";return;}
            if(kind=="autoplayBlocked"){Log("autoplay_blocked");return;}
            if(kind!="time"||!ready||!r.TryGetProperty("videoUrl",out var v)||YouTubeLink.TryGetVideoId(v.GetString())!=expected)return;
            var time=r.GetProperty("seconds").GetDouble();var state=r.GetProperty("state").GetInt32();
            var duration=r.GetProperty("duration").GetDouble();
            if(!double.IsFinite(time)||!double.IsFinite(duration)||duration<=0||time<0||time>duration+.25)return;
            var now=DateTime.UtcNow;if((now-lastSample).TotalSeconds<1)return;lastSample=now;
            if(state==1&&last.HasValue&&time>last.Value+.15&&time-last.Value<5)advances++;
            else advances=0;
            last=state==1?time:null;
            Log("time",time,state);
            status.Text=advances>=3?"Relógio real avançando: "+time.ToString("F1")+" s":"Estado "+state+" — "+time.ToString("F1")+" s";
        }catch(JsonException){}catch(InvalidOperationException){}catch(IOException){}catch(UnauthorizedAccessException){}
    }
}
