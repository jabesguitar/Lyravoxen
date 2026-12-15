using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using NAudio.Wave;
using Lyravoxen.Services;

namespace Lyravoxen.BenchmarkRunner;

internal static class Program
{
    private const int RunCount = 3;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [STAThread]
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Any(argument => string.Equals(argument, "--self-test", StringComparison.OrdinalIgnoreCase)))
            return SelfTest();
        if (args.Any(argument => string.Equals(argument, "--help", StringComparison.OrdinalIgnoreCase)))
        {
            PrintUsage();
            return 0;
        }

        Options options;
        try { options = ParseOptions(args); }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine(exception.Message);
            PrintUsage();
            return 2;
        }

        if (args.Length == 0)
        {
            var choice = MessageBox.Show(
                "Deseja executar todas as gravações Holdout do corpus autorizado?\n\n" +
                "Sim: executar o lote Holdout completo.\n" +
                "Não: selecionar um par vocal/instrumental.\n" +
                "Cancelar: sair.",
                "Lyravoxen — Benchmark Runner",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (choice == DialogResult.Yes)
                options = options with { HoldoutBatch = true };
            else if (choice == DialogResult.Cancel)
                return 2;
        }

        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellation.Cancel();
        };

        try
        {
            if (options.HoldoutBatch)
            {
                if (options.VocalPath is not null || options.InstrumentalPath is not null)
                {
                    Console.Error.WriteLine("--holdout não pode ser combinado com --vocal ou --instrumental.");
                    return 2;
                }

                return await RunHoldoutBatchAsync(options, cancellation.Token).ConfigureAwait(false);
            }

            var vocalPath = options.VocalPath ?? PickAudioFile("Selecione a gravação vocal (WAV PCM).");
            if (string.IsNullOrWhiteSpace(vocalPath))
            {
                Console.Error.WriteLine("Seleção da gravação vocal cancelada.");
                return 2;
            }

            var instrumentalPath = options.InstrumentalPath ?? PickAudioFile("Selecione a gravação instrumental (WAV PCM).");
            if (string.IsNullOrWhiteSpace(instrumentalPath))
            {
                Console.Error.WriteLine("Seleção da gravação instrumental cancelada.");
                return 2;
            }

            if (!File.Exists(vocalPath) || !string.Equals(Path.GetExtension(vocalPath), ".wav", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine("A gravação vocal precisa ser um arquivo WAV local existente.");
                return 2;
            }

            if (!File.Exists(instrumentalPath) || !string.Equals(Path.GetExtension(instrumentalPath), ".wav", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine("A gravação instrumental precisa ser um arquivo WAV local existente.");
                return 2;
            }

            return await RunBenchmarkAsync(vocalPath, instrumentalPath, options, cancellation.Token)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("Benchmark cancelado. Nenhum resultado parcial será apresentado como completo.");
            return 130;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Falha no benchmark: {exception.GetType().Name}: {exception.Message}");
            return 1;
        }
    }

    private static int SelfTest()
    {
        var blockedEvaluation = VocalInstrumentalTransferEvaluator.Evaluate((AcousticAnchorCandidateProductionResult?)null, null);
        var holdoutOptions = ParseOptions(new[] { "--holdout" });
        if (!holdoutOptions.HoldoutBatch || holdoutOptions.HoldoutPartitionManifestValidated)
            return 1;
        var sampleRun = new BenchmarkRunSummary(
            "self-test", "cold", false, true, "self_test", 0, 0, 0, 0,
            null, null, 0, blockedEvaluation);
        // Completing three invocations does not imply usable acoustic measurements.
        if (ClassifyDiagnosticExit(Array.Empty<BenchmarkRunSummary>()) != 5 ||
            ClassifyDiagnosticExit(new[] { sampleRun, sampleRun, sampleRun }) != 5 ||
            ClassifyDiagnosticExit(new[] { sampleRun with { IsComparable = true, CandidateCount = 4 },
                sampleRun with { IsComparable = true, CandidateCount = 4 },
                sampleRun with { IsComparable = true, CandidateCount = 4 } }) != 5)
            return 1;
        var report = new BenchmarkRunnerReport(
            1,
            DateTimeOffset.UtcNow,
            "self-test",
            new string('a', 64),
            new string('b', 64),
            new string('c', 64),
            true,
            false,
            false,
            VocalInstrumentalTransferEvaluator.DefaultSourceMatchToleranceSeconds,
            false,
            AcousticAnchorCandidateProducer.ProducerId,
            AcousticAnchorCandidateProducer.ProducerVersion,
            new string('d', 64),
            "Primeira execução neste processo; o cache de arquivos do Windows não é limpo.",
            "ModelSha256 identifica o fingerprint de configuração; o produtor cromático não usa arquivo de modelo neural.",
            new[] { sampleRun });
        var json = JsonSerializer.Serialize(report, JsonOptions);
        if (!json.Contains("\"schemaVersion\": 1", StringComparison.Ordinal) ||
            !json.Contains("\"acceptanceGateEligible\": false", StringComparison.Ordinal) ||
            !json.Contains("\"isAcousticAcceptanceEvidence\": false", StringComparison.Ordinal))
            return 1;

        var sampleBatch = new HoldoutBatchReport(
            1, DateTimeOffset.UtcNow, new string('e', 64), true, true, true,
            1, 1, 0, true, false, false, Array.Empty<string>(),
            new[] { new HoldoutBatchRecordingResult("self-test", "self-test-song", "Holdout", 0, "completed", "01_self-test", null) });
        var batchJson = JsonSerializer.Serialize(sampleBatch, JsonOptions);
        var batchCsv = BuildHoldoutBatchCsv(sampleBatch.Recordings);
        var batchMarkdown = BuildHoldoutBatchMarkdown(sampleBatch);
        if (!batchJson.Contains("\"holdoutPartitionManifestValidated\": true", StringComparison.Ordinal) ||
            !batchJson.Contains("\"isAcousticAcceptanceEvidence\": false", StringComparison.Ordinal) ||
            !batchCsv.Contains("self-test", StringComparison.Ordinal) ||
            !batchMarkdown.Contains("Somente partição Holdout: True", StringComparison.Ordinal))
            return 1;

        Console.WriteLine("BENCHMARK_RUNNER_SELF_TEST_PASS");
        return 0;
    }

    private static async Task<int> RunBenchmarkAsync(
        string vocalPath,
        string instrumentalPath,
        Options options,
        CancellationToken cancellationToken)
    {
        var vocalSha256 = HashFile(vocalPath);
        var instrumentalSha256 = HashFile(instrumentalPath);
        var corpusRoot = string.IsNullOrWhiteSpace(options.CorpusRoot)
            ? LocalVocalInstrumentalGroundTruthRepository.DefaultCorpusRoot
            : options.CorpusRoot;
        var corpusMatch = LocalVocalInstrumentalGroundTruthRepository.LoadMatchingFromDirectory(
            corpusRoot, vocalSha256, instrumentalSha256);
        var groundTruth = corpusMatch.GroundTruth;

        if (!corpusMatch.IsLoaded || !corpusMatch.RightsEvidenceComplete ||
            groundTruth is null || !groundTruth.IsSuccess || string.IsNullOrWhiteSpace(corpusMatch.RecordingId))
        {
            Console.Error.WriteLine($"Corpus local não autorizado/compatível: {corpusMatch.ReasonCode}");
            foreach (var error in corpusMatch.Errors)
                Console.Error.WriteLine($"- {error}");
            Console.Error.WriteLine("O benchmark exige o par exato de WAVs e evidência de direitos no manifesto local.");
            return 3;
        }

        var adjudicated = groundTruth.Artifacts
            .Where(artifact => artifact.Annotation.IsAdjudicated)
            .Select(artifact => artifact.Annotation)
            .SingleOrDefault();
        if (adjudicated is null)
        {
            Console.Error.WriteLine("A anotação adjudicada não foi encontrada no corpus local.");
            return 3;
        }

        var segments = adjudicated.EventPairs
            .GroupBy(pair => (pair.SectionId, pair.OccurrenceId))
            .Select(group => new VocalReferenceSegment(
                group.Key.SectionId,
                group.Key.OccurrenceId,
                group.Min(pair => pair.SourceTimeSeconds),
                group.Max(pair => pair.SourceTimeSeconds)))
            .OrderBy(segment => segment.StartSeconds)
            .ToArray();

        if (segments.Length < 2 || segments.Length > 2500 ||
            segments.Any(segment => segment.EndSeconds <= segment.StartSeconds))
        {
            Console.Error.WriteLine("A anotação adjudicada não contém segmentos vocais suficientes para o produtor.");
            return 3;
        }

        var vocalDuration = ReadDuration(vocalPath);
        var instrumentalDuration = ReadDuration(instrumentalPath);
        var combinedAudioSha256 = HashText(vocalSha256 + Environment.NewLine + instrumentalSha256);
        var engineConfigurationSha256 = HashText(string.Join(Environment.NewLine,
            AcousticAnchorCandidateProducer.ProducerId,
            AcousticAnchorCandidateProducer.ProducerVersion,
            AcousticAnchorCandidateProducer.MethodId,
            "LocalAudioFingerprintService.ExtractTemporalChromaFrames",
            "hopSeconds=0.25"));

        var outputDirectory = string.IsNullOrWhiteSpace(options.OutputPath)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Lyravoxen", "BenchmarkRuns", DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"))
            : Path.GetFullPath(options.OutputPath);
        Directory.CreateDirectory(outputDirectory);

        Console.WriteLine("Benchmark local Lyravoxen — diagnóstico apenas.");
        Console.WriteLine($"Gravação: {corpusMatch.RecordingId}");
        Console.WriteLine($"Direitos completos: {corpusMatch.RightsEvidenceComplete}");
        Console.WriteLine($"Trust do host estabelecido: {corpusMatch.TrustEstablished}");
        Console.WriteLine($"Aceitação 6/9 elegível: {corpusMatch.CanSatisfyAcceptanceGate}");
        Console.WriteLine($"Segmentos adjudicados: {segments.Length}");
        Console.WriteLine($"Execuções sequenciais: {RunCount} (1 primeira + 2 aquecidas)");
        Console.WriteLine("Nenhum áudio será copiado, enviado ou incluído nos relatórios.");

        var snapshots = new List<HardwareBenchmarkRun>(RunCount);
        var summaries = new List<BenchmarkRunSummary>(RunCount);
        for (var index = 0; index < RunCount; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var runKind = index == 0 ? "cold" : "warm";
            var runId = $"local-{DateTime.UtcNow:yyyyMMddTHHmmssfffZ}-{index + 1}";
            Console.WriteLine($"Executando {index + 1}/{RunCount}: {runKind}...");

            var measurement = await HardwareBenchmarkExecutionService.MeasureAsync(
                runId,
                runKind,
                AcousticAnchorCandidateProducer.ProducerId,
                AcousticAnchorCandidateProducer.ProducerVersion,
                "in-process-chroma-extractor-no-external-worker-v1",
                combinedAudioSha256,
                engineConfigurationSha256,
                vocalDuration + instrumentalDuration,
                token => Task.Run(
                    () => AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation(
                        runId,
                        vocalPath,
                        instrumentalPath,
                        segments,
                        (path, extractionToken) =>
                        {
                            var contentSha256 = string.Equals(path, vocalPath, StringComparison.OrdinalIgnoreCase)
                                ? vocalSha256
                                : string.Equals(path, instrumentalPath, StringComparison.OrdinalIgnoreCase)
                                    ? instrumentalSha256
                                    : null;
                            return LocalAudioFingerprintService.ExtractTemporalChromaFrames(
                                path, contentSha256: contentSha256, cancellationToken: extractionToken);
                        },
                        cancellationToken: token),
                    token),
                cancellationToken).ConfigureAwait(false);

            var result = measurement.Result;
            var snapshot = measurement.Snapshot;
            var evaluation = VocalInstrumentalTransferEvaluator.Evaluate(
                result, groundTruth, cancellationToken: cancellationToken);
            snapshots.Add(snapshot);
            summaries.Add(new BenchmarkRunSummary(
                runId,
                runKind,
                result.IsComparable,
                result.NeedsReview,
                result.ReasonCode,
                result.Candidates.Count,
                result.Segments.Count,
                snapshot.ElapsedMilliseconds,
                snapshot.RealTimeFactor,
                snapshot.ProcessCpuMilliseconds,
                snapshot.ProcessPeakWorkingSetDuringRunBytes,
                snapshot.ProcessTelemetrySampleCount,
                evaluation));

            Console.WriteLine(
                $"  {result.ReasonCode}; candidatos={result.Candidates.Count}; " +
                $"tempo={snapshot.ElapsedMilliseconds:F1} ms; RTF={snapshot.RealTimeFactor:F4}");
        }

        await HardwareBenchmarkExecutionService.ExportJsonAsync(
            Path.Combine(outputDirectory, "hardware-runs.json"), snapshots, cancellationToken).ConfigureAwait(false);
        await HardwareBenchmarkExecutionService.ExportCsvAsync(
            Path.Combine(outputDirectory, "hardware-runs.csv"), snapshots, cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(
            Path.Combine(outputDirectory, "alignment-evaluation.csv"),
            BuildEvaluationCsv(summaries),
            cancellationToken).ConfigureAwait(false);

        var report = new BenchmarkRunnerReport(
            1,
            DateTimeOffset.UtcNow,
            corpusMatch.RecordingId,
            corpusMatch.ManifestSha256,
            vocalSha256,
            instrumentalSha256,
            corpusMatch.RightsEvidenceComplete,
            corpusMatch.TrustEstablished,
            corpusMatch.CanSatisfyAcceptanceGate,
            VocalInstrumentalTransferEvaluator.DefaultSourceMatchToleranceSeconds,
            options.HoldoutPartitionManifestValidated,
            AcousticAnchorCandidateProducer.ProducerId,
            AcousticAnchorCandidateProducer.ProducerVersion,
            engineConfigurationSha256,
            "Primeira execução neste processo; o cache de arquivos do Windows não é limpo.",
            "ModelSha256 identifica a configuração/versão do algoritmo, não um arquivo de modelo neural. O produtor atual usa cromagrama em processo.",
            summaries);

        await File.WriteAllTextAsync(
            Path.Combine(outputDirectory, "summary.json"),
            JsonSerializer.Serialize(report, JsonOptions),
            cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(
            Path.Combine(outputDirectory, "summary.md"),
            BuildMarkdownSummary(report),
            cancellationToken).ConfigureAwait(false);

        Console.WriteLine($"Relatórios gravados localmente em: {outputDirectory}");
        Console.WriteLine("Resultado diagnóstico: NeedsReview permanece ativo; nenhum cue/mapa foi promovido.");
        Console.WriteLine("Envie apenas os relatórios JSON/CSV para auditoria; nunca envie os arquivos de áudio.");
        var diagnosticExit = ClassifyDiagnosticExit(summaries);
        if (diagnosticExit != 0)
            Console.Error.WriteLine("Medição insuficiente: pelo menos uma rodada não produziu alinhamento e avaliação comparáveis. Relatórios preservados; nenhuma aceitação.");
        return diagnosticExit;
    }

    // Exit 0 means only that each requested diagnostic round is measurable.
    // Threshold acceptance, corpus trust and human review remain separate gates.
    private static int ClassifyDiagnosticExit(IReadOnlyList<BenchmarkRunSummary> runs) =>
        runs.Count == RunCount && runs.All(run =>
            run.IsComparable && run.NeedsReview && run.CandidateCount > 0 && run.Evaluation.IsComparable)
            ? 0 : 5;

    private static string BuildMarkdownSummary(BenchmarkRunnerReport report)
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Lyravoxen — benchmark local do produtor acústico");
        builder.AppendLine();
        builder.AppendLine($"- Recording ID: {report.RecordingId}");
        builder.AppendLine($"- Manifest SHA-256: {report.ManifestSha256}");
        builder.AppendLine($"- Vocal SHA-256: {report.VocalAudioSha256}");
        builder.AppendLine($"- Instrumental SHA-256: {report.InstrumentalAudioSha256}");
        builder.AppendLine($"- Direitos completos: {report.RightsEvidenceComplete}");
        builder.AppendLine($"- Trust do host estabelecido: {report.TrustEstablished}");
        builder.AppendLine($"- Elegível para gate de aceitação: {report.AcceptanceGateEligible}");
        builder.AppendLine($"- Tolerância de match da origem: {report.EvaluationSourceMatchToleranceSeconds:F2}s");
        builder.AppendLine($"- Partição Holdout validada pelo manifesto: {report.HoldoutPartitionManifestValidated}");
        builder.AppendLine($"- Engine: {report.EngineId} {report.EngineVersion}");
        builder.AppendLine($"- Fingerprint de configuração: {report.EngineConfigurationSha256}");
        builder.AppendLine();
        builder.AppendLine(report.ColdRunDefinition);
        builder.AppendLine(report.ModelHashNote);
        builder.AppendLine("Coverage, omissões/extras, P50/P95/máximo e drift são métricas diagnósticas contra a adjudicação; não constituem evidência de aceitação.");
        builder.AppendLine();
        builder.AppendLine("| Run | Tipo | Producer | Evaluation | Eval reason | GT | Candidate | Matched | Omit | Extra | Coverage % | P50 ms | P95 ms | Max ms | Drift ms/min | Elapsed ms | RTF | CPU ms | Peak RAM bytes | Samples |");
        builder.AppendLine("|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
        foreach (var run in report.Runs)
        {
            var evaluation = run.Evaluation;
            var available = evaluation.IsComparable;
            builder.AppendLine(
                $"| {run.RunId} | {run.RunKind} | {run.IsComparable} | {evaluation.IsComparable} | {evaluation.ReasonCode} | " +
                $"{FormatMetric(available ? evaluation.GroundTruthEventCount : null)} | " +
                $"{FormatMetric(available ? evaluation.CandidateEventCount : null)} | " +
                $"{FormatMetric(available ? evaluation.MatchedEventCount : null)} | " +
                $"{FormatMetric(available ? evaluation.OmissionCount : null)} | " +
                $"{FormatMetric(available ? evaluation.ExtraCount : null)} | " +
                $"{FormatMetric(available ? evaluation.CoveragePercent : null)} | " +
                $"{FormatMetric(available ? evaluation.MedianAbsoluteTargetErrorMilliseconds : null)} | " +
                $"{FormatMetric(available ? evaluation.P95AbsoluteTargetErrorMilliseconds : null)} | " +
                $"{FormatMetric(available ? evaluation.MaximumAbsoluteTargetErrorMilliseconds : null)} | " +
                $"{FormatMetric(available ? evaluation.DriftMillisecondsPerMinute : null)} | " +
                $"{run.ElapsedMilliseconds.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)} | " +
                $"{run.RealTimeFactor.ToString("F4", System.Globalization.CultureInfo.InvariantCulture)} | " +
                $"{FormatMetric(run.ProcessCpuMilliseconds)} | " +
                $"{run.ProcessPeakWorkingSetDuringRunBytes?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "n/a"} | " +
                $"{run.ProcessTelemetrySampleCount} |");
        }
        builder.AppendLine();
        builder.AppendLine("Evaluation reports are DiagnosticOnly=true, RequiresHumanReview=true, CanApplyAutomatically=false e IsAcousticAcceptanceEvidence=false. HoldoutPartitionManifestValidated indica apenas seleção de split validado, não aceitação acústica.");
        builder.AppendLine("Este relatório não estabelece trust, não promove cues e não autoriza projeção.");
        builder.AppendLine("Os arquivos de áudio permanecem no dispositivo e não são copiados nem enviados.");
        return builder.ToString();
    }

    private static string BuildEvaluationCsv(IReadOnlyList<BenchmarkRunSummary> runs)
    {
        var builder = new StringBuilder();
        builder.AppendLine("RunId,RunKind,ProducerComparable,EvaluationComparable,EvaluationReasonCode,GroundTruthEventCount,CandidateEventCount,MatchedEventCount,OmissionCount,ExtraCount,CoveragePercent,MedianAbsoluteTargetErrorMilliseconds,P95AbsoluteTargetErrorMilliseconds,MaximumAbsoluteTargetErrorMilliseconds,DriftMillisecondsPerMinute,DiagnosticOnly,RequiresHumanReview,CanApplyAutomatically,IsAcousticAcceptanceEvidence");
        foreach (var run in runs)
        {
            var evaluation = run.Evaluation;
            var available = evaluation.IsComparable;
            builder.AppendLine(string.Join(",",
                Csv(run.RunId),
                Csv(run.RunKind),
                run.IsComparable.ToString(),
                evaluation.IsComparable.ToString(),
                Csv(evaluation.ReasonCode),
                FormatCsvMetric(available ? evaluation.GroundTruthEventCount : null),
                FormatCsvMetric(available ? evaluation.CandidateEventCount : null),
                FormatCsvMetric(available ? evaluation.MatchedEventCount : null),
                FormatCsvMetric(available ? evaluation.OmissionCount : null),
                FormatCsvMetric(available ? evaluation.ExtraCount : null),
                FormatCsvMetric(available ? evaluation.CoveragePercent : null),
                FormatCsvMetric(available ? evaluation.MedianAbsoluteTargetErrorMilliseconds : null),
                FormatCsvMetric(available ? evaluation.P95AbsoluteTargetErrorMilliseconds : null),
                FormatCsvMetric(available ? evaluation.MaximumAbsoluteTargetErrorMilliseconds : null),
                FormatCsvMetric(available ? evaluation.DriftMillisecondsPerMinute : null),
                evaluation.DiagnosticOnly.ToString(),
                evaluation.RequiresHumanReview.ToString(),
                evaluation.CanApplyAutomatically.ToString(),
                evaluation.IsAcousticAcceptanceEvidence.ToString()));
        }
        return builder.ToString();
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    private static string FormatCsvMetric(double? value) =>
        value?.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) ?? "";

    private static string FormatCsvMetric(int? value) =>
        value?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "";

    private static string FormatMetric(double? value) =>
        value?.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) ?? "n/a";

    private static string FormatMetric(int? value) =>
        value?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "n/a";

    private static async Task<int> RunHoldoutBatchAsync(Options options, CancellationToken cancellationToken)
    {
        var corpusRoot = Path.GetFullPath(string.IsNullOrWhiteSpace(options.CorpusRoot)
            ? LocalVocalInstrumentalGroundTruthRepository.DefaultCorpusRoot
            : options.CorpusRoot);
        var outputRoot = string.IsNullOrWhiteSpace(options.OutputPath)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Lyravoxen", "BenchmarkRuns", "Holdout", DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"))
            : Path.GetFullPath(options.OutputPath);
        Directory.CreateDirectory(outputRoot);

        var validationErrors = new List<string>();
        var results = new List<HoldoutBatchRecordingResult>();
        var manifestSha256 = "";
        AuthorizedSingingCorpusManifest? manifest = null;
        var manifestValid = false;
        var manifestPath = Path.Combine(corpusRoot, LocalVocalInstrumentalGroundTruthRepository.ManifestFileName);

        try
        {
            if (!Directory.Exists(corpusRoot) ||
                (File.GetAttributes(corpusRoot) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("corpus_root_invalid");
            if (!File.Exists(manifestPath) ||
                (File.GetAttributes(manifestPath) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("ground_truth_manifest_missing_or_symlink");
            var manifestInfo = new FileInfo(manifestPath);
            if (manifestInfo.Length <= 0 || manifestInfo.Length > LocalVocalInstrumentalGroundTruthRepository.MaximumManifestBytes)
                throw new InvalidDataException("ground_truth_manifest_size_invalid");

            var manifestBytes = await File.ReadAllBytesAsync(manifestPath, cancellationToken).ConfigureAwait(false);
            manifestSha256 = Convert.ToHexString(SHA256.HashData(manifestBytes)).ToLowerInvariant();
            var manifestJson = new UTF8Encoding(false, true).GetString(manifestBytes);
            manifest = AuthorizedSingingCorpusManifestJson.Deserialize(manifestJson);
            var validation = AuthorizedSingingCorpusManifestValidator.Validate(manifest, corpusRoot);
            validationErrors.AddRange(validation.Errors);
            if (validation.IsValid && manifest.SchemaVersion < 2)
                validationErrors.Add("rights_consent_evidence_schema_v2_required");
            manifestValid = validation.IsValid && manifest.SchemaVersion >= 2;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or JsonException)
        {
            validationErrors.Add(exception is InvalidDataException invalid
                ? invalid.Message
                : "manifest_validation_failed_" + exception.GetType().Name);
        }

        if (!manifestValid || manifest is null)
        {
            var blockedReport = new HoldoutBatchReport(
                1, DateTimeOffset.UtcNow, manifestSha256, false, true, false,
                0, 0, 0, false, false, false,
                validationErrors, Array.Empty<HoldoutBatchRecordingResult>());
            await WriteHoldoutBatchReportAsync(outputRoot, blockedReport, cancellationToken).ConfigureAwait(false);
            Console.Error.WriteLine("Corpus bloqueado. Verifique holdout-batch-summary.json e os erros de validação.");
            return 3;
        }

        var holdoutEntries = manifest.Recordings
            .Where(recording => recording.Split == SingingCorpusSplit.Holdout)
            .OrderBy(recording => recording.RecordingId, StringComparer.Ordinal)
            .ToArray();
        if (holdoutEntries.Length == 0)
        {
            validationErrors.Add("holdout_partition_empty");
            var emptyReport = new HoldoutBatchReport(
                1, DateTimeOffset.UtcNow, manifestSha256, true, true, false,
                0, 0, 0, manifest.SchemaVersion >= 2, false, false,
                validationErrors, Array.Empty<HoldoutBatchRecordingResult>());
            await WriteHoldoutBatchReportAsync(outputRoot, emptyReport, cancellationToken).ConfigureAwait(false);
            return 3;
        }

        Console.WriteLine($"Corpus validado. Executando somente Holdout: {holdoutEntries.Length} gravação(ões).");
        for (var index = 0; index < holdoutEntries.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entry = holdoutEntries[index];
            var folderName = $"{index + 1:00}_{SanitizeFolderName(entry.RecordingId)}";
            var recordingOutput = Path.Combine(outputRoot, folderName);
            var exitCode = 1;
            string? error = null;

            try
            {
                var vocalPath = ResolveCorpusAssetPath(corpusRoot, entry.RelativeVocalAudioPath);
                var instrumentalPath = ResolveCorpusAssetPath(corpusRoot, entry.RelativeInstrumentalAudioPath);
                var recordingOptions = new Options(
                    vocalPath,
                    instrumentalPath,
                    corpusRoot,
                    recordingOutput,
                    false,
                    true);
                Console.WriteLine($"Holdout {index + 1}/{holdoutEntries.Length}: {entry.RecordingId}");
                exitCode = await RunBenchmarkAsync(
                    vocalPath, instrumentalPath, recordingOptions, cancellationToken).ConfigureAwait(false);
                if (exitCode != 0)
                    error = "benchmark_exit_" + exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                error = exception.GetType().Name + ": " + exception.Message;
                exitCode = 1;
                Console.Error.WriteLine($"Falha em {entry.RecordingId}: {error}");
            }

            results.Add(new HoldoutBatchRecordingResult(
                entry.RecordingId,
                entry.SongIdentity,
                entry.Split.ToString(),
                exitCode,
                exitCode == 0 ? "completed" : exitCode == 5 ? "insufficient_measurement" : "failed",
                folderName,
                error));
        }

        var completed = results.Count(result => result.ExitCode == 0);
        var batchReport = new HoldoutBatchReport(
            1,
            DateTimeOffset.UtcNow,
            manifestSha256,
            true,
            true,
            true,
            holdoutEntries.Length,
            completed,
            holdoutEntries.Length - completed,
            manifest.SchemaVersion >= 2,
            false,
            false,
            validationErrors,
            results);
        await WriteHoldoutBatchReportAsync(outputRoot, batchReport, cancellationToken).ConfigureAwait(false);

        Console.WriteLine($"Batch Holdout concluído: {completed}/{holdoutEntries.Length} gravação(ões).");
        Console.WriteLine($"Índice e relatórios em: {outputRoot}");
        return completed == holdoutEntries.Length ? 0 : 4;
    }

    private static string ResolveCorpusAssetPath(string corpusRoot, string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
            throw new InvalidDataException("corpus_asset_path_invalid");
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(corpusRoot));
        var fullPath = Path.GetFullPath(Path.Combine(root, relativePath));
        var prefix = Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (!fullPath.StartsWith(prefix, comparison) ||
            !File.Exists(fullPath) ||
            (File.GetAttributes(fullPath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("corpus_asset_path_rejected");
        return fullPath;
    }

    private static string SanitizeFolderName(string value)
    {
        var safe = new string(value.Select(character =>
            char.IsLetterOrDigit(character) || character is '-' or '_' ? character : '_').ToArray());
        return string.IsNullOrWhiteSpace(safe) ? "recording" : safe;
    }

    private static async Task WriteHoldoutBatchReportAsync(
        string outputRoot,
        HoldoutBatchReport report,
        CancellationToken cancellationToken)
    {
        await File.WriteAllTextAsync(
            Path.Combine(outputRoot, "holdout-batch-summary.json"),
            JsonSerializer.Serialize(report, JsonOptions),
            cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(
            Path.Combine(outputRoot, "holdout-batch-summary.md"),
            BuildHoldoutBatchMarkdown(report),
            cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(
            Path.Combine(outputRoot, "holdout-batch-index.csv"),
            BuildHoldoutBatchCsv(report.Recordings),
            cancellationToken).ConfigureAwait(false);
    }

    private static string BuildHoldoutBatchMarkdown(HoldoutBatchReport report)
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Lyravoxen — batch de benchmark Holdout");
        builder.AppendLine();
        builder.AppendLine($"- Manifest SHA-256: {report.ManifestSha256}");
        builder.AppendLine($"- Validação integral do corpus: {report.ManifestValidationPassed}");
        builder.AppendLine($"- Somente partição Holdout: {report.HoldoutPartitionOnly}");
        builder.AppendLine($"- Partição Holdout validada pelo manifesto: {report.HoldoutPartitionManifestValidated}");
        builder.AppendLine($"- Gravações Holdout: {report.HoldoutRecordingCount}");
        builder.AppendLine($"- Concluídas: {report.CompletedRecordingCount}");
        builder.AppendLine($"- Falhas: {report.FailedRecordingCount}");
        builder.AppendLine($"- Direitos completos: {report.RightsEvidenceComplete}");
        builder.AppendLine($"- Trust do host estabelecido: {report.TrustEstablished}");
        builder.AppendLine($"- Elegível para aceitação: {report.AcceptanceGateEligible}");
        builder.AppendLine();
        builder.AppendLine("| Recording ID | Song identity | Split | Status | Exit code | Output folder | Error |");
        builder.AppendLine("|---|---|---|---|---:|---|---|");
        foreach (var recording in report.Recordings)
            builder.AppendLine($"| {recording.RecordingId} | {recording.SongIdentity} | {recording.Split} | {recording.Status} | {recording.ExitCode} | {recording.OutputFolder} | {recording.Error ?? "n/a"} |");
        if (report.ValidationErrors.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("## Erros de validação");
            foreach (var error in report.ValidationErrors)
                builder.AppendLine($"- {error}");
        }
        builder.AppendLine();
        builder.AppendLine("Cada subpasta contém hardware-runs.json/CSV, alignment-evaluation.csv, summary.json e summary.md. As métricas continuam diagnósticas; nenhum cue é promovido.");
        return builder.ToString();
    }

    private static string BuildHoldoutBatchCsv(IReadOnlyList<HoldoutBatchRecordingResult> recordings)
    {
        var builder = new StringBuilder();
        builder.AppendLine("RecordingId,SongIdentity,Split,Status,ExitCode,OutputFolder,Error");
        foreach (var recording in recordings)
            builder.AppendLine(string.Join(",",
                Csv(recording.RecordingId),
                Csv(recording.SongIdentity),
                Csv(recording.Split),
                Csv(recording.Status),
                recording.ExitCode.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Csv(recording.OutputFolder),
                Csv(recording.Error ?? "")));
        return builder.ToString();
    }

    private static string? PickAudioFile(string title)
    {
        using var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = "Áudio WAV (*.wav)|*.wav",
            CheckFileExists = true,
            Multiselect = false
        };
        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    private static double ReadDuration(string path)
    {
        using var reader = new AudioFileReader(path);
        var duration = reader.TotalTime.TotalSeconds;
        if (!double.IsFinite(duration) || duration <= 0)
            throw new InvalidDataException("A duração do WAV é inválida.");
        return duration;
    }

    private static string HashFile(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.SequentialScan);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static string HashText(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private static Options ParseOptions(string[] args)
    {
        string? vocal = null;
        string? instrumental = null;
        string? corpusRoot = null;
        string? output = null;
        var holdoutBatch = false;

        for (var index = 0; index < args.Length; index++)
        {
            var name = args[index];
            if (string.Equals(name, "--holdout", StringComparison.OrdinalIgnoreCase))
            {
                holdoutBatch = true;
                continue;
            }

            if (index + 1 >= args.Length)
                throw new ArgumentException($"Falta o valor para {name}.");
            var value = args[++index];
            switch (name.ToLowerInvariant())
            {
                case "--vocal": vocal = value; break;
                case "--instrumental": instrumental = value; break;
                case "--corpus-root": corpusRoot = value; break;
                case "--output": output = value; break;
                default: throw new ArgumentException($"Argumento desconhecido: {name}.");
            }
        }

        return new Options(vocal, instrumental, corpusRoot, output, holdoutBatch, false);
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Lyravoxen.BenchmarkRunner — benchmark local do produtor vocal→instrumental.");
        Console.WriteLine("Sem argumentos: abre seletores de WAV para vocal e instrumental.");
        Console.WriteLine("Opções: --vocal <arquivo.wav> --instrumental <arquivo.wav> [--corpus-root <pasta>] [--output <pasta>] ou --holdout [--corpus-root <pasta>] [--output <pasta>]");
        Console.WriteLine("O corpus precisa conter o manifesto local autorizado e anotações, incluindo adjudicação.");
        Console.WriteLine("Nenhum áudio é enviado; somente hashes e métricas são gravados nos relatórios.");
    }

    private sealed record Options(string? VocalPath, string? InstrumentalPath, string? CorpusRoot, string? OutputPath, bool HoldoutBatch, bool HoldoutPartitionManifestValidated);

    private sealed record HoldoutBatchRecordingResult(
        string RecordingId,
        string SongIdentity,
        string Split,
        int ExitCode,
        string Status,
        string OutputFolder,
        string? Error);

    private sealed record HoldoutBatchReport(
        int SchemaVersion,
        DateTimeOffset CreatedAtUtc,
        string ManifestSha256,
        bool ManifestValidationPassed,
        bool HoldoutPartitionOnly,
        bool HoldoutPartitionManifestValidated,
        int HoldoutRecordingCount,
        int CompletedRecordingCount,
        int FailedRecordingCount,
        bool RightsEvidenceComplete,
        bool TrustEstablished,
        bool AcceptanceGateEligible,
        IReadOnlyList<string> ValidationErrors,
        IReadOnlyList<HoldoutBatchRecordingResult> Recordings)
    {
        public bool DiagnosticOnly => true;
        public bool RequiresHumanReview => true;
        public bool CanApplyAutomatically => false;
        public bool IsAcousticAcceptanceEvidence => false;
    }

    private sealed record BenchmarkRunSummary(
        string RunId,
        string RunKind,
        bool IsComparable,
        bool NeedsReview,
        string ReasonCode,
        int CandidateCount,
        int SegmentCount,
        double ElapsedMilliseconds,
        double RealTimeFactor,
        double? ProcessCpuMilliseconds,
        long? ProcessPeakWorkingSetDuringRunBytes,
        int ProcessTelemetrySampleCount,
        VocalInstrumentalTransferEvaluationReport Evaluation);

    private sealed record BenchmarkRunnerReport(
        int SchemaVersion,
        DateTimeOffset CreatedAtUtc,
        string RecordingId,
        string ManifestSha256,
        string VocalAudioSha256,
        string InstrumentalAudioSha256,
        bool RightsEvidenceComplete,
        bool TrustEstablished,
        bool AcceptanceGateEligible,
        double EvaluationSourceMatchToleranceSeconds,
        bool HoldoutPartitionManifestValidated,
        string EngineId,
        string EngineVersion,
        string EngineConfigurationSha256,
        string ColdRunDefinition,
        string ModelHashNote,
        IReadOnlyList<BenchmarkRunSummary> Runs);
}
