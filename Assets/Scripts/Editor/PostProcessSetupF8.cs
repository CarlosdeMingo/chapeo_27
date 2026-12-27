// Descripción: herramienta de editor que aplica el posprocesado de URP (color, bloom, viñeta, oclusión ambiental)
//              y sombras suaves a las escenas Game y MainMenu.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Menú Chapas › Aplicar posprocesado (F8). Todo el aspecto final se guarda en assets
/// (diseño orientado a datos): dos perfiles de Volume, uno para la partida y otro para el menú,
/// que se pueden retocar en el Inspector sin tocar código. La herramienta se puede repetir:
/// rehace los perfiles y los Volume de las escenas.
/// </summary>
public static class PostProcessSetupF8
{
    private const string PipelinePath = "Assets/Settings/UniversalRP.asset";
    private const string RendererPath = "Assets/Settings/UniversalRenderer.asset";
    private const string PostProcessDataPath = "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";
    private const string VolumesFolder = "Assets/Settings/Volumes";
    private const string GameProfilePath = VolumesFolder + "/PostProcess_Game.asset";
    private const string MenuProfilePath = VolumesFolder + "/PostProcess_Menu.asset";
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string VolumeObjectName = "PostProcessVolume";

    /// <summary>
    /// Configura sombras, oclusión ambiental y perfiles de posprocesado, y los aplica a las dos escenas.
    /// </summary>
    [MenuItem("Chapas/Aplicar posprocesado (F8)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[PostProcessSetupF8] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        SetupPipeline();
        SetupRenderer();

        VolumeProfile gameProfile = BuildProfile(GameProfilePath, false);
        VolumeProfile menuProfile = BuildProfile(MenuProfilePath, true);
        AssetDatabase.SaveAssets();

        SetupScene(GameScenePath, gameProfile);
        SetupScene(MenuScenePath, menuProfile); // the menu stays open, so Play starts there

        Debug.Log("[PostProcessSetupF8] Posprocesado aplicado a Game y MainMenu (perfiles en Assets/Settings/Volumes).");
    }

    // ---------- Pipeline and renderer ----------

    /// <summary>Soft, sharper shadows and HDR colour grading in the URP asset.</summary>
    private static void SetupPipeline()
    {
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline == null) { Debug.LogError("[PostProcessSetupF8] No se encuentra " + PipelinePath); return; }

        // Some of these settings are internal in URP, so they are set through the serialized data
        SerializedObject so = new SerializedObject(pipeline);
        so.FindProperty("m_SoftShadowsSupported").boolValue = true;
        so.FindProperty("m_SoftShadowQuality").intValue = 3;            // High
        so.FindProperty("m_MainLightShadowmapResolution").intValue = 4096;
        so.FindProperty("m_ShadowDistance").floatValue = 40f;          // the whole stadium, no more: sharper shadows
        so.FindProperty("m_ShadowCascadeCount").intValue = 2;
        so.FindProperty("m_ColorGradingMode").intValue = 1;            // High Dynamic Range
        so.FindProperty("m_SupportsHDR").boolValue = true;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(pipeline);
    }

    /// <summary>Post-processing data and Screen Space Ambient Occlusion (soft contact shadows) in the 3D renderer.</summary>
    private static void SetupRenderer()
    {
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
        if (renderer == null) { Debug.LogError("[PostProcessSetupF8] No se encuentra " + RendererPath); return; }

        // A renderer created from code has no post-processing data: without it, no effect is drawn
        if (renderer.postProcessData == null)
        {
            renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(PostProcessDataPath);
        }

        ScreenSpaceAmbientOcclusion ssao = null;
        foreach (ScriptableRendererFeature feature in renderer.rendererFeatures)
        {
            if (feature is ScreenSpaceAmbientOcclusion existing) ssao = existing;
        }
        if (ssao == null)
        {
            ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
            ssao.name = "ScreenSpaceAmbientOcclusion";
            AssetDatabase.AddObjectToAsset(ssao, renderer);
            renderer.rendererFeatures.Add(ssao);

            // The renderer keeps a list with the file id of each feature
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ssao, out string _, out long localId);
            SerializedObject rendererSo = new SerializedObject(renderer);
            SerializedProperty map = rendererSo.FindProperty("m_RendererFeatureMap");
            map.arraySize++;
            map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
            rendererSo.ApplyModifiedProperties();
        }

        // Gentle AO sized for this game: a chapa is 0.6 units wide
        SerializedObject ssaoSo = new SerializedObject(ssao);
        ssaoSo.FindProperty("m_Settings.Intensity").floatValue = 0.9f;
        ssaoSo.FindProperty("m_Settings.Radius").floatValue = 0.3f;
        ssaoSo.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.2f;
        ssaoSo.FindProperty("m_Settings.Falloff").floatValue = 100f;
        ssaoSo.ApplyModifiedProperties();
        ssao.SetActive(true);

        EditorUtility.SetDirty(ssao);
        EditorUtility.SetDirty(renderer);
    }

    // ---------- Volume profiles ----------

    /// <summary>
    /// Crea (o rehace) un perfil de posprocesado. El del menú añade más viñeta y desenfoca un poco
    /// el fondo, para que parezca una maqueta y el título destaque.
    /// </summary>
    private static VolumeProfile BuildProfile(string path, bool forMenu)
    {
        if (!AssetDatabase.IsValidFolder(VolumesFolder)) AssetDatabase.CreateFolder("Assets/Settings", "Volumes");

        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }

        // Start from an empty profile so the tool can be run again
        foreach (VolumeComponent old in profile.components) Object.DestroyImmediate(old, true);
        profile.components.Clear();

        // No tone mapping on purpose: the pack's flat cartoon colours already look right, and a tone
        // mapper turns the white lines grey. Colour is adjusted directly instead.
        ColorAdjustments color = AddComponent<ColorAdjustments>(profile);
        color.postExposure.Override(0f);
        color.contrast.Override(10f);
        color.saturation.Override(4f);

        // Bloom: glow on the brightest parts (white lines, lights, scoreboard)
        Bloom bloom = AddComponent<Bloom>(profile);
        bloom.threshold.Override(1f);
        bloom.intensity.Override(forMenu ? 0.6f : 0.35f);
        bloom.scatter.Override(0.7f);
        bloom.tint.Override(new Color(1f, 0.95f, 0.88f));
        bloom.highQualityFiltering.Override(true);

        // Vignette: darker edges to frame the pitch
        Vignette vignette = AddComponent<Vignette>(profile);
        vignette.color.Override(new Color(0.02f, 0.04f, 0.12f));
        vignette.intensity.Override(forMenu ? 0.34f : 0.2f);
        vignette.smoothness.Override(0.5f);

        if (forMenu)
        {
            // Miniature look: what is far from the camera (stand, sky) is slightly blurred
            DepthOfField depthOfField = AddComponent<DepthOfField>(profile);
            depthOfField.mode.Override(DepthOfFieldMode.Gaussian);
            depthOfField.gaussianStart.Override(30f);
            depthOfField.gaussianEnd.Override(70f);
            depthOfField.gaussianMaxRadius.Override(0.6f);
            depthOfField.highQualitySampling.Override(true);
        }

        EditorUtility.SetDirty(profile);
        return profile;
    }

    /// <summary>Adds an override to the profile and stores it inside the profile asset.</summary>
    private static T AddComponent<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T component = profile.Add<T>(false);
        component.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    // ---------- Scenes ----------

    private static void SetupScene(string scenePath, VolumeProfile profile)
    {
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // Global volume with the profile
        GameObject old = GameObject.Find(VolumeObjectName);
        if (old != null) Object.DestroyImmediate(old);
        GameObject volumeGo = new GameObject(VolumeObjectName);
        Volume volume = volumeGo.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        // The camera has to ask for post-processing
        Camera cam = Camera.main;
        if (cam != null)
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            EditorUtility.SetDirty(data);
        }

        // Soft shadows, a bit stronger now that the AO softens the contact areas
        GameObject sun = GameObject.Find("Sun");
        Light light = sun != null ? sun.GetComponent<Light>() : null;
        if (light != null)
        {
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.65f;
            light.shadowNormalBias = 0.4f;
            EditorUtility.SetDirty(light);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }
}
