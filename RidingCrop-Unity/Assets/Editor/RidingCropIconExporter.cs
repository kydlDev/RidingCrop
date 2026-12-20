// Renders the 7 inventory icons (one per crop colour) from the mesh and the per-crop albedo texture into
// Assets/RidingCrop/Icons/crop_Icon[_V<n>].png (transparent, 256x256, Sprite) and puts them in the "ridingcrop"
// AssetBundle. The mod loads them; it does not render icons at runtime (user, 2026-11-30: "there should not be any
// runtime rendering"). Pose as before: the crop upright, tilted 45 degrees to the right.
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RidingCrop.EditorTools
{
    public static class RidingCropIconExporter
    {
        const string Dir = "Assets/RidingCrop";
        const string OutDir = Dir + "/Icons";
        const string BundleName = "ridingcrop";
        const int Size = 256;
        static readonly string[] Albedos = { "crop_Albedo", "crop_Albedo_V1", "crop_Albedo_V2", "crop_Albedo_V3", "cr" +
            "op_Albedo_V4", "crop_Albedo_V5", "crop_Albedo_V6" };

        public static string IconName(string albedo) { return albedo.Replace("Albedo", "Icon"); }

        [MenuItem("Valheim/Export RidingCrop icons")]
        public static void Export()
        {
            if (!Directory.Exists(OutDir)) Directory.CreateDirectory(OutDir);
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "/RidingCrop.fbx");
            var mf = fbx != null ? fbx.GetComponentInChildren<MeshFilter>(true) : null;
            var mesh = mf != null ? mf.sharedMesh : AssetDatabase.LoadAssetAtPath<Mesh>(Dir + "/RidingCropMesh.asset");
            if (mesh == null) { Debug.LogError("[RidingCropIconExporter] no mesh"); return; }
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "/crop_Normal.png");
            int done = 0;
            foreach (var a in Albedos)
            {
                var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "/" + a + ".png");
                if (albedo == null) { Debug.LogError("[RidingCropIconExporter] missing " + a); continue; }
                if (RenderOne(mesh, albedo, normal, OutDir + "/" + IconName(a) + ".png")) done++;
            }
            AssetDatabase.Refresh();
            foreach (var a in Albedos)
            {
                var ti = AssetImporter.GetAtPath(OutDir + "/" + IconName(a) + ".png") as TextureImporter;
                if (ti == null) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.sRGBTexture = true;
                ti.maxTextureSize = 256;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.assetBundleName = BundleName;
                ti.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[RidingCropIconExporter] " + done + " of " + Albedos.Length + " icons written " +
                "to " + OutDir + " (bundle '" + BundleName + "')");
        }

        static bool RenderOne(Mesh mesh, Texture2D albedo, Texture2D normal, string path)
        {
            var root = new GameObject("IconRig");
            try
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.mainTexture = albedo;
                mat.SetFloat("_Glossiness", 0.3f);
                if (normal != null) { mat.SetTexture("_BumpMap", normal); mat.EnableKeyword("_NORMALMAP"); }
                var model = new GameObject("Model", typeof(MeshFilter), typeof(MeshRenderer));
                model.transform.SetParent(root.transform, false);
                model.GetComponent<MeshFilter>().sharedMesh = mesh;
                model.GetComponent<MeshRenderer>().sharedMaterial = mat;
                model.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

                var b = model.GetComponent<MeshRenderer>().bounds;
                var camGo = new GameObject("Cam", typeof(Camera));
                camGo.transform.SetParent(root.transform, false);
                var cam = camGo.GetComponent<Camera>();
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                cam.orthographicSize = Mathf.Max(b.extents.x, b.extents.y) * 1.08f;
                camGo.transform.position = b.center + new Vector3(0f, 0f, 5f);
                camGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                cam.nearClipPlane = 0.1f; cam.farClipPlane = 20f;

                var lg = new GameObject("Light", typeof(Light));
                lg.transform.SetParent(root.transform, false);
                lg.transform.rotation = Quaternion.Euler(35f, 150f, 0f);
                var light = lg.GetComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                light.shadows = LightShadows.None;

                var oldMode = RenderSettings.ambientMode; var oldAmb = RenderSettings.ambientLight;
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);
                var rt = RenderTexture.GetTemporary(Size, Size, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt; cam.Render();
                var prev = RenderTexture.active; RenderTexture.active = rt;
                var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0); tex.Apply();
                RenderTexture.active = prev; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
                RenderSettings.ambientMode = oldMode; RenderSettings.ambientLight = oldAmb;
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(mat);
                return true;
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
