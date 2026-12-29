using System.IO;
using System.Net.Http;
using System.Security.Cryptography;

namespace Lyravoxen.Services;

public sealed record WhisperModelDownloadProgress(
    long BytesDownloaded, long TotalBytes, double? Percent, string Message);

/// <summary>
/// Installs the pinned Whisper.net 1.9.1 base model with cancellation, byte progress and SHA-256 verification.
/// </summary>
public static class WhisperModelManager
{
    public const long ExpectedBytes = 147951465;
    public const string ExpectedSha256 = "60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe";
    public const string ModelUrl = "https://huggingface.co/sandrohanea/whisper.net/resolve/v4/classic/ggml-base.bin";
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromHours(1) };

    public static double CalculatePercent(long downloadedBytes) =>
        Math.Clamp(downloadedBytes * 100d / ExpectedBytes, 0, 100);

    public static bool IsInstalled(string path) =>
        File.Exists(path) && new FileInfo(path).Length == ExpectedBytes;

    public static async Task EnsureInstalledAsync(
        string path, IProgress<WhisperModelDownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        if (File.Exists(fullPath))
        {
            var existingLength = new FileInfo(fullPath).Length;
            if (existingLength == ExpectedBytes)
            {
                string existingHash;
                await using (var existing = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                    1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    existingHash = Convert.ToHexString(await SHA256.HashDataAsync(existing, cancellationToken))
                        .ToLowerInvariant();
                }

                if (string.Equals(existingHash, ExpectedSha256, StringComparison.Ordinal))
                {
                    progress?.Report(new WhisperModelDownloadProgress(ExpectedBytes, ExpectedBytes, 100,
                        "Modelo Whisper instalado e íntegro."));
                    return;
                }

                // Close the verification stream before moving the file (required on Windows).
                var corruptPath = fullPath + ".corrupt." + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                File.Move(fullPath, corruptPath, overwrite: false);
                throw new InvalidDataException("O modelo local não passou na verificação SHA-256 e foi isolado. Tente instalar novamente.");
            }

            var invalidPath = fullPath + ".invalid." + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            File.Move(fullPath, invalidPath, overwrite: false);
        }

        var temporaryPath = fullPath + ".download";
        try
        {
            progress?.Report(new WhisperModelDownloadProgress(0, ExpectedBytes, 0, "Conectando ao repositório oficial do modelo..."));
            using var response = await Client.GetAsync(ModelUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var contentLength = response.Content.Headers.ContentLength;
            if (contentLength.HasValue && contentLength.Value != ExpectedBytes)
                throw new InvalidDataException("O tamanho informado pelo servidor não corresponde ao modelo Whisper esperado.");

            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            await using var output = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None,
                1024 * 1024, FileOptions.Asynchronous | FileOptions.WriteThrough);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var buffer = new byte[256 * 1024];
            long downloaded = 0;
            long lastReport = 0;

            while (true)
            {
                var read = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);
                if (read == 0) break;
                downloaded += read;
                if (downloaded > ExpectedBytes)
                    throw new InvalidDataException("O download excedeu o tamanho oficial esperado.");
                hash.AppendData(buffer, 0, read);
                await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);

                if (downloaded - lastReport >= 512 * 1024)
                {
                    lastReport = downloaded;
                    var percent = CalculatePercent(downloaded);
                    progress?.Report(new WhisperModelDownloadProgress(downloaded, ExpectedBytes, percent,
                        "Baixando modelo Whisper..."));
                }
            }

            await output.FlushAsync(cancellationToken).ConfigureAwait(false);
            var actualHash = Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
            if (downloaded != ExpectedBytes || !string.Equals(actualHash, ExpectedSha256, StringComparison.Ordinal))
                throw new InvalidDataException("O download do modelo Whisper não passou na verificação de tamanho/SHA-256.");

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, fullPath, overwrite: true);
            progress?.Report(new WhisperModelDownloadProgress(downloaded, ExpectedBytes, 100,
                "Modelo Whisper baixado e verificado com sucesso."));
        }
        catch
        {
            try { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); } catch { }
            throw;
        }
    }
}