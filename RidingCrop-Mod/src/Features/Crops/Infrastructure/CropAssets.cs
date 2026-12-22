// CropAssets.cs - The mod's AssetBundle (mesh, one colour texture per crop, normal / metal maps, the two sou

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using KydlCore.Common;
using RidingCrop.Core;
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
        AssetBundle bundle = OpenBundle();
        if (bundle == null)
        {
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

    // 1) embedded in the DLL (Kydl.Mod.targets embeds Assets\<bundle>; read fully into memory), 2) the file next to the
    // DLL.
    private static AssetBundle OpenBundle()
    {
        Assembly asm = typeof(CropAssets).Assembly;
        AssetBundle bundle = OpenEmbedded(asm) ?? OpenFromDisk(asm);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropAssets.OpenBundle: returns {(bundle != null ? "a bundle" : "null")}");
        }

        return bundle;
    }

    private static AssetBundle OpenEmbedded(Assembly asm)
    {
        foreach (string res in asm.GetManifestResourceNames()
                     .Where(r => r == BundleName || r.EndsWith("." + BundleName, StringComparison.Ordinal)))
        {
            using Stream s = asm.GetManifestResourceStream(res);
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            var b = AssetBundle.LoadFromMemory(ms.ToArray());
            if (b != null)
            {
                ModLog.Verbose("CropAssets: bundle '" + BundleName + "' loaded from the DLL (" +
                               b.GetAllAssetNames().Length + " asset(s))");
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"CropAssets.OpenEmbedded: returns the bundle of {res}");
                }

                return b;
            }

            ModLog.Warn("CropAssets: the embedded bundle '" + res + "' could not be loaded");
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropAssets.OpenEmbedded: returns null, no usable embedded bundle named {BundleName}");
        }

        return null;
    }

    private static AssetBundle OpenFromDisk(Assembly asm)
    {
        string path = Path.Combine(Path.GetDirectoryName(asm.Location) ?? string.Empty, BundleName);
        if (!File.Exists(path))
        {
            ModLog.Error("CropAssets: asset bundle not found (not embedded, not at " + path +
                         "). The crops are NOT added.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose("CropAssets.OpenFromDisk: returns null, no file at " + path);
            }

            return null;
        }

        var fromFile = AssetBundle.LoadFromFile(path);
        if (fromFile == null)
        {
            ModLog.Error("CropAssets: Unity could not load the asset bundle " + path +
                         ". Most common cause: it was built with a different Unity version than Valheim uses.");
        }
        else
        {
            ModLog.Verbose("CropAssets: bundle loaded from " + path);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CropAssets.OpenFromDisk: returns {(fromFile != null ? "the bundle" : "null")}");
        }

        return fromFile;
    }
}
