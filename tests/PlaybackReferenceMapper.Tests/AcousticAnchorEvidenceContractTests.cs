using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class AcousticAnchorEvidenceContractTests
{
    public static void Run()
    {
        CheckExtensiblePcmHeader();
        CheckRiffChunkBoundaries();
        var fixture = BuildCandidateArtifact();
        Check(fixture.Result.IsComparable && fixture.Result.NeedsReview &&
              fixture.Result.ReasonCode == "candidate_artifact_requires_external_signature_and_human_review" &&
              fixture.Result.Candidates.Count == 4 &&
              fixture.Result.EvidenceArtifactSha256.Length == 64,
            "14C.1 producer emits two-boundary events per segment as unsigned review-only candidates");

        // Fractional frame endpoints must produce identical event IDs and
        // canonical evidence on pt-BR and en-US installations.
        Check(fixture.Result.Candidates.Any(candidate =>
                candidate.SourceTimeSeconds != Math.Truncate(candidate.SourceTimeSeconds) ||
                candidate.TargetTimeSeconds != Math.Truncate(candidate.TargetTimeSeconds)),
            "14C reproducibility fixture contains fractional anchor times");
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
            var brazilian = BuildCandidateArtifact().Result;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var english = BuildCandidateArtifact().Result;
            Check(brazilian.IsComparable && english.IsComparable &&
                  brazilian.Candidates.Select(c => (c.SourceEventId, c.TargetEventId))
                      .SequenceEqual(english.Candidates.Select(c => (c.SourceEventId, c.TargetEventId))) &&
                  brazilian.EvidenceArtifactJson == english.EvidenceArtifactJson &&
                  brazilian.EvidenceArtifactSha256 == english.EvidenceArtifactSha256,
                "14C evidence identity and bytes are invariant across pt-BR and en-US");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        using (var cancelledProducer = new CancellationTokenSource())
        {
            cancelledProducer.Cancel();
            var cancellationObserved = false;
            try
            {
                AcousticAnchorCandidateProducer.ProduceFromFrames(
                    "14c1-cancelled-session", Hash("cancelled-source"), Hash("cancelled-target"),
                    fixture.Source, fixture.Target,
                    new[]
                    {
                        new VocalReferenceSegment("verse", "verse-1", 0, 2),
                        new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
                    },
                    cancellationToken: cancelledProducer.Token);
            }
            catch (OperationCanceledException)
            {
                cancellationObserved = true;
            }
            Check(cancellationObserved,
                "14M.3 candidate producer honors cancellation before alignment and emits no artifact");
        }

        var anchors = BuildAnchors(fixture.Result);
        Check(AcousticAnchorEvidenceArtifactValidator.TryValidate(
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                fixture.Result.SessionId, fixture.Result.ProducerId, fixture.Result.ProducerVersion,
                fixture.Result.MethodId, fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                anchors, out var validArtifactReason) && string.IsNullOrEmpty(validArtifactReason),
            "14C.1 canonical artifact validates exact session, audio hashes and candidate fields");

        var alteredArtifact = fixture.Result.EvidenceArtifactJson + " ";
        Check(!AcousticAnchorEvidenceArtifactValidator.TryValidate(
                alteredArtifact, fixture.Result.EvidenceArtifactSha256,
                fixture.Result.SessionId, fixture.Result.ProducerId, fixture.Result.ProducerVersion,
                fixture.Result.MethodId, fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                anchors, out var alteredArtifactReason) &&
              alteredArtifactReason == "acoustic_artifact_sha256_mismatch",
            "14C.1 rejects byte-level artifact tampering");

        Check(!AcousticAnchorEvidenceArtifactValidator.TryValidate(
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                "another-session", fixture.Result.ProducerId, fixture.Result.ProducerVersion,
                fixture.Result.MethodId, fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                anchors, out var sessionReason) &&
              sessionReason == "acoustic_artifact_identity_mismatch",
            "14C.1 rejects cross-session artifact reuse");

        var wrongEventFingerprint = anchors.Select(anchor =>
            anchor with { FingerprintSha256 = Hash("wrong-event-fingerprint") }).ToArray();
        Check(!AcousticAnchorEvidenceArtifactValidator.TryValidate(
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                fixture.Result.SessionId, fixture.Result.ProducerId, fixture.Result.ProducerVersion,
                fixture.Result.MethodId, fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                wrongEventFingerprint, out var wrongFingerprintReason) &&
              wrongFingerprintReason == "acoustic_artifact_anchor_fields_mismatch",
            "14C.1 rejects event fingerprint substitution independently of artifact SHA");

        var missingEvidence = anchors.Select(anchor => anchor with { Evidence = null }).ToArray();
        var noProvider = VocalToInstrumentalAnchorMapper.Map(
            BuildCues(), missingEvidence, 6, 10, (IAcousticAnchorPairEvidenceTrustProvider?)null);
        Check(noProvider.Status == VocalToInstrumentalTransferStatus.Blocked &&
              noProvider.Issues.Contains("acoustic_anchor_evidence_trust_provider_required") &&
              noProvider.Issues.Contains("anchor_lacks_independent_acoustic_provenance"),
            "14C.1 fails closed when trust provider and signed evidence are absent");

        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var publicKey = Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
        var now = DateTimeOffset.UtcNow;
        var signedAnchors = anchors.Select(anchor => anchor with
        {
            Evidence = BuildSignedEvidence(anchor, fixture.Result, key, now, now.AddHours(1))
        }).ToArray();
        using var trustedProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["test-ephemeral"] = publicKey }, nowUtc: now);
        Check(signedAnchors.All(anchor => trustedProvider.IsTrusted(anchor.Evidence!)),
            "14C.1 accepts correctly signed evidence with an ephemeral test key only");

        var advancingClockUtc = now;
        using var advancingClockProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["test-ephemeral"] = publicKey },
            utcNowProvider: () => advancingClockUtc);
        Check(advancingClockProvider.IsTrusted(signedAnchors[0].Evidence!),
            "14C.4 trusts a valid signature before its expiration using the injected clock");
        advancingClockUtc = now.AddHours(2);
        Check(!advancingClockProvider.IsTrusted(signedAnchors[0].Evidence!),
            "14C.4 re-evaluates current UTC on every verification and rejects a signature that expires while the provider remains alive");

        var oversizedKeyId = signedAnchors[0].Evidence! with { KeyId = new string('k', 129) };
        Check(!trustedProvider.IsTrusted(oversizedKeyId),
            "14C.4 rejects key identifiers above the bounded trust-provider contract");
        var oversizedSignature = signedAnchors[0].Evidence! with { SignatureBase64 = new string('A', 4097) };
        Check(!trustedProvider.IsTrusted(oversizedSignature),
            "14C.4 rejects oversized signature payloads before base64 decoding");

        var unknownKey = signedAnchors[0].Evidence! with { KeyId = "unprovisioned-test-key" };
        Check(!trustedProvider.IsTrusted(unknownKey),
            "14C.4 rejects signatures from key identifiers that are not provisioned");

        using var malformedAnchorProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["malformed-test-key"] = "not-base64-public-key" }, nowUtc: now);
        var malformedAnchorEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(-1), now.AddHours(1), "malformed-test-key");
        Check(!malformedAnchorProvider.IsTrusted(malformedAnchorEvidence),
            "14C.4 never promotes a malformed public key into a trust anchor even for a correctly signed payload");

        var oversizedPublicKeyEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(-1), now.AddHours(1), "oversized-public-key");
        using var oversizedPublicKeyProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["oversized-public-key"] = new string('A', 4097) }, nowUtc: now);
        Check(!oversizedPublicKeyProvider.IsTrusted(oversizedPublicKeyEvidence),
            "14C.4 rejects oversized public-key material before base64 decoding");

        var trailingKeyBytes = key.ExportSubjectPublicKeyInfo().Concat(new byte[] { 0 }).ToArray();
        var trailingKeyEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(-1), now.AddHours(1), "trailing-key-bytes");
        using var trailingKeyProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["trailing-key-bytes"] = Convert.ToBase64String(trailingKeyBytes) }, nowUtc: now);
        Check(!trailingKeyProvider.IsTrusted(trailingKeyEvidence),
            "14C.4 rejects public-key encodings with unconsumed trailing bytes");

        var longKeyId = new string('k', 129);
        var longKeyIdEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(-1), now.AddHours(1), longKeyId);
        using var longKeyIdProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { [longKeyId] = publicKey }, nowUtc: now);
        Check(!longKeyIdProvider.IsTrusted(longKeyIdEvidence),
            "14C.4 rejects overlong key identifiers even when the evidence is correctly signed");

        var conflictingClockRejected = false;
        try
        {
            using var invalidClockProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
                new Dictionary<string, string> { ["test-ephemeral"] = publicKey },
                nowUtc: now, utcNowProvider: () => now);
        }
        catch (ArgumentException)
        {
            conflictingClockRejected = true;
        }
        Check(conflictingClockRejected,
            "14C.4 rejects ambiguous fixed and dynamic UTC clock configuration");

        var disposedProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["test-ephemeral"] = publicKey }, nowUtc: now);
        disposedProvider.Dispose();
        var disposedProviderRejected = false;
        try { disposedProvider.IsTrusted(signedAnchors[0].Evidence!); }
        catch (ObjectDisposedException) { disposedProviderRejected = true; }
        Check(disposedProviderRejected,
            "14C.4 rejects trust verification after provider disposal");

        var futureEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(1), now.AddHours(1));
        Check(!trustedProvider.IsTrusted(futureEvidence),
            "14C.4 rejects evidence issued in the future even when its signature is cryptographically valid");

        var expiredAtBoundaryEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now.AddMinutes(-1), now);
        Check(!trustedProvider.IsTrusted(expiredAtBoundaryEvidence),
            "14C.4 rejects evidence exactly at its exclusive expiration boundary");

        var invalidWindowEvidence = BuildSignedEvidence(signedAnchors[0], fixture.Result, key,
            now, now);
        Check(!trustedProvider.IsTrusted(invalidWindowEvidence),
            "14C.4 rejects zero-length evidence validity windows");

        var emptySignature = signedAnchors[0].Evidence! with { SignatureBase64 = "" };
        Check(!trustedProvider.IsTrusted(emptySignature),
            "14C.4 rejects an empty signature before verification");

        var signed = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), signedAnchors, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(signed.Status == VocalToInstrumentalTransferStatus.MappedForReview &&
              signed.RequiresHumanReview && !signed.CanApplyAutomatically &&
              signed.AcceptedAnchorCount == signedAnchors.Length,
            "14C.1 maps fully signed evidence for review but never allows automatic apply");

        var modifiedEvidence = signedAnchors.Select(anchor =>
            anchor with { Evidence = anchor.Evidence! with { SourceAudioSha256 = Hash("wrong-audio") } }).ToArray();
        var tampered = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), modifiedEvidence, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(tampered.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.1 blocks audio hash changes after signing");

        var incompleteAnchors = signedAnchors[..^1];
        var incomplete = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), incompleteAnchors, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(incomplete.Status == VocalToInstrumentalTransferStatus.Blocked &&
              incomplete.Issues.Contains("acoustic_artifact_anchor_count_mismatch"),
            "14C.4 rejects partial evidence coverage for a canonical candidate artifact");

        var duplicateAnchors = signedAnchors.Concat(new[] { signedAnchors[0] }).ToArray();
        var duplicate = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), duplicateAnchors, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(duplicate.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects duplicate source/target event identities");

        var wrongProducer = signedAnchors.Select(anchor =>
            anchor with { Evidence = anchor.Evidence! with { ProducerVersion = "9.9.9" } }).ToArray();
        var producerMismatch = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), wrongProducer, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(producerMismatch.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects producer identity/version changes against the canonical artifact");

        var changedMarginEvidence = signedAnchors.Select(anchor =>
            anchor with { Evidence = anchor.Evidence! with { AmbiguityMargin = anchor.AmbiguityMargin + 0.01 } }).ToArray();
        var changedMargin = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), changedMarginEvidence, 6, 10,
            fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
            trustedProvider);
        Check(changedMargin.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects signed margin changes against canonical candidate data");

        var changedSourceEventId = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { SourceEventId = "substituted-source-event" } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), changedSourceEventId, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects source event identity substitution at the mapper boundary");

        var changedTargetEventId = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { TargetEventId = "substituted-target-event" } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), changedTargetEventId, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects target event identity substitution at the mapper boundary");

        var changedSourceTime = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { SourceTimeSeconds = anchor.SourceTimeSeconds + 0.01 } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), changedSourceTime, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects source timestamp substitution against canonical evidence");

        var changedTargetTime = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { TargetTimeSeconds = anchor.TargetTimeSeconds + 0.01 } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), changedTargetTime, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects target timestamp substitution against canonical evidence");

        var changedSimilarity = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { FeatureSimilarity = anchor.FeatureSimilarity - 0.01 } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), changedSimilarity, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects feature similarity substitution against canonical evidence");

        var wrongSectionIdentity = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { SectionId = "forged-section" } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), wrongSectionIdentity, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects section identity substitution against the canonical candidate artifact");

        var wrongOccurrenceIdentity = signedAnchors.Select((anchor, index) => index == 0
            ? anchor with { OccurrenceId = "forged-occurrence" } : anchor).ToArray();
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                BuildCues(), wrongOccurrenceIdentity, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects occurrence identity substitution against the canonical candidate artifact");

        var wrongOccurrenceCue = BuildCues();
        wrongOccurrenceCue[2].OccurrenceId = "chorus-repeat-02";
        Check(VocalToInstrumentalAnchorMapper.MapWithArtifact(
                wrongOccurrenceCue, signedAnchors, 6, 10,
                fixture.Result.EvidenceArtifactJson, fixture.Result.EvidenceArtifactSha256,
                trustedProvider).Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 refuses to interpolate a lyric cue through a different occurrence");

        var oversizedArtifact = new string(' ', AcousticAnchorEvidenceArtifactValidator.MaximumArtifactJsonCharacters + 1);
        Check(!AcousticAnchorEvidenceArtifactValidator.TryValidate(
                oversizedArtifact, fixture.Result.EvidenceArtifactSha256,
                fixture.Result.SessionId, fixture.Result.ProducerId, fixture.Result.ProducerVersion,
                fixture.Result.MethodId, fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                anchors, out var oversizedArtifactReason) &&
              oversizedArtifactReason == "acoustic_artifact_too_large",
            "14C.4 rejects oversized canonical evidence JSON before UTF-8 allocation and parsing");

        bool RejectArtifact(string json) =>
            !AcousticAnchorEvidenceArtifactValidator.TryValidate(
                json, Hash(json), fixture.Result.SessionId, fixture.Result.ProducerId,
                fixture.Result.ProducerVersion, fixture.Result.MethodId,
                fixture.Result.SourceAudioSha256, fixture.Result.TargetAudioSha256,
                anchors, out _);

        Check(RejectArtifact(string.Empty) && RejectArtifact("null") &&
              RejectArtifact("[]") && RejectArtifact("{"),
            "14C.4.3 rejects empty, null, array-root and truncated JSON artifacts");
        var missingCandidatesNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        missingCandidatesNode.Remove("Candidates");
        Check(RejectArtifact(missingCandidatesNode.ToJsonString()),
            "14C.4.3 rejects artifacts with a missing candidate collection");
        var wrongCandidatesNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        wrongCandidatesNode["Candidates"] = "not-an-array";
        Check(RejectArtifact(wrongCandidatesNode.ToJsonString()),
            "14C.4.3 rejects candidate collections with the wrong JSON type");
        var duplicateSourceNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        var duplicateSourceCandidates = duplicateSourceNode["Candidates"]!.AsArray();
        duplicateSourceCandidates[1]!["SourceEventId"] = duplicateSourceCandidates[0]!["SourceEventId"]!.GetValue<string>();
        Check(RejectArtifact(duplicateSourceNode.ToJsonString()),
            "14C.4.3 rejects duplicate source event identities in the canonical artifact");
        var duplicateTargetNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        var duplicateTargetCandidates = duplicateTargetNode["Candidates"]!.AsArray();
        duplicateTargetCandidates[1]!["TargetEventId"] = duplicateTargetCandidates[0]!["TargetEventId"]!.GetValue<string>();
        Check(RejectArtifact(duplicateTargetNode.ToJsonString()),
            "14C.4.3 rejects duplicate target event identities in the canonical artifact");
        var wrongNumericNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        wrongNumericNode["Candidates"]!.AsArray()[0]!["SourceTimeSeconds"] = "NaN";
        Check(RejectArtifact(wrongNumericNode.ToJsonString()),
            "14C.4.3 rejects numeric evidence fields encoded as strings");
        var missingCandidateNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        missingCandidateNode["Candidates"]!.AsArray().RemoveAt(0);
        Check(RejectArtifact(missingCandidateNode.ToJsonString()),
            "14C.4.3 rejects omitted canonical candidate events");
        var extraCandidateNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        extraCandidateNode["Candidates"]!.AsArray().Add(new JsonObject
        {
            ["SourceEventId"] = "vocal-extra-candidate",
            ["TargetEventId"] = "playback-extra-candidate",
            ["SourceTimeSeconds"] = 5.1,
            ["TargetTimeSeconds"] = 7.3,
            ["FeatureSimilarity"] = 0.91,
            ["AmbiguityMargin"] = 0.2,
            ["FeatureFingerprintSha256"] = Hash("extra-candidate-fingerprint"),
            ["SectionId"] = "bridge",
            ["OccurrenceId"] = "bridge-1"
        });
        Check(RejectArtifact(extraCandidateNode.ToJsonString()),
            "14C.4.3 rejects an extra candidate with otherwise unique, well-formed event identities");

        var nullCandidatesNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        nullCandidatesNode["Candidates"] = null;
        Check(RejectArtifact(nullCandidatesNode.ToJsonString()),
            "14C.4.3 rejects a null candidate collection");
        var wrongSchemaNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        wrongSchemaNode["SchemaVersion"] = "1";
        Check(RejectArtifact(wrongSchemaNode.ToJsonString()),
            "14C.4.3 rejects schema versions encoded with the wrong JSON type");
        var missingProducerNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        missingProducerNode.Remove("ProducerId");
        Check(RejectArtifact(missingProducerNode.ToJsonString()),
            "14C.4.3 rejects artifacts missing producer identity");
        var nullCandidateItemNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        nullCandidateItemNode["Candidates"]!.AsArray()[0] = null;
        Check(RejectArtifact(nullCandidateItemNode.ToJsonString()),
            "14C.4.3 rejects null candidate entries");
        var malformedFingerprintNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        malformedFingerprintNode["Candidates"]!.AsArray()[0]!["FeatureFingerprintSha256"] = "not-a-sha256";
        Check(RejectArtifact(malformedFingerprintNode.ToJsonString()),
            "14C.4.3 rejects malformed feature fingerprint digests");
        var wrongTimeNode = JsonNode.Parse(fixture.Result.EvidenceArtifactJson)!.AsObject();
        wrongTimeNode["Candidates"]!.AsArray()[0]!["TargetTimeSeconds"] = new JsonObject();
        Check(RejectArtifact(wrongTimeNode.ToJsonString()),
            "14C.4.3 rejects object-valued timestamps");

        var replayedArtifact = fixture.Result.EvidenceArtifactJson.Replace(
            fixture.Result.SessionId, "replayed-session", StringComparison.Ordinal);
        var replayedSession = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), signedAnchors, 6, 10,
            replayedArtifact, Hash(replayedArtifact), trustedProvider);
        Check(replayedSession.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects an artifact replayed under a different session identity");

        var alteredArtifactReport = VocalToInstrumentalAnchorMapper.MapWithArtifact(
            BuildCues(), signedAnchors, 6, 10,
            fixture.Result.EvidenceArtifactJson + " ",
            fixture.Result.EvidenceArtifactSha256, trustedProvider);
        Check(alteredArtifactReport.Status == VocalToInstrumentalTransferStatus.Blocked,
            "14C.4 rejects canonical artifact byte tampering at the mapper boundary");

        using var expiredProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["test-ephemeral"] = publicKey }, nowUtc: now.AddHours(2));
        Check(!expiredProvider.IsTrusted(signedAnchors[0].Evidence!),
            "14C.1 rejects expired producer signatures");
        using var revokedProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string, string> { ["test-ephemeral"] = publicKey },
            revokedKeyIds: new[] { "test-ephemeral" }, nowUtc: now);
        Check(!revokedProvider.IsTrusted(signedAnchors[0].Evidence!),
            "14C.1 rejects revoked test signing keys");
        var invalidSignature = signedAnchors[0].Evidence! with { SignatureBase64 = Convert.ToBase64String(new byte[] { 1, 2, 3 }) };
        Check(!trustedProvider.IsTrusted(invalidSignature),
            "14C.1 rejects invalid ECDSA signatures");

        var legacyFlags = anchors.Select(anchor => anchor with
        {
            IndependentlyExtracted = true,
            Evidence = null
        }).ToArray();
        var legacyOnly = VocalToInstrumentalAnchorMapper.Map(
            BuildCues(), legacyFlags, 6, 10, trustedProvider);
        Check(legacyOnly.Status == VocalToInstrumentalTransferStatus.Blocked &&
              legacyOnly.Issues.Contains("anchor_lacks_independent_acoustic_provenance"),
            "14C.1 ignores legacy IndependentlyExtracted boolean without signed provenance");
    }

    private static void CheckRiffChunkBoundaries()
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-riff-boundary-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            byte[] Chunk(string id, byte[] data, bool pad = true)
            {
                using var memory = new MemoryStream();
                using var writer = new BinaryWriter(memory);
                writer.Write(Encoding.ASCII.GetBytes(id));
                writer.Write((uint)data.Length);
                writer.Write(data);
                if (pad && data.Length % 2 != 0) writer.Write((byte)0);
                return memory.ToArray();
            }
            using var format = new MemoryStream();
            using (var writer = new BinaryWriter(format, Encoding.ASCII, leaveOpen: true))
            {
                writer.Write((ushort)1);
                writer.Write((ushort)1);
                writer.Write(8000u);
                writer.Write(8000u);
                writer.Write((ushort)1);
                writer.Write((ushort)8);
            }
            var fmt = Chunk("fmt ", format.ToArray());
            var data = Chunk("data", new byte[] { 128, 129, 130 });
            var junk = Chunk("JUNK", new byte[] { 1 });
            var cases = new (byte[] Body, string? Expected)[]
            {
                (fmt.Concat(data).ToArray(), null),
                (fmt.Concat(data).Concat(junk).ToArray(), null),
                (fmt.Concat(Chunk("data", new byte[] { 128, 129, 130 }, false)).ToArray(), "wav_truncated"),
                (fmt.Concat(data).Concat(data).ToArray(), "wav_invalid"),
                (fmt.Concat(fmt).Concat(data).ToArray(), "wav_invalid"),
                (fmt.Concat(data).Concat(new byte[] { 1, 2 }).ToArray(), "wav_invalid"),
                (fmt.Concat(data).Concat(Chunk("JUNK", new byte[] { 1 }, false)).ToArray(), "wav_truncated")
            };
            for (var i = 0; i < cases.Length; i++)
            {
                var path = Path.Combine(root, $"case-{i}.wav");
                using (var writer = new BinaryWriter(File.Create(path)))
                {
                    writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                    writer.Write((uint)(4 + cases[i].Body.Length));
                    writer.Write(Encoding.ASCII.GetBytes("WAVE"));
                    writer.Write(cases[i].Body);
                }
                Check(AcousticAnchorCandidateProducer.ValidateWavPcm(path, CancellationToken.None) == cases[i].Expected,
                    $"14C RIFF validates complete chunk sequence and padding, case {i}");
            }
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static void CheckExtensiblePcmHeader()
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-pcm-header-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var pcm = new Guid("00000001-0000-0010-8000-00aa00389b71");
            var fakePcm = new Guid("12340001-0000-0010-8000-00aa00389b71");
            var floating = new Guid("00000003-0000-0010-8000-00aa00389b71");
            var cases = new (Guid SubFormat, ushort ExtensionSize, ushort ValidBits, string? Expected)[]
            {
                (pcm, 22, 16, null),
                (fakePcm, 22, 16, "not_pcm"),
                (floating, 22, 16, "not_pcm"),
                (pcm, 21, 16, "wav_invalid"),
                (pcm, 23, 16, "wav_invalid"),
                (pcm, 22, 17, "wav_invalid")
            };
            for (var index = 0; index < cases.Length; index++)
            {
                var item = cases[index];
                var path = Path.Combine(root, $"case-{index}.wav");
                using (var writer = new BinaryWriter(File.Create(path)))
                {
                    writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                    writer.Write(64u);
                    writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(40u);
                    writer.Write((ushort)0xFFFE);
                    writer.Write((ushort)1);
                    writer.Write(8000u);
                    writer.Write(16000u);
                    writer.Write((ushort)2);
                    writer.Write((ushort)16);
                    writer.Write(item.ExtensionSize);
                    writer.Write(item.ValidBits);
                    writer.Write(4u);
                    writer.Write(item.SubFormat.ToByteArray());
                    writer.Write(Encoding.ASCII.GetBytes("data"));
                    writer.Write(4u);
                    writer.Write(new byte[4]);
                }
                Check(AcousticAnchorCandidateProducer.ValidateWavPcm(path, CancellationToken.None) == item.Expected,
                    $"14C extensible PCM validates complete subformat and declared extension, case {index}");
            }
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static (AcousticAnchorCandidateProductionResult Result, TemporalChromaFrame[] Source,
        TemporalChromaFrame[] Target) BuildCandidateArtifact()
    {
        var source = Enumerable.Range(0, 8).Select(i => Frame(i, PatternA(i)))
            .Concat(Enumerable.Range(0, 8).Select(i => Frame(i + 12, PatternB(i))))
            .ToArray();
        var target = new List<TemporalChromaFrame>();
        for (var i = 0; i < 16; i++) target.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) target.Add(Frame(16 + i, PatternA(i)));
        for (var i = 24; i < 28; i++) target.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) target.Add(Frame(28 + i, PatternB(i)));
        for (var i = 36; i < 48; i++) target.Add(Frame(i, Distractor(i)));
        var targetFrames = target.ToArray();
        var segments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var result = AcousticAnchorCandidateProducer.ProduceFromFrames(
            "14c1-ephemeral-session", Hash("authorized-test-source"), Hash("authorized-test-target"),
            source, targetFrames, segments, minimumSimilarity: 0.78, minimumMargin: 0.10, minimumReferenceFrames: 6);
        return (result, source, targetFrames);
    }

    private static AcousticAnchorPair[] BuildAnchors(AcousticAnchorCandidateProductionResult result)
        => result.Candidates.Select(candidate =>
        {
            var evidence = new AcousticAnchorPairEvidence(
                result.SessionId, result.ProducerId, result.ProducerVersion, result.MethodId,
                result.SourceAudioSha256, result.TargetAudioSha256, result.EvidenceArtifactSha256,
                SourceEventId: candidate.SourceEventId, TargetEventId: candidate.TargetEventId,
                SourceTimeSeconds: candidate.SourceTimeSeconds, TargetTimeSeconds: candidate.TargetTimeSeconds,
                FeatureSimilarity: candidate.FeatureSimilarity, AmbiguityMargin: candidate.AmbiguityMargin,
                FingerprintSha256: candidate.FeatureFingerprintSha256,
                SectionId: candidate.SectionId, OccurrenceId: candidate.OccurrenceId);
            return new AcousticAnchorPair(
                candidate.SourceEventId, candidate.TargetEventId,
                candidate.SourceTimeSeconds, candidate.TargetTimeSeconds,
                candidate.FeatureSimilarity, candidate.AmbiguityMargin,
                candidate.FeatureFingerprintSha256, false, evidence,
                candidate.SectionId, candidate.OccurrenceId);
        }).ToArray();

    private static AcousticAnchorPairEvidence BuildSignedEvidence(
        AcousticAnchorPair anchor, AcousticAnchorCandidateProductionResult result,
        ECDsa key, DateTimeOffset issued, DateTimeOffset expires,
        string keyId = "test-ephemeral")
    {
        var featureHash = JsonDocument.Parse(result.EvidenceArtifactJson).RootElement
            .GetProperty("Candidates").EnumerateArray()
            .First(candidate => candidate.GetProperty("SourceEventId").GetString() == anchor.SourceEventId)
            .GetProperty("FeatureFingerprintSha256").GetString()!;
        var evidence = new AcousticAnchorPairEvidence(
            result.SessionId, result.ProducerId, result.ProducerVersion, result.MethodId,
            result.SourceAudioSha256, result.TargetAudioSha256, result.EvidenceArtifactSha256,
            KeyId: keyId, IssuedAtUtc: issued, ExpiresAtUtc: expires,
            SourceEventId: anchor.SourceEventId, TargetEventId: anchor.TargetEventId,
            SourceTimeSeconds: anchor.SourceTimeSeconds, TargetTimeSeconds: anchor.TargetTimeSeconds,
            FeatureSimilarity: anchor.FeatureSimilarity, AmbiguityMargin: anchor.AmbiguityMargin,
            FingerprintSha256: featureHash, SectionId: anchor.SectionId, OccurrenceId: anchor.OccurrenceId);
        var signature = key.SignData(
            SignedAcousticAnchorPairEvidenceTrustProvider.BuildSigningPayload(evidence),
            HashAlgorithmName.SHA256);
        return evidence with { SignatureBase64 = Convert.ToBase64String(signature) };
    }

    private static WordCue[] BuildCues() => new[]
    {
        new WordCue { StartSeconds = 0.1, EndSeconds = 0.2, Text = "primeira", SectionId = "verse", OccurrenceId = "verse-1" },
        new WordCue { StartSeconds = 1.0, EndSeconds = 1.1, Text = "segunda", SectionId = "verse", OccurrenceId = "verse-1" },
        new WordCue { StartSeconds = 3.1, EndSeconds = 3.2, Text = "terceira", SectionId = "chorus", OccurrenceId = "chorus-1" }
    };

    private static TemporalChromaFrame Frame(int index, double[] values)
        => new(index * 0.25, index * 0.25 + 0.20, values);

    private static double[] PatternA(int i)
    {
        var values = new double[12];
        values[(i * 5 + 2) % 12] = 0.8;
        values[(i * 7 + 6) % 12] = 0.4;
        return Normalize(values);
    }

    private static double[] PatternB(int i)
    {
        var values = new double[12];
        values[(i * 4 + 1) % 12] = 0.75;
        values[(i * 9 + 8) % 12] = 0.5;
        return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12];
        values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2;
        return Normalize(values);
    }

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(value => value * value));
        return values.Select(value => value / norm).ToArray();
    }

    private static string Hash(string value)
        => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
