using System.Text.Json;
using Lyravoxen.Services;

internal static class Qwen3AsrWorkerClientTests
{
    private const string AudioSha = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

    public static void Run()
    {
        var valid = ValidPayload();
        var parsed = Qwen3AsrWorkerClient.ParseOutput(JsonSerializer.Serialize(valid), AudioSha);
        Check(parsed.EngineId == "qwen3-asr" && parsed.PackageVersion == Qwen3AsrWorkerClient.PackageVersion &&
              parsed.ModelRevision == Qwen3AsrWorkerClient.ModelRevision && parsed.AudioSha256 == AudioSha &&
              parsed.Language == "pt-BR" && parsed.Text == "Senhor, guia meus passos." &&
              parsed.ElapsedMilliseconds == 125.5 && parsed.ShadowOnly,
            "14J.4 aceita payload Qwen3-ASR válido e mantém shadow-only");

        Reject("", AudioSha, "14J.4 rejeita JSON vazio");
        Reject("{", AudioSha, "14J.4 rejeita JSON malformado");
        Reject("[]", AudioSha, "14J.4 rejeita raiz que não é objeto");
        Reject(JsonSerializer.Serialize(valid), "invalid-sha", "14J.4 rejeita SHA esperado malformado");

        RejectField(valid, "schema_version", 2, "14J.4 rejeita schema incompatível");
        RejectField(valid, "status", "failed", "14J.4 rejeita status diferente de succeeded");
        RejectField(valid, "engine_id", "other-engine", "14J.4 rejeita identidade de engine divergente");
        RejectField(valid, "package_version", "9.9.9", "14J.4 rejeita versão de pacote divergente");
        RejectField(valid, "model_repo", "other/model", "14J.4 rejeita repositório de modelo divergente");
        RejectField(valid, "model_revision", "un-pinned", "14J.4 rejeita revisão de modelo não fixada");
        RejectField(valid, "audio_sha256", new string('b', 64), "14J.4 rejeita SHA de áudio divergente");
        RejectField(valid, "language", "en-US", "14J.4 rejeita idioma não suportado");
        RejectField(valid, "text", "", "14J.4 rejeita transcrição vazia");
        RejectField(valid, "text", new string('x', 100_001), "14J.4 rejeita transcrição acima do limite");
        RejectField(valid, "elapsed_ms", -0.01, "14J.4 rejeita elapsed_ms negativo");
        RejectRawField(valid, "elapsed_ms", "1e999", "14J.4 rejeita elapsed_ms não finito/fora de faixa");
        RejectField(valid, "shadow_only", false, "14J.4 rejeita saída que desativa shadow_only");

        var missingText = ValidPayload();
        missingText.Remove("text");
        Reject(JsonSerializer.Serialize(missingText), AudioSha, "14J.4 rejeita campo obrigatório ausente");
        Reject(new string(' ', 128_001), AudioSha, "14J.4 rejeita stdout acima do limite");
    }

    private static Dictionary<string, object?> ValidPayload() => new()
    {
        ["schema_version"] = 1,
        ["status"] = "succeeded",
        ["engine_id"] = "qwen3-asr",
        ["package_version"] = Qwen3AsrWorkerClient.PackageVersion,
        ["model_repo"] = Qwen3AsrWorkerClient.ModelRepo,
        ["model_revision"] = Qwen3AsrWorkerClient.ModelRevision,
        ["shadow_only"] = true,
        ["audio_sha256"] = AudioSha,
        ["language"] = "pt-BR",
        ["text"] = "Senhor, guia meus passos.",
        ["elapsed_ms"] = 125.5
    };

    private static void RejectField(Dictionary<string, object?> source, string field, object? value, string message)
    {
        var copy = new Dictionary<string, object?>(source) { [field] = value };
        Reject(JsonSerializer.Serialize(copy), AudioSha, message);
    }

    private static void RejectRawField(Dictionary<string, object?> source, string field, string rawValue, string message)
    {
        var json = JsonSerializer.Serialize(source);
        var marker = "\"" + field + "\":125.5";
        if (!json.Contains(marker, StringComparison.Ordinal))
            throw new InvalidOperationException("14J.4 raw fixture marker not found.");
        Reject(json.Replace(marker, "\"" + field + "\":" + rawValue, StringComparison.Ordinal),
            AudioSha, message);
    }

    private static void Reject(string output, string expectedSha, string message)
    {
        var rejected = false;
        try { _ = Qwen3AsrWorkerClient.ParseOutput(output, expectedSha); }
        catch (InvalidDataException) { rejected = true; }
        Check(rejected, message);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
