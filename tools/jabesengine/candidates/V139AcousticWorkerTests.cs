using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Nodes;
using Lyravoxen.Models;
using Lyravoxen.Services;
using S=Lyravoxen.Services.AcousticEditorStage;
using B=Lyravoxen.Services.BlindPhraseReviewBridge;
internal static class AcousticWorkerTests
{
    internal static async Task Run(string python,string script,string dir)
    {
        var all=JsonNode.Parse(File.ReadAllText(Path.Combine(dir,"manifest.json")))!;
        var pair=all["pairs"]![0]!.DeepClone();
        var target=pair["target"]!;var reference=pair["reference"]!;
        var id=target["video_id"]!.GetValue<string>();
        var video=new LibraryVideo{VideoId=id,TrackName="Controlled fixture",Artist="Fixture",LyricsRevision="rev1",FullLyrics="A\nB\nC\nD",
            Sections=new(){new LyricsSectionBlock{SectionId="verse",Label="Verse",Lines=new(){"A","B","C","D"}}},
            ExecutionOrder=new(){new LyricsExecutionOccurrence{SectionId="verse",OccurrenceIndex=1}}};
        var binding=new B.Binding(pair["pair_id"]!.GetValue<string>(),reference["video_id"]!.GetValue<string>(),id,
            target["sha256"]!.GetValue<string>(),reference["annotations_sha256"]!.GetValue<string>(),36);
        var req=new S.Request(S.Revision(video),1,binding);
        var before=JsonSerializer.Serialize(video);
        var input=Path.Combine(dir,"one-pair.json");
        File.WriteAllText(input,new JsonObject{["authorized_local_inputs"]=true,["pairs"]=new JsonArray(pair.DeepClone())}.ToJsonString());
        var journal=Path.Combine(dir,"journal");
        var output=await AcousticPreparationWorker.RunAsync(python,script,input,journal,LyricsEditorDraft.CreatePreparationSnapshot(video),req,CancellationToken.None);
        if(!output.Ready||output.JournalPath==null)throw new Exception(output.Reason);
        var stage=AcousticReviewJournal.Open(output.JournalPath,video,req);
        if(!stage.Ready||stage.Draft==null||stage.Draft.Cues.Count!=4)throw new Exception(stage.Reason);
        var expected=new[]{3d,11d,19d,27d};
        if(stage.Draft.Cues.Where((c,i)=>Math.Abs(c.Seconds-expected[i])>.002||!c.NeedsReview).Any())throw new Exception("timing");
        if(JsonSerializer.Serialize(video)!=before)throw new Exception("unexpected catalogue mutation");
        var wrong=await AcousticPreparationWorker.RunAsync(python,script,input,journal,LyricsEditorDraft.CreatePreparationSnapshot(video),req with{Binding=binding with{AudioSha256=new string('0',64)}},CancellationToken.None);
        if(wrong.Ready||wrong.Reason!="manifest_binding")throw new Exception("wrong hash");
        video.LyricsRevision="rev2";
        if(AcousticReviewJournal.Open(output.JournalPath,video,req).Ready)throw new Exception("stale receipt");
        Console.WriteLine("JABESENGINE_ACOUSTIC_WORKER "+JsonSerializer.Serialize(new{verified=true,actualProcess=true,originalEditor=true,immutableJournal=true,proposed=4,wrongHashRejected=true,staleRevisionRejected=true,synthetic=true,automaticProjection=false,productionIntegrated=false}));
    }
}
