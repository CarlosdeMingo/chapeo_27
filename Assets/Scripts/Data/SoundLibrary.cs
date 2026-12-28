// Descripción: ScriptableObject con todos los sonidos del juego y sus volúmenes.

using UnityEngine;

/// <summary>
/// Biblioteca de sonidos como asset (diseño orientado a datos): para cambiar un sonido basta con
/// arrastrar otro archivo en el Inspector, sin tocar código. La usan AudioManager y UISounds.
/// </summary>
[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Chapas/Sound Library")]
public class SoundLibrary : ScriptableObject
{
    [Header("Referee")]
    [SerializeField] private AudioClip kickoffWhistle;
    [SerializeField] private AudioClip finalWhistle;

    [Header("Hits (one is chosen at random each time)")]
    [SerializeField] private AudioClip[] shots;
    [SerializeField] private AudioClip[] chapaHits;
    [SerializeField] private AudioClip[] ballHits;
    [SerializeField] private AudioClip[] wallHits;

    [Header("Crowd")]
    [SerializeField] private AudioClip goalCheer;
    [Tooltip("Murmullo de fondo; suena en bucle durante la partida.")]
    [SerializeField] private AudioClip crowdAmbience;

    [Header("Match")]
    [Tooltip("Suena cada segundo en los últimos segundos del turno.")]
    [SerializeField] private AudioClip timerTick;
    [SerializeField] private AudioClip goldenGoal;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip defeat;
    [SerializeField] private AudioClip draw;

    [Header("Interface")]
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonClick;

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float effectsVolume = 0.9f;
    [Range(0f, 1f)] [SerializeField] private float hitsVolume = 0.7f;
    [Range(0f, 1f)] [SerializeField] private float ambienceVolume = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float interfaceVolume = 0.5f;

    /// <summary>Silbato del saque.</summary>
    public AudioClip KickoffWhistle => kickoffWhistle;
    /// <summary>Silbato del final del partido.</summary>
    public AudioClip FinalWhistle => finalWhistle;
    /// <summary>Variantes del sonido de disparo.</summary>
    public AudioClip[] Shots => shots;
    /// <summary>Variantes del choque entre chapas.</summary>
    public AudioClip[] ChapaHits => chapaHits;
    /// <summary>Variantes del golpe de una chapa a la pelota.</summary>
    public AudioClip[] BallHits => ballHits;
    /// <summary>Variantes del rebote de la pelota en una pared.</summary>
    public AudioClip[] WallHits => wallHits;
    /// <summary>Grito del público al marcar.</summary>
    public AudioClip GoalCheer => goalCheer;
    /// <summary>Murmullo de fondo en bucle.</summary>
    public AudioClip CrowdAmbience => crowdAmbience;
    /// <summary>"Tic" de los últimos segundos del turno.</summary>
    public AudioClip TimerTick => timerTick;
    /// <summary>Aviso del gol de oro.</summary>
    public AudioClip GoldenGoal => goldenGoal;
    /// <summary>Sintonía de victoria.</summary>
    public AudioClip Victory => victory;
    /// <summary>Sintonía de derrota (contra la IA).</summary>
    public AudioClip Defeat => defeat;
    /// <summary>Sintonía de empate.</summary>
    public AudioClip Draw => draw;
    /// <summary>Sonido al pasar el ratón por un botón.</summary>
    public AudioClip ButtonHover => buttonHover;
    /// <summary>Sonido al pulsar un botón.</summary>
    public AudioClip ButtonClick => buttonClick;
    /// <summary>Volumen de los efectos del partido (silbatos, gol, sintonías...).</summary>
    public float EffectsVolume => effectsVolume;
    /// <summary>Volumen máximo de los golpes (depende además de la fuerza del choque).</summary>
    public float HitsVolume => hitsVolume;
    /// <summary>Volumen del murmullo de fondo.</summary>
    public float AmbienceVolume => ambienceVolume;
    /// <summary>Volumen de los sonidos de los botones.</summary>
    public float InterfaceVolume => interfaceVolume;

    /// <summary>
    /// Elige una variante al azar para que un sonido repetido no suene siempre igual.
    /// </summary>
    /// <param name="clips">Variantes del sonido.</param>
    /// <returns>Una de ellas, o null si la lista está vacía.</returns>
    public static AudioClip PickRandom(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return null;
        return clips[Random.Range(0, clips.Length)];
    }
}
