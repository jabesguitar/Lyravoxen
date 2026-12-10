using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class SingingAlignmentEvaluationOrchestratorTests
{
    public static void Run()
    {
        var dependencies = new ThrowIfCalledDependencies();
        var orchestrator = new SingingAlignmentEvaluationOrchestrator(
            dependencies, dependencies, dependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));

        var missing = orchestrator.ExecuteAsync(null).GetAwaiter().GetResult();
        Check(missing.Status == SingingAlignmentExecutionStatus.Rejected &&
              missing.ReasonCode == "request_missing",
            "14K.3A-3 rejects a missing request deterministically.");
        CheckCandidateOnly(missing, "missing request");

        var incomplete = orchestrator.ExecuteAsync(BuildRequest(runId: "")).GetAwaiter().GetResult();
        Check(incomplete.Status == SingingAlignmentExecutionStatus.Rejected &&
              incomplete.ReasonCode == "package_identity_or_input_missing",
            "14K.3A-3 rejects an incomplete package before invoking adapters.");
        CheckCandidateOnly(incomplete, "incomplete package");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancelled = orchestrator.ExecuteAsync(BuildRequest(), cancellation.Token)
            .GetAwaiter().GetResult();
        Check(cancelled.Status == SingingAlignmentExecutionStatus.Cancelled &&
              cancelled.ReasonCode == "cancelled",
            "14K.3A-3 preserves cancellation before preflight.");
        CheckCandidateOnly(cancelled, "cancelled request");

        var validPackage = BuildValidRequest();
        var invalidMap = validPackage with
        {
            Map = validPackage.Map with { EvidenceSetId = "" }
        };
        var invalidMapResult = orchestrator.ExecuteAsync(invalidMap).GetAwaiter().GetResult();
        Check(invalidMapResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              invalidMapResult.ReasonCode == "map_evidence_set_missing",
            "14K.3A-3 rejects a structurally invalid map before invoking adapters.");
        CheckCandidateOnly(invalidMapResult, "invalid map");

        var invalidUri = validPackage with
        {
            Manifest = validPackage.Manifest with
            {
                Assets = new[]
                {
                    validPackage.Manifest.Assets[0] with
                    {
                        SourceUri = new Uri(Path.GetFullPath(validPackage.VocalWavPath + ".other")).AbsoluteUri
                    },
                    validPackage.Manifest.Assets[1]
                }
            }
        };
        var invalidUriResult = orchestrator.ExecuteAsync(invalidUri).GetAwaiter().GetResult();
        Check(invalidUriResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              invalidUriResult.ReasonCode == "manifest_local_path_mismatch",
            "14K.3A-3 rejects a manifest URI that does not bind to the selected local input.");
        CheckCandidateOnly(invalidUriResult, "manifest URI mismatch");

        var disabledRunner = new ThrowIfCalledDependencies(enabled: false);
        var disabledOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            disabledRunner, disabledRunner, disabledRunner,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var disabledResult = disabledOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(disabledResult.Status == SingingAlignmentExecutionStatus.NotMeasured &&
              disabledResult.ReasonCode == "local_runner_not_explicitly_enabled",
            "14K.3A-3 abstains when the local runner is not explicitly enabled.");
        CheckCandidateOnly(disabledResult, "disabled local runner");

        Check(dependencies.InvocationCount == 0 && disabledRunner.InvocationCount == 0,
            "14K.3A-3 must not invoke integrity, runner or mapping adapters on rejected requests or a disabled runner.");
    }

    private static SingingAlignmentEvaluationRequest BuildRequest(string runId = "run-14k3a3")
        => new(
            runId, "vocal.wav", "instrumental.wav", "letra de teste",
            "lyrics-revision-1", new string('a', 64), "playback-1", "track-1",
            "vocal-asset-1", "instrumental-asset-1", "generation-1", 1,
            null!, null!, null!, null!);

    private static SingingAlignmentEvaluationRequest BuildValidRequest()
    {
        const string vocalPath = "vocal-reference-fixture.wav";
        const string playbackPath = "instrumental-playback-fixture.wav";
        const string vocalRecordingId = "vocal-recording-fixture";
        const string playbackRecordingId = "playback-recording-fixture";
        const string vocalSourceId = "vocal-source-fixture";
        const string playbackSourceId = "playback-source-fixture";
        const string trackIdentity = "track-fixture";
        const string lyricRevisionId = "lyrics-revision-fixture";
        const string cancellationGenerationId = "cancel-generation-fixture";
        var vocalHash = new string('a', 64);
        var playbackHash = new string('b', 64);
        var vocalUri = new Uri(Path.GetFullPath(vocalPath)).AbsoluteUri;
        var playbackUri = new Uri(Path.GetFullPath(playbackPath)).AbsoluteUri;

        var vocalRecording = new VocalToInstrumentalRecordingIdentity(
            vocalRecordingId, VocalToInstrumentalRecordingRole.VocalReference,
            vocalHash, 120, "authorized vocal fixture", vocalSourceId);
        var playbackRecording = new VocalToInstrumentalRecordingIdentity(
            playbackRecordingId, VocalToInstrumentalRecordingRole.InstrumentalPlayback,
            playbackHash, 120, "authorized instrumental fixture", playbackSourceId);

        MusicalAnchor VocalAnchor(string id, double time) =>
            new(id, time, "verse", "verse-01", "lead", "barline");
        MusicalAnchor PlaybackAnchor(string id, double time) =>
            new(id, time, "verse", "verse-01", "lead", "barline");

        var map = new VocalToInstrumentalMapBundle(
            1, vocalRecording, playbackRecording,
            new[]
            {
                new AnchorCorrespondence(VocalAnchor("v-1", 10), PlaybackAnchor("p-1", 12),
                    "human-audited", "evidence-1"),
                new AnchorCorrespondence(VocalAnchor("v-2", 20), PlaybackAnchor("p-2", 22),
                    "human-audited", "evidence-2")
            },
            new[]
            {
                new VocalToInstrumentalMapSegment(
                    9, 19, 11, 21, "verse", "verse-01", "lead", true, null)
            },
            "evidence-set-fixture");

        AuthorizedCorpusManifest.Asset Asset(
            string assetId, string recordingId, string role, string hash, string uri) =>
            new(assetId, recordingId, "recording-group-" + recordingId,
                "composition-fixture", "arrangement-fixture", role, hash, uri,
                "rights-holder-fixture", "license-fixture", true,
                "consent-fixture", true, new[] { "synchronization-evaluation" },
                120, 48000, null);

        var manifest = new AuthorizedCorpusManifest.Manifest(
            AuthorizedCorpusManifest.CurrentSchemaVersion,
            "authorized-test-corpus", "synchronization-evaluation",
            new[]
            {
                Asset("vocal-asset-1", vocalRecordingId, "vocal-reference", vocalHash, vocalUri),
                Asset("instrumental-asset-1", playbackRecordingId, "instrumental-playback", playbackHash, playbackUri)
            });

        var options = new TemporalChromaFeatureExtractor.Options(
            SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
        var profile = ChromaExtractionProvenance.Create(options);
        var session = new AiSyncIncrementalSessionContract.Session(
            "session-fixture", "playback-1", 1,
            AiSyncIncrementalSessionContract.State.MappingPlayback, 1, 2)
        {
            Binding = new AiSyncIncrementalSessionContract.SourceBinding(
                vocalSourceId, playbackSourceId, trackIdentity, lyricRevisionId,
                cancellationGenerationId, "vocal-sequence-provenance",
                "playback-sequence-provenance")
        };

        return new SingingAlignmentEvaluationRequest(
            "run-14k3a3-valid-package", vocalPath, playbackPath, "letra de teste",
            lyricRevisionId, new string('c', 64), "playback-1", trackIdentity,
            "vocal-asset-1", "instrumental-asset-1", cancellationGenerationId, 1,
            session, manifest, map, profile);
    }

    private static void CheckCandidateOnly(SingingAlignmentEvaluationResult result, string scenario)
    {
        Check(result.CandidateOnly && !result.PublishedToScheduler && !result.CanProject &&
              result.Receipt is null,
            $"14K.3A-3 keeps {scenario} candidate-only and non-projectable.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class ThrowIfCalledDependencies :
        ISingingAlignmentAudioIntegrityVerifier,
        ISingingAlignmentLocalRunner,
        ISingingAlignmentCandidateMappingEvaluator
    {
        public ThrowIfCalledDependencies(bool enabled = true) => IsExplicitlyEnabled = enabled;
        public int InvocationCount { get; private set; }
        public bool IsExplicitlyEnabled { get; }

        public Task<SingingAlignmentAudioIntegrity> InspectAsync(
            string path, CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected integrity adapter invocation.");
        }

        public Task<SingingAlignmentLocalRunnerResult?> RunAsync(
            string vocalWavPath, string exactLyrics, CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected local runner invocation.");
        }

        public Task<(bool IsCandidate, string ReasonCode)> EvaluateAsync(
            AiSyncIncrementalSessionContract.Session session,
            VocalToInstrumentalMapBundle map,
            SingingAlignmentBenchmarkContract.CandidateResult vocalAlignment,
            CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected mapping adapter invocation.");
        }
    }
}
