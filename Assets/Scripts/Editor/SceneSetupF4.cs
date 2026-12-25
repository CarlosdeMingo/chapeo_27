// Descripción: herramienta de editor que monta la interfaz de la F4 en la escena Game: el HUD como
//              videomarcador dentro de la pantalla del estadio (Canvas en el mundo) y la pantalla final
//              con "Jugar otra vez" (Canvas superpuesto).

using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Monta la interfaz de la partida desde el menú Chapas › Montar UI de partida (F4). Es repetible:
/// borra la interfaz anterior y la vuelve a crear. La primera vez importa los recursos básicos de
/// TextMeshPro y pide que se vuelva a ejecutar.
/// </summary>
public static class SceneSetupF4
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string ScoreboardPath = "Stadium3D/Scoreboard";

    // Part of the scoreboard model that is the blue screen (the rest is the orange frame)
    private const float ScreenWidthFraction = 0.86f; // measured: blue screen 6.5 x 3.3 of a 7.2 x 3.7 model
    private const float ScreenHeightFraction = 0.83f;
    private const float ScreenCenterOffset = 0f;    // fraction of the height, positive = lower
    private const float ScreenFrontOffset = 0.03f;  // in front of the model so it is never hidden
    private const float CanvasWidth = 1000f;        // canvas units across the screen

    // Palette: stadium screen
    private static readonly Color ScreenGlow = new Color(0.25f, 0.65f, 1f, 0.7f);
    private static readonly Color ScreenColor = new Color(0.03f, 0.06f, 0.15f, 1f);
    private static readonly Color HomeColor = new Color(0.3f, 0.62f, 1f);
    private static readonly Color AwayColor = new Color(1f, 0.32f, 0.28f);
    private static readonly Color SoftWhite = new Color(1f, 1f, 1f, 0.12f);
    private static readonly Color OverlayColor = new Color(0f, 0.02f, 0.08f, 0.65f);
    private static readonly Color ButtonColor = new Color(0.95f, 0.45f, 0.15f); // orange, like the pack's goals

    /// <summary>
    /// Crea el videomarcador y la pantalla final, y asigna todas las referencias.
    /// </summary>
    [MenuItem("Chapas/Montar UI de partida (F4)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF4] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EnsureTmpEssentials()) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(GameScenePath);
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null) { Debug.LogError("[SceneSetupF4] No hay GameManager en la escena. Ejecuta antes Montar escena F3."); return; }
        GameObject scoreboard = GameObject.Find(ScoreboardPath);
        if (scoreboard == null) { Debug.LogError("[SceneSetupF4] No hay marcador en el estadio. Ejecuta antes Aplicar arte 3D."); return; }

        DestroyIfExists("UI");
        DestroyIfExists("ScoreboardHUD");
        EnsureEventSystem();

        BuildScoreboardHud(scoreboard, gm);
        Transform overlay = CreateOverlayCanvas("UI");
        BuildEndPanel(overlay, gm);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF4] UI de partida montada: videomarcador en el estadio y pantalla final.");
    }

    // ---------- TextMeshPro ----------

    /// <summary>TMP needs its Essential Resources (default font and settings) inside Assets.</summary>
    private static bool EnsureTmpEssentials()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath) != null) return true;

        TMP_PackageResourceImporter.ImportResources(true, false, false);
        Debug.LogWarning("[SceneSetupF4] Importando TMP Essential Resources. Cuando termine, vuelve a ejecutar Chapas › Montar UI de partida (F4).");
        return false;
    }

    // ---------- Scoreboard HUD (world space) ----------

    private static void BuildScoreboardHud(GameObject scoreboard, GameManager gm)
    {
        // Size and place the canvas over the blue screen of the scoreboard model.
        // The scoreboard faces the camera (south, -Y) and "up" on screen is the sky (-Z).
        Bounds b = GetMeshBounds(scoreboard);
        float width = b.size.x * ScreenWidthFraction;
        float height = b.size.z * ScreenHeightFraction;
        Vector3 center = new Vector3(b.center.x, b.min.y - ScreenFrontOffset, b.center.z + ScreenCenterOffset * b.size.z);

        GameObject canvasGo = new GameObject("ScoreboardHUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvasGo.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f;

        RectTransform rect = canvasGo.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(CanvasWidth, CanvasWidth * height / width);
        rect.position = center;
        rect.rotation = Quaternion.LookRotation(Vector3.up, Vector3.back); // faces the camera, text reads left to right
        rect.localScale = Vector3.one * (width / CanvasWidth);

        HUD hud = canvasGo.AddComponent<HUD>();
        Transform root = canvasGo.transform;

        // Screen: a soft blue glow border and the dark screen inside
        Stretch(CreateImage("Glow", root, ScreenGlow).rectTransform, 0f);
        Image screen = CreateImage("Screen", root, ScreenColor);
        Stretch(screen.rectTransform, 8f);

        // Header: whose turn it is
        TMP_Text turn = CreateText("TurnText", screen.transform, "TURNO DE HOME", 64f, FontStyles.Bold);
        Anchor(turn.rectTransform, 0.03f, 0.79f, 0.97f, 0.98f);
        Anchor(CreateImage("Divider", screen.transform, SoftWhite).rectTransform, 0.05f, 0.765f, 0.95f, 0.775f);

        // Home block (left)
        Image homeHighlight = CreateImage("HomeHighlight", screen.transform, new Color(HomeColor.r, HomeColor.g, HomeColor.b, 0.22f));
        Anchor(homeHighlight.rectTransform, 0.03f, 0.24f, 0.30f, 0.74f);
        TMP_Text homeName = CreateText("HomeName", homeHighlight.transform, "HOME", 90f, FontStyles.Bold);
        Anchor(homeName.rectTransform, 0.05f, 0.34f, 0.95f, 0.98f);
        Anchor(CreateImage("HomeBar", homeHighlight.transform, HomeColor).rectTransform, 0.15f, 0.14f, 0.85f, 0.24f);

        // Score (centre)
        TMP_Text score = CreateText("ScoreText", screen.transform, "0 - 0", 260f, FontStyles.Bold);
        Anchor(score.rectTransform, 0.31f, 0.2f, 0.69f, 0.76f);

        // Away block (right)
        Image awayHighlight = CreateImage("AwayHighlight", screen.transform, new Color(AwayColor.r, AwayColor.g, AwayColor.b, 0.22f));
        Anchor(awayHighlight.rectTransform, 0.70f, 0.24f, 0.97f, 0.74f);
        TMP_Text awayName = CreateText("AwayName", awayHighlight.transform, "AWAY", 90f, FontStyles.Bold);
        Anchor(awayName.rectTransform, 0.05f, 0.34f, 0.95f, 0.98f);
        Anchor(CreateImage("AwayBar", awayHighlight.transform, AwayColor).rectTransform, 0.15f, 0.14f, 0.85f, 0.24f);

        // Turn countdown (bottom centre)
        Image timerPill = CreateImage("TimerPill", screen.transform, SoftWhite);
        Anchor(timerPill.rectTransform, 0.42f, 0.03f, 0.58f, 0.21f);
        TMP_Text timer = CreateText("TimerText", timerPill.transform, "15", 80f, FontStyles.Bold);
        Stretch(timer.rectTransform, 0f);

        // Goal animation: the whole screen in the scorer's colour
        Image goalBackground = CreateImage("GoalOverlay", root, HomeColor);
        Stretch(goalBackground.rectTransform, 8f);
        TMP_Text goalText = CreateText("GoalText", goalBackground.transform, "¡GOL!", 300f, FontStyles.Bold);
        Anchor(goalText.rectTransform, 0f, 0.3f, 1f, 0.97f);
        goalText.outlineWidth = 0.15f;
        goalText.outlineColor = new Color32(0, 0, 0, 160);
        TMP_Text goalTeam = CreateText("GoalTeamText", goalBackground.transform, "HOME", 110f, FontStyles.Bold);
        Anchor(goalTeam.rectTransform, 0f, 0.04f, 1f, 0.34f);

        SerializedObject so = new SerializedObject(hud);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("homeNameText").objectReferenceValue = homeName;
        so.FindProperty("awayNameText").objectReferenceValue = awayName;
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.FindProperty("turnText").objectReferenceValue = turn;
        so.FindProperty("timerText").objectReferenceValue = timer;
        so.FindProperty("homeHighlight").objectReferenceValue = homeHighlight;
        so.FindProperty("awayHighlight").objectReferenceValue = awayHighlight;
        so.FindProperty("goalOverlay").objectReferenceValue = goalBackground.gameObject;
        so.FindProperty("goalBackground").objectReferenceValue = goalBackground;
        so.FindProperty("goalText").objectReferenceValue = goalText;
        so.FindProperty("goalTeamText").objectReferenceValue = goalTeam;
        so.ApplyModifiedProperties();

        goalBackground.gameObject.SetActive(false); // only shown while a goal is celebrated
    }

    // ---------- End panel (screen overlay) ----------

    private static void BuildEndPanel(Transform canvas, GameManager gm)
    {
        // EndPanel lives on an always-active object; its child "Panel" is what gets shown and hidden
        GameObject endGo = CreateRect("EndPanel", canvas);
        Stretch(endGo.GetComponent<RectTransform>(), 0f);
        EndPanel endPanel = endGo.AddComponent<EndPanel>();

        Image panel = CreateImage("Panel", endGo.transform, OverlayColor);
        Stretch(panel.rectTransform, 0f);

        Image glow = CreateImage("Glow", panel.transform, ScreenGlow);
        Place(glow.rectTransform, new Vector2(0f, 0f), new Vector2(940f, 600f));
        Image box = CreateImage("Box", glow.transform, ScreenColor);
        Stretch(box.rectTransform, 8f);

        TMP_Text title = CreateText("TitleText", box.transform, "FINAL DEL PARTIDO", 40f, FontStyles.Bold);
        title.color = new Color(1f, 1f, 1f, 0.6f);
        Anchor(title.rectTransform, 0.05f, 0.82f, 0.95f, 0.95f);

        TMP_Text result = CreateText("ResultText", box.transform, "¡Gana HOME!", 120f, FontStyles.Bold);
        Anchor(result.rectTransform, 0.05f, 0.56f, 0.95f, 0.83f);

        TMP_Text score = CreateText("ScoreText", box.transform, "HOME 0 - 0 AWAY", 64f, FontStyles.Normal);
        Anchor(score.rectTransform, 0.05f, 0.38f, 0.95f, 0.54f);

        Button playAgain = CreateButton("PlayAgainButton", box.transform, "Jugar otra vez");
        Anchor(playAgain.GetComponent<RectTransform>(), 0.27f, 0.09f, 0.73f, 0.28f);
        UnityEventTools.AddPersistentListener(playAgain.onClick, endPanel.PlayAgain);

        SerializedObject so = new SerializedObject(endPanel);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.FindProperty("resultText").objectReferenceValue = result;
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until the match ends
    }

    // ---------- UI helpers ----------

    private static Transform CreateOverlayCanvas(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return go.transform;
    }

    /// <summary>With the new Input System only, the UI needs an InputSystemUIInputModule.</summary>
    private static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    private static GameObject CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = CreateRect(name, parent);
        Image image = go.AddComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"); // rounded corners
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Text that shrinks to fit its box (auto size), centred, white.</summary>
    private static TMP_Text CreateText(string name, Transform parent, string text, float maxSize, FontStyles style)
    {
        GameObject go = CreateRect(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 10f;
        tmp.fontSizeMax = maxSize;
        tmp.fontSize = maxSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = style;
        tmp.color = Color.white;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false; // texts must not block clicks
        return tmp;
    }

    private static Button CreateButton(string name, Transform parent, string label)
    {
        Image image = CreateImage(name, parent, ButtonColor);
        image.raycastTarget = true; // the button must receive clicks
        Button button = image.gameObject.AddComponent<Button>();

        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        button.colors = colors;

        TMP_Text text = CreateText("Label", image.transform, label, 56f, FontStyles.Bold);
        Stretch(text.rectTransform, 6f);
        return button;
    }

    private static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }

    /// <summary>Anchors a rect to a fraction of its parent (0..1 on each axis), with no extra offset.</summary>
    private static void Anchor(RectTransform rect, float minX, float minY, float maxX, float maxY)
    {
        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void DestroyIfExists(string name)
    {
        GameObject old = GameObject.Find(name);
        if (old != null) Object.DestroyImmediate(old);
    }

    /// <summary>World-space bounds of the visible meshes of an object.</summary>
    private static Bounds GetMeshBounds(GameObject go)
    {
        Bounds result = new Bounds();
        bool hasAny = false;
        foreach (MeshFilter filter in go.GetComponentsInChildren<MeshFilter>())
        {
            if (filter.sharedMesh == null) continue;
            Bounds local = filter.sharedMesh.bounds;
            Matrix4x4 toWorld = filter.transform.localToWorldMatrix;
            for (int i = 0; i < 8; i++)
            {
                Vector3 sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
                Vector3 corner = toWorld.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, sign));
                if (!hasAny) { result = new Bounds(corner, Vector3.zero); hasAny = true; }
                else result.Encapsulate(corner);
            }
        }
        return result;
    }
}
