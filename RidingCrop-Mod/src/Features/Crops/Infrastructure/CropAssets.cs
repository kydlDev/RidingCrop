// CropAssets.cs - The mod's AssetBundle (mesh, one colour texture per crop, normal / metal maps, the two sou

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using KydlCore.Common;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RidingCrop;

/// <summary>
///     The mod's AssetBundle (mesh, one colour texture per crop, normal / metal maps, the two sounds) read into memory.
/// </summary>
internal static class CropAssets
{
    /// <summary>Bundle name: must match the name made in Unity (lower case).</summary>
    internal const string BundleName = "ridingcrop";

    // Clip names are matched by "contains" (case-insensitive) against the audio clips found in the bundle.
    private const string WhooshClipKey = "whoosh";
    private const string SlapClipKey = "slap";

    internal static Mesh Mesh { get; private set; }

    internal static Texture2D Normal { get; private set; }

    internal static Texture2D MetalGloss { get; private set; }

    internal static AudioClip WhooshClip { get; private set; }

    internal static AudioClip SlapClip { get; private set; }

    /// <summary>Colour textures by name.</summary>
    internal static Dictionary<string, Texture2D> Albedos { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    ///     Inventory icons by name (crop_Icon, crop_Icon_V1 ...): static sprites exported from Unity, nothing is
    ///     rendered at runtime.
    /// </summary>
    internal static Dictionary<string, Sprite> Icons { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the bundle was read and holds at least a mesh and one colour texture.</summary>
    internal static bool Loaded => Mesh != null && Albedos.Count > 0;

    /// <summary>
    ///     Reads the bundle (embedded in the DLL, else the file next to it) and keeps the assets we need.
    /// </summary>
    /// <returns>True when the mesh and at least one colour texture were found.</returns>
    internal static bool Load()
    {
        AssetBundle bundle = KyBundles.Load(BundleName);
        if (bundle == null)
        {
            ModLog.Error($"CropAssets: the asset bundle '{BundleName}' could not be loaded. The crops are NOT added.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropAssets.Load: false - the asset bundle could not be opened (bundle={bundle != null})");
            }

            return false;
        }

        try
        {
            ReadAssets(bundle);
        }
        catch (Exception ex)
        {
            ModLog.Error("CropAssets: exception while reading the asset bundle: " + ex);
        }
        finally
        {
            // false = keep the assets we already loaded, just release the bundle file.
            bundle.Unload(false);
        }

        ReportContents();
        bool loaded = Loaded;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropAssets.Load: returns {loaded}");
        }

        return loaded;
    }

    private static bool NameHas(Object asset, string key)
    {
        bool has = asset.name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0;
        if (RuleLog.IsOn())
        {
            ModLog.Every("CropAssets.NameHas", RuleLog.HotSeconds,
                $"CropAssets.NameHas: {asset.name} has {key} = {has}");
        }

        return has;
    }

    private static void ReadAssets(AssetBundle bundle)
    {
        Mesh = bundle.LoadAllAssets<Mesh>().FirstOrDefault();
        Texture2D[] textures = bundle.LoadAllAssets<Texture2D>();
        foreach (Texture2D t in textures.Where(t => NameHas(t, "Albedo")))
        {
            Albedos[t.name] = t;
        }

        foreach (Sprite sp in bundle.LoadAllAssets<Sprite>())
        {
            Icons[sp.name] = sp;
        }

        Normal = textures.FirstOrDefault(t => NameHas(t, "Normal"));
        MetalGloss = textures.FirstOrDefault(t => NameHas(t, "MetalGloss"));
        AudioClip[] clips = bundle.LoadAllAssets<AudioClip>();
        WhooshClip = clips.FirstOrDefault(c => NameHas(c, WhooshClipKey));
        SlapClip = clips.FirstOrDefault(c => NameHas(c, SlapClipKey));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropAssets.ReadAssets: {textures.Length} texture(s), {clips.Length} clip(s)");
        }
    }

    private static string NameOrMissing(Object asset)
    {
        string shown = asset != null ? asset.name : "MISSING";
        if (RuleLog.IsOn())
        {
            ModLog.Every("CropAssets.NameOrMissing", RuleLog.HotSeconds, $"CropAssets.NameOrMissing: returns {shown}");
        }

        return shown;
    }

    private static void ReportContents()
    {
        ModLog.Verbose("CropAssets: bundle contents -> mesh: " + NameOrMissing(Mesh) + ", albedo textures: " +
                       string.Join(", ", Albedos.Keys.OrderBy(k => k).ToArray()) + ", icons: " +
                       string.Join(", ", Icons.Keys.OrderBy(k => k).ToArray()) + ", normal: " +
                       NameOrMissing(Normal) + ", metal/gloss: " + NameOrMissing(MetalGloss));
        foreach (CropDef crop in CropTable.All.Where(c => !Albedos.ContainsKey(c.AlbedoName)))
        {
            ModLog.Error("CropAssets: texture '" + crop.AlbedoName + "' for '" + crop.PrefabName +
                         "' is MISSING from the bundle (rebuild it in Unity: Valheim > Build Riding Crop Bundle). " +
                         "That crop will NOT be added.");
        }

        ModLog.Verbose("CropAssets: bundle sounds -> whoosh: " + NameOrMissing(WhooshClip) + ", slap: " +
                       NameOrMissing(SlapClip));
        if (WhooshClip == null || SlapClip == null)
        {
            ModLog.Warn(
                $"CropAssets: a sound clip is missing from the bundle (rebuild it in Unity: Valheim > Build Riding " +
                $"Crop Bundle). The crops will work, but without their own sound for the missing clip - " +
                $"whoosh={WhooshClip != null}, slap={SlapClip != null}");
        }
    }
}
