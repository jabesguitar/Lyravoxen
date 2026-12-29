using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Exercises the actual shipped Windows assembly with generated PCM files.
/// No user data, copyrighted music, model downloads, or timeline promotion.
/// </summary>
internal static class PublishedAcousticSmoke
{
    private const int Rate = 24000;
    private const int NoteSamples = Rate / 4;
    private static readonly int[] Notes = { 60,64,67,62,69,65,71,63,66,60,72,65,67,61,64,70 };

    public static void Verify(string publishedDirectory)
    {
        publishedDirectory = Path.GetFullPath(publishedDirectory);
        var folder = Path.Combine(Path.GetTempPath(), "lyravoxen-published-pcm-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        Assembly? Resolve(AssemblyLoadContext context, AssemblyName name)
        {
            // Only managed dependencies from the published application, not arbitrary paths.
            if (name.Name is null || !(name.Name.StartsWith("NAudio", StringComparison.Ordinal) ||
                name.Name == "Lyravoxen.Offline")) return null;
            var dependency = Path.Combine(publishedDirectory, name.Name + ".dll");
            return File.Exists(dependency) ? context.LoadFromAssemblyPath(dependency) : null;
        }
        AssemblyLoadContext.Default.Resolving += Resolve;
        try
        {
            var appPath = Path.Combine(publishedDirectory, "Lyravoxen.dll");
            var app = Assembly.LoadFrom(appPath);
            Require(string.Equals(Path.GetFullPath(app.Location), appPath, StringComparison.OrdinalIgnoreCase),
                "loaded assembly must be the exact published app");
            var extractor = app.GetType("Lyravoxen.Services.LocalAudioFingerprintService", true)!
                .GetMethod("ExtractTemporalChromaFrames", BindingFlags.Public | BindingFlags.Static)!;
            var producer = app.GetType("Lyravoxen.Services.AcousticAnchorCandidateProducer", true)!
                .GetMethod("ProduceFromAudioFilesWithCancellation", BindingFlags.Public | BindingFlags.Static)!;
            var segmentType = app.GetType("Lyravoxen.Services.VocalReferenceSegment", true)!;
            var file = Expression.Parameter(typeof(string), "file");
            var token = Expression.Parameter(typeof(CancellationToken), "token");
            var extract = Expression.Lambda(producer.GetParameters()[4].ParameterType,
                Expression.Call(extractor, file, Expression.Constant(0.25), Expression.Constant(24000), token),
                file, token).Compile();
            var segments = Array.CreateInstance(segmentType, 2);
            var segmentConstructor = segmentType.GetConstructors().Single(c => c.GetParameters().Length == 6);
            segments.SetValue(segmentConstructor.Invoke(new object?[] { "verse", "verse-1", 0d, 2d, 0.99d, 1.01d }), 0);
            segments.SetValue(segmentConstructor.Invoke(new object?[] { "chorus", "chorus-1", 2d, 4d, 2.99d, 3.01d }), 1);

            var source = Path.Combine(folder, "reference.wav");
            var target = Path.Combine(folder, "playback.wav");
            var silence = Path.Combine(folder, "silent.wav");
            WriteWave(source, 0, 0, false, false);
            WriteWave(target, 3, Rate, true, false);
            WriteWave(silence, 0, 0, false, true);

            // Regression: a 2 s boundary must not leak into the preceding section.
            var sourceFrames = ((IEnumerable)extract.DynamicInvoke(source, CancellationToken.None)!).Cast<object>().ToArray();
            var targetFrames = ((IEnumerable)extract.DynamicInvoke(target, CancellationToken.None)!).Cast<object>().ToArray();
            Require(sourceFrames.Length == 16 && targetFrames.Length == 20, "unexpected fixture frame counts");
            for (var i = 0; i < sourceFrames.Length; i++)
                Require(Get<double>(sourceFrames[i], "StartSeconds") == i * 0.25d, "source sample boundary drift at frame " + i);
            for (var i = 0; i < targetFrames.Length; i++)
                Require(Get<double>(targetFrames[i], "StartSeconds") == i * 0.25d, "target sample boundary drift at frame " + i);

            object Run(string from, string to) => producer.Invoke(null, new object?[]
            {
                "published-pcm-diagnostic", from, to, segments, extract,
                0.90d, 0.06d, 6, CancellationToken.None
            })!;
            var result = Run(source, target);
            var reason = Get<string>(result, "ReasonCode");
            Require(Get<bool>(result, "IsComparable") && Get<bool>(result, "NeedsReview"),
                "actual PCM path must emit review-only candidates; reason=" + reason +
                "; segments=" + System.Text.Json.JsonSerializer.Serialize(Get<object>(result, "Segments")));
            var items = ((IEnumerable)Get<object>(result, "Candidates")).Cast<object>().ToArray();
            Require(items.Length == 4, "two distinct occurrences must produce four anchors");
            var errors = items.Select(item => Math.Abs(Get<double>(item, "TargetTimeSeconds") -
                Get<double>(item, "SourceTimeSeconds") - 1.0)).ToArray();
            Require(errors.All(error => error <= 0.25), "anchor offset exceeds one 250ms fixture hop");
            var json = Get<string>(result, "EvidenceArtifactJson");
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
            Require(hash == Get<string>(result, "EvidenceArtifactSha256"), "candidate artifact hash mismatch");
            Require(!Get<bool>(Run(source, source), "IsComparable"), "same source bytes cannot become independent evidence");
            Require(!Get<bool>(Run(source, silence), "IsComparable"), "silent target cannot become acoustic evidence");
            Console.WriteLine($"PASS: PUBLISHED_PCM synthetic WAV -> real Windows extractor -> native DTW -> {items.Length} unsigned anchors; max_error_ms={errors.Max()*1000:F1}; no timeline promotion.");
        }
        finally
        {
            AssemblyLoadContext.Default.Resolving -= Resolve;
            Directory.Delete(folder, recursive: true);
        }
    }

    private static T Get<T>(object value, string property) =>
        (T)(value.GetType().GetProperty(property)?.GetValue(value) ??
            throw new InvalidOperationException("Missing published contract property: " + property));

    private static void Require(bool value, string detail)
    {
        if (!value) throw new InvalidOperationException("Published acoustic smoke: " + detail);
    }

    private static void WriteWave(string path, int shift, int prefixSamples, bool cover, bool silent)
    {
        var count = prefixSamples + Notes.Length * NoteSamples;
        var bytes = checked(count * 2);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream, Encoding.ASCII);
        writer.Write("RIFF"u8.ToArray()); writer.Write(36 + bytes);
        writer.Write("WAVE"u8.ToArray()); writer.Write("fmt "u8.ToArray()); writer.Write(16);
        writer.Write((ushort)1); writer.Write((ushort)1); writer.Write(Rate); writer.Write(Rate * 2);
        writer.Write((ushort)2); writer.Write((ushort)16);
        writer.Write("data"u8.ToArray()); writer.Write(bytes);
        for (var i = 0; i < prefixSamples; i++) writer.Write((short)0);
        foreach (var note in Notes)
        {
            var frequency = 440d * Math.Pow(2, (note + shift - 69) / 12d);
            for (var i = 0; i < NoteSamples; i++)
            {
                var t = i / (double)Rate;
                var phase = 2d * Math.PI * frequency * t;
                var envelope = Math.Min(1d, t / 0.015) * Math.Min(1d, (0.25 - t) / 0.015);
                var sample = silent ? 0 : envelope * (0.4 * Math.Sin(phase) +
                    (cover ? 0.09 : 0.06) * Math.Sin(2*phase) + 0.025 * Math.Sin(3*phase));
                writer.Write((short)(sample * 32767d));
            }
        }
    }
}
