// Descripción: herramienta de editor que monta la interfaz de la F4: en la escena Game, el HUD como
//              videomarcador dentro de la pantalla del estadio (Canvas en el mundo), la pantalla final y la
//              pausa (Canvas superpuesto); y la escena MainMenu con el estadio de fondo, el logo en el
//              videomarcador y las escenas en la build.

using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Monta la interfaz de la partida desde el menú Chapas › Montar UI de partida (F4). Es repetible:
/// borra la interfaz anterior y la vuelve a crear. La primera vez importa los recursos básicos de
/// TextMeshPro y pide que se vuelva a ejecutar.
/// </summary>
public static class SceneSetupF4
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    internal const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string HomePrefabPath = "Assets/Prefabs/Chapa.prefab";
    private const string AwayPrefabPath = "Assets/Prefabs/Chapa_Away.prefab";
    private const string BallPrefabPath = "Assets/Prefabs/Ball.prefab";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string ScoreboardPath = "Stadium3D/Scoreboard";

    // Part of the scoreboard model that is the blue screen (the rest is the orange frame)
    private const float ScreenWidthFraction = 0.86f; // measured: blue screen 6.5 x 3.3 of a 7.2 x 3.7 model
    private const float ScreenHeightFraction = 0.83f;
    private const float ScreenCenterOffset = 0f;    // fraction of the height, positive = lower
    private const float ScreenFrontOffset = 0.03f;  // in front of the model so it is never hidden
    private const float CanvasWidth = 1000f;        // canvas units across the screen

    // Palette: stadium screen (internal: the other setup tools use the same style and helpers)
    internal static readonly Color ScreenGlow = new Color(0.25f, 0.65f, 1f, 0.7f);
    internal static readonly Color ScreenColor = new Color(0.03f, 0.06f, 0.15f, 1f);
    private static readonly Color HomeColor = new Color(0.3f, 0.62f, 1f);
    private static readonly Color AwayColor = new Color(1f, 0.32f, 0.28f);
    internal static readonly Color SoftWhite = new Color(1f, 1f, 1f, 0.12f);
    internal static readonly Color OverlayColor = new Color(0f, 0.02f, 0.08f, 0.65f);
    internal static readonly Color ButtonColor = new Color(0.95f, 0.45f, 0.15f); // orange, like the pack's goals
    internal static readonly Color SecondaryButtonColor = new Color(0.16f, 0.3f, 0.55f);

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
        BuildPauseMenu(overlay, gm);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF4] UI de partida montada: videomarcador en el estadio, pantalla final y pausa.");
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
        GameObject canvasGo = CreateScoreboardCanvas("ScoreboardHUD", scoreboard);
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
        Image homeCrest = CreateCrest("HomeCrest", homeHighlight.transform);
        Anchor(homeCrest.rectTransform, 0.05f, 0.37f, 0.95f, 0.97f);
        TMP_Text homeName = CreateText("HomeName", homeHighlight.transform, "HOME", 90f, FontStyles.Bold);
        Anchor(homeName.rectTransform, 0.03f, 0.1f, 0.97f, 0.36f);
        Image homeBar = CreateImage("HomeBar", homeHighlight.transform, HomeColor);
        Anchor(homeBar.rectTransform, 0.1f, 0.03f, 0.9f, 0.08f);

        // Score (centre)
        TMP_Text score = CreateText("ScoreText", screen.transform, "0 - 0", 260f, FontStyles.Bold);
        Anchor(score.rectTransform, 0.31f, 0.2f, 0.69f, 0.76f);

        // Away block (right)
        Image awayHighlight = CreateImage("AwayHighlight", screen.transform, new Color(AwayColor.r, AwayColor.g, AwayColor.b, 0.22f));
        Anchor(awayHighlight.rectTransform, 0.70f, 0.24f, 0.97f, 0.74f);
        Image awayCrest = CreateCrest("AwayCrest", awayHighlight.transform);
        Anchor(awayCrest.rectTransform, 0.05f, 0.37f, 0.95f, 0.97f);
        TMP_Text awayName = CreateText("AwayName", awayHighlight.transform, "AWAY", 90f, FontStyles.Bold);
        Anchor(awayName.rectTransform, 0.03f, 0.1f, 0.97f, 0.36f);
        Image awayBar = CreateImage("AwayBar", awayHighlight.transform, AwayColor);
        Anchor(awayBar.rectTransform, 0.1f, 0.03f, 0.9f, 0.08f);

        // Turn countdown (bottom centre)
        Image timerPill = CreateImage("TimerPill", screen.transform, SoftWhite);
        Anchor(timerPill.rectTransform, 0.42f, 0.03f, 0.58f, 0.21f);
        TMP_Text timer = CreateText("TimerText", timerPill.transform, "15", 80f, FontStyles.Bold);
        Stretch(timer.rectTransform, 0f);

        // Turns left, under each team block
        TMP_Text homeTurns = CreateText("HomeTurnsText", screen.transform, "TURNOS 15", 56f, FontStyles.Bold);
        Anchor(homeTurns.rectTransform, 0.03f, 0.05f, 0.30f, 0.20f);
        TMP_Text awayTurns = CreateText("AwayTurnsText", screen.transform, "TURNOS 15", 56f, FontStyles.Bold);
        Anchor(awayTurns.rectTransform, 0.70f, 0.05f, 0.97f, 0.20f);

        // Goal animation: the whole screen in the scorer's colour, with its crest on the left.
        // The names, colours and crests here are placeholders: HUD replaces them with the TeamData.
        Image goalBackground = CreateImage("GoalOverlay", root, HomeColor);
        Stretch(goalBackground.rectTransform, 8f);
        Image goalCrest = CreateCrest("GoalCrest", goalBackground.transform);
        Anchor(goalCrest.rectTransform, 0.03f, 0.08f, 0.35f, 0.92f);
        TMP_Text goalText = CreateText("GoalText", goalBackground.transform, "¡GOL!", 300f, FontStyles.Bold);
        Anchor(goalText.rectTransform, 0.37f, 0.34f, 0.95f, 0.94f);
        goalText.outlineWidth = 0.15f;
        goalText.outlineColor = new Color32(0, 0, 0, 160);
        TMP_Text goalTeam = CreateText("GoalTeamText", goalBackground.transform, "HOME", 110f, FontStyles.Bold);
        Anchor(goalTeam.rectTransform, 0.37f, 0.08f, 0.95f, 0.36f);

        SerializedObject so = new SerializedObject(hud);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("homeNameText").objectReferenceValue = homeName;
        so.FindProperty("awayNameText").objectReferenceValue = awayName;
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.FindProperty("turnText").objectReferenceValue = turn;
        so.FindProperty("timerText").objectReferenceValue = timer;
        so.FindProperty("homeTurnsText").objectReferenceValue = homeTurns;
        so.FindProperty("awayTurnsText").objectReferenceValue = awayTurns;
        so.FindProperty("homeHighlight").objectReferenceValue = homeHighlight;
        so.FindProperty("homeCrest").objectReferenceValue = homeCrest;
        so.FindProperty("homeBar").objectReferenceValue = homeBar;
        so.FindProperty("awayHighlight").objectReferenceValue = awayHighlight;
        so.FindProperty("awayCrest").objectReferenceValue = awayCrest;
        so.FindProperty("awayBar").objectReferenceValue = awayBar;
        so.FindProperty("goalOverlay").objectReferenceValue = goalBackground.gameObject;
        so.FindProperty("goalBackground").objectReferenceValue = goalBackground;
        so.FindProperty("goalText").objectReferenceValue = goalText;
        so.FindProperty("goalTeamText").objectReferenceValue = goalTeam;
        so.FindProperty("goalCrest").objectReferenceValue = goalCrest;
        so.ApplyModifiedProperties();

        goalBackground.gameObject.SetActive(false); // only shown while a goal is celebrated
    }

    /// <summary>
    /// Creates a world-space canvas over the blue screen of the stadium scoreboard (shared by the
    /// match HUD and the menu logo). The scoreboard faces the camera (south, -Y) and "up" on screen is the sky (-Z).
    /// </summary>
    private static GameObject CreateScoreboardCanvas(string name, GameObject scoreboard)
    {
        Bounds b = GetMeshBounds(scoreboard);
        float width = b.size.x * ScreenWidthFraction;
        float height = b.size.z * ScreenHeightFraction;
        Vector3 center = new Vector3(b.center.x, b.min.y - ScreenFrontOffset, b.center.z + ScreenCenterOffset * b.size.z);

        GameObject canvasGo = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvasGo.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f;

        RectTransform rect = canvasGo.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(CanvasWidth, CanvasWidth * height / width);
        rect.position = center;
        rect.rotation = Quaternion.LookRotation(Vector3.up, Vector3.back); // faces the camera, text reads left to right
        rect.localScale = Vector3.one * (width / CanvasWidth);
        return canvasGo;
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
        Anchor(score.rectTransform, 0.22f, 0.37f, 0.78f, 0.53f);

        // One crest at each side of the score
        Image homeCrest = CreateCrest("HomeCrest", box.transform);
        Anchor(homeCrest.rectTransform, 0.05f, 0.33f, 0.21f, 0.57f);
        Image awayCrest = CreateCrest("AwayCrest", box.transform);
        Anchor(awayCrest.rectTransform, 0.79f, 0.33f, 0.95f, 0.57f);

        Button playAgain = CreateButton("PlayAgainButton", box.transform, "Jugar otra vez", ButtonColor);
        Anchor(playAgain.GetComponent<RectTransform>(), 0.06f, 0.09f, 0.56f, 0.28f);
        UnityEventTools.AddPersistentListener(playAgain.onClick, endPanel.PlayAgain);

        Button menu = CreateButton("MenuButton", box.transform, "Menú", SecondaryButtonColor);
        Anchor(menu.GetComponent<RectTransform>(), 0.6f, 0.09f, 0.94f, 0.28f);
        UnityEventTools.AddPersistentListener(menu.onClick, endPanel.GoToMenu);

        SerializedObject so = new SerializedObject(endPanel);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.FindProperty("resultText").objectReferenceValue = result;
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.FindProperty("homeCrest").objectReferenceValue = homeCrest;
        so.FindProperty("awayCrest").objectReferenceValue = awayCrest;
        so.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until the match ends
    }

    // ---------- Pause menu (screen overlay) ----------

    private static void BuildPauseMenu(Transform canvas, GameManager gm)
    {
        // Small hint so the players know the pause exists
        TMP_Text hint = CreateText("PauseHint", canvas, "Esc  ·  Pausa", 30f, FontStyles.Bold);
        hint.color = new Color(1f, 1f, 1f, 0.55f);
        hint.alignment = TextAlignmentOptions.Left;
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(0f, 0f);
        hint.rectTransform.pivot = new Vector2(0f, 0f);
        hint.rectTransform.anchoredPosition = new Vector2(30f, 20f);
        hint.rectTransform.sizeDelta = new Vector2(300f, 50f);

        GameObject pauseGo = CreateRect("PauseMenu", canvas);
        Stretch(pauseGo.GetComponent<RectTransform>(), 0f);
        PauseMenu pause = pauseGo.AddComponent<PauseMenu>();

        Image panel = CreateImage("Panel", pauseGo.transform, OverlayColor);
        panel.raycastTarget = true; // blocks clicks to anything behind while paused
        Stretch(panel.rectTransform, 0f);

        Image glow = CreateImage("Glow", panel.transform, ScreenGlow);
        Place(glow.rectTransform, Vector2.zero, new Vector2(640f, 660f));
        Image box = CreateImage("Box", glow.transform, ScreenColor);
        Stretch(box.rectTransform, 8f);

        TMP_Text title = CreateText("TitleText", box.transform, "PAUSA", 110f, FontStyles.Bold);
        Anchor(title.rectTransform, 0.05f, 0.76f, 0.95f, 0.95f);

        Button resume = CreateButton("ResumeButton", box.transform, "Continuar", ButtonColor);
        Anchor(resume.GetComponent<RectTransform>(), 0.14f, 0.52f, 0.86f, 0.68f);
        UnityEventTools.AddPersistentListener(resume.onClick, pause.Resume);

        Button restart = CreateButton("RestartButton", box.transform, "Reiniciar", SecondaryButtonColor);
        Anchor(restart.GetComponent<RectTransform>(), 0.14f, 0.31f, 0.86f, 0.47f);
        UnityEventTools.AddPersistentListener(restart.onClick, pause.Restart);

        Button menu = CreateButton("MenuButton", box.transform, "Menú", SecondaryButtonColor);
        Anchor(menu.GetComponent<RectTransform>(), 0.14f, 0.1f, 0.86f, 0.26f);
        UnityEventTools.AddPersistentListener(menu.onClick, pause.GoToMenu);

        SerializedObject so = new SerializedObject(pause);
        so.FindProperty("gameManager").objectReferenceValue = gm;
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until Esc is pressed
    }

    // ---------- Main menu scene ----------

    /// <summary>
    /// Crea la escena MainMenu con una copia del estadio de la escena Game de fondo, una cámara que se
    /// balancea, el título y los botones Jugar y Salir. Pone MainMenu y Game en la build, en ese orden.
    /// </summary>
    [MenuItem("Chapas/Montar menú principal (F4)")]
    public static void SetupMainMenu()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF4] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EnsureTmpEssentials()) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene game = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        Scene menu = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

        // Background: copies of the stadium objects of the Game scene
        string[] backgroundObjects = { "Main Camera", "Sun", "Stadium3D", "Goals3D", "Flags3D" };
        GameObject camera = null;
        foreach (string objectName in backgroundObjects)
        {
            GameObject source = FindRootObject(game, objectName);
            if (source == null) { Debug.LogWarning($"[SceneSetupF4] No se encuentra {objectName} en Game."); continue; }

            GameObject copy = Object.Instantiate(source);
            copy.name = objectName;
            SceneManager.MoveGameObjectToScene(copy, menu);
            if (objectName == "Main Camera") camera = copy;
        }
        if (camera != null)
        {
            MatchCamera matchCamera = camera.GetComponent<MatchCamera>();
            if (matchCamera != null) Object.DestroyImmediate(matchCamera); // the menu has no match to follow
            camera.AddComponent<MenuCamera>().ApplyPose(0f); // saved already framed like at the start
        }

        SceneManager.SetActiveScene(menu);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.7f);

        // A few players and the ball, just for decoration (no GameManager: nothing moves them)
        PlaceDecoration(HomePrefabPath, menu, new Vector2(-1.6f, -0.4f));
        PlaceDecoration(AwayPrefabPath, menu, new Vector2(1.6f, -0.4f));
        PlaceDecoration(BallPrefabPath, menu, new Vector2(0f, -1.2f));

        CreateEventSystem(); // the Game scene is also open, so do not reuse its EventSystem
        BuildMainMenuUi();

        GameObject menuStadium = FindRootObject(menu, "Stadium3D");
        Transform menuScoreboard = menuStadium != null ? menuStadium.transform.Find("Scoreboard") : null;
        if (menuScoreboard != null) BuildMenuLogo(menuScoreboard.gameObject, menu, camera != null ? camera.GetComponent<Camera>() : null);
        else Debug.LogWarning("[SceneSetupF4] No se encuentra el marcador del estadio en MainMenu: no se pone el logo.");

        EditorSceneManager.SaveScene(menu, MainMenuScenePath);
        EditorSceneManager.CloseScene(game, true);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuScenePath, true), // first scene of the build
            new EditorBuildSettingsScene(GameScenePath, true)
        };
        Debug.Log("[SceneSetupF4] Escena MainMenu creada y escenas en la build: MainMenu (0), Game (1).");
    }

    private static void BuildMainMenuUi()
    {
        Transform canvas = CreateOverlayCanvas("UI");
        MainMenu mainMenu = canvas.gameObject.AddComponent<MainMenu>();

        // The title now lives on the stadium scoreboard (BuildMenuLogo); here only a soft band behind the buttons
        Image bottomBand = CreateImage("BottomBand", canvas, new Color(0f, 0.02f, 0.08f, 0.55f));
        Anchor(bottomBand.rectTransform, 0f, 0f, 1f, 0.24f);
        bottomBand.sprite = null;

        Button play = CreateButton("PlayButton", canvas, "Jugar", ButtonColor);
        Anchor(play.GetComponent<RectTransform>(), 0.3f, 0.07f, 0.49f, 0.17f);
        UnityEventTools.AddPersistentListener(play.onClick, mainMenu.PlayGame);

        Button quit = CreateButton("QuitButton", canvas, "Salir", SecondaryButtonColor);
        Anchor(quit.GetComponent<RectTransform>(), 0.51f, 0.07f, 0.7f, 0.17f);
        UnityEventTools.AddPersistentListener(quit.onClick, mainMenu.QuitGame);

        TMP_Text credits = CreateText("CreditsText", canvas, "Arte 3D: Football Essentials 3D (Lightning Poly)", 24f, FontStyles.Normal);
        credits.color = new Color(1f, 1f, 1f, 0.5f);
        credits.alignment = TextAlignmentOptions.Right;
        Anchor(credits.rectTransform, 0.55f, 0.005f, 0.99f, 0.045f);

        // Screens that open over the menu
        SceneSetupF5.BuildTeamSelect(mainMenu);
        SceneSetupCredits.BuildCredits(mainMenu);
    }

    /// <summary>
    /// Logo of the game on the stadium scoreboard of the menu: "CHAPEO" with a gold gradient and an
    /// orange outline, the "27" on a bottle cap (a "chapa") and the subtitle underneath.
    /// </summary>
    private static void BuildMenuLogo(GameObject scoreboard, Scene menu, Camera menuCamera)
    {
        GameObject canvasGo = CreateScoreboardCanvas("ScoreboardLogo", scoreboard);
        canvasGo.GetComponent<Canvas>().worldCamera = menuCamera; // not Camera.main: the Game scene is also open
        SceneManager.MoveGameObjectToScene(canvasGo, menu);
        Transform root = canvasGo.transform;
        MenuLogo logo = canvasGo.AddComponent<MenuLogo>();

        // Same screen style as the match scoreboard
        Image glow = CreateImage("Glow", root, ScreenGlow);
        Stretch(glow.rectTransform, 0f);
        Image screen = CreateImage("Screen", root, ScreenColor);
        Stretch(screen.rectTransform, 8f);
        screen.gameObject.AddComponent<RectMask2D>(); // the light beams must not leave the screen

        // Two soft beams of light, like the floodlights crossing the screen
        Image beamLeft = CreateImage("BeamLeft", screen.transform, new Color(0.35f, 0.7f, 1f, 0.07f));
        beamLeft.sprite = null;
        Place(beamLeft.rectTransform, new Vector2(-230f, 0f), new Vector2(140f, 900f));
        beamLeft.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -28f);
        Image beamRight = CreateImage("BeamRight", screen.transform, new Color(0.35f, 0.7f, 1f, 0.07f));
        beamRight.sprite = null;
        Place(beamRight.rectTransform, new Vector2(120f, 0f), new Vector2(90f, 900f));
        beamRight.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -28f);

        // "CHAPEO": a dark shadow behind, then the title with a white-to-gold gradient and an orange outline
        TMP_Text shadow = CreateText("TitleShadow", screen.transform, "CHAPEO", 230f, FontStyles.Bold | FontStyles.Italic);
        Anchor(shadow.rectTransform, 0.03f, 0.34f, 0.66f, 0.9f);
        shadow.rectTransform.anchoredPosition = new Vector2(8f, -10f);
        shadow.color = new Color(0f, 0f, 0f, 0.55f);

        TMP_Text title = CreateText("TitleText", screen.transform, "CHAPEO", 230f, FontStyles.Bold | FontStyles.Italic);
        Anchor(title.rectTransform, 0.03f, 0.34f, 0.66f, 0.9f);
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(Color.white, Color.white, new Color(1f, 0.78f, 0.25f), new Color(1f, 0.78f, 0.25f));
        title.outlineWidth = 0.22f;
        title.outlineColor = new Color32(214, 84, 24, 255);

        // The "27" on a bottle cap: white rim, orange cap, darker centre
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Image cap = CreateImage("Cap", screen.transform, Color.white);
        cap.sprite = circle;
        cap.type = Image.Type.Simple;
        Place(cap.rectTransform, new Vector2(345f, 55f), new Vector2(250f, 250f));
        cap.rectTransform.anchorMin = cap.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        cap.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -12f);
        Image capOrange = CreateImage("CapColor", cap.transform, ButtonColor);
        capOrange.sprite = circle;
        capOrange.type = Image.Type.Simple;
        Stretch(capOrange.rectTransform, 14f);
        Image capInner = CreateImage("CapInner", capOrange.transform, new Color(0.8f, 0.3f, 0.08f));
        capInner.sprite = circle;
        capInner.type = Image.Type.Simple;
        Stretch(capInner.rectTransform, 22f);
        TMP_Text number = CreateText("Number", capInner.transform, "27", 150f, FontStyles.Bold);
        Stretch(number.rectTransform, 6f);
        number.outlineWidth = 0.15f;
        number.outlineColor = new Color32(90, 30, 5, 255);

        // Subtitle with wide letter spacing, between two thin lines
        TMP_Text subtitle = CreateText("SubtitleText", screen.transform, "FÚTBOL DE CHAPAS", 64f, FontStyles.Bold);
        Anchor(subtitle.rectTransform, 0.12f, 0.1f, 0.88f, 0.28f);
        subtitle.characterSpacing = 18f;
        subtitle.color = new Color(0.55f, 0.82f, 1f);
        Anchor(CreateImage("LineLeft", screen.transform, ScreenGlow).rectTransform, 0.03f, 0.185f, 0.11f, 0.195f);
        Anchor(CreateImage("LineRight", screen.transform, ScreenGlow).rectTransform, 0.89f, 0.185f, 0.97f, 0.195f);

        SerializedObject so = new SerializedObject(logo);
        so.FindProperty("cap").objectReferenceValue = cap.rectTransform;
        so.FindProperty("glow").objectReferenceValue = glow;
        so.ApplyModifiedProperties();
    }

    private static void PlaceDecoration(string prefabPath, Scene scene, Vector2 position)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) return;
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        instance.transform.position = new Vector3(position.x, position.y, 0f);
    }

    private static GameObject FindRootObject(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name) return root;
        }
        return null;
    }

    // ---------- UI helpers ----------

    internal static Transform CreateOverlayCanvas(string name)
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
        CreateEventSystem();
    }

    private static void CreateEventSystem()
    {
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    internal static GameObject CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    internal static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = CreateRect(name, parent);
        Image image = go.AddComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"); // rounded corners
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Empty image for a team crest: keeps its proportions; the sprite is set at runtime.</summary>
    internal static Image CreateCrest(string name, Transform parent)
    {
        Image image = CreateImage(name, parent, Color.white);
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        return image;
    }

    /// <summary>Text that shrinks to fit its box (auto size), centred, white.</summary>
    internal static TMP_Text CreateText(string name, Transform parent, string text, float maxSize, FontStyles style)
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

    internal static Button CreateButton(string name, Transform parent, string label, Color color)
    {
        Image image = CreateImage(name, parent, color);
        image.raycastTarget = true; // the button must receive clicks
        Button button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None; // the hover effect animates scale and colour instead
        image.gameObject.AddComponent<ButtonHoverEffect>();

        TMP_Text text = CreateText("Label", image.transform, label, 56f, FontStyles.Bold);
        Stretch(text.rectTransform, 6f);
        return button;
    }

    internal static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }

    /// <summary>Anchors a rect to a fraction of its parent (0..1 on each axis), with no extra offset.</summary>
    internal static void Anchor(RectTransform rect, float minX, float minY, float maxX, float maxY)
    {
        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    internal static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    internal static void DestroyIfExists(string name)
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
