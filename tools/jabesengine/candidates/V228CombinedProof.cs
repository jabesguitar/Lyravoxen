using Lyravoxen.Models;
using Lyravoxen.Services;
using System.Text.Json;

internal static class V228CombinedProof
{
    internal static int Run()
    {
        var checks=new Dictionary<string,bool>();
        void Check(string name,bool value)=>checks[name]=value;
        string[] lines={"Inicio calmo","Passagem nova","Caminho firme","Final sereno"};
        double[] times={2,5,8,12};
        var v=new LibraryVideo{VideoId="test0000001",TrackName="Controle",Artist="Autor controle",FullLyrics=string.Join("\n",lines)};
        var words=lines.SelectMany((s,i)=>s.Split(' ').Select((t,j)=>new WordCue{Text=t,StartSeconds=times[i]+j*.4,EndSeconds=times[i]+j*.4+.3,Confidence=.99})).ToList();
        var p=new SyncProfile{SourceVideoId=v.VideoId,SourceDurationSeconds=16,CompositionKey=SyncProfileStore.BuildCompositionKey(v.TrackName,v.Artist),
            LyricsRevision=SyncProfileStore.ComputeLyricsRevision(v.FullLyrics),ExpectedWordCount=words.Count,Words=words,Confidence=.99,Status=SyncProfileStatus.Validated};
        v.Cues=new(){new(){Text=lines[0],Seconds=2.1,IsManual=true,Confidence=.99},new(){Text=lines[2],Seconds=6},new(){Text=lines[3],Seconds=12.1}};
        var before=JsonSerializer.Serialize(v);
        var r=CombinedExactTimelineRepair.Plan(v,p,16);
        Check("combined_recovers_missing_and_wrong",r is {Inserted:1,Corrected:1,Preserved:2}&&r.Cues.Count==4&&r.Cues[1].Seconds==5&&r.Cues[2].Seconds==8);
        Check("correct_manual_preserved",r is not null&&r.Cues[0].Seconds==2.1&&r.Cues[0].IsManual&&r.Cues[0].Confidence==.99&&r.Cues[3].Seconds==12.1);
        Check("new_or_changed_review_only",r is not null&&r.Cues[1].NeedsReview&&r.Cues[2].NeedsReview&&!r.Cues[0].NeedsReview&&!r.Cues[3].NeedsReview);
        Check("source_immutable",before==JsonSerializer.Serialize(v));
        Check("old_completion_rejects_mixed",!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(v,p,16,out _));
        Check("wrong_duration",CombinedExactTimelineRepair.Plan(v,p,17)==null);
        v.Cues[1].IsManual=true;Check("manual_conflict",CombinedExactTimelineRepair.Plan(v,p,16)==null);v.Cues[1].IsManual=false;
        v.Cues[1].Seconds=7.5;Check("uncertain_error",CombinedExactTimelineRepair.Plan(v,p,16)==null);
        v.Cues[1].Seconds=8;Check("pure_missing_uses_existing_route",CombinedExactTimelineRepair.Plan(v,p,16)==null);
        v.Cues[1].Seconds=6;v.Cues[1].Text="Letra diferente";Check("wrong_text",CombinedExactTimelineRepair.Plan(v,p,16)==null);v.Cues[1].Text=lines[2];
        p.Status=SyncProfileStatus.NeedsReview;Check("unvalidated_profile",CombinedExactTimelineRepair.Plan(v,p,16)==null);p.Status=SyncProfileStatus.Validated;
        p.SourceVideoId="test0000002";Check("wrong_recording",CombinedExactTimelineRepair.Plan(v,p,16)==null);p.SourceVideoId=v.VideoId;
        p.LyricsRevision="different";Check("wrong_revision",CombinedExactTimelineRepair.Plan(v,p,16)==null);p.LyricsRevision=SyncProfileStore.ComputeLyricsRevision(v.FullLyrics);
        Console.WriteLine("V228_COMBINED "+JsonSerializer.Serialize(new{passed=checks.Values.Count(x=>x),total=checks.Count,checks,synthetic=true,projectionAuthority=false}));
        return checks.Values.All(x=>x)?0:1;
    }
}
