"""Run after V387 overlay, before dotnet build. No network or remote writes."""
from pathlib import Path
import sys
src=Path(sys.argv[1] if len(sys.argv)>1 else 'src/Lyravoxen.Desktop')
file=src/'MainWindow.GospelDiscovery.cs'
s=file.read_text(encoding='utf-8-sig')
def change(a,b):
    global s
    if s.count(a)!=1: raise RuntimeError('unexpected discovery anchor '+a[:60])
    s=s.replace(a,b)

anchor='    private Task<AutomaticMusicPreparation.Result>? QueueReplacementDiscovery'
change(anchor,'''    // V389: use previously reviewed composition hints before competing for the network.
    // Official clip metadata https://www.youtube.com/watch?v=VCYKcIphGb4
    // is a lookup key only. No recording, clock or acoustic authority is inherited.
    private IReadOnlyList<LyricsPreview> LocalReplacements389(string id, LibraryVideo? source)
    {
        var hint=KnownReferenceRecovery.For(id);
        if(hint is null)return Array.Empty<LyricsPreview>();
        var store=RecordingLyricsHoldStore.Shared;
        string rejected=store.ReplacementRejectedText(id,source);
        var choices=new List<LyricsPreview>();
        foreach(var item in _library.SelectMany(f=>f.Videos)){
            if(ReferenceEquals(item,source)||item.VideoId==id||store.IsRecordBlocked(item)||
               string.IsNullOrWhiteSpace(item.TrackName)||string.IsNullOrWhiteSpace(item.Artist))continue;
            if(KnownReferenceRecovery.Review(hint,item.TrackName,item.Artist,item.FullLyrics??"",rejected) is {} local)
                choices.Add(local);
            if(choices.Count>12)return Array.Empty<LyricsPreview>();
        }
        if(id=="M0phH2a8iFw"&&!store.IsHeld("VCYKcIphGb4")&&
           LyricsPreviewService.Cached("VCYKcIphGb4") is {} cached&&
           cached.SourceVideoId=="VCYKcIphGb4"&&
           KnownReferenceRecovery.Review(hint,cached.FoundTrack,cached.FoundArtist,cached.PlainText,rejected) is {} clip)
            choices.Add(clip);
        return AutomaticMusicPreparation.ReplacementCandidates(id,rejected,choices);
    }
    private bool Priority389(string id)=>_currentVideo?.VideoId==id||OnlineQueueHeadId==id;
    // Reserve capacity for live and next. Keep exactly one network worker.
    private int Capacity389(string id)=>Priority389(id)?14:12;
    private async Task EnterDiscovery389(string id,CancellationToken ct)
    {
        // Let already queued active tracks pass background jobs, with a bounded wait.
        // Always release before yielding, including on cancellation.
        for(int pass=0;pass<2;pass++){
            await _gospelSerial.WaitAsync(ct);
            try{
                if(Priority389(id)||!_gospelJobs.Keys.Any(Priority389)&&!_replacementJobs.Keys.Any(Priority389))return;
            }catch{_gospelSerial.Release();throw;}
            _gospelSerial.Release();
            await Task.Yield();
        }
        await _gospelSerial.WaitAsync(ct);
    }
'''+anchor)
old='        if(_replacementJobs.Count+_gospelJobs.Count>=12)return null;'
cache='''        if(_replacementResults.TryGetValue(id,out var done)&&done.Key==key&&DateTime.UtcNow-done.Created<TimeSpan.FromSeconds(90))
            return Task.FromResult(done.Result);'''
change(cache,'')
change(old,'''        var choices=LocalReplacements389(id,source);
        if(choices.Count>0&&RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source)==key){
            var result=new AutomaticMusicPreparation.Result(id,choices.Count==1?"replacement_local_ready":"replacement_local_conflict",null,null,null,null,0)
                {TextAlternatives=choices};
            if(_replacementResults.Count>=24&&!_replacementResults.ContainsKey(id))
                _replacementResults.Remove(_replacementResults.OrderBy(x=>x.Value.Created).First().Key);
            _replacementResults[id]=(key,DateTime.UtcNow,result);
            AppLog.Info("V389 "+id+": "+result.State+"; variantes="+choices.Count+"; consultas externas=0");
            if(_currentVideo?.VideoId==id&&!_lyricsEditorHasUnsavedChanges)
                StatusText.Text="Letra substituta local disponível em Consultar fontes musicais. Confira a versão. Tempos pendentes.";
            return Task.FromResult(result);
        }
        if(_replacementResults.TryGetValue(id,out var done)&&done.Key==key&&
            !done.Result.State.StartsWith("replacement_local_",StringComparison.Ordinal)&&DateTime.UtcNow-done.Created<TimeSpan.FromSeconds(90))
            return Task.FromResult(done.Result);
        _replacementResults.Remove(id);
        if(_replacementJobs.Count+_gospelJobs.Count>=Capacity389(id))return null;''')
guard='        if(_gospelJobs.Count+_replacementJobs.Count>=12&&!_gospelJobs.ContainsKey(id)&&!_replacementJobs.ContainsKey(id))return;'
change(guard,'')
anchor='        var v=source is null?null:LyricsEditorDraft.CreatePreparationSnapshot(source);'
change(anchor,guard.replace('>=12','>=Capacity389(id)')+'\n'+anchor)
change('        if(_gospelJobs.Count>=12)return null;','        if(_gospelJobs.Count+_replacementJobs.Count>=Capacity389(id))return null;')
assert s.count('await _gospelSerial.WaitAsync(ct);entered=true;')==2
s=s.replace('await _gospelSerial.WaitAsync(ct);entered=true;','await EnterDiscovery389(id,ct);entered=true;ct.ThrowIfCancellationRequested();').replace('ct.ThrowIfCancellationRequested();ct.ThrowIfCancellationRequested();','ct.ThrowIfCancellationRequested();')
file.write_text(s,encoding='utf-8')
print('V389 replacement lookup and foreground queue installed')
# Keep the priority that initiated a shared request, even before a player exists.
anchor='    private void QueueAutomaticMusic(string id,LyricsPreview preview,IEnumerable<LibraryFolder> folders)'
change(anchor,'''    internal static string PreparationRoute389(string entry,string id,LyricsPreview preview,LibraryVideo? source,int size)
    {
        if(entry is not ("Request" or "NextTrack" or "CurrentPlayback") ||
           !GospelDiscoveryProcess.ValidId(id) || source!=null && source.VideoId!=id)return "reject";
        if(RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source)!=null)return "replace";
        if(RecordingLyricsHoldStore.Shared.IsHeld(id) || source!=null &&
            (source.IsOffline || RecordingLyricsHoldStore.Shared.IsRecordBlocked(source)))return "reject";
        if(!AutomaticMusicPreparation.NeedsCooperative(id,preview,source,size))return "preserve";
        return string.IsNullOrWhiteSpace(source?.FullLyrics)?"discover":"repair";
    }
    private void QueueAutomaticMusic(string id,LyricsPreview preview,IEnumerable<LibraryFolder> folders,
        AiPreparationPriority priority=AiPreparationPriority.CurrentPlayback)''')
change('        if(RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source) is not null){',
'''        var route=PreparationRoute389(priority.ToString(),id,preview,source,_maxProjectionLines);
        if(route=="preserve"||route=="reject")return;
        if(route=="replace"){''')
change('        if(!AutomaticMusicPreparation.NeedsCooperative(id,preview,v,_maxProjectionLines))return;','')
file.write_text(s,encoding='utf-8')
gp=src/'MainWindow.AiPreparationIntegration.cs'
s=gp.read_text(encoding='utf-8-sig')
change('QueueAutomaticMusic(videoId,result,snapshot);','QueueAutomaticMusic(videoId,result,snapshot,priority);')
change('QueueAutomaticMusic(videoId,preview,_library);','QueueAutomaticMusic(videoId,preview,_library,priority);')
gp.write_text(s,encoding='utf-8')
