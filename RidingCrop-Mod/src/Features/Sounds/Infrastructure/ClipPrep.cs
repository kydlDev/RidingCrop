// ClipPrep.cs - Trims and boosts the sound clips of the crops

using System;
using KydlCore.Common;
using RidingCrop.Core;
using UnityEngine;

namespace RidingCrop;

/// <summary>
///     Makes the sound clips of the crops: a copy that starts where the impact starts (<see cref="PrepareClip" />) and
///     a louder copy (<see cref="ApplyGain" />); the original clip is never changed.
/// </summary>
internal static class ClipPrep
{
    private const float SilentPeak = 0.0001f; // below this a clip is treated as silent
    private const float UnityGainTolerance = 0.001f;
    private const float MillisecondsPerSecond = 1000f;

    /// <summary>All samples of the clip, or null when it cannot be read.</summary>
    internal static float[] ReadSamples(AudioClip source)
    {
        source.LoadAudioData();
        int frames = source.samples;
        float[] data = new float[frames * source.channels];
        float[] result = frames == 0 || !source.GetData(data, 0) ? null : data;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ClipPrep.ReadSamples: {source.name} readable={result != null}");
        }

        return result;
    }

    // Returns a copy of the clip that starts where the IMPACT starts and is as loud as its data allows (see SoundMath).
    // Any problem (clip not readable, silent, ...) returns the original clip unchanged.
    internal static AudioClip PrepareClip(AudioClip source)
    {
        try
        {
            int channels = source.channels;
            float[] data = ReadSamples(source);
            if (data == null)
            {
                ModLog.Warn("CropSounds: slap clip '" + source.name + "' could not be read; using it unchanged.");
                return source;
            }

            float peak = SoundMath.Peak(data);
            if (peak < SilentPeak)
            {
                ModLog.Warn("CropSounds: slap clip '" + source.name + "' is silent; using it unchanged.");
                return source;
            }

            int onset = SoundMath.OnsetFrame(data, channels, peak, SoundMath.OnsetFraction);
            int start = SoundMath.StartFrame(onset, source.frequency);
            float gain = SoundMath.NormalizeGain(peak);
            float[] output = SoundMath.TrimAndNormalize(data, channels, source.frequency, start, gain);
            int outFrames = output.Length / channels;

            var prepared = AudioClip.Create(source.name + "_prepared", outFrames, channels, source.frequency, false);
            prepared.SetData(output, 0);
            prepared.hideFlags = HideFlags.DontUnloadUnusedAsset;
            ModLog.Verbose("CropSounds: slap clip '" + source.name + "': peak " + peak.ToString("0.000") +
                           ", amplified x" + gain.ToString("0.00") + ", removed " +
                           (start * MillisecondsPerSecond / source.frequency).ToString("0") + " ms of lead-in.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"ClipPrep.PrepareClip: returns the prepared copy of {source.name}");
            }

            return prepared;
        }
        catch (Exception ex)
        {
            ModLog.Warn("CropSounds: slap clip could not be prepared (" + ex.Message + "); using it unchanged.");
            return source;
        }
    }

    // Returns a copy of the clip with every sample multiplied by "gain", loud samples soft-limited (see SoundMath).
    internal static AudioClip ApplyGain(AudioClip source, float gain, string label)
    {
        if (source == null || Mathf.Abs(gain - 1f) < UnityGainTolerance)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"ClipPrep.ApplyGain: no gain to apply to {label}, the clip stays as it is");
            }

            return source;
        }

        try
        {
            float[] data = ReadSamples(source);
            if (data == null)
            {
                ModLog.Warn("CropSounds: " + label + ": clip '" + source.name +
                            "' could not be read, so the gain was NOT applied.");
                return source;
            }

            SoundMath.ApplyGain(data, gain, out float peakBefore, out float peakAfter, out int limited);
            var boosted = AudioClip.Create(source.name + "_gain", data.Length / source.channels, source.channels,
                source.frequency, false);
            boosted.SetData(data, 0);
            boosted.hideFlags = HideFlags.DontUnloadUnusedAsset;
            ModLog.Verbose("CropSounds: " + label + ": gain x" + gain.ToString("0.##") + " applied, peak " +
                           peakBefore.ToString("0.000") + " -> " + peakAfter.ToString("0.000") +
                           (limited > 0 ? ", soft limiter touched " + limited + " samples." : ", no limiting needed."));
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"ClipPrep.ApplyGain: returns the boosted copy of {label}");
            }

            return boosted;
        }
        catch (Exception ex)
        {
            ModLog.Warn("CropSounds: " + label + ": the gain could not be applied (" + ex.Message +
                        "); using the clip unchanged.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"ClipPrep.ApplyGain: returns the unchanged clip of {label} after an error");
            }

            return source;
        }
    }
}
