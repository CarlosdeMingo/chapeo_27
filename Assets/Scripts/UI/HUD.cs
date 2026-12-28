// Descripción: HUD de la partida pintado en el videomarcador del estadio: equipos (escudo, nombre y color),
//              marcador, turno, turnos restantes, cuenta atrás y animación de gol.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD de la partida (patrón Observer): se suscribe a los eventos del GameManager y solo pinta,
/// sin conocer la lógica del juego. Vive en un Canvas en el mundo, delante de la pantalla del
/// marcador del estadio. El nombre, el color y el escudo salen del TeamData de cada equipo.
/// La cuenta atrás es la única excepción a "solo eventos": cambia cada frame, así que se lee
/// de MatchData en Update.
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

    [Header("Team look")]
    [SerializeField] private Image homeCrest;
    [SerializeField] private Image awayCrest;
    [Tooltip("Barra del color del equipo, debajo de su nombre.")]
    [SerializeField] private Image homeBar;
    [SerializeField] private Image awayBar;

    [Header("Goal animation")]
    [SerializeField] private GameObject goalOverlay;
    [SerializeField] private Image goalBackground;
    [SerializeField] private TMP_Text goalText;
    [SerializeField] private TMP_Text goalTeamText;
    [SerializeField] private Image goalCrest;

    [Header("Look")]
    [SerializeField] private Color goldenGoalColor = new Color(1f, 0.82f, 0.2f);
    [SerializeField] private Color timerWarningColor = new Color(1f, 0.3f, 0.2f);
    [Tooltip("Segundos restantes a partir de los que la cuenta atrás se pone en rojo y late.")]
    [SerializeField] private float timerWarningSeconds = 5f;
    [Tooltip("Segundos que dura la animación de gol en el marcador.")]
    [SerializeField] private float goalAnimationTime = 1.8f;

    private const float HighlightAlpha = 0.22f; // the team colour behind its block is very soft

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
        // TeamSpawner chooses the teams in Awake, so here they are already available
        ShowTeam(TeamSide.Home, homeNameText, homeCrest, homeBar, homeHighlight);
        ShowTeam(TeamSide.Away, awayNameText, awayCrest, awayBar, awayHighlight);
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
            turnText.text = Localization.Format("GOL DE ORO  ·  TURNO DE {0}", TeamName(side));
            turnText.color = goldenGoalColor;
        }
        else
        {
            turnText.text = Localization.Format("TURNO DE {0}", TeamName(side));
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
        goalCrest.sprite = GetTeam(scorer).Crest;

        Color textColor = ReadableTextColor(goalColor);
        goalText.color = textColor;
        goalTeamText.color = textColor;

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
        turnText.text = Localization.Translate("FINAL DEL PARTIDO");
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
        homeTurnsText.text = Localization.Format("TURNOS {0}", data.GetTurnsLeft(TeamSide.Home));
        awayTurnsText.text = Localization.Format("TURNOS {0}", data.GetTurnsLeft(TeamSide.Away));
        homeTurnsText.color = color;
        awayTurnsText.color = color;
    }

    private void SetHighlight(TeamSide? side)
    {
        homeHighlight.enabled = side == TeamSide.Home;
        awayHighlight.enabled = side == TeamSide.Away;
    }

    private void ShowTeam(TeamSide side, TMP_Text nameText, Image crest, Image bar, Image highlight)
    {
        TeamData team = GetTeam(side);
        Color color = team.PrimaryColor;

        nameText.text = team.TeamName;
        nameText.color = color;
        crest.sprite = team.Crest;
        bar.color = color;
        highlight.color = new Color(color.r, color.g, color.b, HighlightAlpha);
    }

    private TeamData GetTeam(TeamSide side)
    {
        return gameManager.Spawner.GetTeamData(side);
    }

    private Color TeamColor(TeamSide side)
    {
        return GetTeam(side).PrimaryColor;
    }

    private string TeamName(TeamSide side)
    {
        return GetTeam(side).TeamName;
    }

    /// <summary>Dark text on light backgrounds (e.g. a white team), white text on the rest.</summary>
    private static Color ReadableTextColor(Color background)
    {
        return background.grayscale > 0.65f ? new Color(0.03f, 0.06f, 0.15f) : Color.white;
    }
}
