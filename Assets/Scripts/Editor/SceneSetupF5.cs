// Descripción: herramienta de editor que añade la pantalla de selección de equipos a la escena MainMenu.

using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta la selección de equipos desde el menú Chapas › Montar selección de equipos (F5). Es repetible y
/// solo toca esa pantalla: el resto de MainMenu (luces, posprocesado, logo) queda igual.
/// SceneSetupF4 también la usa al rehacer el menú, para que la pantalla no se pierda.
/// </summary>
public static class SceneSetupF5
{
    private const string TeamsFolder = "Assets/ScriptableObjects/Teams";
    private const string RootName = "TeamSelect";

    /// <summary>
    /// Abre MainMenu, crea la pantalla de selección (borrando la anterior si existe) y guarda la escena.
    /// </summary>
    [MenuItem("Chapas/Montar selección de equipos (F5)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF5] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(SceneSetupF4.MainMenuScenePath);
        MainMenu mainMenu = Object.FindAnyObjectByType<MainMenu>();
        if (mainMenu == null)
        {
            Debug.LogError("[SceneSetupF5] No hay MainMenu en la escena. Ejecuta antes Montar menú principal (F4).");
            return;
        }

        BuildTeamSelect(mainMenu);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF5] Selección de equipos montada en MainMenu.");
    }

    /// <summary>
    /// Crea la pantalla de selección como hija del Canvas del menú y, con ella, la de modo (F7) que la abre.
    /// </summary>
    /// <param name="mainMenu">Menú principal, que está en el Canvas.</param>
    public static void BuildTeamSelect(MainMenu mainMenu)
    {
        Transform old = mainMenu.transform.Find(RootName);
        if (old != null) Object.DestroyImmediate(old.gameObject);

        // TeamSelectUI lives on an always-active object; its child "Panel" is what gets shown and hidden
        GameObject root = SceneSetupF4.CreateRect(RootName, mainMenu.transform);
        SceneSetupF4.Stretch(root.GetComponent<RectTransform>(), 0f);
        TeamSelectUI teamSelect = root.AddComponent<TeamSelectUI>();

        Image panel = SceneSetupF4.CreateImage("Panel", root.transform, SceneSetupF4.OverlayColor);
        panel.sprite = null;
        panel.raycastTarget = true; // blocks clicks to the menu buttons behind
        SceneSetupF4.Stretch(panel.rectTransform, 0f);

        Image glow = SceneSetupF4.CreateImage("Glow", panel.transform, SceneSetupF4.ScreenGlow);
        SceneSetupF4.Place(glow.rectTransform, Vector2.zero, new Vector2(1500f, 880f));
        Image box = SceneSetupF4.CreateImage("Box", glow.transform, SceneSetupF4.ScreenColor);
        SceneSetupF4.Stretch(box.rectTransform, 8f);

        TMP_Text title = SceneSetupF4.CreateText("TitleText", box.transform, "ELIGE LOS EQUIPOS", 72f, FontStyles.Bold);
        SceneSetupF4.Anchor(title.rectTransform, 0.05f, 0.87f, 0.95f, 0.97f);

        // One card per side and "VS" in the middle
        TeamCard homeCard = BuildCard("HomeCard", box.transform, "JUGADOR 1", out Button homePrevious, out Button homeNext);
        SceneSetupF4.Anchor(homeCard.GetComponent<RectTransform>(), 0.03f, 0.2f, 0.44f, 0.85f);
        UnityEventTools.AddIntPersistentListener(homePrevious.onClick, teamSelect.ChangeHomeTeam, -1);
        UnityEventTools.AddIntPersistentListener(homeNext.onClick, teamSelect.ChangeHomeTeam, 1);

        TeamCard awayCard = BuildCard("AwayCard", box.transform, "JUGADOR 2", out Button awayPrevious, out Button awayNext);
        SceneSetupF4.Anchor(awayCard.GetComponent<RectTransform>(), 0.56f, 0.2f, 0.97f, 0.85f);
        UnityEventTools.AddIntPersistentListener(awayPrevious.onClick, teamSelect.ChangeAwayTeam, -1);
        UnityEventTools.AddIntPersistentListener(awayNext.onClick, teamSelect.ChangeAwayTeam, 1);

        TMP_Text versus = SceneSetupF4.CreateText("VersusText", box.transform, "VS", 90f, FontStyles.Bold | FontStyles.Italic);
        SceneSetupF4.Anchor(versus.rectTransform, 0.45f, 0.45f, 0.55f, 0.65f);

        Button back = SceneSetupF4.CreateButton("BackButton", box.transform, "Volver", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(back.GetComponent<RectTransform>(), 0.24f, 0.045f, 0.48f, 0.155f);
        UnityEventTools.AddPersistentListener(back.onClick, teamSelect.Close);

        Button start = SceneSetupF4.CreateButton("StartButton", box.transform, "¡A jugar!", SceneSetupF4.ButtonColor);
        SceneSetupF4.Anchor(start.GetComponent<RectTransform>(), 0.52f, 0.045f, 0.76f, 0.155f);
        UnityEventTools.AddPersistentListener(start.onClick, teamSelect.StartMatch);

        SerializedObject so = new SerializedObject(teamSelect);
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.FindProperty("homeCard").objectReferenceValue = homeCard;
        so.FindProperty("awayCard").objectReferenceValue = awayCard;
        AssignTeams(so.FindProperty("availableTeams"));
        so.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until a mode is chosen

        SceneSetupF7.BuildModeSelect(mainMenu, teamSelect); // its reference to this screen would be lost
    }

    private static TeamCard BuildCard(string name, Transform parent, string sideLabel, out Button previous, out Button next)
    {
        Image background = SceneSetupF4.CreateImage(name, parent, SceneSetupF4.SoftWhite);
        TeamCard card = background.gameObject.AddComponent<TeamCard>();
        Transform root = background.transform;

        TMP_Text side = SceneSetupF4.CreateText("SideText", root, sideLabel, 36f, FontStyles.Bold);
        side.color = new Color(1f, 1f, 1f, 0.6f);
        SceneSetupF4.Anchor(side.rectTransform, 0.05f, 0.9f, 0.95f, 0.98f);

        // Crest between the two arrows
        Image crest = SceneSetupF4.CreateCrest("Crest", root);
        SceneSetupF4.Anchor(crest.rectTransform, 0.2f, 0.44f, 0.8f, 0.89f);
        previous = SceneSetupF4.CreateButton("PreviousButton", root, "<", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(previous.GetComponent<RectTransform>(), 0.04f, 0.57f, 0.17f, 0.76f);
        next = SceneSetupF4.CreateButton("NextButton", root, ">", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(next.GetComponent<RectTransform>(), 0.83f, 0.57f, 0.96f, 0.76f);

        TMP_Text teamName = SceneSetupF4.CreateText("NameText", root, "EQUIPO", 64f, FontStyles.Bold);
        SceneSetupF4.Anchor(teamName.rectTransform, 0.05f, 0.31f, 0.95f, 0.43f);
        Image colorBar = SceneSetupF4.CreateImage("ColorBar", root, Color.white);
        SceneSetupF4.Anchor(colorBar.rectTransform, 0.2f, 0.285f, 0.8f, 0.3f);

        RectTransform massFill = BuildStatBar("Mass", root, "PESO", 0.19f);
        RectTransform powerFill = BuildStatBar("Power", root, "POTENCIA", 0.11f);
        RectTransform speedFill = BuildStatBar("Speed", root, "VELOCIDAD", 0.03f);

        SerializedObject so = new SerializedObject(card);
        so.FindProperty("ownerText").objectReferenceValue = side;
        so.FindProperty("background").objectReferenceValue = background;
        so.FindProperty("crest").objectReferenceValue = crest;
        so.FindProperty("nameText").objectReferenceValue = teamName;
        so.FindProperty("colorBar").objectReferenceValue = colorBar;
        so.FindProperty("massFill").objectReferenceValue = massFill;
        so.FindProperty("powerFill").objectReferenceValue = powerFill;
        so.FindProperty("speedFill").objectReferenceValue = speedFill;
        so.ApplyModifiedProperties();
        return card;
    }

    /// <summary>Label on the left and bar on the right. Returns the filled part of the bar.</summary>
    private static RectTransform BuildStatBar(string name, Transform parent, string label, float bottom)
    {
        TMP_Text text = SceneSetupF4.CreateText(name + "Text", parent, label, 32f, FontStyles.Bold);
        text.alignment = TextAlignmentOptions.Left;
        SceneSetupF4.Anchor(text.rectTransform, 0.07f, bottom, 0.4f, bottom + 0.065f);

        Image bar = SceneSetupF4.CreateImage(name + "Bar", parent, SceneSetupF4.SoftWhite);
        bar.sprite = null; // plain rectangle, so the fill matches the bar exactly
        SceneSetupF4.Anchor(bar.rectTransform, 0.43f, bottom + 0.015f, 0.93f, bottom + 0.05f);
        Image fill = SceneSetupF4.CreateImage("Fill", bar.transform, Color.white);
        fill.sprite = null;
        SceneSetupF4.Stretch(fill.rectTransform, 0f);
        return fill.rectTransform;
    }

    /// <summary>Puts every TeamData of the teams folder in the list.</summary>
    private static void AssignTeams(SerializedProperty list)
    {
        List<TeamData> teams = new List<TeamData>();
        foreach (string guid in AssetDatabase.FindAssets("t:TeamData", new[] { TeamsFolder }))
        {
            teams.Add(AssetDatabase.LoadAssetAtPath<TeamData>(AssetDatabase.GUIDToAssetPath(guid)));
        }
        if (teams.Count < 2) Debug.LogWarning($"[SceneSetupF5] Hay menos de 2 equipos en {TeamsFolder}.");

        list.arraySize = teams.Count;
        for (int i = 0; i < teams.Count; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = teams[i];
        }
    }
}
