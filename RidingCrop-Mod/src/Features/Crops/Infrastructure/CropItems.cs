// CropItems.cs - Makes the seven crops: a COPY of the vanilla Club for each tier (same animations and base

using System;
using System.Collections.Generic;
using System.Linq;
using KydlCore.Common;
using KydlCore.Features.Items.Contracts;
using RidingCrop.Configuration;
using RidingCrop.Core;
using UnityEngine;

namespace RidingCrop;

/// <summary>
///     Makes the seven crops: a COPY of the vanilla Club for each tier (same animations and base stats), with the
///     Club's mesh swapped for ours, a material from Valheim's item shader plus the tier's colour texture, the tier's
///     stats (<see cref="CropBalance" /> ), its recipe, a bleed effect, the sounds and an inventory icon rendered at
///     runtime.
/// </summary>
internal static class CropItems
{
    private static bool _done;

    /// <summary>The registered items (for the test hooks).</summary>
    internal static List<GameObject> Items { get; } = new();

    /// <summary>Adds every crop. Runs once, when the vanilla prefabs exist.</summary>
    internal static void AddAll()
    {
        if (_done)
        {
            ModLog.Verbose($"CropItems.AddAll: already done, nothing to repeat - items={Items.Count}");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropItems.AddAll: returns because the crops were already added (done={_done}, " +
                    $"items={Items.Count}) (line 43)");
            }

            return;
        }

        _done = true;

        for (int i = 0; i < CropTable.All.Length; i++)
        {
            try
            {
                AddTier(CropTable.All[i], i);
            }
            catch (Exception ex)
            {
                ModLog.Error("CropItems: could not add '" + CropTable.All[i].PrefabName + "': " + ex);
            }
        }

        // the recipe settings were bound after the plugin's own registration: their texts join the translation table
        int texts = KyConfigText.Register(Plugin.Instance.Config);
        ModLog.Verbose("CropItems.AddAll: " + texts + " config text(s) registered");

        // Now (after every icon was rendered un-rotated) turn the models into their hand pose.
        CropVisuals.ApplyAlignment();

        if (Items.Count < CropTable.All.Length)
        {
            ModLog.Error("CropItems: Riding Crop family INCOMPLETE: only " + Items.Count + " of " +
                         CropTable.All.Length + " item(s) registered. See the errors above.");
        }
        else
        {
            ModLog.Info("CropItems: Riding Crop family registered: " + Items.Count + " of " + CropTable.All.Length +
                        " item(s).");
        }
    }

    private static string StationName(CropStation station)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropItems.StationName(station={station})");
        }

        switch (station)
        {
            case CropStation.Forge:
            {
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropItems.StationName: returns \"forge\" (line 96) - inputs (station={station})");
                }

                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropItems.StationName: returns \"forge\" (line 99) - inputs (station={station})");
                }

                return "forge";
            }
            case CropStation.BlackForge:
            {
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropItems.StationName: returns \"blackforge\" (line 106) - inputs (station={station})");
                }

                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropItems.StationName: returns \"blackforge\" (line 109) - inputs (station={station})");
                }

                return "blackforge";
            }
            default:
            {
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropItems.StationName: returns \"piece_workbench\" (line 116) - inputs (station={station})");
                }

                if (RuleLog.IsOn())
                {
                    ModLog.Verbose(
                        $"CropItems.StationName: returns \"piece_workbench\" (line 119) - inputs " +
                        $"(station={station})");
                }

                return "piece_workbench";
            }
        }
    }

    private static void AddTier(CropDef tier, int index)
    {
        // No silent fallback to another tier's texture: that is how crops ended up looking identical before.
        if (!CropAssets.Albedos.ContainsKey(tier.AlbedoName))
        {
            ModLog.Error("CropItems: skipping '" + tier.PrefabName + "' (tier " + index + "): texture '" +
                         tier.AlbedoName + "' is not in the asset bundle.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropItems.AddTier: returns (line 131) - inputs (tier={tier}, index={index})");
            }

            return;
        }

        KyResource[] requirements = tier.Ingredients
            .Select(i => new KyResource(i.Item, i.Amount) { AmountPerLevel = i.UpgradeAmount }).ToArray();
        var recipe = new KyRecipe
        {
            CraftingStation = StationName(tier.Station),
            MinStationLevel = tier.StationLevel,
            Amount = 1,
            Resources = requirements
        };

        GameObject prefab = KyPrefabs.Clone(tier.PrefabName, CropTable.VanillaBasePrefab);
        ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
        if (drop == null)
        {
            ModLog.Error("CropItems: could not clone vanilla prefab '" + CropTable.VanillaBasePrefab + "' (prefab=" +
                         (prefab != null) + "). '" + tier.PrefabName + "' not added.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"CropItems.AddTier: returns (line 148) - inputs (tier={tier}, index={index})");
            }

            return;
        }

        CropVisuals.Apply(prefab, tier);
        ModLog.Verbose("CropItems: '" + tier.PrefabName + "': station " + tier.Station + " level " + tier.StationLevel +
                       " (quality 1), ingredients: "
                       + string.Join(", ",
                           requirements.Select(r => r.Amount + " " + r.Item + " (+" + r.AmountPerLevel + "/upgrade)")
                               .ToArray()));

        ItemDrop.ItemData.SharedData shared = drop.m_itemData.m_shared;
        shared.m_name = tier.DisplayName;
        shared.m_description = tier.Description;
        drop.m_itemData.m_dropPrefab = prefab;

        // All crops train (and are boosted by) the same "RidingCrop" skill instead of the Club's skill.
        if (CropSkill.Type != Skills.SkillType.None)
        {
            shared.m_skillType = CropSkill.Type;
        }

        SE_RidingCropBleed bleed = CropStats.Apply(shared, tier, index);
        CropSounds.Apply(shared);

        ApplyIcon(shared, bleed, tier);

        KyPrefabs.Add(prefab);
        var contribution = new KyContribution
        {
            Id = "ridingcrop:" + tier.PrefabName.ToLowerInvariant(),
            ModGuid = Plugin.ModGuid,
            DisplayName = tier.DisplayName,
            Prefab = prefab,
            Kind = KyKind.Item,
            Recipe = recipe,
            RegisterInGame = true,
            Tags = new[] { "RidingCrop", "weapon" }
        };
        // KydlCore 1.3.0: station, level, amount and ingredients are settings the server (admin) decides; the table's
        // values are their defaults
        bool recipeBound = KyRecipeConfig.Bind(Plugin.Instance.Config, ModSync.Sync, contribution,
            "Recipe - " + tier.DisplayName);
        ModLog.Verbose("CropItems.AddTier: recipe of " + tier.PrefabName + " is a setting: " + recipeBound);
        KyResult result = KyItems.Contribute(contribution);
        if (!result.Accepted)
        {
            ModLog.Error("CropItems: KY-Items refused '" + tier.PrefabName + "': " + result.Reason);
            return;
        }

        Items.Add(prefab);
        ModLog.Verbose("CropItems: '" + tier.DisplayName + "' (" + tier.PrefabName + ") registered as tier " + index);
    }

    // Inventory icon: a static sprite from the asset bundle (exported in Unity: the crop upright, tilted 45 degrees to
    // the right, in this tier's colour). Nothing is rendered at runtime (user, 2026-11-30). If the sprite is missing
    // the item still works, it just keeps the Club's icon.
    private static void ApplyIcon(ItemDrop.ItemData.SharedData shared, SE_RidingCropBleed bleed, CropDef tier)
    {
        string iconName = tier.AlbedoName.Replace("Albedo", "Icon");
        Sprite icon;
        if (!CropAssets.Icons.TryGetValue(iconName, out icon) || icon == null)
        {
            ModLog.Warn("CropItems: icon '" + iconName + "' is not in the asset bundle; '" + tier.PrefabName +
                        "' keeps the Club's icon (rebuild the bundle in Unity: Valheim > Export RidingCrop icons, " +
                        "then Build Riding Crop Bundle).");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropItems.ApplyIcon: returns (line 208) - inputs (shared={shared}, bleed={bleed}, " +
                    $"tier={tier})");
            }

            return;
        }

        shared.m_icons = new[] { icon };
        if (bleed != null)
        {
            bleed.m_icon = icon; // shown in the status list of a bleeding player (PvP)
        }

        // No separate skill icon exists, so the skill uses the first crop's inventory icon. The game reads the icon
        // when it creates the player's Skills object, which happens after this point.
        CropSkill.SetIcon(icon);
        ModLog.Verbose("CropItems: '" + tier.PrefabName + "' icon " + icon.name + " from the bundle");
    }
}
