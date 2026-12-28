// Descripción: patrón Singleton (de escena). Crea la StateMachine de la partida y expone su contexto a los estados.

using System;
using UnityEngine;

/// <summary>
/// Punto central de la partida. Crea el modelo (MatchData), los equipos y la máquina de estados,
/// y da a los estados acceso a lo que necesitan (ajustes, spawner, porterías, detector de reposo).
/// Lanza eventos para que la UI y el sonido reaccionen sin que la lógica los conozca (Observer).
/// Escucha siempre las dos porterías y pasa cada gol al estado actual si este es un IGoalListener.
/// Es un singleton de escena: no usa DontDestroyOnLoad y se limpia al destruirse.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private MatchSettings settings;
    [SerializeField] private TeamSide firstKickoff = TeamSide.Home;

    [Header("Scene references")]
    [SerializeField] private TeamSpawner spawner;
    [SerializeField] private RestDetector restDetector;
    [Tooltip("Portería que defiende Home (izquierda).")]
    [SerializeField] private Goal homeGoal;
    [Tooltip("Portería que defiende Away (derecha).")]
    [SerializeField] private Goal awayGoal;
    [SerializeField] private HumanShotProvider humanShotProvider;
    [Tooltip("Dispara por Away en el modo contra la IA.")]
    [SerializeField] private AIShotProvider aiShotProvider;
    [Tooltip("Opcional: sin él, la partida se juega sin boosters.")]
    [SerializeField] private BoosterManager boosterManager;

    private StateMachine stateMachine;

    /// <summary>Instancia única de la escena actual.</summary>
    public static GameManager Instance { get; private set; }

    /// <summary>Modelo de la partida: marcador, turnos y gol de oro.</summary>
    public MatchData Data { get; private set; }

    /// <summary>Ajustes de la partida.</summary>
    public MatchSettings Settings => settings;

    /// <summary>Fábrica y recolocación de los equipos.</summary>
    public TeamSpawner Spawner => spawner;

    /// <summary>Detector de reposo de chapas y pelota.</summary>
    public RestDetector RestDetector => restDetector;

    /// <summary>Portería que defiende Home.</summary>
    public Goal HomeGoal => homeGoal;

    /// <summary>Portería que defiende Away.</summary>
    public Goal AwayGoal => awayGoal;

    /// <summary>Se lanza al marcar. El parámetro es el equipo que ha marcado.</summary>
    public event Action<TeamSide> OnGoalScored;

    /// <summary>Se lanza cuando empieza el turno de un equipo.</summary>
    public event Action<TeamSide> OnTurnChanged;

    /// <summary>Se lanza al terminar la partida, con su resultado.</summary>
    public event Action<MatchResult> OnMatchEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // only one GameManager per scene
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        homeGoal.OnGoalScored += HandleGoalTrigger;
        awayGoal.OnGoalScored += HandleGoalTrigger;
    }

    private void OnDisable()
    {
        homeGoal.OnGoalScored -= HandleGoalTrigger;
        awayGoal.OnGoalScored -= HandleGoalTrigger;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null; // clean up so a scene reload starts fresh
    }

    private void Start()
    {
        Data = new MatchData(settings.TurnsPerTeam, settings.GoldenGoalTurns, firstKickoff);
        spawner.SpawnTeams();
        RegisterBodies();

        stateMachine = new StateMachine();
        ChangeState(new KickoffState(this));
    }

    private void Update()
    {
        stateMachine?.Tick();
    }

    /// <summary>
    /// Cambia el estado de la partida.
    /// </summary>
    /// <param name="newState">Estado al que se pasa.</param>
    public void ChangeState(IState newState)
    {
        stateMachine.ChangeState(newState);
    }

    /// <summary>
    /// Termina el turno actual: aplica las reglas de MatchData y, si la partida sigue, avisa a los
    /// boosters. Los estados llaman aquí para que ningún turno se quede sin contar.
    /// </summary>
    /// <param name="preferredNext">Equipo que debería jugar después.</param>
    /// <returns>True si la partida ha terminado.</returns>
    public bool FinishTurn(TeamSide preferredNext)
    {
        bool matchOver = Data.FinishTurn(preferredNext);
        if (!matchOver && boosterManager != null) boosterManager.FinishTurn();
        return matchOver;
    }

    /// <summary>
    /// Devuelve quién dispara por un equipo (patrón Strategy): la IA si le toca según el modo
    /// de juego y, si no, el jugador humano. Los estados no notan la diferencia.
    /// </summary>
    /// <param name="side">Equipo que tiene el turno.</param>
    /// <returns>Proveedor de disparos de ese equipo.</returns>
    public IShotProvider GetShotProvider(TeamSide side)
    {
        if (MatchConfig.IsAI(side) && aiShotProvider != null) return aiShotProvider;
        return humanShotProvider;
    }

    /// <summary>
    /// Avisa a quien escuche de que ha habido un gol.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    public void NotifyGoal(TeamSide scorer)
    {
        OnGoalScored?.Invoke(scorer);
    }

    /// <summary>
    /// Avisa a quien escuche de que empieza el turno de un equipo.
    /// </summary>
    /// <param name="side">Equipo que tiene el turno.</param>
    public void NotifyTurnChanged(TeamSide side)
    {
        OnTurnChanged?.Invoke(side);
    }

    /// <summary>
    /// Avisa a quien escuche de que la partida ha terminado.
    /// </summary>
    /// <param name="result">Resultado final.</param>
    public void NotifyMatchEnded(MatchResult result)
    {
        OnMatchEnded?.Invoke(result);
    }

    private void HandleGoalTrigger(TeamSide scorer)
    {
        // Only some states care about goals (kickoff, celebration and end ignore them)
        if (stateMachine?.CurrentState is IGoalListener listener) listener.HandleGoal(scorer);
    }

    private void RegisterBodies()
    {
        restDetector.Clear();
        foreach (Chapa chapa in spawner.GetTeam(TeamSide.Home)) restDetector.Register(chapa.Body);
        foreach (Chapa chapa in spawner.GetTeam(TeamSide.Away)) restDetector.Register(chapa.Body);
        restDetector.Register(spawner.Ball.Body);
    }
}
