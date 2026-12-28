// Descripción: clase base de los efectos de booster (patrón Strategy con ScriptableObjects).

using UnityEngine;

/// <summary>
/// Efecto temporal que cambia la partida durante unos turnos (patrón Strategy de datos). Cada booster
/// es una clase hija que sabe aplicarse y deshacerse; el BoosterManager los usa todos igual.
/// Son assets compartidos, así que nunca guardan aquí datos de la partida: solo sus ajustes.
/// </summary>
public abstract class BoosterEffect : ScriptableObject
{
    [Header("Presentation")]
    [Tooltip("Nombre corto para la lista de efectos activos.")]
    [SerializeField] private string displayName = "BOOSTER";
    [Tooltip("Mensaje grande que sale al activarse.")]
    [SerializeField] private string message = "¡BOOSTER!";
    [SerializeField] private Color color = Color.white;
    [Tooltip("Símbolo que se ve en el campo (solo en los que se recogen).")]
    [SerializeField] private string symbol = "?";
    [Tooltip("Sonido al activarse (opcional).")]
    [SerializeField] private AudioClip sound;

    [Header("Duration")]
    [Tooltip("Turnos que dura (cuentan los de los dos equipos: 2 = una ronda). En los que se recogen no cuenta el turno en juego.")]
    [SerializeField, Min(1)] private int durationTurns = 2;

    /// <summary>Nombre corto del booster.</summary>
    public string DisplayName => displayName;

    /// <summary>Mensaje que se muestra al activarse.</summary>
    public string Message => message;

    /// <summary>Color con el que se muestra en la interfaz.</summary>
    public Color Color => color;

    /// <summary>Símbolo que lleva en el campo.</summary>
    public string Symbol => symbol;

    /// <summary>Sonido que suena al activarse; puede estar vacío.</summary>
    public AudioClip Sound => sound;

    /// <summary>Turnos que dura el efecto.</summary>
    public int DurationTurns => durationTurns;

    /// <summary>
    /// Aplica el efecto sobre los objetos de la partida.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">Chapa que ha recogido el booster, o null si el efecto es para todos.</param>
    public abstract void Apply(GameManager gm, Chapa collector);

    /// <summary>
    /// Deshace exactamente lo que hizo Apply.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">La misma chapa que recibió Apply.</param>
    public abstract void Revert(GameManager gm, Chapa collector);

    /// <summary>
    /// Indica si el efecto recogido por dos chapas es el mismo (se renueva) o son dos distintos.
    /// Por defecto solo es el mismo si lo recoge la misma chapa.
    /// </summary>
    /// <param name="first">Chapa que recogió el primero (null si es para todos).</param>
    /// <param name="second">Chapa que recoge el segundo (null si es para todos).</param>
    /// <returns>True si hay que renovar el que ya está en marcha.</returns>
    public virtual bool HasSameTarget(Chapa first, Chapa second)
    {
        return first == second;
    }
}
