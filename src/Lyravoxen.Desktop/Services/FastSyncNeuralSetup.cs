using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Lyravoxen.Services;

/// <summary>Optional experimental CPU complement. Official observed hashes; no bundled weights
/// and no promotion of model output to validated lyrics.</summary>
internal static class FastSyncNeuralSetup
{
    private sealed record Model(string Id, string File, string Sha);
    private static readonly Model[] Models =
    {
        new("demucs_plus", "hdemucs_high_trained.pt", "a004b2790d73ffeaa535db458a1a79b539dfdbafbccc31f275d07e632ebd7816"),
        new("demucs_musdb", "hdemucs_high_musdbhq_only.pt", "85ce4420e0852344b816487b4c4bb821bd406376b93bf684b2b76aa56404c46a")
    };
    private const long Size = 334697255;
    private static string ReadyPath => Path.Combine(FastSyncRuntimeSetup.Root, "neural-ready.json");
    private static string Catalogue => Path.Combine(FastSyncRuntimeSetup.Root, "catalogue");
    private static string Python => Path.Combine(FastSyncRuntimeSetup.Root, "neural-env", "Scripts", "python.exe");

    private static bool Matches(string path, Model model)
    {
        if (!File.Exists(path) || new FileInfo(path).Length != Size) return false;
        using var input = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant() == model.Sha;
    }

    internal static JsonObject? GetPreparedCheckpoints()
    {
        try
        {
            if (!File.Exists(Python) || !File.Exists(ReadyPath) || new FileInfo(ReadyPath).Length > 16384) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(ReadyPath));
            var d = doc.RootElement;
            if (d.GetProperty("schema").GetString() != "fastsync-neural-ready-v1" ||
                d.GetProperty("productionApproved").ValueKind != JsonValueKind.False) return null;
            var result = new JsonObject();
            foreach (var m in Models)
            {
                var relative = "models/" + m.File;
                var local = Path.Combine(Catalogue, "models", m.File);
                if (!File.Exists(local) || new FileInfo(local).Length != Size ||
                    d.GetProperty("models").GetProperty(m.Id).GetString() != m.Sha) return null;
                // The worker rehashes each weight before loading; this is only availability.
                result[m.Id] = new JsonObject { ["path"] = relative, ["sha256"] = m.Sha, ["separateProcess"] = true };
            }
            return result;
        }
        catch { return null; }
    }

    internal static async Task PrepareAsync(string basePython, string entry, IProgress<string>? progress, CancellationToken ct)
    {
        if (File.Exists(ReadyPath)) File.Delete(ReadyPath);
        var venv = Path.GetDirectoryName(Path.GetDirectoryName(Python)!)!;
        if (!File.Exists(Python))
            await FastSyncRuntimeSetup.RunAsync(basePython, new[] { "-m", "venv", venv }, ct).ConfigureAwait(false);
        var requirements = Path.Combine(Path.GetDirectoryName(entry)!, "fastsync-runtime-base.txt");
        var compatible = false;
        try
        {
            await FastSyncRuntimeSetup.RunAsync(Python, new[] { "-c", "import numpy,scipy,imageio_ffmpeg,torch,torchaudio; assert torch.__version__.split('+')[0]=='2.6.0' and torchaudio.__version__.split('+')[0]=='2.6.0' and torch.version.cuda is None" }, ct).ConfigureAwait(false);
            compatible = true;
        }
        catch (InvalidOperationException) { }
        if (!compatible)
        {
            progress?.Report("FastSync: preparando ambiente neural CPU isolado.");
            await FastSyncRuntimeSetup.RunAsync(Python, new[] { "-m", "pip", "--isolated", "install", "--disable-pip-version-check", "--index-url", "https://pypi.org/simple", "-r", requirements }, ct).ConfigureAwait(false);
            await FastSyncRuntimeSetup.RunAsync(Python, new[] { "-m", "pip", "--isolated", "install", "--disable-pip-version-check", "--index-url", "https://download.pytorch.org/whl/cpu", "torch==2.6.0", "torchaudio==2.6.0" }, ct).ConfigureAwait(false);
        }
        await FastSyncRuntimeSetup.RunAsync(Python, new[] { "-m", "pip", "check" }, ct).ConfigureAwait(false);
        var folder = Path.Combine(Catalogue, "models");
        Directory.CreateDirectory(folder);
        var helper = Path.Combine(Path.GetDirectoryName(entry)!, "v78_complement.py");
        foreach (var model in Models)
        {
            var path = Path.Combine(folder, model.File);
            if (!await Task.Run(() => Matches(path, model), ct).ConfigureAwait(false))
            {
                progress?.Report("FastSync: obtendo " + model.Id + " da fonte oficial, com verificação de integridade.");
                await DownloadAsync(model, path, ct).ConfigureAwait(false);
            }
            progress?.Report("FastSync: verificando carregamento CPU de " + model.Id + ".");
            var reply = await FastSyncRuntimeSetup.RunAsync(Python, new[] { "-B", helper, "--verify", Catalogue, "models/" + model.File, model.Sha }, ct).ConfigureAwait(false);
            using var probe = JsonDocument.Parse(reply.Trim());
            if (probe.RootElement.GetProperty("strictLoad").ValueKind != JsonValueKind.True ||
                probe.RootElement.GetProperty("sha256").GetString() != model.Sha)
                throw new InvalidDataException("Modelo complementar não verificado.");
        }
        var manifest = JsonSerializer.Serialize(new { schema = "fastsync-neural-ready-v1", productionApproved = false,
            models = Models.ToDictionary(m => m.Id, m => m.Sha) });
        var tmp = ReadyPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { await File.WriteAllTextAsync(tmp, manifest, ct).ConfigureAwait(false); File.Move(tmp, ReadyPath, overwrite: true); }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
        progress?.Report("FastSync: base e complementos neurais preparados para revisão experimental.");
    }

    private static async Task DownloadAsync(Model model, string destination, CancellationToken ct)
    {
        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(8) };
        var url = "https://download-r2.pytorch.org/torchaudio/models/" + model.File;
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length != Size) throw new InvalidDataException("Tamanho inesperado do modelo.");
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromMinutes(8));
        var token = deadline.Token;
        var temp = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false))
            await using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true))
            {
                var buffer = new byte[65536]; long total = 0;
                while (true)
                {
                    var read = await input.ReadAsync(buffer.AsMemory(), token).ConfigureAwait(false);
                    if (read == 0) break;
                    total += read;
                    if (total > Size) throw new InvalidDataException("Modelo excedeu tamanho verificado.");
                    await output.WriteAsync(buffer.AsMemory(0, read), token).ConfigureAwait(false);
                }
                if (total != Size) throw new InvalidDataException("Download incompleto.");
            }
            if (!Matches(temp, model)) throw new InvalidDataException("SHA-256 do modelo divergente.");
            File.Move(temp, destination, overwrite: true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
