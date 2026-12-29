using Lyravoxen.Services;

public static class VocalPlaybackIncrementalSessionOrchestratorTests
{
    public static void Run()
    {
        using var audioFiles = new AudioFileFixtures();
        var originalVocalAudioBytes = File.ReadAllBytes(audioFiles.VocalPath);
        var vocal = BuildFrames(40, 3);
        using var cancelledProvenance = new CancellationTokenSource();
        cancelledProvenance.Cancel();
        var provenanceCancellationObserved = false;
        try
        {
            VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(
                vocal, cancelledProvenance.Token);
        }
        catch (OperationCanceledException) { provenanceCancellationObserved = true; }
        Check(provenanceCancellationObserved,
            "14F provenance calculation propagates caller cancellation before serialization");

        var playback = BuildPlayback(vocal, 60, 8);
        var vocalHash = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(vocal);
        var playbackHash = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(playback);
        var session = CreateSession(vocalHash, playbackHash,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(audioFiles.VocalPath))).ToLowerInvariant(),
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(audioFiles.PlaybackPath))).ToLowerInvariant());
        var service = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(
                path == audioFiles.VocalPath ? vocal : playback);
        });
        var segments = new[]
        {
            new VocalReferenceSegment("verse","verse-1",0,4.5),
            new VocalReferenceSegment("chorus","chorus-1",5,9.5)
        };
        var result = service.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Console.WriteLine($"14F.1 diagnostic: state={result.Session.CurrentState}; completed={result.Session.CompletedWorkUnits}/{result.Session.TotalWorkUnits}; progress={result.ProgressPercent}; comparable={result.IsComparable}; reason={result.ReasonCode}; mapComparable={result.Map?.IsComparable}; needsReview={result.Map?.NeedsReview}; anchors={result.Map?.Anchors.Count}; offsetMs={result.Map?.MedianOffsetMilliseconds}; segments={string.Join("|", result.Segments.Select(item => $"{item.SectionId}:{item.IsComparable}:{item.ReasonCode}:{item.PlaybackStartSeconds}:{item.Similarity}:{item.Margin}"))}");
        Check(result.IsComparable && result.Session.CurrentState == AiSyncIncrementalSessionContract.State.Ready &&
              result.Session.CompletedWorkUnits == 4 && result.ProgressPercent == 100 &&
              result.Map is { IsComparable:true, NeedsReview:true } &&
              Math.Abs(result.Map.MedianOffsetMilliseconds!.Value - 2000) < 1,
            "14F.1 completes bound vocal-to-playback session with validated candidate map and human review");
        Check(!result.CanPromoteToTimeline,
            "14C.4.5 unsigned incremental candidate can never promote to the live timeline");

        var missingAudioExtractorCalls = 0;
        var missingAudioService = new VocalPlaybackIncrementalSessionOrchestrator((_, _) =>
        {
            missingAudioExtractorCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
        });
        var missingAudio = missingAudioService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.MissingVocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(missingAudio.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              missingAudio.ReasonCode == "audio_source_missing" && missingAudioExtractorCalls == 0,
            "14F.9 missing WAV source abstains before frame extraction");
        var stale = service.AlignAsync(session,2,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(!stale.IsComparable &&
              stale.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              stale.ReasonCode == "candidate_binding_or_revision_stale",
            "14F.1 refuses to publish a result from an obsolete revision");

        var wrongLyrics = service.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-old",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(!wrongLyrics.IsComparable && wrongLyrics.ReasonCode == "session_binding_or_source_mismatch",
            "14F.1 rejects a changed lyric revision before extraction");
        var untrustedSourceExtractionCalls = 0;
        var guardedService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            untrustedSourceExtractionCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
        });
        var mismatchedPlayback = guardedService.AlignAsync(session,1,"other-playback","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(mismatchedPlayback.ReasonCode == "session_binding_or_source_mismatch" &&
              untrustedSourceExtractionCalls == 0,
            "14F.9 mismatched playback identity is rejected before any bound audio source is opened");


        var sourceHashMismatchCalls = 0;
        var wrongVocalFileIdentitySession = session with
        {
            Binding = session.Binding! with { VocalAudioSha256 = new string('0',64) }
        };
        var wrongVocalFileIdentity = new VocalPlaybackIncrementalSessionOrchestrator((_, _) =>
        {
            sourceHashMismatchCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
        }).AlignAsync(wrongVocalFileIdentitySession,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(wrongVocalFileIdentity.ReasonCode == "vocal_audio_identity_mismatch" &&
              sourceHashMismatchCalls == 0 && wrongVocalFileIdentity.Map is null,
            "14I.1 rejects a vocal file that differs from the session-bound SHA-256 before extraction");

        var wrongPlaybackFileIdentitySession = session with
        {
            Binding = session.Binding! with { PlaybackAudioSha256 = new string('0',64) }
        };
        var wrongPlaybackFileIdentity = new VocalPlaybackIncrementalSessionOrchestrator((_, _) =>
        {
            sourceHashMismatchCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
        }).AlignAsync(wrongPlaybackFileIdentitySession,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(wrongPlaybackFileIdentity.ReasonCode == "playback_audio_identity_mismatch" &&
              sourceHashMismatchCalls == 0 && wrongPlaybackFileIdentity.Map is null,
            "14I.1 rejects an instrumental playback file that differs from the session-bound SHA-256 before extraction");

        var copiedAudio = session with
        {
            Binding = session.Binding! with { PlaybackAudioSha256 = session.Binding!.VocalAudioSha256 }
        };
        var copiedResult = guardedService.AlignAsync(copiedAudio,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.VocalPath,segments)
            .GetAwaiter().GetResult();
        Check(copiedResult.ReasonCode == "session_audio_files_not_independent" &&
              untrustedSourceExtractionCalls == 0 && copiedResult.Map is null,
            "14I refuses duplicate physical audio before extraction even with different source IDs");

        var invalidPcmPath = Path.Combine(Path.GetDirectoryName(audioFiles.VocalPath)!, "invalid-pcm.wav");
        File.WriteAllBytes(invalidPcmPath, new byte[] { 1, 2, 3 });
        var invalidPcmSession = session with
        {
            Binding = session.Binding! with
            {
                PlaybackAudioSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                    File.ReadAllBytes(invalidPcmPath))).ToLowerInvariant()
            }
        };
        var invalidPcmResult = guardedService.AlignAsync(invalidPcmSession,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,invalidPcmPath,segments)
            .GetAwaiter().GetResult();
        Check(invalidPcmResult.ReasonCode == "target_audio_wav_invalid" &&
              untrustedSourceExtractionCalls == 0 && invalidPcmResult.Map is null,
            "14I rejects a bound but malformed WAV before invoking either extractor");

        var wrongProvenanceSession = CreateSession(new string('0',64),playbackHash,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(audioFiles.VocalPath))).ToLowerInvariant(),
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(audioFiles.PlaybackPath))).ToLowerInvariant());
        var wrongProvenance = service.AlignAsync(wrongProvenanceSession,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(wrongProvenance.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              wrongProvenance.ReasonCode == "vocal_sequence_provenance_mismatch",
            "14F.1 abstains when extracted vocal sequence provenance differs from bound session");

        var wrongPlaybackProvenanceService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(
                path == audioFiles.VocalPath ? vocal : BuildFrames(60, 77));
        });
        var wrongPlaybackProvenance = wrongPlaybackProvenanceService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(wrongPlaybackProvenance.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              wrongPlaybackProvenance.ReasonCode == "playback_sequence_provenance_mismatch" &&
              !wrongPlaybackProvenance.IsComparable && wrongPlaybackProvenance.Map is null,
            "14F.9 playback sequence provenance mismatch abstains before candidate mapping");

        var mutatedAudioService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            if (path == audioFiles.PlaybackPath)
                File.WriteAllBytes(audioFiles.VocalPath, File.ReadAllBytes(audioFiles.VocalPath).Concat(new byte[] { 0x7F }).ToArray());
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(path == audioFiles.VocalPath ? vocal : playback);
        });
        var mutatedAudio = mutatedAudioService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        // The mutation fixture must not contaminate later tests that reuse the original bound session.
        File.WriteAllBytes(audioFiles.VocalPath, originalVocalAudioBytes);
        Check(mutatedAudio.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              mutatedAudio.ReasonCode == "audio_file_changed_during_extraction" &&
              !mutatedAudio.IsComparable && mutatedAudio.Map is null,
            "14F.9 audio mutation during extraction invalidates candidate before mapping");

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var cancelledService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
            Task.FromCanceled<IReadOnlyList<TemporalChromaFrame>>(token));
        var cancelledResult = cancelledService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments,cancelled.Token)
            .GetAwaiter().GetResult();
        Check(cancelledResult.Session.CurrentState == AiSyncIncrementalSessionContract.State.Cancelled,
            "14F.1 cancellation is terminal and cannot publish a candidate");
        using var midExtractionCancellation = new CancellationTokenSource();
        var extractionCalls = 0;
        var midExtractionService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            extractionCalls++;
            if (extractionCalls == 1)
                return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
            midExtractionCancellation.Cancel();
            return Task.FromCanceled<IReadOnlyList<TemporalChromaFrame>>(midExtractionCancellation.Token);
        });
        var midExtractionResult = midExtractionService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments,
            midExtractionCancellation.Token).GetAwaiter().GetResult();
        Check(extractionCalls == 2 &&
              midExtractionResult.Session.CurrentState == AiSyncIncrementalSessionContract.State.Cancelled &&
              midExtractionResult.Session.CompletedWorkUnits == 1 &&
              midExtractionResult.Session.TotalWorkUnits == 4 &&
              midExtractionResult.ProgressPercent == 25 &&
              !midExtractionResult.IsComparable && midExtractionResult.Map is null,
            "14F.9 cancellation during playback extraction preserves measured 25 percent and blocks candidate publication");

        var failedExtractionService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            if (path == audioFiles.VocalPath) return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
            throw new IOException("fixture extraction failure");
        });
        var failedExtraction = failedExtractionService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(failedExtraction.Session.CurrentState == AiSyncIncrementalSessionContract.State.Failed &&
              failedExtraction.Session.CompletedWorkUnits == 1 &&
              !failedExtraction.IsComparable && failedExtraction.Map is null,
            "14F.9 playback extraction failure is terminal after one measured completed unit and cannot publish");

        var emptyExtractionCalls = 0;
        var emptyExtractionService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            emptyExtractionCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(
                path == audioFiles.VocalPath ? Array.Empty<TemporalChromaFrame>() : playback);
        });
        var emptyExtraction = emptyExtractionService.AlignAsync(session,1,"playback-01","track-01","lyrics-rev-4",
            "generation-1","vocal-source","playback-source",audioFiles.VocalPath,audioFiles.PlaybackPath,segments)
            .GetAwaiter().GetResult();
        Check(emptyExtractionCalls == 1 &&
              emptyExtraction.Session.CurrentState == AiSyncIncrementalSessionContract.State.Failed &&
              emptyExtraction.Session.CompletedWorkUnits == 0 &&
              !emptyExtraction.IsComparable && emptyExtraction.Map is null &&
              emptyExtraction.ReasonCode == "session_failed_ArgumentException",
            "14F.9 empty vocal extraction fails closed before playback extraction and candidate publication");

        var oversizedVocalCalls = 0;
        var oversizedVocalFrames = new CountOnlyReadOnlyList<TemporalChromaFrame>(
            TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames + 1);
        var oversizedVocalService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            oversizedVocalCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(oversizedVocalFrames);
        });
        var oversizedVocalResult = oversizedVocalService.AlignAsync(session, 1, "playback-01",
            "track-01", "lyrics-rev-4", "generation-1", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(oversizedVocalCalls == 1 &&
              oversizedVocalResult.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              oversizedVocalResult.ReasonCode == "vocal_sequence_frame_limit_exceeded" &&
              oversizedVocalResult.Session.CompletedWorkUnits == 0 &&
              oversizedVocalResult.ProgressPercent == 0 &&
              oversizedVocalResult.Map is null &&
              oversizedVocalResult.VocalSequenceProvenanceId.Length == 0,
            "14B.2 oversized vocal sequence abstains before enumeration, indexing or provenance allocation");

        var oversizedPlaybackCalls = 0;
        var oversizedPlaybackFrames = new CountOnlyReadOnlyList<TemporalChromaFrame>(
            TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames + 1);
        var oversizedPlaybackService = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            oversizedPlaybackCalls++;
            return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(
                path == audioFiles.VocalPath ? vocal : oversizedPlaybackFrames);
        });
        var oversizedPlaybackResult = oversizedPlaybackService.AlignAsync(session, 1, "playback-01",
            "track-01", "lyrics-rev-4", "generation-1", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(oversizedPlaybackCalls == 2 &&
              oversizedPlaybackResult.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              oversizedPlaybackResult.ReasonCode == "sequence_frame_limit_exceeded" &&
              oversizedPlaybackResult.Session.CompletedWorkUnits == 1 &&
              oversizedPlaybackResult.ProgressPercent == 25 &&
              oversizedPlaybackResult.Map is null &&
              oversizedPlaybackResult.PlaybackSequenceProvenanceId.Length == 0,
            "14F.10 oversized playback abstains at measured 25 percent before sequence provenance hashing");
    }

    private sealed class CountOnlyReadOnlyList<T>(int count) : IReadOnlyList<T>
    {
        public int Count { get; } = count;
        public T this[int index] => throw new InvalidOperationException("Sequence must not be indexed.");
        public IEnumerator<T> GetEnumerator() =>
            throw new InvalidOperationException("Sequence must not be enumerated.");
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class AudioFileFixtures : IDisposable
    {
        private readonly string _directory = Path.Combine(
            Path.GetTempPath(), "lyravoxen-14f1-" + Guid.NewGuid().ToString("N"));

        public string VocalPath { get; }
        public string PlaybackPath { get; }
        public string MissingVocalPath => Path.Combine(_directory, "missing-vocal.wav");

        public AudioFileFixtures()
        {
            Directory.CreateDirectory(_directory);
            VocalPath = Path.Combine(_directory, "vocal.wav");
            PlaybackPath = Path.Combine(_directory, "playback.wav");
            File.WriteAllBytes(VocalPath, CreateMinimalPcmWave(0x40));
            File.WriteAllBytes(PlaybackPath, CreateMinimalPcmWave(0xC0));
        }

        public void Dispose()
        {
            try { Directory.Delete(_directory, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static byte[] CreateMinimalPcmWave(byte sample) =>
        [
            0x52, 0x49, 0x46, 0x46, 0x26, 0x00, 0x00, 0x00,
            0x57, 0x41, 0x56, 0x45, 0x66, 0x6D, 0x74, 0x20,
            0x10, 0x00, 0x00, 0x00, 0x01, 0x00, 0x01, 0x00,
            0x40, 0x1F, 0x00, 0x00, 0x40, 0x1F, 0x00, 0x00,
            0x01, 0x00, 0x08, 0x00, 0x64, 0x61, 0x74, 0x61,
            0x01, 0x00, 0x00, 0x00, sample, 0x00
        ];
    }

    private static AiSyncIncrementalSessionContract.Session CreateSession(
        string vocalHash,string playbackHash,string vocalAudioHash,string playbackAudioHash) =>
        new("session-14f1","playback-01",1,AiSyncIncrementalSessionContract.State.Queued,0,0)
        {
            Binding = new AiSyncIncrementalSessionContract.SourceBinding(
                "vocal-source","playback-source","track-01","lyrics-rev-4","generation-1",
                vocalHash,playbackHash)
            {
                VocalAudioSha256 = vocalAudioHash,
                PlaybackAudioSha256 = playbackAudioHash
            }
        };

    private static TemporalChromaFrame[] BuildFrames(int count,int seed)
    {
        var frames=new TemporalChromaFrame[count];
        for(var i=0;i<count;i++)
        {
            var values=BuildVector(i,seed);
            frames[i]=new TemporalChromaFrame(i*0.25,(i+1)*0.25,values);
        }
        return frames;
    }

    private static TemporalChromaFrame[] BuildPlayback(
        IReadOnlyList<TemporalChromaFrame> vocal,int count,int insertionIndex)
    {
        var frames=new TemporalChromaFrame[count];
        for(var i=0;i<count;i++)
        {
            double[] values;
            if(i>=insertionIndex && i<insertionIndex+vocal.Count)
                values=vocal[i-insertionIndex].Values.ToArray();
            else
            {
                values=BuildVector(i+1000,9);
            }
            frames[i]=new TemporalChromaFrame(i*0.25,(i+1)*0.25,values);
        }
        return frames;
    }


    private static double[] BuildVector(int frame,int seed)
    {
        var values=new double[12];
        var state=unchecked((uint)(seed*7919+frame*104729+0x9E3779B9));
        for(var pitch=0;pitch<12;pitch++)
        {
            state=unchecked(state*1664525u+1013904223u);
            values[pitch]=0.05+((state>>8)&0xFFFF)/65535d;
        }
        return values;
    }

    private static void Check(bool condition,string name)
    {
        if(!condition)throw new Exception("Falha: "+name);
        Console.WriteLine("OK: "+name);
    }
}
