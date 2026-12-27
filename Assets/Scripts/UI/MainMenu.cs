// Descripción: menú principal: botones de jugar (abre la selección de equipos) y salir del juego.

using UnityEngine;

/// <summary>
/// Menú principal. Solo reacciona a sus botones: "Jugar" abre la selección de equipos, que es
/// la que empieza la partida. En la F7 aquí se elegirá también el modo de juego.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private TeamSelectUI teamSelect;

    /// <summary>
    /// Abre la selección de equipos. Lo llama el botón "Jugar".
    /// </summary>
    public void PlayGame()
    {
        teamSelect.Open();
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
