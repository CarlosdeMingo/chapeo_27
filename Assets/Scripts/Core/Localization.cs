// Descripción: idioma actual del juego y traducción de los textos (del español al idioma elegido).

using System;
using UnityEngine;

/// <summary>
/// Punto único de traducción. Los textos se escriben en español en el código y en las escenas; este
/// sistema usa ese texto como clave y devuelve su traducción del idioma actual, que se busca en el
/// asset Resources/LocalizationTable. Un texto que no está en la tabla se queda en español, así que
/// olvidar uno nunca rompe nada. El idioma se guarda en PlayerPrefs y avisa con un evento al cambiar
/// (patrón Observer), para que los textos ya visibles se actualicen solos.
/// </summary>
public static class Localization
{
    private const string LanguageKey = "language";
    private const string TableResource = "LocalizationTable";

    private static LocalizationTable table;
    private static bool isLoaded;
    private static Language current;

    /// <summary>Se lanza al cambiar de idioma.</summary>
    public static event Action OnLanguageChanged;

    /// <summary>Idioma actual.</summary>
    public static Language Current
    {
        get
        {
            Load();
            return current;
        }
    }

    /// <summary>
    /// The project has domain reload disabled: static fields keep their values between Play runs.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        table = null;
        isLoaded = false;
        OnLanguageChanged = null;
    }

    /// <summary>
    /// Cambia el idioma, lo guarda para la próxima vez y avisa a los textos.
    /// </summary>
    /// <param name="language">Idioma elegido.</param>
    public static void SetLanguage(Language language)
    {
        Load();
        if (current == language) return;

        current = language;
        PlayerPrefs.SetInt(LanguageKey, (int)language);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    /// <summary>
    /// Traduce un texto escrito en español al idioma actual.
    /// </summary>
    /// <param name="spanish">Texto en español, tal cual aparece en el juego.</param>
    /// <returns>El texto traducido, o el mismo texto si no hay traducción.</returns>
    public static string Translate(string spanish)
    {
        Load();
        if (current == Language.Spanish || table == null || string.IsNullOrEmpty(spanish)) return spanish;
        return table.TryGetEnglish(spanish, out string english) ? english : spanish;
    }

    /// <summary>
    /// Traduce una plantilla con huecos ({0}, {1}...) y la rellena, por ejemplo "TURNO DE {0}".
    /// </summary>
    /// <param name="spanishTemplate">Plantilla en español.</param>
    /// <param name="args">Valores de los huecos.</param>
    /// <returns>El texto traducido y rellenado.</returns>
    public static string Format(string spanishTemplate, params object[] args)
    {
        return string.Format(Translate(spanishTemplate), args);
    }

    private static void Load()
    {
        if (isLoaded) return;
        isLoaded = true;
        table = Resources.Load<LocalizationTable>(TableResource);
        current = (Language)PlayerPrefs.GetInt(LanguageKey, (int)Language.Spanish);
    }
}
