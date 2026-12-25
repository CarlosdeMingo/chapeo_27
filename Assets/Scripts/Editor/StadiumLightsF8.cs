// Descripción: herramienta de editor que enciende los focos del estadio (un foco de luz real en cada torre
//              y bombillas que brillan) y pone una luz de atardecer, en las escenas Game y MainMenu.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menú Chapas › Encender focos (F8). Añade una Spot Light a cada Stadium_Light del estadio,
/// orientada hacia su mitad del campo, y da emisión HDR al material de las bombillas para que
/// el bloom del posprocesado las haga brillar. Además baja el sol, la luz ambiente y el cielo (atardecer)
/// para que los focos se noten. Se puede repetir: sustituye los focos anteriores.
/// </summary>
public static class StadiumLightsF8
{
    private const string PipelinePath = "Assets/Settings/UniversalRP.asset";
    private const string LampMaterialPath = "Assets/ThirdParty/Lightning Poly/Football Essentials 3D/Material/ColorsEmm.mat";
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string StadiumName = "Stadium3D";
    private const string TowerName = "Stadium_Light";
    private const string FloodlightsRootName = "Floodlights";

    // Look of the light: warm white, like stadium floodlights in the afternoon
    private static readonly Color LightColor = new Color(1f, 0.96f, 0.88f);
    private const float LightIntensity = 32f;
    private const float LightRange = 30f;
    private const float SpotAngle = 120f;
    private const float InnerSpotAngle = 10f;
    private const float LampGlow = 8f;          // HDR multiplier of the bulbs' emission (bloom starts at 1)
    private const float LampFrontOffset = 0.35f; // the light starts just in front of the bulbs, not inside the model

    // Evening mood: a lower, orange sun and darker ambient light, so the floodlights stand out
    private const float SunIntensity = 0.65f;    // it was 1.1 at midday
    private static readonly Color SunColor = new Color(1f, 0.9f, 0.78f);
    private static readonly Color AmbientColor = new Color(0.42f, 0.45f, 0.56f); // it was (0.62, 0.64, 0.7)
    private static readonly Color SkyColor = new Color(0.2f, 0.33f, 0.56f);      // dusk blue, the camera background

    /// <summary>
    /// Enciende los focos en las dos escenas y activa las sombras de luces adicionales en URP.
    /// </summary>
    [MenuItem("Chapas/Encender focos (F8)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[StadiumLightsF8] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        SetupPipeline();
        SetupLampMaterial();
        SetupScene(GameScenePath);
        SetupScene(MenuScenePath); // the menu stays open, so Play starts there
        AssetDatabase.SaveAssets();

        Debug.Log("[StadiumLightsF8] Focos encendidos en Game y MainMenu.");
    }

    /// <summary>Spot lights only cast shadows if URP supports shadows for additional lights.</summary>
    private static void SetupPipeline()
    {
        var pipeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline == null) return;

        SerializedObject so = new SerializedObject(pipeline);
        so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = true;
        so.FindProperty("m_AdditionalLightsShadowmapResolution").intValue = 4096; // two 2048 shadow maps fit
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(pipeline);
    }

    /// <summary>The bulbs use their own material in the pack: give it a bright HDR emission.</summary>
    private static void SetupLampMaterial()
    {
        Material lamp = AssetDatabase.LoadAssetAtPath<Material>(LampMaterialPath);
        if (lamp == null) { Debug.LogWarning("[StadiumLightsF8] No se encuentra el material de las bombillas."); return; }

        lamp.EnableKeyword("_EMISSION");
        lamp.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        lamp.SetColor("_EmissionColor", LightColor * LampGlow);
        EditorUtility.SetDirty(lamp);
    }

    private static void SetupScene(string scenePath)
    {
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        GameObject stadium = GameObject.Find(StadiumName);
        if (stadium == null) { Debug.LogWarning($"[StadiumLightsF8] No hay {StadiumName} en {scenePath}."); return; }

        // The lights hang from their own root at the origin: the stadium is stretched and the right
        // tower is mirrored, and that scale would twist the lights if they were its children
        GameObject oldRoot = GameObject.Find(FloodlightsRootName);
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        Transform root = new GameObject(FloodlightsRootName).transform;

        int index = 0;
        foreach (Transform child in stadium.transform)
        {
            if (child.name == TowerName) AddFloodlight(child, root, index++);
        }

        SetupEveningLight();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }

    /// <summary>Lowers the sun, the ambient light and the sky of the open scene.</summary>
    private static void SetupEveningLight()
    {
        GameObject sun = GameObject.Find("Sun");
        Light light = sun != null ? sun.GetComponent<Light>() : null;
        if (light != null)
        {
            light.intensity = SunIntensity;
            light.color = SunColor;
            EditorUtility.SetDirty(light);
        }

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = AmbientColor;

        // The sky is the camera's solid background colour
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = SkyColor;
            EditorUtility.SetDirty(cam);
        }
    }

    private static void AddFloodlight(Transform tower, Transform root, int index)
    {
        // The bulbs are the renderer that uses the emissive material
        Bounds lampBounds = new Bounds(tower.position, Vector3.zero);
        foreach (Renderer r in tower.GetComponentsInChildren<Renderer>())
        {
            if (r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("ColorsEmm")) lampBounds = r.bounds;
        }

        // Each tower lights its own half of the pitch (field plane is z = 0, the sky is -Z)
        Vector3 lamp = lampBounds.center;
        Vector3 target = new Vector3(lamp.x * 0.45f, -2f, 0f);
        Vector3 direction = (target - lamp).normalized;

        GameObject go = new GameObject($"Floodlight_{index}");
        go.transform.SetParent(root, false);
        go.transform.position = lamp + direction * LampFrontOffset;
        go.transform.rotation = Quaternion.LookRotation(direction, Vector3.back);

        Light light = go.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = LightColor;
        light.intensity = LightIntensity;
        light.range = LightRange;
        light.spotAngle = SpotAngle;
        light.innerSpotAngle = InnerSpotAngle;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.5f;
        light.shadowNormalBias = 0.4f;
        light.renderMode = LightRenderMode.ForcePixel;
    }
}
