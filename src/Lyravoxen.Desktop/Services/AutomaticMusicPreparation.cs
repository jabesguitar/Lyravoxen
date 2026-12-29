using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

// Shared, bounded preparation. Discovery and text retrieval are automatic;
// acoustic work requires an explicitly associated local pair. No authority
// to save, project, capture platform audio or alter an approved timeline.
internal static class AutomaticMusicPreparation
{
    internal sealed record Result(string Recording,string State,LyricsPreview? Text,string? Revision,
        AcousticEditorStage.Request? Request,string? JournalPath,double Seconds)
    {
        internal IReadOnlyList<LyricsPreview> TextAlternatives { get; init; }=Array.Empty<LyricsPreview>();
        internal string? PartialJournalPath { get; init; }
        internal string? ReferenceEpoch { get; init; }
        internal string? TargetEpoch { get; init; }
    }
    private static bool CurrentEpochs(Result r,AcousticEditorStage.Request req)=>
        r.ReferenceEpoch is {} re&&r.TargetEpoch is {} te&&
        RecordingLyricsHoldStore.Shared.ReviewEpoch(req.Binding.ReferenceId)==re&&
        RecordingLyricsHoldStore.Shared.ReviewEpoch(req.Binding.TargetId)==te;
    // Shared prefetch policy: a cue count is not proof of identity or completeness.
    // An exact complete approved timeline bypasses expensive cooperative work.
    internal static bool NeedsCooperative(string id,LyricsPreview preview,LibraryVideo? snapshot,int size)
    {
        if(!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id))return false;
        if(snapshot is not null){
            if(snapshot.VideoId!=id||snapshot.IsOffline||RecordingLyricsHoldStore.Shared.IsRecordBlocked(snapshot))return false;
            int canonical=AcousticEditorStage.Canonical(snapshot,size).Count;
            if(canonical>0){
                if(snapshot.Cues.Count==canonical&&snapshot.Cues.All(c=>c.IsManual||!c.NeedsReview))return false;
                return true;
            }
        }
        // Metadata confidence alone cannot supply missing words.
        if(string.IsNullOrWhiteSpace(preview.PlainText) && preview.CueCount==0)return true;
        return !LyricsPreviewService.IsExactSavedTimelineForVideo(preview,id)&&
               !LyricsPreviewService.IsSafeAutomaticMatch(preview,id);
    }
    // Resume only a successfully persisted, current, structured revision.
    // Existing complete approved timings, rejected associations and holds never
    // enter this route. This is preparation, not approval or projection.
    internal static bool CanResumeSaved(string id,LibraryVideo? snapshot,int size,string revision)
    {
        if(snapshot is null||snapshot.VideoId!=id||snapshot.IsOffline||
           !GospelDiscoveryProcess.ValidId(id)||string.IsNullOrWhiteSpace(snapshot.FullLyrics)||
           string.IsNullOrWhiteSpace(snapshot.LyricsRevision)||
           RecordingLyricsHoldStore.Shared.IsHeld(id)||
           RecordingLyricsHoldStore.Shared.IsRecordBlocked(snapshot)||
           AcousticEditorStage.Revision(snapshot)!=revision)return false;
        int canonical=AcousticEditorStage.Canonical(snapshot,size).Count;
        return canonical>0&&(snapshot.Cues.Count!=canonical||snapshot.Cues.Any(c=>!c.IsManual&&c.NeedsReview));
    }
    internal static bool CanOpen(Result? result,LibraryVideo? video,int size,double duration)
    {
        return result is not null&&video is not null&&!video.IsOffline&&result.Recording==video.VideoId&&
            !RecordingLyricsHoldStore.Shared.IsHeld(video.VideoId)&&result.State=="timing_review_ready"&&
            result.Request is {} req&&CurrentEpochs(result,req)&&req.LinesPerSlide==size&&req.Binding.TargetId==video.VideoId&&
            result.Revision==req.Revision&&AcousticEditorStage.Revision(video)==req.Revision&&
            double.IsFinite(duration)&&duration>0&&Math.Abs(duration-req.Binding.Duration)<=.5&&
            result.JournalPath is {} path&&Path.IsPathFullyQualified(path)&&File.Exists(path);
    }
    // A partial receipt is never accepted by CanOpen or exposed as a full draft.
    internal static bool CanInspectPartial(Result? result,LibraryVideo? video,int size,double duration)
    {
        return result is not null&&video is not null&&!video.IsOffline&&result.Recording==video.VideoId&&
            !RecordingLyricsHoldStore.Shared.IsHeld(video.VideoId)&&result.State=="timing_partial_review_available"&&
            result.JournalPath is null&&result.Request is {} req&&CurrentEpochs(result,req)&&req.LinesPerSlide==size&&req.Binding.TargetId==video.VideoId&&
            result.Revision==req.Revision&&AcousticEditorStage.Revision(video)==req.Revision&&
            double.IsFinite(duration)&&duration>0&&Math.Abs(duration-req.Binding.Duration)<=.5&&
            result.PartialJournalPath is {} path&&Path.IsPathFullyQualified(path)&&File.Exists(path);
    }
    internal static BlindPhraseReviewBridge.Result? InspectPartial(Result? result,LibraryVideo? video,int size,double duration)
    {
        if(!CanInspectPartial(result,video,size,duration))return null;
        var evidence=AcousticReviewJournal.OpenPartial(result!.PartialJournalPath!,video!,result.Request!);
        return evidence.Accepted&&CurrentEpochs(result,result.Request!)?evidence:null;
    }
    internal static string ManifestPath(string root,string id)=>Path.Combine(root,"AcousticInputs",
        Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(id))).ToLowerInvariant(),"manifest.json");
    internal static IReadOnlyList<GospelDiscoveryProcess.Candidate> TextCandidates(GospelDiscoveryProcess.Result r)
    {
        var c=r.Candidates.Where(x=>x.Kind=="lyrics_candidates"&&x.CatalogueId>0&&x.HasPlain&&!x.Instrumental)
            .GroupBy(x=>x.CatalogueId).Select(x=>x.First()).ToArray();
        // Never discard an entire catalogue simply because it has duplicates.
        // Still refuse an unbounded inventory; never truncate away conflicts.
        return c.Length<=12?c:Array.Empty<GospelDiscoveryProcess.Candidate>();
    }
    internal static IReadOnlyList<LyricsPreview> TextVariants(IReadOnlyList<LyricsPreview> texts)
    {
        if(texts.Count is <1 or >12||texts.Any(x=>x.Availability!=LyricsAvailability.PlainOnly||x.CueCount!=0||x.Cues.Count!=0||
            x.ArtistMatches||!string.IsNullOrEmpty(x.SourceVideoId)||string.IsNullOrWhiteSpace(x.PlainText)))return Array.Empty<LyricsPreview>();
        string Key(LyricsPreview x)=>string.Join("\n",x.PlainText.Replace("\r\n","\n").Trim().Normalize(System.Text.NormalizationForm.FormC).Split('\n')
            .Select(line=>System.Text.RegularExpressions.Regex.Replace(line.Trim(),@"[\t ]+"," ").ToUpperInvariant()));
        var groups=new List<LyricsPreview>();
        foreach(var x in texts){
            if(!groups.Any(y=>LyricsPreviewService.NameMatch(x.FoundTrack,y.FoundTrack)==4&&
                              LyricsPreviewService.NameMatch(x.FoundArtist,y.FoundArtist)==4&&Key(x)==Key(y)))groups.Add(x);
        }
        return groups.AsReadOnly();
    }
    // OCR may rank conflicting texts for the operator. It supplies no vocal time.
    internal static LyricsPreview? DistinctVisualText425(IReadOnlyList<LyricsPreview> choices,string[] cards){
        if(choices.Count is <2 or >12 || cards.Length is <3 or >300)return null;
        string Norm(string line)=>System.Text.RegularExpressions.Regex.Replace(
            line.Normalize(System.Text.NormalizationForm.FormC).ToUpperInvariant(),@"[^\p{L}\p{N}]+"," ").Trim();
        var seen=cards.SelectMany(c=>c.Split('\n')).Select(Norm).Where(x=>x.Length>=14).Distinct().ToArray();
        if(seen.Length<3 || seen.Length>600)return null;
        var lines=choices.Select(x=>x.PlainText.Split('\n').Select(Norm).Where(t=>t.Length>=14).ToArray()).ToArray();
        var indexes=lines.Select(x=>x.ToHashSet(StringComparer.Ordinal)).ToArray();
        var specific=seen.Where(t=>indexes.Count(x=>x.Contains(t))==1).ToArray();
        if(specific.Length<2)return null;
        for(int i=0;i<lines.Length;i++){
            if(!specific.All(indexes[i].Contains))continue;
            var matched=seen.Where(indexes[i].Contains).ToArray();
            if(matched.Length<3 || matched.Length*4<seen.Length*3)continue;
            int j=0;
            foreach(var line in lines[i])if(line==matched[j] && ++j==matched.Length)return choices[i];
        }
        return null;
    }
    internal static LyricsPreview? Consensus(IReadOnlyList<LyricsPreview> texts)
    {
        var groups=TextVariants(texts);
        return groups.Count==1?groups[0]:null;
    }
    internal static async Task<IReadOnlyList<LyricsPreview>> FetchTextSetAsync(IReadOnlyList<GospelDiscoveryProcess.Candidate> candidates,CancellationToken ct)
    {
        if(candidates.Count is <1 or >12)return Array.Empty<LyricsPreview>();
        var texts=new List<LyricsPreview>();
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(35));
        for(int i=0;i<candidates.Count;i+=3){
            deadline.Token.ThrowIfCancellationRequested();
            var batch=await Task.WhenAll(candidates.Skip(i).Take(3).Select(c=>DiscoveredTextReview.FetchAsync(c,deadline.Token)));
            // A provider miss cannot invalidate independently verified records.
            // A partial set must never be interpreted as unanimous below.
            texts.AddRange(batch.OfType<LyricsPreview>());
        }
        return texts.AsReadOnly();
    }
    // Reuse a text already located by the primary preparation path. It is
    // deliberately downgraded to review-only, without recording or clock trust.
    internal static LyricsPreview? ReviewTextFromPreview(string id,LyricsPreview preview)
    {
        if(!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id)||
           RecordingLyricsHoldStore.Shared.IsHeld(preview.SourceVideoId)||
           preview.Availability is not (LyricsAvailability.Library or LyricsAvailability.PlainOnly or LyricsAvailability.Synced)||
           string.IsNullOrWhiteSpace(preview.FoundTrack)||string.IsNullOrWhiteSpace(preview.FoundArtist)||
           preview.PlainText.Length>100000||!LyricsTextCleaner.LooksLikeLyrics(preview.PlainText))return null;
        if(System.Text.RegularExpressions.Regex.IsMatch(preview.VideoTitle+" "+preview.GuessTrack+" "+preview.FoundTrack,
           @"\b(medley|pot[ -]?pourri|mash[ -]?up)\b|\s/\s",System.Text.RegularExpressions.RegexOptions.IgnoreCase))return null;
        bool exactLocal=preview.Availability==LyricsAvailability.Library&&LyricsPreviewService.HasExactSourceIdentityForVideo(preview,id);
        bool metadataMatch=preview.ArtistMatches&&!string.IsNullOrWhiteSpace(preview.GuessTrack)&&!string.IsNullOrWhiteSpace(preview.GuessArtist)&&
            LyricsPreviewService.NameMatch(preview.GuessTrack,preview.FoundTrack)==4&&
            LyricsPreviewService.NameMatch(preview.GuessArtist,preview.FoundArtist)==4;
        if(!exactLocal&&!metadataMatch)return null;
        return new LyricsPreview{Availability=LyricsAvailability.PlainOnly,FoundTrack=preview.FoundTrack,FoundArtist=preview.FoundArtist,
            PlainText=preview.PlainText.Trim(),Preview=LyricsPreviewService.FirstLines(preview.PlainText.Split('\n')),
            ArtistMatches=false,SourceVideoId="",CueCount=0,MatchScore=0,MatchMargin=0};
    }
    // Case 3: run discovery and text comparison while the old association
    // stays rejected. This route can never create a timing journal or save.
    internal static IReadOnlyList<LyricsPreview> ReplacementCandidates(string id,string rejected,IReadOnlyList<LyricsPreview> texts)
    {
        if(!GospelDiscoveryProcess.ValidId(id)||texts.Count is <1 or >12)return Array.Empty<LyricsPreview>();
        string Key(string s)=>System.Text.RegularExpressions.Regex.Replace(
            s.Normalize(System.Text.NormalizationForm.FormKC).ToUpperInvariant(),@"\s+"," ").Trim();
        var hint=KnownReferenceRecovery.For(id);
        var filtered=texts.Where(t=>!string.IsNullOrWhiteSpace(t.PlainText)&&
            (string.IsNullOrWhiteSpace(rejected)||Key(t.PlainText)!=Key(rejected))&&
            (hint is null||KnownReferenceRecovery.Matches(hint,t.FoundTrack,t.FoundArtist))).ToArray();
        return TextVariants(filtered);
    }
    internal static async Task<Result> RunReplacementAsync(string app,string root,string id,LibraryVideo? original,CancellationToken ct)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var store=RecordingLyricsHoldStore.Shared;
        var key=store.ReplacementSearchKey(id,original);
        Result Done(string state,IReadOnlyList<LyricsPreview>? choices=null)=>
            new(id,state,null,null,null,null,watch.Elapsed.TotalSeconds){TextAlternatives=choices??Array.Empty<LyricsPreview>()};
        if(key is null||ct.IsCancellationRequested)return Done("replacement_unavailable");
        string rejected=store.ReplacementRejectedText(id,original);
        try{
            var discovery=await GospelDiscoveryProcess.RunAsync(app,root,id,ct);
            if(ct.IsCancellationRequested||store.ReplacementSearchKey(id,original)!=key)return Done("replacement_stale");
            if(!discovery.Ready||discovery.VideoId!=id)return Done("replacement_discovery_unavailable");
            var candidates=TextCandidates(discovery);
            var hint=KnownReferenceRecovery.For(id);
            if(hint is not null)candidates=candidates.Where(c=>KnownReferenceRecovery.Matches(hint,c.Title,c.Artist)).ToArray();
            var texts=await FetchTextSetAsync(candidates,ct);
            if(ct.IsCancellationRequested||store.ReplacementSearchKey(id,original)!=key)return Done("replacement_stale");
            var choices=ReplacementCandidates(id,rejected,texts);
            if(texts.Count<candidates.Count)return Done("replacement_incomplete_review",choices);
            return Done(choices.Count==0?"replacement_not_found":choices.Count==1?"replacement_candidate_ready":"replacement_candidates_conflict",choices);
        }catch(OperationCanceledException){return Done("replacement_cancelled");}
        catch(Exception ex) when(ex is IOException or InvalidDataException or InvalidOperationException or ArgumentException or UnauthorizedAccessException){return Done("replacement_unavailable");}
    }
    internal static async Task<Result> RunWithPreviewAsync(string app,string root,string id,GospelDiscoveryProcess.Result discovered,
        LibraryVideo? snapshot,int size,bool needText,LyricsPreview? candidate,CancellationToken ct)
    {
        if(ct.IsCancellationRequested||RecordingLyricsHoldStore.Shared.IsHeld(id))return new(id,"cancelled",null,null,null,null,0);
        if(discovered.Ready&&discovered.VideoId==id&&candidate is not null&&Consensus(new[]{candidate}) is not null&&
           (snapshot is null||AcousticEditorStage.Canonical(snapshot,size).Count==0)){
            if(snapshot is not null&&(snapshot.VideoId!=id||snapshot.IsOffline||RecordingLyricsHoldStore.Shared.IsRecordBlocked(snapshot)))
                return new(id,"unavailable",null,null,null,null,0);
            return new(id,"text_review_ready",candidate,null,null,null,0);
        }
        return await RunAsync(app,root,id,discovered,snapshot,size,needText,ct);
    }
    internal static Task<Result> RunAsync(string app,string root,string id,GospelDiscoveryProcess.Result discovered,
        LibraryVideo? snapshot,int size,bool needText,CancellationToken ct)=>
        RunCoreAsync(app,root,id,discovered,snapshot,size,needText,false,ct);
    // A previously authorized, hash-bound local association can prepare a review
    // before the player or network is available. Actual player duration remains
    // mandatory in CanOpen/CanInspectPartial; no projection authority is added.
    internal static Task<Result> RunLocalAsync(string app,string root,string id,LibraryVideo snapshot,int size,CancellationToken ct)=>
        RunCoreAsync(app,root,id,null,snapshot,size,false,true,ct);
    private static async Task<Result> RunCoreAsync(string app,string root,string id,GospelDiscoveryProcess.Result? discovered,
        LibraryVideo? snapshot,int size,bool needText,bool localOnly,CancellationToken ct)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();
        LyricsPreview? text=null;IReadOnlyList<LyricsPreview> variants=Array.Empty<LyricsPreview>();string? revision=null;string? referenceEpoch=null;string? targetEpoch=null;
        Result Done(string state,AcousticEditorStage.Request? request=null,string? journal=null)=>
            new(id,state,text,revision,request,journal,watch.Elapsed.TotalSeconds) {ReferenceEpoch=referenceEpoch,TargetEpoch=targetEpoch,TextAlternatives=variants};
        if(!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id)||(!localOnly&&(discovered is null||!discovered.Ready||discovered.VideoId!=id)))return Done("unavailable");
        try{
            if(needText){
                var candidates=TextCandidates(discovered!);
                var texts=await FetchTextSetAsync(candidates,ct);
                variants=TextVariants(texts);
                if(texts.Count<candidates.Count)return Done("text_fetch_incomplete");
                text=variants.Count==1?variants[0]:null;
                AppLog.Info("V346 comparação textual "+id+": candidatos="+candidates.Count+"; obtidos="+texts.Count+"; variantes="+variants.Count+"; consenso="+(text is not null?"sim":"nao"));
            }
            ct.ThrowIfCancellationRequested();
            if(snapshot is null||snapshot.VideoId!=id||snapshot.IsOffline||RecordingLyricsHoldStore.Shared.IsHeld(id)||
                AcousticEditorStage.Canonical(snapshot,size).Count==0)return Done(text is not null?"text_review_ready":variants.Count>1?"text_review_conflict":
                    !needText?"structure_missing":discovered!.Issues.Contains("local_daily_budget")?"text_budget_exhausted":
                    TextCandidates(discovered).Count>0?"text_fetch_incomplete":"text_missing");
            revision=AcousticEditorStage.Revision(snapshot);
            if(snapshot.Cues.Count>0&&snapshot.Cues.All(c=>c.IsManual||!c.NeedsReview)&&snapshot.Cues.Count==AcousticEditorStage.Canonical(snapshot,size).Count)
                return Done("existing_timeline_preserved");
            string manifest=ManifestPath(root,id);
            if(!File.Exists(manifest))return Done("awaiting_associated_audio");
            if(new FileInfo(manifest).Length>2_000_000)return Done("manifest_limit");
            using var doc=JsonDocument.Parse(await File.ReadAllTextAsync(manifest,ct));var m=doc.RootElement;
            if(!m.GetProperty("authorized_local_inputs").GetBoolean()||m.GetProperty("target_revision").GetString()!=revision||
                m.GetProperty("lines_per_slide").GetInt32()!=size||m.GetProperty("pairs").GetArrayLength()!=1)return Done("manifest_revision");
            if(localOnly&&!m.TryGetProperty("association_kind",out _))return Done("local_association_unverified");
            if(m.TryGetProperty("association_kind",out var kind)){
                if(kind.GetString()!="explicit-local-pair-v306")return Done("unknown_association_kind");
                AuthorizedPairCache.ValidatePublished(manifest,id,revision,size);
            }
            var p=m.GetProperty("pairs")[0];var a=p.GetProperty("reference");var b=p.GetProperty("target");
            string S(JsonElement e,string k)=>e.GetProperty(k).GetString()??"";
            double duration=b.GetProperty("duration_seconds").GetDouble();
            if(S(b,"video_id")!=id||!GospelDiscoveryProcess.ValidId(S(a,"video_id"))||S(a,"video_id")==id||
                !double.IsFinite(duration)||duration<8||duration>330||(!localOnly&&(discovered?.TargetDuration is not int observedDuration||Math.Abs(duration-observedDuration)>1)))
                return Done("recording_or_duration_mismatch");
            if(RecordingLyricsHoldStore.Shared.IsHeld(S(a,"video_id")))return Done("reference_held");
            referenceEpoch=RecordingLyricsHoldStore.Shared.ReviewEpoch(S(a,"video_id"));
            targetEpoch=RecordingLyricsHoldStore.Shared.ReviewEpoch(id);
            string? Epoch(string key)=>m.TryGetProperty(key,out var e)?e.GetString():"never-held";
            if(referenceEpoch is null||targetEpoch is null||
                Epoch("reference_review_epoch")!=referenceEpoch||Epoch("target_review_epoch")!=targetEpoch)
                return Done("association_reauthorization_required");
            var request=new AcousticEditorStage.Request(revision,size,new(S(p,"pair_id"),S(a,"video_id"),id,S(b,"sha256"),S(a,"annotations_sha256"),duration));
            var worker=Path.Combine(app,"ai","acoustic-shadow");
            var result=await AcousticPreparationWorker.RunAsync(Path.Combine(worker,"runtime","python.exe"),
                Path.Combine(worker,"v264_cooperative_review.py"),manifest,Path.Combine(root,"AcousticReview"),snapshot,request,ct);
            if(RecordingLyricsHoldStore.Shared.IsHeld(id)||ct.IsCancellationRequested)return Done("cancelled");
            if(RecordingLyricsHoldStore.Shared.IsHeld(request.Binding.ReferenceId))return Done("reference_held");
            if(RecordingLyricsHoldStore.Shared.ReviewEpoch(request.Binding.ReferenceId)!=referenceEpoch||
                RecordingLyricsHoldStore.Shared.ReviewEpoch(id)!=targetEpoch)return Done("association_reauthorization_required");
            if(result.Ready&&result.JournalPath is not null)return Done("timing_review_ready",request,result.JournalPath);
            if(!result.Ready&&result.Reason=="partial_review_preserved"&&result.JournalPath is null&&result.PartialJournalPath is {} partial){
                var evidence=AcousticReviewJournal.OpenPartial(partial,snapshot,request);
                if(RecordingLyricsHoldStore.Shared.IsHeld(id)||ct.IsCancellationRequested)return Done("cancelled");
            if(RecordingLyricsHoldStore.Shared.IsHeld(request.Binding.ReferenceId))return Done("reference_held");
            if(RecordingLyricsHoldStore.Shared.ReviewEpoch(request.Binding.ReferenceId)!=referenceEpoch||
                RecordingLyricsHoldStore.Shared.ReviewEpoch(id)!=targetEpoch)return Done("association_reauthorization_required");
                if(evidence.Accepted)return Done("timing_partial_review_available",request) with {PartialJournalPath=partial};
                return Done("timing_unresolved:partial_evidence_invalid");
            }
            return Done("timing_unresolved:"+result.Reason);
        }catch(OperationCanceledException){return Done("cancelled");}
        catch(Exception ex) when(ex is IOException or InvalidDataException or JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException or UnauthorizedAccessException or FormatException){return Done("invalid_local_evidence");}
    }
}
