using System.IO;
using System.Diagnostics;
using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Opt-in local acoustic worker. Inputs are an existing private manifest and
/// a recording binding captured by the caller, not an arbitrary YouTube URL.
/// No live UI mutation, network call, or automatic catalogue save.</summary>
internal static class AcousticPreparationWorker
{
    internal sealed record Result(bool Ready,string Reason,string? JournalPath)
    { internal string? PartialJournalPath { get; init; } }
    // Both automatic and newly associated reference routes can use the
    // cooperative runtime. Preserve legacy/offline and unavailable-runtime paths.
    internal static async Task<Result> RunAssociatedAsync(string app,string legacyPython,string legacyScript,
        string manifest,string journal,LibraryVideo snapshot,AcousticEditorStage.Request request,
        bool allowCooperative,CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if(allowCooperative){
            var shadow=Path.Combine(app,"ai","acoustic-shadow");
            var python=Path.Combine(shadow,"runtime","python.exe");
            var script=Path.Combine(shadow,"v264_cooperative_review.py");
            if(File.Exists(python)&&File.Exists(script)){
                var result=await RunAsync(python,script,manifest,journal,snapshot,request,cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                // Never retry a binding/policy rejection or an ordinary abstention.
                if(result.Ready||result.PartialJournalPath is not null||
                    result.Reason is not ("worker_start" or "worker_failed" or "worker_timeout" or "worker_or_receipt_invalid"))
                    return result;
            }
        }
        cancellationToken.ThrowIfCancellationRequested();
        return await RunAsync(legacyPython,legacyScript,manifest,journal,snapshot,request,cancellationToken);
    }
    internal static async Task<Result> RunAsync(string python,string script,string manifest,string journal,
        LibraryVideo snapshot,AcousticEditorStage.Request request,CancellationToken cancellationToken)
    {
        if(!File.Exists(python)||!File.Exists(script)||!File.Exists(manifest)||
           !Path.IsPathFullyQualified(python)||!Path.IsPathFullyQualified(script)||!Path.IsPathFullyQualified(manifest)||
           new FileInfo(manifest).Length>2_000_000||AcousticEditorStage.Revision(snapshot)!=request.Revision)
            return new(false,"invalid_worker_input",null);
        // Only one explicit pair per invocation. Batch orchestration stays outside UI.
        try{
            using var d=JsonDocument.Parse(await File.ReadAllTextAsync(manifest,cancellationToken));
            var pairs=d.RootElement.GetProperty("pairs");
            if(!d.RootElement.GetProperty("authorized_local_inputs").GetBoolean()||pairs.GetArrayLength()!=1)
                return new(false,"manifest_scope",null);
            var p=pairs[0];var a=p.GetProperty("reference");var b=p.GetProperty("target");var k=request.Binding;
            if(p.GetProperty("pair_id").GetString()!=k.PairId||a.GetProperty("video_id").GetString()!=k.ReferenceId||
               b.GetProperty("video_id").GetString()!=k.TargetId||b.GetProperty("sha256").GetString()!=k.AudioSha256||
               a.GetProperty("annotations_sha256").GetString()!=k.AnnotationSha256)
                return new(false,"manifest_binding",null);
        }catch(Exception ex) when(ex is IOException or JsonException or InvalidOperationException or KeyNotFoundException or UnauthorizedAccessException)
        {return new(false,"manifest_invalid",null);}
        string temp=Path.Combine(Path.GetTempPath(),"Lyravoxen-Acoustic-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try{
            string output=Path.Combine(temp,"receipt.json");
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=temp};
            // -E and -s keep Python environment/user-site injection disabled,
            // but permit the trusted sibling modules in the configured worker directory.
            foreach(var arg in new[]{"-E","-s","-B",script,manifest,output})start.ArgumentList.Add(arg);
            start.Environment["PYTHONUTF8"]="1";
            start.Environment["OMP_NUM_THREADS"]="2";
            using var process=new Process{StartInfo=start};
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(TimeSpan.FromMinutes(4));
            if(!process.Start())return new(false,"worker_start",null);
            try{
                var stdout=BasicPitchNoteRuntimeClient.ReadBoundedAsync(process.StandardOutput,65536,deadline.Token);
                var stderr=BasicPitchNoteRuntimeClient.ReadBoundedAsync(process.StandardError,65536,deadline.Token);
                await process.WaitForExitAsync(deadline.Token);
                await Task.WhenAll(stdout,stderr);
                if(process.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length>4_000_000)
                    return new(false,"worker_failed",null);
                using var receipt=JsonDocument.Parse(await File.ReadAllTextAsync(output,deadline.Token));
                if(receipt.RootElement.GetArrayLength()!=1)return new(false,"receipt_scope",null);
                string raw=receipt.RootElement[0].GetRawText();
                var staged=AcousticEditorStage.Prepare(snapshot,request,raw);
                if(!staged.Ready&&staged.Reason=="incomplete_coverage"){
                    deadline.Token.ThrowIfCancellationRequested();
                    string partialPath=AcousticReviewJournal.PreservePartial(journal,snapshot,request,raw);
                    return new(false,"partial_review_preserved",null){PartialJournalPath=partialPath};
                }
                string path=AcousticReviewJournal.Preserve(journal,snapshot,request,raw);
                return new(true,"review_required",path);
            }finally{
                if(!process.HasExited){try{process.Kill(true);}catch(InvalidOperationException){}}
            }
        }catch(OperationCanceledException) when(!cancellationToken.IsCancellationRequested){return new(false,"worker_timeout",null);}
        catch(Exception ex) when(ex is IOException or InvalidDataException or JsonException or FormatException or InvalidOperationException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {return new(false,"worker_or_receipt_invalid",null);}
        finally{try{Directory.Delete(temp,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
}
