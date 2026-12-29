using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;

/// <summary>
/// Exercises the exact Whisper.net assembly and native NoAVX files shipped in the
/// published Windows application. It does not download a model, modify the app,
/// or claim acoustic inference/older physical CPU certification.
/// </summary>
internal static class WhisperNoAvxPublishedSmoke
{
    public static void Verify(string publishedDirectory)
    {
        if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new PlatformNotSupportedException("Expected Windows x64 runner.");
        publishedDirectory = Path.GetFullPath(publishedDirectory);
        var nativeDirectory = Path.Combine(publishedDirectory, "runtimes", "noavx", "win-x64");
        foreach (var name in new[] { "ggml-base-whisper.dll", "ggml-cpu-whisper.dll",
                     "ggml-whisper.dll", "whisper.dll" })
        {
            var file = new FileInfo(Path.Combine(nativeDirectory, name));
            if (!file.Exists || file.Length == 0)
                throw new InvalidOperationException("Published NoAVX dependency missing or empty: " + name);
        }

        // No separate NuGet dependency in this test: use the actual shipped assembly.
        var assemblyPath = Path.Combine(publishedDirectory, "Whisper.net.dll");
        var assembly = Assembly.LoadFrom(assemblyPath);
        if (!string.Equals(Path.GetFullPath(assembly.Location), assemblyPath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Whisper smoke test did not load the published assembly.");
        var options = assembly.GetType("Whisper.net.LibraryLoader.RuntimeOptions", throwOnError: true)!;
        var runtime = assembly.GetType("Whisper.net.LibraryLoader.RuntimeLibrary", throwOnError: true)!;
        var order = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(runtime))!;
        order.Add(Enum.Parse(runtime, "CpuNoAvx"));
        options.GetProperty("RuntimeLibraryOrder")!.SetValue(null, order);
        options.GetProperty("LibraryPath")!.SetValue(null, assemblyPath);
        var factory = assembly.GetType("Whisper.net.WhisperFactory", throwOnError: true)!;
        var supported = (IEnumerable<string>)factory.GetMethod("GetSupportedLanguages", Type.EmptyTypes)!
            .Invoke(null, null)!;
        // Enumerating calls the real native library; verifies loading and a native API.
        if (!supported.Contains("pt", StringComparer.Ordinal))
            throw new InvalidOperationException("Published Whisper NoAVX runtime does not enumerate Portuguese.");
        if (!string.Equals(options.GetProperty("LoadedLibrary")!.GetValue(null)?.ToString(), "CpuNoAvx",
                StringComparison.Ordinal))
            throw new InvalidOperationException("Whisper smoke test did not use the required NoAVX runtime.");
        Console.WriteLine("PASS: published Whisper.net NoAVX dependency set, runtime selection and native Portuguese language API.");
    }
}
