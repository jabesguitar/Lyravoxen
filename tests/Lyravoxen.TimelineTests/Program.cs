using Lyravoxen.Models;
using Lyravoxen.Services;

if (args.Length == 1 && args[0] == "--v159-concurrent")
{
    string root=Path.Combine(Path.GetTempPath(),"v159-"+Guid.NewGuid().ToString("N"));
    int passed=0, total=0, errors=0;
    var failures=new List<string>();
    try
    {
        for(int round=0;round<12;round++)
        {
            string dir=Path.Combine(root,round.ToString()),pid=Guid.NewGuid().ToString("N");
            SyncProfile Make(int index)=>new(){ProfileId=pid,SourceVideoId="race"+index.ToString("D7"),SourceDurationSeconds=16d,
                CompositionKey=SyncProfileStore.BuildCompositionKey("Controle "+index,"Intérprete controle"),
                LyricsRevision=SyncProfileStore.ComputeLyricsRevision("marca alfa ponto beta"),ExpectedWordCount=4,Confidence=.99d,Status=SyncProfileStatus.Validated,
                Words=new[]{"marca","alfa","ponto","beta"}.Select((t,j)=>new WordCue{Text=t,StartSeconds=2+j,EndSeconds=2.4+j,Confidence=.99}).ToList()};
            var gate=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var writers=Enumerable.Range(0,8).Select(async i=>{
                await gate.Task;
                try { await SyncProfileStore.SaveAsync(dir,Make(i));return (index:i,status:"accepted"); }
                catch(InvalidOperationException){return (index:i,status:"rejected");}
                catch(Exception ex){return (index:i,status:ex.GetType().Name);}
            }).ToArray();
            gate.SetResult(true);
            var outcomes=await Task.WhenAll(writers);
            var accepted=outcomes.Where(x=>x.status=="accepted").ToArray();
            var final=await SyncProfileStore.LoadAsync(dir,pid);
            var path=Path.Combine(dir,pid+".sync.json");
            var before=File.ReadAllBytes(path);
            bool one=accepted.Length==1&&outcomes.Count(x=>x.status=="rejected")==7;
            bool bound=one&&final?.SourceVideoId==Make(accepted[0].index).SourceVideoId;
            bool noTemp=!Directory.EnumerateFiles(dir,"*.tmp").Any();
            total+=3;passed+=(one?1:0)+(bound?1:0)+(noTemp?1:0);
            if(!one||!bound||!noTemp)failures.Add("round="+round+" accepted="+accepted.Length+" rejected="+outcomes.Count(x=>x.status=="rejected")+" bound="+bound+" noTemp="+noTemp);
            errors+=outcomes.Count(x=>x.status!="accepted"&&x.status!="rejected");
            if(bound)
            {
                bool refused=false;
                try{await SyncProfileStore.SaveAsync(dir,Make((accepted[0].index+1)%8));}catch(InvalidOperationException){refused=true;}
                total++;if(refused&&File.ReadAllBytes(path).SequenceEqual(before))passed++;else failures.Add("post-race identity");
            }
        }
        Console.WriteLine("V159_CONCURRENCY "+System.Text.Json.JsonSerializer.Serialize(new{passed,total,errors,failures,writerAttempts=96,processScopeOnly=true}));
        Check(passed==48&&total==48&&errors==0,"concurrent profile identity");
    }
    finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    return;
}

if (args.Length == 1 && args[0] == "--v152-profile-identity")
{
    var root = Path.Combine(Path.GetTempPath(), "v152-" + Guid.NewGuid().ToString("N"));
    int passed=0;
    void Verify(bool ok,string name){Check(ok,name);passed++;}
    try
    {
        for(int i=0;i<3;i++)
        {
            string directory=Path.Combine(root,i.ToString()), pid=Guid.NewGuid().ToString("N"), video="test000000"+i,
                key=SyncProfileStore.BuildCompositionKey("Controle "+i,"Intérprete controle"),
                revision=SyncProfileStore.ComputeLyricsRevision("marca alfa ponto beta sinal gama");
            SyncProfile Make()=>new(){ProfileId=pid,SourceVideoId=video,SourceDurationSeconds=16d,
                CompositionKey=key,LyricsRevision=revision,ExpectedWordCount=6,Confidence=.99d,Status=SyncProfileStatus.Validated,
                Words=new[]{"marca","alfa","ponto","beta","sinal","gama"}.Select((t,j)=>new WordCue{Text=t,StartSeconds=2+j*1.5,EndSeconds=2.4+j*1.5,Confidence=.99}).ToList()};
            await SyncProfileStore.SaveAsync(directory,Make());
            var path=Path.Combine(directory,pid+".sync.json");var before=File.ReadAllBytes(path);
            var reopened=await SyncProfileStore.LoadAsync(directory,pid);
            Verify(reopened!=null&&SyncProfileStore.IsExactValidatedSourceVideoProfile(reopened,key,video,16,revision),"roundtrip "+i);
            async Task Reject(Action<SyncProfile> mutate,string name)
            {
                var candidate=Make();mutate(candidate);bool refused=false;
                try{await SyncProfileStore.SaveAsync(directory,candidate);}catch(InvalidOperationException){refused=true;}
                Verify(refused&&File.ReadAllBytes(path).SequenceEqual(before),name+" "+i);
            }
            await Reject(x=>x.SourceVideoId="other000000","different recording");
            await Reject(x=>x.LyricsRevision="other-revision","different lyrics revision");
            await Reject(x=>x.ArrangementFingerprint="other-arrangement","different arrangement");
            await Reject(x=>x.CompositionKey="different composition","different composition");
            await Reject(x=>x.SourceDurationSeconds=17,"different duration");
            await Reject(x=>{x.Confidence=.88;x.Status=SyncProfileStatus.NeedsReview;},"inferior draft");
            reopened=await SyncProfileStore.LoadAsync(directory,pid);
            Verify(reopened!=null&&SyncProfileStore.IsExactValidatedSourceVideoProfile(reopened,key,video,16,revision),"original preserved "+i);
            var equivalent=Make();await SyncProfileStore.SaveAsync(directory,equivalent);
            Verify((await SyncProfileStore.LoadAsync(directory,pid))?.SourceVideoId==video,"same identity save "+i);
            var separate=Make();separate.ProfileId=Guid.NewGuid().ToString("N");separate.SourceVideoId="other000000";
            await SyncProfileStore.SaveAsync(directory,separate);
            Verify((await SyncProfileStore.LoadAsync(directory,pid))?.SourceVideoId==video&&(await SyncProfileStore.LoadAsync(directory,separate.ProfileId))?.SourceVideoId=="other000000","distinct IDs coexist "+i);
        }
        Console.WriteLine($"V152_IDENTITY {passed}/30");
    }
    finally { if(Directory.Exists(root))Directory.Delete(root,true); }
    return;
}

if (args.Length == 1 && args[0] == "--v151-catalogue-year")
{
    const string title = "De Coração Pra Coração";
    const string artist = "Intérprete controle";
    const string pt = "Meu coração tem esperança\nMinha vida tem alegria";
    object Candidate(string track, string performer, string text, bool timed) =>
        new { trackName=track, artistName=performer, plainLyrics=text,
              syncedLyrics=timed ? "[00:02.00] "+text.Replace("\n","\n[00:07.00] ") : "" };
    System.Text.Json.JsonElement[] Rows(params object[] items) =>
        System.Text.Json.JsonSerializer.SerializeToElement(items).EnumerateArray().ToArray();
    int passed=0;
    void Verify(bool ok,string name) { Check(ok,name); passed++; }
    foreach(var mode in new[]{"single_wrong_artist","multi_foreign_same_identity","multi_foreign_wrong_artist"})
    {
        var items=new List<object>{Candidate(title+" (1993)",artist,pt,false)};
        if(mode=="single_wrong_artist")items.Add(Candidate(title+" (1993)","Outro intérprete","Other test words\nOther test line",true));
        else
        {
            for(int k=0;k<7;k++)items.Add(Candidate(title+" (1993)",mode=="multi_foreign_same_identity"?artist:"Outro "+k,(k%2==0?"هذا نص تجريبي\nهذه كلمات أخرى":"The other test words\nYou never know this heart")+" "+k,true));
            items.Add(Candidate("Composição sem relação","Outro intérprete",pt,true));
        }
        var data=Rows(items.ToArray());
        var result=LyricsPreviewService.Pick(data,title+" (1993) - "+artist,artist);
        Verify(result.PlainText==pt && result.FoundTrack==title+" (1993)" && result.Availability==LyricsAvailability.PlainOnly,mode);
    }
    Verify(LyricsPreviewService.Pick(Rows(Candidate(title+" (1993)","Outro intérprete",pt,true)),title+" - "+artist,artist).Availability==LyricsAvailability.NotFound,"wrong artist remains rejected");
    Verify(LyricsPreviewService.Pick(Rows(Candidate("Harpa 305",artist,pt,true)),"Harpa 3 - "+artist,artist).Availability==LyricsAvailability.NotFound,"distinct hymn number retained");
    Verify(LyricsPreviewService.Pick(Rows(Candidate(title+" 1993",artist,pt,true)),title+" - "+artist,artist).Availability==LyricsAvailability.NotFound,"literal unparenthesized number retained");
    Verify(LyricsPreviewService.Pick(Rows(Candidate(title+" (Outra composição)",artist,pt,true)),title+" - "+artist,artist).Availability==LyricsAvailability.NotFound,"non-year qualifier retained");
    Console.WriteLine($"V151_YEAR {passed}/7");
    return;
}

if (args.Length == 4 && args[0] == "--basic-pitch-client-smoke")
{
    await BasicPitchClientProcessSmoke.RunAsync(args[1], args[2], args[3]);
    return;
}

if (args.Length == 2 && args[0] == "--basic-pitch-human-smoke")
{
    BasicPitchHumanSmoke.Run(args[1]);
    return;
}

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Falha: " + name);
    Console.WriteLine("OK: " + name);
}

{
    // Synthetic structure only: this is not a real edition or proof of an editorial license.
    var chapters = BibleReferenceParser.Books.SelectMany(book => Enumerable.Range(1, book.Chapters)
        .Select(chapter => new NativeBibleChapter(book.Number, chapter, new[]
        {
            new NativeBibleVerse(1, "Árvore, ação;  texto!", null),
            new NativeBibleVerse(3, "Outro texto de teste.", null)
        }))).ToArray();
    var payload = new NativeBiblePayload("arc-2009", "fixture", "Synthetic fixture", chapters);
    byte[] Encode(NativeBiblePayload p) => System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(p);
    NativeBibleApproval Approval(byte[] data) => new("arc-2009", "fixture",
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)),
        "https://example.org/fixture", "synthetic-not-a-license", true, false);
    bool Reject(byte[] data, NativeBibleApproval approval)
    {
        try { NativeBibleEditionPackage.Load(data, approval); return false; }
        catch (System.IO.InvalidDataException) { return true; }
    }
    var bytes = Encode(payload);
    var approval = Approval(bytes);
    var index = NativeBibleEditionPackage.Load(bytes, approval);
    Check(index.GetText(1, 1, 1) == "Árvore, ação;  texto!" &&
        index.GetText(1, 1, 2) is null && index.GetText(1, 1, 3) == "Outro texto de teste.",
        "native Bible preserves exact text and explicit gaps without renumbering");
    var chapterIndex = index.GetChapter(1, 1);
    Check(chapterIndex.Count == 2 && chapterIndex[0].Number == 1 && chapterIndex[1].Number == 3 &&
        chapterIndex[0].Text == "Árvore, ação;  texto!" && index.GetChapter(0, 1).Count == 0,
        "native Bible chapter navigation exposes editorial numbers without shifting gaps");
    Check(index.TryGetRange(1, 1, 1, 1, out var one) && one.Count == 1 &&
        one[0].Text == "Árvore, ação;  texto!" &&
        !index.TryGetRange(1, 1, 1, 3, out var missing) && missing.Count == 0 &&
        !index.TryGetRange(1, 1, 3, 1000, out _) &&
        !index.TryGetRange(1, 1, 3, 1, out _),
        "native Bible refuses incomplete or invalid selection instead of silently substituting a verse");
    // A synthetic signing key is generated in the test process only, never trusted in production.
    var bibleRoot = Path.Combine(Path.GetTempPath(), "lyravoxen-bible-" + Guid.NewGuid().ToString("N"));
    try
    {
        using var signer = System.Security.Cryptography.ECDsa.Create(System.Security.Cryptography.ECCurve.NamedCurves.nistP256);
        var now = DateTimeOffset.UtcNow;
        var unsigned = new NativeBibleSignedApproval(1, "fixture-key", "synthetic authority", now.AddMinutes(-1),
            now.AddHours(1), approval, "");
        var envelope = unsigned with { SignatureBase64 = Convert.ToBase64String(signer.SignData(
            NativeBibleEditionTrust.BuildSigningPayload(unsigned), System.Security.Cryptography.HashAlgorithmName.SHA256)) };
        var keys = new Dictionary<string, NativeBibleTrustedKey> {
            ["fixture-key"] = new(Convert.ToBase64String(signer.ExportSubjectPublicKeyInfo()), new[] { "arc-2009" }) };
        var store = new NativeBibleEditionStore(bibleRoot, new NativeBibleEditionTrust(keys));
        var installed = store.Install(bytes, envelope, now);
        Check(installed.EditionId == "arc-2009" &&
            store.Open(installed.InstallationId, now).Package.GetText(1, 1, 1) == "Árvore, ação;  texto!" &&
            store.Install(bytes, envelope, now).InstallationId == installed.InstallationId,
            "native Bible installs signed package atomically, reopens exact text and is idempotent");
        var installedBibleCatalog = store.ListInstalled(now);
        Check(installedBibleCatalog.Editions.Count == 1 && installedBibleCatalog.Editions[0].InstallationId == installed.InstallationId &&
            store.ListInstalled(now.AddHours(2)).Editions.Count == 0,
            "native Bible catalog advertises only currently authorized and intact editions");
        Check(NativeBibleEditionStore.OpenHostProvisioned(bibleRoot, Path.Combine(bibleRoot, "missing-trust.json")) is null,
            "native Bible no host trust means no installed editions exposed");
        bool Denied(Action action)
        {
            try { action(); return false; }
            catch (InvalidDataException) { return true; }
        }
        var badTrustPath = Path.Combine(bibleRoot, "invalid-trust.json");
        foreach (var malformedTrust in new[]
        {
            """{"SchemaVersion":1,"TrustedKeys":{"bad":null},"RevokedKeyIds":[]}""",
            """{"SchemaVersion":1,"TrustedKeys":{"bad":{"PublicKeyBase64":"x","AllowedEditionIds":null}},"RevokedKeyIds":[]}""",
            """{"SchemaVersion":1,"TrustedKeys":{},"RevokedKeyIds":[null]}"""
        })
        {
            File.WriteAllText(badTrustPath, malformedTrust);
            Check(Denied(() => NativeBibleEditionStore.OpenHostProvisioned(bibleRoot, badTrustPath)),
                "native Bible rejects malformed host trust without exposing editions");
        }
        File.Delete(badTrustPath);
        var untrusted = new NativeBibleEditionStore(bibleRoot, new NativeBibleEditionTrust(new Dictionary<string, NativeBibleTrustedKey>()));
        var revoked = new NativeBibleEditionStore(bibleRoot, new NativeBibleEditionTrust(keys, new[] { "fixture-key" }));
        Check(Denied(() => untrusted.Open(installed.InstallationId, now)) &&
            Denied(() => revoked.Open(installed.InstallationId, now)) &&
            Denied(() => store.Open(installed.InstallationId, now.AddHours(2))) &&
            Denied(() => store.Install(bytes, envelope with { Approval = approval with { PermissionReference = "tampered" } }, now)),
            "native Bible rejects missing/revoked/expired trust and altered approval");
        var path = Path.Combine(bibleRoot, installed.InstallationId, "edition.json");
        File.WriteAllText(path, "tampered");
        Check(Denied(() => store.Open(installed.InstallationId, now)) &&
            Denied(() => store.Install(bytes, envelope, now)) && File.ReadAllText(path) == "tampered",
            "native Bible does not overwrite a damaged installed edition");
    }
    finally { if (Directory.Exists(bibleRoot)) Directory.Delete(bibleRoot, true); }




    Check(Reject(bytes, approval with { EditionId = "nvi" }) &&
        Reject(bytes, approval with { Revision = "wrong" }) &&
        Reject(bytes, approval with { OfflineProjectionAllowed = false }) &&
        Reject(bytes, approval with { ExpectedSha256 = new string('0', 64) }),
        "native Bible rejects wrong edition, revision, missing offline authorization and digest mismatch");
    var incomplete = Encode(payload with { Chapters = chapters.Skip(1).ToArray() });
    Check(Reject(incomplete, Approval(incomplete)), "native Bible rejects missing chapter");
    var duplicate = Encode(payload with { Chapters = chapters.Append(chapters[0]).ToArray() });
    Check(Reject(duplicate, Approval(duplicate)), "native Bible rejects duplicate chapter");
    var links = chapters.ToArray();
    links[0] = links[0] with { Verses = new[] { new NativeBibleVerse(1, "Árvore", new[] { new NativeBibleStrongLink(0, 6, "Árvore", "H123") }) } };
    var tagged = Encode(payload with { Chapters = links });
    Check(Reject(tagged, Approval(tagged)) &&
        NativeBibleEditionPackage.Load(tagged, Approval(tagged) with { StrongAlignmentAllowed = true }).GetStrong(1, 1, 1).Count == 1,
        "native Bible Strong links require separate permission and exact token span");
    Check(NativeBibleEditionCatalog.PreferredEdition == "arc-2009" &&
        !NativeBibleEditionCatalog.RequestedIds.Contains("alm1911"), "native catalog prioritizes modern ARC");
}

{
    var saved = new List<LyricCue>
    {
        new() { Seconds = 2.1, Text = "Luz vem", IsManual = true, SectionId = "verse", Confidence = 0.99 },
        new() { Seconds = 4, Text = "Canto aqui", SectionId = "chorus", OccurrenceIndex = 1 },
        new() { Seconds = 8.2, Text = "Luz vem", SectionId = "chorus", OccurrenceIndex = 2, IsManual = true }
    };
    var reference = new List<WordCue>
    {
        new() { Text = "Luz", StartSeconds = 2, EndSeconds = 2.3 },
        new() { Text = "vem", StartSeconds = 2.5, EndSeconds = 2.8 },
        new() { Text = "Canto", StartSeconds = 5.4, EndSeconds = 5.7 },
        new() { Text = "aqui", StartSeconds = 5.8, EndSeconds = 6.2 },
        new() { Text = "Luz", StartSeconds = 8, EndSeconds = 8.3 },
        new() { Text = "vem", StartSeconds = 8.5, EndSeconds = 8.8 }
    };
    var plan = SavedTimelineSelectiveRepair.Plan(saved, reference, 12);
    Check(plan.IsComparable && plan.Changes.Count == 1 && plan.Changes[0].CueIndex == 1 &&
        plan.Candidate[1].Seconds == 5.4 && saved[1].Seconds == 4 &&
        plan.PreservedCount == 2 && !plan.CanApplyAutomatically,
        "selective repair changes only the erroneous phrase in a separate candidate");
    Check(plan.Candidate[0].Seconds == saved[0].Seconds && plan.Candidate[0].IsManual &&
        plan.Candidate[0].Confidence == 0.99 && plan.Candidate[2].OccurrenceIndex == 2 &&
        plan.Candidate[2].Seconds == 8.2 && plan.Candidate[1].NeedsReview,
        "selective repair preserves good timing, manual metadata, and repeated chorus identity");
    var journalRoot = Path.Combine(Path.GetTempPath(), "lyravoxen-repair-" + Guid.NewGuid().ToString("N"));
    try
    {
        var video = new LibraryVideo { VideoId = "A", LyricsRevision = "rev1", FullLyrics = "synthetic", Cues = saved };
        var profile = new SyncProfile { ProfileId = "p1", SourceVideoId = "A", SourceDurationSeconds = 12,
            LyricsRevision = "lyric1", Status = SyncProfileStatus.Validated, Words = reference };
        var path = SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan);
        var evidence = System.Text.Json.JsonSerializer.Deserialize<SavedTimelineRepairJournal.Evidence>(File.ReadAllBytes(path))!;
        Check(evidence.Original.Cues[1].Seconds == 4 && evidence.Candidate[1].Seconds == 5.4 &&
            evidence.OriginalRevision == "rev1" && !evidence.CanApplyAutomatically && saved[1].Seconds == 4,
            "selective journal preserves original rollback snapshot and separate diagnostic");
        Check(SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan) == path,
            "selective journal identical evidence is idempotent");
        var reviewedDraft = SavedTimelineRepairJournal.BuildReviewDraft(path, video, profile, 12, new[] { 1 });
        Check(reviewedDraft[1].Seconds == 5.4 && reviewedDraft[1].NeedsReview &&
            reviewedDraft[0].IsManual && reviewedDraft[2].Seconds == 8.2 && video.Cues[1].Seconds == 4,
            "selective review draft preserves originals and does not claim validation");
        bool ReviewRejected(int[] indices)
        {
            try { SavedTimelineRepairJournal.BuildReviewDraft(path, video, profile, 12, indices); return false; }
            catch (InvalidDataException) { return true; }
        }
        Check(ReviewRejected(new[] { 0 }) && ReviewRejected(new[] { 1, 1 }), "selective review rejects unproposed or duplicate changes");
        video.LyricsRevision = "rev-new";
        Check(ReviewRejected(new[] { 1 }), "selective review rejects a stale revision");
        video.LyricsRevision = "rev1";
        video.VideoId = "B"; profile.SourceVideoId = "B";
        var other = SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan);
        Check(path != other && File.Exists(path) && File.Exists(other),
            "selective journal isolates identical lyrics in different recordings");
        video.VideoId = "A"; profile.SourceVideoId = "A";
        video.IsOffline = true; video.AudioContentHash = "exact-audio";
        profile.ArrangementFingerprint = "exact-audio"; profile.SourceDurationSeconds = 0;
        var localPath = SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan);
        Check(localPath != path && File.Exists(localPath),
            "selective journal supports exact local audio and measured duration even without legacy profile duration");
        video.AudioContentHash = "different-audio";
        var wrongLocalRejected = false;
        try { SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan); }
        catch (InvalidDataException) { wrongLocalRejected = true; }
        Check(wrongLocalRejected, "selective journal rejects a different local recording");
        video.IsOffline = false; video.AudioContentHash = "";
        profile.ArrangementFingerprint = ""; profile.SourceDurationSeconds = 12;
        File.WriteAllText(path, "damaged journal");
        var rejected = false;
        try { SavedTimelineRepairJournal.Preserve(journalRoot, video, profile, 12, plan); }
        catch (InvalidDataException) { rejected = true; }
        Check(rejected && File.ReadAllText(path) == "damaged journal",
            "selective journal never overwrites damaged evidence");
    }
    finally { if (Directory.Exists(journalRoot)) Directory.Delete(journalRoot, true); }
    Check(plan.Disposition == SavedTimelineAuditDisposition.RepairSelective,
        "audit routes partially wrong timing to selective repair");
    var allWrong = saved.Select(LyricsPreviewService.CopyCue).ToArray();
    allWrong[0].Seconds = .5; allWrong[1].Seconds = 3; allWrong[2].Seconds = 6;
    var rebuild = SavedTimelineSelectiveRepair.Plan(allWrong, reference, 12);
    Check(rebuild.IsComparable && rebuild.Changes.Count == 3 &&
        rebuild.Disposition == SavedTimelineAuditDisposition.RebuildTiming &&
        allWrong[1].Seconds == 3 && !rebuild.CanApplyAutomatically,
        "audit routes all wrong times to complete reconstruction candidate without mutation");
    // Existing approved exact profile may repair only nonmanual divergent cues.
    var verifiedVideo = new LibraryVideo { VideoId = "M0phH2a8iFw", TrackName = "Faixa de teste",
        Artist = "Intérprete de teste", FullLyrics = "Luz vem\nCanto aqui\nLuz vem",
        Cues = saved.Select(LyricsPreviewService.CopyCue).ToList() };
    var verifiedProfile = new SyncProfile { SourceVideoId = verifiedVideo.VideoId, SourceDurationSeconds = 12,
        CompositionKey = SyncProfileStore.BuildCompositionKey(verifiedVideo.TrackName, verifiedVideo.Artist),
        LyricsRevision = SyncProfileStore.ComputeLyricsRevision(verifiedVideo.FullLyrics),
        ExpectedWordCount = reference.Count, Words = reference, Confidence = .99, Status = SyncProfileStatus.Validated };
    Check(SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 12, out var repaired) &&
        repaired[1].Seconds == 5.4 && !repaired[1].NeedsReview && repaired[0].Seconds == 2.1 &&
        repaired[0].IsManual && repaired[2].OccurrenceIndex == 2 && verifiedVideo.Cues[1].Seconds == 4,
        "validated profile repair changes only divergent nonmanual cue");
    // Explicit null is possible in an imported JSON record despite default
    // non-null collection initializers. Fail closed without altering the record.
    var validWords = verifiedProfile.Words;
    verifiedProfile.Words = null!;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(
        verifiedVideo, verifiedProfile, 12, out var malformedRepair) &&
        malformedRepair.Count == 0 && verifiedVideo.Cues[1].Seconds == 4,
        "exact repair rejects null reference words and preserves saved timing");
    verifiedProfile.Words = validWords;
    var malformedVideo = LyricsEditorDraft.CreatePreparationSnapshot(verifiedVideo);
    malformedVideo.TimelineAdjustments = null!;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(
        malformedVideo, verifiedProfile, 12, out malformedRepair) &&
        malformedRepair.Count == 0 && malformedVideo.Cues[1].Seconds == 4,
        "exact repair rejects null adjustment collection without rewriting");
    malformedVideo.TimelineAdjustments = new();
    malformedVideo.Cues = null!;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(
        malformedVideo, verifiedProfile, 12, out var malformedInitial) &&
        malformedInitial.Count == 0,
        "exact initialization rejects a null cue collection");
    malformedVideo.Cues = new();
    malformedVideo.Sections = null!;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(
        malformedVideo, verifiedProfile, 12, out malformedInitial) &&
        malformedInitial.Count == 0,
        "exact initialization rejects null sections");
    malformedVideo.Sections = new();
    malformedVideo.ExecutionOrder = null!;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        malformedVideo, verifiedProfile, 12, out malformedInitial) &&
        malformedInitial.Count == 0,
        "exact coverage rejects null execution order");
    verifiedVideo.Cues[1].IsManual = true;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 12, out _),
        "validated repair refuses conflicting manual timing");
    verifiedVideo.Cues[1].IsManual = false;
    verifiedProfile.Status = SyncProfileStatus.NeedsReview;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 12, out _),
        "validated repair refuses unapproved model output");
    verifiedProfile.Status = SyncProfileStatus.Validated;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 13, out _),
        "validated repair refuses mismatched duration");
    verifiedProfile.SourceVideoId = "FQMVePi6vjw";
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 12, out _),
        "validated repair refuses other recording");
    verifiedProfile.SourceVideoId = verifiedVideo.VideoId;
    verifiedVideo.Cues[1].Seconds = 5.4;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedYouTubeRepair(verifiedVideo, verifiedProfile, 12, out _),
        "validated repair is idempotent and never rewrites correct times");
    // Missing coverage can now produce a bounded candidate from exact validated
    // words and canonical line boundaries without touching the saved record.
    verifiedVideo.Cues.RemoveAt(1);
    Check(SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 12, out var completed) &&
        completed.Count == 3 && completed[1].Text == "Canto aqui" &&
        completed[1].Seconds == 5.4 && completed[1].NeedsReview &&
        completed[0].Seconds == 2.1 && completed[0].IsManual &&
        completed[2].OccurrenceIndex == 2 && verifiedVideo.Cues.Count == 2,
        "missing coverage builds exact review candidate without mutating or reassigning saved cues");
    var coverageDirectory = Path.Combine(Path.GetTempPath(), "lyravoxen-coverage-" + Guid.NewGuid().ToString("N"));
    try
    {
        var journal = SavedTimelineRepairJournal.PreserveCompletion(coverageDirectory, verifiedVideo, verifiedProfile, 12);
        var sameJournal = SavedTimelineRepairJournal.PreserveCompletion(coverageDirectory, verifiedVideo, verifiedProfile, 12);
        var draft = SavedTimelineRepairJournal.BuildCompletionDraft(journal, verifiedVideo, verifiedProfile, 12);
        Check(journal == sameJournal && Directory.GetFiles(coverageDirectory).Length == 1 &&
            draft.Count == 3 && draft[1].Seconds == 5.4 && draft[1].NeedsReview &&
            draft[0].IsManual && verifiedVideo.Cues.Count == 2,
            "coverage journal is immutable and idempotent; draft never saves original");
        draft[0].Seconds = 1;
        Check(verifiedVideo.Cues[0].Seconds == 2.1 &&
            SavedTimelineRepairJournal.BuildCompletionDraft(journal, verifiedVideo, verifiedProfile, 12)[0].Seconds == 2.1,
            "coverage draft edits do not mutate original or immutable evidence");
        var playbackBefore = verifiedVideo.LastPlaybackPositionSeconds;
        verifiedVideo.LastPlaybackPositionSeconds = 9.25;
        Check(SavedTimelineRepairJournal.PreserveCompletion(coverageDirectory, verifiedVideo, verifiedProfile, 12) == journal &&
            SavedTimelineRepairJournal.BuildCompletionDraft(journal, verifiedVideo, verifiedProfile, 12).Count == 3 &&
            Directory.GetFiles(coverageDirectory).Length == 1 && verifiedVideo.LastPlaybackPositionSeconds == 9.25,
            "coverage journal remains usable and idempotent after playback position changes");
        // A previous v1 file can legitimately contain a nonzero playback position.
        var oldCoverageEvidence = System.Text.Json.JsonSerializer.Deserialize<SavedTimelineRepairJournal.CoverageEvidence>(
            File.ReadAllBytes(journal))!;
        oldCoverageEvidence.Original.LastPlaybackPositionSeconds = 2.5;
        var oldCoverageHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(oldCoverageEvidence.Original)));
        var oldCoverageBytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
            oldCoverageEvidence with { OriginalHash = oldCoverageHash });
        var oldCoveragePath = Path.Combine(coverageDirectory, "coverage-v1-" +
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(oldCoverageBytes)) + ".json");
        File.WriteAllBytes(oldCoveragePath, oldCoverageBytes);
        Check(SavedTimelineRepairJournal.BuildCompletionDraft(oldCoveragePath, verifiedVideo, verifiedProfile, 12).Count == 3 &&
            File.ReadAllBytes(oldCoveragePath).SequenceEqual(oldCoverageBytes),
            "legacy coverage evidence still verifies original bytes after seeking");
        verifiedVideo.LastPlaybackPositionSeconds = playbackBefore;
        var composerBefore = verifiedVideo.Composer;
        verifiedVideo.Composer = "Outro compositor";
        var refused = false;
        try { _ = SavedTimelineRepairJournal.BuildCompletionDraft(journal, verifiedVideo, verifiedProfile, 12); }
        catch (InvalidDataException) { refused = true; }
        Check(refused, "coverage journal rejects changed composition");
        verifiedVideo.Composer = composerBefore;
        File.AppendAllText(journal, " ");
        refused = false;
        try { _ = SavedTimelineRepairJournal.BuildCompletionDraft(journal, verifiedVideo, verifiedProfile, 12); }
        catch (InvalidDataException) { refused = true; }
        Check(refused, "coverage journal rejects modified bytes");
    }
    finally { if (Directory.Exists(coverageDirectory)) Directory.Delete(coverageDirectory, true); }
    verifiedVideo.Cues[1].Seconds = 7;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 12, out _),
        "missing coverage refuses a simultaneous conflicting saved timing");
    verifiedVideo.Cues[1].Seconds = 8.2;
    verifiedProfile.Status = SyncProfileStatus.NeedsReview;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 12, out _),
        "missing coverage refuses a nonvalidated reference");
    verifiedProfile.Status = SyncProfileStatus.Validated;
    verifiedVideo.Cues.RemoveAt(1);
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 12, out _),
        "missing coverage refuses ambiguous repeated occurrence");
    verifiedVideo.Cues.Add(LyricsPreviewService.CopyCue(saved[2]));
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 13, out _),
        "missing coverage refuses mismatched measured duration");
    verifiedProfile.SourceVideoId = "FQMVePi6vjw";
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(
        verifiedVideo, verifiedProfile, 12, out _),
        "missing coverage refuses wrong source video identity");
    verifiedProfile.SourceVideoId = verifiedVideo.VideoId;
    // Persisted occurrence identity resolves repeated lexical text without
    // inventing a new section or moving the already correct second refrain.
    var coverageFixtureText = "[Refrão]\nLuz vem\n\n[Verso 1]\nCanto aqui\n\n[Refrão]\nLuz vem";
    var coverageFixtureStructure = LyricsStructureAnalyzer.Analyze(coverageFixtureText);
    var coverageFixtureLastOccurrence = coverageFixtureStructure.ExecutionOrder[2];
    var coverageFixtureVideo = new LibraryVideo { VideoId = verifiedVideo.VideoId, TrackName = verifiedVideo.TrackName,
        Artist = verifiedVideo.Artist, FullLyrics = coverageFixtureText, Sections = coverageFixtureStructure.Sections,
        ExecutionOrder = coverageFixtureStructure.ExecutionOrder, Cues = new()
        {
            new LyricCue { Text = "Luz vem", Seconds = 8.2, IsManual = true,
                SectionId = coverageFixtureLastOccurrence.SectionId, OccurrenceIndex = coverageFixtureLastOccurrence.OccurrenceIndex,
                SourceLineIndex = 0 }
        } };
    var coverageFixtureProfile = new SyncProfile { SourceVideoId = coverageFixtureVideo.VideoId, SourceDurationSeconds = 12,
        CompositionKey = SyncProfileStore.BuildCompositionKey(coverageFixtureVideo.TrackName, coverageFixtureVideo.Artist),
        LyricsRevision = SyncProfileStore.ComputeLyricsRevision(coverageFixtureVideo.FullLyrics),
        ExpectedWordCount = reference.Count, Words = reference, Confidence = .99, Status = SyncProfileStatus.Validated };
    Check(SavedTimelineSelectiveRepair.Plan(coverageFixtureVideo.Cues, reference, 12).ReasonCode == "saved_occurrences_ambiguous" &&
        SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(coverageFixtureVideo, coverageFixtureProfile, 12, out var coverageFixtureDraft) &&
        coverageFixtureDraft.Count == 3 && coverageFixtureDraft[0].Seconds == 2 && coverageFixtureDraft[0].NeedsReview &&
        coverageFixtureDraft[0].SectionId == coverageFixtureLastOccurrence.SectionId && coverageFixtureDraft[0].OccurrenceIndex == 1 &&
        coverageFixtureDraft[1].Seconds == 5.4 && coverageFixtureDraft[2].Seconds == 8.2 &&
        coverageFixtureDraft[2].OccurrenceIndex == 2 && coverageFixtureDraft[2].IsManual && coverageFixtureVideo.Cues.Count == 1,
        "structured coverage resolves repeated text only by explicit occurrence and preserves manual timing");
    Check(SavedTimelineAuditCoalescer<string>.CountPreliminaryMissingCards(coverageFixtureVideo, coverageFixtureProfile) == 2,
        "preliminary audit detects missing structured refrain using stored duration only");
    var emptyCoverageVideo = LyricsEditorDraft.CreatePreparationSnapshot(coverageFixtureVideo);
    emptyCoverageVideo.Cues.Clear();
    Check(SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(emptyCoverageVideo,
        coverageFixtureProfile, 12, out var emptyCoverageTimeline) && emptyCoverageTimeline.Count == 3 &&
        emptyCoverageTimeline[0].Seconds == 2 && emptyCoverageTimeline[0].OccurrenceIndex == 1 &&
        emptyCoverageTimeline[2].Seconds == 8 && emptyCoverageTimeline[2].OccurrenceIndex == 2 &&
        emptyCoverageTimeline.All(CueTimeline.IsAutomaticProjectionEligible) && emptyCoverageVideo.Cues.Count == 0,
        "exact initial timeline preserves structured repeated occurrences when no saved timing exists");
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(coverageFixtureVideo,
        coverageFixtureProfile, 12, out _), "initial timeline never replaces existing saved cues");
    var emptyCoveragePlain = LyricsEditorDraft.CreatePreparationSnapshot(verifiedVideo);
    emptyCoveragePlain.Cues.Clear();
    Check(SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(emptyCoveragePlain,
        verifiedProfile, 12, out var emptyPlainTimeline) && emptyPlainTimeline.Count == 3 &&
        emptyPlainTimeline[1].Text == "Canto aqui" && emptyPlainTimeline[1].Seconds == 5.4,
        "exact initial timeline follows canonical source lines instead of arbitrary word chunks");
    // A partial persisted structure is not a legacy plain lyric. Do not
    // silently drop the available occurrence/card identity in either route.
    var partialStructure = LyricsEditorDraft.CreatePreparationSnapshot(emptyCoveragePlain);
    partialStructure.Sections = coverageFixtureStructure.Sections;
    partialStructure.ExecutionOrder.Clear();
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(partialStructure,
        verifiedProfile, 12, out var partialInitial) && partialInitial.Count == 0 &&
        partialStructure.Cues.Count == 0 && partialStructure.Sections.Count > 0,
        "initial timeline refuses sections without execution order instead of losing identity");
    partialStructure.Sections = new();
    partialStructure.ExecutionOrder = coverageFixtureStructure.ExecutionOrder;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(partialStructure,
        verifiedProfile, 12, out partialInitial) && partialInitial.Count == 0 &&
        partialStructure.Cues.Count == 0 && partialStructure.ExecutionOrder.Count > 0,
        "initial timeline refuses execution order without sections");
    var partialRepair = LyricsEditorDraft.CreatePreparationSnapshot(verifiedVideo);
    partialRepair.Sections = coverageFixtureStructure.Sections;
    partialRepair.ExecutionOrder.Clear();
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(partialRepair,
        verifiedProfile, 12, out var partialDraft) && partialDraft.Count == 0 &&
        partialRepair.Cues.Count == 2 && partialRepair.Cues[0].Seconds == 2.1 &&
        partialRepair.Cues[0].IsManual && partialRepair.Cues[1].Seconds == 8.2,
        "partial coverage refuses incomplete persisted structure and preserves manual cues");
    var initialWordCount = verifiedProfile.ExpectedWordCount;
    verifiedProfile.ExpectedWordCount++;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(emptyCoveragePlain, verifiedProfile, 12, out _),
        "exact initial timeline refuses incomplete expected word coverage");
    verifiedProfile.ExpectedWordCount = initialWordCount;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(emptyCoveragePlain, verifiedProfile, 13, out _),
        "exact initial timeline rejects mismatched recording duration");
    coverageFixtureVideo.Cues[0].OccurrenceIndex = 1;
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(coverageFixtureVideo, coverageFixtureProfile, 12, out _),
        "structured coverage rejects identity that conflicts with measured timing");
    coverageFixtureVideo.Cues[0].OccurrenceIndex = 2;
    coverageFixtureVideo.ExecutionOrder.Add(coverageFixtureLastOccurrence);
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(coverageFixtureVideo, coverageFixtureProfile, 12, out _),
        "structured coverage rejects duplicate occurrence identity");
    coverageFixtureVideo.ExecutionOrder.RemoveAt(coverageFixtureVideo.ExecutionOrder.Count - 1);
    coverageFixtureVideo.Sections[0].Lines[0] = "Outra letra";
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(coverageFixtureVideo, coverageFixtureProfile, 12, out _),
        "structured coverage rejects changed section text");
    var groupedCoverageText = "[Refrão]\nLuz vem\nCanto aqui\n\n[Refrão]\nLuz vem\nCanto aqui";
    var groupedCoverageStructure = LyricsStructureAnalyzer.Analyze(groupedCoverageText);
    foreach (var groupedCoverageOccurrence in groupedCoverageStructure.ExecutionOrder)
        groupedCoverageOccurrence.LineOrder.Add(0);
    var groupedCoverageLast = groupedCoverageStructure.ExecutionOrder[1];
    var groupedCoverageWords = reference.Take(4).Concat(reference.Take(4).Select(word => new WordCue
        { Text = word.Text, StartSeconds = word.StartSeconds + 5.5, EndSeconds = word.EndSeconds + 5.5 })).ToList();
    var groupedCoverageVideo = new LibraryVideo { VideoId = verifiedVideo.VideoId, TrackName = verifiedVideo.TrackName,
        Artist = verifiedVideo.Artist, FullLyrics = groupedCoverageText, Sections = groupedCoverageStructure.Sections,
        ExecutionOrder = groupedCoverageStructure.ExecutionOrder, Cues = new()
        {
            new LyricCue { Text = "Luz vem\nCanto aqui", Seconds = 7.6, IsManual = true,
                SectionId = groupedCoverageLast.SectionId, OccurrenceIndex = 2, SourceLineIndex = 0 }
        } };
    var groupedCoverageProfile = new SyncProfile { SourceVideoId = groupedCoverageVideo.VideoId, SourceDurationSeconds = 12,
        CompositionKey = SyncProfileStore.BuildCompositionKey(groupedCoverageVideo.TrackName, groupedCoverageVideo.Artist),
        LyricsRevision = SyncProfileStore.ComputeLyricsRevision(groupedCoverageText), ExpectedWordCount = groupedCoverageWords.Count,
        Words = groupedCoverageWords, Confidence = .99, Status = SyncProfileStatus.Validated };
    Check(SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(groupedCoverageVideo,
        groupedCoverageProfile, 12, out var groupedCoverageDraft) && groupedCoverageDraft.Count == 2 &&
        groupedCoverageDraft[0].Seconds == 2 && groupedCoverageDraft[0].OccurrenceIndex == 1 &&
        LyricsPreviewService.Normalize(groupedCoverageDraft[0].Text) == "luz vem canto aqui" &&
        groupedCoverageDraft[1].Seconds == 7.6 && groupedCoverageDraft[1].IsManual,
        "structured coverage preserves grouped cards and repeated occurrence identity");
    groupedCoverageLast.LineOrder.Add(0);
    Check(!SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(groupedCoverageVideo,
        groupedCoverageProfile, 12, out _), "structured coverage rejects duplicate slide start");
    saved[1].Seconds = 5.4;
    var correct = SavedTimelineSelectiveRepair.Plan(saved, reference, 12);
    Check(correct.IsComparable && !correct.RequiresReview && correct.Changes.Count == 0 && correct.Disposition == SavedTimelineAuditDisposition.Preserve,
        "selective repair does not rewrite already correct synchronization");
    saved[1].Seconds = 4.9;
    var uncertain = SavedTimelineSelectiveRepair.Plan(saved, reference, 12);
    Check(uncertain.IsComparable && uncertain.UncertainCount == 1 && uncertain.Changes.Count == 0,
        "selective repair does not guess at ambiguous timing");
    saved[1].Text = "Outra composição";
    Check(SavedTimelineSelectiveRepair.Plan(saved, reference, 12).Disposition == SavedTimelineAuditDisposition.ReidentifyComposition,
        "selective repair abstains for wrong song or different lexical occurrence sequence");
    saved[1].Text = "Canto aqui";
    var missingMiddle = SavedTimelineSelectiveRepair.Plan(new[] { saved[0], saved[2] }, reference, 12);
    Check(missingMiddle.Disposition == SavedTimelineAuditDisposition.CompleteMissingTiming &&
        !missingMiddle.CanApplyAutomatically && !missingMiddle.IsComparable,
        "partial coverage: missing middle phrase is not another composition");
    var ambiguousRefrain = SavedTimelineSelectiveRepair.Plan(new[] { saved[0] }, reference, 12);
    Check(ambiguousRefrain.Disposition == SavedTimelineAuditDisposition.Uncertain &&
        ambiguousRefrain.ReasonCode == "saved_occurrences_ambiguous" && !ambiguousRefrain.CanApplyAutomatically,
        "partial coverage: repeated refrain remains ambiguous without unique occurrence");
    Check(!SavedTimelineSelectiveRepair.Plan(saved, reference.Take(5).ToArray(), 12).IsComparable,
        "selective repair abstains for incomplete reference");
    saved[1].Seconds = double.NaN;
    Check(!SavedTimelineSelectiveRepair.Plan(saved, reference, 12).IsComparable,
        "selective repair rejects nonfinite input");
}

{
    var snapshotSource = new LibraryVideo
    {
        VideoId = "test", TrackName = "Luz", Composer = "Autor", Artist = "Voz",
        FullLyrics = "Luz vem", LyricsRevision = "revision-before", CopyrightNotice = "notice",
        Cues = new() { new LyricCue { Text = "Luz vem", Seconds = 2, SectionId = "s", OccurrenceIndex = 2, SourceLineIndex = 0, NeedsReview = true, Confidence = .42 } },
        Sections = new() { new LyricsSectionBlock { SectionId = "s", Lines = new() { "Luz vem" } } },
        ExecutionOrder = new() { new LyricsExecutionOccurrence { SectionId = "s", OccurrenceIndex = 2, LineOrder = new() { 0 } } },
        TimelineAdjustments = new() { new LyricsTimelineAdjustment { SectionId = "s", OccurrenceIndex = 2, DeltaSeconds = .2 } }
    };
    var preparationSnapshot = LyricsEditorDraft.CreatePreparationSnapshot(snapshotSource);
    Check(SavedTimelineAuditCoalescer<string>.RevisionKey(preparationSnapshot) ==
        SavedTimelineAuditCoalescer<string>.RevisionKey(snapshotSource) &&
        preparationSnapshot.CopyrightNotice == "notice" && preparationSnapshot.Cues[0].OccurrenceIndex == 2 &&
        preparationSnapshot.Cues[0].NeedsReview && !preparationSnapshot.Cues[0].IsManual && preparationSnapshot.Cues[0].Confidence == .42 &&
        preparationSnapshot.ExecutionOrder[0].OccurrenceIndex == 2 && preparationSnapshot.TimelineAdjustments[0].DeltaSeconds == .2,
        "preparation snapshot preserves original revision and structured occurrence identity");
    snapshotSource.LyricsRevision = "revision-after";
    snapshotSource.Cues[0].Seconds = 9;
    snapshotSource.Sections[0].Lines[0] = "Outra";
    snapshotSource.ExecutionOrder[0].LineOrder[0] = 1;
    preparationSnapshot.TimelineAdjustments[0].DeltaSeconds = .5;
    Check(preparationSnapshot.LyricsRevision == "revision-before" && preparationSnapshot.Cues[0].Seconds == 2 &&
        preparationSnapshot.Sections[0].Lines[0] == "Luz vem" && preparationSnapshot.ExecutionOrder[0].LineOrder[0] == 0 &&
        snapshotSource.TimelineAdjustments[0].DeltaSeconds == .2,
        "preparation snapshot deep copies cards, sections, ordering and timing adjustments");
}

{
    var gate = new SavedTimelineAuditCoalescer<string>();
    Check(gate.TryBegin("A", "rev1") && !gate.TryBegin("A", "rev2") &&
        !gate.TryBegin("A", "rev3") && gate.TryBegin("B", "rev1") &&
        gate.Finish("A", out var next) && next == "rev3" &&
        gate.TryBegin("A", next) && !gate.Finish("A", out _),
        "saved audit coalesces in-flight revisions and preserves independent recordings");
    var recording = new LibraryVideo { VideoId = "A", TrackName = "Luz", Artist = "Voz", Composer = "Autor", LyricsRevision = "rev1" };
    var structureRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.Sections.Add(new LyricsSectionBlock { SectionId = "verse", Lines = new() { "Luz" } });
    Check(structureRevision != SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit revision invalidates asynchronous result after section edit");
    structureRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.ExecutionOrder.Add(new LyricsExecutionOccurrence { SectionId = "verse", OccurrenceIndex = 2 });
    Check(structureRevision != SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit revision invalidates asynchronous result after occurrence edit");
    structureRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.TimelineAdjustments.Add(new LyricsTimelineAdjustment { SectionId = "verse", DeltaSeconds = .3 });
    Check(structureRevision != SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit revision invalidates asynchronous result after timing adjustment");
    structureRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.LastPlaybackPositionSeconds = 15;
    Check(structureRevision == SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit revision is stable across ordinary playback position changes");
    var firstRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.LyricsRevision = "rev2";
    Check(firstRevision != SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit includes persisted revision in dedup identity");
    firstRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(recording);
    recording.Composer = "Outro autor";
    Check(firstRevision != SavedTimelineAuditCoalescer<string>.RevisionKey(recording),
        "saved audit includes composition identity in dedup");
    var audit = new SavedTimelineAuditDedup(2);
    Check(audit.TryStart("A", "rev1") && audit.TryStart("B", "rev1") &&
        !audit.TryStart("A", "rev1") && audit.TryStart("C", "rev1") &&
        !audit.TryStart("A", "rev1") && audit.TryStart("B", "rev1"),
        "saved audit bounded dedup evicts least recent key and admits new recordings");
    Check(audit.TryStart("A", "rev2"), "saved audit changed revision can be checked");
    audit.Forget("A", "rev1");
    Check(!audit.TryStart("A", "rev2"), "saved audit old failure cannot forget newer revision");
    audit.Forget("A", "rev2");
    Check(audit.TryStart("A", "rev2"), "saved audit failed attempt can be retried");
}

{
    var directory = Path.Combine(Path.GetTempPath(), "lyravoxen-hold-" + Guid.NewGuid().ToString("N"));
    try
    {
        var path = Path.Combine(directory, "holds.json");
        var holds = new RecordingLyricsHoldStore(path);
        var original = new LibraryVideo { VideoId = "RecordingA", FullLyrics = "Synthetic original",
            Cues = new() { new LyricCue { Seconds = 2, Text = "Synthetic original" } } };
        Check(holds.SetHeld("RecordingA", true, original) && holds.IsHeld("RecordingA") &&
              !holds.IsHeld("recordinga") && !holds.IsHeld("RecordingB"),
            "lyrics hold: exact recording, case-sensitive, unrelated songs unaffected");
        Check(original.Cues.Count == 1 && original.FullLyrics == "Synthetic original",
            "lyrics hold: original library data not mutated");
        var reopened = new RecordingLyricsHoldStore(path);
        Check(reopened.IsHeld("RecordingA"), "lyrics hold: remains after restart");
        var corrected = new LibraryVideo { VideoId = "RecordingA", FullLyrics = "Synthetic corrected",
            Cues = new() { new LyricCue { Seconds = 3, Text = "Synthetic corrected" } } };
        Check(!reopened.SetHeld("RecordingA", false), "lyrics hold: cannot release without reviewed record");
        Check(reopened.SetHeld("RecordingA", false, corrected) && !reopened.IsHeld("RecordingA") &&
              reopened.WasHeld("RecordingA") && File.ReadAllText(path).Contains("Synthetic original"),
            "lyrics hold: explicit release keeps original snapshot and prevents stale cache reuse");
        Check(!reopened.IsRecordBlocked(corrected) && reopened.IsRecordBlocked(original),
            "lyrics hold: an older copy with the same recording ID remains blocked after release");
        var copied = new LibraryVideo { VideoId = "RecordingA", FullLyrics = corrected.FullLyrics,
            Cues = corrected.Cues.Select(LyricsPreviewService.CopyCue).ToList(), LocalPath = "other-path" };
        Check(!reopened.IsRecordBlocked(copied),
            "lyrics hold: identical reviewed cues survive copy to another storage location");
        copied.Cues[0].NeedsReview = true;
        Check(reopened.IsRecordBlocked(copied), "lyrics hold: altered trust metadata needs another review");
        File.WriteAllText(path, "{broken");
        var damaged = new RecordingLyricsHoldStore(path);
        Check(damaged.IsHeld("RecordingA"), "lyrics hold: damaged local decision file fails closed");
        var rejectedWrite = false;
        try { damaged.SetHeld("RecordingA", false); }
        catch (InvalidOperationException) { rejectedWrite = true; }
        Check(rejectedWrite, "lyrics hold: corrupt decision file is not overwritten");
    }
    finally { if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true); }
}

{
    var update = new AiEngineUpdateReviewState();
    update.Observe("engine", "v2|source|digest-a");
    Check(update.PendingCount == 1, "updates: newly observed revision is pending");
    Check(!update.Review("engine", "v1|source|digest-old", "accepted") &&
          !update.Review("engine", "v2|source|digest-a", "installed") &&
          !update.Review("engine", "v2|source|digest-a", "staged"),
        "updates: stale selection and fictitious activation rejected");
    Check(update.Review("engine", "v2|source|digest-a", "deferred") && update.PendingCount == 0,
        "updates: defer exact revision");
    update.Observe("engine", "v2|source|digest-b");
    Check(update.PendingCount == 1 && update.GetDecision("engine", "v2|source|digest-b") is null,
        "updates: changed artifact digest requires new review");
    Check(update.Review("engine", "v2|source|digest-b", "accepted") &&
          update.GetDecision("engine", "v2|source|digest-b") == "accepted",
        "updates: approval records preparation, not installation");
    update.Observe("package", "1.2.0|nuget|", alreadyCurrent: true);
    Check(update.PendingCount == 0 && update.GetDecision("package", "1.2.0|nuget|") == "current",
        "updates: installed version current does not create a false alert");
    Check(AiEngineUpdateReviewState.IsAtLeastCurrent("1.2", "1.2.0") &&
          AiEngineUpdateReviewState.IsAtLeastCurrent("1.10.0", "1.9.9") &&
          !AiEngineUpdateReviewState.IsAtLeastCurrent("1.9.0", "1.10.0") &&
          !AiEngineUpdateReviewState.IsAtLeastCurrent(null, "1.0.0"),
        "updates: numeric version comparisons, unknown inventory");
    var reviewDir = Path.Combine(Path.GetTempPath(), "lyravoxen-update-review-" + Guid.NewGuid().ToString("N"));
    try
    {
        var reviewFile = Path.Combine(reviewDir, "state.json");
        update.Save(reviewFile);
        var restored = AiEngineUpdateReviewState.Load(reviewFile);
        Check(restored.PendingCount == 0 && restored.GetDecision("engine", "v2|source|digest-b") == "accepted",
            "updates: decision persists across restart");
        File.WriteAllText(reviewFile, "{invalid json");
        Check(AiEngineUpdateReviewState.Load(reviewFile).PendingCount == 0,
            "updates: corrupt local state does not fabricate consent");
    }
    finally { if (Directory.Exists(reviewDir)) Directory.Delete(reviewDir, recursive: true); }
}

{
    var feed = new AiPreparationStatusFeed();
    var instant = DateTime.UtcNow;
    AiPreparationStatus Status(string key, string video, AiPreparationPriority priority,
        AiPreparationStage stage, bool alignment = false, int offset = 0) =>
        new(key, video, AiPreparationMode.Hybrid, priority, stage, instant.AddSeconds(offset), null, alignment);
    feed.Publish(Status("live-align", "live", AiPreparationPriority.CurrentPlayback, AiPreparationStage.Aligning, true));
    feed.Publish(Status("live-discovery", "live", AiPreparationPriority.CurrentPlayback, AiPreparationStage.Ready, offset: 1));
    feed.Publish(Status("next-align", "next", AiPreparationPriority.NextTrack, AiPreparationStage.Aligning, true, 2));
    feed.Publish(Status("request-align", "request", AiPreparationPriority.Request, AiPreparationStage.Queued, true, 3));
    Check(feed.SelectIndicator(_ => true)?.JobKey == "live-align",
        "IA indicator: completed lyric discovery does not hide live alignment");
    feed.Publish(Status("live-align", "live", AiPreparationPriority.CurrentPlayback, AiPreparationStage.Ready, true, 4));
    Check(feed.SelectIndicator(_ => true)?.JobKey == "next-align",
        "IA indicator: active next track is shown once live is complete");
    feed.Publish(Status("next-align", "next", AiPreparationPriority.NextTrack, AiPreparationStage.Cancelled, true, 5));
    Check(feed.SelectIndicator(_ => true)?.JobKey == "request-align",
        "IA indicator: cancellation releases next-track progress for pending requests");
    Check(feed.SelectIndicator(item => item.VideoId == "live")?.IsTerminal == true,
        "IA indicator: unrelated tracks cannot overwrite selected live status");
    Check(feed.SelectIndicator(item => item.VideoId == "LIVE") is null,
        "IA indicator: recording identity remains case sensitive");
    Check(feed.SelectIndicator(_ => false) is null,
        "IA indicator: no relevant job means idle");
    feed.Publish(Status("live-discovery", "live", AiPreparationPriority.CurrentPlayback, AiPreparationStage.FindingLyrics, offset: 6));
    Check(feed.SelectIndicator(item => item.VideoId == "live")?.JobKey == "live-discovery",
        "IA indicator: a new discovery supersedes old completed alignment");
    feed.Publish(Status("live-align", "live", AiPreparationPriority.CurrentPlayback, AiPreparationStage.Aligning, true, 7));
    feed.Publish(Status("live-prefetch", "live", AiPreparationPriority.Request, AiPreparationStage.NeedsReview, true, 8));
    Check(feed.SelectIndicator(item => item.VideoId == "live")?.JobKey == "live-align",
        "IA indicator: a background completion cannot replace ongoing live alignment");
}

using (var capturedSegments = new LiveAudioSegmentQueue())
{
    capturedSegments.Enqueue(new short[] { 1, 2, 3 }, 0.0);
    capturedSegments.Enqueue(new short[] { 4, 5 }, 5.0);
    capturedSegments.Enqueue(new short[] { 6 }, 10.0);
    capturedSegments.Complete();
    var drainedSegments = new List<LiveAudioSegment>();
    await foreach (var segment in capturedSegments.ReadAllAsync())
        drainedSegments.Add(segment);
    Check(drainedSegments.Count == 3 &&
          drainedSegments.Select(segment => segment.StartSeconds).SequenceEqual(new[] { 0.0, 5.0, 10.0 }) &&
          drainedSegments[2].Samples.SequenceEqual(new short[] { 6 }),
        "reconhecimento: encerramento drena todos os segmentos completos e o último bloco já capturado");
}
using (var emptyCapturedSegments = new LiveAudioSegmentQueue())
{
    emptyCapturedSegments.Complete();
    var emptyDrainCount = 0;
    await foreach (var _ in emptyCapturedSegments.ReadAllAsync()) emptyDrainCount++;
    Check(emptyDrainCount == 0, "reconhecimento: fila vazia concluída encerra sem bloquear");
}

var wordTimeline = new List<WordCue>
{
    new() { StartSeconds = 0.10, EndSeconds = 0.30, Text = "Graça", Confidence = 0.99 },
    new() { StartSeconds = 0.35, EndSeconds = 0.55, Text = "e", Confidence = 0.99 },
    new() { StartSeconds = 0.60, EndSeconds = 0.90, Text = "paz.", Confidence = 0.99 }
};
Check(WordCueTimelineValidator.IsValid(wordTimeline), "validador aceita linha do tempo de palavras ordenada");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.15) == 0, "relógio identifica primeira palavra");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.40) == 1, "relógio identifica palavra no meio da frase");
Check(WordCuePlaybackClock.FindActiveWord(wordTimeline, 0.40)?.Text == "e", "relógio devolve a palavra ativa");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.32) == -1, "relógio respeita intervalo entre palavras");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.20) == 0, "seek para trás recalcula palavra sem estado residual");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.90) == -1, "fim da palavra é limite exclusivo");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, double.NaN) == -1, "relógio rejeita tempo inválido");
var projectedWords = WordCueProjectionAdapter.ToPhraseCues(wordTimeline, maxWordsPerCue: 2, maxGapSeconds: 0.5);
Check(projectedWords.Count == 2 && projectedWords[0].Text == "Graça e" && projectedWords[1].Text == "paz.",
    "adaptador agrupa palavras em frases sem inventar tempos");
var overlappingWords = new List<WordCue>
{
    new() { StartSeconds = 0.10, EndSeconds = 0.30, Text = "não", Confidence = 0.99 },
    new() { StartSeconds = 0.15, EndSeconds = 0.40, Text = "validar", Confidence = 0.99 }
};
Check(!WordCueTimelineValidator.IsValid(overlappingWords), "validador rejeita sobreposição excessiva entre palavras");

var normalized = CueTimeline.Normalize(new[]
{
    new LyricCue { Seconds = 12, Text = "segunda" },
    new LyricCue { Seconds = 3, Text = "primeira" },
    new LyricCue { Seconds = 7, Text = "meio" }
});
Check(normalized.Select(c => c.Seconds).SequenceEqual(new[] { 3d, 7d, 12d }), "ordenação cronológica");
Check(CueTimeline.FindActiveIndex(normalized, 0, 1.5) == -1, "antes da primeira frase");
Check(CueTimeline.FindActiveIndex(normalized, 1.5, 1.5) == 0, "antecipação de 1,5 segundo");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "troca para frase seguinte");
Check(CueTimeline.FindActiveIndex(normalized, 20, 1.5) == 2, "depois da última frase");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "seek para trás recalcula frase sem estado residual");
Check(CueTimeline.FindActiveIndex(normalized, double.NaN, 1.5) == -1, "tempo inválido não projeta frase");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, 20, 30 }, 1, -0.5) + 0.5) < 0.001,
    "ajuste fino desloca a frase e as posteriores pela mesma diferença");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, 10.2, 30 }, 1, -1) + 0.15) < 0.001,
    "ajuste fino não deixa uma frase ultrapassar a anterior");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, null, 30 }, 1, -0.3) + 0.3) < 0.001,
    "ajuste pendente funciona em cartão ainda sem tempo");
var originalPreviewTimes = new double?[] { 10, 20, 30, null };
var previewShiftedTimes = CueTimeline.PreviewShiftAfterAnchor(originalPreviewTimes, 1, 20.4);
Check(Math.Abs(previewShiftedTimes[1]!.Value - 20.4) < 0.001 &&
      Math.Abs(previewShiftedTimes[2]!.Value - 30.4) < 0.001 &&
      !previewShiftedTimes[3].HasValue,
    "prévia da linha do tempo desloca a frase selecionada e os cues seguintes");
Check(Math.Abs(originalPreviewTimes[1]!.Value - 20) < 0.001 &&
      Math.Abs(originalPreviewTimes[2]!.Value - 30) < 0.001,
    "prévia da linha do tempo não altera os dados originais antes de aplicar");
var boundedPreviewTimes = CueTimeline.PreviewShiftAfterAnchor(new double?[] { 10, 10.2, 20 }, 1, 9);
Check(Math.Abs(boundedPreviewTimes[1]!.Value - 10.05) < 0.001,
    "prévia impede o cartão selecionado de ultrapassar a frase anterior");
var acceleratedTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 20, 30 }, 0, 0.99);
Check(Math.Abs(acceleratedTimeline[0]!.Value - 10) < 0.001 &&
      Math.Abs(acceleratedTimeline[1]!.Value - 19.9) < 0.001 &&
      Math.Abs(acceleratedTimeline[2]!.Value - 29.8) < 0.001,
    "acelerar 1% preserva a âncora e aproxima os tempos posteriores");
var deceleratedTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 20, 30 }, 0, 1.01);
Check(Math.Abs(deceleratedTimeline[0]!.Value - 10) < 0.001 &&
      Math.Abs(deceleratedTimeline[1]!.Value - 20.1) < 0.001 &&
      Math.Abs(deceleratedTimeline[2]!.Value - 30.2) < 0.001,
    "desacelerar 1% preserva a âncora e amplia os tempos posteriores");
var clampedRateTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 10.01, 20 }, 0, 0.5);
Check(clampedRateTimeline[1]!.Value >= 10.05 &&
      clampedRateTimeline[2]!.Value >= clampedRateTimeline[1]!.Value + 0.05,
    "ajuste de ritmo mantém intervalo mínimo entre frases");
Check(LyricsCatalogRanking.ScoreBrazilianPortuguese("Você chegou pra mudar a minha vida, tá tudo bem") >= 70,
    "catálogo prioriza letra provavelmente brasileira");
Check(LyricsCatalogRanking.ScoreBrazilianPortuguese("Es un martirio, verte una y otra vez, los latidos de mi piel") < 0,
    "catálogo não confunde espanhol com PT-BR");
Check(LyricsCatalogRanking.GetNameMatchScore("Martirio Carmen Lillo", "Martirio") > 0,
    "catálogo mantém relevância do nome da música na classificação");

var cleanedRequestTitle = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim (Playback Oficial) [Legendado] - Tom um abaixo");
Check(cleanedRequestTitle == "Eyshila - Fiel a Mim",
    "limpeza do pedido remove playback, legenda, parênteses e indicação de tom sem perder música/intérprete");
var cleanedLiveTitle = LyricsPreviewService.CleanTitle(
    "Fernandinho - Uma Nova História (Ao Vivo) (Playback) - Tom -1");
Check(cleanedLiveTitle == "Fernandinho - Uma Nova História",
    "limpeza também remove ao vivo, playback e indicação de tom numérica");
var cleanedHighTone = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim (Playback) - Tom alto");
Check(cleanedHighTone == "Eyshila - Fiel a Mim",
    "limpeza remove também a indicação tom alto");
var cleanedToneAbove = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim - um tom acima");
Check(cleanedToneAbove == "Eyshila - Fiel a Mim",
    "limpeza remove variação de tom acima escrita por extenso");

var tenLines = Enumerable.Range(1, 10)
    .Select(index => new LyricCue { Seconds = index * 2, Text = "linha " + index })
    .ToList();
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "primeiro bloco mostra quatro linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, 3, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "mantém o mesmo bloco até a quarta linha");
Check(CueTimeline.BuildProjectionBlock(tenLines, 4, 4) == string.Join(Environment.NewLine, new[] { "linha 5", "linha 6", "linha 7", "linha 8" }), "troca para as quatro linhas seguintes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 8, 4) == string.Join(Environment.NewLine, new[] { "linha 9", "linha 10" }), "último bloco aceita menos linhas restantes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 2, 2) == string.Join(Environment.NewLine, new[] { "linha 3", "linha 4" }), "duas linhas formam blocos consecutivos");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 1) == "linha 1", "uma linha por bloco");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 20) == string.Join(Environment.NewLine, tenLines.Select(cue => cue.Text)), "limite máximo de dez linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, -1, 4) == string.Empty, "sem frase ativa mantém projeção vazia");
var multiLine = new[]
{
    new LyricCue { Seconds = 1, Text = "primeira\nsegunda" },
    new LyricCue { Seconds = 2, Text = "terceira" },
    new LyricCue { Seconds = 3, Text = "quarta" },
    new LyricCue { Seconds = 4, Text = "quinta" }
};
Check(CueTimeline.BuildProjectionBlock(multiLine, 1, 3) == string.Join(Environment.NewLine, new[] { "primeira", "segunda", "terceira" }), "bloco conta linhas visuais em frases multilinha");

var sectionBoundaries = new[]
{
    new LyricCue { Seconds = 1, Text = "verso anterior 1", SectionId = "verse-a", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 2, Text = "verso anterior 2", SectionId = "verse-a", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 3, Text = "coro linha 1", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 4, Text = "coro linha 2", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 5, Text = "verso seguinte 1", SectionId = "verse-b", OccurrenceIndex = 1 }
};
Check(CueTimeline.BuildProjectionBlock(sectionBoundaries, 2, 4) ==
    string.Join(Environment.NewLine, new[] { "coro linha 1", "coro linha 2" }),
    "projeção não mistura linhas da seção anterior ou seguinte");
var repeatedChorus = new[]
{
    new LyricCue { Seconds = 10, Text = "coro A", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 11, Text = "coro B", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 40, Text = "coro A", SectionId = "chorus", OccurrenceIndex = 2 },
    new LyricCue { Seconds = 41, Text = "coro B", SectionId = "chorus", OccurrenceIndex = 2 }
};
Check(CueTimeline.BuildProjectionBlock(repeatedChorus, 2, 4) ==
    string.Join(Environment.NewLine, new[] { "coro A", "coro B" }),
    "cada repetição do mesmo coro forma uma ocorrência isolada");
var cueMetadata = CueTimeline.Normalize(new[]
{
    new LyricCue { Seconds = 8, Text = "linha marcada", SectionId = "sec-1", OccurrenceIndex = 3,
        SourceLineIndex = 7, Confidence = 0.92, NeedsReview = false, IsManual = true }
}).Single();
Check(cueMetadata.SectionId == "sec-1" && cueMetadata.OccurrenceIndex == 3 &&
      cueMetadata.SourceLineIndex == 7 && cueMetadata.Confidence == 0.92 && cueMetadata.IsManual,
    "normalização preserva origem, repetição, confiança e marcação manual");


var expectedLiveLyrics = new[]
{
    "No vigésimo ano do mês de Quisleu",
    "Eu, Neemias, estando em Susã",
    "E os muros, comecei a levantar",
    "E os meus planos comecei a detalhar"
};
var liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "No vigésimo ano do mês de Quisleu", out var liveConfidence);
Check(liveMatch == 0 && liveConfidence >= 0.78, "reconhece frase completa com acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1 && liveConfidence >= 0.78, "reconhece frase sem acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "No vigesimo ano do mes de Quisleu", out liveConfidence);
Check(liveMatch == -1, "não volta para frase anterior já reconhecida");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1, "aceita a próxima frase quando a transcrição avança uma linha");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "E os muros comecei a levantar", out liveConfidence);
Check(liveMatch == 2, "aceita transcrição agrupada que corresponde a até duas linhas adiante");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "uma conversa qualquer sem relação", out liveConfidence);
Check(liveMatch == -1, "rejeita transcrição sem correspondência");


Check(BibleReferenceParser.FindBooksByPrefix("O").Count > 1, "prefixo O mantém livros ambíguos visíveis");
Check(BibleReferenceParser.FindBooksByPrefix("OS").Single().Name == "Oseias", "abreviação OS localiza Oseias");
Check(BibleReferenceParser.FindBooksByPrefix("Ob").Single().Name == "Obadias", "abreviação Ob localiza Obadias");
Check(BibleReferenceParser.FindBooksByPrefix("Jo").Single().Name == "João", "prefixo Jo seleciona João sem confundir com Jó");
Check(BibleReferenceParser.FindBooksByPrefix("Jó").Single().Name == "Jó", "nome acentuado Jó continua selecionando Jó");
Check(BibleReferenceParser.FindBooksByPrefix("SAM").Select(book => book.Name).SequenceEqual(new[] { "1 Samuel", "2 Samuel" }), "prefixo pelo começo do nome SAM mantém 1 e 2 Samuel como opções");
Check(BibleReferenceParser.FindBooksByPrefix("S A M").Select(book => book.Name).SequenceEqual(new[] { "1 Samuel", "2 Samuel" }), "iniciais separadas S A M localizam Samuel");
Check(BibleReferenceParser.FindBooksByPrefix("1SM").Single().Name == "1 Samuel", "sigla 1SM mantém identificação exata de 1 Samuel");
Check(BibleReferenceParser.FindBooksByPrefix("1 S M").Single().Name == "1 Samuel", "iniciais separadas com ordinal localizam 1 Samuel");
Check(BibleReferenceParser.TryParse("1SM 2:4") == "1 Samuel 2:4", "referência numérica com sigla 1SM");

Check(BibleReferenceParser.FindBooksByPrefix("1").Any(book => book.Name == "1 Samuel"), "prefixo numérico 1 permite completar livros numerados");
Check(BibleReferenceParser.FindBooksByPrefix("2").Any(book => book.Name == "2 Reis"), "prefixo numérico 2 permite completar livros numerados");
Check(BibleReferenceParser.FindBooksByPrefix("3").Any(book => book.Name == "3 João"), "prefixo numérico 3 permite completar livros numerados");
Check(BibleReferenceParser.TryParse("João 3:16") == "João 3:16", "referência numérica João 3:16");
Check(BibleReferenceParser.TryParse("João capítulo três, versículo dezesseis") == "João 3:16", "referência falada por extenso");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo 16") == "João 3:16", "referência falada com números");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo dezesseis") == "João 3:16", "capítulo numérico e versículo falado");
Check(BibleReferenceParser.TryParse("primeiro Samuel capítulo dois versículo quatro") == "1 Samuel 2:4", "livro com ordinal falado");
Check(BibleReferenceParser.TryParse("Salmos vinte e três") == "Salmos 23", "capítulo com número composto");
Check(BibleReferenceParser.TryParse("uma conversa sem referência") is null, "rejeita fala sem livro bíblico");
Check(BibleReferenceParser.TryParse("João 0:16") is null, "rejeita capítulo inválido");

// Recuperação quando o reconhecimento perde frases e planejamento dos tempos salvos.
var longLyrics = new[]
{
    "Grandes coisas fez o Senhor por nós", "Estamos alegres com a sua bondade",
    "Meu coração canta louvores ao Rei", "Rios de paz inundam a minha alma",
    "Sobre a rocha firmei os meus passos", "Nenhuma sombra pode me separar",
    "Aleluia aleluia ao Cordeiro de Deus", "Em toda a terra ressoa seu nome"
};
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence);
Check(liveMatch == -1, "janela normal não salta para uma frase distante");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence, 0.78, 12);
Check(liveMatch == 4 && liveConfidence >= 0.85, "janela ampliada recupera frase distante com alta confiança");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "conversa sem relação nenhuma", out liveConfidence, 0.78, 12);
Check(liveMatch == -1, "janela ampliada ainda rejeita ruído");

var planSingle = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 0, null, 12.5);
Check(planSingle.Count == 1 && planSingle[0].Text == longLyrics[0] && Math.Abs(planSingle[0].Seconds - 12.5) < 1e-9,
    "primeira frase reconhecida gera uma marca no tempo reconhecido");

var planSkip = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 3, 10.0, 20.0);
Check(planSkip.Count == 3 && planSkip[0].Text == longLyrics[1] && planSkip[1].Text == longLyrics[2] && planSkip[2].Text == longLyrics[3],
    "frases puladas continuam na letra sincronizada, em ordem");
Check(planSkip[0].Seconds > 10.0 && planSkip[0].Seconds < planSkip[1].Seconds && planSkip[1].Seconds < planSkip[2].Seconds && Math.Abs(planSkip[2].Seconds - 20.0) < 1e-9,
    "tempos das frases puladas ficam entre a marca anterior e a reconhecida");

var planBehind = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 1, 30.0, 5.0);
Check(planBehind.Count == 1 && planBehind[0].Seconds > 30.0, "tempo nunca recua em relação à última marca");

var planMidSong = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 5, null, 80.0);
Check(planMidSong.Count == 1 && planMidSong[0].Text == longLyrics[5],
    "música iniciada no meio não inventa tempos para frases não ouvidas");

var planLeading = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 2, null, 8.0);
Check(planLeading.Count == 3 && planLeading[0].Seconds >= 0 && planLeading[0].Seconds < planLeading[1].Seconds && planLeading[1].Seconds < planLeading[2].Seconds,
    "poucas frases iniciais perdidas recebem tempos estimados antes da reconhecida");

Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 3, 1, null, 5.0).Count == 0, "índice anterior ao esperado não gera marcas");
Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 99, null, 5.0).Count == 0, "índice inexistente não gera marcas");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(0, 5, false) == 5,
    "salto longo sem âncora mapeia somente a linha reconhecida, sem indexar tempos inexistentes");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(0, 2, false) == 0,
    "salto curto sem âncora conserva as linhas estimadas iniciais");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(1, 5, true) == 1,
    "com âncora anterior, todos os tempos estimados mantêm o alinhamento da sequência");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(3, 1, false) == -1,
    "mapeamento de linha rejeita índice anterior ao esperado");

var savedEquivalent = new LibraryVideo
{
    VideoId = "saved-video-001",
    TrackName = "Estamos de Pé",
    Artist = "Marcus Sales, Bruna Karla",
    FullLyrics = "Estamos de pé\\nFirmes no Senhor",
    Cues = new List<LyricCue> { new() { Seconds = 12.0, Text = "Estamos de pé" } }
};
var uniqueSavedMatch = LyricsPreviewService.FindEquivalentSavedVideo(
    "Estamos de Pé (Playback Oficial)", "Marcus Sales", new[] { savedEquivalent });
Check(ReferenceEquals(uniqueSavedMatch, savedEquivalent),
    "pedido preparado encontra uma única ficha sincronizada salva por título e intérprete");
var sourcePreview = LyricsPreviewService.FromSavedVideo(savedEquivalent);
var transferredCues = LyricsPreviewService.CopyCuesForSavedTarget(sourcePreview, "target-video-002");
Check(transferredCues.All(cue => cue.NeedsReview && !cue.IsManual) &&
      savedEquivalent.Cues.All(cue => !cue.NeedsReview),
    "cross-recording copy cannot launder saved timing trust; original untouched");
var mixedCues = new List<LyricCue>
{
    new() { Seconds = 2, Text = "good one" },
    new() { Seconds = 4, Text = "bad candidate", NeedsReview = true },
    new() { Seconds = 6, Text = "good two", IsManual = true },
    new() { Seconds = 8, Text = "good three" }
};
Check(CueTimeline.BuildAutomaticProjectionBlock(mixedCues, 0, 4) == "good one" &&
    CueTimeline.BuildAutomaticProjectionBlock(mixedCues, 1, 4) == "" &&
    CueTimeline.BuildAutomaticProjectionBlock(mixedCues, 2, 4) ==
        string.Join(Environment.NewLine, "good two", "good three"),
    "automatic projection preserves eligible regions without showing or crossing provisional cues");
var mixedPreview = sourcePreview with { Cues = mixedCues, CueCount = mixedCues.Count };
Check(LyricsPreviewService.RequiresSyncReviewForVideo(mixedPreview, "saved-video-001") &&
      !LyricsPreviewService.IsExactSavedTimelineForVideo(mixedPreview, "saved-video-001"),
    "same recording ID with provisional cues is not announced as ready");
var sameCopy = LyricsPreviewService.CopyCuesForSavedTarget(mixedPreview, "saved-video-001");
Check(!sameCopy[0].NeedsReview && sameCopy[1].NeedsReview && sameCopy[2].IsManual,
    "same-recording copy preserves per-phrase trust without contaminating good sections");
Check(sourcePreview.SourceVideoId != "target-video-002",
    "identidade: timeline de origem diferente continua identificada como candidata, não como timeline do alvo");
Check(sourcePreview.SourceVideoId == "saved-video-001",
    "identidade: ID da ficha original permanece imutável para revisão");

Check(sourcePreview.SourceVideoId == "saved-video-001" && sourcePreview.CueCount == 1,
    "prévia mantém o VideoId da ficha salva que forneceu os tempos");
Check(LyricsPreviewService.HasExactSourceIdentityForVideo(sourcePreview, "saved-video-001") &&
      LyricsPreviewService.IsExactSavedTimelineForVideo(sourcePreview, "saved-video-001"),
    "identidade exata: cues salvos só podem ser reutilizados no mesmo VideoId");
Check(!LyricsPreviewService.IsExactSavedTimelineForVideo(sourcePreview, "target-video-002") &&
      LyricsPreviewService.RequiresSyncReviewForVideo(sourcePreview, "target-video-002"),
    "gravação diferente: ficha salva é NeedsReview e não pode ser aplicada automaticamente");
// Operator repertoire: identity safety using original fixture text, not copyrighted lyrics.
{
    var repertoirePath = Path.Combine(AppContext.BaseDirectory, "gospel_repertoire.json");
    using var repertoire = System.Text.Json.JsonDocument.Parse(File.ReadAllText(repertoirePath));
    var videoCases = repertoire.RootElement.GetProperty("cases").EnumerateArray().ToArray();
    Check(videoCases.Length == 23 && videoCases.Select(x => x.GetProperty("id").GetString()).Distinct(StringComparer.Ordinal).Count() == 23,
        "Gospel: vinte e três identidades distintas");
    foreach (var playbackCase in videoCases.Where(x => x.GetProperty("reference").ValueKind == System.Text.Json.JsonValueKind.String))
    {
        var targetId = playbackCase.GetProperty("id").GetString()!;
        var referenceId = playbackCase.GetProperty("reference").GetString()!;
        var fixture = new LibraryVideo
        {
            VideoId = referenceId, TrackName = playbackCase.GetProperty("title").GetString()!,
            Cues = new List<LyricCue> { new() { Seconds = 5, Text = "frase sintética de teste" } }
        };
        var fixturePreview = LyricsPreviewService.FromSavedVideo(fixture);
        var provisionalCues = LyricsPreviewService.CopyCuesForSavedTarget(fixturePreview, targetId);
        Check(LyricsPreviewService.RequiresSyncReviewForVideo(fixturePreview, targetId) &&
            provisionalCues.Count == 1 && provisionalCues[0].NeedsReview && !provisionalCues[0].IsManual &&
            !fixture.Cues[0].NeedsReview, "Gospel: voz e playback separados por identidade " + targetId);
    }
}

var catalogCandidate = new LyricsPreview
{
    Availability = LyricsAvailability.Synced,
    FoundTrack = "Estamos de Pé",
    FoundArtist = "Marcus Sales",
    ArtistMatches = true,
    MatchScore = 8.0,
    CandidateCount = 1,
    CueCount = 2,
    PlainText = "Estamos de pé para te adorar",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 3.0, Text = "Estamos de pé" },
        new() { Seconds = 7.0, Text = "para te adorar" }
    }
};
Check(LyricsPreviewService.RequiresSyncReviewForVideo(catalogCandidate, "target-video-002") &&
      !LyricsPreviewService.IsSafeAutomaticMatch(catalogCandidate, "target-video-002"),
    "catálogo sem VideoId de origem exige NeedsReview e não pode autoaplicar cues");
var exactCatalogCandidate = new LyricsPreview
{
    Availability = LyricsAvailability.Synced,
    SourceVideoId = "target-video-002",
    FoundTrack = "Estamos de Pé",
    FoundArtist = "Marcus Sales",
    ArtistMatches = true,
    MatchScore = 8.0,
    CandidateCount = 1,
    CueCount = 2,
    PlainText = "Estamos de pé para te adorar",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 3.0, Text = "Estamos de pé" },
        new() { Seconds = 7.0, Text = "para te adorar" }
    }
};
Check(LyricsPreviewService.IsSafeAutomaticMatch(exactCatalogCandidate, "target-video-002"),
    "catálogo só pode autoaplicar quando declara o VideoId exato e passa os gates de qualidade");
{
    // Actual operator-provided recording IDs; the text and timing below are synthetic.
    var ids = new[] { "M0phH2a8iFw", "FQMVePi6vjw", "4VhaVaBa__s" };
    foreach(var id in ids)
    {
        var same = exactCatalogCandidate with { SourceVideoId=id, VideoTitle="Faixa sintética",
            GuessTrack="Faixa sintética", FoundTrack="Faixa sintética", PlainText="Texto original de teste para regressão." };
        Check(LyricsPreviewService.IsSafeAutomaticMatch(same,id), "operator ID positive control " + id);
        Check(!LyricsPreviewService.IsSafeAutomaticMatch(same with { FoundTrack="Outra composição" },id),
            "operator ID rejects conflicting composition even when source ID matches " + id);
        Check(!LyricsPreviewService.IsSafeAutomaticMatch(same with { SourceVideoId=ids.First(x=>x!=id) },id),
            "operator ID rejects cross-video identity " + id);
        Check(!LyricsPreviewService.IsSafeAutomaticMatch(same with { MatchScore=5 },id),
            "operator ID rejects weak catalog score " + id);
        Check(!LyricsPreviewService.IsSafeAutomaticMatch(same with { CandidateCount=2,MatchMargin=.1 },id),
            "operator ID rejects ambiguous catalog score " + id);
    }
    var medley=exactCatalogCandidate with { SourceVideoId=ids[2],VideoTitle="Medley de teste",
        GuessTrack="Faixa sintética",FoundTrack="Faixa sintética" };
    Check(!LyricsPreviewService.IsSafeAutomaticMatch(medley,ids[2]),"operator medley cannot autoplay single-track catalog result");
    var slashMedley=medley with { SourceVideoId=ids[1], VideoTitle="A Alegria Está no Coração / Celebrai / Solta o Cabo da Nau (Playback)" };
    Check(!LyricsPreviewService.IsSafeAutomaticMatch(slashMedley,ids[1]),"actual operator medley title with slash separators rejects single-track catalog");
    var root=Path.Combine(Path.GetTempPath(),"operator-rejected-record-"+Guid.NewGuid().ToString("N"));
    try
    {
        var store=new RecordingLyricsHoldStore(Path.Combine(root,"holds.json"));
        var wrong=new LibraryVideo { VideoId=ids[0],TrackName="Composição incorreta de teste",
            FullLyrics="Texto incorreto sintético",Cues=new List<LyricCue>{new(){Seconds=3,Text="Texto incorreto sintético"}} };
        var incident = new LibraryVideo { VideoId=ids[0],TrackName="Chuva de Verão",Artist="Abdias Guilherme",
            FullLyrics="Texto sintético de outra composição", Cues=new List<LyricCue>{new(){Seconds=3,Text="Texto sintético"}} };
        Check(RecordingLyricsHoldStore.MatchesKnownRejectedComposition(incident) && store.IsRecordBlocked(incident),
            "operator screenshot: known wrong association never becomes ready even before persistent hold");
        var goodIdentity = new LibraryVideo { VideoId=ids[0],TrackName="Chuva de Verão",Artist="Cícero Nogueira",
            FullLyrics="Texto sintético de controle",Cues=new List<LyricCue>{new(){Seconds=4,Text="Texto sintético de controle"}} };
        Check(!RecordingLyricsHoldStore.MatchesKnownRejectedComposition(goodIdentity) && !store.IsRecordBlocked(goodIdentity),
            "operator screenshot: corrected artist is not a video blacklist");
        var another = new LibraryVideo { VideoId=ids[1],TrackName=incident.TrackName,Artist=incident.Artist,FullLyrics=incident.FullLyrics };
        Check(!store.IsRecordBlocked(another),"operator screenshot: other recording unaffected");
        Check(store.SetHeld(ids[0],true,wrong),"operator incident: hold wrong timeline without deletion");
        Check(!store.SetHeld(ids[0],false,incident),"operator screenshot: cannot release demonstrated wrong association");
        var reopened=new RecordingLyricsHoldStore(Path.Combine(root,"holds.json"));
        Check(reopened.IsRecordBlocked(wrong)&&!reopened.IsHeld(ids[1])&&!reopened.IsHeld(ids[2]),
            "operator incident: hold persists and does not affect other supplied videos");
        var corrected=new LibraryVideo { VideoId=ids[0],TrackName="Composição corrigida de teste",
            FullLyrics="Texto correto sintético",Cues=new List<LyricCue>{new(){Seconds=4,Text="Texto correto sintético"}} };
        Check(reopened.SetHeld(ids[0],false,corrected)&&!reopened.IsRecordBlocked(corrected)&&reopened.IsRecordBlocked(wrong),
            "operator incident: verified correction cannot revive rejected old copy");
    }
    finally { if(Directory.Exists(root))Directory.Delete(root,true); }
}

{
    var provisionalCue = new LyricCue
    {
        Seconds = 3, Text = "Estamos de pé", SectionId = "refrao",
        OccurrenceIndex = 2, SourceLineIndex = 7, Confidence = 0.91,
        NeedsReview = true, IsManual = false
    };
    var provisional = exactCatalogCandidate with
    {
        SourceVideoId = "target-video-002",
        Cues = new List<LyricCue> { provisionalCue, LyricsPreviewService.CopyCue(exactCatalogCandidate.Cues[1]) }
    };
    Check(!LyricsPreviewService.IsSafeAutomaticMatch(provisional, "target-video-002"),
        "preparação: candidato ainda em revisão não vira sincronização aprovada do catálogo");
    var copied = LyricsPreviewService.CopyCue(provisionalCue);
    Check(!ReferenceEquals(copied, provisionalCue) && copied.NeedsReview &&
          copied.Confidence == 0.91 && copied.OccurrenceIndex == 2 && copied.SourceLineIndex == 7 &&
          copied.SectionId == "refrao" && !copied.IsManual,
        "preparação: cópia preserva identidade de ocorrência, confiança e revisão");
    var directory = Path.Combine(Path.GetTempPath(), "lyravoxen-prep-" + Guid.NewGuid().ToString("N"));
    try
    {
        var cache = new PreparationResultCache(directory, "test-prep-v3");
        var manual = new LyricCue { Seconds = 7, Text = "para te adorar", IsManual = true, NeedsReview = false };
        var payload = provisional with
        {
            SourceVideoId = "original-video",
            Cues = new List<LyricCue> { provisionalCue, manual }
        };
        await cache.SaveAsync("target-video-002", AiPreparationMode.Hybrid, payload, "test");
        provisionalCue.Text = "mutação posterior";
        var restored = await cache.TryGetAsync("target-video-002", AiPreparationMode.Hybrid);
        Check(restored is not null && restored.SourceVideoId == "original-video" &&
              restored.Cues.Count == 2 && restored.Cues[0].Text == "Estamos de pé" &&
              restored.Cues[0].NeedsReview && restored.Cues[0].Confidence == 0.91 &&
              restored.Cues[0].SectionId == "refrao" && restored.Cues[0].SourceLineIndex == 7 &&
              restored.Cues[0].OccurrenceIndex == 2 && restored.Cues[1].IsManual,
            "cache: round-trip mantém origem real e metadados de ambos os cues");
        Check(LyricsPreviewService.RequiresSyncReviewForVideo(restored, "target-video-002"),
            "cache: gravação diferente continua exigindo revisão após reiniciar");
        Check(await cache.TryGetAsync("TARGET-video-002", AiPreparationMode.Hybrid) is null &&
              await cache.TryGetAsync("target-video-002", AiPreparationMode.Offline) is null,
            "cache: VideoId sensível a maiúsculas e isolamento por modo");
        var path = Directory.GetFiles(directory, "*.prep.json").Single();
        var json = File.ReadAllText(path);
        Check(json.Contains("\"SchemaVersion\": 3", StringComparison.Ordinal), "cache: schema seguro versionado");
        File.WriteAllText(path, json.Replace("\"SchemaVersion\": 3", "\"SchemaVersion\": 2", StringComparison.Ordinal));
        Check(await cache.TryGetAsync("target-video-002", AiPreparationMode.Hybrid) is null,
            "cache: schema antigo que perdeu identidade e revisão é descartado, não promovido");
        File.WriteAllText(path, json.Replace("  \"SchemaVersion\": 3,", "", StringComparison.Ordinal));
        Check(await cache.TryGetAsync("target-video-002", AiPreparationMode.Hybrid) is null,
            "cache: ausência de versão explícita não é tratada como schema atual");
    }
    finally
    {
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
    }
}

{
    // All paths use synthetic lyrics; no catalog or YouTube request is needed.
    var localCacheId = "cache-regression-" + Guid.NewGuid().ToString("N");
    var localCacheRecord = new LibraryVideo { VideoId = localCacheId, TrackName = "Faixa de teste",
        FullLyrics = "Primeira frase", Cues = new() { new LyricCue { Text = "Primeira frase", Seconds = 1 } } };
    var localCacheFolder = new LibraryFolder { Videos = new() { localCacheRecord } };
    var localCacheLibrary = new[] { localCacheFolder };
    Check(LyricsPreviewService.CheckLocal(localCacheId, localCacheLibrary).Cues[0].Seconds == 1,
        "local preview cache fixture is populated");
    localCacheRecord.FullLyrics = "Frase revisada";
    localCacheRecord.Cues[0].Text = "Frase revisada";
    localCacheRecord.Cues[0].Seconds = 3;
    localCacheRecord.Cues[0].NeedsReview = true;
    var latestLocal = LyricsPreviewService.CheckLocal(localCacheId, localCacheLibrary);
    Check(latestLocal.PlainText == "Frase revisada" && latestLocal.Cues[0].Seconds == 3 &&
        latestLocal.Cues[0].NeedsReview, "local library revision overrides stale cache and retains review flags");
    localCacheRecord.Cues[0].Seconds = 4;
    var latestHybrid = await LyricsPreviewService.CheckAsync(localCacheId, localCacheLibrary);
    Check(latestHybrid.Cues[0].Seconds == 4 && latestHybrid.Cues[0].NeedsReview,
        "hybrid lookup reads current saved record before stale cache without network");
    localCacheFolder.Videos.Clear();
    var removedLocal = LyricsPreviewService.CheckLocal(localCacheId, localCacheLibrary);
    Check(removedLocal.Availability == LyricsAvailability.OfflineNotFound && removedLocal.Cues.Count == 0,
        "removed saved record is not resurrected by stale library cache");
    localCacheFolder.Videos.Add(localCacheRecord);
    Check(LyricsPreviewService.CheckLocal(localCacheId, localCacheLibrary).Cues[0].Seconds == 4,
        "newly saved record takes precedence over negative offline cache");
}

var identityReviewMessage = LyricsPreviewService.BuildSyncReviewMessage(sourcePreview, "target-video-002");
Check(identityReviewMessage.Contains("NEEDS REVIEW", StringComparison.Ordinal) &&
      identityReviewMessage.Contains("saved-video-001", StringComparison.Ordinal) &&
      identityReviewMessage.Contains("target-video-002", StringComparison.Ordinal),
    "NeedsReview identifica a origem e o destino sem alterar a ficha original");

var ambiguousSavedA = new LibraryVideo
{
    VideoId = "saved-a", TrackName = "Caminho", Artist = "Artista A",
    Cues = new List<LyricCue> { new() { Seconds = 4.0, Text = "Primeira frase" } }
};
var ambiguousSavedB = new LibraryVideo
{
    VideoId = "saved-b", TrackName = "Caminho", Artist = "Artista B",
    Cues = new List<LyricCue> { new() { Seconds = 5.0, Text = "Outra primeira frase" } }
};
Check(LyricsPreviewService.FindEquivalentSavedVideo(
        "Caminho (Playback)", "Canal sem relação", new[] { ambiguousSavedA, ambiguousSavedB }) is null,
    "não associa automaticamente quando mais de uma ficha salva tem o mesmo título e nenhum artista confirma");
Check(ReferenceEquals(
        LyricsPreviewService.FindEquivalentSavedVideo("Artista B - Caminho (Playback)", "Canal genérico",
            new[] { ambiguousSavedA, ambiguousSavedB }),
        ambiguousSavedB),
    "título e intérprete resolvem uma correspondência salva ambígua com segurança");
Check(LyricsPreviewService.FindEquivalentSavedVideo(
        "Louvor completamente diferente", "Outro canal", new[] { savedEquivalent }) is null,
    "não reutiliza tempos salvos para uma música diferente");

// Referências bíblicas digitadas na Central Bíblica.
Check(BibleReferenceParser.TryParse("Jo 3:16") == "João 3:16", "Jo (sem acento) é a abreviação de João, não de Jó");
Check(BibleReferenceParser.TryParse("Jó 1:1") == "Jó 1:1", "Jó com acento continua sendo o livro de Jó");
Check(BibleReferenceParser.TryParse("1 jo 3:16") == "1 João 3:16", "1 Jo com espaço é 1 João");
Check(BibleReferenceParser.TryParse("1 João 4:8") == "1 João 4:8", "1 João não é confundido com João");
Check(BibleReferenceParser.TryParse("primeiro joão 4:8") == "1 João 4:8", "primeiro João falado");
Check(BibleReferenceParser.TryParse("1Co 13:4-7") == "1 Coríntios 13:4-7", "intervalo de versículos com abreviação");
Check(BibleReferenceParser.TryParse("João 3:16 ao 18") == "João 3:16-18", "intervalo falado com 'ao'");
Check(BibleReferenceParser.TryParse("Sl 23") == "Salmos 23", "abreviação Sl");
Check(BibleReferenceParser.TryParse("Cânticos 2") == "Cantares 2", "Cânticos é Cantares");
Check(BibleReferenceParser.TryParse("abram na bíblia em joão capítulo 3 versículo 16") == "João 3:16", "frase falada com palavras antes do livro");
Check(BibleReferenceParser.TryParse("Obadias 2") is null, "capítulo inexistente no livro é recusado");
Check(BibleReferenceParser.TryParse("Salmos 151") is null, "Salmos tem 150 capítulos");
var bookOnly = BibleReferenceParser.TryParseReference("Gênesis", allowBookOnly: true);
Check(bookOnly is not null && bookOnly.Chapter == 1 && bookOnly.VerseStart is null, "livro sem capítulo abre o capítulo 1");
Check(BibleReferenceParser.TryParseReference("Gênesis") is null, "sem permissão, livro sem capítulo não é referência");
Check(BibleReferenceParser.Books.Count == 66 && BibleReferenceParser.Books.Sum(b => b.Chapters) == 1189, "66 livros e 1189 capítulos");
var ambiguousOPrefix = BibleReferenceParser.FindBooksByPrefix("o");
Check(ambiguousOPrefix.Count > 1 && ambiguousOPrefix.Any(book => book.Name == "Oseias") && ambiguousOPrefix.Any(book => book.Name == "Obadias"),
    "prefixo ambíguo O mantém Oseias e Obadias visíveis");
var oseiasPrefixOptions = BibleReferenceParser.FindBooksByPrefix("OS");
Check(oseiasPrefixOptions.Count == 1 && oseiasPrefixOptions[0].Name == "Oseias",
    "prefixo OS restringe a pesquisa a Oseias");
var obadiasPrefixOptions = BibleReferenceParser.FindBooksByPrefix("Ob");
Check(obadiasPrefixOptions.Count == 1 && obadiasPrefixOptions[0].Name == "Obadias",
    "prefixo Ob restringe a pesquisa a Obadias");
Check(BibleReferenceParser.Books[0].Genre == "Lei" && BibleReferenceParser.Books[39].Genre == "Evangelhos e Atos" &&
      !string.IsNullOrWhiteSpace(BibleReferenceParser.Books[0].Abbreviation),
    "metadados de gênero e abreviação para as placas de livros");
var salmosPrefix = BibleReferenceParser.FindBookByPrefix("sa", out var salmosRest);
Check(salmosPrefix?.Name == "Salmos" && salmosRest.Length == 0,
    "busca incremental: prefixo sa seleciona Salmos sem exigir Enter");
var salmosAliasPrefix = BibleReferenceParser.FindBookByPrefix("Sl 23", out var salmosAliasRest);
Check(salmosAliasPrefix?.Name == "Salmos" && salmosAliasRest.Trim() == "23",
    "busca incremental: abreviação Sl preserva o capítulo digitado");
var corintiosPrefix = BibleReferenceParser.FindBookByPrefix("1 Co 13:4-7", out var corintiosRest);
Check(corintiosPrefix?.Name == "1 Coríntios" && corintiosRest.Trim() == "13:4-7",
    "busca incremental: 1 Co preserva capítulo e intervalo de versículos");
var joaoPrefix = BibleReferenceParser.FindBookByPrefix("Jo 3:16", out var joaoRest);
Check(joaoPrefix?.Name == "João" && joaoRest.Trim() == "3:16",
    "busca incremental: Jo seleciona João sem confundir com Jó");
var jobPrefix = BibleReferenceParser.FindBookByPrefix("Jó 1:1", out var jobRest);
Check(jobPrefix?.Name == "Jó" && jobRest.Trim() == "1:1",
    "busca incremental: Jó com acento continua selecionando o livro de Jó");

// Referências bíblicas ditas ao microfone (números por extenso).
Check(VoiceBibleReferenceParser.TryParse("João três dezesseis")?.ToString() == "João 3:16", "voz: João três dezesseis");
Check(VoiceBibleReferenceParser.TryParse("Abra em Salmos vinte e três")?.ToString() == "Salmos 23", "voz: Salmos vinte e três (só capítulo)");
Check(VoiceBibleReferenceParser.TryParse("Romanos oito vinte e oito")?.ToString() == "Romanos 8:28", "voz: Romanos oito vinte e oito");
Check(VoiceBibleReferenceParser.TryParse("Gênesis um um")?.ToString() == "Gênesis 1:1", "voz: Gênesis um um");
Check(VoiceBibleReferenceParser.TryParse("1 Coríntios 13 versículo 4 ao 7")?.ToString() == "1 Coríntios 13:4-7", "voz: intervalo com versículo");
Check(VoiceBibleReferenceParser.TryParse("João 3:16.")?.ToString() == "João 3:16", "voz: texto já em dígitos com ponto final");
Check(VoiceBibleReferenceParser.TryParse("Salmos cento e dezenove cento e cinco")?.ToString() == "Salmos 119:105", "voz: cento e dezenove / cento e cinco");
Check(VoiceBibleReferenceParser.TryParse("Obrigado por assistir") is null, "voz: frase sem livro é recusada");
Check(VoiceBibleReferenceParser.TryParse("   ") is null, "voz: silêncio é recusado");
Check(VoiceBibleReferenceParser.ConvertNumberWords("vinte e um") == "21", "números por extenso: vinte e um");

// Marcação manual por toque (uma marca por estrofe).
var stanzas = TapSyncPlanner.SplitStanzas("a1\na2\n\nb1\nb2\nb3\n\n\nc1");
Check(stanzas.Count == 3 && stanzas[0].Count == 2 && stanzas[1].Count == 3 && stanzas[2].Count == 1, "estrofes separadas por linha em branco");
var noBlank = TapSyncPlanner.SplitStanzas(string.Join("\n", Enumerable.Range(1, 9).Select(i => "linha " + i)));
Check(noBlank.Count == 3 && noBlank[0].Count == 4 && noBlank[2].Count == 1, "sem linha em branco: grupos de 4 linhas");
Check(TapSyncPlanner.SplitStanzas("  \n ").Count == 0, "letra vazia não gera estrofes");

var tapCues = TapSyncPlanner.BuildCues(stanzas, new[] { 10d, 20d, 40d });
Check(tapCues.Count == 6, "uma frase por linha da letra");
Check(tapCues[0].Seconds == 10d && tapCues[2].Seconds == 20d && tapCues[5].Seconds == 40d, "primeira linha de cada estrofe usa o instante do toque");
Check(tapCues.Zip(tapCues.Skip(1), (x, y) => y.Seconds > x.Seconds).All(ok => ok), "tempos estritamente crescentes");
Check(tapCues[1].Seconds > 10d && tapCues[1].Seconds < 20d, "linha interna fica entre dois toques");
var partialTap = TapSyncPlanner.BuildCues(stanzas, new[] { 5d, 15d });
Check(partialTap.Count == 5 && partialTap[^1].Text == "b3", "estrofes sem toque ficam de fora");
Check(TapSyncPlanner.LinesBefore(stanzas, 2) == 5, "linhas antes da estrofe 3");
Check(CueTimeline.BuildProjectionBlock(tapCues, TapSyncPlanner.LinesBefore(stanzas, 1), 4) == string.Join(Environment.NewLine, new[] { "a1", "a2", "b1", "b2" }), "projeção da estrofe usa o bloco rolante já existente");

// Pedidos por WhatsApp (pessoa, grupo, exportação e cópia do WhatsApp Web).
var android = "19/11/2026 20:15 - Maria: Conjunto: Jovens\n1. Santo - https://youtu.be/abcdefghijk\n19/11/2026 20:16 - Joao: Grande é o Senhor https://www.youtube.com/watch?v=12345678901\n19/11/2026 20:17 - Ana: oi pessoal";
var chat = SongRequestStore.MessagesToJson(android);
Check(chat.Count == 2, "grupo: só mensagens com link viram pedido");
Check(chat[0].Contains("Jovens") && chat[1].Contains("Joao"), "grupo: 'Conjunto:' vale; sem ele o remetente vira o grupo");
var ios = "[19/11/2026 20:15:10] Pedro: 1. Aleluia - https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(ios).Count == 1, "grupo: formato do iPhone");
var web = "[20:15, 19/11/2026] Lia: Hosana https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(web).Count == 1, "grupo: formato do WhatsApp Web");
Check(SongRequestStore.LooksLikeRequest(web) && SongRequestStore.LooksLikeRequest("Conjunto: X\nhttps://youtu.be/abcdefghijk"), "área de transferência: reconhece pedido");
Check(!SongRequestStore.LooksLikeRequest("https://youtu.be/abcdefghijk") && !SongRequestStore.LooksLikeRequest("bom dia"), "área de transferência: link solto é ignorado");
var token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("{\"grupo\":\"\",\"itens\":[{\"nome\":\"A\",\"link\":\"https://youtu.be/abcdefghijk\"}]}"));
Check(SongRequestStore.MessagesToJson("[19/11/2026 20:15:10] Rui: 🎵 Pedido\n#LYRA:" + token)[0].Contains("Rui"), "formulário: remetente preenche o grupo vazio");
Check(WhatsAppSettings.NormalizeGroupLink("veja https://chat.whatsapp.com/AbCdEfGhIjKlMn?x=1") == "https://chat.whatsapp.com/AbCdEfGhIjKlMn" && WhatsAppSettings.NormalizeGroupLink("https://exemplo.com/x") == "", "link de convite do grupo");

// Prévia de letra da próxima música.
Check(LyricsPreviewService.CleanTitle("Eliã Oliveira - Reconstrução (Clipe Oficial) [HD]") == "Eliã Oliveira - Reconstrução", "prévia: título limpo");
Check(LyricsPreviewService.BuildQueries("Reconstrução - Eliã Oliveira (Ao Vivo)").SequenceEqual(new[] { "Reconstrução - Eliã Oliveira", "Reconstrução", "Eliã Oliveira" }), "prévia: consultas com cada parte do título");
Check(LyricsPreviewService.Normalize("Reconstrução!") == "reconstrucao", "prévia: normalização sem acentos");
Check(LyricsPreviewService.LrcTextLines("[00:12.30] Primeira linha\n[00:20.00][00:40.00]Refrão\n[00:50.00]").SequenceEqual(new[] { "Primeira linha", "Refrão" }), "prévia: tira tempos do .lrc");
var catalog = System.Text.Json.JsonDocument.Parse("""
[{"trackName":"Deus","artistName":"Outro","plainLyrics":"x\ny\nz\nw"},
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","plainLyrics":"texto\nsem tempos\na\nb"},
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","syncedLyrics":"[00:10.00] Nada mais\n[00:15.00] Resta"}]
""").RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
var picked = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira (Clipe Oficial)", "Eliã Oliveira");
Check(picked.Availability == LyricsAvailability.Synced && picked.ArtistMatches && picked.Preview.StartsWith("Nada mais"), "prévia: prefere letra sincronizada e mostra as primeiras linhas");
Check(LyricsPreviewService.Pick(catalog, "Deus é fiel - Banda", "Canal").Availability == LyricsAvailability.NotFound, "prévia: nome curto dentro de outro título não conta");
Check(LyricsPreviewService.Pick(new System.Text.Json.JsonElement[0], "Qualquer", "x").Availability == LyricsAvailability.NotFound, "prévia: sem resultados = não encontrada");

var operatorMetadata = TrackTitleParser.Parse("Playback Legendado-  Chuva de Verão   Cicero Nogueira.", " Cícero Nogueira Oficial");
Check(operatorMetadata.Confident && operatorMetadata.Track == "Chuva de Verão" && operatorMetadata.Artist == "Cícero Nogueira",
    "operator metadata: separate official artist suffix without a dash");
Check(LyricsPreviewService.BuildQueries("Playback Legendado-  Chuva de Verão   Cicero Nogueira.", " Cícero Nogueira Oficial").Contains("Chuva de Verão"),
    "operator metadata: query the composition without the artist suffix");
Check(TrackTitleParser.Parse("Uma Canção Cícero Nogueira", "Som Gospel Playback").Track == "Uma Canção Cícero Nogueira",
    "operator metadata: generic playback channel cannot strip an unverified artist");
var identityFirstCatalog = System.Text.Json.JsonDocument.Parse("""
[{"trackName":"Chuva de Verão","artistName":"Outro cantor","syncedLyrics":"[00:10.00] Linha sintética A\n[00:15.00] Linha sintética B"},
 {"trackName":"Chuva de Verão","artistName":"Cícero Nogueira","plainLyrics":"Texto sintético correto\nSegunda linha de teste"}]
""").RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
var identityFirst = LyricsPreviewService.Pick(identityFirstCatalog, "Playback Legendado-  Chuva de Verão   Cicero Nogueira.", " Cícero Nogueira Oficial");
Check(identityFirst.Availability == LyricsAvailability.PlainOnly && identityFirst.ArtistMatches &&
    identityFirst.FoundArtist == "Cícero Nogueira", "operator catalog: correct identity before timed homonym");
var lrcCues = LyricsPreviewService.ParseLrc("[ti:x]\n[00:12.30] A\n[01:05.5][02:00.0] B\n[03:00.00]");
Check(lrcCues.Count == 3 && lrcCues[0].Text == "A" && Math.Abs(lrcCues[1].Seconds - 65.5) < 0.001 && lrcCues[2].Seconds == 120, "prévia: .lrc vira frases com tempo (várias marcas por linha)");
Check(picked.Cues.Count == 2 && picked.PlainText == "Nada mais\nResta", "prévia: escolha guarda frases e texto completo para confirmar");
var byNames = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira", "Eliã Oliveira");
Check(byNames.Availability == LyricsAvailability.Synced && byNames.ArtistMatches, "prévia: busca por música e autor digitados");

var requestCandidateCatalog = System.Text.Json.JsonDocument.Parse("""
[
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","plainLyrics":"Texto sem tempos\nLinha dois\nLinha três\nLinha quatro"},
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","syncedLyrics":"[00:10.00] Nada mais\n[00:15.00] Resta"},
 {"trackName":"Outra música","artistName":"Outro cantor","plainLyrics":"não deve aparecer"}
]
""").RootElement.EnumerateArray().Select(item => item.Clone()).ToList();
var requestCandidates = LyricsPreviewService.CandidatesByNames(requestCandidateCatalog, "Reconstrução", "Eliã Oliveira");
Check(requestCandidates.Count == 2, "Pedidos: lista somente candidatos que combinam com título e intérprete");
Check(requestCandidates[0].Availability == LyricsAvailability.Synced && requestCandidates[0].CueCount == 2,
    "Pedidos: candidatos sincronizados são identificados e priorizados");
Check(requestCandidates.Any(item => item.Availability == LyricsAvailability.PlainOnly && item.CueCount == 0),
    "Pedidos: candidatos somente texto nunca são rotulados como sincronizados");

var requestStanzas = TapSyncPlanner.SplitStanzas("Primeira linha\nSegunda linha\n\nTerceira linha\nQuarta linha");
var requestStanzaCues = TapSyncPlanner.BuildCues(
    requestStanzas.Select(stanza => (IReadOnlyList<string>)stanza).ToList(),
    new[] { 12.0, 24.0 });
Check(requestStanzas.Count == 2 && requestStanzaCues.Count == 4 &&
      requestStanzaCues[0].Seconds == 12 && requestStanzaCues[2].Seconds == 24 &&
      requestStanzaCues.Zip(requestStanzaCues.Skip(1), (a, b) => b.Seconds > a.Seconds).All(value => value),
    "Pedidos: uma marcação por estrofe distribui tempos crescentes entre as linhas");

var requestArchivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-request-lyrics-" + Guid.NewGuid().ToString("N") + ".json");
var untouchedRequestLibrary = new List<LibraryFolder>();
try
{
    var requestArchiveVideo = new LibraryVideo
    {
        VideoId = "request-lyrics-exact-video",
        Url = "https://www.youtube.com/watch?v=request-lyrics-exact-video",
        TrackName = "Reconstrução",
        Artist = "Eliã Oliveira",
        FullLyrics = "Nada mais\nResta",
        Cues = requestCandidates[0].Cues.Select(cue => new LyricCue
        {
            Seconds = cue.Seconds, Text = cue.Text, IsManual = cue.IsManual, NeedsReview = cue.NeedsReview
        }).ToList()
    };
    new PermanentLyricsArchive(requestArchivePath).Save(requestArchiveVideo);
    var requestArchiveRestored = new PermanentLyricsArchive(requestArchivePath)
        .Find("request-lyrics-exact-video", requestArchiveVideo.Url);
    Check(requestArchiveRestored is not null && requestArchiveRestored.Cues.Count == 2 &&
          requestArchiveRestored.TrackName == "Reconstrução",
        "Pedidos: letra e tempos podem ser associados ao ID exato no arquivo permanente");
    Check(untouchedRequestLibrary.Count == 0,
        "Pedidos: associação no arquivo permanente não acrescenta músicas à Biblioteca principal");
}
finally
{
    if (File.Exists(requestArchivePath)) File.Delete(requestArchivePath);
    if (File.Exists(requestArchivePath + ".bak")) File.Delete(requestArchivePath + ".bak");
    if (File.Exists(requestArchivePath + ".tmp")) File.Delete(requestArchivePath + ".tmp");
}

// Pedidos pela internet (Cloudflare).
Check(WhatsAppSettings.NormalizeCloudUrl("x.workers.dev/pedido?a=1") == "https://x.workers.dev", "nuvem: endereço sem caminho");
Check(WhatsAppSettings.NormalizeCloudUrl("http://x.workers.dev") == "" && WhatsAppSettings.NormalizeCloudUrl("https://x\"y.dev") == "", "nuvem: só https e nome simples");
Check(WhatsAppSettings.NewToken().Length == 24, "nuvem: senha gerada");
var cloudCfg = new WhatsAppSettings { CloudUrl = "https://x.workers.dev", CloudToken = "SEGREDOSEGREDO1234", Number = "5582999999999" };
var cloudForm = OfflineRequestForm.Build(cloudCfg, cloudCfg.SendUrl);
Check(cloudForm.Contains("method=\"post\" action=\"https://x.workers.dev/enviar\"") && cloudForm.Contains("SEND='https://x.workers.dev/enviar'"), "nuvem: formulário envia ao serviço, com e sem JavaScript");
Check(!cloudForm.Contains("SEGREDO"), "nuvem: a senha nunca vai no formulário");
Check(OfflineRequestForm.Build(cloudCfg).Contains("method=\"get\""), "formulário sem nuvem continua indo ao WhatsApp");
var workerCode = CloudWorker.Build(cloudCfg);
Check(workerCode.Contains("env.PEDIDOS") && workerCode.Contains("ADMIN_TOKEN") && workerCode.Contains("const PAGE = \"") && !workerCode.Contains("SEGREDO"), "nuvem: código do serviço traz a página e não traz a senha");

var numbered = SongRequestStore.MessagesToJson("Conjunto: J\n1. 10.000 Razões - https://youtu.be/abcdefghijk\n2) Santo https://youtu.be/bbbbbbbbbbb\n- 40 dias https://youtu.be/ccccccccccc");
Check(numbered.Count == 1 && numbered[0].Contains("10.000 Raz") && numbered[0].Contains("\"Santo\"") && numbered[0].Contains("40 dias"), "pedido: tira só a numeração da lista, não números que fazem parte do nome");

// Intérprete e título da música a partir do título/canal do vídeo; limpeza de letra copiada.
var nameA = TrackTitleParser.Parse("Eliã Oliveira - Reconstrução (Clipe Oficial)", "Eliã Oliveira");
Check(nameA.Track == "Reconstrução" && nameA.Artist == "Eliã Oliveira" && nameA.Confident, "nomes: intérprete = canal");
var nameB = TrackTitleParser.Parse("Fernandinho - Santo (Ao Vivo)", "Som Gospel Playback");
Check(nameB.Track == "Santo" && nameB.Artist == "Fernandinho" && !nameB.Confident && nameB.PartA == "Fernandinho", "nomes: canal de playback não vira intérprete; ordem a confirmar");
var nameC = TrackTitleParser.Parse("Santo - Fernandinho", "Canal X", new[] { "Fernandinho" });
Check(nameC.Track == "Santo" && nameC.Artist == "Fernandinho" && nameC.Confident, "nomes: intérprete conhecido resolve a ordem invertida");
var nameD = TrackTitleParser.Parse("Grande é o Senhor (Legendado)", "Adhemar de Campos - Topic");
Check(nameD.Track == "Grande é o Senhor" && nameD.Artist == "Adhemar de Campos", "nomes: título único + canal Topic");
Check(TrackTitleParser.LooksUncorrected("Fernandinho - Santo (Ao Vivo)", "x") && !TrackTitleParser.LooksUncorrected("Rei dos Reis", "Aline - Rei dos Reis"), "nomes: só corrige o que ainda é o título inteiro");
Check(LyricsTextCleaner.Clean("[Refrão]\nC G Am\nSanto, santo\n\n\nSenhor (2x)\nCompositor: X\n© 2020").Replace("\r", "") == "Santo, santo\n\nSenhor", "letra: tira rótulos, cifras, créditos e marcas de repetição");
Check(!LyricsTextCleaner.LooksLikeLyrics("https://youtu.be/abcdefghijk") && LyricsTextCleaner.LooksLikeLyrics("Santo, santo, santo\nSenhor Deus todo-poderoso\nA terra e o céu cheios estão\nDa tua glória, Senhor"), "letra: link não parece letra");

// Rascunho de tempos, nomes com "tom abaixo"/feat. e busca tolerante por nomes.
var estimated = TapSyncPlanner.EstimateStarts(new List<List<string>>
{
    new() { new string('a', 40), new string('b', 40) },
    new() { new string('c', 40), new string('d', 40) },
    new() { new string('e', 80), new string('f', 80) }
}, 240);
Check(estimated.Count == 3 && Math.Abs(estimated[0] - 14.4) < 1e-9 && estimated[0] < estimated[1] && estimated[1] < estimated[2] && estimated[2] < 228, "estimativa: 1ª estrofe após 6% e estrofes crescentes dentro da música");
Check(TapSyncPlanner.EstimateStarts(new List<List<string>> { new() { "x" } }, 200, 30)[0] == 30, "estimativa: usa o instante informado como começo da 1ª estrofe");
Check(TrackTitleParser.Parse("Santo - Um Tom Abaixo", "Fernandinho").Track == "Santo" && TrackTitleParser.Parse("Santo - Dois Tons Acima", "Fernandinho").Track == "Santo", "nomes: tira \"um tom abaixo\" e \"dois tons acima\"");
Check(TrackTitleParser.Parse("Fernandinho - Santo feat. Aline Barros (Ao Vivo)", "Fernandinho").Track == "Santo", "nomes: feat. sai do título da música");
Check(TrackTitleParser.Parse("Rei dos Reis", "Hinos Cantados TV").Artist == "", "nomes: canal de hinos não vira intérprete");
var catalogItems = System.Text.Json.JsonDocument.Parse("[{\"trackName\":\"Reconstrução - Ao Vivo\",\"artistName\":\"Eliã Oliveira\",\"syncedLyrics\":\"[00:10.00] a\\n[00:20.00] b\"},{\"trackName\":\"Deus é fiel\",\"artistName\":\"Banda\",\"plainLyrics\":\"x\\ny\"}]")
    .RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
Check(LyricsPreviewService.PickByNames(catalogItems, "Reconstrução", "Eliã Oliveira").Availability == LyricsAvailability.Synced, "busca por nomes: aceita sufixo \"Ao Vivo\" do catálogo");
Check(LyricsPreviewService.PickByNames(catalogItems, "Eliã Oliveira", "Reconstrução").Availability == LyricsAvailability.Synced, "busca por nomes: campos trocados também acham");
var shortName = LyricsPreviewService.PickByNames(catalogItems, "Deus", "");
Check(shortName.Availability == LyricsAvailability.NotFound && shortName.CatalogResults == 2, "busca por nomes: \"Deus\" não casa com \"Deus é fiel\" e informa os resultados");

// Texto da letra pelo Vagalume.
const string lyricsBody = "Estátuas e cofres\\ne paredes pintadas\\nNinguém sabe o que aconteceu\\nÉ só uma criança\\nque quer ser feliz e não sabe\\nde onde vem a dor";
var vagalumeOk = VagalumeLyricsService.Parse("{\"type\":\"exact\",\"art\":{\"name\":\"Legião Urbana\"},\"mus\":[{\"name\":\"Pais e Filhos\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos");
Check(vagalumeOk.Found && vagalumeOk.Artist == "Legião Urbana" && vagalumeOk.Text.Contains("Estátuas e cofres"), "vagalume: resposta exata vira texto limpo");
Check(!VagalumeLyricsService.Parse("{\"type\":\"notfound\"}", "Santo").Found && VagalumeLyricsService.Parse("{\"type\":\"song_notfound\"}", "Santo").Message.Contains("não tem"), "vagalume: música inexistente");
Check(!VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Outra Coisa\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: música aproximada com outro nome é recusada");
Check(VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos - Ao Vivo\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: aceita o mesmo nome com sufixo");
Check(!VagalumeLyricsService.Parse("não é json", "x").Found && !VagalumeLyricsService.Parse("{\"type\":\"exact\",\"mus\":[{\"name\":\"X\",\"text\":\"curto\"}]}", "X").Found, "vagalume: resposta inválida ou texto curto");
Check(LyricsSourceSettings.SafeKey("abc-123_DEF ;'\"") == "abc-123_DEF", "vagalume: chave só com letras, números, - e _");


// Análise inicial da estrutura da letra: texto-fonte separado das ocorrências de execução.
var structuredLyrics = LyricsStructureAnalyzer.Analyze(
    "Estrofe 1\nQuando eu clamo, tu me ouves\nE me sustentas em amor\n\n[Coro]\nSanto, santo é o Senhor\nDigno de todo louvor\n\nEstrofe 2\nMesmo na noite eu cantarei\nTua promessa guardarei\n\n[Coro]\nSanto, santo é o Senhor\nDigno de todo louvor\n\nEstrofe 3\nTua luz me conduzirá\nE tua graça bastará\n\n[Coro 2x]\nSanto, santo é o Senhor\nDigno de todo louvor");
var chorusSection = structuredLyrics.Sections.Single(section => section.Kind == LyricsSectionKind.Chorus);
Check(structuredLyrics.ExecutionOrder.Count == 7, "estrutura: cria 3 estrofes + 2 entradas do coro + coro final 2x (7 ocorrências)");
Check(chorusSection.OccurrenceCount == 4, "estrutura: mesmo coro explícito aponta para quatro ocorrências");
Check(structuredLyrics.Sections.Count == 4, "estrutura: preserva três estrofes e um único bloco-fonte de coro");
Check(structuredLyrics.ExecutionOrder.Where(item => item.Kind == LyricsSectionKind.Chorus).Select(item => item.OccurrenceIndex).SequenceEqual(new[] { 1, 2, 3, 4 }),
    "estrutura: ocorrências do coro têm índices independentes");
Check(structuredLyrics.ExecutionOrder[0].Kind == LyricsSectionKind.Verse &&
      structuredLyrics.ExecutionOrder[1].Kind == LyricsSectionKind.Chorus &&
      structuredLyrics.ExecutionOrder[2].Kind == LyricsSectionKind.Verse &&
      structuredLyrics.ExecutionOrder[3].Kind == LyricsSectionKind.Chorus,
    "estrutura: mantém sequência estrofe-coro-estrofe-coro");
var inferredLyrics = LyricsStructureAnalyzer.Analyze(
    "Quando eu clamo tu me ouves\nE me sustentas em amor\n\nSanto santo é o Senhor\nDigno de todo louvor\n\nMesmo na noite eu cantarei\nTua promessa guardarei\n\nSanto, santo é o Senhor!\nDigno de todo louvor.");
Check(inferredLyrics.Sections.Count == 3, "estrutura: blocos repetidos compartilham um bloco-fonte");
Check(inferredLyrics.Sections.Count(section => section.Kind == LyricsSectionKind.Chorus) == 1,
    "estrutura: identifica bloco repetido sem rótulo como provável coro");
Check(inferredLyrics.ExecutionOrder.Count(item => item.Kind == LyricsSectionKind.Chorus) == 2,
    "estrutura: mantém duas ocorrências do coro repetido");
Check(inferredLyrics.Sections.Any(section => section.NeedsReview),
    "estrutura: partes únicas sem rótulo ficam sinalizadas para revisão, não são classificadas por palpite");
var plainVerse = LyricsStructureAnalyzer.Analyze("Uma parte sem rótulo\nOutra linha");
Check(plainVerse.ExecutionOrder.Count == 1 && plainVerse.ExecutionOrder[0].Kind == LyricsSectionKind.Unknown,
    "estrutura: não inventa que um bloco único é estrofe sem evidência");
// Regra de geração de cartões reproduzindo a letra da captura real do usuário.
var screenshotLyrics = string.Join("\n", new[]
{
    "E é por isso que eu Te Amo Cristo",
    "É por isso que Te amo Senhor",
    "Mudaste minha vida e meu coração",
    "E uma nova criatura eu sou",
    "",
    "Por isso Senhor eu Te louvo",
    "E por isso Eu te exaltarei",
    "Me deste amor, quando ninguém queria me amar",
    "",
    "Tornas-te meu pranto e o meu lamento em gozo",
    "Todos os meus sonhos se tornaram realidade",
    "",
    "Tu me olhaste, com olhar de amor e ternura",
    "Me deste amor quando ninguém queria me amar"
});
var screenshotAnalysis = LyricsStructureAnalyzer.Analyze(screenshotLyrics);
var screenshotCards = LyricsCardSequenceBuilder.Build(screenshotAnalysis, linesPerSlide: 3);
Check(screenshotAnalysis.Sections.Count == 4, "cards: exemplo da captura vira quatro blocos-fonte");
Check(screenshotAnalysis.ExecutionOrder.Count == 4, "cards: exemplo da captura mantém as quatro ocorrências na ordem");
Check(screenshotCards.Count == 5, "cards: exemplo da captura gera cinco cartões com limite de três linhas");
Check(screenshotCards[0].Text == string.Join(Environment.NewLine, new[]
{
    "E é por isso que eu Te Amo Cristo",
    "É por isso que Te amo Senhor",
    "Mudaste minha vida e meu coração"
}), "cards: primeiro cartão preserva texto e ordem da captura");
Check(screenshotCards.All(card => !string.IsNullOrWhiteSpace(card.Text)), "cards: nenhum cartão gerado fica vazio");
var firstSavedOccurrence = screenshotAnalysis.ExecutionOrder.Take(1).ToList();
var repairedSavedOrder = LyricsCardSequenceBuilder.Build(
    screenshotAnalysis, firstSavedOccurrence, savedExecutionOrderCount: 1, linesPerSlide: 3);
Check(repairedSavedOrder.Count == screenshotCards.Count,
    "cards: ordem salva parcial não oculta as seções que faltam");
var staleLineOrder = screenshotAnalysis.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
{
    SectionId = item.SectionId,
    Label = item.Label,
    Kind = item.Kind,
    OccurrenceIndex = item.OccurrenceIndex,
    SourceIndex = item.SourceIndex,
    LineOrder = new List<int> { 999 }
}).ToList();
var repairedLineOrder = LyricsCardSequenceBuilder.Build(
    screenshotAnalysis, staleLineOrder, savedExecutionOrderCount: 4, linesPerSlide: 3);
Check(repairedLineOrder.Count == screenshotCards.Count,
    "cards: índices salvos inválidos recuperam a divisão automática em slides");

var groupedCards = new List<(string Section, int Occurrence, string Slide)>
{
    ("verse", 1, "A-1"), ("verse", 1, "A-2"),
    ("chorus", 1, "B-1"), ("chorus", 1, "B-2"),
    ("bridge", 1, "C-1"), ("bridge", 1, "C-2")
};
var movedChorusUp = LyricsSequenceOperations.MoveOccurrence(groupedCards, 2, -1, item => item.Section, item => item.Occurrence);
Check(movedChorusUp && groupedCards.Select(item => item.Slide).SequenceEqual(new[] { "B-1", "B-2", "A-1", "A-2", "C-1", "C-2" }),
    "sequence: moving occurrence up moves all slides together and preserves internal order");
var movedChorusDown = LyricsSequenceOperations.MoveOccurrence(groupedCards, 0, 1, item => item.Section, item => item.Occurrence);
Check(movedChorusDown && groupedCards.Select(item => item.Slide).SequenceEqual(new[] { "A-1", "A-2", "B-1", "B-2", "C-1", "C-2" }),
    "sequence: moving occurrence down moves the entire group");
Check(!LyricsSequenceOperations.MoveOccurrence(groupedCards, 0, -1, item => item.Section, item => item.Occurrence) &&
      !LyricsSequenceOperations.MoveOccurrence(groupedCards, groupedCards.Count - 1, 1, item => item.Section, item => item.Occurrence),
    "sequence: cannot move first occurrence up or last occurrence down");

var explicitRepeat = LyricsStructureAnalyzer.Analyze("[Refrão 2x]\nCanta ao Senhor\nToda a terra");
Check(explicitRepeat.ExecutionOrder.Count == 2 &&
      explicitRepeat.ExecutionOrder.All(item => item.Kind == LyricsSectionKind.Chorus),
    "estrutura: interpreta indicação explícita de refrão duas vezes");
var accentedRepeat = LyricsStructureAnalyzer.Analyze(
    "[Refrão]\nGlória ao Rei\n\n[Refrão]\nGlória ao Rei");
Check(accentedRepeat.Sections.Count == 1 && accentedRepeat.Sections[0].OccurrenceCount == 2,
    "estrutura: rótulos e textos iguais reutilizam identidade de bloco");


// Arquivo permanente mantém estrutura musical e ocorrências após reabrir.
var archivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-structure-" + Guid.NewGuid().ToString("N") + ".json");
try
{
    var archiveAnalysis = LyricsStructureAnalyzer.Analyze(
        "[Estrofe 1]\nPrimeira parte\n\n[Coro]\nCanta ao Senhor\n\n[Estrofe 2]\nSegunda parte\n\n[Coro]\nCanta ao Senhor");
    var archiveVideo = new LibraryVideo
    {
        VideoId = "structure-test-video",
        Url = "https://youtu.be/structure-test",
        TrackName = "Música de teste",
        Artist = "Intérprete de teste",
        FullLyrics = "[Estrofe 1]\nPrimeira parte\n\n[Coro]\nCanta ao Senhor\n\n[Estrofe 2]\nSegunda parte\n\n[Coro]\nCanta ao Senhor",
        Sections = archiveAnalysis.Sections,
        ExecutionOrder = archiveAnalysis.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
        {
            SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
            OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
            LineOrder = item.Kind == LyricsSectionKind.Chorus && item.OccurrenceIndex == 1
                ? new List<int> { 0, 4 }
                : new List<int>()
        }).ToList()
    };
    new PermanentLyricsArchive(archivePath).Save(archiveVideo);
    var restored = new PermanentLyricsArchive(archivePath).Find("structure-test-video", archiveVideo.Url);
    Check(restored is not null && restored.Sections.Count == 3 && restored.ExecutionOrder.Count == 4,
        "arquivo permanente: recupera seções e ocorrências");
    Check(restored!.ExecutionOrder.Count(item => item.Kind == LyricsSectionKind.Chorus) == 2,
        "arquivo permanente: preserva duas entradas do coro");
    Check(restored.ExecutionOrder.First(item => item.Kind == LyricsSectionKind.Chorus && item.OccurrenceIndex == 1)
        .LineOrder.SequenceEqual(new[] { 0, 4 }),
        "arquivo permanente: preserva ordem personalizada dos slides");
}
finally
{
    if (File.Exists(archivePath)) File.Delete(archivePath);
    if (File.Exists(archivePath + ".bak")) File.Delete(archivePath + ".bak");
    if (File.Exists(archivePath + ".tmp")) File.Delete(archivePath + ".tmp");
}


 // Biblioteca offline: associação segura por ID ou por nome único e retomada do último ponto.
var offlineTestPath = Path.Combine(Path.GetTempPath(), "lyravoxen-offline-match-" + Guid.NewGuid().ToString("N") + ".mp3");
File.WriteAllBytes(offlineTestPath, new byte[] { 1, 2, 3, 4 });
try
{
    var offlineByName = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Trio R3 - Te ver (Play Back)", Title = "Trio R3 - Te ver (Play Back)", Artist = "",
        SavedAt = DateTime.Now, OfflineExpiresAt = DateTime.Now.AddDays(7), LastPlaybackPositionSeconds = 51
    };
    var onlineCurrent = new LibraryVideo
    {
        VideoId = "video-te-ver", TrackName = "Té Vêr", Title = "Trio R3 - Te ver (Play Back)", Artist = "Trio R3"
    };
    var nameMatch = OfflineLibraryMatcher.FindMatchingBackup(new[] { offlineByName }, onlineCurrent, DateTime.Now);
    Check(nameMatch is not null && !nameMatch.MatchedByVideoId && ReferenceEquals(nameMatch.Video, offlineByName),
        "failover: encontra arquivo importado pelo nome completo 'Intérprete - Música (Play Back)'");
    Check(OfflineLibraryMatcher.AreSameRecording(onlineCurrent, offlineByName),
        "biblioteca: reconhece gravação mesmo quando o arquivo guardou intérprete, título e sufixo Play Back juntos");
    Check(Math.Abs(OfflineLibraryMatcher.ResolveResumePosition(null, 51) - 51) < 0.001 &&
          Math.Abs(OfflineLibraryMatcher.ResolveResumePosition(23, 51) - 23) < 0.001,
        "retomada: posição explícita do failover prevalece e seleção manual usa a posição salva");

    var wrongArtist = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Outro Trio - Te Ver (Ao Vivo)", Artist = "",
        SavedAt = DateTime.Now
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { wrongArtist }, onlineCurrent, DateTime.Now) is null,
        "failover: não associa arquivo cujo nome completo indica intérprete diferente");

    var secondCopyPath = offlineTestPath + ".second.mp3";
    File.WriteAllBytes(secondCopyPath, new byte[] { 5, 6, 7 });
    try
    {
        var ambiguousOriginal = new LibraryVideo
        {
            IsOffline = true, LocalPath = offlineTestPath, TrackName = "Te Ver", Artist = ""
        };
        var duplicate = new LibraryVideo
        {
            IsOffline = true, LocalPath = secondCopyPath, TrackName = "Te Ver", Artist = "",
            SavedAt = DateTime.Now.AddMinutes(-1)
        };
        Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { ambiguousOriginal, duplicate }, onlineCurrent, DateTime.Now) is null,
            "failover: não escolhe arbitrariamente entre duas cópias do mesmo título sem intérprete");
    }
    finally { if (File.Exists(secondCopyPath)) File.Delete(secondCopyPath); }

    var expired = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Te Ver", Artist = "Trio R3",
        OfflineExpiresAt = DateTime.Now.AddMinutes(-1)
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { expired }, onlineCurrent, DateTime.Now) is null,
        "failover: ignora cópia offline expirada");
    var exactId = new LibraryVideo
    {
        VideoId = "video-te-ver", IsOffline = true, LocalPath = offlineTestPath,
        TrackName = "Título diferente", Artist = "Artista diferente", SavedAt = DateTime.Now.AddDays(-1)
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { offlineByName, exactId }, onlineCurrent, DateTime.Now)?.MatchedByVideoId == true,
        "failover: ID exato tem prioridade sobre correspondência de título");

    var differentRecording = new LibraryVideo
    {
        VideoId = "VIDEO-te-ver", IsOffline = true, LocalPath = offlineTestPath,
        TrackName = onlineCurrent.TrackName, Title = onlineCurrent.Title,
        Artist = onlineCurrent.Artist, LastPlaybackPositionSeconds = 77
    };
    Check(!OfflineLibraryMatcher.AreSameRecording(onlineCurrent, differentRecording),
        "identidade: mesmo título e intérprete não substituem IDs explícitos distintos");
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { differentRecording }, onlineCurrent, DateTime.Now) is null,
        "failover: recusa gravação com ID conflitante mesmo com metadados iguais");
    Check(ReferenceEquals(OfflineLibraryMatcher.FindMatchingBackup(new[] { differentRecording, offlineByName },
        onlineCurrent, DateTime.Now)?.Video, offlineByName),
        "failover: ainda permite cópia única sem ID quando o ID conflitante é excluído");
    var identitySource = new LibraryVideo
    {
        VideoId = onlineCurrent.VideoId, IsOffline = true, LocalPath = offlineTestPath,
        TrackName = onlineCurrent.TrackName, Artist = onlineCurrent.Artist,
        LastPlaybackPositionSeconds = 15
    };
    var identitySaveCount = 0;
    Check(OfflineLibraryMatcher.TryPersistPlaybackPosition(new[] { identitySource, differentRecording },
        identitySource, 22, DateTime.Now, () => { identitySaveCount++; return true; }) &&
        identitySource.LastPlaybackPositionSeconds == 22 &&
        differentRecording.LastPlaybackPositionSeconds == 77 && identitySaveCount == 1,
        "posição: caminhos iguais não autorizam escrever em outro ID explícito");

    // Use the same object for the player and library to reproduce lost writes.
    var positionCurrent = new LibraryVideo { VideoId = "position-test", LastPlaybackPositionSeconds = 12 };
    var positionDuplicate = new LibraryVideo { VideoId = "position-test", LastPlaybackPositionSeconds = 14 };
    var positionOther = new LibraryVideo { VideoId = "position-other", LastPlaybackPositionSeconds = 99 };
    var positionItems = new[] { positionCurrent, positionDuplicate, positionOther };
    var positionSaveCalls = 0;
    Check(!OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, 25, DateTime.Now, () =>
    {
        positionSaveCalls++;
        Check(positionCurrent.LastPlaybackPositionSeconds == 25 && positionDuplicate.LastPlaybackPositionSeconds == 25,
            "posição: tentativa de gravação contém todos os registros correspondentes");
        return false;
    }) && positionCurrent.LastPlaybackPositionSeconds == 12 && positionDuplicate.LastPlaybackPositionSeconds == 14 &&
        positionOther.LastPlaybackPositionSeconds == 99 && positionSaveCalls == 1,
        "posição: falha de gravação restaura os mesmos objetos e preserva outra música");
    Check(OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, 25, DateTime.Now, () =>
    { positionSaveCalls++; return true; }) && positionCurrent.LastPlaybackPositionSeconds == 25 &&
        positionDuplicate.LastPlaybackPositionSeconds == 25 && positionSaveCalls == 2,
        "posição: retry do mesmo segundo grava de verdade depois da falha");
    Check(OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, 25, DateTime.Now, () =>
    { positionSaveCalls++; return true; }) && positionSaveCalls == 2,
        "posição: ponto já persistido não exige gravação redundante");
    var positionDetached = new LibraryVideo { VideoId = "position-test", LastPlaybackPositionSeconds = 25 };
    Check(!OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionDetached, 42, DateTime.Now, () => false) &&
        positionDetached.LastPlaybackPositionSeconds == 25 && positionCurrent.LastPlaybackPositionSeconds == 25,
        "posição: snapshot separado também não avança em falha");
    Check(OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionDetached, 42, DateTime.Now, () => true) &&
        positionDetached.LastPlaybackPositionSeconds == 42 && positionCurrent.LastPlaybackPositionSeconds == 42 &&
        positionDuplicate.LastPlaybackPositionSeconds == 42 && positionOther.LastPlaybackPositionSeconds == 99,
        "posição: snapshot separado só avança após sucesso");
    positionCurrent.LastPlaybackPositionSeconds = 0.05;
    positionDuplicate.LastPlaybackPositionSeconds = 0.05;
    Check(OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, 0, DateTime.Now, () => true) &&
        positionCurrent.LastPlaybackPositionSeconds == 0 && positionDuplicate.LastPlaybackPositionSeconds == 0,
        "posição: reinício em zero não perde persistência pela tolerância");
    var positionThrew = false;
    try
    {
        OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, 10, DateTime.Now,
            () => throw new InvalidOperationException("fixture: disk failure"));
    }
    catch (InvalidOperationException) { positionThrew = true; }
    Check(positionThrew && positionCurrent.LastPlaybackPositionSeconds == 0 && positionDuplicate.LastPlaybackPositionSeconds == 0,
        "posição: exceção do callback também restaura o snapshot");
    Check(!OfflineLibraryMatcher.TryPersistPlaybackPosition(positionItems, positionCurrent, double.NaN, DateTime.Now,
        () => throw new Exception("invalid input must not save")),
        "posição: tempo inválido não toca o disco");
}
finally { if (File.Exists(offlineTestPath)) File.Delete(offlineTestPath); }


 // Editor draft must be independent of the saved library until explicit CommitTo.
var draftSource = new LibraryVideo
{
    TrackName = "Canção original",
    Composer = "Autor original",
    CopyrightNotice = "© 2026 Editora Teste",
    CcliSongNumber = "987654",
    Artist = "Intérprete original",
    FullLyrics = "Verso original\nCoro original",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 10, Text = "Verso original", SectionId = "v1", OccurrenceIndex = 1, SourceLineIndex = 0, IsManual = true }
    },
    Sections = new List<LyricsSectionBlock>
    {
        new() { SectionId = "v1", Label = "Verso", Kind = LyricsSectionKind.Verse, Lines = new List<string> { "Verso original" }, OccurrenceCount = 1 }
    },
    ExecutionOrder = new List<LyricsExecutionOccurrence>
    {
        new() { SectionId = "v1", Label = "Verso", Kind = LyricsSectionKind.Verse, OccurrenceIndex = 1, SourceIndex = 0, LineOrder = new List<int> { 0 } }
    },
    TimelineAdjustments = new List<LyricsTimelineAdjustment>
    {
        new() { SectionId = "v1", OccurrenceIndex = 1, SourceLineIndex = 0, AnchorOrderIndex = 0, DeltaSeconds = 0.25 }
    }
};
var editorDraft = LyricsEditorDraft.From(draftSource);
editorDraft.TrackName = "Título editado";
editorDraft.Composer = "Compositor editado";
editorDraft.CopyrightNotice = "© 2026 Editora Revisada";
editorDraft.CcliSongNumber = "654321";
editorDraft.Artist = "Artista editado";
editorDraft.FullLyrics = "Letra em revisão";
editorDraft.Cues[0].Seconds = 11;
editorDraft.Cues[0].Text = "Frase em revisão";
editorDraft.Sections[0].Lines[0] = "Verso em revisão";
editorDraft.ExecutionOrder[0].LineOrder[0] = 5;
editorDraft.TimelineAdjustments[0].DeltaSeconds = 1.0;
Check(draftSource.TrackName == "Canção original" &&
      draftSource.Composer == "Autor original" &&
      draftSource.CopyrightNotice == "© 2026 Editora Teste" &&
      draftSource.CcliSongNumber == "987654" &&
      draftSource.Artist == "Intérprete original" &&
      draftSource.FullLyrics == "Verso original\nCoro original" &&
      Math.Abs(draftSource.Cues[0].Seconds - 10) < 0.001 &&
      draftSource.Cues[0].Text == "Verso original" &&
      draftSource.Sections[0].Lines[0] == "Verso original" &&
      draftSource.ExecutionOrder[0].LineOrder[0] == 0 &&
      Math.Abs(draftSource.TimelineAdjustments[0].DeltaSeconds - 0.25) < 0.001,
    "editor draft: edits to metadata/text/cues/sections/order/adjustments do not mutate saved LibraryVideo before Save");
var savedDraftTarget = new LibraryVideo { VideoId = "draft-target", Url = "https://www.youtube.com/watch?v=draft-target", Title = "Título original do vídeo" };
editorDraft.CommitTo(savedDraftTarget);
Check(savedDraftTarget.TrackName == "Título editado" &&
      savedDraftTarget.Composer == "Compositor editado" &&
      savedDraftTarget.CopyrightNotice == "© 2026 Editora Revisada" &&
      savedDraftTarget.CcliSongNumber == "654321" &&
      savedDraftTarget.Artist == "Artista editado" &&
      savedDraftTarget.FullLyrics == "Letra em revisão" &&
      Math.Abs(savedDraftTarget.Cues[0].Seconds - 11) < 0.001 &&
      savedDraftTarget.Cues[0].Text == "Frase em revisão" &&
      savedDraftTarget.Sections[0].Lines[0] == "Verso em revisão" &&
      savedDraftTarget.ExecutionOrder[0].LineOrder[0] == 5 &&
      Math.Abs(savedDraftTarget.TimelineAdjustments[0].DeltaSeconds - 1.0) < 0.001,
    "editor draft: explicit CommitTo writes the full editor snapshot");
// Simulated failed library write: restore the same objects, not replacements.
{
    var rollbackRecord = new LibraryVideo { VideoId = "rollback-fixture", Title = "old", FullLyrics = "old", LyricsRevision = "rev-old",
        Cues = new() { new() { Seconds = 2, Text = "old" } } };
    var rollbackDuplicate = new LibraryVideo { VideoId = "rollback-fixture", Title = "second", LyricsRevision = "rev-second" };
    var unrelatedRecord = new LibraryVideo { VideoId = "other-fixture", TrackName = "unrelated" };
    var rollbackFolder = new LibraryFolder { Videos = new() { rollbackRecord, rollbackDuplicate, unrelatedRecord } };
    var rollbackFolders = new List<LibraryFolder> { rollbackFolder };
    var originalArchiveIntent = new LyricsArchiveWriteIntent("original-destination", "before", "after");
    rollbackRecord.PendingLyricsArchive = originalArchiveIntent;
    var rollbackState = new LyricsSaveRollback(rollbackFolders, rollbackRecord);
    editorDraft.CommitTo(rollbackRecord);
    rollbackRecord.LyricsRevision = "rev-new";
    rollbackRecord.PendingLyricsArchive = new LyricsArchiveWriteIntent("other-destination", "old", "new");
    rollbackDuplicate.Title = "changed";
    rollbackDuplicate.LyricsRevision = "rev-new";
    unrelatedRecord.TrackName = "independent";
    rollbackFolder.Videos.Add(new LibraryVideo());
    rollbackFolders.Add(new LibraryFolder());
    rollbackState.Restore(rollbackFolders);
    Check(rollbackFolders.Count == 1 && ReferenceEquals(rollbackFolders[0], rollbackFolder) &&
          rollbackFolder.Videos.Count == 3 && ReferenceEquals(rollbackFolder.Videos[0], rollbackRecord) &&
          rollbackRecord.FullLyrics == "old" && rollbackRecord.Cues[0].Seconds == 2 &&
          rollbackRecord.LyricsRevision == "rev-old" && rollbackRecord.PendingLyricsArchive == originalArchiveIntent &&
          rollbackDuplicate.Title == "second" &&
          rollbackDuplicate.LyricsRevision == "rev-second" && unrelatedRecord.TrackName == "independent",
        "editor rollback restores original saved records and folder membership without replacing unrelated recordings");
}
var draftArchivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-editor-roundtrip-" + Guid.NewGuid().ToString("N") + ".json");
try
{
    var draftArchive = new PermanentLyricsArchive(draftArchivePath);
    draftArchive.Save(savedDraftTarget);
    var restoredDraft = new PermanentLyricsArchive(draftArchivePath).Find("draft-target", savedDraftTarget.Url);
    Check(restoredDraft is not null &&
          restoredDraft.TrackName == "Título editado" &&
          restoredDraft.Artist == "Artista editado" &&
          restoredDraft.Composer == "Compositor editado" &&
          restoredDraft.CopyrightNotice == "© 2026 Editora Revisada" &&
          restoredDraft.CcliSongNumber == "654321" &&
          restoredDraft.Title == "Título original do vídeo" &&
          restoredDraft.FullLyrics == "Letra em revisão",
        "editor: salvamento e reabertura preservam título, intérprete, compositor, direitos e letra digitados");
    Check(restoredDraft!.Cues.Count == 1 &&
          Math.Abs(restoredDraft.Cues[0].Seconds - 11) < 0.001 &&
          restoredDraft.Cues[0].Text == "Frase em revisão" &&
          restoredDraft.Cues[0].IsManual &&
          restoredDraft.Sections[0].Lines[0] == "Verso em revisão" &&
          restoredDraft.ExecutionOrder[0].LineOrder.SequenceEqual(new[] { 5 }) &&
          Math.Abs(restoredDraft.TimelineAdjustments[0].DeltaSeconds - 1.0) < 0.001,
        "editor: reabertura restaura cues, seções, ordem e ajustes de tempo");
    Check(draftArchive.Find("different-video", savedDraftTarget.Url) is null,
        "editor: sincronização não é herdada por outra gravação mesmo com URL informada");
}
finally
{
    if (File.Exists(draftArchivePath)) File.Delete(draftArchivePath);
    if (File.Exists(draftArchivePath + ".bak")) File.Delete(draftArchivePath + ".bak");
    if (File.Exists(draftArchivePath + ".tmp")) File.Delete(draftArchivePath + ".tmp");
}

editorDraft.Cues[0].Seconds = 12;
editorDraft.Sections[0].Lines[0] = "Rascunho posterior";
Check(Math.Abs(savedDraftTarget.Cues[0].Seconds - 11) < 0.001 &&
      savedDraftTarget.Sections[0].Lines[0] == "Verso em revisão",
    "editor draft: committed LibraryVideo remains independent from subsequent draft edits");

Check(LyricsNavigation.WrapIndex(2, 1, 3) == 0, "lyrics navigation: next from last block wraps to first");
Check(LyricsNavigation.WrapIndex(0, -1, 3) == 2, "lyrics navigation: previous from first block wraps to last");
Check(LyricsNavigation.WrapIndex(-1, 1, 3) == 0, "lyrics navigation: forward with no selection starts at first");
Check(LyricsNavigation.WrapIndex(-1, -1, 3) == 2, "lyrics navigation: backward with no selection starts at last");
Check(LyricsNavigation.WrapIndex(0, 1, 0) == -1, "lyrics navigation: empty list has no selected index");

var healthStart = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
var playerHealth = new YouTubePlaybackHealthMonitor();
playerHealth.Observe(1, 0.0, healthStart);
playerHealth.Observe(3, 0.0, healthStart.AddSeconds(1));
Check(!playerHealth.IsStalled(healthStart.AddSeconds(3)), "player health: two seconds of buffering is ignored");
Check(playerHealth.IsStalled(healthStart.AddSeconds(4)), "player health: buffering of three seconds triggers faster failover");
playerHealth.Observe(1, 0.5, healthStart.AddSeconds(5));
Check(!playerHealth.IsStalled(healthStart.AddSeconds(9)), "player health: resumed progress clears buffering stall");
Check(playerHealth.IsStalled(healthStart.AddSeconds(10)), "player health: unchanged position triggers failover after five seconds");
playerHealth.Observe(2, 0.5, healthStart.AddSeconds(11));
Check(!playerHealth.IsStalled(healthStart.AddDays(1)), "player health: paused playback is never classified as stalled");


var openLyricsExample = """
<song xmlns="http://openlyrics.info/namespace/2009/song" version="0.9">
  <properties>
    <titles><title>Canção de teste</title></titles>
    <comments><comment>Intérprete: Grupo de Louvor</comment></comments>
    <verseOrder>v1 c v1 c</verseOrder>
  </properties>
  <lyrics>
    <verse name="v1"><lines>Primeira linha<br/>Segunda linha</lines></verse>
    <verse name="c"><lines>Refrão um<br/>Refrão dois</lines></verse>
  </lyrics>
</song>
""";
var importedOpenLyrics = LyricsInterchangeService.ImportOpenLyrics(openLyricsExample);
Check(importedOpenLyrics.Title == "Canção de teste" &&
      importedOpenLyrics.Artist == "Grupo de Louvor" &&
      importedOpenLyrics.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      importedOpenLyrics.FullLyrics.Split("Refrão um", StringSplitOptions.None).Length - 1 == 2,
    "OpenLyrics: importa título, intérprete e ordem com refrão repetido");
var exportedOpenLyrics = LyricsInterchangeService.ExportOpenLyrics("Canção de teste", "Autor da letra", "Grupo de Louvor",
    "[Verso 1]\nPrimeira linha\nSegunda linha\n\n[Coro]\nRefrão um\nRefrão dois\n\n[Verso 1]\nPrimeira linha\nSegunda linha\n\n[Coro]\nRefrão um\nRefrão dois");
var roundTripOpenLyrics = LyricsInterchangeService.ImportOpenLyrics(exportedOpenLyrics);
Check(roundTripOpenLyrics.FullLyrics.Split("Refrão um", StringSplitOptions.None).Length - 1 == 2 &&
      roundTripOpenLyrics.FullLyrics.Contains("Segunda linha", StringComparison.Ordinal),
    "OpenLyrics: exportação e reimportação preservam linhas e repetições");
var sequenceSource = """
[Verso 1]
Linha um
Linha dois
Linha três
Linha quatro

[Coro]
Refrão da canção
Resposta do povo
""";
var sequenceAnalysis = LyricsStructureAnalyzer.Analyze(sequenceSource);
var customOrder = sequenceAnalysis.ExecutionOrder.AsEnumerable().Reverse().ToList();
var customOpenLyrics = LyricsInterchangeService.ExportOpenLyrics(
    "Ordem alterada", "Autor", "Intérprete", sequenceSource, customOrder);
var customOpenLyricsImport = LyricsInterchangeService.ImportOpenLyrics(customOpenLyrics);
Check(customOpenLyricsImport.FullLyrics.IndexOf("[Coro]", StringComparison.Ordinal) <
      customOpenLyricsImport.FullLyrics.IndexOf("[Verso 1]", StringComparison.Ordinal),
    "OpenLyrics: exporta ordem personalizada de blocos, não apenas a ordem original do texto");

var verseSection = sequenceAnalysis.Sections.First(section => section.Kind == LyricsSectionKind.Verse);
var reorderedVerse = new LyricsExecutionOccurrence
{
    SectionId = verseSection.SectionId,
    Label = verseSection.Label,
    Kind = verseSection.Kind,
    OccurrenceIndex = 1,
    SourceIndex = verseSection.SourceIndex,
    LineOrder = new List<int> { 2, 0 }
};
var reorderedVerseXml = LyricsInterchangeService.ExportOpenLyrics(
    "Cartões reordenados", "Autor", "Intérprete", sequenceSource, new[] { reorderedVerse });
var reorderedVerseImport = LyricsInterchangeService.ImportOpenLyrics(reorderedVerseXml);
Check(reorderedVerseImport.FullLyrics.IndexOf("Linha três", StringComparison.Ordinal) <
      reorderedVerseImport.FullLyrics.IndexOf("Linha um", StringComparison.Ordinal),
    "OpenLyrics: preserva a ordem visual personalizada dos cartões da mesma estrofe");

var importedLrc = LyricsInterchangeService.ImportLrc("[ti:Louvor]\n[ar:Grupo]\n[00:01.25]Primeira frase\n[00:03.50]Segunda frase");
Check(importedLrc.Title == "Louvor" && importedLrc.Artist == "Grupo" &&
      importedLrc.Cues.Count == 2 && Math.Abs(importedLrc.Cues[0].Seconds - 1.25) < 0.001,
    "LRC: importa metadados e tempos decimais");
var exportedLrc = LyricsInterchangeService.ExportLrc(importedLrc.Cues);
var lrcRoundTrip = LyricsInterchangeService.ImportLrc(exportedLrc);
Check(lrcRoundTrip.Cues.Count == 2 && lrcRoundTrip.Cues[1].Text == "Segunda frase" &&
      Math.Abs(lrcRoundTrip.Cues[1].Seconds - 3.5) < 0.001,
    "LRC: exportação e reimportação preservam frases e tempos");
Check(LyricsInterchangeService.Import("letra.txt", " linha 1 \n\n linha 2 ").FullLyrics ==
      "linha 1" + Environment.NewLine + "" + Environment.NewLine + "linha 2",
    "TXT: normaliza texto sem apagar separação de estrofes");


Check(roundTripOpenLyrics.Composer == "Autor da letra" &&
      roundTripOpenLyrics.Artist == "Grupo de Louvor",
    "OpenLyrics: exportação conserva autor da letra e intérprete em campos separados");

var openSongExample = """
<song>
  <title>Hino OpenSong</title>
  <author>Autor do hino</author>
  <lyrics><![CDATA[[V1]
 Primeira estrofe
 Segunda linha
[C]
 Refrão principal
 Outra linha
]]></lyrics>
</song>
""";
var importedOpenSong = LyricsInterchangeService.ImportOpenSong(openSongExample);
Check(importedOpenSong.Title == "Hino OpenSong" &&
      importedOpenSong.Composer == "Autor do hino" &&
      importedOpenSong.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      importedOpenSong.FullLyrics.Contains("[Coro]", StringComparison.Ordinal),
    "OpenSong: importa títulos, autoria e seções");

var numberedOpenSong = LyricsInterchangeService.ImportOpenSong("""
<song>
  <title>Marcadores numerados</title>
  <author>Autoria</author>
  <lyrics><![CDATA[[V2]
Verso dois
[C1]
Coro um
[B1]
Ponte um
[P1]
Pré-refrão um
[I1]
Introdução um
[T1]
Final um
]]></lyrics>
</song>
""");
Check(numberedOpenSong.FullLyrics.Contains("[Verso 2]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Coro 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Ponte 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Pré-refrão 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Introdução 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Final 1]", StringComparison.Ordinal),
    "OpenSong: normaliza códigos de seção com número");

var importedSrt = LyricsInterchangeService.ImportSrt("""
1
00:00:01,250 --> 00:00:03,000
Primeira frase

2
00:00:03,500 --> 00:00:05,000
Segunda frase
""");
Check(importedSrt.Cues.Count == 2 &&
      Math.Abs(importedSrt.Cues[0].Seconds - 1.25) < 0.001 &&
      importedSrt.Cues[1].Text == "Segunda frase",
    "SRT: importa tempos e texto");
var srtAgain = LyricsInterchangeService.ImportSrt(LyricsInterchangeService.ExportSrt(importedSrt.Cues));
Check(srtAgain.Cues.Count == 2 && srtAgain.Cues[0].Text == "Primeira frase",
    "SRT: exportação e reimportação preservam frases");


var ccliUsrSample = """
[File]
Type=SongSelect Import File
Version=3.0
[S A2672885]
Title=Canção CCLI de Teste
Author=LeBlanc, Lenny | Baloche, Paul
Copyright=1999 Editora Teste | Publicadora Exemplo
Admin=Editora Teste
Themes=Adoração/tLouvor
Keys=A
Fields=Vers 1/tChorus 1/tBridge 1
Words=Primeira linha/nSegunda linha/tCoro começa aqui | coro continua/tPonte da canção
""";
var ccliUsr = LyricsInterchangeService.Import("canção.usr", ccliUsrSample);
Check(ccliUsr.Title == "Canção CCLI de Teste" &&
      ccliUsr.Composer.Contains("LeBlanc", StringComparison.Ordinal) &&
      ccliUsr.CcliSongNumber == "2672885" &&
      ccliUsr.CopyrightNotice.Contains("Editora Teste", StringComparison.Ordinal),
    "CCLI USR: importa título, autores, número da música e copyright");
Check(ccliUsr.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("[Ponte]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("Segunda linha", StringComparison.Ordinal),
    "CCLI USR: preserva blocos e linhas codificadas");

var ccliTxtSample = """
Amazing Grace

Verse 1
Amazing grace, how sweet the sound
That saved a wretch like me.

Chorus 1
My chains are gone, I've been set free
My God, my Savior has ransomed me.

CCLI Number: 1234567
© 1779 John Newton
John Newton | Traditional
For use solely with the SongSelect Terms of Use.
All rights Reserved. www.ccli.com
CCLI License No. 123456
""";
var ccliTxt = LyricsInterchangeService.Import("amazing-grace.txt", ccliTxtSample);
Check(ccliTxt.Title == "Amazing Grace" &&
      ccliTxt.CcliSongNumber == "1234567" &&
      ccliTxt.CopyrightNotice.StartsWith("©", StringComparison.Ordinal) &&
      ccliTxt.Composer.Contains("John Newton", StringComparison.Ordinal),
    "CCLI TXT: recupera título, número, copyright e autores");
Check(ccliTxt.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      ccliTxt.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      ccliTxt.FullLyrics.Contains("ransomed me", StringComparison.Ordinal),
    "CCLI TXT: importa letras com seções sem incluir o rodapé de licença na letra");

var ccliBin = LyricsInterchangeService.Import("download.bin", ccliUsrSample);
Check(ccliBin.CcliSongNumber == "2672885" && ccliBin.Title == ccliUsr.Title,
    "CCLI BIN: aceita o formato binário-textual usado por algumas versões do SongSelect");

var publicDomainJson = """
[
  {"title":"Amazing Grace","author":"John Newton","year":"1779","category":"Gospel hymns","lyrics":"Amazing grace, how sweet the sound\\nThat saved a wretch like me."},
  {"title":"Other Hymn","author":"Unknown","year":"1900","category":"Folk songs","lyrics":"A different hymn text."}
]
""";
var publicDomainImport = LyricsInterchangeService.Import("lyrics_data.json", publicDomainJson, "Amazing Grace");
Check(publicDomainImport.Title == "Amazing Grace" &&
      publicDomainImport.Artist == "John Newton" &&
      publicDomainImport.FullLyrics.Contains("saved a wretch", StringComparison.Ordinal),
    "Public Domain JSON: selects the current title and keeps author separate from composer");
var cc0Import = LyricsInterchangeService.ImportPublicDomainJson(
    """{"songs":[{"title":"CC0 Gospel","author":"Community","lyrics":"Original CC0 text."}]}""",
    "CC0 Gospel");
Check(cc0Import.Title == "CC0 Gospel" && cc0Import.Artist == "Community",
    "Public Domain JSON: supports object roots containing a songs array");
var ambiguousCatalogRejected = false;
try { LyricsInterchangeService.Import("lyrics_data.json", publicDomainJson, "Unknown Song"); }
catch (InvalidDataException) { ambiguousCatalogRejected = true; }
Check(ambiguousCatalogRejected, "Public Domain JSON: refuses unrelated title instead of importing a random song");

{
    var folder = Path.Combine(Path.GetTempPath(), "lyravoxen-exact-archive-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(folder);
    try
    {
        var path = Path.Combine(folder, "archive.json");
        var first = new LibraryVideo { VideoId = "CaseA", FullLyrics = "Synthetic first" };
        var second = new LibraryVideo { VideoId = "casea", FullLyrics = "Synthetic second" };
        var archive = new PermanentLyricsArchive(path);
        archive.Save(first);
        archive.Save(second);
        var reopened = new PermanentLyricsArchive(path);
        Check(reopened.Find("CaseA", "")?.FullLyrics == first.FullLyrics &&
              reopened.Find("casea", "")?.FullLyrics == second.FullLyrics &&
              reopened.Find("CASEA", "") is null,
            "permanent archive: case-sensitive recording IDs do not collide, including restart");
        var reviewedOriginal = reopened.Find("CaseA", "")!;
        var reviewedReplacement = reopened.Find("CaseA", "")!;
        reviewedReplacement.LyricsRevision = "reviewed-revision";
        reviewedReplacement.Cues.Add(new LyricCue { Text = "Synthetic first", Seconds = 4, NeedsReview = true });
        Check(reopened.TryReplaceUnchanged(reviewedOriginal, reviewedReplacement) &&
            new PermanentLyricsArchive(path).Find("CaseA", "")?.LyricsRevision == "reviewed-revision",
            "permanent archive compare-and-swap persists only the expected original revision");
        Check(!reopened.TryReplaceUnchanged(reviewedOriginal, reviewedReplacement) &&
            reopened.Find("casea", "")?.FullLyrics == second.FullLyrics,
            "permanent archive compare-and-swap rejects stale record and preserves other identity");
        // Simulate a committed library intent followed by restart before archive write.
        var pendingRecord = reopened.Find("CaseA", "")!;
        pendingRecord.LyricsRevision = "pending-revision";
        pendingRecord.Cues[0].Seconds = 5;
        var archiveIntent = reopened.PreparePendingWrite(pendingRecord)!;
        pendingRecord.PendingLyricsArchive = archiveIntent;
        var committedLibraryRecord = System.Text.Json.JsonSerializer.Deserialize<LibraryVideo>(
            System.Text.Json.JsonSerializer.Serialize(pendingRecord))!;
        var afterCrash = new PermanentLyricsArchive(path);
        Check(afterCrash.TryCompletePendingWrite(committedLibraryRecord, committedLibraryRecord.PendingLyricsArchive!) &&
              new PermanentLyricsArchive(path).Find("CaseA", "")?.Cues[0].Seconds == 5,
            "archive intent: recovery after restart persists only committed exact revision");
        Check(afterCrash.TryCompletePendingWrite(committedLibraryRecord, archiveIntent),
            "archive intent: replay after completed write is idempotent");
        committedLibraryRecord.Cues[0].Seconds = 7;
        Check(!afterCrash.TryCompletePendingWrite(committedLibraryRecord, archiveIntent),
            "archive intent: modified target revision is rejected");
        committedLibraryRecord.Cues[0].Seconds = 5;
        var differentArchive = new PermanentLyricsArchive(Path.Combine(folder, "different.json"));
        Check(!differentArchive.TryCompletePendingWrite(committedLibraryRecord, archiveIntent),
            "archive intent: changing storage destination never replays an old intent");
        var conflictRecord = afterCrash.Find("CaseA", "")!;
        conflictRecord.LyricsRevision = "conflicting-pending";
        var conflictIntent = afterCrash.PreparePendingWrite(conflictRecord)!;
        var externalArchive = new PermanentLyricsArchive(path);
        var externalRevision = externalArchive.Find("CaseA", "")!;
        externalRevision.LyricsRevision = "newer-external-revision";
        externalArchive.Save(externalRevision);
        Check(!afterCrash.TryCompletePendingWrite(conflictRecord, conflictIntent) &&
              new PermanentLyricsArchive(path).Find("CaseA", "")?.LyricsRevision == "newer-external-revision",
            "archive intent: never overwrites a divergent revision on disk");
        pendingRecord.IsOffline = true;
        Check(afterCrash.PreparePendingWrite(pendingRecord) is null,
            "archive intent: offline metadata identity is not eligible for automatic replay");
        var legacy = Path.Combine(folder, "legacy.json");
        File.WriteAllText(legacy, System.Text.Json.JsonSerializer.Serialize(
            new Dictionary<string, LibraryVideo> { ["youtube:CaseA"] = second }));
        var recovered = new PermanentLyricsArchive(legacy);
        Check(recovered.Find("CaseA", "") is null && recovered.Find("casea", "")?.FullLyrics == second.FullLyrics,
            "permanent archive: legacy mismatched key never returns another recording");
        recovered.Save(first);
        Check(new PermanentLyricsArchive(legacy).AllVideos.Count == 2 && File.Exists(legacy + ".bak"),
            "permanent archive: safe reindex preserves both distinct records and original backup");
        var broken = Path.Combine(folder, "broken.json");
        File.WriteAllText(broken, "{broken");
        var protectedArchive = new PermanentLyricsArchive(broken);
        var refused = false;
        try { protectedArchive.Save(first); } catch (InvalidOperationException) { refused = true; }
        Check(refused && File.ReadAllText(broken) == "{broken", "permanent archive: corrupt source never overwritten");
        var badTarget = Path.Combine(folder, "directory-target");
        Directory.CreateDirectory(badTarget);
        var cannotPersist = new PermanentLyricsArchive(badTarget);
        var failed = false;
        try { cannotPersist.Save(first); } catch (IOException) { failed = true; } catch (UnauthorizedAccessException) { failed = true; }
        Check(failed && cannotPersist.AllVideos.Count == 0, "permanent archive: failed write does not publish unpersisted in-memory record");

        first.Cues.Add(new LyricCue { Seconds = 2, Text = "Synthetic first", IsManual = true });
        var incoming = new LibraryVideo { VideoId = first.VideoId, Cues = new()
            { new LyricCue { Seconds = 6, Text = "Synthetic candidate", NeedsReview = true } } };
        Check(LyricsCloudSyncService.ShouldPreserveLocalTiming(first, incoming) &&
              !LyricsCloudSyncService.ShouldPreserveLocalTiming(second, incoming),
            "cloud lyrics: provisional same-recording revision cannot replace eligible local timings");
        var conflict = new LyricsCloudSyncItem { VideoId = first.VideoId, Revision = "synthetic-conflict",
            FullLyrics = "Synthetic conflict" };
        var conflictPath = LyricsCloudSyncService.PreserveProtectedConflict(folder, conflict, "synthetic");
        var again = LyricsCloudSyncService.PreserveProtectedConflict(folder, conflict, "synthetic");
        Check(conflictPath == again && File.Exists(conflictPath) && File.ReadAllText(conflictPath).Contains("synthetic-conflict"),
            "cloud lyrics: conflict is durably preserved with stable key before cursor advances");
    }
    finally { Directory.Delete(folder, recursive: true); }
}

var syncLocal = new LibraryVideo
{
    VideoId = "video-sync-test",
    LyricsRevision = "revision-a",
    LyricsModifiedAtUtc = new DateTime(2026, 11, 28, 20, 0, 0, DateTimeKind.Utc),
    LyricsModifiedByDevice = "device-a"
};
var syncOlder = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-old", DeviceId = "device-z",
    ModifiedAtUtc = "2026-11-28T19:59:59Z"
};
var syncNewer = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-b", DeviceId = "device-b",
    ModifiedAtUtc = "2026-11-28T20:00:01Z"
};
var syncTieBreak = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-z", DeviceId = "device-z",
    ModifiedAtUtc = "2026-11-28T20:00:00Z"
};
Check(!LyricsCloudSyncService.IsNewer(syncOlder, syncLocal) &&
      LyricsCloudSyncService.IsNewer(syncNewer, syncLocal) &&
      LyricsCloudSyncService.IsNewer(syncTieBreak, syncLocal),
    "cloud sync: conflito tem resultado determinístico por data UTC e desempate por aparelho/revisão");

ArrangementCandidateRankerTests.Run();
ArrangementSubsequenceMatcherTests.Run();
TempoWarpedChromaSubsequenceMatcherTests.Run();
BasicPitchNoteEvidenceAdapterTests.Run();
BasicPitchNoteRuntimeClientTests.Run();
AiSyncIncrementalSessionContractTests.Run();
VocalPlaybackIncrementalSessionOrchestratorTests.Run();
VocalAlignmentComparisonTests.Run();
SyncBatch044To046Tests.Run();
RemoteAiSyncStatusContractTests.Run();

Console.WriteLine("Todos os testes de timeline, projeção, navegação sem barreira, referências bíblicas, voz, toque, biblioteca offline e saúde do player passaram.");