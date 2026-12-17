using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Separate local FastSync base, provisioned only through the existing consented setup.
/// Never changes the WhisperX environment, downloads model weights, or applies lyrics.</summary>
internal static class FastSyncRuntimeSetup
{
    private const string Entry = "tools/jabesengine/candidates/v78_fastsync_integrated.py";
    internal static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "FastSync");

    private static string Sha256(string path)
    {
        using var input = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant();
    }

    // Git object identity of the committed text; normalize checkout newline conversion.
    // Not a publisher signature or proof of model qualification.
    private static string GitBlob(string path)
    {
        var data = Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n").Replace("\r", "\n"));
        var header = Encoding.ASCII.GetBytes("blob " + data.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\0");
        return Convert.ToHexString(SHA1.HashData(header.Concat(data).ToArray())).ToLowerInvariant();
    }

    internal static string VerifyBundle(string root, string? expectedManifestHash = null)
    {
        var manifest = Path.Combine(root, "fastsync-source-inventory.json");
        if (!File.Exists(manifest) || new FileInfo(manifest).Length > 65536)
            throw new InvalidDataException("Inventário FastSync ausente.");
        var digest = Sha256(manifest);
        if (expectedManifestHash is not null && digest != expectedManifestHash)
            throw new InvalidDataException("Inventário FastSync alterado.");
        using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
        var m = doc.RootElement;
        if (m.GetProperty("schema").GetString() != "fastsync-source-inventory-v1" ||
            m.GetProperty("entrypoint").GetString() != Entry)
            throw new InvalidDataException("Formato FastSync.");
        var files = m.GetProperty("files");
        if (files.ValueKind != JsonValueKind.Array || files.GetArrayLength() != 19)
            throw new InvalidDataException("Inventário FastSync incompleto.");
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in files.EnumerateArray())
        {
            var relative = f.GetProperty("path").GetString() ?? "";
            if (Path.IsPathRooted(relative) || relative.Contains('\\') ||
                relative.Split('/').Any(s => s is ".." or "." or "") || !seen.Add(relative))
                throw new InvalidDataException("Caminho FastSync inválido.");
            var path = Path.GetFullPath(Path.Combine(root, relative));
            var inside = Path.GetRelativePath(root, path);
            if (inside.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
                Path.IsPathRooted(inside) || !File.Exists(path) || new FileInfo(path).Length > 2_000_000 ||
                GitBlob(path) != f.GetProperty("gitBlobSha1").GetString())
                throw new InvalidDataException("Arquivo FastSync divergente: " + relative);
        }
        if (!seen.Contains(Entry)) throw new InvalidDataException("Entrada FastSync ausente.");
        return digest;
    }

    public static async Task PrepareAsync(IProgress<string>? progress, CancellationToken ct)
    {
        if (!FastSyncReviewClient.TryBeginMaintenance()) throw new InvalidOperationException("FastSync: aguarde a análise atual terminar antes de preparar o ambiente.");
        try { await PrepareCoreAsync(progress, ct).ConfigureAwait(false); }
        finally { FastSyncReviewClient.EndMaintenance(); }
    }

    private static async Task PrepareCoreAsync(IProgress<string>? progress, CancellationToken ct)
    {
        var bundle = Path.Combine(AppContext.BaseDirectory, "ai", "fastsync");
        var digest = VerifyBundle(bundle);
        var basePython = Path.Combine(WhisperXSetupService.DataRoot, "whisperx-env", "Scripts", "python.exe");
        if (!WhisperXSetupService.IsPrepared || !File.Exists(basePython))
            throw new InvalidOperationException("Prepare primeiro o ambiente de canto.");
        var root = Root;
        Directory.CreateDirectory(root);
        var venv = Path.Combine(root, "base-env");
        var python = Path.Combine(venv, "Scripts", "python.exe");
        var entry = Path.Combine(bundle, Entry.Replace('/', Path.DirectorySeparatorChar));
        var requirements = Path.Combine(Path.GetDirectoryName(entry)!, "fastsync-runtime-base.txt");
        if (!File.Exists(python))
        {
            progress?.Report("FastSync: preparando ambiente isolado.");
            await RunAsync(basePython, new[] { "-m", "venv", venv }, ct).ConfigureAwait(false);
        }
        progress?.Report("FastSync: preparando dependências básicas gratuitas.");
        await RunAsync(python, new[] { "-m", "pip", "--isolated", "install", "--disable-pip-version-check", "--index-url", "https://pypi.org/simple", "-r", requirements }, ct).ConfigureAwait(false);
        await RunAsync(python, new[] { "-m", "pip", "check" }, ct).ConfigureAwait(false);
        var preflight = await RunAsync(python, new[] { "-B", entry, "--preflight" }, ct).ConfigureAwait(false);
        using var probe = JsonDocument.Parse(preflight.Trim());
        if (probe.RootElement.GetProperty("baseReady").ValueKind != JsonValueKind.True)
            throw new InvalidDataException("FastSync: base não passou na verificação.");
        VerifyBundle(bundle, digest);
        var settings = new
        {
            enabled = true, pythonExecutable = python, workerScript = entry,
            workerSha256 = Sha256(entry), bundleRoot = bundle, bundleManifestSha256 = digest
        };
        var path = Path.Combine(root, "runtime.json");
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(settings), ct).ConfigureAwait(false);
            File.Move(temp, path, overwrite: true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
        Directory.CreateDirectory(Path.Combine(root, "catalogue"));
        progress?.Report("FastSync: base preparada; preparando complementos neurais experimentais.");
        try { await FastSyncNeuralSetup.PrepareAsync(basePython, entry, progress, ct).ConfigureAwait(false); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        { progress?.Report("FastSync: base pronta; complementos indisponíveis: " + ex.Message); }
    }

    internal static async Task<string> RunAsync(string exe, IEnumerable<string> args, CancellationToken ct)
    {
        var start = new ProcessStartInfo
        {
            FileName = exe, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        foreach (var a in args) start.ArgumentList.Add(a);
        start.Environment["HF_HUB_OFFLINE"] = "1";
        start.Environment["TRANSFORMERS_OFFLINE"] = "1";
        start.Environment["PYTHONIOENCODING"] = "utf-8";
        start.Environment.Remove("PYTHONPATH");
        using var p = new Process { StartInfo = start };
        if (!p.Start()) throw new InvalidOperationException("FastSync: processo não iniciado.");
        var stdout = p.StandardOutput.ReadToEndAsync(ct);
        var stderr = p.StandardError.ReadToEndAsync(ct);
        try
        {
            await p.WaitForExitAsync(ct).ConfigureAwait(false);
            var output = await stdout.ConfigureAwait(false);
            await stderr.ConfigureAwait(false);
            if (p.ExitCode != 0) throw new InvalidOperationException("FastSync: preparação falhou (" + p.ExitCode + ").");
            return output;
        }
        catch (OperationCanceledException)
        {
            await WorkerProcessLifecycle.TerminateTreeAsync(p).ConfigureAwait(false);
            throw;
        }
    }
}
