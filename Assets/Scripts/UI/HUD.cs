// Descripción: HUD de la partida pintado en el videomarcador del estadio: equipos, marcador, turno,
//              turnos restantes, cuenta atrás y animación de gol.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD de la partida (patrón Observer): se suscribe a los eventos del GameManager y solo pinta,
/// sin conocer la lógica del juego. Vive en un Canvas en el mundo, delante de la pantalla del
/// marcador del estadio. La cuenta atrás es la única excepción a "solo eventos": cambia cada
/// frame, así que se lee de MatchData en Update.
/// </summary>
public class HUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Scoreboard texts")]
    [SerializeField] private TMP_Text homeNameText;
    [SerializeField] private TMP_Text awayNameText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private TMP_Text timerText;
    [Tooltip("Turnos que le quedan a cada equipo (incluido el que se está jugando).")]
    [SerializeField] private TMP_Text homeTurnsText;
    [SerializeField] private TMP_Text awayTurnsText;

    [Header("Turn highlight")]
    [Tooltip("Fondo que se enciende detrás del equipo que tiene el turno.")]
    [SerializeField] private Image homeHighlight;
    [SerializeField] private Image awayHighlight;

    [Header("Goal animation")]
    [SerializeField] private GameObject goalOverlay;
    [SerializeField] private Image goalBackground;
    [SerializeField] private TMP_Text goalText;
    [SerializeField] private TMP_Text goalTeamText;

    [Header("Look")]
    [SerializeField] private Color homeColor = new Color(0.3f, 0.62f, 1f);
    [SerializeField] private Color awayColor = new Color(1f, 0.32f, 0.28f);
    [SerializeField] private Color goldenGoalColor = new Color(1f, 0.82f, 0.2f);
    [SerializeField] private Color timerWarningColor = new Color(1f, 0.3f, 0.2f);
    [Tooltip("Segundos restantes a partir de los que la cuenta atrás se pone en rojo y late.")]
    [SerializeField] private float timerWarningSeconds = 5f;
    [Tooltip("Segundos que dura la animación de gol en el marcador.")]
    [SerializeField] private float goalAnimationTime = 1.8f;

    private bool isTurnRunning;
    private float goalTimer;
    private Color goalColor;

    private void OnEnable()
    {
        gameManager.OnTurnChanged += HandleTurnChanged;
        gameManager.OnGoalScored += HandleGoal;
        gameManager.OnMatchEnded += HandleMatchEnded;
    }

    private void OnDisable()
    {
        gameManager.OnTurnChanged -= HandleTurnChanged;
        gameManager.OnGoalScored -= HandleGoal;
        gameManager.OnMatchEnded -= HandleMatchEnded;
    }

    private void Start()
    {
        homeNameText.text = "HOME";
        awayNameText.text = "AWAY";
        homeNameText.color = homeColor;
        awayNameText.color = awayColor;
        scoreText.text = "0 - 0";
        turnText.text = "";
        timerText.text = "";
        homeTurnsText.text = "";
        awayTurnsText.text = "";
        SetHighlight(null);
        goalOverlay.SetActive(false);
    }

    private void Update()
    {
        UpdateTimer();
        UpdateGoalAnimation();
    }

    private void HandleTurnChanged(TeamSide side)
    {
        isTurnRunning = true;
        RefreshScore();
        RefreshTurnsLeft();
        SetHighlight(side);

        if (gameManager.Data.IsGoldenGoal)
        {
            turnText.text = $"GOL DE ORO  ·  TURNO DE {TeamName(side)}";
            turnText.color = goldenGoalColor;
        }
        else
        {
            turnText.text = $"TURNO DE {TeamName(side)}";
            turnText.color = TeamColor(side);
        }
    }

    private void HandleGoal(TeamSide scorer)
    {
        isTurnRunning = false;
        RefreshScore();
        RefreshTurnsLeft();
        SetHighlight(null);

        goalColor = TeamColor(scorer);
        goalTeamText.text = TeamName(scorer);
        goalOverlay.SetActive(true);
        goalTimer = goalAnimationTime;
    }

    private void HandleMatchEnded(MatchResult result)
    {
        isTurnRunning = false;
        RefreshScore();
        RefreshTurnsLeft();
        SetHighlight(null);
        timerText.text = "";
        turnText.text = "FINAL DEL PARTIDO";
        turnText.color = Color.white;
    }

    private void UpdateTimer()
    {
        if (!isTurnRunning || gameManager.Data == null) return;

        float timeLeft = gameManager.Data.TurnTimeLeft;
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();

        bool warning = timeLeft <= timerWarningSeconds;
        timerText.color = warning ? timerWarningColor : Color.white;
        float pulse = warning ? 1f + 0.12f * Mathf.Abs(Mathf.Sin(Time.time * 6f)) : 1f; // heartbeat in the last seconds
        timerText.transform.localScale = Vector3.one * pulse;
    }

    private void UpdateGoalAnimation()
    {
        if (goalTimer <= 0f) return;

        goalTimer -= Time.deltaTime;
        float t = Time.time * 10f;
        goalText.transform.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(t)); // "¡GOL!" bounces
        goalBackground.color = Color.Lerp(goalColor, Color.white, 0.25f * (0.5f + 0.5f * Mathf.Sin(t * 0.7f))); // screen flashes

        if (goalTimer <= 0f) goalOverlay.SetActive(false);
    }

    private void RefreshScore()
    {
        MatchData data = gameManager.Data;
        scoreText.text = $"{data.HomeScore} - {data.AwayScore}";
    }

    private void RefreshTurnsLeft()
    {
        MatchData data = gameManager.Data;
        Color color = data.IsGoldenGoal ? goldenGoalColor : Color.white; // golden goal turns in gold
        homeTurnsText.text = $"TURNOS {data.GetTurnsLeft(TeamSide.Home)}";
        awayTurnsText.text = $"TURNOS {data.GetTurnsLeft(TeamSide.Away)}";
        homeTurnsText.color = color;
        awayTurnsText.color = color;
    }

    private void SetHighlight(TeamSide? side)
    {
        homeHighlight.enabled = side == TeamSide.Home;
        awayHighlight.enabled = side == TeamSide.Away;
    }

    private Color TeamColor(TeamSide side)
    {
        return side == TeamSide.Home ? homeColor : awayColor;
    }

    private static string TeamName(TeamSide side)
    {
        return side == TeamSide.Home ? "HOME" : "AWAY"; // the F5 will use TeamData names
    }
}
