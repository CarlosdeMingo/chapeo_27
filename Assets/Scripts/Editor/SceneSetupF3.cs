// Descripción: herramienta de editor que monta la escena Game de la F3: GameManager, TeamSpawner, RestDetector,
//              assets de ajustes y formación, prefab del equipo Away, y retira los objetos de prueba de la F1–F2.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta la escena de la F3 desde el menú Chapas › Montar escena F3. Es repetible: reutiliza lo que
/// ya existe y solo crea lo que falta. Las chapas ya no se ponen a mano: las crea el TeamSpawner al jugar.
/// </summary>
public static class SceneSetupF3
{
    private const string ScenePath = "Assets/Scenes/Game.unity";
    private const string HomePrefabPath = "Assets/Prefabs/Chapa.prefab";
    private const string AwayPrefabPath = "Assets/Prefabs/Chapa_Away.prefab";
    private const string SettingsFolder = "Assets/ScriptableObjects/Settings";
    private const string MatchSettingsPath = SettingsFolder + "/MatchSettings.asset";
    private const string FormationPath = SettingsFolder + "/Formation_Default.asset";

    private static readonly Color AwayColor = new Color(0.9f, 0.2f, 0.2f); // red ring for the Away team

    /// <summary>
    /// Crea los assets, el prefab Away y los objetos de la partida, y asigna todas las referencias.
    /// </summary>
    [MenuItem("Chapas/Montar escena F3")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF3] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        LoadOrCreateMatchSettings();
        LoadOrCreate<FormationData>(FormationPath);

        EditorSceneManager.OpenScene(ScenePath);

        // Load the assets again after opening the scene: opening it unloads unused objects from memory
        MatchSettings settings = AssetDatabase.LoadAssetAtPath<MatchSettings>(MatchSettingsPath);
        FormationData formation = AssetDatabase.LoadAssetAtPath<FormationData>(FormationPath);
        Chapa awayPrefab = EnsureAwayPrefab();
        Chapa homePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HomePrefabPath).GetComponent<Chapa>();

        RemoveTestObjects();

        // Match: GameManager + RestDetector
        GameObject match = FindOrCreate("Match");
        GameManager gm = GetOrAdd<GameManager>(match);
        RestDetector rest = GetOrAdd<RestDetector>(match);

        // TeamSpawner on its own object so the spawned chapas appear as its children
        GameObject spawnerGo = FindOrCreate("TeamSpawner");
        TeamSpawner spawner = GetOrAdd<TeamSpawner>(spawnerGo);

        Ball ball = Object.FindAnyObjectByType<Ball>();
        GameObject leftGoal = GameObject.Find("GoalTriggerLeft");
        GameObject rightGoal = GameObject.Find("GoalTriggerRight");
        HumanShotProvider human = Object.FindAnyObjectByType<HumanShotProvider>();

        SerializedObject spawnerSo = new SerializedObject(spawner);
        spawnerSo.FindProperty("homeChapaPrefab").objectReferenceValue = homePrefab;
        spawnerSo.FindProperty("awayChapaPrefab").objectReferenceValue = awayPrefab;
        spawnerSo.FindProperty("formation").objectReferenceValue = formation;
        spawnerSo.FindProperty("ball").objectReferenceValue = ball;
        spawnerSo.FindProperty("ballStartPosition").vector2Value = Vector2.zero;
        spawnerSo.ApplyModifiedProperties();

        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("settings").objectReferenceValue = settings;
        gmSo.FindProperty("spawner").objectReferenceValue = spawner;
        gmSo.FindProperty("restDetector").objectReferenceValue = rest;
        gmSo.FindProperty("homeGoal").objectReferenceValue = leftGoal != null ? leftGoal.GetComponent<Goal>() : null;
        gmSo.FindProperty("awayGoal").objectReferenceValue = rightGoal != null ? rightGoal.GetComponent<Goal>() : null;
        gmSo.FindProperty("humanShotProvider").objectReferenceValue = human;
        gmSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF3] Escena F3 montada: Match (GameManager + RestDetector), TeamSpawner y prefab Chapa_Away.");
    }

    // ---------- Assets ----------

    private static MatchSettings LoadOrCreateMatchSettings()
    {
        bool isNew = AssetDatabase.LoadAssetAtPath<MatchSettings>(MatchSettingsPath) == null;
        MatchSettings settings = LoadOrCreate<MatchSettings>(MatchSettingsPath);
        if (isNew)
        {
            // Short match to test the whole flow quickly; raise to 15 / 5 for the real game
            SerializedObject so = new SerializedObject(settings);
            so.FindProperty("turnsPerTeam").intValue = 3;
            so.FindProperty("goldenGoalTurns").intValue = 2;
            so.ApplyModifiedProperties();
        }
        return settings;
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;

        EnsureFolder(SettingsFolder);
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        return asset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    /// <summary>Prefab variant of Chapa: red ring, Side = Away and a hat instead of the crown.</summary>
    private static Chapa EnsureAwayPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(AwayPrefabPath);
        if (existing != null) return existing.GetComponent<Chapa>();

        GameObject basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HomePrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);

        instance.GetComponent<SpriteRenderer>().color = AwayColor;
        SerializedObject so = new SerializedObject(instance.GetComponent<Chapa>());
        so.FindProperty("side").enumValueIndex = (int)TeamSide.Away;
        so.ApplyModifiedProperties();

        SetActiveDeep(instance.transform, "King", false);
        SetActiveDeep(instance.transform, "Hat_1", true);

        // Saving an instance of a prefab as a new asset creates a Prefab Variant
        GameObject variant = PrefabUtility.SaveAsPrefabAsset(instance, AwayPrefabPath);
        Object.DestroyImmediate(instance);
        return variant.GetComponent<Chapa>();
    }

    // ---------- Scene ----------

    /// <summary>The hand-placed chapas and the ShotTester of F1–F2 are no longer needed.</summary>
    private static void RemoveTestObjects()
    {
        foreach (Chapa chapa in Object.FindObjectsByType<Chapa>(FindObjectsInactive.Include))
        {
            Object.DestroyImmediate(chapa.gameObject);
        }
        GameObject tester = GameObject.Find("ShotTester");
        if (tester != null) Object.DestroyImmediate(tester);
    }

    private static GameObject FindOrCreate(string name)
    {
        GameObject go = GameObject.Find(name);
        return go != null ? go : new GameObject(name);
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }

    private static void SetActiveDeep(Transform root, string name, bool active)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name) child.gameObject.SetActive(active);
        }
    }
}
