// Descripción: pantalla final de la partida: resultado, escudos, marcador y botones de jugar otra vez y volver al menú.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla final (patrón Observer): está oculta y se muestra cuando el GameManager lanza
/// OnMatchEnded. "Jugar otra vez" recarga la escena, que es la forma más segura de reiniciar
/// la partida desde cero (ARQUITECTURA §8).
/// </summary>
public class EndPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [Tooltip("Objeto hijo con todo el panel; empieza oculto.")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Image homeCrest;
    [SerializeField] private Image awayCrest;

    [Header("Look")]
    [SerializeField] private Color drawColor = new Color(1f, 0.82f, 0.2f);

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        gameManager.OnMatchEnded += HandleMatchEnded;
    }

    private void OnDisable()
    {
        gameManager.OnMatchEnded -= HandleMatchEnded;
    }

    /// <summary>
    /// Reinicia la partida recargando la escena. Lo llama el botón "Jugar otra vez".
    /// </summary>
    public void PlayAgain()
    {
        SceneLoader.ReloadCurrent();
    }

    /// <summary>
    /// Vuelve al menú principal. Lo llama el botón "Menú".
    /// </summary>
    public void GoToMenu()
    {
        SceneLoader.LoadMainMenu();
    }

    private void HandleMatchEnded(MatchResult result)
    {
        TeamData home = gameManager.Spawner.GetTeamData(TeamSide.Home);
        TeamData away = gameManager.Spawner.GetTeamData(TeamSide.Away);

        switch (result)
        {
            case MatchResult.HomeWins: ShowWinner(TeamSide.Home, home); break;
            case MatchResult.AwayWins: ShowWinner(TeamSide.Away, away); break;
            default: ShowDraw(); break;
        }

        MatchData data = gameManager.Data;
        scoreText.text = $"{home.TeamName} {data.HomeScore} - {data.AwayScore} {away.TeamName}";
        homeCrest.sprite = home.Crest;
        awayCrest.sprite = away.Crest;
        panelRoot.SetActive(true);
    }

    private void ShowWinner(TeamSide side, TeamData winner)
    {
        if (MatchConfig.Mode == GameMode.TwoPlayers) resultText.text = Localization.Format("¡Gana {0}!", winner.TeamName);
        else resultText.text = Localization.Translate(MatchConfig.IsAI(side) ? "Has perdido" : "¡Has ganado!");

        resultText.color = winner.PrimaryColor;
    }

    private void ShowDraw()
    {
        resultText.text = Localization.Translate("Empate");
        resultText.color = drawColor;
    }
}
