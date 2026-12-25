// Descripción: menú de pausa de la partida: Esc pausa y reanuda; botones de continuar, reiniciar y volver al menú.

using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Pausa de la partida. Pausar es parar el tiempo del juego (Time.timeScale = 0): la física, la
/// cuenta atrás del turno y las animaciones se detienen solas, sin tocar ningún otro script.
/// Al terminar la partida la pausa se desactiva, porque ya se muestra la pantalla final.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [Tooltip("Objeto hijo con todo el panel de pausa; empieza oculto.")]
    [SerializeField] private GameObject panelRoot;

    private bool isPaused;
    private bool matchEnded;

    /// <summary>Indica si la partida está en pausa.</summary>
    public bool IsPaused => isPaused;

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
        Time.timeScale = 1f; // never leave the game frozen when this object goes away
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || matchEnded) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    /// <summary>
    /// Para el juego y muestra el menú de pausa.
    /// </summary>
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        panelRoot.SetActive(true);
    }

    /// <summary>
    /// Quita la pausa. Lo llaman Esc y el botón "Continuar".
    /// </summary>
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Empieza la partida de nuevo. Lo llama el botón "Reiniciar".
    /// </summary>
    public void Restart()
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
        matchEnded = true;
        if (isPaused) Resume();
    }
}
