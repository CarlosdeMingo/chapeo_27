// Descripción: efecto de hielo: reduce el rozamiento de las chapas y de la pelota para que todo deslice más.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// La pista se convierte en hielo para los dos equipos. En la física cenital el rozamiento con el
/// césped es el linearDamping de cada cuerpo, así que basta con multiplicarlo por un número menor que 1.
/// </summary>
[CreateAssetMenu(fileName = "Booster_Ice", menuName = "Chapas/Boosters/Ice")]
public class IceBooster : BoosterEffect
{
    [Header("Ice")]
    [Tooltip("Parte del rozamiento que queda: 1 = césped normal, 0.3 = resbala mucho.")]
    [SerializeField, Range(0.05f, 1f)] private float dampingMultiplier = 0.3f;

    /// <summary>
    /// Reduce el rozamiento de todos los cuerpos.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">No se usa: el hielo afecta a todos.</param>
    public override void Apply(GameManager gm, Chapa collector)
    {
        MultiplyDamping(gm, dampingMultiplier);
    }

    /// <summary>
    /// Devuelve el rozamiento a su valor anterior.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">No se usa: el hielo afecta a todos.</param>
    public override void Revert(GameManager gm, Chapa collector)
    {
        MultiplyDamping(gm, 1f / dampingMultiplier);
    }

    private static void MultiplyDamping(GameManager gm, float factor)
    {
        MultiplyDamping(gm.Spawner.GetTeam(TeamSide.Home), factor);
        MultiplyDamping(gm.Spawner.GetTeam(TeamSide.Away), factor);
        gm.Spawner.Ball.Body.linearDamping *= factor;
    }

    private static void MultiplyDamping(List<Chapa> team, float factor)
    {
        foreach (Chapa chapa in team)
        {
            chapa.Body.linearDamping *= factor;
        }
    }
}
