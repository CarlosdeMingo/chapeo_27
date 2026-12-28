// Descripción: herramienta de editor que añade los boosters a la escena Game: gestor, objetos del campo,
//              efectos visuales (hielo y terremoto) e interfaz.

using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta los boosters desde el menú Chapas › Montar boosters (F6). Es repetible: conserva los assets
/// con los valores que tengan y vuelve a crear el prefab del campo, la capa de hielo y la interfaz.
/// </summary>
public static class SceneSetupF6
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string ParentFolder = "Assets/ScriptableObjects";
    private const string BoostersFolder = ParentFolder + "/Boosters";
    private const string IcePath = BoostersFolder + "/Booster_Ice.asset";
    private const string EarthquakePath = BoostersFolder + "/Booster_Earthquake.asset";
    private const string TurboPath = BoostersFolder + "/Booster_Turbo.asset";
    private const string GiantPath = BoostersFolder + "/Booster_Giant.asset";
    private const string ChapaPrefabPath = "Assets/Prefabs/Chapa.prefab";
    private const string PickupPrefabPath = "Assets/Prefabs/BoosterPickup.prefab";

    private static readonly Color IceTextColor = new Color(0.6f, 0.9f, 1f);
    private static readonly Color EarthquakeColor = new Color(1f, 0.55f, 0.3f);
    private static readonly Color TurboColor = new Color(1f, 0.75f, 0.1f);
    private static readonly Color GiantColor = new Color(0.75f, 0.45f, 1f);

    /// <summary>
    /// Crea lo que falta, asigna las referencias y guarda la escena Game.
    /// </summary>
    [MenuItem("Chapas/Montar boosters (F6)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF6] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(GameScenePath);
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        GameObject field = GameObject.Find("Field");
        if (gm == null || field == null)
        {
            Debug.LogError("[SceneSetupF6] Falta el GameManager o el objeto Field en la escena Game.");
            return;
        }

        BoosterManager manager = SetupManager(gm);
        SetupPickups(gm, manager);
        BuildIceView(manager, field.GetComponent<SpriteRenderer>());
        SetupEarthquakeView(manager);
        BuildBoosterUi(manager, gm);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF6] Boosters montados: BoosterManager, PickupSpawner, IceOverlay, EarthquakeView y BoosterUI.");
    }

    private static BoosterManager SetupManager(GameManager gm)
    {
        IceBooster ice = LoadOrCreate<IceBooster>(IcePath, "HIELO", "¡RONDA DE HIELO!", "", IceTextColor, 2);
        EarthquakeBooster earthquake = LoadOrCreate<EarthquakeBooster>(EarthquakePath, "TERREMOTO", "¡TERREMOTO!", "", EarthquakeColor, 1);

        BoosterManager manager = gm.GetComponent<BoosterManager>();
        if (manager == null) manager = gm.gameObject.AddComponent<BoosterManager>();

        SerializedObject managerSo = new SerializedObject(manager);
        managerSo.FindProperty("gameManager").objectReferenceValue = gm;
        SerializedProperty effects = managerSo.FindProperty("roundEffects");
        effects.arraySize = 2;
        effects.GetArrayElementAtIndex(0).objectReferenceValue = ice;
        effects.GetArrayElementAtIndex(1).objectReferenceValue = earthquake;
        managerSo.ApplyModifiedProperties();

        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("boosterManager").objectReferenceValue = manager;
        gmSo.ApplyModifiedProperties();
        return manager;
    }

    private static void SetupPickups(GameManager gm, BoosterManager manager)
    {
        TurboBooster turbo = LoadOrCreate<TurboBooster>(TurboPath, "TURBO", "¡TURBO!", "»", TurboColor, 4);
        GiantChapaBooster giant = LoadOrCreate<GiantChapaBooster>(GiantPath, "GIGANTES", "¡CHAPAS GIGANTES!", "+", GiantColor, 4);
        BoosterPickup prefab = BuildPickupPrefab();

        // Reuse the object if it exists, to keep the values set in the Inspector
        PickupSpawner spawner = Object.FindAnyObjectByType<PickupSpawner>();
        if (spawner == null) spawner = new GameObject("PickupSpawner").AddComponent<PickupSpawner>();

        SerializedObject so = new SerializedObject(spawner);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("boosterManager").objectReferenceValue = manager;
        so.FindProperty("pickupPrefab").objectReferenceValue = prefab;
        SerializedProperty list = so.FindProperty("availableBoosters");
        list.arraySize = 2;
        list.GetArrayElementAtIndex(0).objectReferenceValue = turbo;
        list.GetArrayElementAtIndex(1).objectReferenceValue = giant;
        so.ApplyModifiedProperties();
    }

    /// <summary>Flat disc on the grass: white rim, coloured centre and a symbol. Trigger, no 3D physics.</summary>
    private static BoosterPickup BuildPickupPrefab()
    {
        SpriteRenderer chapaRing = AssetDatabase.LoadAssetAtPath<GameObject>(ChapaPrefabPath).GetComponent<SpriteRenderer>();

        GameObject root = new GameObject("BoosterPickup", typeof(CircleCollider2D));
        root.layer = LayerMask.NameToLayer("Ignore Raycast"); // must not block the mouse selection of chapas
        CircleCollider2D trigger = root.GetComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.45f;

        Transform visual = new GameObject("Visual").transform;
        visual.SetParent(root.transform, false);
        CreateDisc("Rim", visual, chapaRing, 0.9f, 1);
        SpriteRenderer disc = CreateDisc("Disc", visual, chapaRing, 0.76f, 2);

        TextMeshPro symbol = new GameObject("Symbol").AddComponent<TextMeshPro>();
        symbol.transform.SetParent(visual, false);
        symbol.rectTransform.sizeDelta = new Vector2(1f, 1f);
        symbol.alignment = TextAlignmentOptions.Center;
        symbol.fontStyle = FontStyles.Bold;
        symbol.fontSize = 8f;
        symbol.color = new Color(0.03f, 0.06f, 0.15f);
        symbol.text = "?";
        symbol.GetComponent<MeshRenderer>().sortingOrder = 3;

        SerializedObject so = new SerializedObject(root.AddComponent<BoosterPickup>());
        so.FindProperty("visual").objectReferenceValue = visual;
        so.FindProperty("disc").objectReferenceValue = disc;
        so.FindProperty("symbolText").objectReferenceValue = symbol;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PickupPrefabPath);
        Object.DestroyImmediate(root);
        return prefab.GetComponent<BoosterPickup>();
    }

    private static SpriteRenderer CreateDisc(string name, Transform parent, SpriteRenderer source, float diameter, int order)
    {
        SpriteRenderer sprite = new GameObject(name).AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(parent, false);
        sprite.transform.localScale = new Vector3(diameter, diameter, 1f);
        sprite.sprite = source.sprite; // same circle and material as the ring of the chapas
        sprite.sharedMaterial = source.sharedMaterial;
        sprite.sortingOrder = order;
        return sprite;
    }

    private static T LoadOrCreate<T>(string path, string displayName, string message, string symbol, Color color, int turns)
        where T : BoosterEffect
    {
        T effect = AssetDatabase.LoadAssetAtPath<T>(path);
        if (effect != null) return effect; // keep the values set in the Inspector

        if (!AssetDatabase.IsValidFolder(BoostersFolder)) AssetDatabase.CreateFolder(ParentFolder, "Boosters");
        effect = ScriptableObject.CreateInstance<T>();

        SerializedObject so = new SerializedObject(effect);
        so.FindProperty("displayName").stringValue = displayName;
        so.FindProperty("message").stringValue = message;
        so.FindProperty("symbol").stringValue = symbol;
        so.FindProperty("color").colorValue = color;
        so.FindProperty("durationTurns").intValue = turns;
        so.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(effect, path);
        AssetDatabase.SaveAssets();
        return effect;
    }

    /// <summary>A flat sprite over the grass, under the team rings (which are in order 1).</summary>
    private static void BuildIceView(BoosterManager manager, SpriteRenderer field)
    {
        SceneSetupF4.DestroyIfExists("IceOverlay");
        GameObject go = new GameObject("IceOverlay", typeof(SpriteRenderer));
        go.transform.position = Vector3.zero;
        go.transform.localScale = new Vector3(21f, 10f, 1f); // inside of the pitch frame

        SpriteRenderer sprite = go.GetComponent<SpriteRenderer>();
        sprite.sprite = field.sprite; // same white square and material as the old field
        sprite.sharedMaterial = field.sharedMaterial;
        sprite.sortingOrder = 0;
        sprite.color = Color.clear;

        SerializedObject so = new SerializedObject(go.AddComponent<IceView>());
        so.FindProperty("boosterManager").objectReferenceValue = manager;
        so.ApplyModifiedProperties();
    }

    private static void SetupEarthquakeView(BoosterManager manager)
    {
        MatchCamera matchCamera = Object.FindAnyObjectByType<MatchCamera>();
        if (matchCamera == null)
        {
            Debug.LogWarning("[SceneSetupF6] No hay MatchCamera: el terremoto no hará temblar la cámara. Ejecuta antes Montar efectos de partida (F8).");
            return;
        }

        // Reuse the object if it exists, to keep the values set in the Inspector
        EarthquakeView view = Object.FindAnyObjectByType<EarthquakeView>();
        if (view == null) view = new GameObject("EarthquakeView").AddComponent<EarthquakeView>();

        SerializedObject so = new SerializedObject(view);
        so.FindProperty("boosterManager").objectReferenceValue = manager;
        so.FindProperty("matchCamera").objectReferenceValue = matchCamera;
        so.ApplyModifiedProperties();
    }

    /// <summary>On its own canvas, so rebuilding the match UI (F4) does not delete it.</summary>
    private static void BuildBoosterUi(BoosterManager manager, GameManager gm)
    {
        SceneSetupF4.DestroyIfExists("BoosterUI");
        Transform canvas = SceneSetupF4.CreateOverlayCanvas("BoosterUI");
        canvas.GetComponent<Canvas>().sortingOrder = -1; // under the pause and the end panel
        BoosterHUD hud = canvas.gameObject.AddComponent<BoosterHUD>();

        Image message = SceneSetupF4.CreateImage("Message", canvas, SceneSetupF4.OverlayColor);
        SceneSetupF4.Anchor(message.rectTransform, 0.27f, 0.5f, 0.73f, 0.63f);
        TMP_Text messageText = SceneSetupF4.CreateText("MessageText", message.transform, "¡BOOSTER!", 110f, FontStyles.Bold | FontStyles.Italic);
        SceneSetupF4.Stretch(messageText.rectTransform, 12f);

        TMP_Text active = SceneSetupF4.CreateText("ActiveText", canvas, "", 34f, FontStyles.Bold);
        active.alignment = TextAlignmentOptions.TopLeft;
        SceneSetupF4.Anchor(active.rectTransform, 0.016f, 0.7f, 0.25f, 0.97f);

        SerializedObject so = new SerializedObject(hud);
        so.FindProperty("boosterManager").objectReferenceValue = manager;
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("messageRoot").objectReferenceValue = message.gameObject;
        so.FindProperty("messageText").objectReferenceValue = messageText;
        so.FindProperty("activeText").objectReferenceValue = active;
        so.ApplyModifiedProperties();

        message.gameObject.SetActive(false);
    }
}
