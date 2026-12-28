// Descripción: herramienta de editor que añade la IA a la escena Game y la elección de modo a MainMenu.

using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta la IA y los modos desde el menú Chapas › Montar IA y modos (F7). Es repetible: conserva los
/// niveles de dificultad y los ajustes de la IA, y vuelve a crear las pantallas del menú.
/// </summary>
public static class SceneSetupF7
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string ParentFolder = "Assets/ScriptableObjects";
    private const string DifficultyFolder = ParentFolder + "/Difficulty";
    private const string RootName = "ModeSelect";

    private static readonly Color EasyColor = new Color(0.2f, 0.6f, 0.35f);
    private static readonly Color HardColor = new Color(0.8f, 0.22f, 0.2f);

    /// <summary>
    /// Prepara las dos escenas y las guarda. Termina con MainMenu abierta.
    /// </summary>
    [MenuItem("Chapas/Montar IA y modos (F7)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF7] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Game: the AI shot provider
        EditorSceneManager.OpenScene(GameScenePath);
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null)
        {
            Debug.LogError("[SceneSetupF7] No hay GameManager en la escena Game.");
            return;
        }
        SetupAI(gm);
        SaveScene();

        // MainMenu: mode screen (built together with the team selection, because it opens it)
        EditorSceneManager.OpenScene(SceneSetupF4.MainMenuScenePath);
        MainMenu mainMenu = Object.FindAnyObjectByType<MainMenu>();
        if (mainMenu == null)
        {
            Debug.LogError("[SceneSetupF7] No hay MainMenu en la escena. Ejecuta antes Montar menú principal (F4).");
            return;
        }
        SceneSetupF5.BuildTeamSelect(mainMenu);
        SaveScene();
        Debug.Log("[SceneSetupF7] IA montada en Game y elección de modo en MainMenu.");
    }

    /// <summary>
    /// Crea la pantalla de modo debajo de la selección de equipos y la conecta con el menú.
    /// </summary>
    /// <param name="mainMenu">Menú principal, que está en el Canvas.</param>
    /// <param name="teamSelect">Selección de equipos que se abre después.</param>
    public static void BuildModeSelect(MainMenu mainMenu, TeamSelectUI teamSelect)
    {
        Transform old = mainMenu.transform.Find(RootName);
        if (old != null) Object.DestroyImmediate(old.gameObject);

        GameObject root = SceneSetupF4.CreateRect(RootName, mainMenu.transform);
        root.transform.SetSiblingIndex(teamSelect.transform.GetSiblingIndex()); // the team selection is drawn over it
        SceneSetupF4.Stretch(root.GetComponent<RectTransform>(), 0f);
        ModeSelectUI modeSelect = root.AddComponent<ModeSelectUI>();

        Image panel = SceneSetupF4.CreateImage("Panel", root.transform, SceneSetupF4.OverlayColor);
        panel.sprite = null;
        panel.raycastTarget = true; // blocks clicks to the menu buttons behind
        SceneSetupF4.Stretch(panel.rectTransform, 0f);

        Image glow = SceneSetupF4.CreateImage("Glow", panel.transform, SceneSetupF4.ScreenGlow);
        SceneSetupF4.Place(glow.rectTransform, Vector2.zero, new Vector2(1060f, 760f));
        Image box = SceneSetupF4.CreateImage("Box", glow.transform, SceneSetupF4.ScreenColor);
        SceneSetupF4.Stretch(box.rectTransform, 8f);

        TMP_Text title = SceneSetupF4.CreateText("TitleText", box.transform, "ELIGE EL MODO", 72f, FontStyles.Bold);
        SceneSetupF4.Anchor(title.rectTransform, 0.05f, 0.83f, 0.95f, 0.96f);

        // One player: one button per difficulty
        TMP_Text aiLabel = SceneSetupF4.CreateText("AIText", box.transform, "1 JUGADOR CONTRA LA IA", 40f, FontStyles.Bold);
        aiLabel.color = new Color(1f, 1f, 1f, 0.7f);
        SceneSetupF4.Anchor(aiLabel.rectTransform, 0.05f, 0.72f, 0.95f, 0.81f);

        AIDifficulty[] levels = LoadOrCreateDifficulties();
        string[] labels = { "Fácil", "Medio", "Difícil" };
        Color[] colors = { EasyColor, SceneSetupF4.ButtonColor, HardColor };
        for (int i = 0; i < levels.Length; i++)
        {
            Button level = SceneSetupF4.CreateButton($"AIButton_{i}", box.transform, labels[i], colors[i]);
            float left = 0.06f + 0.3f * i;
            SceneSetupF4.Anchor(level.GetComponent<RectTransform>(), left, 0.53f, left + 0.28f, 0.7f);
            UnityEventTools.AddIntPersistentListener(level.onClick, modeSelect.ChooseVsAI, i);
        }

        // Two players
        TMP_Text twoLabel = SceneSetupF4.CreateText("TwoPlayersText", box.transform, "EN EL MISMO ORDENADOR", 40f, FontStyles.Bold);
        twoLabel.color = aiLabel.color;
        SceneSetupF4.Anchor(twoLabel.rectTransform, 0.05f, 0.4f, 0.95f, 0.49f);
        Button twoPlayers = SceneSetupF4.CreateButton("TwoPlayersButton", box.transform, "2 jugadores", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(twoPlayers.GetComponent<RectTransform>(), 0.25f, 0.21f, 0.75f, 0.38f);
        UnityEventTools.AddPersistentListener(twoPlayers.onClick, modeSelect.ChooseTwoPlayers);

        Button back = SceneSetupF4.CreateButton("BackButton", box.transform, "Volver", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(back.GetComponent<RectTransform>(), 0.37f, 0.045f, 0.63f, 0.15f);
        UnityEventTools.AddPersistentListener(back.onClick, modeSelect.Close);

        SerializedObject so = new SerializedObject(modeSelect);
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.FindProperty("teamSelect").objectReferenceValue = teamSelect;
        SerializedProperty list = so.FindProperty("difficulties");
        list.arraySize = levels.Length;
        for (int i = 0; i < levels.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
        }
        so.ApplyModifiedProperties();

        SerializedObject menuSo = new SerializedObject(mainMenu);
        menuSo.FindProperty("modeSelect").objectReferenceValue = modeSelect;
        menuSo.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until "Jugar" is pressed
    }

    private static void SetupAI(GameManager gm)
    {
        // Reuse the object if it exists, to keep the values set in the Inspector
        AIShotProvider ai = Object.FindAnyObjectByType<AIShotProvider>();
        if (ai == null) ai = new GameObject("AIShotInput").AddComponent<AIShotProvider>();

        SerializedObject aiSo = new SerializedObject(ai);
        aiSo.FindProperty("gameManager").objectReferenceValue = gm;
        aiSo.FindProperty("defaultDifficulty").objectReferenceValue = LoadOrCreateDifficulties()[1];
        aiSo.ApplyModifiedProperties();

        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("aiShotProvider").objectReferenceValue = ai;
        gmSo.ApplyModifiedProperties();
    }

    private static AIDifficulty[] LoadOrCreateDifficulties()
    {
        return new[]
        {
            LoadOrCreateDifficulty("AI_Easy", "FÁCIL", 12f, 0.25f, 1.2f),
            LoadOrCreateDifficulty("AI_Medium", "MEDIO", 5f, 0.12f, 1f),
            LoadOrCreateDifficulty("AI_Hard", "DIFÍCIL", 1.5f, 0.05f, 0.7f)
        };
    }

    private static AIDifficulty LoadOrCreateDifficulty(string fileName, string displayName, float aimError, float powerError, float thinkTime)
    {
        string path = $"{DifficultyFolder}/{fileName}.asset";
        AIDifficulty level = AssetDatabase.LoadAssetAtPath<AIDifficulty>(path);
        if (level != null) return level; // keep the values set in the Inspector

        if (!AssetDatabase.IsValidFolder(DifficultyFolder)) AssetDatabase.CreateFolder(ParentFolder, "Difficulty");
        level = ScriptableObject.CreateInstance<AIDifficulty>();

        SerializedObject so = new SerializedObject(level);
        so.FindProperty("displayName").stringValue = displayName;
        so.FindProperty("aimErrorDegrees").floatValue = aimError;
        so.FindProperty("powerError").floatValue = powerError;
        so.FindProperty("thinkTime").floatValue = thinkTime;
        so.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(level, path);
        AssetDatabase.SaveAssets();
        return level;
    }

    private static void SaveScene()
    {
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }
}
