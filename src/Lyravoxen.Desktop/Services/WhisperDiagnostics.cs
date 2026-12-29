using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using Whisper.net;
using Whisper.net.LibraryLoader;
using Whisper.net.Logger;

namespace Lyravoxen.Services;

/// <summary>
/// Cria o modelo Whisper e, se a biblioteca nativa não carregar, explica o motivo provável
/// em português (em vez da mensagem técnica da biblioteca).
/// </summary>
internal static class WhisperDiagnostics
{
    private static readonly object RuntimeSelectionLock = new();
    private static string _runtimeSelectionReason = "not_evaluated";

    public static WhisperFactory CreateFactory(string modelPath)
    {
        // Whisper.net 1.8.1 emits the exact dependency and loader error before
        // returning its aggregate failure. Keep a bounded trace only for this attempt.
        var loaderTrace = new Queue<string>();
        using var loaderLogger = LogProvider.AddLogger((level, message) =>
        {
            if (level != WhisperLogLevel.Debug || string.IsNullOrWhiteSpace(message)) return;
            lock (loaderTrace)
            {
                if (loaderTrace.Count >= 80) loaderTrace.Dequeue();
                loaderTrace.Enqueue(message.Length > 1024 ? message[..1024] : message);
            }
        });
        try
        {
            ConfigureRuntimeSelectionBeforeFirstFactory();
            return WhisperFactory.FromPath(modelPath);
        }
        catch (Exception ex) when (IsNativeLoadFailure(ex))
        {
            AppLog.Error("Falha ao carregar o whisper", ex);
            string nativeTrace;
            lock (loaderTrace) nativeTrace = string.Join(Environment.NewLine, loaderTrace);
            if (nativeTrace.Length > 0)
                AppLog.Info("Rastreamento do carregador Whisper.net:" + Environment.NewLine + nativeTrace);
            AppLog.Info("Diagnóstico do runtime Whisper após falha:" + Environment.NewLine + DescribeRuntime());
            var missingOpenMp=!File.Exists(Path.Combine(Environment.SystemDirectory,"vcomp140.dll")) &&
                !File.Exists(Path.Combine(AppContext.BaseDirectory,"runtimes","noavx","win-x64","vcomp140.dll"));
            throw new InvalidOperationException(Explain()+(missingOpenMp?
                " VCOMP140.dll ausente nos diretórios de carga. Verifique o Microsoft Visual C++ v14 x64 em https://aka.ms/vc14/vc_redist.x64.exe e execute o diagnóstico após o reparo.":""), ex);
        }
    }


    private static void ConfigureRuntimeSelectionBeforeFirstFactory()
    {
        lock (RuntimeSelectionLock)
        {
            if (RuntimeOptions.LoadedLibrary.HasValue)
            {
                _runtimeSelectionReason = "runtime_already_loaded";
                return;
            }

            var profile = HardwareCapabilityService.GetLocalProfile();
            var decision = WhisperRuntimeSelectionPolicy.Decide(
                RuntimeInformation.ProcessArchitecture,
                profile.Avx, profile.Avx2, profile.Fma, profile.F16C,
                runtimeAlreadyLoaded: false);
            _runtimeSelectionReason = decision.ReasonCode;

            if (!decision.ApplyRuntimeOrder)
                return;

            if(decision.CpuNoAvxOnly)
                AppLog.Info("V434 NoAVX "+WhisperPreload434.Prepare(AppContext.BaseDirectory));
            RuntimeOptions.RuntimeLibraryOrder = decision.CpuNoAvxOnly
                ? new List<RuntimeLibrary> { RuntimeLibrary.CpuNoAvx }
                : new List<RuntimeLibrary> { RuntimeLibrary.Cpu, RuntimeLibrary.CpuNoAvx };
        }
    }

    public static string DescribeRuntime()
    {
        var baseDir = AppContext.BaseDirectory;
        var nativeFiles = new List<string>();
        try
        {
            var runtimes = Path.Combine(baseDir, "runtimes");
            if (Directory.Exists(runtimes))
            {
                nativeFiles.AddRange(Directory.EnumerateFiles(runtimes, "whisper.dll", SearchOption.AllDirectories));
                nativeFiles.AddRange(Directory.EnumerateFiles(runtimes, "ggml*-whisper.dll", SearchOption.AllDirectories));
            }
            var rootLibrary = Path.Combine(baseDir, "whisper.dll");
            if (File.Exists(rootLibrary)) nativeFiles.Add(rootLibrary);
        }
        catch (Exception ex) { AppLog.Error("Falha ao enumerar DLLs Whisper", ex); }

        var loadedNativeModules = new List<string>();
        try
        {
            using var process = Process.GetCurrentProcess();
            foreach (ProcessModule module in process.Modules)
            {
                if (module.ModuleName.Contains("whisper", StringComparison.OrdinalIgnoreCase) ||
                    module.ModuleName.Contains("ggml", StringComparison.OrdinalIgnoreCase))
                    loadedNativeModules.Add(module.FileName);
            }
        }
        catch (Exception ex) { AppLog.Error("Falha ao enumerar módulos nativos carregados do Whisper", ex); }
        var text = new StringBuilder();
        text.AppendLine("Política de seleção Whisper: " + _runtimeSelectionReason);
        text.AppendLine("Runtime nativo selecionado: " + (RuntimeOptions.LoadedLibrary?.ToString() ?? "não identificado"));
        text.AppendLine("Versão gerenciada Whisper.net: " + (typeof(WhisperFactory).Assembly.GetName().Version?.ToString() ?? "desconhecida"));
        text.AppendLine("Sistema operacional: " + RuntimeInformation.OSDescription);
        text.AppendLine("Arquitetura do processo: " + RuntimeInformation.ProcessArchitecture);
        text.AppendLine("CPU ISA: AVX=" + (Avx.IsSupported ? "sim" : "não") +
            "; AVX2=" + (Avx2.IsSupported ? "sim" : "não") +
            "; FMA=" + (Fma.IsSupported ? "sim" : "não") +
            "; F16C=" + (IsF16CSupported() ? "sim" : "não"));
        text.AppendLine("DLL whisper.dll encontradas: " + nativeFiles.Count(file =>
            string.Equals(Path.GetFileName(file), "whisper.dll", StringComparison.OrdinalIgnoreCase)));
        if (OperatingSystem.IsWindows() && RuntimeInformation.ProcessArchitecture == Architecture.X64)
        {
            var noAvxDir = Path.Combine(baseDir, "runtimes", "noavx", "win-x64");
            foreach (var dependency in new[] { "ggml-base-whisper.dll", "ggml-cpu-whisper.dll",
                         "ggml-whisper.dll", "whisper.dll" })
                text.AppendLine("NoAVX x64 " + dependency + ": " +
                    (File.Exists(Path.Combine(noAvxDir, dependency)) ? "presente" : "ausente"));
        }
        text.AppendLine("Módulos nativos Whisper/ggml carregados: " + loadedNativeModules.Count);
        foreach (var file in loadedNativeModules)
            text.AppendLine(" + carregado: " + file);
        foreach (var file in nativeFiles)
            text.AppendLine(" - " + Path.GetRelativePath(baseDir, file));
        return text.ToString();
    }
    private static bool IsF16CSupported()
    {
        // F16C is CPUID leaf 1, ECX bit 29; .NET 8 does not expose a dedicated F16C intrinsic class.
        return X86Base.IsSupported && Avx.IsSupported &&
            (X86Base.CpuId(1, 0).Ecx & (1 << 29)) != 0;
    }
    internal static bool IsNativeLoadFailure(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException!)
        {
            var text = current.Message ?? "";
            if (text.Contains("native whisper library", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("NativeLibrary", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("native library not found", StringComparison.OrdinalIgnoreCase) ||
                current is DllNotFoundException or BadImageFormatException)
                return true;
            if (current.InnerException is null) break;
        }
        return false;
    }

    private static string Explain()
    {
        var text = new StringBuilder("Não foi possível carregar o motor de voz (whisper.dll).");

        var baseDir = AppContext.BaseDirectory;
        var found = new List<string>();
        try
        {
            var runtimes = Path.Combine(baseDir, "runtimes");
            if (Directory.Exists(runtimes))
                found.AddRange(Directory.EnumerateFiles(runtimes, "whisper.dll", SearchOption.AllDirectories));
            if (File.Exists(Path.Combine(baseDir, "whisper.dll"))) found.Add(Path.Combine(baseDir, "whisper.dll"));
        }
        catch { }

        var system = Environment.SystemDirectory;
        var missingCrt = new[] { "vcruntime140.dll", "msvcp140.dll" }
            .Where(name => !File.Exists(Path.Combine(baseDir, name)) && !File.Exists(Path.Combine(system, name)))
            .ToList();

        if (found.Count == 0)
            text.Append(" O arquivo whisper.dll não está na pasta do programa (reinstale a versão mais recente).");
        else if (missingCrt.Count > 0)
            text.Append(" Falta o componente do Windows \"Microsoft Visual C++ Redistributable 2015-2022 (x64)\" (")
                .Append(string.Join(", ", missingCrt)).Append("). Instale-o pelo site da Microsoft (aka.ms/vs/17/release/vc_redist.x64.exe) ou use a versão nova do instalador, que já o inclui.");
        else
            text.Append(" A biblioteca existe, mas o Windows recusou carregá-la.");

        if (!Environment.Is64BitProcess) text.Append(" O programa não está rodando em 64 bits.");
        text.Append(" [AVX: ").Append(Avx.IsSupported ? "sim" : "não")
            .Append("; AVX2: ").Append(Avx2.IsSupported ? "sim" : "não")
            .Append("; seleção runtime: ").Append(_runtimeSelectionReason)
            .Append("; whisper.dll: ").Append(found.Count == 0 ? "ausente" : "presente").Append(']');
        return text.ToString();
    }
}
