using System.Reflection;
using System.Security.Cryptography;

// Integration diagnostic: call the actual published projection assembly, not a
// second copy of the implementation. Synthetic text, no audio or acoustic claims.
internal static class PublishedProjectionContract
{
    internal static void Verify(string directory)
    {
        var path = Path.GetFullPath(Path.Combine(directory, "Lyravoxen.dll"));
        var assembly = Assembly.LoadFrom(path);
        Require(string.Equals(Path.GetFullPath(assembly.Location), path, StringComparison.OrdinalIgnoreCase),
            "must load the shipped DLL");
        var cueType = assembly.GetType("Lyravoxen.Models.LyricCue", true)!;
        var timeline = assembly.GetType("Lyravoxen.Models.CueTimeline", true)!;
        var find = timeline.GetMethod("FindActiveIndex", BindingFlags.Public | BindingFlags.Static)!;
        var block = timeline.GetMethod("BuildAutomaticProjectionBlock", BindingFlags.Public | BindingFlags.Static)!;
        var cues = Array.CreateInstance(cueType, 6);
        var times = new[] { 2d, 4d, 8d, 10d, 12d, 14d };
        var text = new[] { "Primeira linha", "Segunda linha", "Primeira linha", "Segunda linha", "Rascunho bloqueado", "Final seguro" };
        for (var i = 0; i < times.Length; i++)
        {
            var cue = Activator.CreateInstance(cueType)!;
            cueType.GetProperty("Seconds")!.SetValue(cue, times[i]);
            cueType.GetProperty("Text")!.SetValue(cue, text[i]);
            cueType.GetProperty("SectionId")!.SetValue(cue, i < 4 ? "refrao" : "final");
            cueType.GetProperty("OccurrenceIndex")!.SetValue(cue, i < 2 ? 1 : i < 4 ? 2 : 1);
            cueType.GetProperty("SourceLineIndex")!.SetValue(cue, i < 4 ? i % 2 : i - 4);
            cueType.GetProperty("NeedsReview")!.SetValue(cue, i == 4);
            cues.SetValue(cue, i);
        }
        int Active(double clock) => (int)find.Invoke(null, new object[] { cues, clock, 1d })!;
        string Block(int index, int lines) => (string)block.Invoke(null, new object[] { cues, index, lines })!;
        Require(Active(.999) == -1 && Active(1) == 0 && Active(2.999) == 0 && Active(3) == 1,
            "exact one-second boundary before first and second phrases");
        Require(Active(7) == 2 && Active(9) == 3 && Active(1) == 0,
            "second occurrence and backward seek");
        var chorus = "Primeira linha" + Environment.NewLine + "Segunda linha";
        Require(Block(0, 10) == chorus && Block(2, 10) == chorus &&
            Block(0, 1) == "Primeira linha" && Block(3, 1) == "Segunda linha",
            "same text in separate occurrences, variable line count");
        Require(Active(11) == 4 && Block(4, 3) == "" && Block(5, 10) == "Final seguro",
            "provisional phrase never appears or leaks into a verified block");
        for (var i = 0; i < times.Length; i++)
            Require((double)cueType.GetProperty("Seconds")!.GetValue(cues.GetValue(i))! == times[i],
                "projection must not rewrite canonical times");
        using var stream = File.OpenRead(path);
        Console.WriteLine("PASS: PUBLISHED_PROJECTION_CONTRACT sha256=" + Convert.ToHexString(SHA256.HashData(stream)) +
            "; exact 1s clock boundary; repeated occurrence; backward seek; variable lines; provisional isolation; immutable times. No acoustic acceptance.");
    }

    private static void Require(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Published projection contract: " + detail);
    }
}
