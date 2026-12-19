using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;
using P=Lyravoxen.Services.StructuralReviewProcess;
using A=Lyravoxen.Services.StructuralEditorDraftAdapter;
LibraryVideo Fixture()=>new(){
    VideoId="target",TrackName="Original",Artist="Lab",FullLyrics="Alpha\nBeta",LyricsRevision="r1",
    Sections=new(){new LyricsSectionBlock{SectionId="v",Label="verse",Lines=new(){"Alpha"}},
                   new LyricsSectionBlock{SectionId="c",Label="chorus",Lines=new(){"Beta"}}},
    ExecutionOrder=new(){new LyricsExecutionOccurrence{SectionId="v",OccurrenceIndex=1},
                        new LyricsExecutionOccurrence{SectionId="c",OccurrenceIndex=1},
                        new LyricsExecutionOccurrence{SectionId="c",OccurrenceIndex=2}}
};
P.Request Request(LibraryVideo v)=>new(new(SyncProfileStore.BuildCompositionKey(v.TrackName,v.Artist,v.Composer),v.VideoId,"ref","s",A.Revision(v,1)),
    new string('a',64),new string('b',64),new string('c',64),20,A.Cards(v,1).Select(A.Id).ToArray());
P.Result Reply(P.Request q,params double?[] t)=>new(true,"review_only",q.Occurrences.Select((id,i)=>new P.Line(id,t[i])).ToArray());
LyricCue Cue(LyricsCardDefinition c,double t,bool manual=false,bool review=false)=>new(){SectionId=c.SectionId,OccurrenceIndex=c.OccurrenceIndex,SourceLineIndex=c.SourceLineIndex,Text=c.Text,Seconds=t,IsManual=manual,NeedsReview=review};
int pass=0,fail=0;
void Check(string n,bool ok){Console.WriteLine($"V234 {n} {ok}");if(ok)pass++;else fail++;}
var v=Fixture();var q=Request(v);var before=JsonSerializer.Serialize(v);
var result=A.Prepare(v,1,"s",q,Reply(q,2,6,12));
Check("new_complete_draft",result.Ready&&result.Proposed==3&&result.Draft!.Cues.All(c=>c.NeedsReview&&!c.IsManual));
Check("actual_model_unchanged",before==JsonSerializer.Serialize(v)&&v.Cues.Count==0);
Check("refrain_occurrences_distinct",q.Occurrences[1]!=q.Occurrences[2]&&result.Draft!.Cues[1].OccurrenceIndex==1&&result.Draft.Cues[2].OccurrenceIndex==2);
Check("partial_cannot_stage",!A.Prepare(v,1,"s",q,Reply(q,2,null,12)).Ready);
Check("wrong_session",!A.Prepare(v,1,"stale",q,Reply(q,2,6,12)).Ready);
v.Cues.Add(Cue(A.Cards(v,1)[0],2.25,true));q=Request(v);before=JsonSerializer.Serialize(v);
result=A.Prepare(v,1,"s",q,Reply(q,2,6,12));
Check("preserves_manual",result.Ready&&result.Preserved==1&&result.Proposed==2&&result.Draft!.Cues[0].IsManual&&result.Draft.Cues[0].Seconds==2.25);
Check("no_write_after_repair",before==JsonSerializer.Serialize(v));
Check("crossing_rejected",!A.Prepare(v,1,"s",q,Reply(q,2,1,12)).Ready);
v.Cues.Add(Cue(A.Cards(v,1)[1],7,review:true));q=Request(v);
result=A.Prepare(v,1,"s",q,Reply(q,2,6,12));
Check("repairs_unapproved_only",result.Ready&&result.Draft!.Cues[1].Seconds==6&&v.Cues[1].Seconds==7);
v.FullLyrics+=" changed";Check("changed_revision_rejected",!A.Prepare(v,1,"s",q,Reply(q,2,6,12)).Ready);
v=Fixture();var cards=A.Cards(v,1);v.Cues=cards.Select((c,i)=>Cue(c,2+5*i)).ToList();q=Request(v);
Check("approved_complete_noop",A.Prepare(v,1,"s",q,Reply(q,3,8,13)).Reason=="already_complete");
v.Cues[0].Text="wrong";q=Request(v);Check("approved_text_conflict",!A.Prepare(v,1,"s",q,Reply(q,2,6,12)).Ready);
v=Fixture();q=Request(v);Check("wrong_duration",!A.Prepare(v,1,"s",q,Reply(q,2,6,20)).Ready);
Check("wrong_card_size",!A.Prepare(v,2,"s",q,Reply(q,2,6,12)).Ready);
Console.WriteLine($"V234_RESULT passed={pass} failed={fail}");return fail==0?0:1;
