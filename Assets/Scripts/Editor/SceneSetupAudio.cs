// Descripción: herramienta de editor del sonido: crea el SoundLibrary con los sonidos de Assets/Audio y monta el audio en Game y MainMenu.

using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menú Chapas › Montar sonido (F8). Se puede repetir: el SoundLibrary y los boosters solo se rellenan
/// donde están vacíos (lo cambiado en el Inspector se conserva) y los objetos de audio se rehacen.
/// Hay que ejecutarla después de cualquier herramienta que rehaga botones (F4, F5, F7, créditos),
/// porque es la que da a cada botón sus sonidos.
/// </summary>
public static class SceneSetupAudio
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string LibraryPath = "Assets/ScriptableObjects/Settings/SoundLibrary.asset";
    private const string KenneyFolder = "Assets/Audio/Kenney/";
    private const string FreesoundFolder = "Assets/Audio/Freesound/";
    private const string AudioObjectName = "Audio";
    private const string UISoundsName = "UISounds";

    /// <summary>
    /// Crea o completa el SoundLibrary, pone su sonido a cada booster y monta el audio de las dos escenas.
    /// </summary>
    [MenuItem("Chapas/Montar sonido (F8)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupAudio] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        SoundLibrary library = CreateLibrary();
        SetBoosterSounds();

        Scene game = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        library = AssetDatabase.LoadAssetAtPath<SoundLibrary>(LibraryPath); // opening a scene can unload the copy we had
        BuildGameAudio(library);
        int gameButtons = BuildUISounds(library);
        EditorSceneManager.MarkSceneDirty(game);
        EditorSceneManager.SaveScene(game);

        Scene menu = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        library = AssetDatabase.LoadAssetAtPath<SoundLibrary>(LibraryPath);
        int menuButtons = BuildUISounds(library);
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        Debug.Log($"[SceneSetupAudio] Sonido montado: AudioManager en Game y sonidos en {gameButtons} botones de Game y {menuButtons} de MainMenu.");
    }

    private static SoundLibrary CreateLibrary()
    {
        SoundLibrary library = AssetDatabase.LoadAssetAtPath<SoundLibrary>(LibraryPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<SoundLibrary>();
            AssetDatabase.CreateAsset(library, LibraryPath);
        }

        SerializedObject so = new SerializedObject(library);
        SetIfEmpty(so, "kickoffWhistle", FreesoundFolder + "whistle_kickoff.wav");
        SetIfEmpty(so, "finalWhistle", FreesoundFolder + "whistle_final.wav");
        SetIfEmpty(so, "goalCheer", FreesoundFolder + "crowd_goal.wav");
        SetIfEmpty(so, "crowdAmbience", FreesoundFolder + "crowd_ambience_loop.wav");
        SetIfEmpty(so, "timerTick", KenneyFolder + "tick_002.ogg");
        SetIfEmpty(so, "goldenGoal", KenneyFolder + "jingles_STEEL02.ogg");
        SetIfEmpty(so, "victory", KenneyFolder + "jingles_NES12.ogg");
        SetIfEmpty(so, "defeat", KenneyFolder + "jingles_NES11.ogg");
        SetIfEmpty(so, "draw", KenneyFolder + "jingles_NES06.ogg");
        SetIfEmpty(so, "buttonHover", KenneyFolder + "select_001.ogg");
        SetIfEmpty(so, "buttonClick", KenneyFolder + "click_003.ogg");
        SetVariantsIfEmpty(so, "shots", "impactGeneric_light");
        SetVariantsIfEmpty(so, "chapaHits", "impactPlate_light");
        SetVariantsIfEmpty(so, "ballHits", "impactSoft_medium");
        SetVariantsIfEmpty(so, "wallHits", "impactWood_light");
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        return library;
    }

    private static void SetBoosterSounds()
    {
        SetBoosterSound<IceBooster>(KenneyFolder + "glass_002.ogg");
        SetBoosterSound<EarthquakeBooster>(FreesoundFolder + "earthquake.wav");
        SetBoosterSound<TurboBooster>(KenneyFolder + "powerUp2.ogg");
        SetBoosterSound<GiantChapaBooster>(KenneyFolder + "lowThreeTone.ogg");
        AssetDatabase.SaveAssets();
    }

    private static void SetBoosterSound<T>(string clipPath) where T : BoosterEffect
    {
        foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name))
        {
            T booster = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            SerializedObject so = new SerializedObject(booster);
            SetIfEmpty(so, "sound", clipPath);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(booster);
        }
    }

    private static void BuildGameAudio(SoundLibrary library)
    {
        GameObject old = GameObject.Find(AudioObjectName);
        if (old != null) Object.DestroyImmediate(old);

        GameObject root = new GameObject(AudioObjectName);
        AudioSource effects = CreateSource(root);
        AudioSource ambience = CreateSource(root);
        ambience.loop = true;
        AudioManager manager = root.AddComponent<AudioManager>();

        SerializedObject so = new SerializedObject(manager);
        so.FindProperty("gameManager").objectReferenceValue = Object.FindAnyObjectByType<GameManager>();
        so.FindProperty("boosterManager").objectReferenceValue = Object.FindAnyObjectByType<BoosterManager>();
        so.FindProperty("ball").objectReferenceValue = Object.FindAnyObjectByType<Ball>();
        so.FindProperty("library").objectReferenceValue = library;
        so.FindProperty("effectsSource").objectReferenceValue = effects;
        so.FindProperty("ambienceSource").objectReferenceValue = ambience;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Creates the scene's UISounds and gives it to every animated button of the scene.</summary>
    private static int BuildUISounds(SoundLibrary library)
    {
        GameObject old = GameObject.Find(UISoundsName);
        if (old != null) Object.DestroyImmediate(old);

        GameObject root = new GameObject(UISoundsName);
        CreateSource(root);
        UISounds sounds = root.AddComponent<UISounds>();
        SerializedObject so = new SerializedObject(sounds);
        so.FindProperty("library").objectReferenceValue = library;
        so.ApplyModifiedPropertiesWithoutUndo();

        ButtonHoverEffect[] buttons = Object.FindObjectsByType<ButtonHoverEffect>(FindObjectsInactive.Include);
        foreach (ButtonHoverEffect button in buttons)
        {
            SerializedObject buttonSo = new SerializedObject(button);
            buttonSo.FindProperty("sounds").objectReferenceValue = sounds;
            buttonSo.ApplyModifiedPropertiesWithoutUndo();
        }
        return buttons.Length;
    }

    private static AudioSource CreateSource(GameObject owner)
    {
        AudioSource source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D sound: same volume wherever the camera is
        return source;
    }

    private static void SetIfEmpty(SerializedObject so, string property, string clipPath)
    {
        SerializedProperty prop = so.FindProperty(property);
        if (prop.objectReferenceValue != null) return; // keep what was changed in the Inspector

        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
        if (clip == null) Debug.LogWarning("[SceneSetupAudio] No se encuentra " + clipPath);
        prop.objectReferenceValue = clip;
    }

    private static void SetVariantsIfEmpty(SerializedObject so, string property, string prefix)
    {
        SerializedProperty prop = so.FindProperty(property);
        if (prop.arraySize > 0) return;

        AudioClip[] clips = AssetDatabase.FindAssets(prefix, new[] { "Assets/Audio/Kenney" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => path)
            .Select(AssetDatabase.LoadAssetAtPath<AudioClip>)
            .Where(clip => clip != null)
            .ToArray();
        prop.arraySize = clips.Length;
        for (int i = 0; i < clips.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
        if (clips.Length == 0) Debug.LogWarning("[SceneSetupAudio] No hay sonidos que empiecen por " + prefix);
    }
}
