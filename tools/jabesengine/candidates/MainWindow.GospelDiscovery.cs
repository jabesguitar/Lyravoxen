using System.IO;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Wpf=System.Windows;
namespace Lyravoxen;
public partial class MainWindow
{
    // Shared preparation path (Pedidos, Próxima música, Ao vivo), advisory only.
    private readonly Dictionary<string,Task<GospelDiscoveryProcess.Result>> _gospelJobs=new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _gospelSerial=new(1,1);
    private CancellationTokenSource _gospelStop=new();
    private void StopGospelDiscovery(){var old=_gospelStop;_gospelStop=new();old.Cancel();old.Dispose();}
    private Task<GospelDiscoveryProcess.Result>? QueueGospelDiscovery(string id)
    {
        if(_aiPreparationMode==AiPreparationMode.Offline||!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id))return null;
        if(_gospelJobs.TryGetValue(id,out var existing))return existing;
        if(_gospelJobs.Count>=12)return null;
        var ct=_gospelStop.Token;
        async Task<GospelDiscoveryProcess.Result> Work(){
            // Ensure registration before a synchronous failure or cache hit completes.
            await Task.Yield();
            bool entered=false;
            try{
                await _gospelSerial.WaitAsync(ct);entered=true;ct.ThrowIfCancellationRequested();
                string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen","Discovery");
                var result=await GospelDiscoveryProcess.RunAsync(AppContext.BaseDirectory,dir,id,ct);
                AppLog.Info("Descoberta musical "+id+": "+result.Reason+"; candidatos="+result.Candidates.Count+"; consultas="+result.Requests);
                return result;
            }catch(OperationCanceledException){return new(false,"cancelled",id,Array.Empty<GospelDiscoveryProcess.Candidate>(),false,0);}
            finally{if(entered)_gospelSerial.Release();_gospelJobs.Remove(id);}
        }
        var task=Work();_gospelJobs[id]=task;return task;
    }
    private async void GospelDiscovery_Click(object sender,Wpf.RoutedEventArgs e)
    {
        var v=_currentVideo;if(v is null||v.IsOffline)return;
        var id=v.VideoId;var token=_linkCheckToken;
        try{
            var job=QueueGospelDiscovery(id);
            if(job is null){Wpf.MessageBox.Show(this,"Busca indisponível no modo OFFLINE, gravação suspensa ou fila cheia.","Descoberta musical");return;}
            var result=await job;
            if(_linkCheckToken!=token||!ReferenceEquals(v,_currentVideo)||_aiPreparationMode==AiPreparationMode.Offline)return;
            string body=result.Ready
                ? (result.Candidates.Count==0?"Nenhuma fonte candidata localizada.":string.Join("\n",result.Candidates.Take(12).Select(x=>x.Title+" — "+x.Detail)))+"\n\nEstado: "+result.Reason+"; consultas: "+result.Requests+"\nFontes para revisão. Duração e álbum são pistas, não prova de sincronismo. Nenhuma alteração de letra ou projeção."
                :"Descoberta indisponível: "+result.Reason;
            Wpf.MessageBox.Show(this,body,"Motor LYRAVOXEN — fontes musicais");
        }catch(Exception ex){AppLog.Error("Falha na descoberta musical.",ex);}
    }
}
