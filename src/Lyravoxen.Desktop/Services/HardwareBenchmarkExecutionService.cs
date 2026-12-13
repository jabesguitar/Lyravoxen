using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record HardwareBenchmarkRun(
    string RunId, DateTimeOffset CapturedAtUtc, string RunKind, string EngineId, string EngineVersion,
    string WorkerVersion, string AudioSha256, string ModelSha256, double AudioDurationSeconds,
    double ElapsedMilliseconds, double? ProcessCpuMilliseconds, double? AverageCpuPercentOfMachine,
    long? WorkingSetBytes, long? PeakWorkingSetBytes, long ManagedMemoryBytes,
    double RealTimeFactor, HardwareCapabilityProfile Hardware)
{
    public int? WorkerProcessId { get; init; }
    public double? WorkerProcessCpuMilliseconds { get; init; }
    public long? WorkerWorkingSetBytes { get; init; }
    public long? WorkerPeakWorkingSetBytes { get; init; }
    public bool WorkerTelemetryAvailable { get; init; }
}

public sealed record HardwareBenchmarkMeasurement<T>(T Result, HardwareBenchmarkRun Snapshot);

/// <summary>Captures reproducible per-run hardware evidence; physical i5/Xeon validation remains device-bound.</summary>
public static class HardwareBenchmarkExecutionService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static async Task<HardwareBenchmarkMeasurement<T>> MeasureAsync<T>(
        string runId, string runKind, string engineId, string engineVersion, string workerVersion,
        string audioSha256, string modelSha256, double audioDurationSeconds,
        Func<CancellationToken, Task<T>> execute, CancellationToken cancellationToken = default,
        Func<int?>? workerProcessIdProvider = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runId);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineId);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(workerVersion);
        ArgumentNullException.ThrowIfNull(execute);
        if (!string.Equals(runKind,"cold",StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(runKind,"warm",StringComparison.OrdinalIgnoreCase))
            throw new ArgumentOutOfRangeException(nameof(runKind),"Run kind must be cold or warm.");
        if (!IsSha256(audioSha256)) throw new ArgumentException("Audio SHA-256 is invalid.",nameof(audioSha256));
        if (!IsSha256(modelSha256)) throw new ArgumentException("Model SHA-256 is invalid.",nameof(modelSha256));
        if (!double.IsFinite(audioDurationSeconds) || audioDurationSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(audioDurationSeconds));

        cancellationToken.ThrowIfCancellationRequested();
        var hardware = HardwareCapabilityService.GetLocalProfile();
        var capturedAt = DateTimeOffset.UtcNow;
        using var process = Process.GetCurrentProcess();
        var cpuBefore = TryReadCpuMilliseconds(process);
        var workerPidBefore = TryGetWorkerPid(workerProcessIdProvider);
        using var workerBefore = TryGetProcess(workerPidBefore);
        var workerStartTimeBefore = workerBefore is null ? null : TryReadStartTimeUtc(workerBefore);
        var workerCpuBefore = workerBefore is null ? null : TryReadCpuMilliseconds(workerBefore);
        var stopwatch = Stopwatch.StartNew();
        var result = await execute(cancellationToken).ConfigureAwait(false);
        stopwatch.Stop();
        cancellationToken.ThrowIfCancellationRequested();
        process.Refresh();
        var workerPidAfter = TryGetWorkerPid(workerProcessIdProvider);
        using var workerAfter = TryGetProcess(workerPidAfter);
        if (workerAfter is not null) workerAfter.Refresh();
        var workerStartTimeAfter = workerAfter is null ? null : TryReadStartTimeUtc(workerAfter);
        var sameWorkerProcess = workerPidBefore.HasValue && workerPidAfter.HasValue &&
            workerPidBefore.Value == workerPidAfter.Value &&
            workerStartTimeBefore.HasValue && workerStartTimeAfter.HasValue &&
            workerStartTimeBefore.Value == workerStartTimeAfter.Value;

        var elapsed = Math.Max(0,stopwatch.Elapsed.TotalMilliseconds);
        var cpuAfter = TryReadCpuMilliseconds(process);
        double? cpuDelta = cpuBefore.HasValue && cpuAfter.HasValue
            ? Math.Max(0,cpuAfter.Value-cpuBefore.Value) : null;
        double? cpuPercent = cpuDelta.HasValue && elapsed > 0
            ? Math.Clamp(cpuDelta.Value/(elapsed*Math.Max(1,hardware.LogicalProcessors))*100,0,100) : null;

        var workerCpuAfter = workerAfter is null ? null : TryReadCpuMilliseconds(workerAfter);
        double? workerCpuDelta = sameWorkerProcess && workerCpuBefore.HasValue && workerCpuAfter.HasValue
            ? Math.Max(0,workerCpuAfter.Value-workerCpuBefore.Value) : null;
        var snapshot = new HardwareBenchmarkRun(runId,capturedAt,runKind.ToLowerInvariant(),
            engineId,engineVersion,workerVersion,audioSha256.ToLowerInvariant(),modelSha256.ToLowerInvariant(),
            audioDurationSeconds,elapsed,cpuDelta,cpuPercent,TryReadWorkingSet(process,false),
            TryReadWorkingSet(process,true),GC.GetTotalMemory(false),
            elapsed/(audioDurationSeconds*1000.0),hardware)
        {
            WorkerProcessId = workerAfter?.Id ?? workerPidAfter,
            WorkerProcessCpuMilliseconds = workerCpuDelta,
            WorkerWorkingSetBytes = workerAfter is null ? null : TryReadWorkingSet(workerAfter,false),
            WorkerPeakWorkingSetBytes = workerAfter is null ? null : TryReadWorkingSet(workerAfter,true),
            WorkerTelemetryAvailable = workerAfter is not null
        };
        cancellationToken.ThrowIfCancellationRequested();
        return new HardwareBenchmarkMeasurement<T>(result,snapshot);
    }

    public static Task ExportJsonAsync(string filePath,IReadOnlyList<HardwareBenchmarkRun> runs,
        CancellationToken cancellationToken=default)
    {
        ValidateExport(filePath,runs);
        return WriteAsync(filePath,JsonSerializer.Serialize(runs,JsonOptions),cancellationToken);
    }

    public static Task ExportCsvAsync(string filePath,IReadOnlyList<HardwareBenchmarkRun> runs,
        CancellationToken cancellationToken=default)
    {
        ValidateExport(filePath,runs);
        var b=new StringBuilder();
        b.AppendLine("RunId,CapturedAtUtc,RunKind,EngineId,EngineVersion,WorkerVersion,AudioSha256,ModelSha256,AudioDurationSeconds,ElapsedMilliseconds,ProcessCpuMilliseconds,AverageCpuPercentOfMachine,WorkingSetBytes,PeakWorkingSetBytes,ManagedMemoryBytes,RealTimeFactor,WorkerProcessId,WorkerProcessCpuMilliseconds,WorkerWorkingSetBytes,WorkerPeakWorkingSetBytes,WorkerTelemetryAvailable,OperatingSystem,Architecture,CpuIdentifier,LogicalProcessors,AvailableMemoryBytes,PhysicalMemoryQuerySupported,PhysicalMemoryTotalBytes,PhysicalMemoryAvailableBytes,Avx,Avx2,Fma,RecommendedProfile");
        foreach(var run in runs)
        {
            var h=run.Hardware;
            var values=new[]
            {
                run.RunId,run.CapturedAtUtc.ToUniversalTime().ToString("O",CultureInfo.InvariantCulture),
                run.RunKind,run.EngineId,run.EngineVersion,run.WorkerVersion,run.AudioSha256,run.ModelSha256,
                Number(run.AudioDurationSeconds),Number(run.ElapsedMilliseconds),Number(run.ProcessCpuMilliseconds),
                Number(run.AverageCpuPercentOfMachine),Number(run.WorkingSetBytes),Number(run.PeakWorkingSetBytes),
                Number(run.ManagedMemoryBytes),Number(run.RealTimeFactor),Number(run.WorkerProcessId),
                Number(run.WorkerProcessCpuMilliseconds),Number(run.WorkerWorkingSetBytes),Number(run.WorkerPeakWorkingSetBytes),
                run.WorkerTelemetryAvailable.ToString(CultureInfo.InvariantCulture),h.OperatingSystem,h.Architecture,
                h.CpuIdentifier,Number(h.LogicalProcessors),Number(h.AvailableMemoryBytes),
                h.PhysicalMemoryQuerySupported.ToString(CultureInfo.InvariantCulture),Number(h.PhysicalMemoryTotalBytes),
                Number(h.PhysicalMemoryAvailableBytes),h.Avx.ToString(CultureInfo.InvariantCulture),
                h.Avx2.ToString(CultureInfo.InvariantCulture),h.Fma.ToString(CultureInfo.InvariantCulture),h.RecommendedProfile
            };
            b.AppendLine(string.Join(",",values.Select(EscapeCsv)));
        }
        return WriteAsync(filePath,b.ToString(),cancellationToken);
    }

    private static void ValidateExport(string path,IReadOnlyList<HardwareBenchmarkRun> runs)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(runs);
        if(runs.Count==0 || runs.Any(run=>run is null || run.Hardware is null))
            throw new ArgumentException("At least one complete hardware benchmark run is required.",nameof(runs));
    }

    private static async Task WriteAsync(string path,string content,CancellationToken token)
    {
        var full=Path.GetFullPath(path);
        var dir=Path.GetDirectoryName(full);
        if(!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
        await File.WriteAllTextAsync(full,content,new UTF8Encoding(false),token).ConfigureAwait(false);
    }

    private static int? TryGetWorkerPid(Func<int?>? provider)
    {
        try { return provider?.Invoke(); }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or NotSupportedException)
        { return null; }
    }

    private static Process? TryGetProcess(int? processId)
    {
        if (!processId.HasValue || processId.Value <= 0) return null;
        try { return Process.GetProcessById(processId.Value); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception or NotSupportedException)
        { return null; }
    }

    private static DateTime? TryReadStartTimeUtc(Process process)
    {
        try { return process.StartTime.ToUniversalTime(); }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException)
        { return null; }
    }

    private static double? TryReadCpuMilliseconds(Process process)
    {
        try{return process.TotalProcessorTime.TotalMilliseconds;}
        catch(Exception ex) when(ex is InvalidOperationException or Win32Exception or NotSupportedException){return null;}
    }

    private static long? TryReadWorkingSet(Process process,bool peak)
    {
        try{return peak?process.PeakWorkingSet64:process.WorkingSet64;}
        catch(Exception ex) when(ex is InvalidOperationException or Win32Exception or NotSupportedException){return null;}
    }

    private static bool IsSha256(string? value)=>value is {Length:64} && value.All(Uri.IsHexDigit);
    private static string Number(double value)=>value.ToString("R",CultureInfo.InvariantCulture);
    private static string Number(double? value)=>value.HasValue?Number(value.Value):"";
    private static string Number(long? value)=>value?.ToString(CultureInfo.InvariantCulture)??"";
    private static string Number(long value)=>value.ToString(CultureInfo.InvariantCulture);
    private static string Number(int value)=>value.ToString(CultureInfo.InvariantCulture);
    private static string EscapeCsv(string value) => "\"" + (value ?? "").Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
