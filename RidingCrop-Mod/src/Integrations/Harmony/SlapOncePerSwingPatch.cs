// SlapOncePerSwingPatch.cs - Makes the slap sound play only ONCE per swing

using HarmonyLib;
using KydlCore.Common;
using RidingCrop.Core;
using UnityEngine;

namespace RidingCrop;

/// <summary>
///     Makes the slap sound play only ONCE per swing. The game creates the weapon's hit effect once for every object a
///     swing hits, so a swing that hits two targets (or a target and the ground) would play the slap twice at almost
///     the same moment. Before the game creates an effect list that contains our slap, this switches the slap entry off
///     if a slap was already played a moment ago. With [DebugLog] Enable on it also logs every time an effect list asks
///     for our whoosh or slap.
/// </summary>
[HarmonyPatch(typeof(EffectList), nameof(EffectList.Create))]
internal static class SlapOncePerSwingPatch
{
    // Every hit of one swing is created within a single frame; two real swings are always much further apart than this.
    private const float SameSwingSeconds = 0.25f;
    private static float _lastSlapTime = -100f;

    [HarmonyPrefix]
    private static void Prefix(EffectList __instance)
    {
        EffectList.EffectData[] entries = __instance == null ? null : __instance.m_effectPrefabs;
        GameObject whoosh = CropSounds.WhooshPrefab;
        GameObject slap = CropSounds.SlapPrefab;
        if (entries == null || (whoosh == null && slap == null))
        {
            if (RuleLog.IsOn())
            {
                RuleLog.Every("SlapOncePerSwingPatch.Prefix:none", RuleLog.HotSeconds,
                    $"SlapOncePerSwingPatch.Prefix: nothing to do (entries={entries != null}, " +
                    $"whoosh={whoosh != null}, slap={slap != null})");
            }

            return;
        }

        // The game comes here for every effect it creates: a plain loop makes no garbage.
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && entries[i].m_prefab != null)
            {
                Check(entries[i], whoosh, slap);
            }
        }
    }

    private static void Check(EffectList.EffectData entry, GameObject whoosh, GameObject slap)
    {
        if (entry.m_prefab == whoosh)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"[sound] frame {Time.frameCount}: whoosh requested by an effect list " +
                               $"(enabled={entry.m_enabled}).");
            }

            return;
        }

        if (entry.m_prefab != slap)
        {
            if (RuleLog.IsOn())
            {
                ModLog.Every("SlapOncePerSwingPatch.Check:other", RuleLog.HotSeconds,
                    $"SlapOncePerSwingPatch.Check: not one of the crop sounds (prefab={entry.m_prefab})");
            }

            return;
        }

        float now = Time.time;
        bool duplicate = now >= _lastSlapTime && now - _lastSlapTime < SameSwingSeconds;
        entry.m_enabled = !duplicate; // EffectList.Create skips disabled entries
        if (!duplicate)
        {
            _lastSlapTime = now;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(duplicate
                ? $"[sound] frame {Time.frameCount}: duplicate slap in the same swing suppressed."
                : $"[sound] frame {Time.frameCount}: slap requested by an effect list.");
        }
    }
}
