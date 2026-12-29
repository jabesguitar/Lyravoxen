using System.Text.Json;
using Lyravoxen.Services;

internal static class BasicPitchNoteRuntimeClientTests
{
    private const string AudioSha = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private const string Csv = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend\n0,0.5,69,83\n0.5,1,72,81\n";
    private static string Response(string csv = Csv, string audio = AudioSha, long bytes = 44144,
        int count = 2, string model = "saved_models/icassp_2022/nmp.onnx") =>
        JsonSerializer.Serialize(new { protocolVersion = 1, engine = "basic-pitch",
            engineVersion = BasicPitchNoteRuntimeClient.ExpectedEngineVersion,
            modelFile = model, modelSha256 = BasicPitchNoteRuntimeClient.ExpectedModelSha256,
            audioSha256 = audio, audioBytes = bytes, durationSeconds = 1.0, noteCount = count, csv });

    public static void Run()
    {
        using var request = JsonDocument.Parse(BasicPitchNoteRuntimeClient.BuildRequest("áudio.wav"));
        Check(request.RootElement.GetProperty("protocolVersion").GetInt32() == 1 &&
            request.RootElement.GetProperty("audioPath").GetString() == "áudio.wav", "camelCase worker request");
        var valid = BasicPitchNoteRuntimeClient.ParseResponse(Response(), 1, AudioSha, 44144);
        Check(valid.Csv == Csv && valid.NoteCount == 2 && valid.AudioSha256 == AudioSha, "valid note evidence");
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(audio: new string('a',64)), null, AudioSha, 44144));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(bytes: 12), null, AudioSha, 44144));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(count: 3)));
        var silent = Csv.Replace("69,83", "69,0").Replace("72,81", "72,0");
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(csv: silent)));
        var partlyActive = Csv.Replace("69,83", "69,0");
        Check(BasicPitchNoteRuntimeClient.ParseResponse(Response(csv: partlyActive)).Csv == partlyActive,
            "active musical evidence survives zero-velocity rows");
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(model: "other.onnx")));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(csv: Csv.Replace("69,83","200,83"))));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(csv: Csv.Replace("0.5,1,72","0.5,2,72"))));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response(csv: Csv.Replace("0,0.5","NaN,0.5"))));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response().Replace("\"protocolVersion\":1", "\"protocolVersion\":1,\"protocolVersion\":1")));
        Reject(() => BasicPitchNoteRuntimeClient.ParseResponse(Response().Replace("\"protocolVersion\":1", "\"protocolVersion\":true")));
        Reject(() => BasicPitchNoteRuntimeClient.ReadBoundedAsync(new StringReader("12345"),4,CancellationToken.None).GetAwaiter().GetResult());
        Check(BasicPitchNoteRuntimeClient.ReadBoundedAsync(new StringReader("1234"),4,CancellationToken.None).GetAwaiter().GetResult()=="1234","exact output boundary");
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        try { BasicPitchNoteRuntimeClient.ParseResponse(Response(), cancellationToken: cancelled.Token); throw new Exception("Expected cancellation"); }
        catch (OperationCanceledException) { }
        Console.WriteLine("PASS: local Basic Pitch client identity, protocol, CSV and output limits.");
    }
    private static void Reject(Action action)
    {
        try { action(); } catch (FormatException) { return; }
        throw new Exception("Expected Basic Pitch rejection.");
    }
    private static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
    }
}
