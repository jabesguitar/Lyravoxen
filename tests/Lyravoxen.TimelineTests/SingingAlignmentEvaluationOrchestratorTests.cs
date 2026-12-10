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

        var blockingDependencies = new BlockingRunnerDependencies();
        var blockingOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            blockingDependencies, blockingDependencies, blockingDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        using (var inFlightCancellation = new CancellationTokenSource())
        {
            var inFlight = blockingOrchestrator.ExecuteAsync(validPackage, inFlightCancellation.Token);
            blockingDependencies.RunnerStarted.Task.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            inFlightCancellation.Cancel();
            var cancelledDuringRunner = inFlight.GetAwaiter().GetResult();
            Check(cancelledDuringRunner.Status == SingingAlignmentExecutionStatus.Cancelled &&
                  cancelledDuringRunner.ReasonCode == "cancelled" &&
                  blockingDependencies.IntegrityCalls == 2 &&
                  blockingDependencies.RunnerCalls == 1 &&
                  blockingDependencies.MappingCalls == 0,
                "14K.3A-3d cancels deterministically while the local runner is active and stops before mapping.");
            CheckCandidateOnly(cancelledDuringRunner, "cancelled in-flight runner");
        }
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

        var unauthorizedManifest = validPackage with
        {
            Manifest = validPackage.Manifest with
            {
                Assets = validPackage.Manifest.Assets.Select(asset => asset with
                {
                    ConsentVerified = false
                }).ToArray()
            }
        };
        var unauthorizedResult = orchestrator.ExecuteAsync(unauthorizedManifest).GetAwaiter().GetResult();
        Check(unauthorizedResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              unauthorizedResult.ReasonCode == "manifest_consent_not_verified",
            "14K.3A-3c rejects a manifest with withdrawn consent before processing.");
        CheckCandidateOnly(unauthorizedResult, "unverified consent");

        var wrongUseManifest = validPackage with
        {
            Manifest = validPackage.Manifest with
            {
                Assets = validPackage.Manifest.Assets.Select(asset => asset with
                {
                    PermittedUses = new[] { "archival-only" }
                }).ToArray()
            }
        };
        var wrongUseResult = orchestrator.ExecuteAsync(wrongUseManifest).GetAwaiter().GetResult();
        Check(wrongUseResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              wrongUseResult.ReasonCode == "manifest_requested_use_not_permitted",
            "14K.3A-3c rejects a manifest without synchronization-evaluation permission.");
        CheckCandidateOnly(wrongUseResult, "manifest use not permitted");

        var duplicateIdentityManifest = validPackage with
        {
            Manifest = validPackage.Manifest with
            {
                Assets = new[]
                {
                    validPackage.Manifest.Assets[0],
                    validPackage.Manifest.Assets[1] with
                    {
                        RecordingId = validPackage.Manifest.Assets[0].RecordingId
                    }
                }
            }
        };
        var duplicateIdentityResult = orchestrator.ExecuteAsync(duplicateIdentityManifest).GetAwaiter().GetResult();
        Check(duplicateIdentityResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              duplicateIdentityResult.ReasonCode == "manifest_sources_not_independent",
            "14K.3A-3c rejects duplicate recording IDs with conflicting source lineage.");
        CheckCandidateOnly(duplicateIdentityResult, "duplicate recording identity");

        var staleSession = validPackage with
        {
            ExpectedSessionRevision = validPackage.ExpectedSessionRevision + 1
        };
        var staleSessionResult = orchestrator.ExecuteAsync(staleSession).GetAwaiter().GetResult();
        Check(staleSessionResult.Status == SingingAlignmentExecutionStatus.Rejected &&
              staleSessionResult.ReasonCode == "session_binding_stale_or_mismatched",
            "14K.3A-3c rejects a stale session revision before invoking adapters.");
        CheckCandidateOnly(staleSessionResult, "stale session revision");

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

        var vocalHash = new string('a', 64);
        var playbackHash = new string('b', 64);
        var vocalSnapshot = new SingingAlignmentAudioIntegrity(vocalHash, 1024, 100, 120, 48000);
        var playbackSnapshot = new SingingAlignmentAudioIntegrity(playbackHash, 2048, 200, 120, 48000);

        var readyDependencies = new ScriptedDependencies(
            new[] { vocalSnapshot, playbackSnapshot, vocalSnapshot, playbackSnapshot },
            runnerResult: CreateRunnerResult(vocalHash), mappingIsCandidate: true);
        var readyOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            readyDependencies, readyDependencies, readyDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var ready = readyOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(ready.Status == SingingAlignmentExecutionStatus.CandidateReady &&
              ready.Receipt is not null &&
              ready.Receipt.Status == SingingAlignmentExecutionStatus.CandidateReady &&
              ready.Receipt.MedianOnsetErrorSeconds is null &&
              ready.Receipt.P95OnsetErrorSeconds is null &&
              SingingAlignmentExecutionReceipt.Validate(ready.Receipt).IsValid &&
              readyDependencies.IntegrityCalls == 4 &&
              readyDependencies.RunnerCalls == 1 &&
              readyDependencies.MappingCalls == 1,
            "14K.3A-3e emits a valid CandidateReady receipt with null acoustic metrics when no independent ground truth exists.");
        CheckCandidateOnlyWithReceipt(ready, "CandidateReady receipt without ground truth");
        var invalidCompleteReceipt = ready.Receipt! with
        {
            Status = SingingAlignmentExecutionStatus.EvaluationComplete,
            ReasonCode = "evaluation_complete"
        };
        var invalidCompleteValidation = SingingAlignmentExecutionReceipt.Validate(invalidCompleteReceipt);
        Check(!invalidCompleteValidation.IsValid &&
              invalidCompleteValidation.ReasonCode == "evaluation_complete_requires_ground_truth_metrics",
            "14K.3A-3f rejects EvaluationComplete receipts that have no independent ground-truth metrics.");


        var mappingRejectedDependencies = new ScriptedDependencies(
            new[] { vocalSnapshot, playbackSnapshot },
            runnerResult: CreateRunnerResult(vocalHash), mappingIsCandidate: false);
        var mappingRejectedOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            mappingRejectedDependencies, mappingRejectedDependencies, mappingRejectedDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var mappingRejected = mappingRejectedOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(mappingRejected.Status == SingingAlignmentExecutionStatus.Rejected &&
              mappingRejected.ReasonCode == "mapping_mapping_rejected" &&
              mappingRejectedDependencies.IntegrityCalls == 2 &&
              mappingRejectedDependencies.RunnerCalls == 1 &&
              mappingRejectedDependencies.MappingCalls == 1,
            "14K.3A-3h rejects a runner candidate when the independent mapping evaluator rejects it.");
        CheckCandidateOnly(mappingRejected, "mapping rejection");

        var playbackChangedDependencies = new ScriptedDependencies(
            new[]
            {
                vocalSnapshot, playbackSnapshot, vocalSnapshot,
                playbackSnapshot with { Sha256 = new string('e', 64) }
            },
            runnerResult: CreateRunnerResult(vocalHash), mappingIsCandidate: true);
        var playbackChangedOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            playbackChangedDependencies, playbackChangedDependencies, playbackChangedDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var playbackChanged = playbackChangedOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(playbackChanged.Status == SingingAlignmentExecutionStatus.Rejected &&
              playbackChanged.ReasonCode == "audio_changed_during_evaluation" &&
              playbackChangedDependencies.IntegrityCalls == 4 &&
              playbackChangedDependencies.RunnerCalls == 1 &&
              playbackChangedDependencies.MappingCalls == 1,
            "14K.3A-3i rejects instrumental playback mutation detected after candidate mapping.");
        CheckCandidateOnly(playbackChanged, "instrumental mutation during evaluation");

        var abstainingDependencies = new ScriptedDependencies(
            new[] { vocalSnapshot, playbackSnapshot }, runnerResult: null);
        var abstainingOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            abstainingDependencies, abstainingDependencies, abstainingDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var abstained = abstainingOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(abstained.Status == SingingAlignmentExecutionStatus.NotMeasured &&
              abstained.ReasonCode == "local_runner_abstained" &&
              abstainingDependencies.IntegrityCalls == 2 &&
              abstainingDependencies.RunnerCalls == 1 &&
              abstainingDependencies.MappingCalls == 0,
            "14K.3A-3 records explicit runner abstention and stops before mapping.");
        CheckCandidateOnly(abstained, "runner abstention");

        var mismatchedHashDependencies = new ScriptedDependencies(
            new[] { vocalSnapshot with { Sha256 = new string('d', 64) }, playbackSnapshot },
            runnerResult: CreateRunnerResult(vocalHash));
        var mismatchedHashOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            mismatchedHashDependencies, mismatchedHashDependencies, mismatchedHashDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var mismatchedHash = mismatchedHashOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(mismatchedHash.Status == SingingAlignmentExecutionStatus.Rejected &&
              mismatchedHash.ReasonCode == "audio_hash_manifest_mismatch" &&
              mismatchedHashDependencies.RunnerCalls == 0 &&
              mismatchedHashDependencies.MappingCalls == 0,
            "14K.3A-3 rejects a local audio hash that differs from its authorized manifest before runner invocation.");
        CheckCandidateOnly(mismatchedHash, "audio hash mismatch");

        var changedDependencies = new ScriptedDependencies(
            new[]
            {
                vocalSnapshot, playbackSnapshot,
                vocalSnapshot with { Sha256 = new string('e', 64) }, playbackSnapshot
            },
            runnerResult: CreateRunnerResult(vocalHash), mappingIsCandidate: true);
        var changedOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            changedDependencies, changedDependencies, changedDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var changed = changedOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(changed.Status == SingingAlignmentExecutionStatus.Rejected &&
              changed.ReasonCode == "audio_changed_during_evaluation" &&
              changedDependencies.IntegrityCalls == 4 &&
              changedDependencies.RunnerCalls == 1 &&
              changedDependencies.MappingCalls == 1,
            "14K.3A-3 rejects changed audio snapshots after candidate evaluation.");
        CheckCandidateOnly(changed, "audio mutation during evaluation");

        var invalidAttestationDependencies = new ScriptedDependencies(
            new[] { vocalSnapshot, playbackSnapshot },
            runnerResult: CreateRunnerResult(vocalHash) with { AttestationFingerprint = "invalid" });
        var invalidAttestationOrchestrator = new SingingAlignmentEvaluationOrchestrator(
            invalidAttestationDependencies, invalidAttestationDependencies, invalidAttestationDependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));
        var invalidAttestation = invalidAttestationOrchestrator.ExecuteAsync(validPackage).GetAwaiter().GetResult();
        Check(invalidAttestation.Status == SingingAlignmentExecutionStatus.Rejected &&
              invalidAttestation.ReasonCode == "runner_provenance_or_output_invalid" &&
              invalidAttestationDependencies.MappingCalls == 0,
            "14K.3A-3 rejects an invalid runner attestation before mapping.");
        CheckCandidateOnly(invalidAttestation, "invalid runner attestation");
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


    private static SingingAlignmentLocalRunnerResult CreateRunnerResult(string audioHash)
    {
        const string engineId = "engine-fixture";
        var profile = new SingingAlignmentBenchmarkContract.EngineProfile(
            engineId, SingingAlignmentBenchmarkContract.EngineKind.MusicSpecificCtc,
            "model-fixture", new string('1', 40), new string('f', 64),
            "runtime-fixture", "license-fixture", true, 16000, 30,
            SupportsFullMix: true, SupportsKnownLyrics: true);
        var candidate = new SingingAlignmentBenchmarkContract.CandidateResult(
            SingingAlignmentBenchmarkContract.CurrentSchemaVersion, engineId,
            "vocal-recording-fixture", audioHash, 120, false, true, false,
            new[] { new SingingAlignmentBenchmarkContract.WordOnset("palavra", 1, 0.9, 0.9) });
        return new SingingAlignmentLocalRunnerResult(
            profile, candidate, new string('c', 64), new string('d', 64));
    }

    private sealed class ScriptedDependencies :
        ISingingAlignmentAudioIntegrityVerifier,
        ISingingAlignmentLocalRunner,
        ISingingAlignmentCandidateMappingEvaluator
    {
        private readonly SingingAlignmentAudioIntegrity[] _snapshots;
        private readonly SingingAlignmentLocalRunnerResult? _runnerResult;
        private readonly bool _mappingIsCandidate;

        public ScriptedDependencies(
            SingingAlignmentAudioIntegrity[] snapshots,
            SingingAlignmentLocalRunnerResult? runnerResult,
            bool mappingIsCandidate = false)
        {
            _snapshots = snapshots;
            _runnerResult = runnerResult;
            _mappingIsCandidate = mappingIsCandidate;
        }

        public bool IsExplicitlyEnabled => true;
        public int IntegrityCalls { get; private set; }
        public int RunnerCalls { get; private set; }
        public int MappingCalls { get; private set; }

        public Task<SingingAlignmentAudioIntegrity> InspectAsync(
            string path, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var index = IntegrityCalls++;
            if (index >= _snapshots.Length)
                throw new InvalidOperationException("Unexpected extra integrity inspection.");
            return Task.FromResult(_snapshots[index]);
        }

        public Task<SingingAlignmentLocalRunnerResult?> RunAsync(
            string vocalWavPath, string exactLyrics, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RunnerCalls++;
            return Task.FromResult(_runnerResult);
        }

        public Task<(bool IsCandidate, string ReasonCode)> EvaluateAsync(
            AiSyncIncrementalSessionContract.Session session,
            VocalToInstrumentalMapBundle map,
            SingingAlignmentBenchmarkContract.CandidateResult vocalAlignment,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            MappingCalls++;
            return Task.FromResult((_mappingIsCandidate, _mappingIsCandidate ? "mapping_candidate" : "mapping_rejected"));
        }
    }

    private static void CheckCandidateOnly(SingingAlignmentEvaluationResult result, string scenario)
    {
        Check(result.CandidateOnly && !result.PublishedToScheduler && !result.CanProject &&
              result.Receipt is null,
            $"14K.3A-3 keeps {scenario} candidate-only and non-projectable.");
    }

    private static void CheckCandidateOnlyWithReceipt(
        SingingAlignmentEvaluationResult result, string scenario)
    {
        Check(result.CandidateOnly && !result.PublishedToScheduler && !result.CanProject &&
              result.Receipt is not null,
            $"14K.3A-3 keeps {scenario} candidate-only, non-projectable, and receipt-bound.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class BlockingRunnerDependencies :
        ISingingAlignmentAudioIntegrityVerifier,
        ISingingAlignmentLocalRunner,
        ISingingAlignmentCandidateMappingEvaluator
    {
        private readonly TaskCompletionSource<bool> _runnerStarted =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _integrityCalls;
        private int _runnerCalls;
        private int _mappingCalls;

        public TaskCompletionSource<bool> RunnerStarted => _runnerStarted;
        public int IntegrityCalls => _integrityCalls;
        public int RunnerCalls => _runnerCalls;
        public int MappingCalls => _mappingCalls;
        public bool IsExplicitlyEnabled => true;

        public Task<SingingAlignmentAudioIntegrity> InspectAsync(
            string path, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _integrityCalls++;
            var vocal = path.Contains("vocal", StringComparison.OrdinalIgnoreCase);
            return Task.FromResult(vocal
                ? new SingingAlignmentAudioIntegrity(new string('a', 64), 1024, 100, 120, 48000)
                : new SingingAlignmentAudioIntegrity(new string('b', 64), 2048, 200, 120, 48000));
        }

        public async Task<SingingAlignmentLocalRunnerResult?> RunAsync(
            string vocalWavPath, string exactLyrics, CancellationToken cancellationToken)
        {
            _runnerCalls++;
            _runnerStarted.TrySetResult(true);
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return null;
        }

        public Task<(bool IsCandidate, string ReasonCode)> EvaluateAsync(
            AiSyncIncrementalSessionContract.Session session,
            VocalToInstrumentalMapBundle map,
            SingingAlignmentBenchmarkContract.CandidateResult vocalAlignment,
            CancellationToken cancellationToken)
        {
            _mappingCalls++;
            return Task.FromResult((false, "unexpected_mapping_after_cancel"));
        }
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
