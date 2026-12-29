using System.IO;
using System.Text;
using Lyravoxen.Models;
using NAudio.Wave;
using Whisper.net;

namespace Lyravoxen.Services;

/// <summary>
/// Captures the Windows playback mix and transcribes it locally with Whisper.net.
/// No audio is uploaded and no API key or paid service is used.
/// </summary>
public sealed class LiveAudioTranscriptionService : IAsyncDisposable
{
    private const int CaptureRate = 24000;
    private const int ModelRate = 16000;
    private const int SegmentSeconds = 5;
    private const int SegmentSamples = CaptureRate * SegmentSeconds;
    private static readonly string ModelFolder = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "Models");
    internal static readonly string ModelPath = Path.Combine(ModelFolder, "ggml-base.bin");
    public static bool IsModelInstalled => WhisperModelManager.IsInstalled(ModelPath);

    private readonly Func<double> _playbackSeconds;
    private readonly string _lyricPrompt;
    private readonly LiveAudioSegmentQueue _segments = new();
    private TaskCompletionSource? _recordingStopped;
    private bool _captureStarted;
    private int _stopRequested;
    private readonly CancellationTokenSource _stop = new();
    private readonly List<short> _pendingSamples = new();
    private readonly object _captureSync = new();
    private WasapiLoopbackCapture? _capture;
    private WhisperFactory? _factory;
    private WhisperProcessor? _processor;
    private Task? _worker;
    private double _segmentStart;
    private int _disposed;

    public event EventHandler<LiveTranscriptEventArgs>? TranscriptReceived;
    public event EventHandler<string>? StatusChanged;

    public LiveAudioTranscriptionService(Func<double> playbackSeconds, string? lyricPrompt = null)
    {
        _playbackSeconds = playbackSeconds;
        _lyricPrompt = string.Join(' ', (lyricPrompt ?? "").Split(
            (char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (_lyricPrompt.Length > 1000) _lyricPrompt = _lyricPrompt[..1000];
    }

    public async Task StartAsync(
        CancellationToken cancellationToken = default,
        IProgress<WhisperModelDownloadProgress>? modelProgress = null)
    {
        if (_capture is not null) throw new InvalidOperationException("O reconhecimento já está ativo.");
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _stop.Token);

        StatusChanged?.Invoke(this, "Verificando o modelo gratuito de reconhecimento local...");
        await WhisperModelManager.EnsureInstalledAsync(ModelPath, modelProgress, linked.Token);

        _factory = WhisperDiagnostics.CreateFactory(ModelPath);
        AppLog.Info("Whisper local inicializado." + Environment.NewLine + WhisperDiagnostics.DescribeRuntime());
        var processorBuilder = _factory.CreateBuilder()
            .WithLanguage("pt")
            .WithTokenTimestamps();
        if (!string.IsNullOrWhiteSpace(_lyricPrompt))
            processorBuilder.WithPrompt(_lyricPrompt);
        _processor = processorBuilder.Build();

        _capture = new WasapiLoopbackCapture();
        _capture.DataAvailable += Capture_DataAvailable;
        _capture.RecordingStopped += Capture_RecordingStopped;
        _recordingStopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _segmentStart = _playbackSeconds();
        _worker = ProcessSegmentsAsync();
        _capture.StartRecording();
        _captureStarted = true;
        StatusChanged?.Invoke(this, "Reconhecimento local ativo. O áudio permanece neste computador; não há API paga.");
    }

    private void Capture_DataAvailable(object? sender, WaveInEventArgs e)
    {
        try
        {
            if (_capture is null || e.BytesRecorded <= 0) return;
            var format = _capture.WaveFormat;
            var pcm = ConvertToPcm16Mono24k(e.Buffer, e.BytesRecorded, format);
            if (pcm.Length == 0) return;

            lock (_captureSync)
            {
                _pendingSamples.AddRange(pcm);
                while (_pendingSamples.Count >= SegmentSamples)
                {
                    var segment = _pendingSamples.Take(SegmentSamples).ToArray();
                    _pendingSamples.RemoveRange(0, SegmentSamples);
                    _segments.Enqueue(segment, _segmentStart);
                    _segmentStart += SegmentSeconds;
                }
            }
        }
        catch (Exception ex) { StatusChanged?.Invoke(this, "Falha na captura de áudio: " + ex.Message); }
    }

    private void Capture_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        _recordingStopped?.TrySetResult();
        if (e.Exception is not null)
            StatusChanged?.Invoke(this, "A captura de áudio foi interrompida: " + e.Exception.Message);
    }

    private async Task ProcessSegmentsAsync()
    {
        await foreach (var segment in _segments.ReadAllAsync())
        {
            try
            {
                var wav = CreateWav16Khz(segment.Samples);
                await using var stream = new MemoryStream(wav, writable: false);
                var processor = _processor ?? throw new InvalidOperationException("Modelo local não inicializado.");
                await foreach (var result in processor.ProcessAsync(stream))
                {
                    var transcript = result.Text?.Trim();
                    if (string.IsNullOrWhiteSpace(transcript)) continue;
                    var start = segment.StartSeconds;
                    var wordCues = BuildWordCues(result.Tokens, start);
                    TranscriptReceived?.Invoke(this, new LiveTranscriptEventArgs(
                        Guid.NewGuid().ToString("N"), transcript, start + result.Start.TotalSeconds, true, wordCues));
                }
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke(this, "Falha na transcrição local: " + ex.Message);
            }
        }
    }


    internal static IReadOnlyList<WordCue> BuildWordCues(WhisperToken[]? tokens, double segmentStartSeconds)
    {
        var result = new List<WordCue>();
        var current = new StringBuilder();
        var wordStart = 0d;
        var wordEnd = 0d;

        void Flush()
        {
            var text = current.ToString().Trim();
            if (text.Length > 0 && wordEnd > wordStart)
                result.Add(new WordCue { StartSeconds = wordStart, EndSeconds = wordEnd, Text = text });
            current.Clear();
        }

        foreach (var token in tokens ?? Array.Empty<WhisperToken>())
        {
            var tokenText = token.Text ?? "";
            if (tokenText.Length == 0 || tokenText.StartsWith("<|", StringComparison.Ordinal))
                continue;

            if (char.IsWhiteSpace(tokenText[0]) && current.Length > 0)
                Flush();
            if (string.IsNullOrWhiteSpace(tokenText)) continue;

            var start = segmentStartSeconds + token.Start / 100d;
            var end = segmentStartSeconds + token.End / 100d;
            if (!double.IsFinite(start) || !double.IsFinite(end) || start < 0 || end <= start)
                continue;

            if (current.Length == 0) wordStart = start;
            current.Append(tokenText.Trim());
            wordEnd = end;
        }

        Flush();
        return result;
    }

    private static byte[] CreateWav16Khz(short[] source)
    {
        var outputSamples = new short[(int)Math.Round(source.Length * (double)ModelRate / CaptureRate)];
        for (var i = 0; i < outputSamples.Length; i++)
        {
            var position = i * (double)CaptureRate / ModelRate;
            var left = Math.Min((int)position, source.Length - 1);
            var right = Math.Min(left + 1, source.Length - 1);
            var fraction = position - left;
            outputSamples[i] = (short)Math.Clamp(
                (int)Math.Round(source[left] + (source[right] - source[left]) * fraction),
                short.MinValue, short.MaxValue);
        }

        using var stream = new MemoryStream(44 + outputSamples.Length * 2);
        using var writer = new BinaryWriter(stream);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + outputSamples.Length * 2);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(ModelRate);
        writer.Write(ModelRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(outputSamples.Length * 2);
        foreach (var sample in outputSamples) writer.Write(sample);
        return stream.ToArray();
    }

    private static short[] ConvertToPcm16Mono24k(byte[] input, int length, WaveFormat format)
    {
        var bytesPerSample = format.BitsPerSample / 8;
        if (bytesPerSample is not (2 or 4) || format.Channels < 1) return Array.Empty<short>();
        var isFloat = format.Encoding == WaveFormatEncoding.IeeeFloat ||
            (format is WaveFormatExtensible ext && ext.SubFormat == new Guid("00000003-0000-0010-8000-00AA00389B71"));
        var frames = length / (bytesPerSample * format.Channels);
        if (frames == 0) return Array.Empty<short>();
        var mono = new float[frames];
        for (var frame = 0; frame < frames; frame++)
        {
            var sum = 0f;
            for (var channel = 0; channel < format.Channels; channel++)
            {
                var offset = (frame * format.Channels + channel) * bytesPerSample;
                var sample = isFloat && bytesPerSample == 4
                    ? BitConverter.ToSingle(input, offset)
                    : bytesPerSample == 4
                        ? BitConverter.ToInt32(input, offset) / 2147483648f
                        : BitConverter.ToInt16(input, offset) / 32768f;
                sum += sample;
            }
            mono[frame] = Math.Clamp(sum / format.Channels, -1f, 1f);
        }

        var count = Math.Max(1, (int)Math.Round(frames * (double)CaptureRate / format.SampleRate));
        var result = new short[count];
        for (var i = 0; i < count; i++)
        {
            var position = i * (double)format.SampleRate / CaptureRate;
            var left = Math.Min((int)position, frames - 1);
            var right = Math.Min(left + 1, frames - 1);
            var fraction = position - left;
            result[i] = (short)Math.Clamp((int)Math.Round(
                (mono[left] + (mono[right] - mono[left]) * fraction) * short.MaxValue),
                short.MinValue, short.MaxValue);
        }
        return result;
    }

    public async Task StopAsync()
    {
        if (Interlocked.Exchange(ref _stopRequested, 1) != 0) return;

        var capture = _capture;
        if (capture is not null)
        {
            if (_captureStarted)
            {
                try
                {
                    capture.StopRecording();
                    if (_recordingStopped is not null)
                        await _recordingStopped.Task.WaitAsync(TimeSpan.FromSeconds(10));
                }
                catch (TimeoutException ex)
                {
                    StatusChanged?.Invoke(this, "A captura demorou a encerrar; processando os segmentos já recebidos. " + ex.Message);
                }
                catch (Exception ex)
                {
                    StatusChanged?.Invoke(this, "Aviso ao encerrar a captura: " + ex.Message);
                }
            }

            capture.DataAvailable -= Capture_DataAvailable;
            capture.RecordingStopped -= Capture_RecordingStopped;
            capture.Dispose();
            _capture = null;
            _captureStarted = false;
        }

        // Flush the final partial segment only after WASAPI has stopped delivering data.
        lock (_captureSync)
        {
            if (_pendingSamples.Count > 0)
            {
                _segments.Enqueue(_pendingSamples.ToArray(), _segmentStart);
                _pendingSamples.Clear();
            }
        }

        // Complete wakes the worker; it drains every queued segment before returning.
        _segments.Complete();
        if (_worker is not null)
            await _worker.ConfigureAwait(false);

        _stop.Cancel();
        _processor?.Dispose();
        _processor = null;
        _factory?.Dispose();
        _factory = null;
        _segments.Dispose();
        StatusChanged?.Invoke(this, "Reconhecimento local interrompido. Todos os segmentos capturados foram processados.");
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        await StopAsync();
        _stop.Dispose();
    }
}

public sealed class LiveTranscriptEventArgs(
    string itemId, string transcript, double audioStartSeconds, bool isFinal,
    IReadOnlyList<WordCue>? wordCues = null) : EventArgs
{
    public string ItemId { get; } = itemId;
    public string Transcript { get; } = transcript;
    public double AudioStartSeconds { get; } = audioStartSeconds;
    public bool IsFinal { get; } = isFinal;
    public IReadOnlyList<WordCue> WordCues { get; } = wordCues ?? Array.Empty<WordCue>();
}
