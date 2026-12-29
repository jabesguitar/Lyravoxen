using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Services;

internal static class VocalInstrumentalTransferEvaluatorTests
{
    public static void Run(Action<bool, string> assert)
    {
        var groundTruth = CreateGroundTruth();
        CheckStrictCorpusJson(groundTruth, assert);
        var perfect = new[]
        {
            Candidate("c-v1", "c-i1", 1.02, 1.21, "verse", "occ-1"),
            Candidate("c-v2", "c-i2", 2.02, 2.33, "verse", "occ-1"),
            Candidate("c-v3", "c-i3", 3.02, 3.43, "chorus", "occ-2"),
            Candidate("c-v4", "c-i4", 4.02, 4.45, "chorus", "occ-2")
        };
        var exact = VocalInstrumentalTransferEvaluator.Evaluate(perfect, groundTruth, 0.10);
        assert(exact.IsComparable && exact.MatchedEventCount == 4 &&
               exact.OmissionCount == 0 && exact.ExtraCount == 0 &&
               Math.Abs(exact.CoveragePercent - 100d) < 0.0001,
            "14B.3 compares four candidate anchors to adjudicated ground truth one-to-one");
        assert(exact.MedianAbsoluteTargetErrorMilliseconds is { } median &&
               Math.Abs(median - 30d) < 0.001 &&
               exact.P95AbsoluteTargetErrorMilliseconds is { } p95 &&
               Math.Abs(p95 - 50d) < 0.001 &&
               exact.MaximumAbsoluteTargetErrorMilliseconds is { } maximum &&
               Math.Abs(maximum - 50d) < 0.001 &&
               exact.DriftMillisecondsPerMinute is { } drift &&
               Math.Abs(drift - 800d) < 0.001,
            "14B.3 calculates P50, P95, maximum target error and signed drift in ms/min");
        assert(exact.Occurrences.Count == 2 &&
               exact.Occurrences.All(item => item.MatchedEventCount == 2),
            "14B.3 reports metrics independently for each section occurrence");
        assert(exact.DiagnosticOnly && exact.RequiresHumanReview &&
               !exact.CanApplyAutomatically && !exact.IsAcousticAcceptanceEvidence,
            "14B.3 cannot promote candidates, create playback cues or satisfy an acceptance gate");
        var production = CreateProductionResult(
            perfect, groundTruth.Recording!.VocalAudioSha256, groundTruth.Recording.InstrumentalAudioSha256);
        var fromProduction = VocalInstrumentalTransferEvaluator.Evaluate(production, groundTruth, 0.10);
        assert(fromProduction.IsComparable && fromProduction.MatchedEventCount == 4 &&
               fromProduction.CandidateSessionId == "fixture-session-14b3" &&
               fromProduction.CandidateProducerId == AcousticAnchorCandidateProducer.ProducerId &&
               fromProduction.SourceAudioSha256 == groundTruth.Recording.VocalAudioSha256 &&
               fromProduction.TargetAudioSha256 == groundTruth.Recording.InstrumentalAudioSha256,
            "14B.3 evaluates the real producer result and preserves candidate/audio provenance");

        using (var cancelledListEvaluation = new CancellationTokenSource())
        {
            cancelledListEvaluation.Cancel();
            var cancelled = false;
            try
            {
                VocalInstrumentalTransferEvaluator.Evaluate(
                    perfect, groundTruth, cancellationToken: cancelledListEvaluation.Token);
            }
            catch (OperationCanceledException) { cancelled = true; }
            assert(cancelled, "14B.3 evaluator honors cancellation inside the direct candidate-list overload");
        }
        using (var cancelledProductionEvaluation = new CancellationTokenSource())
        {
            cancelledProductionEvaluation.Cancel();
            var cancelled = false;
            try
            {
                VocalInstrumentalTransferEvaluator.Evaluate(
                    production, groundTruth, cancellationToken: cancelledProductionEvaluation.Token);
            }
            catch (OperationCanceledException) { cancelled = true; }
            assert(cancelled, "14B.3 evaluator honors cancellation inside the producer-result overload");
        }

        // Independent occurrences still describe one chronological vocal/playback map.
        // Reversing the input list alone is harmless; reversing the target order is not.
        var reordered = VocalInstrumentalTransferEvaluator.Evaluate(perfect.Reverse().ToArray(), groundTruth, 0.10);
        assert(reordered.IsComparable && reordered.MatchedEventCount == 4,
            "14B.3 accepts unordered input when both audio timelines remain monotonic");

        var crossedTargets = new[] { 3.43, 4.45, 1.21, 2.33 };
        var crossed = perfect.Select((item, index) => item with
        {
            TargetTimeSeconds = crossedTargets[index]
        }).ToArray();
        var crossedReport = VocalInstrumentalTransferEvaluator.Evaluate(crossed, groundTruth, 0.10);
        assert(!crossedReport.IsComparable &&
               crossedReport.ReasonCode == "candidate_event_order_not_monotonic" &&
               crossedReport.ReferenceCoveragePercent is null && crossedReport.Matches.Count == 0,
            "14B.3 rejects target inversion across individually monotonic occurrences");

        var crossedProduction = CreateProductionResult(
            crossed, groundTruth.Recording!.VocalAudioSha256, groundTruth.Recording.InstrumentalAudioSha256);
        var crossedProductionReport = VocalInstrumentalTransferEvaluator.Evaluate(crossedProduction, groundTruth, 0.10);
        assert(!crossedProductionReport.IsComparable &&
               crossedProductionReport.ReasonCode == "candidate_event_order_not_monotonic",
            "14B.3 rejects globally crossed producer evidence even when its artifact hash is valid");

        var tiedTarget = perfect.Select((item, index) => index == 2
            ? item with { TargetTimeSeconds = perfect[1].TargetTimeSeconds } : item).ToArray();
        var tiedSource = perfect.Select((item, index) => index == 2
            ? item with { SourceTimeSeconds = perfect[1].SourceTimeSeconds } : item).ToArray();
        foreach (var tied in new[] { tiedTarget, tiedSource })
        {
            var tiedReport = VocalInstrumentalTransferEvaluator.Evaluate(tied, groundTruth, 0.10);
            assert(!tiedReport.IsComparable && tiedReport.ReasonCode == "candidate_event_order_not_monotonic",
                "14B.3 rejects equal source or target timestamps at occurrence boundaries");
        }

        var localInversion = perfect.Select((item, index) => index == 1
            ? item with { TargetTimeSeconds = 0.9 } : item).ToArray();
        var localInversionReport = VocalInstrumentalTransferEvaluator.Evaluate(localInversion, groundTruth, 0.10);
        assert(!localInversionReport.IsComparable &&
               localInversionReport.ReasonCode == "candidate_event_order_not_monotonic",
            "14B.3 preserves rejection of within-occurrence inversion");

        var tamperedHash = production with { EvidenceArtifactSha256 = new string('f', 64) };
        var tamperedHashReport = VocalInstrumentalTransferEvaluator.Evaluate(tamperedHash, groundTruth);
        assert(!tamperedHashReport.IsComparable &&
               tamperedHashReport.ReasonCode == "candidate_artifact_hash_mismatch",
            "14B.3 rejects producer evidence whose JSON hash has been changed");

        var changedCandidateEvents = production.Candidates.Select((item, index) =>
            index == 0 ? item with { TargetTimeSeconds = item.TargetTimeSeconds + 0.01 } : item).ToArray();
        var changedCandidateProduction = production with { Candidates = changedCandidateEvents };
        var changedCandidateReport = VocalInstrumentalTransferEvaluator.Evaluate(changedCandidateProduction, groundTruth);
        assert(!changedCandidateReport.IsComparable &&
               changedCandidateReport.ReasonCode == "candidate_artifact_json_mismatch",
            "14B.3 rejects candidate objects that no longer match their canonical JSON artifact");

        // Rehash the ambiguous JSON and bind its digest to all candidates. A mere
        // hash check cannot detect conflicting duplicate members.
        foreach (var ambiguousJson in new[]
        {
            production.EvidenceArtifactJson.Insert(1, "\"SchemaVersion\":99,"),
            production.EvidenceArtifactJson.Replace("\"SourceEventId\":\"c-v1\"",
                "\"SourceEventId\":\"wrong-first-value\",\"SourceEventId\":\"c-v1\"",
                StringComparison.Ordinal)
        })
        {
            assert(ambiguousJson != production.EvidenceArtifactJson,
                "14B.3 duplicate-member fixture actually changes canonical JSON");
            var ambiguousHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ambiguousJson))).ToLowerInvariant();
            var ambiguousProduction = production with
            {
                EvidenceArtifactJson = ambiguousJson,
                EvidenceArtifactSha256 = ambiguousHash,
                Candidates = production.Candidates.Select(item => item with { FingerprintSha256 = ambiguousHash }).ToArray()
            };
            var ambiguousReport = VocalInstrumentalTransferEvaluator.Evaluate(ambiguousProduction, groundTruth);
            assert(!ambiguousReport.IsComparable && ambiguousReport.ReasonCode == "candidate_artifact_duplicate_json_member",
                "14B.3 rejects duplicate JSON members even when final values and recomputed hashes match");

            var anchorsForArtifact = ambiguousProduction.Candidates.Select(item =>
            {
                var evidence = new AcousticAnchorPairEvidence(
                    ambiguousProduction.SessionId, ambiguousProduction.ProducerId, ambiguousProduction.ProducerVersion,
                    ambiguousProduction.MethodId, ambiguousProduction.SourceAudioSha256, ambiguousProduction.TargetAudioSha256,
                    ambiguousHash, SourceEventId: item.SourceEventId, TargetEventId: item.TargetEventId,
                    SourceTimeSeconds: item.SourceTimeSeconds, TargetTimeSeconds: item.TargetTimeSeconds,
                    FeatureSimilarity: item.FeatureSimilarity, AmbiguityMargin: item.AmbiguityMargin,
                    FingerprintSha256: item.FeatureFingerprintSha256, SectionId: item.SectionId, OccurrenceId: item.OccurrenceId);
                return new AcousticAnchorPair(item.SourceEventId, item.TargetEventId, item.SourceTimeSeconds,
                    item.TargetTimeSeconds, item.FeatureSimilarity, item.AmbiguityMargin,
                    item.FeatureFingerprintSha256, false, evidence, item.SectionId, item.OccurrenceId);
            }).ToArray();
            assert(!AcousticAnchorEvidenceArtifactValidator.TryValidate(
                    ambiguousJson, ambiguousHash, ambiguousProduction.SessionId, ambiguousProduction.ProducerId,
                    ambiguousProduction.ProducerVersion, ambiguousProduction.MethodId,
                    ambiguousProduction.SourceAudioSha256, ambiguousProduction.TargetAudioSha256,
                    anchorsForArtifact, out var duplicateReason) &&
                   duplicateReason == "acoustic_artifact_duplicate_json_member",
                "14C mapper artifact validator rejects the same ambiguous JSON before trust evaluation");
        }

        var wrongAudioProduction = CreateProductionResult(
            perfect, new string('f', 64), groundTruth.Recording.InstrumentalAudioSha256);
        var wrongAudioReport = VocalInstrumentalTransferEvaluator.Evaluate(wrongAudioProduction, groundTruth);
        assert(!wrongAudioReport.IsComparable &&
               wrongAudioReport.ReasonCode == "candidate_audio_hashes_do_not_match_ground_truth",
            "14B.3 refuses to compare candidates generated from a different vocal/instrumental audio pair");


        var omissionAndExtra = new[]
        {
            Candidate("c-v1", "c-i1", 1.02, 1.21, "verse", "occ-1"),
            Candidate("c-v2", "c-i2", 2.02, 2.33, "verse", "occ-1"),
            Candidate("extra-v", "extra-i", 3.02, 3.43, "bridge", "wrong-occurrence")
        };
        var partial = VocalInstrumentalTransferEvaluator.Evaluate(omissionAndExtra, groundTruth, 0.10);
        assert(partial.IsComparable && partial.MatchedEventCount == 2 &&
               partial.OmissionCount == 2 && partial.ExtraCount == 1 &&
               Math.Abs(partial.CoveragePercent - 50d) < 0.0001,
            "14B.3 reports omitted ground-truth events and extra candidates separately");

        var diagnosticJson = JsonSerializer.SerializeToElement(partial);
        assert(diagnosticJson.GetProperty("CoveragePercent").GetDouble() == 50d &&
               diagnosticJson.TryGetProperty("ReferenceCoveragePercent", out var referenceRate) &&
               referenceRate.GetDouble() == 50d &&
               diagnosticJson.TryGetProperty("CandidateMatchPercent", out var candidateRate) &&
               Math.Abs(candidateRate.GetDouble() - 200d / 3) < 0.0001,
            "14B.3 exports event-weighted rates alongside legacy JSON coverage");

        var verse = partial.Occurrences.Single(x => x.SectionId == "verse" && x.OccurrenceId == "occ-1");
        var chorus = partial.Occurrences.Single(x => x.SectionId == "chorus" && x.OccurrenceId == "occ-2");
        var bridge = partial.Occurrences.Single(x => x.SectionId == "bridge" && x.OccurrenceId == "wrong-occurrence");
        assert(verse.ReferenceCoveragePercent == 100 && verse.CandidateMatchPercent == 100 &&
               chorus.ReferenceCoveragePercent == 0 && chorus.CandidateMatchPercent is null &&
               bridge.ReferenceCoveragePercent is null && bridge.CandidateMatchPercent == 0 &&
               bridge.CoveragePercent == 0,
            "14B.3 distinguishes missing reference and missing candidates in occurrence rates");

        var empty = VocalInstrumentalTransferEvaluator.Evaluate(Array.Empty<AcousticAnchorCandidateEvent>(), groundTruth);
        assert(empty.IsComparable && empty.ReferenceCoveragePercent == 0 && empty.CandidateMatchPercent is null,
            "14B.3 measures reference coverage even when the candidate list is empty");

        var lines = VocalInstrumentalTransferDiagnostics.DescribeMatches(partial).ToArray();
        assert(lines.Length == 4 && lines[0].Contains("66.7% (2/3)") &&
               lines.Any(line => line.Contains("chorus/occ-2") &&
                   line.Contains("cobertura 0.0%") && line.Contains("candidatos com par n/d")) &&
               lines.Any(line => line.Contains("bridge/wrong-occurrence") &&
                   line.Contains("cobertura n/d") && line.Contains("candidatos com par 0.0%") &&
                   line.Contains("P95 n/d")),
            "14B.3 displays missing denominators independently from zero matches");

        var targets = new[] { 1.20, 2.34, 3.44, 4.40 };
        var opposing = VocalInstrumentalTransferEvaluator.Evaluate(
            perfect.Select((item, i) => item with { TargetTimeSeconds = targets[i] }).ToArray(), groundTruth);
        var trends = VocalInstrumentalTransferDiagnostics.DescribeMatches(opposing).ToArray();
        assert(opposing.DriftMillisecondsPerMinute == 0 &&
               trends.Any(line => line.Contains("verse/occ-1") && line.Contains("deriva 2400.0 ms/min")) &&
               trends.Any(line => line.Contains("chorus/occ-2") && line.Contains("deriva -2400.0 ms/min")),
            "14B.3 shows opposing local drifts even when the global drift is zero");

        var wrongOccurrence = perfect.Select(item => item with
        {
            SectionId = "bridge",
            OccurrenceId = "wrong-occurrence"
        }).ToArray();
        var wrong = VocalInstrumentalTransferEvaluator.Evaluate(wrongOccurrence, groundTruth, 0.10);
        assert(wrong.IsComparable && wrong.MatchedEventCount == 0 &&
               wrong.OmissionCount == 4 && wrong.ExtraCount == 4,
            "14B.3 never matches anchors across different section/occurrence identities");

        foreach (var sign in new[] { -1d, 1d })
        {
            foreach (var shift in new[] { 0.0999999, 0.10, 0.1000001 })
            {
                var shifted = perfect.Select((item, index) => item with
                {
                    SourceTimeSeconds = (index + 1d) + sign * shift
                }).ToArray();
                var edge = VocalInstrumentalTransferEvaluator.Evaluate(shifted, groundTruth, 0.10);
                var expectedMatches = shift <= 0.10 ? 4 : 0;
                assert(edge.IsComparable && edge.MatchedEventCount == expectedMatches &&
                       edge.OmissionCount == 4 - expectedMatches && edge.ExtraCount == 4 - expectedMatches,
                    $"14B.3 checks inclusive source tolerance at signed shift {sign * shift:R}");
            }
        }

        var outsideTolerance = new[]
        {
            Candidate("far-v", "far-i", 1.5, 1.7, "verse", "occ-1")
        };
        var far = VocalInstrumentalTransferEvaluator.Evaluate(outsideTolerance, groundTruth, 0.10);
        assert(far.IsComparable && far.MatchedEventCount == 0 &&
               far.OmissionCount == 4 && far.ExtraCount == 1,
            "14B.3 enforces the configured source-time matching tolerance");

        var farVerse = far.Occurrences.Single(x => x.SectionId == "verse" && x.OccurrenceId == "occ-1");
        assert(farVerse.ReferenceCoveragePercent == 0 && farVerse.CandidateMatchPercent == 0 &&
               farVerse.MedianAbsoluteTargetErrorMilliseconds is null,
            "14B.3 reports zero pairs without inventing a timing error");

        var oneCandidate = new[]
        {
            Candidate("single-v", "single-i", 1.5, 1.7, "verse", "occ-1")
        };
        var oneToOne = VocalInstrumentalTransferEvaluator.Evaluate(oneCandidate, groundTruth, 0.60);
        assert(oneToOne.IsComparable && oneToOne.MatchedEventCount == 1 &&
               oneToOne.OmissionCount == 3 && oneToOne.ExtraCount == 0,
            "14B.3 never reuses one candidate to satisfy multiple adjudicated events");
        assert(oneToOne.DriftMillisecondsPerMinute is null,
            "14B.3 leaves drift undefined when fewer than two matches exist");
        var singleVerse = oneToOne.Occurrences.Single(x => x.SectionId == "verse" && x.OccurrenceId == "occ-1");
        assert(singleVerse.ReferenceCoveragePercent == 50 && singleVerse.CandidateMatchPercent == 100 &&
               oneToOne.ReferenceCoveragePercent == 25 && oneToOne.CandidateMatchPercent == 100,
            "14B.3 separates occurrence rates from rates across all events");
        var greedyTrap = new[]
        {
            Candidate("early-v", "early-i", 0.1, 1.21, "verse", "occ-1"),
            Candidate("late-v", "late-i", 1.1, 2.31, "verse", "occ-1")
        };
        var optimalAssignment = VocalInstrumentalTransferEvaluator.Evaluate(greedyTrap, groundTruth, 0.95);
        assert(optimalAssignment.IsComparable && optimalAssignment.MatchedEventCount == 2 &&
               optimalAssignment.OmissionCount == 2 && optimalAssignment.ExtraCount == 0 &&
               optimalAssignment.Matches[0].CandidateSourceEventId == "early-v" &&
               optimalAssignment.Matches[0].GroundTruthSourceEventId == "gt-v1" &&
               optimalAssignment.Matches[1].CandidateSourceEventId == "late-v" &&
               optimalAssignment.Matches[1].GroundTruthSourceEventId == "gt-v2",
            "14B.3 uses maximum-cardinality monotonic matching instead of a nearest-first greedy assignment");

        var noAdjudicator = CreateGroundTruth(includeAdjudicator: false);
        var loaderRejected = VocalInstrumentalTransferEvaluator.Evaluate(perfect, noAdjudicator);
        assert(!loaderRejected.IsComparable &&
               loaderRejected.ReasonCode == "ground_truth_loader_not_successful",
            "14B.3 fails closed when the ground-truth loader rejects an annotation set");
        assert(loaderRejected.ReferenceCoveragePercent is null && loaderRejected.CandidateMatchPercent is null,
            "14B.3 returns no rates for a blocked comparison with no denominators");
        assert(!VocalInstrumentalTransferDiagnostics.DescribeMatches(loaderRejected).Any(),
            "14B.3 hides occurrence measurements for blocked evaluations");
        var forgedLoaderSuccess = new VocalInstrumentalGroundTruthLoadResult(
            true, noAdjudicator.Recording, noAdjudicator.Artifacts, 10, 10, Array.Empty<string>());
        var missingAdjudicator = VocalInstrumentalTransferEvaluator.Evaluate(perfect, forgedLoaderSuccess);
        assert(!missingAdjudicator.IsComparable &&
               missingAdjudicator.ReasonCode == "ground_truth_contract_invalid",
            "14B.3 independently revalidates two annotators and a distinct adjudicator even if loader status claims success");

        var invalidCandidate = new[]
        {
            Candidate("bad-v", "bad-i", double.NaN, 1.2, "verse", "occ-1")
        };
        var invalid = VocalInstrumentalTransferEvaluator.Evaluate(invalidCandidate, groundTruth);
        assert(!invalid.IsComparable && invalid.ReasonCode == "candidate_event_time_outside_audio",
            "14B.3 rejects non-finite candidate timestamps");

        var invalidTolerance = VocalInstrumentalTransferEvaluator.Evaluate(perfect, groundTruth, 6);
        assert(!invalidTolerance.IsComparable && invalidTolerance.ReasonCode == "source_match_tolerance_invalid",
            "14B.3 rejects unbounded matching tolerances");
    }

    private static void CheckStrictCorpusJson(
        VocalInstrumentalGroundTruthLoadResult groundTruth, Action<bool, string> assert)
    {
        var manifest = new AuthorizedSingingCorpusManifest(1, "pt-BR", "fixture-owner",
            DateTimeOffset.UnixEpoch, new[] { groundTruth.Recording! });
        var manifestJson = AuthorizedSingingCorpusManifestJson.Serialize(manifest);
        var annotationJson = VocalInstrumentalGroundTruthContract.Serialize(groundTruth.Artifacts[0].Annotation);
        assert(AuthorizedSingingCorpusManifestJson.Deserialize(manifestJson).Recordings.Count == 1 &&
               VocalInstrumentalGroundTruthContract.Deserialize(annotationJson).EventPairs.Count == 4,
            "14E strict duplicate checks preserve valid corpus and annotation round-trips");

        static bool RejectsDuplicate(Action operation)
        {
            try { operation(); }
            catch (JsonException exception)
            { return exception.Message.Contains("duplicate JSON members", StringComparison.Ordinal); }
            return false;
        }

        foreach (var malformed in new[]
        {
            manifestJson.Insert(1, "\"schemaVersion\":99,"),
            manifestJson.Insert(1, "\"\\u0073chemaVersion\":99,"),
            manifestJson.Replace("\"annotatorId\":", "\"annotatorId\":\"wrong\",\"annotatorId\":", StringComparison.Ordinal)
        })
        {
            assert(malformed != manifestJson &&
                   RejectsDuplicate(() => AuthorizedSingingCorpusManifestJson.Deserialize(malformed)),
                "14E rejects duplicate corpus manifest members including escaped and nested names");
        }

        foreach (var malformed in new[]
        {
            annotationJson.Insert(1, "\"schemaVersion\":99,"),
            annotationJson.Replace("\"sourceTimeSeconds\":", "\"sourceTimeSeconds\":999,\"sourceTimeSeconds\":", StringComparison.Ordinal)
        })
        {
            assert(malformed != annotationJson &&
                   RejectsDuplicate(() => VocalInstrumentalGroundTruthContract.Deserialize(malformed)),
                "14E rejects duplicate human annotation members including nested timestamps");
        }
    }

    private static VocalInstrumentalGroundTruthLoadResult CreateGroundTruth(bool includeAdjudicator = true)
    {
        const string recordingId = "fixture-recording-14b3";
        const string songIdentity = "fixture-song-14b3";
        const string arrangementIdentity = "fixture-arrangement-14b3";
        var vocalHash = new string('a', 64);
        var instrumentalHash = new string('b', 64);
        var pairs = new[]
        {
            new VocalInstrumentalGroundTruthEventPair("gt-v1", "gt-i1", 1.0, 1.2, "verse", "occ-1"),
            new VocalInstrumentalGroundTruthEventPair("gt-v2", "gt-i2", 2.0, 2.3, "verse", "occ-1"),
            new VocalInstrumentalGroundTruthEventPair("gt-v3", "gt-i3", 3.0, 3.4, "chorus", "occ-2"),
            new VocalInstrumentalGroundTruthEventPair("gt-v4", "gt-i4", 4.0, 4.4, "chorus", "occ-2")
        };
        var artifacts = new List<VocalInstrumentalGroundTruthArtifact>();
        var manifestAnnotations = new List<SingingCorpusAnnotation>();
        foreach (var annotator in new[] { "annotator-a", "annotator-b", "adjudicator" })
        {
            var isAdjudicated = includeAdjudicator && annotator == "adjudicator";
            var annotation = new VocalInstrumentalGroundTruthAnnotation(
                VocalInstrumentalGroundTruthContract.CurrentSchemaVersion,
                recordingId, songIdentity, arrangementIdentity, vocalHash, instrumentalHash,
                annotator, "rev-1", isAdjudicated, pairs);
            var relativePath = annotator + ".ground-truth.json";
            var bytes = Encoding.UTF8.GetBytes(VocalInstrumentalGroundTruthContract.Serialize(annotation));
            var sha = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            artifacts.Add(new VocalInstrumentalGroundTruthArtifact(relativePath, sha, annotation));
            manifestAnnotations.Add(new SingingCorpusAnnotation(
                annotator, "rev-1", relativePath, sha, isAdjudicated));
        }

        var recording = new AuthorizedSingingCorpusEntry(
            recordingId, songIdentity, arrangementIdentity,
            "vocal.wav", vocalHash, "instrumental.wav", instrumentalHash,
            "lyrics.txt", new string('c', 64), "fixture-rights-ref", "fixture-consent-ref",
            SingingCorpusSplit.Train, manifestAnnotations);
        var validation = VocalInstrumentalGroundTruthContract.Validate(recording, artifacts, 10, 10);
        return new VocalInstrumentalGroundTruthLoadResult(
            validation.IsValid, recording, artifacts, 10, 10, validation.Errors);
    }

    private static AcousticAnchorCandidateProductionResult CreateProductionResult(
        IReadOnlyList<AcousticAnchorCandidateEvent> sourceCandidates,
        string sourceAudioSha256,
        string targetAudioSha256)
    {
        const string sessionId = "fixture-session-14b3";
        var json = JsonSerializer.Serialize(new
        {
            SchemaVersion = 1,
            SessionId = sessionId,
            ProducerId = AcousticAnchorCandidateProducer.ProducerId,
            ProducerVersion = AcousticAnchorCandidateProducer.ProducerVersion,
            MethodId = AcousticAnchorCandidateProducer.MethodId,
            SourceAudioSha256 = sourceAudioSha256,
            TargetAudioSha256 = targetAudioSha256,
            Candidates = sourceCandidates.Select(item => new
            {
                item.SourceEventId, item.TargetEventId, item.SourceTimeSeconds,
                item.TargetTimeSeconds, item.FeatureSimilarity, item.AmbiguityMargin,
                item.FeatureFingerprintSha256, item.SectionId, item.OccurrenceId
            }).ToArray()
        });
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        var candidates = sourceCandidates.Select(item => item with { FingerprintSha256 = hash }).ToArray();
        return new AcousticAnchorCandidateProductionResult(
            true, true, "candidate_artifact_requires_external_signature_and_human_review",
            sessionId, AcousticAnchorCandidateProducer.ProducerId,
            AcousticAnchorCandidateProducer.ProducerVersion, AcousticAnchorCandidateProducer.MethodId,
            sourceAudioSha256, targetAudioSha256, hash, json,
            candidates, Array.Empty<PlaybackReferenceSegmentDiagnostic>());
    }

    private static AcousticAnchorCandidateEvent Candidate(
        string sourceId, string targetId, double sourceTime, double targetTime,
        string section, string occurrence) =>
        new(sourceId, targetId, sourceTime, targetTime, 0.96, 0.20,
            new string('d', 64), new string('e', 64), section, occurrence);
}
