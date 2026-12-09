using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Services;

internal static class WhisperXRuntimeAttestationValidatorTests
{
    private const string ExpectedModel = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese";

    public static void Run()
    {
        WithFixture(f =>
        {
            Check(WhisperXRuntimeAttestationValidator.TryValidate(
                    f.ManifestPath, f.ModelDirectory, f.WorkerPath, out var attestation, out var failure),
                "14J.5 aceita manifesto offline íntegro");
            Check(failure.Length == 0 && attestation.AlignmentModel == ExpectedModel &&
                  attestation.ModelFileCount == 1 && attestation.ModelTotalBytes > 0 &&
                  attestation.ModelDirectorySha256 == f.ModelFingerprint.Sha256 &&
                  attestation.WorkerScriptSha256 == f.WorkerHash,
                "14J.5 retorna attestation com fingerprints e contagens verificadas");
        });

        Reject("14J.5 rejeita manifesto ausente", f => File.Delete(f.ManifestPath));
        Reject("14J.5 rejeita JSON de manifesto malformado", f => File.WriteAllText(f.ManifestPath, "{"));
        Reject("14J.5 rejeita status não verificado", f => f.Set("status", "prepared"));
        Reject("14J.5 rejeita idioma divergente", f => f.Set("language", "en"));
        Reject("14J.5 rejeita device não CPU", f => f.Set("device", "cuda"));
        Reject("14J.5 rejeita modelo de alinhamento divergente", f => f.Set("alignment_model", "other/model"));
        Reject("14J.5 rejeita política online", f => f.Set("offline", false));
        Reject("14J.5 rejeita identidade de diretório divergente", f => f.Set("model_directory", Path.Combine(f.Root, "other-model")));
        Reject("14J.5 rejeita fingerprint de modelo divergente", f => f.Set("model_directory_sha256", new string('0', 64)));
        Reject("14J.5 rejeita contagem de arquivos divergente", f => f.Set("model_file_count", 2));
        Reject("14J.5 rejeita total de bytes divergente", f => f.Set("model_total_bytes", f.ModelFingerprint.TotalBytes + 1));
        Reject("14J.5 rejeita fingerprint do worker divergente", f => f.Set("worker_script_sha256", new string('f', 64)));
        Reject("14J.5 rejeita arquivo extra no modelo", f => File.WriteAllText(Path.Combine(f.ModelDirectory, "unexpected.bin"), "extra"));
        Reject("14J.5 rejeita diretório de modelo vazio", f => File.Delete(Path.Combine(f.ModelDirectory, "weights.bin")));
        Reject("14J.5 rejeita modelo ausente", f => Directory.Delete(f.ModelDirectory, true));
        Reject("14J.5 rejeita worker ausente", f => File.Delete(f.WorkerPath));
        Reject("14J.6 rejeita manifesto por link simbólico", f =>
        {
            var target = f.ManifestPath + ".target";
            File.Move(f.ManifestPath, target);
            File.CreateSymbolicLink(f.ManifestPath, target);
        });
        Reject("14J.6 rejeita link simbólico dentro do modelo", f =>
        {
            var target = Path.Combine(f.Root, "linked-target.bin");
            File.WriteAllText(target, "outside-payload");
            File.CreateSymbolicLink(Path.Combine(f.ModelDirectory, "linked.bin"), target);
        });
        Reject("14J.6 rejeita diretório simbólico dentro do modelo", f =>
        {
            var target = Path.Combine(f.Root, "outside-model");
            Directory.CreateDirectory(target);
            File.WriteAllText(Path.Combine(target, "weights.bin"), "outside-payload");
            Directory.CreateSymbolicLink(Path.Combine(f.ModelDirectory, "linked-directory"), target);
        });
    }

    private static void Reject(string message, Action<Fixture> mutate)
    {
        WithFixture(f =>
        {
            mutate(f);
            Check(!WhisperXRuntimeAttestationValidator.TryValidate(
                    f.ManifestPath, f.ModelDirectory, f.WorkerPath, out _, out var failure) &&
                  !string.IsNullOrWhiteSpace(failure),
                message);
        });
    }

    private static void WithFixture(Action<Fixture> action)
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-whisperx-attestation-" + Guid.NewGuid().ToString("N"));
        var model = Path.Combine(root, "model");
        Directory.CreateDirectory(model);
        Directory.CreateDirectory(root);
        var worker = Path.Combine(root, "align.py");
        var manifest = Path.Combine(root, "offline-manifest.json");
        try
        {
            File.WriteAllText(Path.Combine(model, "weights.bin"), "synthetic-model-payload");
            File.WriteAllText(worker, "print('synthetic worker')\n");
            var fingerprint = WhisperXRuntimeAttestationValidator.ComputeDirectoryFingerprint(model);
            var workerHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(worker);
            var fixture = new Fixture(root, model, worker, manifest, fingerprint, workerHash);
            fixture.WriteManifest();
            action(fixture);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    private sealed class Fixture(
        string root, string modelDirectory, string workerPath, string manifestPath,
        WhisperXDirectoryFingerprint modelFingerprint, string workerHash)
    {
        public string Root { get; } = root;
        public string ModelDirectory { get; } = modelDirectory;
        public string WorkerPath { get; } = workerPath;
        public string ManifestPath { get; } = manifestPath;
        public WhisperXDirectoryFingerprint ModelFingerprint { get; } = modelFingerprint;
        public string WorkerHash { get; } = workerHash;
        private readonly Dictionary<string, object?> values = new()
        {
            ["status"] = "verified_offline",
            ["language"] = "pt",
            ["device"] = "cpu",
            ["alignment_model"] = ExpectedModel,
            ["offline"] = true
        };

        public void WriteManifest()
        {
            values.TryAdd("model_directory", ModelDirectory);
            values.TryAdd("model_directory_sha256", ModelFingerprint.Sha256);
            values.TryAdd("model_file_count", ModelFingerprint.FileCount);
            values.TryAdd("model_total_bytes", ModelFingerprint.TotalBytes);
            values.TryAdd("worker_script_sha256", WorkerHash);
            File.WriteAllText(ManifestPath, JsonSerializer.Serialize(values));
        }

        public void Set(string key, object? value)
        {
            values[key] = value;
            WriteManifest();
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
