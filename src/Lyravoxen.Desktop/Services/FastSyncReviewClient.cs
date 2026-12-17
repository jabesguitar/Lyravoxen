using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>Optional, local, review-only FastSync transport. The stable preparation and
/// projection services remain unchanged. Never downloads or applies new cues.</summary>
internal static class FastSyncReviewClient
{
    private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "FastSync");
    private static readonly ConcurrentDictionary<string, byte> Active = new(StringComparer.Ordinal);
    private static readonly ConcurrentDictionary<string, string> Generations = new(StringComparer.Ordinal);
    internal static bool IsActiveGeneration(string id, string generation) =>
        Generations.TryGetValue(id, out var value) && string.Equals(value, generation, StringComparison.Ordinal);
    private static readonly SemaphoreSlim Worker = new(1, 1);
    private static readonly object Admission = new();
    private static bool Maintenance;
    internal static bool TryBeginMaintenance()
    {
        lock (Admission) { if (Maintenance || Active.Count != 0) return false; Maintenance = true; return true; }
    }
    internal static void EndMaintenance() { lock (Admission) Maintenance = false; }

    public static void TryQueue(string videoId, bool offline, Action<string> report)
    {
        if (!FastSyncCatalogueService.IsKey(videoId)) return;
        var settingsPath = Path.Combine(Root, "runtime.json");
        var manifestPath = Path.Combine(Root, "catalogue", videoId + ".json");
        var indexPath = Path.Combine(Root, "catalogue", "index.json");
        if (!File.Exists(settingsPath) || (!File.Exists(manifestPath) && !File.Exists(indexPath))) return;
        lock (Admission)
        {
            if (Maintenance || Active.Count >= 3 || !Active.TryAdd(videoId, 0)) return;
        }
        _ = Task.Run(async () =>
        {
            try
            {
                await Worker.WaitAsync().ConfigureAwait(false);
                try { await RunAsync(videoId, offline, settingsPath, manifestPath, report).ConfigureAwait(false); }
                finally { Worker.Release(); }
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                report("FastSync: revisão indisponível; preparação original preservada.");
                AppLog.Info("[FastSync review] " + ex.GetType().Name);
            }
            finally { Active.TryRemove(videoId, out _); }
        });
    }

    internal static void TryQueueLocal(string path, Action<string> report)
    {
        if (!File.Exists(Path.Combine(Root, "runtime.json")) || !File.Exists(FastSyncCatalogueService.IndexPath)) return;
        _ = Task.Run(() =>
        {
            try { TryQueue(FastSyncCatalogueService.LocalId(path), offline: true, report); }
            catch (Exception ex) { AppLog.Info("[FastSync local] " + ex.GetType().Name); }
        });
    }

    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }
    private static bool IsHash(string? value) => value is not null && Regex.IsMatch(value, "^[0-9a-f]{64}$");

    private static async Task RunAsync(string videoId, bool offline, string settingsPath, string manifestPath, Action<string> report)
    {
        if (new FileInfo(settingsPath).Length > 65536 || (File.Exists(manifestPath) && new FileInfo(manifestPath).Length > 2000000))
            throw new InvalidDataException("FastSync settings limit");
        using var settingsDoc = JsonDocument.Parse(await File.ReadAllTextAsync(settingsPath).ConfigureAwait(false));
        var settings = settingsDoc.RootElement;
        if (!settings.TryGetProperty("enabled", out var enabled) || enabled.ValueKind != JsonValueKind.True) return;
        var python = settings.GetProperty("pythonExecutable").GetString() ?? "";
        var script = settings.GetProperty("workerScript").GetString() ?? "";
        var scriptHash = settings.GetProperty("workerSha256").GetString();
        if (!Path.IsPathFullyQualified(python) || !File.Exists(python) ||
            !Path.IsPathFullyQualified(script) || !File.Exists(script) || !IsHash(scriptHash) ||
            !string.Equals(Hash(script), scriptHash, StringComparison.Ordinal))
            throw new InvalidDataException("FastSync runtime identity");
        if (settings.TryGetProperty("bundleRoot", out var bundleRoot) &&
            settings.TryGetProperty("bundleManifestSha256", out var bundleDigest))
        {
            var root = bundleRoot.GetString() ?? "";
            var expectedEntry = Path.GetFullPath(Path.Combine(root, "tools", "jabesengine", "candidates", "v78_fastsync_integrated.py"));
            if (!string.Equals(expectedEntry, Path.GetFullPath(script), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("FastSync package entry");
            FastSyncRuntimeSetup.VerifyBundle(root, bundleDigest.GetString());
        }
        JsonObject manifest;
        if (File.Exists(manifestPath))
        {
            manifest = JsonNode.Parse(await File.ReadAllTextAsync(manifestPath).ConfigureAwait(false)) as JsonObject
                ?? throw new InvalidDataException("FastSync manifest");
        }
        else
        {
            var indexPath = Path.Combine(Path.GetDirectoryName(manifestPath)!, "index.json");
            if (!File.Exists(indexPath) || new FileInfo(indexPath).Length > 2000000) return;
            var index = JsonNode.Parse(await File.ReadAllTextAsync(indexPath).ConfigureAwait(false)) as JsonObject;
            if (index?["authorized_local_inputs"]?.GetValue<bool>() != true || index["entries"] is not JsonArray entries ||
                entries.Count < 2 || entries.Count > 500) return;
            var targets = entries.OfType<JsonObject>().Where(e =>
                e["id"]?.GetValue<string>() == videoId && e["role"]?.GetValue<string>() == "playback" &&
                e["authorized"]?.GetValue<bool>() == true).ToArray();
            if (targets.Length != 1) return;
            manifest = new JsonObject
            {
                ["authorized_local_inputs"] = true,
                ["catalogue_file"] = "index.json",
                ["target_id"] = videoId,
                ["target"] = targets[0].DeepClone(),
                ["online_metadata"] = index["online_metadata"]?.GetValue<bool>() == true,
                ["allow_direct_media"] = index["allow_direct_media"]?.GetValue<bool>() == true
            };
            foreach (var name in new[] { "model_directory", "local_neural_checkpoints" })
                if (index[name] is { } setting) manifest[name] = setting.DeepClone();
        }
        if (manifest["authorized_local_inputs"]?.GetValue<bool>() != true ||
            manifest["target"]?["id"]?.GetValue<string>() != videoId)
            throw new InvalidDataException("FastSync recording identity");
        var targetHash = manifest["target"]?["sha256"]?.GetValue<string>();
        if (!IsHash(targetHash)) throw new InvalidDataException("FastSync target digest");
        // Reuse the verified local phonetic setup; do not install or mutate it from this worker.
        if (manifest["phonetic_runtime"] is null && WhisperXSetupService.IsPrepared)
        {
            var root = WhisperXSetupService.DataRoot;
            var ffmpeg = File.ReadAllText(Path.Combine(root, "ffmpeg.path")).Trim();
            manifest["phonetic_runtime"] = new JsonObject
            {
                ["python"] = Path.Combine(root, "whisperx-env", "Scripts", "python.exe"),
                ["model_directory"] = Path.Combine(root, "WhisperXModels"),
                ["environment_manifest"] = Path.Combine(root, "whisperx-pt-environment.json"),
                ["ffmpeg"] = ffmpeg
            };
        }
        if (manifest["local_neural_checkpoints"] is null && FastSyncNeuralSetup.GetPreparedCheckpoints() is { } models)
            manifest["local_neural_checkpoints"] = models;
        var generation = Guid.NewGuid().ToString("N");
        manifest["generation"] = generation;
        if (offline)
        {
            manifest["online_metadata"] = false;
            manifest["allow_direct_media"] = false;
        }
        var transient = Path.Combine(Path.GetDirectoryName(manifestPath)!, ".fastsync-" + generation + ".json");
        await File.WriteAllTextAsync(transient, manifest.ToJsonString()).ConfigureAwait(false);
        var directory = Path.Combine(Root, "ReviewReceipts", videoId);
        Directory.CreateDirectory(directory);
        var partial = Path.Combine(directory, generation + ".partial.json");
        Generations[videoId] = generation;
        try
        {
            var info = new ProcessStartInfo
            {
                FileName = python, WorkingDirectory = Path.GetDirectoryName(script)!,
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            info.ArgumentList.Add("-B");
            info.ArgumentList.Add(script);
            info.ArgumentList.Add(transient);
            info.Environment.Remove("PYTHONPATH");
            info.Environment["HF_HUB_OFFLINE"] = "1";
            info.Environment["TRANSFORMERS_OFFLINE"] = "1";
            info.Environment["OMP_NUM_THREADS"] = "2";
            info.Environment["OPENBLAS_NUM_THREADS"] = "1";
            if (offline) info.Environment.Remove("LYRAVOXEN_YOUTUBE_API_KEY");
            using var process = new Process { StartInfo = info };
            if (!process.Start()) throw new InvalidOperationException("FastSync runtime");
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(8));
            var ct = timeout.Token;
            var stderr = process.StandardError.BaseStream.CopyToAsync(Stream.Null, ct);
            string? final = null; var seq = 0; var terminal = false; var lastProcessed = 0;
            try
            {
                while (await process.StandardOutput.ReadLineAsync(ct).ConfigureAwait(false) is { } line)
                {
                    if (terminal || line.Length > 2_000_000 || ++seq > 1024) throw new InvalidDataException("FastSync event limit");
                    using var message = JsonDocument.Parse(line);
                    var e = message.RootElement;
                    if (e.GetProperty("schema").GetString() != "fastsync-integrated-v78" ||
                        e.GetProperty("generation").GetString() != generation ||
                        e.GetProperty("targetId").GetString() != videoId ||
                        e.GetProperty("targetSha256").GetString() != targetHash ||
                        e.GetProperty("sequence").GetInt32() != seq ||
                        e.GetProperty("automaticProjection").ValueKind != JsonValueKind.False)
                        throw new InvalidDataException("FastSync event identity");
                    var stage = e.GetProperty("stage").GetString();
                    if (stage == "transfer_progress" && e.TryGetProperty("total", out var total) && total.ValueKind == JsonValueKind.Number &&
                        total.GetInt32() > 0 && e.TryGetProperty("processed", out var processed) && processed.ValueKind == JsonValueKind.Number)
                    {
                        var p = processed.GetInt32(); var n = total.GetInt32();
                        if (p < 0 || p > n || n > 256) throw new InvalidDataException("FastSync progress");
                        report($"FastSync: {p}/{n} ocorrências examinadas; candidatos para revisão.");
                    }
                    else if (stage is "audit_finished" or "audit_progress")
                    {
                        if (e.GetProperty("requiresReview").ValueKind != JsonValueKind.True ||
                            e.GetProperty("independentLyrics").ValueKind != JsonValueKind.False ||
                            !IsHash(e.GetProperty("referenceSha256").GetString())) throw new InvalidDataException("FastSync review contract");
                        if (e.GetProperty("bindingVersion").GetInt32() != 1 || !IsHash(e.GetProperty("referenceAnnotationSha256").GetString())) throw new InvalidDataException("FastSync binding");
                        var processedCount = e.GetProperty("processed").GetInt32();
                        var targetDuration = e.GetProperty("targetDuration").GetDouble();
                        var referenceDuration = e.GetProperty("referenceDuration").GetDouble();
                        if (!double.IsFinite(targetDuration) || targetDuration <= 0 || targetDuration > 330 || !double.IsFinite(referenceDuration) || referenceDuration <= 0 || referenceDuration > 330 || processedCount < lastProcessed || processedCount < 1 || processedCount > e.GetProperty("total").GetInt32() || (stage == "audit_finished" && processedCount != e.GetProperty("total").GetInt32())) throw new InvalidDataException("FastSync audit clock");
                        var rows = e.GetProperty("rows");
                        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() < 1 || rows.GetArrayLength() > 256 ||
                            rows.GetArrayLength() != e.GetProperty("total").GetInt32()) throw new InvalidDataException("FastSync inventory");
                        var ids = new HashSet<string>(StringComparer.Ordinal);
                        var referenceEnd = 0d; var targetEnd = 0d; var proposed = 0; var rowIndex = 0;
                        foreach (var row in rows.EnumerateArray())
                        {
                            var id = row.GetProperty("line_id").GetString() ?? "";
                            var a = row.GetProperty("reference_start").GetDouble(); var b = row.GetProperty("reference_end").GetDouble();
                            if (id.Length == 0 || !ids.Add(id) || !double.IsFinite(a) || !double.IsFinite(b) || a < referenceEnd || b <= a || b > referenceDuration || !IsHash(row.GetProperty("text_sha256").GetString()) ||
                                row.GetProperty("needs_review").ValueKind != JsonValueKind.True) throw new InvalidDataException("FastSync occurrence");
                            referenceEnd = b;
                            if (row.TryGetProperty("start", out var uNode))
                            {
                                var u = uNode.GetDouble(); var v = row.GetProperty("end").GetDouble();
                                if (rowIndex >= processedCount || !double.IsFinite(u) || !double.IsFinite(v) || u < 0 || v <= u || v > targetDuration || u < targetEnd - .001)
                                    throw new InvalidDataException("FastSync target clock");
                                targetEnd = v; proposed++;
                            }
                            rowIndex++;
                        }
                        if (proposed != e.GetProperty("proposed").GetInt32()) throw new InvalidDataException("FastSync coverage");
                        lastProcessed = processedCount;
                        if (stage == "audit_progress")
                        {
                            await File.WriteAllTextAsync(partial + ".tmp", line, ct).ConfigureAwait(false);
                            File.Move(partial + ".tmp", partial, overwrite: true);
                            report($"FastSync: {proposed} propostas disponíveis para revisão; auditoria continua.");
                        }
                        else { final = line; terminal = true; }
                    }
                    else if (stage == "needs_review") { terminal = true; report("FastSync: referência incerta; preparação original preservada."); }
                }
                await process.WaitForExitAsync(ct).ConfigureAwait(false);
                await stderr.ConfigureAwait(false);
                if (process.ExitCode != 0 || !terminal) throw new InvalidDataException("FastSync incomplete worker");
                if (final is null) return;
                // Content is deliberately not imported into the production cache.
                var output = Path.Combine(directory, generation + ".review.json");
                await File.WriteAllTextAsync(output + ".tmp", final, ct).ConfigureAwait(false);
                File.Move(output + ".tmp", output, false);
                report("FastSync: auditoria concluída; proposta separada para revisão. Projeção original preservada.");
            }
            finally
            {
                if (!process.HasExited) { try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { } }
            }
        }
        finally
        {
            Generations.TryRemove(videoId, out _);
            if (File.Exists(partial)) File.Delete(partial);
            if (File.Exists(partial + ".tmp")) File.Delete(partial + ".tmp");
            if (File.Exists(transient)) File.Delete(transient);
        }
    }
}
