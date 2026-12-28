// Descripción: menú principal: botones de jugar (abre la elección de modo) y salir del juego.

using UnityEngine;

/// <summary>
/// Menú principal. Solo reacciona a sus botones: "Jugar" abre la elección de modo, que
/// lleva a la selección de equipos y a la partida.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private ModeSelectUI modeSelect;

    /// <summary>
    /// Abre la elección de modo. Lo llama el botón "Jugar".
    /// </summary>
    public void PlayGame()
    {
        modeSelect.Open();
    }

    /// <summary>
    /// Cierra el juego. Lo llama el botón "Salir". En el editor, para el modo Play.
    /// </summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
