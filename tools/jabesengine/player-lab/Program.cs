using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Lyravoxen;

internal static class Program
{
    [STAThread] static void Main(string[] args) {
        var app=new Application();
        app.Run(new PlayerLab(args));
    }
}

internal sealed class PlayerLab : Window
{
    readonly WebView2 view=new();
    readonly TextBox url=new(){Text="https://www.youtube.com/watch?v=iMVVcwvyiPI",MinWidth=450};
    readonly TextBlock status=new(){Text="Carregue um link e clique em Play.",TextWrapping=TextWrapping.Wrap};
    readonly Button play=new(){Content="Play",IsEnabled=false,Padding=new Thickness(12,4,12,4)};
    readonly Button original=new(){Content="Carregar player original"};
    readonly Button reference=new(){Content="Carregar referência oficial"};
    readonly string root=Path.Combine(Path.GetTempPath(),"LyravoxenPlayerLab-"+Guid.NewGuid().ToString("N"));
    readonly string report;
    readonly bool probe;
    string session="",id="",mode="";
    bool ready,requested,blocked,loading;
    int? error;
    readonly List<double> samples=new();
    public PlayerLab(string[] args){
        probe=args.Length==2&&args[0]=="--probe";
        report=probe?Path.GetFullPath(args[1]):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Lyravoxen-PlayerLab.jsonl");
        Title="Lyravoxen — Laboratório de player independente";Width=1000;Height=700;MinWidth=700;MinHeight=520;
        var panel=new DockPanel();
        var bar=new WrapPanel{Margin=new Thickness(8)};
        foreach(var c in new Control[]{url,original,reference,play}){c.Margin=new Thickness(4);bar.Children.Add(c);}
        DockPanel.SetDock(bar,Dock.Top);panel.Children.Add(bar);
        DockPanel.SetDock(status,Dock.Bottom);status.Margin=new Thickness(10);panel.Children.Add(status);panel.Children.Add(view);Content=panel;
        original.Click+=async (_,_)=>await Load("original",url.Text);
        reference.Click+=async (_,_)=>await Load("reference",url.Text);
        play.Click+=async (_,_)=>await Play();
        Loaded+=async (_,_)=>{
            try{
                Directory.CreateDirectory(Path.Combine(root,"pages"));
                var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"profile"));
                await view.EnsureCoreWebView2Async(env);
                view.CoreWebView2.SetVirtualHostNameToFolderMapping("lyravoxen.local",Path.Combine(root,"pages"),CoreWebView2HostResourceAccessKind.Allow);
                view.CoreWebView2.WebMessageReceived+=OnMessage;
                Log("environment",new{webview=env.BrowserVersionString,os=Environment.OSVersion.VersionString});
                if(probe)await Probe();
            }catch(Exception ex){Log("fatal",new{exception=ex.GetType().Name});status.Text=ex.Message;if(probe)Close();}
        };
    }
    void Log(string kind,object detail){
        var line=JsonSerializer.Serialize(new{utc=DateTime.UtcNow,kind,mode,id,session,detail});
        File.AppendAllText(report,line+Environment.NewLine);
    }
    async Task Load(string selected,string input){
        if(loading||view.CoreWebView2 is null)return;
        var parsed=YouTubeLink.TryGetVideoId(input);
        if(parsed is null){status.Text="Link inválido.";return;}
        loading=true;ready=false;requested=false;blocked=false;error=null;samples.Clear();play.IsEnabled=false;
        id=parsed;mode=selected;session=Guid.NewGuid().ToString("N");
        try{
            string html=mode=="original"?YouTubePlayerPage.Build(id,session,autoplay:false):ReferencePage(id,session);
            var file=session+".html";
            await File.WriteAllTextAsync(Path.Combine(root,"pages",file),html);
            view.CoreWebView2.Navigate("https://lyravoxen.local/"+file);
            status.Text="Carregando "+mode+" — "+id;
            Log("load",new{origin="https://lyravoxen.local",autoplay=false});
        }finally{loading=false;}
    }
    async Task Play(){
        if(!ready||error.HasValue||requested||view.CoreWebView2 is null)return;
        requested=true;play.IsEnabled=false;Log("play_requested",new{});
        try{
            var token=JsonSerializer.Serialize(session);
            var dispatched=await view.CoreWebView2.ExecuteScriptAsync("(function(){if(typeof terminalError==='undefined'||terminalError||typeof sessionId==='undefined'||sessionId!=="+token+"||!player||typeof player.playVideo!=='function')return false;player.playVideo();return true;})()");
            Log("play_dispatch",new{dispatched=dispatched=="true"});
        }catch(Exception ex){Log("play_exception",new{exception=ex.GetType().Name});}
    }
    void OnMessage(object? sender,CoreWebView2WebMessageReceivedEventArgs e){
        if(!Uri.TryCreate(e.Source,UriKind.Absolute,out var u)||u.Host!="lyravoxen.local"||u.Scheme!="https")return;
        try{
            using var doc=JsonDocument.Parse(e.WebMessageAsJson);var r=doc.RootElement;
            if(!r.TryGetProperty("session",out var s)||s.GetString()!=session)return;
            var kind=r.GetProperty("type").GetString();
            if(kind=="ready"){ready=true;play.IsEnabled=!requested&&!error.HasValue;status.Text="Player pronto. Clique em Play.";Log("ready",new{});}
            if(kind=="playerError"){error=r.GetProperty("code").GetInt32();play.IsEnabled=false;status.Text="YouTube recusou a reprodução: "+error;Log("player_error",new{code=error});}
            if(kind=="autoplayBlocked"){blocked=true;Log("autoplay_blocked",new{});}
            if(kind=="time"&&ready&&!error.HasValue&&r.GetProperty("state").GetInt32()==1&&
               YouTubeLink.TryGetVideoId(r.GetProperty("videoUrl").GetString())==id){
                var t=r.GetProperty("seconds").GetDouble();var d=r.GetProperty("duration").GetDouble();
                if(double.IsFinite(t)&&double.IsFinite(d)&&d>0&&t>=0&&t<=d+.25){if(samples.Count<15000)samples.Add(t);status.Text="Reproduzindo: "+t.ToString("F1")+" s";}
            }
        }catch(Exception ex) when(ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException){}
    }
    bool ClockVerified=>!error.HasValue&&samples.Count>=3&&samples[^1]-samples[0]>=3;
    async Task Probe(){
        // Paired comparison of two integrations in the same VM, not a bypass.
        foreach(var video in new[]{"M7lc1UVf-VE","iMVVcwvyiPI"}){
            foreach(var selected in new[]{"original","reference"}){
                await Load(selected,video);
                var until=DateTime.UtcNow.AddSeconds(22);
                while(!ready&&!error.HasValue&&DateTime.UtcNow<until)await Task.Delay(250);
                if(ready&&!error.HasValue)await Play();
                until=DateTime.UtcNow.AddSeconds(18);
                while(!ClockVerified&&!error.HasValue&&!blocked&&DateTime.UtcNow<until)await Task.Delay(250);
                Log("case_result",new{ready,requested,error,blocked,clockVerified=ClockVerified,samples=samples.Count,clockSpan=samples.Count>0?samples[^1]-samples[0]:0});
            }
        }
        Close();
    }
    static string ReferencePage(string video,string token)=>"""
<!doctype html><html><head><meta charset="utf-8"><meta name="referrer" content="strict-origin-when-cross-origin"><style>html,body,#player{width:100%;height:100%;margin:0}</style></head>
<body><div id="player"></div><script>
var player; let terminalError=false; const sessionId=__TOKEN__;
function send(type,data={}){chrome.webview.postMessage({...data,type,session:sessionId})}
function onYouTubeIframeAPIReady(){
 player=new YT.Player("player",{videoId:__VIDEO__,width:"100%",height:"100%",playerVars:{origin:location.origin,controls:1},events:{
 onReady:()=>send("ready"),onError:e=>{terminalError=true;send("playerError",{code:e.data})},
 onAutoplayBlocked:()=>send("autoplayBlocked")
 }});
}
setInterval(()=>{if(!terminalError&&player&&typeof player.getCurrentTime==="function")
 send("time",{seconds:player.getCurrentTime(),duration:player.getDuration(),state:player.getPlayerState(),videoUrl:player.getVideoUrl()})},200);
</script><script src="https://www.youtube.com/iframe_api"></script></body></html>
""".Replace("__TOKEN__",JsonSerializer.Serialize(token)).Replace("__VIDEO__",JsonSerializer.Serialize(video));
}
