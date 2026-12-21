// CropSounds.cs - Gives the crops their own swing (whoosh) and hit (slap) sounds

using System;
using System.Collections.Generic;
using System.Linq;
using KydlCore.Common;
using RidingCrop.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RidingCrop;

/// <summary>
///     Gives the crops their own swing (whoosh) and hit (slap) sounds. Valheim plays weapon sounds through "effect
///     lists" on the item: m_triggerEffect / m_startEffect while swinging, m_hitEffect / m_hitTerrainEffect on impact.
///     A sound effect is a small prefab with an AudioSource and a ZSFX component. A vanilla sound prefab is CLONED (so
///     it keeps the game's mixer, 3D settings and networking), our clip is put in it, and it is swapped into each
///     crop's effect lists. The two sound prefabs are made once and shared by all crops.
/// </summary>
internal static class CropSounds
{
    /// <summary>Loudness boost on the sound data itself (AudioSource volume cannot go above 1).</summary>
    private const float SoundGain = 1.5f;

    private const float SilentPeak = 0.0001f; // below this a clip is treated as silent
    private const float UnityGainTolerance = 0.001f;
    private const float MillisecondsPerSecond = 1000f;

    private static bool _ready;

    /// <summary>The swing sound prefab, null until prepared (or when there is no clip / template).</summary>
    internal static GameObject WhooshPrefab { get; private set; }

    /// <summary>The hit sound prefab, null until prepared (or when there is no clip / template).</summary>
    internal static GameObject SlapPrefab { get; private set; }

    /// <summary>Puts the sounds into one crop's effect lists. Does nothing while the sounds are switched off.</summary>
    /// <param name="shared">The crop's shared item data.</param>
    internal static void Apply(ItemDrop.ItemData.SharedData shared)
    {
        if (!ModSettings.SoundsOn)
        {
            ModLog.Verbose(
                $"CropSounds: sounds are off, the crop keeps the Club's sounds - soundsOn={ModSettings.SoundsOn}");
            return;
        }

        Prepare(shared);
        bool strip = ModSettings.ReplaceVanillaSounds.Value;
        if (WhooshPrefab != null)
        {
            ApplyWhoosh(shared, strip);
        }

        if (SlapPrefab != null)
        {
            ApplySlap(shared, strip);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropSounds.Apply: done (whoosh={WhooshPrefab != null}, slap={SlapPrefab != null}, strip={strip})");
        }
    }

    private static void ApplyWhoosh(ItemDrop.ItemData.SharedData shared, bool strip)
    {
        bool startHadSound = HasSound(shared.m_startEffect);
        bool triggerHadSound = HasSound(shared.m_triggerEffect);
        if (strip)
        {
            shared.m_startEffect = WithoutSounds(shared.m_startEffect);
            shared.m_triggerEffect = WithoutSounds(shared.m_triggerEffect);
        }

        if (startHadSound)
        {
            shared.m_startEffect = With(shared.m_startEffect, WhooshPrefab);
        }

        if (triggerHadSound || !startHadSound)
        {
            shared.m_triggerEffect = With(shared.m_triggerEffect, WhooshPrefab);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropSounds.ApplyWhoosh: start had sound {startHadSound}, trigger had sound {triggerHadSound}, " +
                $"strip {strip}");
        }
    }

    private static void ApplySlap(ItemDrop.ItemData.SharedData shared, bool strip)
    {
        if (strip)
        {
            shared.m_hitEffect = WithoutSounds(shared.m_hitEffect);
            shared.m_hitTerrainEffect = WithoutSounds(shared.m_hitTerrainEffect);
        }

        shared.m_hitEffect = With(shared.m_hitEffect, SlapPrefab);
        shared.m_hitTerrainEffect = With(shared.m_hitTerrainEffect, SlapPrefab);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.ApplySlap: slap added to the hit effects (strip={strip})");
        }
    }

    private static void LogAllEffects(ItemDrop.ItemData.SharedData shared)
    {
        LogEffects("m_startEffect", shared.m_startEffect);
        LogEffects("m_triggerEffect", shared.m_triggerEffect);
        LogEffects("m_hitEffect", shared.m_hitEffect);
        LogEffects("m_hitTerrainEffect", shared.m_hitTerrainEffect);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.LogAllEffects: logged the four effect lists of {shared.m_name}");
        }
    }

    private static void Prepare(ItemDrop.ItemData.SharedData shared)
    {
        if (_ready)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.Prepare: already prepared (ready={_ready})");
            }

            return;
        }

        _ready = true;
        if (CropAssets.WhooshClip == null && CropAssets.SlapClip == null)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropSounds.Prepare: the bundle holds no clip, nothing to prepare " +
                    $"(whoosh={CropAssets.WhooshClip != null}, slap={CropAssets.SlapClip != null})");
            }

            return;
        }

        LogAllEffects(shared);

        GameObject template = FindTemplate(shared);
        if (template == null)
        {
            ModLog.Warn(
                $"CropSounds: no vanilla sound prefab found to copy; the crops keep the Club's sounds - " +
                $"whooshClip={CropAssets.WhooshClip != null}, slapClip={CropAssets.SlapClip != null}");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.Prepare: no vanilla sound prefab was found (template={template != null})");
            }

            return;
        }

        ModLog.Verbose("CropSounds: using vanilla sound prefab '" + template.name + "' as the template.");
        CreatePrefabs(template);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropSounds.Prepare: prefabs ready (whoosh={WhooshPrefab != null}, slap={SlapPrefab != null})");
        }
    }

    private static void CreatePrefabs(GameObject template)
    {
        const float gain = SoundGain;
        if (CropAssets.WhooshClip != null)
        {
            WhooshPrefab = CreatePrefab("sfx_ridingcrop_whoosh", template, CropAssets.WhooshClip,
                ModSettings.WhooshVolume.Value, gain, false);
        }

        if (CropAssets.SlapClip != null)
        {
            SlapPrefab = CreatePrefab("sfx_ridingcrop_slap", template, CropAssets.SlapClip,
                ModSettings.SlapVolume.Value, gain, true);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.CreatePrefabs: whoosh={WhooshPrefab != null}, slap={SlapPrefab != null}");
        }
    }

    /// <summary>All samples of the clip, or null when it cannot be read.</summary>
    private static float[] ReadSamples(AudioClip source)
    {
        source.LoadAudioData();
        int frames = source.samples;
        float[] data = new float[frames * source.channels];
        float[] result = frames == 0 || !source.GetData(data, 0) ? null : data;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.ReadSamples: {source.name} readable={result != null}");
        }

        return result;
    }

    // Returns a copy of the clip that starts where the IMPACT starts and is as loud as its data allows (see SoundMath).
    // Any problem (clip not readable, silent, ...) returns the original clip unchanged.
    private static AudioClip PrepareClip(AudioClip source)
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
                ModLog.Verbose($"CropSounds.PrepareClip: returns the prepared copy of {source.name}");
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
    private static AudioClip ApplyGain(AudioClip source, float gain, string label)
    {
        if (source == null || Mathf.Abs(gain - 1f) < UnityGainTolerance)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.ApplyGain: no gain to apply to {label}, the clip stays as it is");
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
                ModLog.Verbose($"CropSounds.ApplyGain: returns the boosted copy of {label}");
            }

            return boosted;
        }
        catch (Exception ex)
        {
            ModLog.Warn("CropSounds: " + label + ": the gain could not be applied (" + ex.Message +
                        "); using the clip unchanged.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.ApplyGain: returns the unchanged clip of {label} after an error");
            }

            return source;
        }
    }

    // critical = the sound must never be dropped (the slap): no concurrency limit and top voice priority.
    private static GameObject CreatePrefab(string prefabName, GameObject template, AudioClip clip, float volume,
        float gain, bool critical)
    {
        GameObject prefab = KyPrefabs.Clone(prefabName, template);
        if (prefab == null)
        {
            ModLog.Warn("CropSounds: could not create sound prefab '" + prefabName + "'.");
            return null;
        }

        AudioClip original = clip;
        if (critical && ModSettings.SlapNormalize.Value)
        {
            clip = PrepareClip(clip);
        }

        AudioClip prepared = clip;
        clip = ApplyGain(clip, gain, prefabName);

        // PrepareClip's copy is only an intermediate step once the boosted copy exists: free it instead of leaking it.
        if (prepared != original && clip != prepared)
        {
            Object.Destroy(prepared);
        }

        ZSFX[] sfxComponents = prefab.GetComponentsInChildren<ZSFX>(true);
        foreach (ZSFX sfx in sfxComponents)
        {
            sfx.m_audioClips = new[] { clip };
            sfx.m_minVol = volume;
            sfx.m_maxVol = volume;

            // The clone inherited the TEMPLATE's sound hash. AudioMan limits how many sounds with the same hash may
            // play at once, so give each of our sounds its own hash.
            sfx.m_hash = prefabName.GetStableHashCode();
            if (critical)
            {
                // Never refuse the slap (duplicates are prevented by SlapOncePerSwingPatch); start at once, at full
                // level.
                sfx.m_maxConcurrentSources = 0;
                sfx.m_minDelay = 0f;
                sfx.m_maxDelay = 0f;
                sfx.m_fadeInDuration = 0f;
                sfx.m_fadeOutOnAwake = false;
            }
        }

        foreach (AudioSource source in prefab.GetComponentsInChildren<AudioSource>(true))
        {
            source.clip = clip;
            if (critical)
            {
                // 0 = highest priority. Not positional: the camera sits behind the player and a 3D sound at the hit
                // point would be quieted by that distance. Only the swinging player hears the slap, so it plays
                // centered at full level.
                source.priority = 0;
                source.spatialBlend = 0f;
                source.loop = false;
            }
        }

        RidingCropSoundProbe probe = prefab.AddComponent<RidingCropSoundProbe>();
        probe.Label = prefabName;

        // Registers it with the game's prefab table so it also works for other players (multiplayer).
        KyPrefabs.Add(prefab);
        ModLog.Verbose("CropSounds: sound prefab '" + prefabName + "' created (" + sfxComponents.Length +
                       " ZSFX, clip '" + clip.name + "', " + clip.length.ToString("0.00") + "s).");
        return prefab;
    }

    // 1) a sound-only prefab already used by this weapon ("sfx_..." naming), 2) well-known names, 3) any prefab with
    // sound.
    private static GameObject FindTemplate(ItemDrop.ItemData.SharedData shared)
    {
        var candidates = new[]
            {
                shared.m_triggerEffect, shared.m_startEffect, shared.m_hitEffect, shared.m_hitTerrainEffect
            }
            .Where(list => list != null && list.m_effectPrefabs != null)
            .SelectMany(list => list.m_effectPrefabs)
            .Where(effect => effect != null && effect.m_prefab != null && IsSound(effect.m_prefab))
            .Select(effect => effect.m_prefab)
            .ToList();

        GameObject found =
            candidates.FirstOrDefault(c => c.name.StartsWith("sfx_", StringComparison.OrdinalIgnoreCase)) ??
            WellKnownSound() ?? candidates.FirstOrDefault();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropSounds.FindTemplate: returns {found} of {candidates.Count} candidate(s) (shared={shared})");
        }

        return found;
    }

    private static GameObject WellKnownSound()
    {
        string[] names = { "sfx_club_hit", "sfx_sword_hit", "sfx_sword_swing", "sfx_club_swing" };
        foreach (string name in names)
        {
            GameObject prefab = KyPrefabs.Get(name);
            if (prefab != null && IsSound(prefab))
            {
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropSounds.WellKnownSound: returns {prefab}");
                }

                return prefab;
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropSounds.WellKnownSound: returns null, none of the {names.Length} well-known names is a sound");
        }

        return null;
    }

    // Only "sound-only" prefabs count (ZSFX on the root object). Combined effects that also carry particles are left
    // alone.
    private static bool IsSound(GameObject prefab)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.IsSound(prefab={prefab})");
        }

        {
            bool isSound = prefab != null && prefab.GetComponent<ZSFX>() != null;
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.IsSound: returns {isSound} (line 419)");
            }

            {
                bool isSoundResult = isSound;
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropSounds.IsSound: returns {isSoundResult} (line 422)");
                }

                return isSoundResult;
            }
        }
    }

    private static bool HasSound(EffectList list)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.HasSound(list={list})");
        }

        return list != null && list.m_effectPrefabs != null &&
               list.m_effectPrefabs.Any(e => e != null && e.m_prefab != null && IsSound(e.m_prefab));
    }

    // A copy of the list without its sound-only effects (visual effects like particles stay).
    private static EffectList WithoutSounds(EffectList list)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.WithoutSounds(list={list})");
        }

        List<EffectList.EffectData> kept = list == null || list.m_effectPrefabs == null
            ? new List<EffectList.EffectData>()
            : list.m_effectPrefabs.Where(e => e != null && !(e.m_prefab != null && IsSound(e.m_prefab))).ToList();
        {
            var withoutSounds = new EffectList { m_effectPrefabs = kept.ToArray() };
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.WithoutSounds: returns {withoutSounds} (line 452)");
            }

            {
                EffectList withoutSoundsResult = withoutSounds;
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropSounds.WithoutSounds: returns {withoutSoundsResult} (line 455)");
                }

                return withoutSoundsResult;
            }
        }
    }

    // A copy of the list with our effect added.
    private static EffectList With(EffectList list, GameObject prefab)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.With(list={list}, prefab={prefab})");
        }

        List<EffectList.EffectData> entries = list == null || list.m_effectPrefabs == null
            ? new List<EffectList.EffectData>()
            : list.m_effectPrefabs.Where(e => e != null).ToList();
        entries.Add(new EffectList.EffectData { m_prefab = prefab, m_enabled = true, m_variant = -1 });
        {
            var withResult = new EffectList { m_effectPrefabs = entries.ToArray() };
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropSounds.With: returns {withResult} (line 475)");
            }

            {
                EffectList withValue = withResult;
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropSounds.With: returns {withValue} (line 478)");
                }

                return withValue;
            }
        }
    }

    private static void LogEffects(string label, EffectList list)
    {
        if (!ModSettings.DebugOn)
        {
            {
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropSounds.LogEffects: returns (line 489) - inputs (label={label}, list={list})");
                }

                {
                    if (RuleLog.IsOn())
                    {
                        ModLog.Verbose(
                            $"CropSounds.LogEffects: returns (line 492) - inputs (label={label}, list={list})");
                    }

                    return;
                }
            }
        }

        string names = list == null || list.m_effectPrefabs == null
            ? "(none)"
            : string.Join(", ", list.m_effectPrefabs.Where(e => e != null)
                .Select(e =>
                    (e.m_prefab != null ? e.m_prefab.name : "null") +
                    (e.m_prefab != null && IsSound(e.m_prefab) ? "[sound]" : "")).ToArray());
        ModLog.Verbose("CropSounds: Club " + label + ": " + names);
    }
}
