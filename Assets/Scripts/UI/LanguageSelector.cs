// Descripción: selector de idioma del menú principal: un botón para español y otro para inglés.

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dos botones (ESPAÑOL / ENGLISH). El del idioma actual se pinta del color principal y el otro del
/// secundario. Solo cambia el idioma en Localization; los textos se actualizan solos.
/// </summary>
public class LanguageSelector : MonoBehaviour
{
    [SerializeField] private Image spanishButton;
    [SerializeField] private Image englishButton;
    [SerializeField] private Color selectedColor = new Color(0.95f, 0.45f, 0.15f);
    [SerializeField] private Color normalColor = new Color(0.16f, 0.3f, 0.55f);

    private void OnEnable()
    {
        Localization.OnLanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.OnLanguageChanged -= Refresh;
    }

    /// <summary>Pone el juego en español. Lo llama el botón "ESPAÑOL".</summary>
    public void ChooseSpanish()
    {
        Localization.SetLanguage(Language.Spanish);
    }

    /// <summary>Pone el juego en inglés. Lo llama el botón "ENGLISH".</summary>
    public void ChooseEnglish()
    {
        Localization.SetLanguage(Language.English);
    }

    private void Refresh()
    {
        bool spanish = Localization.Current == Language.Spanish;
        SetColor(spanishButton, spanish ? selectedColor : normalColor);
        SetColor(englishButton, spanish ? normalColor : selectedColor);
    }

    private static void SetColor(Image button, Color color)
    {
        button.color = color;
        // The hover effect animates from its base colour, so it has to know the new one
        ButtonHoverEffect hover = button.GetComponent<ButtonHoverEffect>();
        if (hover != null) hover.SetBaseColor(color);
    }
}
