// Descripción: efecto de chapas gigantes: todas las chapas del equipo que lo recoge crecen y pesan más.

using UnityEngine;

/// <summary>
/// Agranda todas las chapas del equipo que lo recoge. Al ser más grandes y pesadas, tapan más campo y
/// aguantan mejor los golpes, aunque salen un poco más lentas.
/// </summary>
[CreateAssetMenu(fileName = "Booster_Giant", menuName = "Chapas/Boosters/Giant Chapa")]
public class GiantChapaBooster : BoosterEffect
{
    [Header("Giant")]
    [Tooltip("Por cuánto se multiplica el tamaño de las chapas.")]
    [SerializeField, Range(1f, 2.5f)] private float sizeMultiplier = 1.4f;
    [Tooltip("Por cuánto se multiplica su masa.")]
    [SerializeField, Range(1f, 3f)] private float massMultiplier = 1.3f;

    /// <summary>
    /// Agranda las chapas del equipo.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">Chapa que lo ha recogido; se usa su equipo.</param>
    public override void Apply(GameManager gm, Chapa collector)
    {
        ResizeTeam(gm, collector.Side, sizeMultiplier, massMultiplier);
    }

    /// <summary>
    /// Devuelve las chapas a su tamaño y masa anteriores.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">Chapa que lo recogió.</param>
    public override void Revert(GameManager gm, Chapa collector)
    {
        ResizeTeam(gm, collector.Side, 1f / sizeMultiplier, 1f / massMultiplier);
    }

    /// <summary>
    /// El efecto es del equipo: si otra chapa del mismo equipo recoge otro, se renueva y no crecen el doble.
    /// </summary>
    /// <param name="first">Chapa que recogió el primero.</param>
    /// <param name="second">Chapa que recoge el segundo.</param>
    /// <returns>True si son del mismo equipo.</returns>
    public override bool HasSameTarget(Chapa first, Chapa second)
    {
        return first.Side == second.Side;
    }

    private static void ResizeTeam(GameManager gm, TeamSide side, float sizeFactor, float massFactor)
    {
        foreach (Chapa chapa in gm.Spawner.GetTeam(side))
        {
            chapa.MultiplySize(sizeFactor, massFactor);
        }
    }
}
