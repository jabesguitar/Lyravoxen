using Lyravoxen.Models;
using Lyravoxen.Services;
using static Lyravoxen.Services.AiSyncIncrementalSessionContract;

var binding = new SourceBinding("vocal","playback","composition","lyrics-r1","gen-1","vocal-seq","target-seq")
{ VocalAudioSha256 = new string('a',64), PlaybackAudioSha256 = new string('b',64) };
var session = new Session("s1","video1",1,State.MappingPlayback,1,4){ Binding=binding };
var buffer = new ProgressiveProjectionBuffer(session,4,20);
int count=0;
void Check(bool condition,string label)
{
    if(!condition) throw new InvalidOperationException("FAIL: "+label);
    Console.WriteLine("PASS: "+label); count++;
}
LyricCue Cue(double t,string text,int line,int occurrence=1) => new()
{ Seconds=t,Text=text,SectionId="section",OccurrenceIndex=occurrence,SourceLineIndex=line };
ProgressiveProjectionBuffer.Batch Batch(int ordinal,double coverage,bool final,params LyricCue[] cues)
    => new("s1","video1",1,binding,ordinal,cues,coverage,final);

Check(buffer.Read(0,3).WaitingForEvidence,"empty session does not project");
var a=Cue(4,"primeira",0);
var first=Batch(0,6,false,a);
Check(!buffer.TryAppend(first,1,false,out _),"unsigned/unauthorized candidate rejected");
Check(!buffer.TryAppend(first with { PlaybackId="wrong" },1,true,out _),"wrong video rejected");
Check(!buffer.TryAppend(first with { Revision=2 },1,true,out _),"stale revision rejected");
Check(!buffer.TryAppend(first with { Binding=binding with { CancellationGenerationId="old" } },1,true,out _),"stale generation rejected");
Check(!buffer.TryAppend(first with { StartOrdinal=1 },1,true,out _),"missing prefix rejected");
Check(buffer.TryAppend(first,1,true,out _),"first block accepted before whole track is prepared");
a.Text="mutated";
Check(buffer.Read(2.99,1).Text=="","no early transition");
var v=buffer.Read(3,3);
Check(v.Text=="primeira" && v.CoveragePercent==25 && v.ReadyCues==1 && !v.IsComplete,"first phrase projects 1s early at 25 percent");
Check(!buffer.TryGetCompleteForPersistence(out _),"partial timeline cannot be marked complete");
Check(buffer.Read(5.01,3).WaitingForEvidence && buffer.Read(5.01,3).Text=="","no extrapolation beyond verified coverage");
Check(!buffer.TryAppend(Batch(1,9,false,Cue(5,"retroactive",1)),4,true,out _),"cannot insert inside verified time span");
var unreviewed=Cue(8,"segunda",1); unreviewed.NeedsReview=true;
Check(!buffer.TryAppend(Batch(1,9,false,unreviewed),4,true,out _),"unreviewed cue rejected");
Check(buffer.TryAppend(Batch(1,9,false,Cue(8,"segunda",1)),4,true,out _),"next phrase delivered while playback advances");
Check(buffer.Read(7,1).Text=="segunda" && buffer.Read(7,1).CoveragePercent==50,"second phrase anticipates at 50 percent");
Check(buffer.Read(3,3).Text.Contains("segunda"),"multi-line block uses validated prefix");
Check(!buffer.TryAppend(Batch(2,20,true,Cue(12,"terceira",2)),10,true,out _),"premature complete rejected");
Check(!buffer.TryAppend(Batch(2,20,true,Cue(16,"quarta",3),Cue(12,"terceira",2)),10,true,out _),"reversed cues rejected atomically");
Check(buffer.TryAppend(Batch(2,20,true,Cue(12,"terceira",2),Cue(16,"quarta",0,2)),12,true,out _),"final batch accepted with measured late deadline");
Check(buffer.Read(15,1).Text=="quarta" && buffer.Read(15,1).MissedDeadlines==1,"missed lead reported instead of hidden");
Check(buffer.Read(3,1).Text=="primeira","backward seek preserves verified original time");
Check(buffer.TryGetCompleteForPersistence(out var saved)&&saved.Count==4&&saved[0].Seconds==4,"complete validated timeline available for transactional persistence");
saved[0].Text="changed";
Check(buffer.Read(3,1).Text=="primeira","persistence snapshot does not mutate projection");
Check(!buffer.TryAppend(first,16,true,out _),"no append after completion");
buffer.Cancel();
Check(buffer.Read(15,1).Text==""&&!buffer.TryGetCompleteForPersistence(out _),"cancel clears prior track and prevents persistence");
Console.WriteLine($"PROGRESSIVE_PROJECTION_PASS {count} checks; controlled inputs, not a real song or acoustic backend.");
