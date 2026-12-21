// CropVisuals.cs - Gives each crop its own mesh, material and hand pose

using System.Collections.Generic;
using KydlCore.Common;
using RidingCrop.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RidingCrop;

/// <summary>
///     Swaps the Club's mesh of each cloned crop for ours, builds its material from the vanilla item shader plus the
///     tier's colour texture, and turns the models into their hand pose.
/// </summary>
internal static class CropVisuals
{
    // Hand alignment: fixed values. Rotation is in degrees around the crop model's own axes; GripOffset is in metres
    // from the model's original grip point toward the tip; Scale 1 = as modelled (1 metre long).
    private const float RotationX = 270f;
    private const float RotationY = 180f;
    private const float RotationZ = 0f;
    private const float GripOffset = 0.18f;
    private const float ModelScale = 1f;

    // The visual objects we created; we rotate THESE (not Valheim's "attach" node, which the game resets on equip).
    private static readonly List<Transform> Visuals = new();

    internal static void Apply(GameObject prefab, CropDef tier)
    {
        MeshFilter[] filters = prefab.GetComponentsInChildren<MeshFilter>(true);
        MeshRenderer[] renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
        if (filters.Length == 0 || renderers.Length == 0)
        {
            ModLog.Error("CropItems: the cloned prefab for '" + tier.PrefabName +
                         "' has no MeshFilter/MeshRenderer to swap.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropVisuals.Apply: returns (line 328) - inputs (prefab={prefab}, tier={tier})");
            }

            return;
        }

        Texture2D albedo;
        if (!CropAssets.Albedos.TryGetValue(tier.AlbedoName, out albedo))
        {
            ModLog.Error("CropItems: texture '" + tier.AlbedoName + "' for '" + tier.PrefabName +
                         "' is missing; visuals not applied.");
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropVisuals.Apply: returns (line 336) - inputs (prefab={prefab}, tier={tier})");
            }

            return;
        }

        // Build our material from the vanilla one, so it keeps Valheim's own item shader (a plain Unity 'Standard'
        // shader would usually render pink in Valheim).
        var material = new Material(renderers[0].sharedMaterial) { name = "RidingCropMaterial_" + tier.PrefabName };
        material.mainTexture = albedo;
        // Assigning a texture is not enough: the Standard-style shader only samples these maps when its keyword is on.
        SetTexture(material, "_BumpMap", CropAssets.Normal, "_NORMALMAP");
        SetTexture(material, "_MetallicGlossMap", CropAssets.MetalGloss, "_METALLICGLOSSMAP");

        foreach (MeshFilter filter in filters)
        {
            MeshRenderer oldRenderer = filter.GetComponent<MeshRenderer>();

            // Put our mesh on a new CHILD object. Valheim resets the rotation of the "attach" node when the item is
            // equipped, so rotating the child is the reliable way to align the crop in the hand.
            var visual = new GameObject("RidingCropVisual");
            visual.layer = filter.gameObject.layer;
            visual.transform.SetParent(filter.transform, false);
            visual.AddComponent<MeshFilter>().sharedMesh = CropAssets.Mesh;
            MeshRenderer newRenderer = visual.AddComponent<MeshRenderer>();
            newRenderer.sharedMaterials = new[] { material };
            if (oldRenderer != null)
            {
                newRenderer.shadowCastingMode = oldRenderer.shadowCastingMode;
                newRenderer.receiveShadows = oldRenderer.receiveShadows;
                Object.DestroyImmediate(oldRenderer);
            }

            Object.DestroyImmediate(filter);
            Visuals.Add(visual.transform);
        }

        ModLog.Verbose("CropItems: '" + tier.PrefabName + "': swapped " + filters.Length + " mesh(es), texture '" +
                       albedo.name + "'. Shader in use: " + material.shader.name);
    }

    internal static void ApplyAlignment()
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"CropVisuals.ApplyAlignment: {Visuals.Count} visual(s), " +
                $"rotation=({RotationX}, {RotationY}, {RotationZ}) degrees, grip offset={GripOffset} m, " +
                $"scale={ModelScale}");
        }

        var rotation = Quaternion.Euler(RotationX, RotationY, RotationZ);
        foreach (Transform t in Visuals)
        {
            if (t == null)
            {
                continue;
            }

            t.localRotation = rotation;
            t.localScale = Vector3.one * ModelScale;
            // Slide the model along its own long axis (Y) so the hand ends up further up the handle.
            t.localPosition = rotation * new Vector3(0f, -GripOffset * ModelScale, 0f);
        }
    }

    // Assigns a texture to a material slot and switches the matching shader keyword on (or off when there is no
    // texture). The material is a copy of the Club's, so with no texture of our own we clear the slot: the Club's map
    // would otherwise stay and be drawn over our mesh, whose UVs are different.
    private static void SetTexture(Material material, string property, Texture2D texture, string keyword)
    {
        if (!material.HasProperty(property))
        {
            ModLog.Warn("CropItems: shader '" + material.shader.name + "' has no '" + property + "' slot; skipped.");
            return;
        }

        if (texture == null)
        {
            material.SetTexture(property, null);
            material.DisableKeyword(keyword);
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropVisuals.SetTexture: returns (line 418) - inputs (material={material}, " +
                    $"property={property}, texture={texture}, keyword={keyword})");
            }

            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"CropVisuals.SetTexture: returns (line 422) - inputs (material={material}, " +
                    $"property={property}, texture={texture}, keyword={keyword})");
            }

            return;
        }

        material.SetTexture(property, texture);
        material.EnableKeyword(keyword);
    }
}
