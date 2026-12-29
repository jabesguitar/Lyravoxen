using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
namespace Lyravoxen;

// UI dispatcher only. A reservation never calls Play, owns a single source and expires on session change.
internal sealed class Standby402
{
    readonly MediaElement player;
    readonly Uri uri;
    readonly string key;
    readonly long length,ticks;
    bool ready,closed;
    internal Standby402(MediaElement player,string key,string path){
        this.player=player; this.key=key;
        var f=new FileInfo(path);
        uri=new Uri(f.FullName);length=f.Length;ticks=f.LastWriteTimeUtc.Ticks;
    }
    internal async Task<bool> Prepare(double duration, CancellationToken token){
        if(closed || ready || token.IsCancellationRequested || !uri.IsFile || !(duration>0))return false;
        var signal=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Opened(object? o,RoutedEventArgs args)=>signal.TrySetResult(true);
        void Failed(object? o,ExceptionRoutedEventArgs args)=>signal.TrySetResult(false);
        player.MediaOpened+=Opened;player.MediaFailed+=Failed;
        try{
            player.IsMuted=true;
            player.Source=uri;
            player.Pause();
            if(!await signal.Task.WaitAsync(TimeSpan.FromSeconds(4),token) || closed ||
                token.IsCancellationRequested || !player.IsMuted || player.Source!=uri ||
                !player.NaturalDuration.HasTimeSpan || Math.Abs(player.NaturalDuration.TimeSpan.TotalSeconds-duration)>.75)return false;
            ready=true;
            return true;
        }catch(Exception e) when(e is TimeoutException or OperationCanceledException or InvalidOperationException or IOException){return false;}
        finally{
            player.MediaOpened-=Opened;player.MediaFailed-=Failed;
            if(!ready)Cancel();
        }
    }
    internal void Cancel(){
        if(closed)return;
        closed=true;
        if(player.Source==uri){player.IsMuted=true;player.Close();player.Source=null;}
    }
    internal bool Take(string session,string path){
        if(!ready || closed || key!=session || !player.IsMuted || player.Source!=uri)return false;
        try{
            var f=new FileInfo(path);
            if(new Uri(f.FullName)!=uri || f.Length!=length || f.LastWriteTimeUtc.Ticks!=ticks)return false;
            closed=true;
            return true;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
}
