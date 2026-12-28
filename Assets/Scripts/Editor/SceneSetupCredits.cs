// Descripción: herramienta de editor que añade el botón y la pantalla de créditos a la escena MainMenu.

using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta los créditos desde el menú Chapas › Montar créditos. Es repetible y no toca el resto del menú,
/// salvo que recoloca Jugar y Salir para dejar sitio al botón nuevo.
/// SceneSetupF4 también la usa al rehacer el menú, para que los créditos no se pierdan.
/// </summary>
public static class SceneSetupCredits
{
    private const string RootName = "Credits";
    private const string ButtonName = "CreditsButton";

    private static readonly Color LabelColor = new Color(0.55f, 0.82f, 1f);

    /// <summary>
    /// Abre MainMenu, crea los créditos (borrando los anteriores si existen) y guarda la escena.
    /// </summary>
    [MenuItem("Chapas/Montar créditos")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupCredits] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(SceneSetupF4.MainMenuScenePath);
        MainMenu mainMenu = Object.FindAnyObjectByType<MainMenu>();
        if (mainMenu == null)
        {
            Debug.LogError("[SceneSetupCredits] No hay MainMenu en la escena. Ejecuta antes Montar menú principal (F4).");
            return;
        }

        BuildCredits(mainMenu);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupCredits] Créditos montados en MainMenu.");
    }

    /// <summary>
    /// Crea el botón y la pantalla de créditos dentro del Canvas del menú.
    /// </summary>
    /// <param name="mainMenu">Menú principal, que está en el Canvas.</param>
    public static void BuildCredits(MainMenu mainMenu)
    {
        Transform canvas = mainMenu.transform;
        DestroyChild(canvas, RootName);
        DestroyChild(canvas, ButtonName);

        CreditsUI credits = BuildScreen(canvas);
        BuildMenuButton(canvas, credits);
    }

    private static void BuildMenuButton(Transform canvas, CreditsUI credits)
    {
        Transform play = canvas.Find("PlayButton");
        Transform quit = canvas.Find("QuitButton");

        Button button = SceneSetupF4.CreateButton(ButtonName, canvas, "Créditos", SceneSetupF4.SecondaryButtonColor);
        UnityEventTools.AddPersistentListener(button.onClick, credits.Open);
        if (play != null)
        {
            button.transform.SetSiblingIndex(play.GetSiblingIndex() + 1); // behind the screens that cover the menu
            SceneSetupF4.Anchor(play.GetComponent<RectTransform>(), 0.22f, 0.07f, 0.4f, 0.17f);
        }
        SceneSetupF4.Anchor(button.GetComponent<RectTransform>(), 0.41f, 0.07f, 0.59f, 0.17f);
        if (quit != null) SceneSetupF4.Anchor(quit.GetComponent<RectTransform>(), 0.6f, 0.07f, 0.78f, 0.17f);
    }

    private static CreditsUI BuildScreen(Transform canvas)
    {
        // CreditsUI lives on an always-active object; its child "Panel" is what gets shown and hidden
        GameObject root = SceneSetupF4.CreateRect(RootName, canvas);
        SceneSetupF4.Stretch(root.GetComponent<RectTransform>(), 0f);
        CreditsUI credits = root.AddComponent<CreditsUI>();

        Image panel = SceneSetupF4.CreateImage("Panel", root.transform, SceneSetupF4.OverlayColor);
        panel.sprite = null;
        panel.raycastTarget = true; // blocks clicks to the menu buttons behind
        SceneSetupF4.Stretch(panel.rectTransform, 0f);

        Image glow = SceneSetupF4.CreateImage("Glow", panel.transform, SceneSetupF4.ScreenGlow);
        SceneSetupF4.Place(glow.rectTransform, Vector2.zero, new Vector2(1100f, 1060f));
        Image box = SceneSetupF4.CreateImage("Box", glow.transform, SceneSetupF4.ScreenColor);
        SceneSetupF4.Stretch(box.rectTransform, 8f);

        TMP_Text title = SceneSetupF4.CreateText("TitleText", box.transform, "CRÉDITOS", 72f, FontStyles.Bold);
        SceneSetupF4.Anchor(title.rectTransform, 0.05f, 0.905f, 0.95f, 0.975f);

        CreateLabel(box.transform, "DESARROLLO", 0.855f);
        CreateName(box.transform, "Jorge Beltrán Zamora", 0.8f);
        CreateName(box.transform, "Carlos de Mingo Domínguez", 0.745f);

        CreateLabel(box.transform, "PROFESOR", 0.7f);
        CreateName(box.transform, "Arturo Serrano Martínez", 0.645f);

        CreateLabel(box.transform, "ARTE 3D", 0.6f);
        CreateName(box.transform, "Football Essentials 3D (Lightning Poly)", 0.545f);
        Button artLink = SceneSetupF4.CreateButton("ArtLinkButton", box.transform,
            "lightning-poly.itch.io/football-essentials-3d", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(artLink.GetComponent<RectTransform>(), 0.18f, 0.497f, 0.82f, 0.54f);
        UnityEventTools.AddPersistentListener(artLink.onClick, credits.OpenArtPage);

        CreateLabel(box.transform, "ESCUDOS", 0.45f);
        CreateName(box.transform, "Team Badges (mikobrzu)", 0.395f);
        Button badgesLink = SceneSetupF4.CreateButton("BadgesLinkButton", box.transform,
            "mikobrzu.itch.io/team-badges-original-pixel-art", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(badgesLink.GetComponent<RectTransform>(), 0.18f, 0.347f, 0.82f, 0.39f);
        UnityEventTools.AddPersistentListener(badgesLink.onClick, credits.OpenBadgesPage);

        CreateLabel(box.transform, "SONIDO", 0.3f);
        CreateName(box.transform, "Kenney  ·  Freesound: strongbot, FoolBoyMedia, FlatHill, craigsmith", 0.245f);

        CreateLabel(box.transform, "ASISTENTE DE IA", 0.2f);
        CreateName(box.transform, "Claude (Anthropic)", 0.145f);

        Button back = SceneSetupF4.CreateButton("BackButton", box.transform, "Volver", SceneSetupF4.ButtonColor);
        SceneSetupF4.Anchor(back.GetComponent<RectTransform>(), 0.38f, 0.02f, 0.62f, 0.1f);
        UnityEventTools.AddPersistentListener(back.onClick, credits.Close);

        SerializedObject so = new SerializedObject(credits);
        so.FindProperty("panelRoot").objectReferenceValue = panel.gameObject;
        so.ApplyModifiedProperties();

        panel.gameObject.SetActive(false); // hidden until "Créditos" is pressed
        return credits;
    }

    private static void CreateLabel(Transform parent, string text, float bottom)
    {
        TMP_Text label = SceneSetupF4.CreateText("Label", parent, text, 30f, FontStyles.Bold);
        label.color = LabelColor;
        label.characterSpacing = 8f;
        SceneSetupF4.Anchor(label.rectTransform, 0.05f, bottom, 0.95f, bottom + 0.04f);
    }

    private static void CreateName(Transform parent, string text, float bottom)
    {
        TMP_Text name = SceneSetupF4.CreateText("Name", parent, text, 44f, FontStyles.Bold);
        SceneSetupF4.Anchor(name.rectTransform, 0.05f, bottom, 0.95f, bottom + 0.055f);
    }

    private static void DestroyChild(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child != null) Object.DestroyImmediate(child.gameObject);
    }
}
