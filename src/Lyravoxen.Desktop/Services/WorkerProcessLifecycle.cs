using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace Lyravoxen.Services;

/// <summary>Best-effort bounded termination and task observation for local AI worker processes.</summary>
internal static class WorkerProcessLifecycle
{
    private static readonly TimeSpan TerminationTimeout = TimeSpan.FromSeconds(5);

    public static async Task<bool> TerminateTreeAsync(Process process)
    {
        ArgumentNullException.ThrowIfNull(process);
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException)
        {
            // The process may have exited between HasExited and Kill, or the OS may deny termination.
        }

        using var timeout = new CancellationTokenSource(TerminationTimeout);
        try
        {
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return process.HasExited;
        }
        return process.HasExited;
    }

    public static async Task ObserveAsync(Task task)
    {
        try
        {
            await task.ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is OperationCanceledException or IOException or ObjectDisposedException)
        {
            // Cancellation and a closed pipe are expected while a worker is being terminated.
        }
    }
}
