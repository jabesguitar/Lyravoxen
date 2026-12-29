using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using NAudio.Wave;
using Vosk;
using Whisper.net;
using Whisper.net.LibraryLoader;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Continuous, sub-second local Voice Bible detector for microphone or soundboard input.
/// Primary engine: offline streaming Vosk (vosk-model-small-pt-0.3, <1s latency, no AVX2 needed).
/// Automatic fallback: Whisper.net CpuNoAvx (with safe async disposal) if Vosk model is not yet downloaded.
/// </summary>
public sealed class BibleVoiceDetectorService : IDisposable
{
    private const int SampleRate = 16000;
    private const int FrameMs = 80;
    private const int EndpointSilenceFrames = 7;
    private const int MinSpeechSamples = (int)(SampleRate * 0.30);
    private const int MaxChunkSamples = (int)(SampleRate * 2.5);

    public const string VoskModelFolderName = "vosk-model-small-pt-0.3";
    public const string VoskModelDownloadUrl = "https://alphacephei.com/vosk/models/vosk-model-small-pt-0.3.zip";

    private const string BibleWhisperPrompt =
        "Gênesis, Êxodo, Levítico, Números, Deuteronômio, Josué, Juízes, Rute, Samuel, Reis, Crônicas, " +
        "Esdras, Neemias, Ester, Jó, Salmos, Provérbios, Eclesiastes, Isaías, Jeremias, Lamentações, " +
        "Ezequiel, Daniel, Oseias, Joel, Amós, Obadias, Jonas, Miqueias, Naum, Habacuque, Sofonias, " +
        "Ageu, Zacarias, Malaquias, Mateus, Marcos, Lucas, João, Atos, Romanos, Coríntios, Gálatas, " +
        "Efésios, Filipenses, Colossenses, Tessalonicenses, Timóteo, Tito, Filemom, Hebreus, Tiago, " +
        "Pedro, Judas, Apocalipse, capítulo, versículo, próximo versículo.";

    private static readonly HttpClient ModelHttp = new() { Timeout = TimeSpan.FromMinutes(4) };
    private static int _voskDownloadInFlight;
    private static int _voskLogSilenced;

    private readonly BibleVoiceMatcher _matcher;
    private readonly Func<bool> _shouldPauseForSyncEngine;
    private readonly object _audioGate = new();
    private readonly List<float> _speechBuffer = new(MaxChunkSamples);

    private WaveInEvent? _capture;
    private Channel<float[]>? _whisperChannel;
    private Channel<byte[]>? _voskChannel;
    private CancellationTokenSource? _cts;
    private Task? _workerTask;
    private bool _usingVosk;

    private float _hpPrevIn;
    private float _hpPrevOut;
    private float _noiseFloor = 0.003f;
    private float _agcGain = 8.0f;
    private bool _inSpeech;
    private int _activeRunFrames;
    private int _silenceFrames;
    private bool _wasPausedForSync;
    private bool _disposed;
    private int _lastDetectedBookNumber;
    private int _lastDetectedChapter;
    private bool _lastDetectedHadVerse;
    private DateTimeOffset _lastDetectedAtUtc = DateTimeOffset.MinValue;

    public const int AutoDetectDeviceNumber = -2;
    private volatile bool _isMuted;

    public bool IsRunning => _capture is not null;
    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            if (value)
            {
                lock (_audioGate) { _speechBuffer.Clear(); _inSpeech = false; _activeRunFrames = 0; _silenceFrames = 0; }
                LevelChanged?.Invoke(this, 0);
                if (IsRunning) StatusChanged?.Invoke(this, "Mutado");
            }
            else if (IsRunning)
            {
                StatusChanged?.Invoke(this, _shouldPauseForSyncEngine() ? "Pausado (motor)" : "Ouvindo...");
            }
        }
    }
    public string ActiveDeviceLabel { get; private set; } = "Padrão do Windows";
    public BibleVoiceMatcher Matcher => _matcher;

    public static (int DeviceNumber, string Label) ResolveAutoDevice()
    {
        int count = 0;
        try { count = WaveInEvent.DeviceCount; } catch { return (-1, "Padrão do Windows"); }
        if (count <= 0) return (-1, "Padrão do Windows");
        if (count == 1)
        {
            string onlyName = "Dispositivo 1";
            try { onlyName = WaveInEvent.GetCapabilities(0).ProductName; } catch { }
            return (0, onlyName);
        }

        var peaks = new double[count];
        var names = new string[count];
        var probes = new List<WaveInEvent>(count);
        for (int i = 0; i < count; i++)
        {
            int idx = i;
            try { names[idx] = WaveInEvent.GetCapabilities(idx).ProductName; } catch { names[idx] = $"Entrada {idx + 1}"; }
            try
            {
                var w = new WaveInEvent
                {
                    DeviceNumber = idx,
                    WaveFormat = new WaveFormat(SampleRate, 16, 1),
                    BufferMilliseconds = 80
                };
                w.DataAvailable += (_, ev) =>
                {
                    if (ev.BytesRecorded < 2) return;
                    int sc = ev.BytesRecorded / 2;
                    double sum = 0;
                    for (int k = 0; k < sc; k++)
                    {
                        double s = BitConverter.ToInt16(ev.Buffer, k * 2) / 32768.0;
                        sum += s * s;
                    }
                    double rms = Math.Sqrt(sum / sc);
                    if (rms > peaks[idx]) peaks[idx] = rms;
                };
                w.StartRecording();
                probes.Add(w);
            }
            catch { }
        }

        try { Thread.Sleep(420); } catch { }
        foreach (var w in probes)
        {
            try { w.StopRecording(); } catch { }
            try { w.Dispose(); } catch { }
        }

        int bestIdx = -1;
        double bestRms = 0.012;
        for (int i = 0; i < count; i++)
        {
            if (peaks[i] > bestRms)
            {
                bestRms = peaks[i];
                bestIdx = i;
            }
        }
        if (bestIdx >= 0) return (bestIdx, names[bestIdx]);
        return (-1, "Padrão do Windows");
    }

    public event EventHandler<double>? LevelChanged;
    public event EventHandler<string>? StatusChanged;
    public event EventHandler<(string Transcript, long InferenceMs)>? TranscriptHeard;
    public event EventHandler<(BibleVoiceDetection Detection, string Transcript, long InferenceMs)>? VerseDetected;

    public BibleVoiceDetectorService(BibleVoiceMatcher matcher, Func<bool> shouldPauseForSyncEngine)
    {
        _matcher = matcher;
        _shouldPauseForSyncEngine = shouldPauseForSyncEngine;
    }

    public static string GetModelsDirectory()
        => Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "Models");

    public static string? ResolveVoskModelDirectory()
    {
        var dir = Path.Combine(GetModelsDirectory(), VoskModelFolderName);
        if (Directory.Exists(dir) &&
            (File.Exists(Path.Combine(dir, "final.mdl")) || File.Exists(Path.Combine(dir, "am", "final.mdl"))))
            return dir;
        return null;
    }

    public static string? ResolveFastModelPath()
    {
        var vosk = ResolveVoskModelDirectory();
        if (!string.IsNullOrWhiteSpace(vosk)) return vosk;
        var dir = GetModelsDirectory();
        var tiny = Path.Combine(dir, "ggml-tiny.bin");
        if (File.Exists(tiny) && new FileInfo(tiny).Length > 20_000_000) return tiny;
        var baseModel = Path.Combine(dir, "ggml-base.bin");
        if (File.Exists(baseModel) && new FileInfo(baseModel).Length > 20_000_000) return baseModel;
        return null;
    }

    public static void TriggerVoskModelDownloadInBackground()
    {
        if (ResolveVoskModelDirectory() is not null) return;
        if (Interlocked.CompareExchange(ref _voskDownloadInFlight, 1, 0) != 0) return;
        _ = Task.Run(async () =>
        {
            try
            {
                var modelsDir = GetModelsDirectory();
                Directory.CreateDirectory(modelsDir);
                var zipPath = Path.Combine(modelsDir, VoskModelFolderName + ".zip.tmp");
                AppLog.Info("[Bíblia Voz] Baixando modelo Vosk PT-BR em segundo plano...");
                using var resp = await ModelHttp.GetAsync(VoskModelDownloadUrl, HttpCompletionOption.ResponseHeadersRead);
                resp.EnsureSuccessStatusCode();
                await using (var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    await resp.Content.CopyToAsync(fs);
                ZipFile.ExtractToDirectory(zipPath, modelsDir, overwriteFiles: true);
                try { File.Delete(zipPath); } catch { }
                AppLog.Info("[Bíblia Voz] Modelo Vosk PT-BR pronto para escuta instantânea.");
            }
            catch (Exception ex)
            {
                AppLog.Info($"[Bíblia Voz] Download automático do Vosk falhou: {ex.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref _voskDownloadInFlight, 0);
            }
        });
    }

    public void Start(int deviceNumber = -1)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(BibleVoiceDetectorService));
        Stop();

        var voskDir = ResolveVoskModelDirectory();
        string? whisperModelPath = null;
        if (!string.IsNullOrWhiteSpace(voskDir))
        {
            _usingVosk = true;
        }
        else
        {
            _usingVosk = false;
            TriggerVoskModelDownloadInBackground();
            whisperModelPath = ResolveFastModelPath();
            if (string.IsNullOrWhiteSpace(whisperModelPath))
                throw new InvalidOperationException("Modelo de voz (Vosk PT-BR ou Whisper) não encontrado.");
        }

        _cts = new CancellationTokenSource();

        lock (_audioGate)
        {
            _speechBuffer.Clear();
            _hpPrevIn = 0;
            _hpPrevOut = 0;
            _noiseFloor = 0.003f;
            _agcGain = 8.0f;
            _inSpeech = false;
            _activeRunFrames = 0;
            _silenceFrames = 0;
            _wasPausedForSync = false;
        }

        if (_usingVosk && voskDir is not null)
        {
            _voskChannel = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(24)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            });
            _workerTask = Task.Run(() => VoskWorkerLoopAsync(voskDir, _voskChannel.Reader, _cts.Token));
        }
        else
        {
            _whisperChannel = Channel.CreateBounded<float[]>(new BoundedChannelOptions(2)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            });
            _workerTask = Task.Run(() => WhisperWorkerLoopAsync(whisperModelPath!, _whisperChannel.Reader, _cts.Token));
        }

        int resolvedDevice = deviceNumber;
        if (deviceNumber == AutoDetectDeviceNumber)
        {
            var (autoNum, autoLabel) = ResolveAutoDevice();
            resolvedDevice = autoNum;
            ActiveDeviceLabel = autoLabel;
            AppLog.Info($"[Bíblia Voz] Modo automático escolheu: {autoLabel} (idx={autoNum}).");
        }
        else if (deviceNumber >= 0 && deviceNumber < WaveInEvent.DeviceCount)
        {
            try { ActiveDeviceLabel = WaveInEvent.GetCapabilities(deviceNumber).ProductName; }
            catch { ActiveDeviceLabel = $"Entrada {deviceNumber + 1}"; }
        }
        else
        {
            ActiveDeviceLabel = "Padrão do Windows";
        }

        _isMuted = false;
        var capture = new WaveInEvent
        {
            WaveFormat = new WaveFormat(SampleRate, 16, 1),
            BufferMilliseconds = FrameMs
        };
        if (resolvedDevice >= 0 && resolvedDevice < WaveInEvent.DeviceCount)
            capture.DeviceNumber = resolvedDevice;
        capture.DataAvailable += OnAudioDataAvailable;
        capture.StartRecording();
        _capture = capture;

        StatusChanged?.Invoke(this, "Ouvindo...");
        var modelTag = _usingVosk ? VoskModelFolderName : Path.GetFileName(whisperModelPath!);
        AppLog.Info($"[Bíblia Voz] Escuta contínua iniciada (dispositivo={resolvedDevice} '{ActiveDeviceLabel}', motor={(_usingVosk ? "Vosk" : "Whisper")}, modelo={modelTag}).");
    }

    public void Stop()
    {
        try
        {
            if (_capture is not null)
            {
                _capture.DataAvailable -= OnAudioDataAvailable;
                try { _capture.StopRecording(); } catch { }
                try { _capture.Dispose(); } catch { }
                _capture = null;
            }
        }
        catch { }

        try { _voskChannel?.Writer.TryComplete(); } catch { }
        try { _whisperChannel?.Writer.TryComplete(); } catch { }
        try { _cts?.Cancel(); } catch { }
        _cts = null;
        _voskChannel = null;
        _whisperChannel = null;

        LevelChanged?.Invoke(this, 0);
        StatusChanged?.Invoke(this, "Desligado");
    }

    private void OnAudioDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (e.BytesRecorded < 2) return;
        if (_isMuted)
        {
            LevelChanged?.Invoke(this, 0);
            return;
        }
        int sampleCount = e.BytesRecorded / 2;
        var frame = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
            frame[i] = BitConverter.ToInt16(e.Buffer, i * 2) / 32768f;

        bool paused = false;
        try { paused = _shouldPauseForSyncEngine(); } catch { }
        if (paused)
        {
            if (!_wasPausedForSync)
            {
                _wasPausedForSync = true;
                lock (_audioGate) { _speechBuffer.Clear(); _inSpeech = false; _silenceFrames = 0; _activeRunFrames = 0; }
                StatusChanged?.Invoke(this, "Pausado (motor)");
            }
            LevelChanged?.Invoke(this, 0);
            return;
        }
        if (_wasPausedForSync)
        {
            _wasPausedForSync = false;
            StatusChanged?.Invoke(this, "Ouvindo...");
        }

        if (_usingVosk)
        {
            byte[] pcmOut = new byte[sampleCount * 2];
            double displayLevel;
            lock (_audioGate)
            {
                BibleVoiceAudioDsp.ApplyHighPass90Hz(frame, ref _hpPrevIn, ref _hpPrevOut);
                float rms = BibleVoiceAudioDsp.ComputeRms(frame);
                displayLevel = rms < 0.0015f ? 0.0 : Math.Clamp(Math.Sqrt(rms * 18.0), 0.0, 1.0);

                if (rms > 0.0030f)
                {
                    float desiredGain = Math.Clamp(0.14f / rms, 1.0f, 16.0f);
                    float alpha = desiredGain > _agcGain ? 0.65f : 0.15f;
                    _agcGain = _agcGain * (1.0f - alpha) + desiredGain * alpha;
                }
                else
                {
                    _agcGain = _agcGain * 0.95f + 6.0f * 0.05f;
                }

                float gain = _agcGain;
                for (int i = 0; i < sampleCount; i++)
                {
                    float v = frame[i] * gain;
                    if (Math.Abs(v) > 0.85f) v = (float)Math.Tanh(v);
                    short s = (short)Math.Clamp((int)(v * 32767f), short.MinValue, short.MaxValue);
                    pcmOut[i * 2] = (byte)(s & 0xFF);
                    pcmOut[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
                }
            }
            LevelChanged?.Invoke(this, displayLevel);
            _voskChannel?.Writer.TryWrite(pcmOut);
            return;
        }

        float[]? readyChunk = null;
        double whisperLevel;
        lock (_audioGate)
        {
            BibleVoiceAudioDsp.ApplyHighPass90Hz(frame, ref _hpPrevIn, ref _hpPrevOut);
            float rms = BibleVoiceAudioDsp.ComputeRms(frame);
            whisperLevel = rms < 0.0015f ? 0.0 : Math.Clamp(Math.Sqrt(rms * 18.0), 0.0, 1.0);

            float speechThresh = Math.Max(0.007f, _noiseFloor * 2.2f);
            bool active = rms >= speechThresh;

            if (!active && !_inSpeech)
            {
                _noiseFloor = Math.Clamp(_noiseFloor * 0.94f + rms * 0.06f, 0.0015f, 0.035f);
                _activeRunFrames = 0;
            }
            else if (active)
            {
                _activeRunFrames++;
                _silenceFrames = 0;
                if (!_inSpeech && _activeRunFrames >= 2)
                    _inSpeech = true;
                _speechBuffer.AddRange(frame);
            }
            else if (_inSpeech)
            {
                _silenceFrames++;
                _speechBuffer.AddRange(frame);
                if (_silenceFrames >= EndpointSilenceFrames)
                {
                    if (_speechBuffer.Count >= MinSpeechSamples)
                        readyChunk = _speechBuffer.ToArray();
                    _speechBuffer.Clear();
                    _inSpeech = false;
                    _activeRunFrames = 0;
                    _silenceFrames = 0;
                }
            }

            if (_inSpeech && _speechBuffer.Count >= MaxChunkSamples)
            {
                readyChunk = _speechBuffer.ToArray();
                _speechBuffer.Clear();
                _inSpeech = false;
                _activeRunFrames = 0;
                _silenceFrames = 0;
            }
        }

        LevelChanged?.Invoke(this, whisperLevel);
        if (readyChunk is not null)
            _whisperChannel?.Writer.TryWrite(readyChunk);
    }

    private async Task VoskWorkerLoopAsync(string modelDir, ChannelReader<byte[]> reader, CancellationToken ct)
    {
        Model? model = null;
        VoskRecognizer? recognizer = null;
        VoskRecognizer? openRecognizer = null;
        try
        {
            if (Interlocked.CompareExchange(ref _voskLogSilenced, 1, 0) == 0)
            {
                try { Vosk.Vosk.SetLogLevel(-1); } catch { }
            }

            model = new Model(modelDir);
            try
            {
                recognizer = CreateBibleVoskRecognizer(model, SampleRate, BuildBibleVoskGrammarJson());
                openRecognizer = new VoskRecognizer(model, SampleRate);
                openRecognizer.SetMaxAlternatives(0);
                openRecognizer.SetWords(false);
            }
            catch (Exception gex)
            {
                AppLog.Info($"[Bíblia Voz] fallback Vosk sem gramática restrita: {gex.Message}");
                recognizer = new VoskRecognizer(model, SampleRate);
            }
            recognizer.SetMaxAlternatives(3);
            recognizer.SetWords(true);
            _matcher.CooldownWindow = TimeSpan.FromSeconds(4);

            AppLog.Info($"[Bíblia Voz] Vosk pronto (modelo={VoskModelFolderName}, gramática bíblica restrita + fallback aberto assíncrono 16kHz).");
            StatusChanged?.Invoke(this, "Ouvindo...");

            string lastPartial = "";
            int partialStableFrames = 0;
            bool partialFiredForCurrent = false;
            string pendingFragment = "";
            DateTimeOffset pendingFragmentUtc = DateTimeOffset.MinValue;
            var recentPcm = new Queue<byte[]>(80);
            var frameSw = new System.Diagnostics.Stopwatch();

            // Cross-pass state (protected by crossGate): open-vocab book + constrained numbers within 3.5s.
            var crossGate = new object();
            var assembler = new VoiceBibleReferenceAssembler();
            BibleBookInfo? recentOpenBook = null;
            DateTimeOffset recentOpenBookUtc = DateTimeOffset.MinValue;
            string recentConstrainedNums = "";
            DateTimeOffset recentConstrainedNumsUtc = DateTimeOffset.MinValue;

            void EmitDetectionSafe(BibleVoiceDetection det, string heardText, long elapsedMs, string tag)
            {
                var now = DateTimeOffset.UtcNow;
                lock (crossGate)
                {
                    if (ShouldIgnoreChapterOnlyDowngrade(det.Reference, now))
                    {
                        AppLog.Info($"[Bíblia Voz][{tag}] ignorando downgrade só-capítulo {det.Reference} (versículo exato recente preservado).");
                        return;
                    }
                    RecordAcceptedDetection(det.Reference, now);
                }
                AppLog.Info($"[Bíblia Voz][{tag}] referência detectada: {det.Reference} ({det.SourceKind}, {(int)Math.Round(det.Confidence * 100)}%, {elapsedMs}ms) ouvi='{heardText}'");
                VerseDetected?.Invoke(this, (det, heardText, elapsedMs));
            }

            // Dedicated non-blocking background worker for open-vocab OOV book recovery (never stalls the 10ms audio loop!).
            Channel<(byte[][] Frames, string ConstrainedText, DateTimeOffset AtUtc)>? openChannel = null;
            Task? openWorkerTask = null;
            if (openRecognizer is not null)
            {
                openChannel = Channel.CreateBounded<(byte[][], string, DateTimeOffset)>(new BoundedChannelOptions(2)
                {
                    FullMode = BoundedChannelFullMode.DropOldest,
                    SingleReader = true,
                    SingleWriter = true
                });
                var openRecLocal = openRecognizer;
                var openReader = openChannel.Reader;
                openWorkerTask = Task.Run(async () =>
                {
                    try
                    {
                        await foreach (var job in openReader.ReadAllAsync(ct))
                        {
                            var openSw = System.Diagnostics.Stopwatch.StartNew();
                            var openCands = RunOpenVocabFallbackCandidates(openRecLocal, job.Frames);
                            var openText = openCands.FirstOrDefault()?.Text ?? "";
                            openSw.Stop();
                            if (string.IsNullOrWhiteSpace(openText)) continue;
                            AppLog.Info($"[Bíblia Voz][Vosk-Aberto] ({openSw.ElapsedMilliseconds}ms): '{openText}'");

                            var openNow = DateTimeOffset.UtcNow;
                            AssemblerOutcome? asmOut = null;
                            lock (crossGate)
                            {
                                var allCands = new List<AssemblerCandidate>(openCands);
                                if (!string.IsNullOrWhiteSpace(job.ConstrainedText))
                                    allCands.Add(new AssemblerCandidate(openText + " " + job.ConstrainedText, true, 0.85));
                                asmOut = assembler.ProcessCandidates(allCands, openNow);
                            }
                            BibleVoiceDetection? det = asmOut is not null
                                ? new BibleVoiceDetection(asmOut.Reference, asmOut.Confidence, asmOut.HeardText, asmOut.SourceKind, "")
                                : _matcher.TryDetect(openText, openNow);
                            if (det is null && !string.IsNullOrWhiteSpace(job.ConstrainedText))
                                det = _matcher.TryDetect(openText + " " + job.ConstrainedText, openNow);

                            var extractedBook = BibleReferenceParser.TryExtractBookOnly(openText);
                            if (det is null && extractedBook is not null)
                            {
                                string nums = job.ConstrainedText;
                                lock (crossGate)
                                {
                                    recentOpenBook = extractedBook;
                                    recentOpenBookUtc = openNow;
                                    if (string.IsNullOrWhiteSpace(nums) && !string.IsNullOrWhiteSpace(recentConstrainedNums) && (openNow - recentConstrainedNumsUtc) <= TimeSpan.FromMilliseconds(3500))
                                        nums = recentConstrainedNums;
                                }
                                if (!string.IsNullOrWhiteSpace(nums))
                                    det = _matcher.TryDetect(extractedBook.Name + " " + nums, openNow);
                            }
                            if (det is not null)
                                EmitDetectionSafe(det, openText, openSw.ElapsedMilliseconds, "Vosk-Aberto");
                        }
                    }
                    catch (OperationCanceledException) { }
                    catch (Exception oex) { AppLog.Info($"[Bíblia Voz][Vosk-Aberto] aviso: {oex.Message}"); }
                }, ct);
            }

            // 5-second speech watchdog: if mic sees speech energy for >= 5s with zero Vosk partials/finals, reset recognizer.
            int speechFramesNoVosk = 0;
            static bool HasSpeechEnergy(byte[] pcmBytes)
            {
                double sum = 0;
                int count = pcmBytes.Length / 2;
                for (int i = 0; i < count; i++) { short s = (short)(pcmBytes[i * 2] | (pcmBytes[i * 2 + 1] << 8)); double f = s / 32768.0; sum += f * f; }
                return count > 0 && Math.Sqrt(sum / count) >= 0.020;
            }

            await foreach (var pcm in reader.ReadAllAsync(ct))
            {
                if (_shouldPauseForSyncEngine())
                {
                    StatusChanged?.Invoke(this, "Pausado (motor)");
                    continue;
                }

                recentPcm.Enqueue(pcm);
                while (recentPcm.Count > 75) recentPcm.Dequeue();

                frameSw.Restart();
                bool isFinal = recognizer.AcceptWaveform(pcm, pcm.Length);
                frameSw.Stop();

                if (isFinal)
                {
                    speechFramesNoVosk = 0;
                    var rawJson = recognizer.Result();
                    var grmCands = ExtractVoskAlternatives(rawJson, isOpenVocab: false);
                    var rawText = grmCands.FirstOrDefault()?.Text ?? ExtractVoskJsonField(rawJson, "text");
                    bool hadUnk = rawText.Contains("[unk]", StringComparison.OrdinalIgnoreCase);
                    var text = StripUnknownTokens(rawText);
                    lastPartial = "";
                    partialStableFrames = 0;
                    partialFiredForCurrent = false;

                    var nowUtc = DateTimeOffset.UtcNow;
                    if (string.IsNullOrWhiteSpace(text) && !hadUnk) continue;
                    if (!string.IsNullOrWhiteSpace(text) && IsLikelyHallucination(text) && !hadUnk) continue;

                    string mergedText = text;
                    if (!string.IsNullOrWhiteSpace(pendingFragment) && (nowUtc - pendingFragmentUtc) <= TimeSpan.FromMilliseconds(2200))
                    {
                        mergedText = string.IsNullOrWhiteSpace(text) ? pendingFragment : (pendingFragment + " " + text).Trim();
                    }

                    long ms = Math.Max(1, frameSw.ElapsedMilliseconds);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        AppLog.Info($"[Bíblia Voz][Vosk] final ({ms}ms): '{text}'{(hadUnk ? " [+unk]" : "")}");
                        TranscriptHeard?.Invoke(this, (text, ms));
                    }

                    AssemblerOutcome? grmAsm = null;
                    lock (crossGate)
                    {
                        var feed = new List<AssemblerCandidate>();
                        foreach (var c in grmCands)
                        {
                            var stripped = StripUnknownTokens(c.Text);
                            if (!string.IsNullOrWhiteSpace(stripped))
                                feed.Add(c with { Text = stripped });
                        }
                        if (!string.IsNullOrWhiteSpace(mergedText) && !string.Equals(mergedText, text, StringComparison.Ordinal))
                            feed.Add(new AssemblerCandidate(mergedText, false, 0.86));
                        if (feed.Count > 0)
                            grmAsm = assembler.ProcessCandidates(feed, nowUtc);
                    }
                    var detection = grmAsm is not null
                        ? new BibleVoiceDetection(grmAsm.Reference, grmAsm.Confidence, grmAsm.HeardText, grmAsm.SourceKind, "")
                        : (!string.IsNullOrWhiteSpace(mergedText) ? _matcher.TryDetect(hadUnk ? rawText : mergedText, nowUtc) : null);
                    if (detection is null && !string.Equals(mergedText, text, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(text))
                        detection = _matcher.TryDetect(hadUnk ? rawText : text, nowUtc);

                    // Cross-pass check: if open-vocab recently identified an OOV book (<= 3.5s) and constrained just gave numbers, combine!
                    bool hasDigitsOrNumbers = !string.IsNullOrWhiteSpace(text) && VoiceBibleReferenceParser.ConvertNumberWords(text).Any(char.IsDigit);
                    if (detection is null && hasDigitsOrNumbers)
                    {
                        BibleBookInfo? openBk = null;
                        lock (crossGate)
                        {
                            recentConstrainedNums = text;
                            recentConstrainedNumsUtc = nowUtc;
                            if (recentOpenBook is not null && (nowUtc - recentOpenBookUtc) <= TimeSpan.FromMilliseconds(3500))
                                openBk = recentOpenBook;
                        }
                        if (openBk is not null)
                            detection = _matcher.TryDetect(openBk.Name + " " + text, nowUtc);
                    }

                    if (detection is not null)
                    {
                        pendingFragment = "";
                        EmitDetectionSafe(detection, text, ms, "Vosk");
                    }
                    else
                    {
                        // Non-blocking enqueue to background open-vocab worker whenever OOV book is plausible.
                        bool looksLikeBooklessRef = hasDigitsOrNumbers || text.Contains("capítulo", StringComparison.OrdinalIgnoreCase) || text.Contains("versículo", StringComparison.OrdinalIgnoreCase);
                        if ((hadUnk || looksLikeBooklessRef) && openChannel is not null && recentPcm.Count > 0)
                            openChannel.Writer.TryWrite((recentPcm.ToArray(), text, nowUtc));

                        if (!string.IsNullOrWhiteSpace(text) && text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 5)
                        {
                            pendingFragment = mergedText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 7 ? mergedText : text;
                            pendingFragmentUtc = nowUtc;
                        }
                    }
                }
                else
                {
                    var partial = StripUnknownTokens(ExtractVoskJsonField(recognizer.PartialResult(), "partial"));
                    if (string.IsNullOrWhiteSpace(partial) || IsLikelyHallucination(partial))
                    {
                        if (HasSpeechEnergy(pcm))
                        {
                            speechFramesNoVosk++;
                            if (speechFramesNoVosk >= 62)
                            {
                                speechFramesNoVosk = 0;
                                try { recognizer.Reset(); } catch { }
                                AppLog.Info("[Bíblia Voz][Watchdog] reconhecedor resetado após 5s de áudio sem resposta.");
                            }
                        }
                        else speechFramesNoVosk = 0;
                        continue;
                    }
                    speechFramesNoVosk = 0;

                    long ms = Math.Max(1, frameSw.ElapsedMilliseconds);
                    if (!string.Equals(partial, lastPartial, StringComparison.Ordinal))
                    {
                        lastPartial = partial;
                        partialStableFrames = 0;
                        partialFiredForCurrent = false;
                        TranscriptHeard?.Invoke(this, (partial, ms));
                    }
                    else
                    {
                        partialStableFrames++;
                    }

                    // Wait 2 stable frames (~160ms) and avoid firing mid-compound-number ("vinte" before "e nove")
                    if (!partialFiredForCurrent && partialStableFrames >= 2 && !EndsWithIncompleteNumberWord(partial))
                    {
                        var detection = _matcher.TryDetect(partial, requireVerse: true);
                        // Guard OOV attractors (Números <- Deuteronômio, Salmos <- Tessalonicenses, 2 Reis <- "duas vez") against premature partial firing
                        if (detection is not null && detection.Reference.Book.Number is not (4 or 12 or 19))
                        {
                            var nowUtc = DateTimeOffset.UtcNow;
                            if (ShouldIgnoreChapterOnlyDowngrade(detection.Reference, nowUtc)) continue;
                            partialFiredForCurrent = true;
                            RecordAcceptedDetection(detection.Reference, nowUtc);
                            AppLog.Info($"[Bíblia Voz][Vosk] referência parcial detectada: {detection.Reference} ({detection.SourceKind}, {(int)Math.Round(detection.Confidence * 100)}%, {ms}ms) ouvi='{partial}'");
                            VerseDetected?.Invoke(this, (detection, partial, ms));
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            AppLog.Info($"[Bíblia Voz] erro Vosk ({ex.GetType().Name}): {ex.Message}");
            StatusChanged?.Invoke(this, "Erro no motor de voz");
        }
        finally
        {
            try { openRecognizer?.Dispose(); } catch { }
            try { recognizer?.Dispose(); } catch { }
            try { model?.Dispose(); } catch { }
        }
    }

    private static string RunOpenVocabFallback(VoskRecognizer openRec, IEnumerable<byte[]> frames)
    {
        try
        {
            openRec.Reset();
            var sb = new StringBuilder();
            foreach (var f in frames)
            {
                if (openRec.AcceptWaveform(f, f.Length))
                {
                    var part = StripUnknownTokens(ExtractVoskJsonField(openRec.Result(), "text"));
                    if (!string.IsNullOrWhiteSpace(part)) { if (sb.Length > 0) sb.Append(' '); sb.Append(part); }
                }
            }
            var tail = StripUnknownTokens(ExtractVoskJsonField(openRec.FinalResult(), "text"));
            if (!string.IsNullOrWhiteSpace(tail)) { if (sb.Length > 0) sb.Append(' '); sb.Append(tail); }
            return sb.ToString().Trim();
        }
        catch { return ""; }
    }

    private async Task WhisperWorkerLoopAsync(string modelPath, ChannelReader<float[]> reader, CancellationToken ct)
    {
        WhisperFactory? factory = null;
        WhisperProcessor? processor = null;
        try
        {
            factory = WhisperDiagnostics.CreateFactory(modelPath);
            processor = factory.CreateBuilder()
                .WithLanguage("pt")
                .WithThreads(Math.Clamp(Environment.ProcessorCount, 2, 4))
                .WithSingleSegment()
                .WithNoContext()
                .WithPrompt(BibleWhisperPrompt)
                .Build();

            AppLog.Info($"[Bíblia Voz] Whisper pronto (modelo={Path.GetFileName(modelPath)}, runtime={RuntimeOptions.LoadedLibrary}, threads={Math.Clamp(Environment.ProcessorCount, 2, 4)}).");

            await foreach (var chunk in reader.ReadAllAsync(ct))
            {
                if (_shouldPauseForSyncEngine())
                {
                    StatusChanged?.Invoke(this, "Pausado (motor)");
                    continue;
                }

                StatusChanged?.Invoke(this, "Processando...");
                BibleVoiceAudioDsp.NormalizeSoftAgc(chunk);

                var sw = System.Diagnostics.Stopwatch.StartNew();
                var sb = new System.Text.StringBuilder();
                await foreach (var seg in processor.ProcessAsync(chunk, ct))
                {
                    if (!string.IsNullOrWhiteSpace(seg.Text))
                    {
                        if (sb.Length > 0) sb.Append(' ');
                        sb.Append(seg.Text.Trim());
                    }
                }
                sw.Stop();

                var transcript = sb.ToString().Trim();
                StatusChanged?.Invoke(this, _shouldPauseForSyncEngine() ? "Pausado (motor)" : "Ouvindo...");

                if (IsLikelyHallucination(transcript)) continue;

                AppLog.Info($"[Bíblia Voz] transcrição ({sw.ElapsedMilliseconds}ms): '{transcript}'");
                TranscriptHeard?.Invoke(this, (transcript, sw.ElapsedMilliseconds));

                var detection = _matcher.TryDetect(transcript);
                if (detection is not null)
                {
                    AppLog.Info($"[Bíblia Voz] referência detectada: {detection.Reference} ({detection.SourceKind}, {(int)Math.Round(detection.Confidence * 100)}%, {sw.ElapsedMilliseconds}ms) ouvi='{transcript}'");
                    VerseDetected?.Invoke(this, (detection, transcript, sw.ElapsedMilliseconds));
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            AppLog.Info($"[Bíblia Voz] erro ({ex.GetType().Name}): {ex.Message}");
            StatusChanged?.Invoke(this, "Erro no motor de voz");
        }
        finally
        {
            if (processor is not null)
            {
                try { await processor.DisposeAsync(); } catch { }
            }
            if (factory is not null)
            {
                try { factory.Dispose(); } catch { }
            }
        }
    }

    [DllImport("libvosk", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr vosk_recognizer_new_grm(IntPtr model, float sampleRate, byte[] grm);

    /// <summary>
    /// Creates a VoskRecognizer with a UTF-8 JSON grammar directly via libvosk's vosk_recognizer_new_grm,
    /// bypassing Vosk.NET's ANSI string marshaling which corrupts accented Portuguese words (isaías, três, joão, etc.).
    /// </summary>
    public static VoskRecognizer CreateBibleVoskRecognizer(Model model, float sampleRate, string grammarJson)
    {
        var modelField = typeof(Model).GetField("handle",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var recField = typeof(VoskRecognizer).GetField("handle",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (modelField?.GetValue(model) is HandleRef modelHr && modelHr.Handle != IntPtr.Zero && recField is not null)
        {
            var utf8 = Encoding.UTF8.GetBytes(grammarJson + " ");
            var ptr = vosk_recognizer_new_grm(modelHr.Handle, sampleRate, utf8);
            if (ptr != IntPtr.Zero)
            {
                var rec = (VoskRecognizer)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(VoskRecognizer));
                recField.SetValue(rec, new HandleRef(rec, ptr));
                return rec;
            }
        }
        return new VoskRecognizer(model, sampleRate, grammarJson);
    }

    public static string BuildBibleVoskGrammarJson()
    {
        string[] tokens =
        {
            "gênesis", "êxodo", "levítico", "números", "deuteronômio",
            "josué", "juízes", "rute", "samuel", "reis", "crônicas",
            "esdras", "neemias", "ester", "jó", "salmo", "salmos",
            "provérbios", "eclesiastes", "cantares", "cântico", "cânticos",
            "isaías", "jeremias", "lamentações", "ezequiel", "daniel",
            "oseias", "oséias", "joel", "amós", "obadias", "jonas",
            "miqueias", "miquéias", "naum", "habacuque", "sofonias",
            "ageu", "zacarias", "malaquias",
            "mateus", "marcos", "lucas", "joão", "atos", "romanos",
            "coríntio", "coríntios", "gálatas", "efésios", "filipenses", "colossenses",
            "tessalonicenses", "timóteo", "tito", "filemom", "filemon",
            "hebreus", "tiago", "pedro", "judas", "apocalipse",
            "apóstolos", "evangelho", "carta", "epístola", "livro",
            "ábaco", "abafou", "bacon", "correntes", "corrente", "corinto", "a voz",
            "éfeso", "filipo", "filipe", "colosso", "tessalônica", "sinfonias",
            "primeiro", "primeira", "segundo", "segunda", "terceiro", "terceira",
            "um", "uma", "dois", "duas", "três", "quatro", "cinco", "seis",
            "sete", "oito", "nove", "dez", "onze", "doze", "treze",
            "catorze", "quatorze", "quinze", "dezesseis", "dezasseis",
            "dezessete", "dezassete", "dezoito", "dezenove", "dezanove",
            "vinte", "trinta", "quarenta", "cinquenta", "sessenta",
            "setenta", "oitenta", "noventa", "cem", "cento", "meia",
            "capítulo", "versículo", "versículos", "verso", "versos",
            "capítulo um", "versículo um", "capítulo dois", "versículo dois",
            "capítulo três", "versículo três", "capítulo quatro", "versículo quatro",
            "capítulo cinco", "versículo cinco", "capítulo sete", "versículo sete",
            "próximo", "anterior", "seguinte", "volta", "voltar", "não", "perdão", "quis", "dizer", "diante", "e", "a", "ao", "aos", "as", "os", "até", "de", "do", "da", "dos", "das",
            "em", "no", "na", "abra", "abram", "leia", "ler", "vamos", "cap", "crônica", "profeta",
            "[unk]"
        };
        return JsonSerializer.Serialize(tokens, new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    public static string StripUnknownTokens(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kept = new List<string>(parts.Length);
        foreach (var p in parts)
        {
            if (p.Equals("[unk]", StringComparison.OrdinalIgnoreCase)) continue;
            kept.Add(p);
        }
        return string.Join(' ', kept).Trim();
    }

    public bool ShouldIgnoreChapterOnlyDowngrade(BibleReference candidate, DateTimeOffset nowUtc)
    {
        if (candidate.VerseStart.HasValue) return false;
        if (!_lastDetectedHadVerse) return false;
        if (_lastDetectedBookNumber != candidate.Book.Number) return false;
        return (nowUtc - _lastDetectedAtUtc) <= TimeSpan.FromSeconds(4);
    }

    public void RecordAcceptedDetection(BibleReference accepted, DateTimeOffset nowUtc)
    {
        _lastDetectedBookNumber = accepted.Book.Number;
        _lastDetectedChapter = accepted.Chapter;
        _lastDetectedHadVerse = accepted.VerseStart.HasValue;
        _lastDetectedAtUtc = nowUtc;
    }

    public static bool EndsWithIncompleteNumberWord(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        var last = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[^1].ToLowerInvariant();
        return last is "vinte" or "trinta" or "quarenta" or "cinquenta" or "sessenta"
            or "setenta" or "oitenta" or "noventa" or "cem" or "cento" or "e" or "ao" or "ate" or "até";
    }

    public static List<AssemblerCandidate> ExtractVoskAlternatives(string? json, bool isOpenVocab)
    {
        var list = new List<AssemblerCandidate>();
        if (string.IsNullOrWhiteSpace(json)) return list;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("alternatives", out var alts) && alts.ValueKind == JsonValueKind.Array)
            {
                foreach (var alt in alts.EnumerateArray())
                {
                    if (!alt.TryGetProperty("text", out var tp) || tp.ValueKind != JsonValueKind.String) continue;
                    var t = (tp.GetString() ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(t)) continue;
                    double conf = 0.85;
                    if (alt.TryGetProperty("confidence", out var cp) && cp.ValueKind == JsonValueKind.Number)
                    {
                        // Vosk alternative confidence is a log-likelihood-like score; map smoothly to 0.70..0.96
                        double raw = cp.GetDouble();
                        conf = raw > 0 ? Math.Clamp(0.75 + Math.Min(raw, 400.0) / 2000.0, 0.70, 0.96) : 0.80;
                    }
                    list.Add(new AssemblerCandidate(t, isOpenVocab, conf));
                }
            }
            if (list.Count == 0 && doc.RootElement.TryGetProperty("text", out var textProp) && textProp.ValueKind == JsonValueKind.String)
            {
                var t = (textProp.GetString() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(t))
                {
                    double conf = 0.85;
                    if (doc.RootElement.TryGetProperty("result", out var resArr) && resArr.ValueKind == JsonValueKind.Array)
                    {
                        double sum = 0; int cnt = 0;
                        foreach (var w in resArr.EnumerateArray())
                            if (w.TryGetProperty("conf", out var wc) && wc.ValueKind == JsonValueKind.Number) { sum += wc.GetDouble(); cnt++; }
                        if (cnt > 0) conf = Math.Clamp(sum / cnt, 0.50, 0.99);
                    }
                    list.Add(new AssemblerCandidate(t, isOpenVocab, conf));
                }
            }
        }
        catch { }
        return list;
    }

    private static List<AssemblerCandidate> RunOpenVocabFallbackCandidates(VoskRecognizer openRec, IEnumerable<byte[]> frames)
    {
        var results = new List<AssemblerCandidate>();
        try
        {
            openRec.Reset();
            var sb = new StringBuilder();
            foreach (var f in frames)
            {
                if (openRec.AcceptWaveform(f, f.Length))
                {
                    var partAlts = ExtractVoskAlternatives(openRec.Result(), isOpenVocab: true);
                    var top = StripUnknownTokens(partAlts.FirstOrDefault()?.Text);
                    if (!string.IsNullOrWhiteSpace(top)) { if (sb.Length > 0) sb.Append(' '); sb.Append(top); }
                }
            }
            var tailAlts = ExtractVoskAlternatives(openRec.FinalResult(), isOpenVocab: true);
            var prefix = sb.ToString().Trim();
            if (tailAlts.Count > 0)
            {
                foreach (var alt in tailAlts)
                {
                    var t = StripUnknownTokens(alt.Text);
                    var combined = string.IsNullOrWhiteSpace(prefix) ? t : (prefix + " " + t).Trim();
                    if (!string.IsNullOrWhiteSpace(combined))
                        results.Add(alt with { Text = combined });
                }
            }
            else if (!string.IsNullOrWhiteSpace(prefix))
            {
                results.Add(new AssemblerCandidate(prefix, IsOpenVocab: true, 0.85));
            }
        }
        catch { }
        return results;
    }

    public static string ExtractVoskJsonField(string? json, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(json)) return "";
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty(fieldName, out var prop) && prop.ValueKind == JsonValueKind.String)
                return (prop.GetString() ?? "").Trim();
        }
        catch { }
        return "";
    }

    public static bool IsLikelyHallucination(string? transcript)
    {
        if (string.IsNullOrWhiteSpace(transcript)) return true;
        var trimmed = transcript.Trim();
        if (trimmed.Length < 3) return true;
        if ((trimmed.StartsWith("[") && trimmed.EndsWith("]")) ||
            (trimmed.StartsWith("(") && trimmed.EndsWith(")")))
            return true;
        var lower = trimmed.ToLowerInvariant().Trim('.', '!', '?', ',', ';', ':', '-', ' ');
        if (lower.Length < 3) return true;
        if (lower is "obrigado" or "obrigada" or "obrigado por assistir" or "amém" or "amem" or "música" or "musica" or "risos" or "aplausos" or "silêncio" or "silencio")
            return true;
        if (lower.Contains("legendas pela comunidade") || lower.Contains("subtitles by") || lower.Contains("inscreva-se"))
            return true;
        int alphaNum = 0;
        foreach (var ch in lower)
            if (char.IsLetterOrDigit(ch)) alphaNum++;
        return alphaNum < 3;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
    }
}
