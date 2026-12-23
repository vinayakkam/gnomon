using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// The Gnomon menu: prepares the project settings and builds the game.
public static class Setup
{
    const string Scene = "Assets/Scenes/Gnomon.unity";

    [MenuItem("Gnomon/Prepare project")]
    public static void Prepare()
    {
        PlayerSettings.companyName = "Gnomon"; PlayerSettings.productName = "Gnomon"; PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = false;
        // Hard pixels: no smoothing, crisp shadows that only cover what the camera sees.
        var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset"); var so = new SerializedObject(rp);
        void Set(string n, float v) { var p = so.FindProperty(n); if (p == null) { Debug.LogWarning("No setting " + n); return; } if (p.propertyType == SerializedPropertyType.Float) p.floatValue = v; else if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v > 0; else p.intValue = (int)v; }
        Set("m_MSAA", 1); Set("m_ShadowDistance", 58); Set("m_ShadowCascadeCount", 3); Set("m_MainLightShadowmapResolution", 4096); Set("m_SoftShadowsSupported", 1); Set("m_SupportsHDR", 1); so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rp);
        // Remove extra effects completely: one that is only switched off is stripped from the build and then crashes it.
        foreach (var path in new[] { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" })
        {
            var data = new SerializedObject(AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path));
            data.FindProperty("m_RendererFeatures").ClearArray(); data.FindProperty("m_RendererFeatureMap").ClearArray(); data.ApplyModifiedPropertiesWithoutUndo();
            foreach (var f in AssetDatabase.LoadAllAssetsAtPath(path).OfType<ScriptableRendererFeature>().ToArray()) Object.DestroyImmediate(f, true);
            EditorUtility.SetDirty(data.targetObject);
        }

        const string look = "Assets/Resources/Look.asset";
        AssetDatabase.DeleteAsset(look);
        {
            var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, look);
            T Add<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); return c; }
            Add<Tonemapping>().mode.value = TonemappingMode.ACES;
            var b = Add<Bloom>(); b.intensity.value = .45f; b.threshold.value = 1.1f; b.scatter.value = .6f;
            var v = Add<Vignette>(); v.intensity.value = .24f; v.color.value = Palette.Void;
            var c2 = Add<ColorAdjustments>(); c2.saturation.value = 4; c2.contrast.value = 6; c2.postExposure.value = .55f;
            EditorUtility.SetDirty(p);
        }
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("Game").AddComponent<Game>(); RenderSettings.skybox = null;
        EditorSceneManager.SaveScene(s, Scene); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) }; AssetDatabase.SaveAssets();
        Debug.Log("GNOMON prepared");
    }

    [MenuItem("Gnomon/Build Windows game")]
    public static void Build() => Make("Build/Gnomon.exe");
    [MenuItem("Gnomon/Build test player")]
    public static void BuildTest() => Make(System.Environment.GetEnvironmentVariable("GNOMON_OUT") ?? "TestBuild/Gnomon.exe", "GNOMON_TEST");

    /// Saves every texture, lit from the side, as one picture in Logs.
    [MenuItem("Gnomon/Save texture sheet")]
    public static void Textures()
    {
        var names = new[] { "grass", "dirt", "rock", "cobble", "stone", "column", "slab", "plaster", "wood", "bark", "roof", "cloth", "leather", "hide", "fur", "metal", "rag", "leaf", "needle", "blades" }; const int S = 256, Cols = 5; int rows = (names.Length + Cols - 1) / Cols; var sheet = new Texture2D(S * Cols, S * rows, TextureFormat.RGB24, false); var L = new Vector3(-.55f, .5f, .67f).normalized;
        for (int k = 0; k < names.Length; k++)
        {
            var (t, b) = Art.Tex(names[k]); bool cut = names[k] is "rag" or "leaf" or "needle" or "blades"; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++)
            {
                var c = t.GetPixel(x * t.width / S, y * t.height / S); var n = b.GetPixel(x * b.width / S, y * b.height / S); float l = cut ? 1 : .35f + 1.05f * Mathf.Max(0, Vector3.Dot(new Vector3(n.r * 2 - 1, n.g * 2 - 1, n.b * 2 - 1), L)); if (cut && c.a < .42f) c = Palette.Ink; else c *= l; sheet.SetPixel(k % Cols * S + x, (rows - 1 - k / Cols) * S + y, c);
            }
        }
        System.IO.File.WriteAllBytes("Logs/textures.png", sheet.EncodeToPNG());
    }

    static void Make(string path, params string[] defines)
    {
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = path, target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, extraScriptingDefines = defines });
        Debug.Log($"GNOMON build {r.summary.result} errors={r.summary.totalErrors} size={r.summary.totalSize}");
        if (r.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Build failed");
    }
}
