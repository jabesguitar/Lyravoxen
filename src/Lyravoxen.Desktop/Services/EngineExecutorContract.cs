using System.IO;
using System.Diagnostics;
using System.Text;

namespace Lyravoxen.Services;

public sealed record EngineExecutionRequest(string EngineId, string EngineVersion, string ExecutablePath,
    IReadOnlyList<string> Arguments, string WorkingDirectory, IReadOnlyDictionary<string, string> Environment,
    TimeSpan Timeout, int MaximumOutputCharacters = 64_000);
public sealed record EngineExecutionResult(string EngineId, string EngineVersion, bool Succeeded, bool TimedOut,
    bool Cancelled, int? ExitCode, string StandardOutput, string StandardError, string? Failure, TimeSpan Elapsed);

/// <summary>Bounded local process runner. No shell; process boundary is not an OS security sandbox.</summary>
public static class EngineExecutorContract
{
    public static async Task<EngineExecutionResult> ExecuteAsync(EngineExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.EngineId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.EngineVersion);
        if (!Path.IsPathFullyQualified(request.ExecutablePath) || !File.Exists(request.ExecutablePath))
            throw new FileNotFoundException("Engine executable must be an existing absolute path.", request.ExecutablePath);
        if (!Path.IsPathFullyQualified(request.WorkingDirectory) || !Directory.Exists(request.WorkingDirectory))
            throw new DirectoryNotFoundException("Engine working directory must exist and be absolute.");
        if (request.Timeout <= TimeSpan.Zero || request.Timeout > TimeSpan.FromHours(2))
            throw new ArgumentOutOfRangeException(nameof(request.Timeout));
        if (request.MaximumOutputCharacters is < 1024 or > 1_000_000)
            throw new ArgumentOutOfRangeException(nameof(request.MaximumOutputCharacters));
        if (request.Arguments.Any(argument => argument is null || argument.Length > 32_768))
            throw new ArgumentException("Engine arguments contain invalid values.", nameof(request));

        var start = new ProcessStartInfo { FileName = request.ExecutablePath, WorkingDirectory = request.WorkingDirectory,
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
        foreach (var arg in request.Arguments) start.ArgumentList.Add(arg);
        foreach (var pair in request.Environment)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || pair.Key.Contains('=') || pair.Value is null || pair.Value.Length > 16_384)
                throw new ArgumentException("Engine environment contains invalid entries.", nameof(request));
            start.Environment[pair.Key] = pair.Value;
        }

        using var process = new Process { StartInfo = start };
        var clock = Stopwatch.StartNew();
        if (!process.Start()) throw new InvalidOperationException("Unable to start local AI engine process.");
        var stdoutTask = ReadBoundedAsync(process.StandardOutput, request.MaximumOutputCharacters);
        var stderrTask = ReadBoundedAsync(process.StandardError, request.MaximumOutputCharacters);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(request.Timeout);
        try
        {
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
            var stdout = await stdoutTask.ConfigureAwait(false);
            var stderr = await stderrTask.ConfigureAwait(false);
            clock.Stop();
            return new EngineExecutionResult(request.EngineId, request.EngineVersion, process.ExitCode == 0,
                false, false, process.ExitCode, stdout, stderr,
                process.ExitCode == 0 ? null : "Engine returned a non-zero exit code.", clock.Elapsed);
        }
        catch (OperationCanceledException)
        {
            var wasCancelled = cancellationToken.IsCancellationRequested;
            var terminated = await WorkerProcessLifecycle.TerminateTreeAsync(process).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stdoutTask).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stderrTask).ConfigureAwait(false);
            clock.Stop();
            return new EngineExecutionResult(request.EngineId, request.EngineVersion, false, !wasCancelled,
                wasCancelled, process.HasExited ? process.ExitCode : null, "", "",
                terminated ? (wasCancelled ? "Execution cancelled." : "Execution timed out.")
                    : "Process termination could not be confirmed.", clock.Elapsed);
        }
        catch
        {
            await WorkerProcessLifecycle.TerminateTreeAsync(process).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stdoutTask).ConfigureAwait(false);
            await WorkerProcessLifecycle.ObserveAsync(stderrTask).ConfigureAwait(false);
            throw;
        }
    }

    private static async Task<string> ReadBoundedAsync(StreamReader reader, int maximumCharacters)
    {
        var buffer = new char[4096];
        var builder = new StringBuilder(Math.Min(maximumCharacters, 8192));
        var truncated = false;
        while (true)
        {
            var count = await reader.ReadAsync(buffer.AsMemory()).ConfigureAwait(false);
            if (count == 0) break;
            var take = Math.Min(count, Math.Max(0, maximumCharacters - builder.Length));
            if (take > 0) builder.Append(buffer, 0, take);
            if (take < count) truncated = true;
        }
        if (truncated) builder.Append("\n[output truncated]");
        return builder.ToString();
    }
}
