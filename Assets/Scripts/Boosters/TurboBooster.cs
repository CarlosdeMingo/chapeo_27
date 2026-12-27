// Descripción: efecto turbo: el equipo que lo recoge dispara con más fuerza.

using UnityEngine;

/// <summary>
/// Aumenta la fuerza de los disparos de todo el equipo que lo recoge. El multiplicador se guarda en
/// MatchData y lo usa SimulatingState al ejecutar el ShotCommand, así que vale igual para el jugador y la IA.
/// </summary>
[CreateAssetMenu(fileName = "Booster_Turbo", menuName = "Chapas/Boosters/Turbo")]
public class TurboBooster : BoosterEffect
{
    [Header("Turbo")]
    [Tooltip("Por cuánto se multiplica la fuerza del disparo.")]
    [SerializeField, Range(1f, 3f)] private float powerMultiplier = 1.6f;

    /// <summary>
    /// Sube la fuerza de los disparos del equipo.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">Chapa que lo ha recogido; se usa su equipo.</param>
    public override void Apply(GameManager gm, Chapa collector)
    {
        gm.Data.MultiplyPower(collector.Side, powerMultiplier);
    }

    /// <summary>
    /// Devuelve la fuerza a su valor anterior.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">Chapa que lo recogió.</param>
    public override void Revert(GameManager gm, Chapa collector)
    {
        gm.Data.MultiplyPower(collector.Side, 1f / powerMultiplier);
    }

    /// <summary>
    /// El turbo es del equipo: dos chapas del mismo equipo comparten el efecto y no se acumula.
    /// </summary>
    /// <param name="first">Chapa que recogió el primero.</param>
    /// <param name="second">Chapa que recoge el segundo.</param>
    /// <returns>True si son del mismo equipo.</returns>
    public override bool HasSameTarget(Chapa first, Chapa second)
    {
        return first.Side == second.Side;
    }
}
