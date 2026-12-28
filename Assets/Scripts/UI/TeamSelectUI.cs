// Descripción: pantalla de selección de equipos del menú: cada jugador cambia el suyo con flechas y no se pueden repetir.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pantalla de selección de equipos. Guarda qué equipo tiene cada lado, se salta el que ya tiene
/// el rival y, al empezar, deja la elección en MatchConfig y carga la partida.
/// Lo que se ve de cada equipo lo pinta su TeamCard.
/// </summary>
public class TeamSelectUI : MonoBehaviour
{
    private const float MinFill = 0.2f; // the lowest team still shows a bit of bar

    [Header("Teams")]
    [Tooltip("Equipos que se pueden elegir (mínimo 2).")]
    [SerializeField] private List<TeamData> availableTeams = new List<TeamData>();

    [Header("References")]
    [Tooltip("Objeto hijo con toda la pantalla; empieza oculto.")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TeamCard homeCard;
    [SerializeField] private TeamCard awayCard;

    private int homeIndex;
    private int awayIndex = 1;

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Muestra la pantalla con los equipos de la última partida o, si no hay, con los dos primeros.
    /// </summary>
    public void Open()
    {
        if (availableTeams.Count < 2)
        {
            Debug.LogError("Hacen falta al menos 2 equipos en Available Teams.");
            return;
        }

        LoadLastTeams();
        ShowOwners();
        Refresh();
        panelRoot.SetActive(true);
    }

    /// <summary>
    /// Vuelve a la pantalla de modo, que sigue abierta detrás. Lo llama el botón "Volver".
    /// </summary>
    public void Close()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Cambia el equipo Home. Lo llaman las flechas de su tarjeta.
    /// </summary>
    /// <param name="step">1 para el siguiente, -1 para el anterior.</param>
    public void ChangeHomeTeam(int step)
    {
        homeIndex = GetNextFreeIndex(homeIndex, step, awayIndex);
        Refresh();
    }

    /// <summary>
    /// Cambia el equipo Away. Lo llaman las flechas de su tarjeta.
    /// </summary>
    /// <param name="step">1 para el siguiente, -1 para el anterior.</param>
    public void ChangeAwayTeam(int step)
    {
        awayIndex = GetNextFreeIndex(awayIndex, step, homeIndex);
        Refresh();
    }

    /// <summary>
    /// Guarda los equipos elegidos y empieza la partida. Lo llama el botón "¡A jugar!".
    /// </summary>
    public void StartMatch()
    {
        if (!MatchConfig.TrySetTeams(availableTeams[homeIndex], availableTeams[awayIndex]))
        {
            Debug.LogError("Elección de equipos no válida.");
            return;
        }
        SceneLoader.LoadGame();
    }

    private void LoadLastTeams()
    {
        int lastHome = availableTeams.IndexOf(MatchConfig.HomeTeam); // -1 if there is none
        int lastAway = availableTeams.IndexOf(MatchConfig.AwayTeam);
        if (lastHome < 0 || lastAway < 0) return;

        homeIndex = lastHome;
        awayIndex = lastAway;
    }

    private void ShowOwners()
    {
        if (MatchConfig.Mode == GameMode.VsAI)
        {
            homeCard.SetOwner(Localization.Translate("TÚ"));
            awayCard.SetOwner(Localization.Format("IA  ·  {0}", Localization.Translate(MatchConfig.Difficulty.DisplayName)));
        }
        else
        {
            homeCard.SetOwner(Localization.Translate("JUGADOR 1"));
            awayCard.SetOwner(Localization.Translate("JUGADOR 2"));
        }
    }

    /// <summary>Moves through the list in a circle, skipping the team the rival already has.</summary>
    private int GetNextFreeIndex(int current, int step, int rivalIndex)
    {
        int count = availableTeams.Count;
        int next = current;
        do
        {
            next = (next + step + count) % count; // + count avoids negative results
        }
        while (next == rivalIndex);
        return next;
    }

    private void Refresh()
    {
        ShowTeam(homeCard, availableTeams[homeIndex]);
        ShowTeam(awayCard, availableTeams[awayIndex]);
    }

    private void ShowTeam(TeamCard card, TeamData team)
    {
        // Find the lowest and highest value of each stat, to compare the team with the rest
        float minMass = team.Mass, maxMass = team.Mass;
        float minPower = team.PowerMultiplier, maxPower = team.PowerMultiplier;
        float minSpeed = GetSpeed(team), maxSpeed = GetSpeed(team);

        foreach (TeamData other in availableTeams)
        {
            minMass = Mathf.Min(minMass, other.Mass);
            maxMass = Mathf.Max(maxMass, other.Mass);
            minPower = Mathf.Min(minPower, other.PowerMultiplier);
            maxPower = Mathf.Max(maxPower, other.PowerMultiplier);
            minSpeed = Mathf.Min(minSpeed, GetSpeed(other));
            maxSpeed = Mathf.Max(maxSpeed, GetSpeed(other));
        }

        card.Show(team,
            GetFill(team.Mass, minMass, maxMass),
            GetFill(team.PowerMultiplier, minPower, maxPower),
            GetFill(GetSpeed(team), minSpeed, maxSpeed));
    }

    /// <summary>Launch speed = impulse / mass, so it is not a separate stat: it comes from the other two.</summary>
    private static float GetSpeed(TeamData team)
    {
        return team.PowerMultiplier / team.Mass;
    }

    private static float GetFill(float value, float min, float max)
    {
        return Mathf.Lerp(MinFill, 1f, Mathf.InverseLerp(min, max, value));
    }
}
