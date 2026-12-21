// SoundMath.cs - Pure sample maths for the crop sounds (no Unity types): loudness gain with a soft limiter

using System;
using RidingCrop.Core;

namespace RidingCrop;

/// <summary>
///     Pure sample maths for the crop sounds (no Unity types): loudness gain with a soft limiter and the cut of the
///     quiet lead-in.
/// </summary>
internal static class SoundMath
{
    /// <summary>Samples above this level are compressed smoothly towards full scale instead of being cut off.</summary>
    internal const float LimiterKnee = 0.7f;

    /// <summary>Share of the peak level where the impact is taken to begin (10% = -20 dB).</summary>
    internal const float OnsetFraction = 0.1f;

    /// <summary>Highest absolute sample value.</summary>
    /// <param name="data">Interleaved samples.</param>
    /// <returns>The peak level, 0 for empty data.</returns>
    internal static float Peak(float[] data)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SoundMath.Peak(data={data})");
        }

        float peak = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float a = Math.Abs(data[i]);
            // Stryker disable once Equality : equal samples give the same peak either way
            if (a > peak)
            {
                peak = a;
            }
        }

        {
            float peakResult = peak;
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"SoundMath.Peak: returns {peakResult} (line 43)");
            }

            {
                float peakValue = peakResult;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.Peak: returns {peakValue} (line 46)");
                }

                return peakValue;
            }
        }
    }

    /// <summary>
    ///     The first frame whose level reaches <paramref name="fraction" /> of the peak: where the impact begins.
    /// </summary>
    /// <param name="data">Interleaved samples.</param>
    /// <param name="channels">Channel count.</param>
    /// <param name="peak">The peak of the data.</param>
    /// <param name="fraction">Share of the peak (0..1).</param>
    /// <returns>The frame index, 0 when nothing reaches the level.</returns>
    internal static int OnsetFrame(float[] data, int channels, float peak, float fraction)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose(
                $"SoundMath.OnsetFrame(data={data}, channels={channels}, peak={peak}, fraction={fraction})");
        }

        float level = fraction * peak;
        for (int i = 0; i < data.Length; i++)
        {
            if (Math.Abs(data[i]) >= level)
            {
                {
                    int onsetFrameResult = i / channels;
                    if (RuleLog.IsOn())
                    {
                        RuleLog.Verbose($"SoundMath.OnsetFrame: returns {onsetFrameResult} (line 75)");
                    }

                    {
                        int onsetFrameValue = onsetFrameResult;
                        if (RuleLog.IsOn())
                        {
                            RuleLog.Verbose($"SoundMath.OnsetFrame: returns {onsetFrameValue} (line 78)");
                        }

                        return onsetFrameValue;
                    }
                }
            }
        }

        {
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose(
                    $"SoundMath.OnsetFrame: returns 0 (line 87) - inputs (data={data}, channels={channels}, " +
                    $"peak={peak}, fraction={fraction})");
            }

            {
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose(
                        $"SoundMath.OnsetFrame: returns 0 (line 91) - inputs (data={data}, channels={channels}, " +
                        $"peak={peak}, fraction={fraction})");
                }

                return 0;
            }
        }
    }

    /// <summary>The frame to start playback at: 5 ms before the impact.</summary>
    internal static int StartFrame(int onsetFrame, int frequency)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SoundMath.StartFrame(onsetFrame={onsetFrame}, frequency={frequency})");
        }

        {
            int max = Math.Max(0, onsetFrame - frequency / 200);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"SoundMath.StartFrame: returns {max} (line 107)");
            }

            {
                int startFrameResult = max;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.StartFrame: returns {startFrameResult} (line 110)");
                }

                return startFrameResult;
            }
        }
    }

    /// <summary>Gain that makes the clip as loud as its data allows (never below 1).</summary>
    internal static float NormalizeGain(float peak)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SoundMath.NormalizeGain(peak={peak})");
        }

        {
            float max = Math.Max(1f, 0.98f / peak);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"SoundMath.NormalizeGain: returns {max} (line 126)");
            }

            {
                float normalizeGain = max;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.NormalizeGain: returns {normalizeGain} (line 129)");
                }

                return normalizeGain;
            }
        }
    }

    /// <summary>
    ///     Copies the data from <paramref name="startFrame" />, multiplied by the gain, with a 3 ms fade-in so the cut
    ///     cannot click.
    /// </summary>
    /// <param name="data">Interleaved samples.</param>
    /// <param name="channels">Channel count.</param>
    /// <param name="frequency">Sample rate.</param>
    /// <param name="startFrame">First frame to keep.</param>
    /// <param name="gain">Multiplier.</param>
    /// <returns>The new interleaved samples, clamped to -1..1.</returns>
    internal static float[] TrimAndNormalize(float[] data, int channels, int frequency, int startFrame, float gain)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose(
                $"SoundMath.TrimAndNormalize(data={data}, channels={channels}, frequency={frequency}, " +
                $"startFrame={startFrame}, gain={gain})");
        }

        int frames = data.Length / channels;
        int fadeFrames = Math.Max(1, frequency * 3 / 1000);
        int outFrames = frames - startFrame;
        float[] output = new float[outFrames * channels];
        for (int f = 0; f < outFrames; f++)
        {
            // Stryker disable once Equality : at f == fadeFrames the fade ratio is exactly 1, the same as the else
            // branch
            float fade = f < fadeFrames ? (float)f / fadeFrames : 1f;
            for (int c = 0; c < channels; c++)
            {
                float v = data[(startFrame + f) * channels + c] * gain * fade;
                output[f * channels + c] = Math.Max(-1f, Math.Min(1f, v));
            }
        }

        {
            float[] trimAndNormalize = output;
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"SoundMath.TrimAndNormalize: returns {trimAndNormalize} (line 172)");
            }

            {
                float[] trimAndNormalizeResult = trimAndNormalize;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.TrimAndNormalize: returns {trimAndNormalizeResult} (line 175)");
                }

                return trimAndNormalizeResult;
            }
        }
    }

    /// <summary>Soft limiter: levels above the knee are bent towards 1 with a tanh curve.</summary>
    /// <param name="amplified">An absolute (positive) level.</param>
    /// <returns>The limited level.</returns>
    internal static float SoftLimit(float amplified)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SoundMath.SoftLimit(amplified={amplified})");
        }

        // Stryker disable once Equality : at the knee the curve starts with tanh(0) = 0, so both branches return the
        // knee
        if (amplified <= LimiterKnee)
        {
            {
                float softLimit = amplified;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.SoftLimit: returns {softLimit} (line 197)");
                }

                {
                    float softLimitValue = softLimit;
                    if (RuleLog.IsOn())
                    {
                        RuleLog.Verbose($"SoundMath.SoftLimit: returns {softLimitValue} (line 200)");
                    }

                    return softLimitValue;
                }
            }
        }

        const float headroom = 1f - LimiterKnee;
        {
            float softLimitResult = LimiterKnee + headroom * (float)Math.Tanh((amplified - LimiterKnee) / headroom);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"SoundMath.SoftLimit: returns {softLimitResult} (line 209)");
            }

            {
                float softLimit2 = softLimitResult;
                if (RuleLog.IsOn())
                {
                    RuleLog.Verbose($"SoundMath.SoftLimit: returns {softLimit2} (line 212)");
                }

                return softLimit2;
            }
        }
    }

    /// <summary>Multiplies every sample by <paramref name="gain" /> and soft-limits the loud ones, in place.</summary>
    /// <param name="data">Interleaved samples (changed).</param>
    /// <param name="gain">Multiplier (1.5 = 50% louder).</param>
    /// <param name="peakBefore">Peak before the gain.</param>
    /// <param name="peakAfter">Peak after gain and limiter.</param>
    /// <param name="limited">How many samples the limiter touched.</param>
    internal static void ApplyGain(float[] data, float gain, out float peakBefore, out float peakAfter, out int limited)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SoundMath.ApplyGain(data={data}, gain={gain})");
        }

        peakBefore = 0f;
        peakAfter = 0f;
        limited = 0;
        for (int i = 0; i < data.Length; i++)
        {
            float a = Math.Abs(data[i]);
            // Stryker disable once Equality : equal samples give the same peak either way
            if (a > peakBefore)
            {
                peakBefore = a;
            }

            float amplified = a * gain;
            if (amplified > LimiterKnee)
            {
                limited++;
                amplified = SoftLimit(amplified);
            }

            // Stryker disable once Equality : equal levels give the same peak either way
            if (amplified > peakAfter)
            {
                peakAfter = amplified;
            }

            // Stryker disable once Equality : for a zero sample both branches give zero
            data[i] = data[i] < 0f ? -amplified : amplified;
        }
    }
}
