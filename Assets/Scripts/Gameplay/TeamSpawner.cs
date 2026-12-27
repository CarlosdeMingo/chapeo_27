// Descripción: patrón Factory. Crea las chapas de los dos equipos según sus datos y la formación, y las recoloca en cada saque.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Fábrica de equipos (patrón Factory). Es el único sitio donde se crean chapas: instancia un único
/// prefab, lo configura con el TeamData de cada equipo y lo coloca según una FormationData.
/// También sabe devolver todo a su sitio (con la pelota) en cada saque.
/// </summary>
public class TeamSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [Tooltip("Prefab común a todos los equipos. El color, el accesorio y las estadísticas salen del TeamData.")]
    [FormerlySerializedAs("homeChapaPrefab")] // keeps the reference already saved in the scene
    [SerializeField] private Chapa chapaPrefab;

    [Header("Default teams")]
    [Tooltip("Se usan si no se han elegido equipos en el menú (por ejemplo, al dar a Play directamente en Game).")]
    [SerializeField] private TeamData defaultHomeTeam;
    [SerializeField] private TeamData defaultAwayTeam;

    [Header("Layout")]
    [SerializeField] private FormationData formation;
    [SerializeField] private Ball ball;
    [SerializeField] private Vector2 ballStartPosition = Vector2.zero;

    private readonly List<Chapa> homeTeam = new List<Chapa>();
    private readonly List<Chapa> awayTeam = new List<Chapa>();
    private TeamData homeData;
    private TeamData awayData;

    /// <summary>Pelota del partido.</summary>
    public Ball Ball => ball;

    private void Awake()
    {
        // In Awake, so the data is ready when the UI reads it in Start
        homeData = MatchConfig.HomeTeam != null ? MatchConfig.HomeTeam : defaultHomeTeam;
        awayData = MatchConfig.AwayTeam != null ? MatchConfig.AwayTeam : defaultAwayTeam;
    }

    /// <summary>
    /// Crea las chapas de los dos equipos y coloca todo en la posición de saque.
    /// </summary>
    public void SpawnTeams()
    {
        SpawnTeam(homeData, TeamSide.Home, homeTeam);
        SpawnTeam(awayData, TeamSide.Away, awayTeam);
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

    /// <summary>
    /// Devuelve los datos (nombre, color, escudo...) del equipo que juega en un lado.
    /// </summary>
    /// <param name="side">Lado pedido.</param>
    /// <returns>Datos de ese equipo.</returns>
    public TeamData GetTeamData(TeamSide side)
    {
        return side == TeamSide.Home ? homeData : awayData;
    }

    private void SpawnTeam(TeamData data, TeamSide side, List<Chapa> team)
    {
        team.Clear();
        if (data == null)
        {
            Debug.LogError($"Falta el equipo {side}: asigna los Default Teams en el TeamSpawner.");
            return;
        }

        for (int i = 0; i < formation.Count; i++)
        {
            Vector2 position = formation.GetPosition(i, side);
            Chapa chapa = Instantiate(chapaPrefab, position, Quaternion.identity, transform);
            chapa.name = $"Chapa_{side}_{i}";
            chapa.Init(data, side);
            team.Add(chapa);
        }
    }
}
