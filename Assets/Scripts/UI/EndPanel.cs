// Descripción: pantalla final de la partida: resultado, marcador y botones de jugar otra vez y volver al menú.

using TMPro;
using UnityEngine;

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

    [Header("Look")]
    [SerializeField] private Color homeColor = new Color(0.3f, 0.62f, 1f);
    [SerializeField] private Color awayColor = new Color(1f, 0.32f, 0.28f);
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
        resultText.text = ResultMessage(result);
        resultText.color = ResultColor(result);
        MatchData data = gameManager.Data;
        scoreText.text = $"HOME {data.HomeScore} - {data.AwayScore} AWAY";
        panelRoot.SetActive(true);
    }

    private Color ResultColor(MatchResult result)
    {
        switch (result)
        {
            case MatchResult.HomeWins: return homeColor;
            case MatchResult.AwayWins: return awayColor;
            default: return drawColor;
        }
    }

    private static string ResultMessage(MatchResult result)
    {
        switch (result)
        {
            case MatchResult.HomeWins: return "¡Gana HOME!";
            case MatchResult.AwayWins: return "¡Gana AWAY!";
            default: return "Empate";
        }
    }
}
