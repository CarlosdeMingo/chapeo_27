// Descripción: herramienta de editor que añade los boosters a la escena Game: gestor, capa de hielo e interfaz.

using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta los boosters desde el menú Chapas › Montar boosters (F6). Es repetible: conserva los assets
/// con los valores que tengan y solo vuelve a crear la capa de hielo y la interfaz de los boosters.
/// </summary>
public static class SceneSetupF6
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string ParentFolder = "Assets/ScriptableObjects";
    private const string BoostersFolder = ParentFolder + "/Boosters";
    private const string IcePath = BoostersFolder + "/Booster_Ice.asset";

    private static readonly Color IceTextColor = new Color(0.6f, 0.9f, 1f);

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
        BuildIceView(manager, field.GetComponent<SpriteRenderer>());
        BuildBoosterUi(manager);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF6] Boosters montados: BoosterManager, IceOverlay y BoosterUI.");
    }

    private static BoosterManager SetupManager(GameManager gm)
    {
        BoosterManager manager = gm.GetComponent<BoosterManager>();
        if (manager == null) manager = gm.gameObject.AddComponent<BoosterManager>();

        SerializedObject managerSo = new SerializedObject(manager);
        managerSo.FindProperty("gameManager").objectReferenceValue = gm;
        managerSo.FindProperty("roundEffect").objectReferenceValue = LoadOrCreateIce();
        managerSo.ApplyModifiedProperties();

        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("boosterManager").objectReferenceValue = manager;
        gmSo.ApplyModifiedProperties();
        return manager;
    }

    private static IceBooster LoadOrCreateIce()
    {
        IceBooster ice = AssetDatabase.LoadAssetAtPath<IceBooster>(IcePath);
        if (ice != null) return ice; // keep the values set in the Inspector

        if (!AssetDatabase.IsValidFolder(BoostersFolder)) AssetDatabase.CreateFolder(ParentFolder, "Boosters");
        ice = ScriptableObject.CreateInstance<IceBooster>();

        SerializedObject so = new SerializedObject(ice);
        so.FindProperty("displayName").stringValue = "HIELO";
        so.FindProperty("message").stringValue = "¡RONDA DE HIELO!";
        so.FindProperty("color").colorValue = IceTextColor;
        so.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(ice, IcePath);
        AssetDatabase.SaveAssets();
        return ice;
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

    /// <summary>On its own canvas, so rebuilding the match UI (F4) does not delete it.</summary>
    private static void BuildBoosterUi(BoosterManager manager)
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
        so.FindProperty("messageRoot").objectReferenceValue = message.gameObject;
        so.FindProperty("messageText").objectReferenceValue = messageText;
        so.FindProperty("activeText").objectReferenceValue = active;
        so.ApplyModifiedProperties();

        message.gameObject.SetActive(false);
    }
}
