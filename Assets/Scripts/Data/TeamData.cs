// Descripción: ScriptableObject con los datos de un equipo: nombre, color, escudo, accesorio y estadísticas.

using UnityEngine;

/// <summary>
/// Datos de un equipo como asset (diseño orientado a datos): añadir un equipo nuevo consiste en
/// crear otro asset en el editor, sin tocar código. Solo se lee durante la partida, nunca se modifica.
/// </summary>
[CreateAssetMenu(fileName = "Team_New", menuName = "Chapas/Team Data")]
public class TeamData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Nombre corto en español, tal y como se verá en el marcador. Su traducción va en Resources/LocalizationTable.")]
    [SerializeField] private string teamName = "EQUIPO";
    [Tooltip("Color del aro de las chapas y de los textos del equipo.")]
    [SerializeField] private Color primaryColor = Color.white;
    [SerializeField] private Sprite crest;

    [Header("Character")]
    [Tooltip("Nombre de un hijo de Decorations en el modelo: King, Hat_1, Hat_2, Horn, Head_Band, Headphone_1, Headphone_2...")]
    [SerializeField] private string accessory = "King";

    [Header("Stats")]
    [Tooltip("Masa de cada chapa. Más masa: cuesta más desplazarla, pero sale más lenta.")]
    [Range(0.5f, 2f)]
    [SerializeField] private float mass = 1f;
    [Tooltip("Multiplicador de la fuerza del disparo (1 = normal).")]
    [Range(0.5f, 2f)]
    [SerializeField] private float powerMultiplier = 1f;

    /// <summary>Nombre corto del equipo, traducido al idioma elegido.</summary>
    public string TeamName => Localization.Translate(teamName);

    /// <summary>Color principal del equipo.</summary>
    public Color PrimaryColor => primaryColor;

    /// <summary>Escudo del equipo.</summary>
    public Sprite Crest => crest;

    /// <summary>Nombre del accesorio que llevan sus personajes.</summary>
    public string Accessory => accessory;

    /// <summary>Masa de cada chapa del equipo.</summary>
    public float Mass => mass;

    /// <summary>Multiplicador de la fuerza de sus disparos.</summary>
    public float PowerMultiplier => powerMultiplier;
}
