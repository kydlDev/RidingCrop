// CropStats.cs - Damage, durability, block values and the bleed effect of each crop

using System;
using KydlCore.Common;
using RidingCrop.Core;
using UnityEngine;

namespace RidingCrop;

/// <summary>
///     Writes the balance ladder (<see cref="CropBalance" />) into a crop's item data and creates its bleed effect.
/// </summary>
internal static class CropStats
{
    // Every crop deals ONLY blunt damage + a bleed (see CropBalance for the ladder). Valheim has no bleed damage type,
    // so the bleed is a custom status effect (SE_RidingCropBleed) that the game applies to whatever the crop hits
    // (SharedData.m_attackStatusEffect). Each tier needs its own effect because the damage per second differs.
    internal static SE_RidingCropBleed Apply(ItemDrop.ItemData.SharedData shared, CropDef tier, int index)
    {
        float blunt = CropBalance.Blunt(index);
        float bleedPerSecond = CropBalance.BleedPerSecond(index);
        float maxDurability = CropBalance.Durability(index);

        float clubBlunt = shared.m_damages.m_blunt;
        shared.m_damages = new HitData.DamageTypes { m_blunt = blunt }; // blunt only: drops anything else the Club had
        shared.m_damagesPerLevel = new HitData.DamageTypes { m_blunt = CropBalance.BluntPerLevel };
        shared.m_maxQuality = CropBalance.MaxQuality;

        float clubDurability = shared.m_maxDurability;
        shared.m_maxDurability = maxDurability;
        shared.m_durabilityPerLevel = CropBalance.DurabilityPerLevel;

        // Combat stats. No secondary attack: an Attack with no animation counts as "none".
        shared.m_secondaryAttack = new Attack();
        shared.m_attack.m_attackStamina = CropBalance.Stamina(index);
        shared.m_attack.m_staggerMultiplier = CropBalance.StaggerMultiplier(index); // stagger damage = blunt x this
        shared.m_attack.m_lastChainDamageMultiplier = CropBalance.LastChainDamageMultiplier;
        shared.m_attackForce = CropBalance.Knockback(index);
        shared.m_blockPower = CropBalance.BlockArmor(index);
        shared.m_timedBlockBonus = CropBalance.ParryBonus;
        shared.m_deflectionForce = CropBalance.BlockForce(index);

        SE_RidingCropBleed bleed = null;
        if (bleedPerSecond > 0f)
        {
            bleed = CreateBleed(tier, bleedPerSecond);
            if (bleed != null)
            {
                shared.m_attackStatusEffect = bleed;
                shared.m_attackStatusEffectChance = 1f; // every hit makes the target bleed
            }
        }

        ModLog.Verbose("CropStats: '" + tier.PrefabName + "': blunt " + blunt.ToString("0.#") + " (Club " +
                       clubBlunt.ToString("0.#") + "), bleed "
                       + bleedPerSecond.ToString("0.#") + "/s for " + CropBalance.BleedDurationSeconds.ToString("0.#") +
                       "s, +" + CropBalance.BluntPerLevel.ToString("0.#")
                       + " blunt per upgrade level (max quality " + CropBalance.MaxQuality + ": " +
                       CropBalance.BluntAtQuality(index, CropBalance.MaxQuality).ToString("0.#")
                       + "), stagger " + CropBalance.Stagger(index).ToString("0.#") + ", knockback " +
                       CropBalance.Knockback(index).ToString("0.#")
                       + ", stamina " + CropBalance.Stamina(index).ToString("0.#") + ", block armor " +
                       CropBalance.BlockArmor(index).ToString("0.#")
                       + ", durability " + maxDurability.ToString("0.#") + " (Club " + clubDurability.ToString("0.#") +
                       ")");
        SE_RidingCropBleed applyBalance = bleed;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropStats.Apply: returns {applyBalance} (line 278)");
        }

        SE_RidingCropBleed applyBalanceResult = applyBalance;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropStats.Apply: returns {applyBalanceResult} (line 281)");
        }

        return applyBalanceResult;
    }

    private static SE_RidingCropBleed CreateBleed(CropDef tier, float damagePerSecond)
    {
        try
        {
            SE_RidingCropBleed bleed = ScriptableObject.CreateInstance<SE_RidingCropBleed>();
            bleed.name = "SE_" + tier.PrefabName + "_Bleed"; // the name becomes the effect's id (hash): must be unique
            bleed.Configure(damagePerSecond, CropBalance.BleedDurationSeconds);
            bleed.m_name = Loc.Token("ridingcrop_status_bleeding");
            bleed.m_tooltip = Loc.T("ridingcrop_status_bleeding_tooltip", damagePerSecond.ToString("0.#"),
                CropBalance.BleedDurationSeconds.ToString("0.#"));
            // The icon is filled in once the crop's inventory icon is applied (see ApplyIcon).
            if (!KyStatusEffects.Add(bleed))
            {
                ModLog.Warn("CropStats: KydlCore did not accept the bleed effect '" + bleed.name + "'; '" +
                            tier.PrefabName + "' will not make targets bleed.");
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropStats.CreateBleed: returns null (line 300) - inputs (tier={tier}, " +
                        $"damagePerSecond={damagePerSecond})");
                }

                return null;
            }

            SE_RidingCropBleed createBleed = bleed;
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropStats.CreateBleed: returns {createBleed} (line 307)");
            }

            SE_RidingCropBleed createBleedResult = createBleed;
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropStats.CreateBleed: returns {createBleedResult} (line 310)");
            }

            return createBleedResult;
        }
        catch (Exception ex)
        {
            ModLog.Error("CropStats: could not create the bleed effect for '" + tier.PrefabName + "': " + ex);
            return null;
        }
    }
}
