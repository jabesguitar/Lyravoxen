using Lyravoxen.Services;

internal static class IncrementalVocalPlaybackGuardRegressionTests
{
    public static void Run()
    {
        using var audioFiles = new TempAudioFiles();
        var (session, vocal, playback, segments, orchestrator) = Fixture(audioFiles.VocalPath, audioFiles.PlaybackPath);
        var wrongPlayback = orchestrator.AlignAsync(session, 1, "another-playback", "track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(!wrongPlayback.IsComparable && wrongPlayback.Map is null &&
              wrongPlayback.ReasonCode == "session_binding_or_source_mismatch" &&
              wrongPlayback.Session.CurrentState == AiSyncIncrementalSessionContract.State.Queued,
            "14F.3 rejects a playback identity mismatch before extraction");

        var wrongTrack = orchestrator.AlignAsync(session, 1, "playback", "another-track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(!wrongTrack.IsComparable && wrongTrack.Map is null &&
              wrongTrack.ReasonCode == "session_binding_or_source_mismatch",
            "14F.3 rejects a track identity mismatch before extraction");

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var cancelledResult = orchestrator.AlignAsync(session, 1, "playback", "track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments, cancelled.Token).GetAwaiter().GetResult();
        Check(!cancelledResult.IsComparable && cancelledResult.Map is null &&
              cancelledResult.Session.CurrentState == AiSyncIncrementalSessionContract.State.Cancelled &&
              cancelledResult.ReasonCode == "session_cancelled",
            "14F.3 cancellation terminates the session without publishing a map");

        using var cancelledDuringVocal = new CancellationTokenSource();
        var vocalExtractionCalls = new List<string>();
        var cancelAfterVocalExtractor = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            vocalExtractionCalls.Add(path);
            if (path == audioFiles.VocalPath)
            {
                cancelledDuringVocal.Cancel();
                return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
            }
            throw new InvalidOperationException("Playback extraction must not run after vocal-stage cancellation.");
        });
        var cancelledAfterVocal = cancelAfterVocalExtractor.AlignAsync(session, 1, "playback", "track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments, cancelledDuringVocal.Token).GetAwaiter().GetResult();
        Check(!cancelledAfterVocal.IsComparable && cancelledAfterVocal.Map is null &&
              cancelledAfterVocal.Session.CurrentState == AiSyncIncrementalSessionContract.State.Cancelled &&
              cancelledAfterVocal.ReasonCode == "session_cancelled" &&
              vocalExtractionCalls.SequenceEqual(new[] { audioFiles.VocalPath }),
            "14F.6 cancellation after vocal extraction stops before instrumental extraction and publishes no map");

        using var cancelledDuringPlayback = new CancellationTokenSource();
        var playbackExtractionCalls = new List<string>();
        var cancelAfterPlaybackExtractor = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            playbackExtractionCalls.Add(path);
            if (path == audioFiles.VocalPath)
                return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
            if (path == audioFiles.PlaybackPath)
            {
                cancelledDuringPlayback.Cancel();
                return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(playback);
            }
            throw new InvalidOperationException("Unexpected audio source.");
        });
        var cancelledAfterPlayback = cancelAfterPlaybackExtractor.AlignAsync(session, 1, "playback", "track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments, cancelledDuringPlayback.Token).GetAwaiter().GetResult();
        Check(!cancelledAfterPlayback.IsComparable && cancelledAfterPlayback.Map is null &&
              cancelledAfterPlayback.Session.CurrentState == AiSyncIncrementalSessionContract.State.Cancelled &&
              cancelledAfterPlayback.ReasonCode == "session_cancelled" &&
              playbackExtractionCalls.SequenceEqual(new[] { audioFiles.VocalPath, audioFiles.PlaybackPath }),
            "14F.6 cancellation after instrumental extraction stops before alignment and publishes no map");

        var alteredPlayback = playback.Select((frame, index) =>
            index == 4 ? frame with { Values = Rotate(frame.Values, 3) } : frame).ToArray();
        var alteredOrchestrator = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            IReadOnlyList<TemporalChromaFrame> frames = path == audioFiles.VocalPath ? vocal : alteredPlayback;
            return Task.FromResult(frames);
        });
        var provenanceMismatch = alteredOrchestrator.AlignAsync(session, 1, "playback", "track",
            "lyrics", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(!provenanceMismatch.IsComparable && provenanceMismatch.Map is null &&
              provenanceMismatch.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
              provenanceMismatch.ReasonCode == "playback_sequence_provenance_mismatch",
            "14F.3 changed playback frames are rejected by sequence provenance before alignment");

        var wrongLyrics = orchestrator.AlignAsync(session, 1, "playback", "track",
            "different-lyrics-revision", "cancel", "vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(!wrongLyrics.IsComparable && wrongLyrics.Map is null &&
              wrongLyrics.ReasonCode == "session_binding_or_source_mismatch",
            "14F.3 lyric revision mismatch cannot publish a candidate");

        var wrongVocal = orchestrator.AlignAsync(session, 1, "playback", "track",
            "lyrics", "cancel", "another-vocal-source", "playback-source",
            audioFiles.VocalPath, audioFiles.PlaybackPath, segments).GetAwaiter().GetResult();
        Check(!wrongVocal.IsComparable && wrongVocal.Map is null &&
              wrongVocal.ReasonCode == "session_binding_or_source_mismatch",
            "14F.3 vocal source mismatch cannot publish a candidate");
    }

    private static (AiSyncIncrementalSessionContract.Session Session,
        TemporalChromaFrame[] Vocal, TemporalChromaFrame[] Playback,
        VocalReferenceSegment[] Segments, VocalPlaybackIncrementalSessionOrchestrator Orchestrator) Fixture(
        string vocalPath, string playbackPath)
    {
        var vocal = Enumerable.Range(0, 8).Select(i => Frame(i, PatternA(i)))
            .Concat(Enumerable.Range(0, 8).Select(i => Frame(i + 12, PatternB(i)))).ToArray();
        var playback = new List<TemporalChromaFrame>();
        for (var i = 0; i < 16; i++) playback.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) playback.Add(Frame(16 + i, PatternA(i)));
        for (var i = 24; i < 28; i++) playback.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) playback.Add(Frame(28 + i, PatternB(i)));
        for (var i = 36; i < 48; i++) playback.Add(Frame(i, Distractor(i)));
        var playbackFrames = playback.ToArray();
        var binding = new AiSyncIncrementalSessionContract.SourceBinding(
            "vocal-source", "playback-source", "track", "lyrics", "cancel",
            VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(vocal),
            VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(playbackFrames))
        {
            VocalAudioSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                File.ReadAllBytes(vocalPath))).ToLowerInvariant(),
            PlaybackAudioSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                File.ReadAllBytes(playbackPath))).ToLowerInvariant()
        };
        var session = new AiSyncIncrementalSessionContract.Session("guard-session", "playback", 1,
            AiSyncIncrementalSessionContract.State.Queued, 0, 0) { Binding = binding };
        var segments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var orchestrator = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
        {
            token.ThrowIfCancellationRequested();
            IReadOnlyList<TemporalChromaFrame> frames = path == vocalPath ? vocal : playbackFrames;
            return Task.FromResult(frames);
        });
        return (session, vocal, playbackFrames, segments, orchestrator);
    }


    private sealed class TempAudioFiles : IDisposable
    {
        public string VocalPath { get; } = Path.Combine(Path.GetTempPath(),
            "lyravoxen-guard-vocal-" + Guid.NewGuid().ToString("N") + ".wav");
        public string PlaybackPath { get; } = Path.Combine(Path.GetTempPath(),
            "lyravoxen-guard-playback-" + Guid.NewGuid().ToString("N") + ".wav");

        public TempAudioFiles()
        {
            File.WriteAllBytes(VocalPath, IncrementalPcmFixture.Create(0x40));
            File.WriteAllBytes(PlaybackPath, IncrementalPcmFixture.Create(0xC0));
        }

        public void Dispose()
        {
            try { if (File.Exists(VocalPath)) File.Delete(VocalPath); } catch { }
            try { if (File.Exists(PlaybackPath)) File.Delete(PlaybackPath); } catch { }
        }
    }

    private static TemporalChromaFrame Frame(int index, double[] values) =>
        new(index * 0.25, index * 0.25 + 0.20, values);

    private static double[] PatternA(int i)
    {
        var values = new double[12]; values[(i * 5 + 2) % 12] = 0.8;
        values[(i * 7 + 6) % 12] = 0.4; return Normalize(values);
    }

    private static double[] PatternB(int i)
    {
        var values = new double[12]; values[(i * 4 + 1) % 12] = 0.75;
        values[(i * 9 + 8) % 12] = 0.5; return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12]; values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2; return Normalize(values);
    }

    private static double[] Rotate(IReadOnlyList<double> values, int shift) =>
        Enumerable.Range(0, 12).Select(i => values[(i + shift) % 12]).ToArray();

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(value => value * value));
        return values.Select(value => value / norm).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
