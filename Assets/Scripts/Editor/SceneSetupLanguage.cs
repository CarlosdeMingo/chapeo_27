// Descripción: herramienta de editor de los idiomas: crea la tabla de traducciones, pone el selector de idioma
//              en el menú principal y hace traducibles todos los textos de las escenas Game y MainMenu.

using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menú Chapas › Montar idiomas (F8). Se puede repetir: añade a la tabla las traducciones que falten
/// sin tocar las que ya se hayan corregido en el Inspector, y rehace el selector de idioma.
/// <see cref="SceneSetupF4"/> también llama a <see cref="BuildLanguageSelector"/> al rehacer el menú.
/// </summary>
public static class SceneSetupLanguage
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string ResourcesFolder = "Assets/Resources";
    private const string TablePath = ResourcesFolder + "/LocalizationTable.asset";
    private const string SelectorName = "LanguageSelector";

    /// <summary>
    /// Default translations: Spanish text exactly as it appears in the game, and its English version.
    /// Templates with {0} are filled in by the scripts (Localization.Format).
    /// </summary>
    private static readonly string[,] DefaultTranslations =
    {
        // Main menu
        { "Jugar", "Play" },
        { "Créditos", "Credits" },
        { "Salir", "Quit" },
        { "FÚTBOL DE CHAPAS", "BOTTLE CAP FOOTBALL" },
        { "Volver", "Back" },
        // Mode selection
        { "ELIGE EL MODO", "CHOOSE THE MODE" },
        { "1 JUGADOR CONTRA LA IA", "1 PLAYER VS THE AI" },
        { "Fácil", "Easy" },
        { "Medio", "Medium" },
        { "Difícil", "Hard" },
        { "EN EL MISMO ORDENADOR", "ON THE SAME COMPUTER" },
        { "2 jugadores", "2 players" },
        // Team selection
        { "ELIGE LOS EQUIPOS", "CHOOSE THE TEAMS" },
        { "JUGADOR 1", "PLAYER 1" },
        { "JUGADOR 2", "PLAYER 2" },
        { "TÚ", "YOU" },
        { "IA  ·  {0}", "AI  ·  {0}" },
        { "FÁCIL", "EASY" },
        { "MEDIO", "MEDIUM" },
        { "DIFÍCIL", "HARD" },
        { "EQUIPO", "TEAM" },
        { "PESO", "WEIGHT" },
        { "POTENCIA", "POWER" },
        { "VELOCIDAD", "SPEED" },
        { "¡A jugar!", "Let's play!" },
        // Credits
        { "CRÉDITOS", "CREDITS" },
        { "DESARROLLO", "DEVELOPMENT" },
        { "PROFESOR", "TEACHER" },
        { "ARTE 3D", "3D ART" },
        { "ESCUDOS", "BADGES" },
        { "SONIDO", "SOUND" },
        { "ASISTENTE DE IA", "AI ASSISTANT" },
        // Team names (written in Spanish in their TeamData assets)
        { "ABEJAS", "BEES" },
        { "HALCONES", "FALCONS" },
        { "REYES", "KINGS" },
        { "ROBLES", "OAKS" },
        { "ESPARTANOS", "SPARTANS" },
        { "MARTILLOS", "HAMMERS" },
        // Scoreboard
        { "TURNO DE {0}", "{0} TO PLAY" },
        { "GOL DE ORO  ·  TURNO DE {0}", "GOLDEN GOAL  ·  {0} TO PLAY" },
        { "FINAL DEL PARTIDO", "FULL TIME" },
        { "TURNOS {0}", "TURNS {0}" },
        { "¡GOL!", "GOAL!" },
        // End screen
        { "¡Gana {0}!", "{0} wins!" },
        { "¡Has ganado!", "You win!" },
        { "Has perdido", "You lose" },
        { "Empate", "Draw" },
        { "Jugar otra vez", "Play again" },
        { "Menú", "Menu" },
        // Pause
        { "Esc  ·  Pausa", "Esc  ·  Pause" },
        { "PAUSA", "PAUSED" },
        { "Continuar", "Resume" },
        { "Reiniciar", "Restart" },
        // Boosters (names and messages come from their assets)
        { "¡BOOSTER!", "BOOSTER!" },
        { "1 turno", "1 turn" },
        { "{0} turnos", "{0} turns" },
        { "HIELO", "ICE" },
        { "¡RONDA DE HIELO!", "ICE ROUND!" },
        { "TERREMOTO", "EARTHQUAKE" },
        { "¡TERREMOTO!", "EARTHQUAKE!" },
        { "TURBO", "TURBO" },
        { "¡TURBO!", "TURBO!" },
        { "GIGANTES", "GIANTS" },
        { "¡CHAPAS GIGANTES!", "GIANT CAPS!" },
    };

    /// <summary>
    /// Crea o completa la tabla de traducciones y deja traducibles las dos escenas.
    /// </summary>
    [MenuItem("Chapas/Montar idiomas (F8)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupLanguage] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        int added = UpdateTable();

        // Game: every text becomes translatable
        Scene game = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        int gameTexts = AddLocalizedTexts(game);
        EditorSceneManager.MarkSceneDirty(game);
        EditorSceneManager.SaveScene(game);

        // Main menu: texts, the language selector, no credit line in the corner and the fixed surname
        Scene menu = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        Transform canvas = FindRoot(menu, "UI");
        if (canvas != null)
        {
            Transform oldCredit = canvas.Find("CreditsText");
            if (oldCredit != null) Object.DestroyImmediate(oldCredit.gameObject); // credited in the credits screen
            BuildLanguageSelector(canvas);
        }
        else
        {
            Debug.LogWarning("[SceneSetupLanguage] No hay Canvas UI en MainMenu: no se pone el selector de idioma.");
        }
        FixText(menu, "Arturo Serrano Martinez", "Arturo Serrano Martínez");
        int menuTexts = AddLocalizedTexts(menu);
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        Debug.Log($"[SceneSetupLanguage] Idiomas montados: {added} traducciones nuevas en la tabla, " +
                  $"{gameTexts} textos nuevos traducibles en Game y {menuTexts} en MainMenu.");
    }

    /// <summary>
    /// Pone los botones ESPAÑOL / ENGLISH arriba a la derecha del Canvas del menú. Lo usa también
    /// SceneSetupF4 al rehacer el menú.
    /// </summary>
    /// <param name="canvas">Canvas superpuesto del menú principal.</param>
    internal static void BuildLanguageSelector(Transform canvas)
    {
        Transform old = canvas.Find(SelectorName);
        if (old != null) Object.DestroyImmediate(old.gameObject);

        GameObject root = SceneSetupF4.CreateRect(SelectorName, canvas);
        SceneSetupF4.Anchor(root.GetComponent<RectTransform>(), 0.755f, 0.915f, 0.985f, 0.975f);
        LanguageSelector selector = root.AddComponent<LanguageSelector>();

        // Each language is written in its own language, so these two labels are never translated
        Button spanish = SceneSetupF4.CreateButton("SpanishButton", root.transform, "ESPAÑOL", SceneSetupF4.ButtonColor);
        SceneSetupF4.Anchor(spanish.GetComponent<RectTransform>(), 0f, 0f, 0.48f, 1f);
        UnityEventTools.AddPersistentListener(spanish.onClick, selector.ChooseSpanish);

        Button english = SceneSetupF4.CreateButton("EnglishButton", root.transform, "ENGLISH", SceneSetupF4.SecondaryButtonColor);
        SceneSetupF4.Anchor(english.GetComponent<RectTransform>(), 0.52f, 0f, 1f, 1f);
        UnityEventTools.AddPersistentListener(english.onClick, selector.ChooseEnglish);

        SerializedObject so = new SerializedObject(selector);
        so.FindProperty("spanishButton").objectReferenceValue = spanish.GetComponent<Image>();
        so.FindProperty("englishButton").objectReferenceValue = english.GetComponent<Image>();
        so.FindProperty("selectedColor").colorValue = SceneSetupF4.ButtonColor;
        so.FindProperty("normalColor").colorValue = SceneSetupF4.SecondaryButtonColor;
        so.ApplyModifiedProperties();
    }

    /// <summary>Creates the table if needed and adds the missing translations (edited ones are kept).</summary>
    private static int UpdateTable()
    {
        if (!AssetDatabase.IsValidFolder(ResourcesFolder)) AssetDatabase.CreateFolder("Assets", "Resources");

        LocalizationTable table = AssetDatabase.LoadAssetAtPath<LocalizationTable>(TablePath);
        if (table == null)
        {
            table = ScriptableObject.CreateInstance<LocalizationTable>();
            AssetDatabase.CreateAsset(table, TablePath);
        }

        var known = new Dictionary<string, LocalizationTable.Entry>();
        foreach (LocalizationTable.Entry entry in table.Entries)
        {
            if (!string.IsNullOrEmpty(entry.spanish)) known[entry.spanish] = entry;
        }

        int added = 0;
        for (int i = 0; i < DefaultTranslations.GetLength(0); i++)
        {
            string spanish = DefaultTranslations[i, 0];
            string english = DefaultTranslations[i, 1];
            if (known.TryGetValue(spanish, out LocalizationTable.Entry existing))
            {
                if (string.IsNullOrEmpty(existing.english)) existing.english = english;
                continue;
            }
            table.Entries.Add(new LocalizationTable.Entry { spanish = spanish, english = english });
            added++;
        }

        EditorUtility.SetDirty(table);
        AssetDatabase.SaveAssets();
        return added;
    }

    /// <summary>Adds LocalizedText to every text of the scene that does not have it yet (hidden panels included).</summary>
    private static int AddLocalizedTexts(Scene scene)
    {
        int count = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.GetComponent<LocalizedText>() != null) continue;
                text.gameObject.AddComponent<LocalizedText>();
                count++;
            }
        }
        return count;
    }

    private static void FixText(Scene scene, string wrong, string right)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.text != wrong) continue;
                text.text = right;
                EditorUtility.SetDirty(text);
            }
        }
    }

    private static Transform FindRoot(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name) return root.transform;
        }
        return null;
    }
}
