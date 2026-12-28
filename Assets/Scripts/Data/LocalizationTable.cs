// Descripción: ScriptableObject con la tabla de traducciones: cada texto en español y su versión en inglés.

using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tabla de traducciones como asset (diseño orientado a datos): se revisa y se corrige en el
/// Inspector sin tocar código. Tiene que estar en una carpeta Resources con el nombre
/// LocalizationTable para que Localization la encuentre.
/// </summary>
[CreateAssetMenu(fileName = "LocalizationTable", menuName = "Chapas/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    /// <summary>Un texto y su traducción.</summary>
    [Serializable]
    public class Entry
    {
        [Tooltip("Texto en español, exactamente como aparece en el juego (es la clave).")]
        public string spanish;
        [Tooltip("Traducción al inglés.")]
        public string english;
    }

    [SerializeField] private List<Entry> entries = new List<Entry>();

    private Dictionary<string, string> english;
    private int builtCount; // entries when the dictionary was built

    /// <summary>Entradas de la tabla (las usa la herramienta del editor).</summary>
    public List<Entry> Entries => entries;

    private void OnEnable()
    {
        english = null; // rebuilt on first use, also after editing the asset
    }

    private void OnValidate()
    {
        english = null;
    }

    /// <summary>
    /// Busca la traducción al inglés de un texto en español.
    /// </summary>
    /// <param name="spanish">Texto en español.</param>
    /// <param name="result">Traducción, si la hay.</param>
    /// <returns>True si el texto está en la tabla.</returns>
    public bool TryGetEnglish(string spanish, out string result)
    {
        if (english == null || builtCount != entries.Count) BuildDictionary(); // also catches rows added by the editor tool
        return english.TryGetValue(spanish, out result);
    }

    private void BuildDictionary()
    {
        // A dictionary makes each lookup instant instead of walking the whole list
        english = new Dictionary<string, string>();
        builtCount = entries.Count;
        foreach (Entry entry in entries)
        {
            if (string.IsNullOrEmpty(entry.spanish) || string.IsNullOrEmpty(entry.english)) continue;
            english[entry.spanish] = entry.english;
        }
    }
}
