using System.IO;
using NAudio.Dsp;
using NAudio.Wave;

namespace Lyravoxen.Services;

/// <summary>
/// Extracts timestamped chroma frames from an audio file for experimental, candidate-only
/// vocal-reference-to-instrumental matching. This service never creates cues or changes playback.
/// </summary>
public static class TemporalChromaFeatureExtractor
{
    public sealed record Options(
        int SampleRate = 11025,
        int FftSize = 4096,
        int HopSize = 1024,
        double MinimumFrequencyHz = 55d,
        double MaximumFrequencyHz = 1800d,
        int MaximumFrames = ArrangementSubsequenceMatcher.MaxPlaybackFrames);

    public sealed record ExtractionResult(
        bool Success,
        string ReasonCode,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame> Frames,
        double DurationSeconds,
        int SampleRate,
        int FftSize,
        int HopSize);

    public static Task<ExtractionResult> ExtractAsync(
        string audioPath,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new Options();
        return Task.Run(
            () => Extract(audioPath, options, cancellationToken),
            cancellationToken);
    }

    public static ExtractionResult Extract(
        string audioPath,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new Options();
        if (string.IsNullOrWhiteSpace(audioPath) || !File.Exists(audioPath))
            return Failure("audio_file_missing", options);

        if (options.SampleRate is < 8000 or > 48000 ||
            options.FftSize < 256 || (options.FftSize & (options.FftSize - 1)) != 0 ||
            options.HopSize < 1 || options.HopSize > options.FftSize ||
            !double.IsFinite(options.MinimumFrequencyHz) ||
            !double.IsFinite(options.MaximumFrequencyHz) ||
            options.MinimumFrequencyHz <= 0 ||
            options.MaximumFrequencyHz <= options.MinimumFrequencyHz ||
            options.MaximumFrequencyHz > options.SampleRate / 2d ||
            options.MaximumFrames < 1 ||
            options.MaximumFrames > ArrangementSubsequenceMatcher.MaxPlaybackFrames)
            return Failure("options_invalid", options);

        var fftOrder = (int)Math.Round(Math.Log2(options.FftSize));
        var window = new float[options.FftSize];
        var fft = new Complex[options.FftSize];
        var chroma = new double[ArrangementSubsequenceMatcher.PitchClassCount];
        var frames = new List<ArrangementSubsequenceMatcher.ChromaFrame>(
            Math.Min(options.MaximumFrames, 512));
        var inputBuffer = new float[8192];
        var windowCount = 0;
        long inputFrameIndex = 0;
        long outputSampleCount = 0;
        var previousMonoSample = 0d;
        var nextOutputPosition = 0d;
        var hasEnergy = false;

        try
        {
            using var reader = new AudioFileReader(audioPath);
            var format = reader.WaveFormat;
            if (format.Channels < 1 || format.SampleRate < 8000)
                return Failure("audio_sample_rate_unsupported", options, reader.TotalTime.TotalSeconds);

            var resampleStep = format.SampleRate / (double)options.SampleRate;

            void AppendResampledSample(double sample)
            {
                window[windowCount++] = (float)sample;
                outputSampleCount++;
                if (windowCount < options.FftSize) return;

                Array.Clear(chroma);
                Array.Clear(fft);
                for (var index = 0; index < options.FftSize; index++)
                {
                    var hann = 0.5d - 0.5d * Math.Cos(
                        2d * Math.PI * index / (options.FftSize - 1));
                    fft[index].X = (float)(window[index] * hann);
                    fft[index].Y = 0;
                }

                FastFourierTransform.FFT(true, fftOrder, fft);
                for (var bin = 1; bin < options.FftSize / 2; bin++)
                {
                    var frequency = bin * (double)options.SampleRate / options.FftSize;
                    if (frequency < options.MinimumFrequencyHz ||
                        frequency > options.MaximumFrequencyHz) continue;

                    var magnitude = Math.Sqrt(
                        fft[bin].X * fft[bin].X + fft[bin].Y * fft[bin].Y);
                    if (!double.IsFinite(magnitude) || magnitude <= 0) continue;

                    var midi = 69d + 12d * Math.Log2(frequency / 440d);
                    var pitchClass = ((int)Math.Round(midi) % 12 + 12) % 12;
                    chroma[pitchClass] += magnitude;
                }

                var totalEnergy = chroma.Sum();
                if (double.IsFinite(totalEnergy) && totalEnergy > 1e-9)
                    hasEnergy = true;

                if (frames.Count >= options.MaximumFrames)
                    throw new TemporalChromaFrameLimitException();

                // Timestamp is the center of the analysis window, not its completion time.
                var centerSample = outputSampleCount - 1 - (options.FftSize - 1) / 2d;
                var timestamp = Math.Max(0d, centerSample / options.SampleRate);
                frames.Add(new ArrangementSubsequenceMatcher.ChromaFrame(
                    timestamp, Array.AsReadOnly((double[])chroma.Clone())));

                Array.Copy(window, options.HopSize, window, 0,
                    options.FftSize - options.HopSize);
                windowCount = options.FftSize - options.HopSize;
            }

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var read = reader.Read(inputBuffer, 0, inputBuffer.Length);
                if (read <= 0) break;

                var inputFrames = read / format.Channels;
                for (var frame = 0; frame < inputFrames; frame++)
                {
                    if ((inputFrameIndex & 0x0FFF) == 0)
                        cancellationToken.ThrowIfCancellationRequested();

                    var mixed = 0d;
                    for (var channel = 0; channel < format.Channels; channel++)
                        mixed += inputBuffer[frame * format.Channels + channel];
                    var mono = mixed / format.Channels;

                    if (inputFrameIndex == 0)
                    {
                        AppendResampledSample(mono);
                        nextOutputPosition = resampleStep;
                    }
                    else
                    {
                        while (nextOutputPosition <= inputFrameIndex)
                        {
                            var fraction = Math.Clamp(
                                nextOutputPosition - (inputFrameIndex - 1), 0d, 1d);
                            AppendResampledSample(
                                previousMonoSample + (mono - previousMonoSample) * fraction);
                            nextOutputPosition += resampleStep;
                        }
                    }

                    previousMonoSample = mono;
                    inputFrameIndex++;
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            var duration = reader.TotalTime.TotalSeconds;
            if (frames.Count == 0)
                return Failure("audio_too_short_for_analysis_window", options, duration, frames);
            if (!hasEnergy)
                return new ExtractionResult(false, "no_chroma_energy",
                    Array.AsReadOnly(frames.ToArray()), duration,
                    options.SampleRate, options.FftSize, options.HopSize);

            return new ExtractionResult(true, "temporal_chroma_extracted",
                Array.AsReadOnly(frames.ToArray()), duration,
                options.SampleRate, options.FftSize, options.HopSize);
        }
        catch (TemporalChromaFrameLimitException)
        {
            return Failure("frame_limit_exceeded", options);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (InvalidDataException)
        {
            return Failure("audio_data_invalid", options);
        }
        catch (IOException)
        {
            return Failure("audio_read_failed", options);
        }
    }

    private static ExtractionResult Failure(
        string reasonCode,
        Options options,
        double durationSeconds = 0d,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame>? frames = null) =>
        new(false, reasonCode,
            frames ?? Array.Empty<ArrangementSubsequenceMatcher.ChromaFrame>(),
            durationSeconds, options.SampleRate, options.FftSize, options.HopSize);

    private sealed class TemporalChromaFrameLimitException : Exception;
}
