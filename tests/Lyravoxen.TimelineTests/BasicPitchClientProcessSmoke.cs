using System.IO;
using System.Security.Cryptography;
using Lyravoxen.Services;

internal static class BasicPitchClientProcessSmoke
{
    public static async Task RunAsync(string python, string worker, string audio)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(4));
        var settings = new BasicPitchNoteRuntimeSettings
        {
            Enabled = true, PythonExecutable = python, WorkerScriptPath = worker, TimeoutMinutes = 3
        };
        var result = await BasicPitchNoteRuntimeClient.RunNotesAsync(settings, audio, deadline.Token);
        await using var stream = File.OpenRead(audio);
        var expected = Convert.ToHexString(await SHA256.HashDataAsync(stream, deadline.Token)).ToLowerInvariant();
        if (result.AudioSha256 != expected || result.NoteCount <= 0 ||
            result.DurationSeconds < 0.99 || result.DurationSeconds > 1.01)
            throw new Exception("Unexpected diagnostic audio identity, note count or duration.");
        var frames = BasicPitchNoteEvidenceAdapter.Parse(result.Csv, result.DurationSeconds,
            cancellationToken: deadline.Token);
        if (frames.Count == 0 || !frames.Any(f => f.Values.Any(x => x > 0)))
            throw new Exception("Neural evidence did not contain any active chroma frames.");
        Console.WriteLine("PASS: actual C# -> Python -> pinned ONNX CPU -> CSV -> chroma. Synthetic fixture; not gate 6.");
    }
}
