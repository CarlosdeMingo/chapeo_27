// Descripción: efecto de terremoto: empuja todas las chapas y la pelota en direcciones al azar.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Terremoto para los dos equipos: un único empujón al empezar la ronda que descoloca todo. A diferencia
/// del hielo no deja nada cambiado, así que Revert no tiene nada que deshacer.
/// </summary>
[CreateAssetMenu(fileName = "Booster_Earthquake", menuName = "Chapas/Boosters/Earthquake")]
public class EarthquakeBooster : BoosterEffect
{
    [Header("Earthquake")]
    [Tooltip("Velocidad mínima y máxima (unidades/s) con la que sale cada chapa.")]
    [SerializeField] private Vector2 chapaSpeedRange = new Vector2(4f, 7f);
    [Tooltip("Velocidad mínima y máxima de la pelota. Es menor porque rueda más y podría acabar en gol a menudo.")]
    [SerializeField] private Vector2 ballSpeedRange = new Vector2(2f, 4f);

    /// <summary>
    /// Empuja todos los cuerpos, cada uno en una dirección distinta.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="collector">No se usa: el terremoto afecta a todos.</param>
    public override void Apply(GameManager gm, Chapa collector)
    {
        PushTeam(gm.Spawner.GetTeam(TeamSide.Home));
        PushTeam(gm.Spawner.GetTeam(TeamSide.Away));
        Push(gm.Spawner.Ball.Body, ballSpeedRange);
    }

    /// <summary>
    /// No hace nada: el empujón es instantáneo y no hay ningún cambio que deshacer.
    /// </summary>
    /// <param name="gm">No se usa.</param>
    /// <param name="collector">No se usa.</param>
    public override void Revert(GameManager gm, Chapa collector) { }

    private void PushTeam(List<Chapa> team)
    {
        foreach (Chapa chapa in team)
        {
            Push(chapa.Body, chapaSpeedRange);
        }
    }

    private static void Push(Rigidbody2D body, Vector2 speedRange)
    {
        float angle = Random.Range(0f, 2f * Mathf.PI);
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        float speed = Random.Range(speedRange.x, speedRange.y);

        // Impulse = mass * speed, so heavy and light teams are shaken the same
        body.AddForce(direction * (speed * body.mass), ForceMode2D.Impulse);
    }
}
