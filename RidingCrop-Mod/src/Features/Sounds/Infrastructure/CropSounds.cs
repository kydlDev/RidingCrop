// CropSounds.cs - Gives the crops their own swing (whoosh) and hit (slap) sounds

using System;
using System.Collections.Generic;
using System.Linq;
using KydlCore.Common;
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
        bool startHadSound = KyEffects.HasSound(shared.m_startEffect);
        bool triggerHadSound = KyEffects.HasSound(shared.m_triggerEffect);
        if (strip)
        {
            shared.m_startEffect = KyEffects.WithoutSounds(shared.m_startEffect);
            shared.m_triggerEffect = KyEffects.WithoutSounds(shared.m_triggerEffect);
        }

        if (startHadSound)
        {
            shared.m_startEffect = KyEffects.With(shared.m_startEffect, WhooshPrefab);
        }

        if (triggerHadSound || !startHadSound)
        {
            shared.m_triggerEffect = KyEffects.With(shared.m_triggerEffect, WhooshPrefab);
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
            shared.m_hitEffect = KyEffects.WithoutSounds(shared.m_hitEffect);
            shared.m_hitTerrainEffect = KyEffects.WithoutSounds(shared.m_hitTerrainEffect);
        }

        shared.m_hitEffect = KyEffects.With(shared.m_hitEffect, SlapPrefab);
        shared.m_hitTerrainEffect = KyEffects.With(shared.m_hitTerrainEffect, SlapPrefab);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropSounds.ApplySlap: slap added to the hit effects (strip={strip})");
        }
    }

    private static void LogAllEffects(ItemDrop.ItemData.SharedData shared)
    {
        ModLog.Verbose($"CropSounds: {shared.m_name} m_startEffect = {KyEffects.Describe(shared.m_startEffect)}");
        ModLog.Verbose($"CropSounds: {shared.m_name} m_triggerEffect = {KyEffects.Describe(shared.m_triggerEffect)}");
        ModLog.Verbose($"CropSounds: {shared.m_name} m_hitEffect = {KyEffects.Describe(shared.m_hitEffect)}");
        ModLog.Verbose($"CropSounds: {shared.m_name} m_hitTerrainEffect = " +
            $"{KyEffects.Describe(shared.m_hitTerrainEffect)}");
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
            clip = KyClips.Trim(clip);
        }

        AudioClip prepared = clip;
        clip = KyClips.Amplify(clip, gain);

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
            .Where(effect => effect != null && effect.m_prefab != null && KyEffects.IsSound(effect.m_prefab))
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
            if (prefab != null && KyEffects.IsSound(prefab))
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
}
