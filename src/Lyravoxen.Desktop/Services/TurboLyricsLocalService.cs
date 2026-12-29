using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record TurboLyricsRuntimeManifest(
    int SchemaVersion,
    string Status,
    string Version,
    string SourceCommit,
    string ModelRepository,
    string ModelRevision,
    string ModelLicense,
    string CodeLicense,
    string ModelSnapshotRelativePath,
    string ModelSnapshotSha256,
    string DependencyLockSha256,
    string DependencySnapshotSha256,
    string PythonRuntime,
    DateTimeOffset PreparedAtUtc);

/// <summary>
/// Installs the optional turbo-lyrics CPU runtime in an isolated venv.
/// Reuses the already verified WhisperX Portuguese checkpoint instead of downloading it twice.
/// </summary>
public static class TurboLyricsSetupService
{
    public const string EngineVersion = "0.1.0";
    public const string SourceCommit = "6b5229ff22b2fb6b2d8b35b542c282f034aff8f2";
    public const string ModelRepository = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese";
    private const string CodeLicense = "MIT";
    private const string ModelLicense = "Apache-2.0";
    private const string DependencyLockResourceName = "Lyravoxen.Services.turbo-lyrics-cpu-requirements.lock";
    private const string PythonRuntime = "CPython 3.11 / Windows x64 / pip 26.3";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    internal static readonly SemaphoreSlim RuntimeGate = new(1, 1);

    public static string Root => Path.Combine(WhisperXSetupService.DataRoot, "turbo-lyrics");
    public static string VirtualEnvironment => Path.Combine(Root, "venv");
    public static string PythonExecutable => Path.Combine(VirtualEnvironment, "Scripts", "python.exe");
    public static string ManifestPath => Path.Combine(Root, "turbo-lyrics-runtime.json");

    public static bool IsPrepared
    {
        get
        {
            try
            {
                var manifest = ReadManifest();
                var modelPath = ResolveManifestModelPath(manifest);
                return manifest.SchemaVersion == 2 &&
                    manifest.Status == "verified" &&
                    manifest.Version == EngineVersion &&
                    manifest.SourceCommit == SourceCommit &&
                    manifest.ModelRepository == ModelRepository &&
                    manifest.ModelLicense == ModelLicense &&
                    manifest.CodeLicense == CodeLicense &&
                    !string.IsNullOrWhiteSpace(manifest.ModelSnapshotSha256) &&
                    manifest.PythonRuntime == PythonRuntime &&
                    RuntimeDependencyLockContract.IsVerified(
                        Path.Combine(VirtualEnvironment, "requirements.lock"),
                        Path.Combine(VirtualEnvironment, "runtime-dependencies.txt"),
                        manifest.DependencyLockSha256, manifest.DependencySnapshotSha256) &&
                    File.Exists(PythonExecutable) &&
                    Directory.Exists(Path.Combine(VirtualEnvironment, "Lib", "site-packages", "turbo_lyrics")) &&
                    Directory.Exists(modelPath);
            }
            catch { return false; }
        }
    }

    public static async Task PrepareAsync(
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        await using var runtimeGateLease = await AsyncSemaphoreLease.AcquireAsync(RuntimeGate, cancellationToken).ConfigureAwait(false);
        var stagingDirectory = Path.Combine(Root, "venv.staging-" + Guid.NewGuid().ToString("N"));
        var stagingPython = Path.Combine(stagingDirectory, "Scripts", "python.exe");
        var stagingManifestPath = ManifestPath + ".staging-" + Guid.NewGuid().ToString("N");
        try
        {
            if (!WhisperXSetupService.IsPrepared)
                throw new InvalidOperationException("Prepare primeiro a IA de canto WhisperX pt-BR. O turbo-lyrics reutiliza o modelo já verificado por ela.");
            var recoveredRuntime = AtomicRuntimePromotion.RecoverInterruptedPromotion(
                VirtualEnvironment, ManifestPath, IsRecoverableRuntimePair, IsActiveRuntimeValid);
            if (recoveredRuntime && IsPrepared)
            {
                progress?.Report("Runtime anterior recuperado e validado; nenhuma reinstalação foi necessária.");
                return;
            }
            var dataRoot = WhisperXSetupService.DataRoot;
            var modelRoot = Path.Combine(dataRoot, "WhisperXModels");
            var modelSnapshot = ResolveModelSnapshot(modelRoot);
            var modelRevision = ReadModelRevision(modelRoot, modelSnapshot);
            var initialFingerprint = ComputeDirectoryFingerprint(modelSnapshot);
            var basePython = Path.Combine(dataRoot, "whisperx-env", "Scripts", "python.exe");
            if (!File.Exists(basePython))
                throw new FileNotFoundException("Python 3.11 do ambiente WhisperX não foi encontrado.", basePython);

            Directory.CreateDirectory(Root);
            progress?.Report("Criando ambiente CPU temporário, sem substituir o motor ativo...");
            await RunCommandAsync(basePython, new[] { "-m", "venv", stagingDirectory },
                Root, TimeSpan.FromMinutes(3), progress, cancellationToken).ConfigureAwait(false);

            var lockPath = Path.Combine(stagingDirectory, "requirements.lock");
            await using (var lockResource = typeof(TurboLyricsSetupService).Assembly.GetManifestResourceStream(DependencyLockResourceName)
                ?? throw new FileNotFoundException("O lock de dependências Turbo-Lyrics não foi incluído no aplicativo."))
            await using (var lockFile = File.Create(lockPath))
                await lockResource.CopyToAsync(lockFile, cancellationToken).ConfigureAwait(false);
            var dependencyLockSha256 = RuntimeDependencyLockContract.ComputeSha256(lockPath);

            progress?.Report("Fixando pip 26.3 no ambiente temporário...");
            await RunCommandAsync(stagingPython, new[] { "-m", "pip", "install", "--upgrade", "pip==26.3" },
                Root, TimeSpan.FromMinutes(8), progress, cancellationToken).ConfigureAwait(false);

            progress?.Report("Instalando o lock exato de dependências Windows CPU...");
            await RunCommandAsync(stagingPython, new[]
            {
                "-m", "pip", "install", "--no-deps",
                "--index-url", "https://download.pytorch.org/whl/cpu",
                "--extra-index-url", "https://pypi.org/simple",
                "-r", lockPath
            }, Root, TimeSpan.FromMinutes(30), progress, cancellationToken).ConfigureAwait(false);

            progress?.Report("Instalando turbo-lyrics pelo commit upstream imutável...");
            var sourceArchive = "https://github.com/LoggeL/turbo-lyrics/archive/" + SourceCommit + ".zip";
            await RunCommandAsync(stagingPython, new[] { "-m", "pip", "install", "--no-deps", sourceArchive },
                Root, TimeSpan.FromMinutes(20), progress, cancellationToken).ConfigureAwait(false);

            progress?.Report("Validando cada versão fixada e as dependências...");
            const string validateLockCode = """
import importlib.metadata as metadata
import sys
from pathlib import Path
from packaging.requirements import Requirement

for raw in Path(sys.argv[1]).read_text(encoding="utf-8").splitlines():
    line = raw.strip()
    if not line or line.startswith("#"):
        continue
    requirement = Requirement(line)
    installed = metadata.version(requirement.name)
    if installed not in requirement.specifier:
        raise SystemExit(f"{requirement.name}: expected {requirement.specifier}, found {installed}")
if metadata.version("turbo-lyrics") != "0.1.0":
    raise SystemExit("turbo-lyrics version mismatch")
print("TURBO_LYRICS_DEPENDENCY_LOCK_OK")
""";
            await RunCommandAsync(stagingPython, new[] { "-m", "pip", "check" },
                Root, TimeSpan.FromMinutes(5), progress, cancellationToken).ConfigureAwait(false);
            await RunCommandAsync(stagingPython, new[] { "-c", validateLockCode, lockPath },
                Root, TimeSpan.FromMinutes(5), progress, cancellationToken).ConfigureAwait(false);

            progress?.Report("Carregando o modelo CTC PT-BR em CPU antes da promoção...");
            const string smokeCode = "import sys,torch; from turbo_lyrics import Transcriber; assert torch.version.cuda is None, 'PyTorch precisa ser CPU'; t=Transcriber(threads=2,align_models={'pt':sys.argv[1]},cache_dir=sys.argv[2],local_files_only=True,align_precision='fp32'); m=t.aligner.model('pt'); assert len(m.processor.tokenizer.get_vocab())>0; print('TURBO_LYRICS_WINDOWS_CPU_MODEL_LOAD_OK')";
            await RunCommandAsync(stagingPython, new[] { "-c", smokeCode, modelSnapshot, modelRoot },
                Root, TimeSpan.FromMinutes(20), progress, cancellationToken,
                new Dictionary<string, string>
                {
                    ["PYTHONUTF8"] = "1", ["HF_HUB_OFFLINE"] = "1", ["TRANSFORMERS_OFFLINE"] = "1",
                    ["HF_HOME"] = modelRoot, ["OMP_NUM_THREADS"] = "2", ["MKL_NUM_THREADS"] = "2"
                }).ConfigureAwait(false);

            var finalFingerprint = ComputeDirectoryFingerprint(modelSnapshot);
            if (!string.Equals(initialFingerprint, finalFingerprint, StringComparison.Ordinal))
                throw new InvalidDataException("O modelo WhisperX foi alterado durante a preparação do turbo-lyrics.");

            var dependencySnapshotPath = Path.Combine(stagingDirectory, "runtime-dependencies.txt");
            const string freezeCode = """
import pathlib
import subprocess
import sys
result = subprocess.run([sys.executable, "-m", "pip", "freeze", "--all"], check=True, capture_output=True, text=True)
pathlib.Path(sys.argv[1]).write_text(result.stdout, encoding="utf-8")
""";
            await RunCommandAsync(stagingPython, new[] { "-c", freezeCode, dependencySnapshotPath },
                Root, TimeSpan.FromMinutes(3), progress, cancellationToken).ConfigureAwait(false);
            var dependencySnapshotSha256 = RuntimeDependencyLockContract.ComputeSha256(dependencySnapshotPath);

            var relativeSnapshot = Path.GetRelativePath(dataRoot, modelSnapshot);
            var manifest = new TurboLyricsRuntimeManifest(2, "verified", EngineVersion, SourceCommit,
                ModelRepository, modelRevision, ModelLicense, CodeLicense, relativeSnapshot,
                finalFingerprint, dependencyLockSha256, dependencySnapshotSha256, PythonRuntime, DateTimeOffset.UtcNow);
            await File.WriteAllTextAsync(stagingManifestPath, JsonSerializer.Serialize(manifest, JsonOptions), cancellationToken)
                .ConfigureAwait(false);

            progress?.Report("Promovendo o runtime com lock e snapshot verificados, backup e rollback...");
            AtomicRuntimePromotion.Promote(stagingDirectory, VirtualEnvironment, stagingManifestPath, ManifestPath,
                () => { if (!IsPrepared) throw new InvalidDataException("O runtime promovido não passou na validação de modelo, dependências e manifesto."); });
            progress?.Report("Turbo-Lyrics instalado com dependências reproduzíveis e proveniência registrada. Precisão em canto ainda depende do benchmark real.");
        }
        finally
        {
            try { if (Directory.Exists(stagingDirectory)) Directory.Delete(stagingDirectory, true); } catch { }
            try { if (File.Exists(stagingManifestPath)) File.Delete(stagingManifestPath); } catch { }
        }
    }

    internal static TurboLyricsRuntimeManifest ReadManifest()
    {
        if (!File.Exists(ManifestPath))
            throw new FileNotFoundException("Manifesto turbo-lyrics não encontrado.", ManifestPath);
        return JsonSerializer.Deserialize<TurboLyricsRuntimeManifest>(File.ReadAllText(ManifestPath))
            ?? throw new InvalidDataException("Manifesto turbo-lyrics inválido.");
    }

    private static bool IsActiveRuntimeValid()
    {
        try { _ = VerifyAndGetModelSnapshot(); return true; }
        catch { return false; }
    }

    private static bool IsRecoverableRuntimePair(string runtimeDirectory, string manifestPath)
    {
        try
        {
            if (!Directory.Exists(runtimeDirectory) || !File.Exists(manifestPath))
                return false;
            var manifest = JsonSerializer.Deserialize<TurboLyricsRuntimeManifest>(File.ReadAllText(manifestPath), JsonOptions);
            if (manifest is null ||
                manifest.SourceCommit != SourceCommit ||
                manifest.ModelRepository != ModelRepository ||
                manifest.Version != EngineVersion)
                return false;
            if (!File.Exists(Path.Combine(runtimeDirectory, "Scripts", "python.exe")) ||
                !Directory.Exists(Path.Combine(runtimeDirectory, "Lib", "site-packages", "turbo_lyrics")))
                return false;
            if (manifest.SchemaVersion == 2)
            {
                if (manifest.PythonRuntime != PythonRuntime ||
                    !RuntimeDependencyLockContract.IsVerified(
                        Path.Combine(runtimeDirectory, "requirements.lock"),
                        Path.Combine(runtimeDirectory, "runtime-dependencies.txt"),
                        manifest.DependencyLockSha256, manifest.DependencySnapshotSha256))
                    return false;
            }
            else if (manifest.SchemaVersion != 1)
                return false;

            var modelSnapshot = RuntimeModelPathGuard.ResolveContainedDirectory(
                WhisperXSetupService.DataRoot, manifest.ModelSnapshotRelativePath);
            return string.Equals(ComputeDirectoryFingerprint(modelSnapshot), manifest.ModelSnapshotSha256, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    internal static string VerifyAndGetModelSnapshot()
    {
        if (!IsPrepared)
            throw new InvalidOperationException("Turbo-Lyrics ainda não está preparado.");
        var manifest = ReadManifest();
        var snapshot = ResolveManifestModelPath(manifest);
        var actualFingerprint = ComputeDirectoryFingerprint(snapshot);
        if (!string.Equals(actualFingerprint, manifest.ModelSnapshotSha256, StringComparison.Ordinal))
            throw new InvalidDataException("O checkpoint PT-BR mudou após a verificação. Repare a IA de canto antes de alinhar.");
        return snapshot;
    }

    private static string ResolveManifestModelPath(TurboLyricsRuntimeManifest manifest)
    {
        return RuntimeModelPathGuard.ResolveContainedDirectory(
            WhisperXSetupService.DataRoot, manifest.ModelSnapshotRelativePath);
    }

    private static string ResolveModelSnapshot(string modelRoot)
    {
        var repositoryCache = Path.Combine(modelRoot, "models--jonatasgrosman--wav2vec2-large-xlsr-53-portuguese");
        var snapshots = Path.Combine(repositoryCache, "snapshots");
        if (!Directory.Exists(snapshots))
            throw new DirectoryNotFoundException("Snapshot local do modelo português não encontrado no cache WhisperX.");
        var reference = Path.Combine(repositoryCache, "refs", "main");
        if (File.Exists(reference))
        {
            var revision = File.ReadAllText(reference).Trim();
            var pinned = Path.Combine(snapshots, revision);
            if (Directory.Exists(pinned) && File.Exists(Path.Combine(pinned, "config.json")))
                return pinned;
        }
        var candidates = Directory.GetDirectories(snapshots)
            .Where(path => File.Exists(Path.Combine(path, "config.json")) &&
                           File.Exists(Path.Combine(path, "pytorch_model.bin")))
            .OrderByDescending(Directory.GetLastWriteTimeUtc)
            .ToArray();
        return candidates.FirstOrDefault()
            ?? throw new DirectoryNotFoundException("Nenhum snapshot completo do alinhador PT-BR foi encontrado.");
    }

    private static string ReadModelRevision(string modelRoot, string snapshot)
    {
        var repositoryCache = Path.Combine(modelRoot, "models--jonatasgrosman--wav2vec2-large-xlsr-53-portuguese");
        var reference = Path.Combine(repositoryCache, "refs", "main");
        if (File.Exists(reference))
        {
            var value = File.ReadAllText(reference).Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }
        return Path.GetFileName(snapshot);
    }

    private static string ComputeDirectoryFingerprint(string directory)
    {
        var files = new List<string>();
        var pending = new Stack<string>();
        pending.Push(directory);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            foreach (var entry in Directory.EnumerateFileSystemEntries(current))
            {
                var attributes = File.GetAttributes(entry);
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("O snapshot do modelo contém um link/reparse point não permitido.");
                if ((attributes & FileAttributes.Directory) != 0)
                    pending.Push(entry);
                else
                    files.Add(entry);
            }
        }

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var file in files.OrderBy(path =>
            Path.GetRelativePath(directory, path).Replace('\\', '/'), StringComparer.Ordinal))
        {
            var relative = Path.GetRelativePath(directory, file).Replace('\\', '/');
            hash.AppendData(Encoding.UTF8.GetBytes(relative));
            hash.AppendData(new byte[] { 0 });
            using var stream = File.OpenRead(file);
            var buffer = new byte[1024 * 1024];
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                hash.AppendData(buffer, 0, read);
        }
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    private static async Task RunCommandAsync(
        string executable,
        IReadOnlyList<string> arguments,
        string workingDirectory,
        TimeSpan timeout,
        IProgress<string>? progress,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string>? extraEnvironment = null)
    {
        var environment = new Dictionary<string, string>
        {
            ["PYTHONUTF8"] = "1",
            ["PIP_DISABLE_PIP_VERSION_CHECK"] = "1",
            ["HF_HUB_DISABLE_TELEMETRY"] = "1"
        };
        if (extraEnvironment is not null)
            foreach (var pair in extraEnvironment) environment[pair.Key] = pair.Value;

        var result = await EngineExecutorContract.ExecuteAsync(
            new EngineExecutionRequest("turbo-lyrics-setup", EngineVersion, executable, arguments,
                workingDirectory, environment, timeout, 32_000),
            cancellationToken).ConfigureAwait(false);
        if (result.Cancelled)
            throw new OperationCanceledException("Preparação do turbo-lyrics cancelada.", cancellationToken);
        if (result.TimedOut)
            throw new TimeoutException($"Etapa turbo-lyrics excedeu {timeout.TotalMinutes:0} minutos. {result.Failure}");
        if (!result.Succeeded)
        {
            var details = (result.StandardError + "\n" + result.StandardOutput).Trim();
            if (details.Length > 5000) details = details[^5000..];
            throw new InvalidOperationException($"Falha na preparação turbo-lyrics: {details}");
        }
        progress?.Report("Etapa concluída: " + Path.GetFileName(executable) + " " + string.Join(" ", arguments.Take(3)));
    }
}

/// <summary>
/// Runs reference CTC alignment on an explicitly selected vocal-stem WAV.
/// The result is a preview only; it is never inserted into the live cue timeline.
/// </summary>
public static class TurboLyricsLocalService
{
    private const string WorkerCode = """
import json, sys
from importlib.metadata import version
from turbo_lyrics import Transcriber

with open(sys.argv[1], "r", encoding="utf-8") as handle:
    request = json.load(handle)

engine = Transcriber(
    threads=int(request["threads"]),
    align_models={"pt": request["model_path"]},
    cache_dir=request["cache_dir"],
    local_files_only=True,
    align_precision="fp32",
)
song = engine.prepare(request["audio_path"])
result = engine.align_reference(song, request["lines"], language="pt")
data = result.data
if isinstance(data.get("engine"), dict):
    data["engine"]["operation"] = "reference_alignment"
    data["engine"]["asr_loaded"] = False

payload = {
    "engine": "turbo-lyrics",
    "version": version("turbo-lyrics"),
    "audio_path": request["audio_path"],
    "audio_sha256": request["audio_sha256"],
    "audio_duration_s": float(song.duration),
    "data": data,
    "words": result.words,
}
with open(sys.argv[2], "w", encoding="utf-8") as handle:
    json.dump(payload, handle, ensure_ascii=False, allow_nan=False)
""";

    public static bool IsPrepared => TurboLyricsSetupService.IsPrepared;

    public static Task PrepareAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default)
        => TurboLyricsSetupService.PrepareAsync(progress, cancellationToken);

    public static async Task<TurboLyricsAlignmentPreview> AlignReferenceAsync(
        string vocalStemWavPath,
        string lyrics,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default,
        string? expectedLayer = null)
    {
        await using var runtimeGateLease = await AsyncSemaphoreLease.AcquireAsync(
            TurboLyricsSetupService.RuntimeGate, cancellationToken).ConfigureAwait(false);
        return await AlignReferenceCoreAsync(vocalStemWavPath, lyrics, progress, cancellationToken, expectedLayer).ConfigureAwait(false);
    }

    private static async Task<TurboLyricsAlignmentPreview> AlignReferenceCoreAsync(
        string vocalStemWavPath, string lyrics, IProgress<string>? progress,
        CancellationToken cancellationToken, string? expectedLayer)
    {
        if (!IsPrepared)
            throw new InvalidOperationException("Prepare o motor turbo-lyrics antes de executar.");
        if (string.IsNullOrWhiteSpace(vocalStemWavPath) || !File.Exists(vocalStemWavPath))
            throw new FileNotFoundException("Selecione uma voz isolada em WAV.", vocalStemWavPath);
        if (!string.Equals(Path.GetExtension(vocalStemWavPath), ".wav", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("O alinhador experimental requer vocal stem em WAV PCM.");
        if (string.IsNullOrWhiteSpace(lyrics) || lyrics.Length < 5)
            throw new ArgumentException("Cole a letra de referência antes de alinhar.", nameof(lyrics));

        var audioPath = Path.GetFullPath(vocalStemWavPath);
        await using var audioReadLease = new FileStream(
            audioPath, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var audio = WaveAudioMetadataReader.Read(audioPath);
        audioReadLease.Position = 0;
        var audioSha256Before = await ComputeStreamSha256Async(audioReadLease, cancellationToken)
            .ConfigureAwait(false);
        var lines = lyrics.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
        if (lines.Length == 0)
            throw new ArgumentException("A letra não contém linhas válidas.", nameof(lyrics));

        var modelPath = TurboLyricsSetupService.VerifyAndGetModelSnapshot();
        var manifest = TurboLyricsSetupService.ReadManifest();
        var jobRoot = Path.Combine(TurboLyricsSetupService.Root, "jobs");
        Directory.CreateDirectory(jobRoot);
        var jobDirectory = Path.Combine(jobRoot, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(jobDirectory);
        try
        {
            var requestPath = Path.Combine(jobDirectory, "request.json");
            var resultPath = Path.Combine(jobDirectory, "result.json");
            var request = new
            {
                audio_path = audioPath,
                audio_sha256 = audioSha256Before,
                lines,
                model_path = modelPath,
                cache_dir = Path.Combine(WhisperXSetupService.DataRoot, "WhisperXModels"),
                threads = Math.Clamp(Environment.ProcessorCount - 1, 1, 8)
            };
            await File.WriteAllTextAsync(requestPath, JsonSerializer.Serialize(request), cancellationToken)
                .ConfigureAwait(false);

            progress?.Report("Executando alinhamento CTC de referência em CPU. Use somente voz isolada; a timeline original permanece intacta.");
            var environment = new Dictionary<string, string>
            {
                ["PYTHONUTF8"] = "1",
                ["HF_HUB_OFFLINE"] = "1",
                ["TRANSFORMERS_OFFLINE"] = "1",
                ["HF_HOME"] = Path.Combine(WhisperXSetupService.DataRoot, "WhisperXModels"),
                ["OMP_NUM_THREADS"] = Math.Clamp(Environment.ProcessorCount - 1, 1, 8).ToString(),
                ["MKL_NUM_THREADS"] = Math.Clamp(Environment.ProcessorCount - 1, 1, 8).ToString()
            };
            var ffmpegPathFile = Path.Combine(WhisperXSetupService.DataRoot, "ffmpeg.path");
            var ffmpegPath = File.Exists(ffmpegPathFile) ? File.ReadAllText(ffmpegPathFile).Trim() : "";
            if (string.IsNullOrWhiteSpace(ffmpegPath) || !File.Exists(ffmpegPath))
                throw new FileNotFoundException("FFmpeg preparado pelo Lyravoxen não foi encontrado.", ffmpegPathFile);
            var ffmpegDirectory = Path.GetDirectoryName(ffmpegPath);
            if (string.IsNullOrWhiteSpace(ffmpegDirectory))
                throw new InvalidDataException("O caminho do FFmpeg não contém uma pasta executável.");
            var inheritedPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            environment["PATH"] = ffmpegDirectory + Path.PathSeparator + inheritedPath;
            var execution = await EngineExecutorContract.ExecuteAsync(
                new EngineExecutionRequest(
                    "turbo-lyrics", manifest.Version, TurboLyricsSetupService.PythonExecutable,
                    new[] { "-c", WorkerCode, requestPath, resultPath },
                    jobDirectory, environment, TimeSpan.FromMinutes(20), 64_000),
                cancellationToken).ConfigureAwait(false);

            if (execution.Cancelled)
                throw new OperationCanceledException("Alinhamento turbo-lyrics cancelado.", cancellationToken);
            if (execution.TimedOut)
                throw new TimeoutException("Alinhamento turbo-lyrics excedeu 20 minutos.");
            if (!execution.Succeeded)
            {
                var details = (execution.StandardError + "\n" + execution.StandardOutput).Trim();
                if (details.Length > 5000) details = details[^5000..];
                throw new InvalidOperationException("O alinhador CTC falhou: " + details);
            }
            if (!File.Exists(resultPath))
                throw new InvalidDataException("O worker terminou sem gravar o resultado JSON.");

            audioReadLease.Position = 0;
            var audioSha256After = await ComputeStreamSha256Async(audioReadLease, cancellationToken)
                .ConfigureAwait(false);
            if (!string.Equals(audioSha256Before, audioSha256After, StringComparison.Ordinal))
                throw new InvalidDataException("O WAV foi alterado durante o alinhamento CTC.");

            var json = await File.ReadAllTextAsync(resultPath, cancellationToken).ConfigureAwait(false);
            var preview = TurboLyricsAlignmentParser.Parse(
                json, lyrics, audioPath, audio.DurationSeconds, audioSha256Before, expectedLayer);
            progress?.Report(preview.CanApply
                ? "Gate aprovado. Resultado elegível para revisão humana; nenhuma timeline foi alterada."
                : "Gate ou validação não aprovou o resultado. Consulte as pendências; nenhuma timeline foi alterada.");
            return preview;
        }
        finally
        {
            try { Directory.Delete(jobDirectory, recursive: true); } catch { }
        }
    }

    private static async Task<string> ComputeStreamSha256Async(
        Stream stream, CancellationToken cancellationToken)
    {
        var digest = await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexString(digest).ToLowerInvariant();
    }
}
