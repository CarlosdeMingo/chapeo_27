// Descripción: ScriptableObject con los ajustes de una partida (turnos, tiempos, gol de oro).

using UnityEngine;

/// <summary>
/// Ajustes de la partida como asset (diseño orientado a datos): se cambian en el editor
/// sin tocar código y se pueden tener varios (partida rápida, partida larga...).
/// </summary>
[CreateAssetMenu(fileName = "MatchSettings", menuName = "Chapas/Match Settings")]
public class MatchSettings : ScriptableObject
{
    [Header("Turns")]
    [Tooltip("Turnos que juega cada equipo en la parte normal del partido.")]
    [SerializeField] private int turnsPerTeam = 15;
    [Tooltip("Segundos que tiene un equipo para disparar. Si se agotan, pierde el turno.")]
    [SerializeField] private float turnTimeLimit = 15f;

    [Header("Golden goal")]
    [Tooltip("Turnos por equipo del gol de oro si hay empate al acabar los turnos normales.")]
    [SerializeField] private int goldenGoalTurns = 5;

    [Header("Timing")]
    [Tooltip("Segundos tras un disparo hasta que juega el siguiente equipo, aunque las cosas sigan moviéndose. Si todo se para antes, el turno pasa antes.")]
    [SerializeField] private float turnHandoverTime = 2f;
    [Tooltip("Segundos de pausa para celebrar un gol antes del saque.")]
    [SerializeField] private float goalCelebrationTime = 1.5f;

    /// <summary>Turnos por equipo en la parte normal.</summary>
    public int TurnsPerTeam => turnsPerTeam;

    /// <summary>Segundos por turno.</summary>
    public float TurnTimeLimit => turnTimeLimit;

    /// <summary>Turnos por equipo del gol de oro.</summary>
    public int GoldenGoalTurns => goldenGoalTurns;

    /// <summary>Segundos tras un disparo hasta pasar al siguiente turno, aunque haya cosas en movimiento.</summary>
    public float TurnHandoverTime => turnHandoverTime;

    /// <summary>Duración de la celebración de un gol, en segundos.</summary>
    public float GoalCelebrationTime => goalCelebrationTime;
}
