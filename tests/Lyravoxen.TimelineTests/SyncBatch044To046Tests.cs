using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class SyncBatch044To046Tests
{
    public static void Run()
    {
        var repeatedA = new[] {
            Cue("graça", 0, "chorus", "chorus-1"), Cue("e", .3, "chorus", "chorus-1"),
            Cue("paz", .6, "chorus", "chorus-1"),
            Cue("graça", 10, "chorus", "chorus-2"), Cue("e", 10.3, "chorus", "chorus-2"),
            Cue("paz", 10.6, "chorus", "chorus-2")
        };
        var repeatedB = new[] {
            Cue("graça", .1, "chorus", "chorus-1"), Cue("e", .4, "chorus", "chorus-1"),
            Cue("paz", .7, "chorus", "chorus-1"),
            Cue("graça", 10.1, "chorus", "chorus-2"), Cue("e", 10.4, "chorus", "chorus-2"),
            Cue("paz", 10.7, "chorus", "chorus-2")
        };
        var repeated = VocalAlignmentComparisonService.Compare(repeatedA, repeatedB);
        Check(repeated.IsComparable && repeated.MatchedWordCount == 6,
            "04.4 preserva as duas ocorrências distintas do refrão repetido");

        var omittedOccurrence = VocalAlignmentComparisonService.Compare(repeatedA, repeatedB.Take(3).ToArray());
        Check(omittedOccurrence.IsComparable && omittedOccurrence.MissingFromVocalCount == 3,
            "04.4 detecta ocorrência inteira omitida sem cruzar refrões homônimos");

        var anchors = new[] {
            Anchor("a", 1, 1.2), Anchor("b", 10, 10.3), Anchor("c", 20, 20.5), Anchor("d", 30, 30.7)
        };
        var anchorTrust = new FixtureAnchorEvidenceTrustProvider();
        var mapWithoutTrust = VocalInstrumentalAnchorMap.Build(anchors, 32, 32);
        Check(mapWithoutTrust.Status == AnchorMapStatus.InvalidAnchors &&
            mapWithoutTrust.ReasonCode == "acoustic_evidence_trust_provider_required",
            "04.5 exige provedor confiável de evidência acústica e não aceita booleano autodeclarado");

        var map = VocalInstrumentalAnchorMap.Build(anchors, 32, 32, anchorTrust);
        Check(map.Status == AnchorMapStatus.Mapped && map.Coverage >= .8 &&
            VocalInstrumentalAnchorMap.MapTime(map, 15) is > 15 and < 16,
            "04.5 mapeia tempo por interpolação monotônica entre âncoras acústicas");

        var lexicalOnly = anchors.Select(a => a with { Evidence = null }).ToArray();
        Check(VocalInstrumentalAnchorMap.Build(lexicalOnly, 32, 32, anchorTrust).Status == AnchorMapStatus.InvalidAnchors,
            "04.5 rejeita âncoras sem artefato de evidência acústica verificável");

        var malformedEvidence = anchors.Select(a => a with
        {
            Evidence = a.Evidence! with { EvidenceArtifactSha256 = "not-a-sha256" }
        }).ToArray();
        Check(VocalInstrumentalAnchorMap.Build(malformedEvidence, 32, 32, anchorTrust).Status ==
            AnchorMapStatus.InvalidAnchors,
            "04.5 rejeita evidência com digest malformado antes de mapear timestamps");

        var mixedAudioEvidence = anchors.Select((a, index) => index == 1
            ? a with { Evidence = a.Evidence! with { VocalAudioSha256 = new string('d', 64) } }
            : a).ToArray();
        var mixedAudioReport = VocalInstrumentalAnchorMap.Build(mixedAudioEvidence, 32, 32, anchorTrust);
        Check(mixedAudioReport.Status == AnchorMapStatus.InvalidAnchors &&
            mixedAudioReport.ReasonCode == "acoustic_evidence_session_mismatch",
            "04.5 rejeita âncoras provenientes de hashes de áudio diferentes");

        var crossed = new[] { Anchor("a", 1, 1), Anchor("b", 10, 22), Anchor("c", 20, 21) };
        Check(VocalInstrumentalAnchorMap.Build(crossed, 30, 30, anchorTrust).Status == AnchorMapStatus.InvalidAnchors,
            "04.5 rejeita mapa temporal não monotônico");

        Check(VocalInstrumentalAnchorMap.MapTime(map, .5) is null,
            "04.5 não extrapola fora da faixa coberta pelas âncoras");

        var e1 = Engine("engine-a", 0);
        var e2 = Engine("engine-b", .025);
        var consensus = AlignmentEngineConsensusService.Compare(new[] { e1, e2 }, 3);
        Check(consensus.Status == AlignmentConsensusStatus.Consensus &&
            consensus.P95BoundaryDisagreementMilliseconds <= 80 && !consensus.ProducesMergedTimeline,
            "04.6 reconhece consenso sem fundir nem fazer média dos timestamps");

        var e3 = Engine("engine-c", .4);
        var divergent = AlignmentEngineConsensusService.Compare(new[] { e1, e3 }, 3);
        Check(divergent.Status == AlignmentConsensusStatus.Divergent &&
            divergent.MaximumBoundaryDisagreementMilliseconds >= 400,
            "04.6 identifica divergência temporal elevada entre motores");

        var tokenConflict = Engine("engine-conflict", 0, "outra");
        Check(AlignmentEngineConsensusService.Compare(new[] { e1, tokenConflict }, 3).Status ==
            AlignmentConsensusStatus.Divergent,
            "04.6 sinaliza conflito lexical entre motores sem média cega");

        var omittedFirst = new AlignmentEngineTimeline("engine-omission", "1.0",
            new[] { "e", "paz" }.Select((word, index) => new WordCue
            {
                Text = word, StartSeconds = index + 1 + .025, EndSeconds = index + 1 + .225
            }).ToArray());
        var omissionAware = AlignmentEngineConsensusService.Compare(new[] { e1, omittedFirst }, 3);
        Check(omissionAware.Status == AlignmentConsensusStatus.Divergent &&
            omissionAware.ComparedWordCount == 2 && omissionAware.TokenConflictCount == 1 &&
            omissionAware.Coverage < .8 &&
            omissionAware.P95BoundaryDisagreementMilliseconds < 30,
            "04.6 alinha por sequência e não compara por índice após omissão inicial");
        var reversedOmission = AlignmentEngineConsensusService.Compare(new[] { omittedFirst, e1 }, 3);
        Check(reversedOmission.Status == AlignmentConsensusStatus.Divergent &&
            reversedOmission.ComparedWordCount == 2 && reversedOmission.TokenConflictCount == 1 &&
            reversedOmission.P95BoundaryDisagreementMilliseconds < 30,
            "04.6 mantém o alinhamento correto mesmo quando a ordem dos motores é invertida");

        var fullSecond = Engine("engine-full-second", .01);
        var threeEngineForward = AlignmentEngineConsensusService.Compare(new[] { e1, fullSecond, omittedFirst }, 3);
        var threeEngineReverse = AlignmentEngineConsensusService.Compare(new[] { omittedFirst, fullSecond, e1 }, 3);
        Check(threeEngineForward.ComparedWordCount == 2 && threeEngineReverse.ComparedWordCount == 2 &&
            threeEngineForward.TokenConflictCount == 2 && threeEngineReverse.TokenConflictCount == 2 &&
            Math.Abs(threeEngineForward.Coverage - threeEngineReverse.Coverage) < .000001 &&
            Math.Abs(threeEngineForward.P95BoundaryDisagreementMilliseconds!.Value -
                     threeEngineReverse.P95BoundaryDisagreementMilliseconds!.Value) < .001,
            "04.6 compara todos os pares e mantém o resultado independente da ordem dos três motores");

        var insertedMiddle = new AlignmentEngineTimeline("engine-insert", "1.0", new[]
        {
            new WordCue { Text = "graça", StartSeconds = 0, EndSeconds = .2 },
            new WordCue { Text = "aleluia", StartSeconds = .5, EndSeconds = .7 },
            new WordCue { Text = "e", StartSeconds = 1, EndSeconds = 1.2 },
            new WordCue { Text = "paz", StartSeconds = 2, EndSeconds = 2.2 }
        });
        var insertionReport = AlignmentEngineConsensusService.Compare(new[] { e1, insertedMiddle }, 3);
        Check(insertionReport.Status == AlignmentConsensusStatus.Divergent &&
            insertionReport.ComparedWordCount == 3 && insertionReport.TokenConflictCount == 1 &&
            insertionReport.P95BoundaryDisagreementMilliseconds < 1,
            "04.6 identifica inserção sem deslocar os timestamps das palavras seguintes");

        var duplicateEngine = AlignmentEngineConsensusService.Compare(new[] { e1, e1 }, 3);
        Check(duplicateEngine.Status == AlignmentConsensusStatus.InsufficientEvidence &&
            duplicateEngine.Issues.Contains("engine_ids_must_be_unique_per_comparison"),
            "04.6 rejeita o mesmo engine_id repetido na comparação");

        var partialIdentity = new AlignmentEngineTimeline("engine-partial", "1.0", new[]
        {
            new WordCue { Text = "graça", StartSeconds = 0, EndSeconds = .2, SectionId = "verse", Layer = "lead" }
        });
        var partialIdentityReport = AlignmentEngineConsensusService.Compare(new[] { e1, partialIdentity }, 3);
        Check(partialIdentityReport.Status == AlignmentConsensusStatus.InsufficientEvidence &&
            partialIdentityReport.Issues.Contains("incomplete_occurrence_identity"),
            "04.6 abstém quando identidade de ocorrência é fornecida parcialmente");

        var largeTimeline = Enumerable.Range(0, 1001).Select(index => new WordCue
        {
            Text = "palavra" + index, StartSeconds = index * .25, EndSeconds = index * .25 + .1
        }).ToArray();
        var budgetReport = AlignmentEngineConsensusService.Compare(new[]
        {
            new AlignmentEngineTimeline("engine-large-a", "1.0", largeTimeline),
            new AlignmentEngineTimeline("engine-large-b", "1.0", largeTimeline)
        }, 1001);
        Check(budgetReport.Status == AlignmentConsensusStatus.InsufficientEvidence &&
            budgetReport.Issues.Contains("sequence_alignment_budget_exceeded"),
            "04.6 respeita orçamento de memória e abstém em sequências extensas");

        var repeatedIdentityA = new AlignmentEngineTimeline("engine-repeat-a", "1.0", new[]
        {
            Cue("santo", 1, "chorus", "chorus-1"), Cue("santo", 2, "chorus", "chorus-1"),
            Cue("santo", 10, "chorus", "chorus-2")
        });
        var repeatedIdentityB = new AlignmentEngineTimeline("engine-repeat-b", "1.0", new[]
        {
            Cue("santo", 1.02, "chorus", "chorus-1"), Cue("santo", 10.02, "chorus", "chorus-2")
        });
        var repeatedIdentity = AlignmentEngineConsensusService.Compare(
            new[] { repeatedIdentityA, repeatedIdentityB }, 3);
        Check(repeatedIdentity.ComparedWordCount == 2 && repeatedIdentity.TokenConflictCount == 1,
            "04.6 preserva identidade das ocorrências ao comparar palavras repetidas");

        var indexedLyrics = "[Verso 1]\nGraça e paz\n\n[Refrão]\nSanto, santo\n\n[Refrão]\nSanto, santo";
        var indexedWords = LyricOccurrenceIndexer.Index(indexedLyrics);
        Check(indexedWords.Count == 7 &&
              indexedWords[0].SectionId == "verso1" &&
              indexedWords[0].OccurrenceId == "verso1_01" &&
              indexedWords[3].SectionId == "refrao" &&
              indexedWords[3].OccurrenceId == "refrao_01" &&
              indexedWords[5].OccurrenceId == "refrao_02",
            "04.4 indexa seções repetidas como ocorrências distintas sem tratar cabeçalhos como letra");
        Check(indexedLyrics.Substring(indexedWords[0].CharacterStart, indexedWords[0].CharacterLength) == "Graça" &&
              indexedWords.Where(word => word.SectionId == "refrao").All(word => word.SectionIndex == 2 || word.SectionIndex == 3),
            "04.4 preserva offsets originais e índice da seção em palavras indexadas");

        var crlfLyrics = "[Verso 1]\r\nLuz\r\n\r\n[Verso 2]\r\nPaz";
        var crlfWords = LyricOccurrenceIndexer.Index(crlfLyrics);
        Check(crlfWords.Count == 2 && crlfWords[1].StanzaIndex == 1 &&
              crlfWords[1].SectionId == "verso2" && crlfWords[1].OccurrenceId == "verso2_01",
            "04.4 mantém stanza e identidade de seção em letras CRLF");
    }

    private static WordCue Cue(string text, double start, string section, string occurrence) => new()
    {
        Text = text, StartSeconds = start, EndSeconds = start + .2,
        SectionId = section, OccurrenceId = occurrence, Layer = "lead"
    };

    private static AcousticAlignmentAnchor Anchor(string id, double vocal, double instrumental) =>
        new(id, vocal, instrumental, .95, new AcousticAnchorEvidence(
            "fixture-producer", "0.0-test", "fixture-method",
            new string('a', 64), new string('b', 64), new string('c', 64)));

    private sealed class FixtureAnchorEvidenceTrustProvider : IAcousticAnchorEvidenceTrustProvider
    {
        public bool IsTrusted(AcousticAnchorEvidence evidence) =>
            evidence.ProducerId == "fixture-producer" &&
            evidence.ProducerVersion == "0.0-test" &&
            evidence.MethodId == "fixture-method" &&
            IsSha256(evidence.VocalAudioSha256) &&
            IsSha256(evidence.InstrumentalAudioSha256) &&
            IsSha256(evidence.EvidenceArtifactSha256);

        private static bool IsSha256(string? value) =>
            value is { Length: 64 } && value.All(Uri.IsHexDigit);
    }

    private static AlignmentEngineTimeline Engine(string id, double shift, string? third = null) =>
        new(id, "1.0", new[] { "graça", "e", third ?? "paz" }.Select((word, index) =>
            new WordCue { Text = word, StartSeconds = index + shift, EndSeconds = index + shift + .2 }).ToArray());

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
