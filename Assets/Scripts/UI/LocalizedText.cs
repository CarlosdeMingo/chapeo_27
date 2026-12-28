// Descripción: traduce un texto fijo de la escena (un título, un botón) al idioma elegido, y lo cambia al cambiar de idioma.

using TMPro;
using UnityEngine;

/// <summary>
/// Se pone en los textos fijos de las escenas. Recuerda el texto en español que tenía en la escena y
/// lo traduce al idioma actual; si el idioma cambia, se actualiza solo (patrón Observer).
/// Si un script cambia el texto (por ejemplo, el marcador), este componente ya no lo toca: los textos
/// que cambian durante el juego los traduce el propio script con Localization.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    private TMP_Text label;
    private string spanish;
    private string lastApplied;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        spanish = label.text; // the scene is authored in Spanish
        lastApplied = spanish;
    }

    private void OnEnable()
    {
        Localization.OnLanguageChanged += Apply;
        Apply();
    }

    private void OnDisable()
    {
        Localization.OnLanguageChanged -= Apply;
    }

    private void Apply()
    {
        if (label.text != lastApplied) return; // a script owns this text now

        lastApplied = Localization.Translate(spanish);
        label.text = lastApplied;
    }
}
