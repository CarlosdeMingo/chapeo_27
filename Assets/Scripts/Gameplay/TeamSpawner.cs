// Descripción: patrón Factory. Crea las chapas de los dos equipos según la formación y las recoloca en cada saque.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fábrica de equipos (patrón Factory). Es el único sitio donde se crean chapas: las instancia
/// a partir de un prefab por equipo y una FormationData, y sabe devolverlas a su sitio
/// (con la pelota) en cada saque.
/// </summary>
public class TeamSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Chapa homeChapaPrefab;
    [SerializeField] private Chapa awayChapaPrefab;

    [Header("Layout")]
    [SerializeField] private FormationData formation;
    [SerializeField] private Ball ball;
    [SerializeField] private Vector2 ballStartPosition = Vector2.zero;

    private readonly List<Chapa> homeTeam = new List<Chapa>();
    private readonly List<Chapa> awayTeam = new List<Chapa>();

    /// <summary>Pelota del partido.</summary>
    public Ball Ball => ball;

    /// <summary>
    /// Crea las chapas de los dos equipos y coloca todo en la posición de saque.
    /// </summary>
    public void SpawnTeams()
    {
        SpawnTeam(homeChapaPrefab, TeamSide.Home, homeTeam);
        SpawnTeam(awayChapaPrefab, TeamSide.Away, awayTeam);
        ResetFormation();
    }

    /// <summary>
    /// Devuelve chapas y pelota a la posición de saque, paradas.
    /// </summary>
    public void ResetFormation()
    {
        for (int i = 0; i < homeTeam.Count; i++)
        {
            homeTeam[i].ResetTo(formation.GetPosition(i, TeamSide.Home));
        }
        for (int i = 0; i < awayTeam.Count; i++)
        {
            awayTeam[i].ResetTo(formation.GetPosition(i, TeamSide.Away));
        }
        ball.ResetTo(ballStartPosition);
    }

    /// <summary>
    /// Devuelve las chapas de un equipo.
    /// </summary>
    /// <param name="side">Equipo pedido.</param>
    /// <returns>Lista de chapas de ese equipo.</returns>
    public List<Chapa> GetTeam(TeamSide side)
    {
        return side == TeamSide.Home ? homeTeam : awayTeam;
    }

    private void SpawnTeam(Chapa prefab, TeamSide side, List<Chapa> team)
    {
        team.Clear();
        for (int i = 0; i < formation.Count; i++)
        {
            Vector2 position = formation.GetPosition(i, side);
            Chapa chapa = Instantiate(prefab, position, Quaternion.identity, transform);
            chapa.name = $"Chapa_{side}_{i}";

            if (chapa.Side != side)
            {
                Debug.LogWarning($"El prefab {prefab.name} tiene Side = {chapa.Side} pero se usa para {side}.");
            }
            team.Add(chapa);
        }
    }
}
