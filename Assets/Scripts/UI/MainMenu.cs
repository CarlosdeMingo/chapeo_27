// Descripción: menú principal: botones de jugar y salir del juego.

using UnityEngine;

/// <summary>
/// Menú principal. Solo reacciona a sus botones; la carga de escenas la hace SceneLoader.
/// En la F5 y la F7 aquí se elegirán los equipos y el modo de juego.
/// </summary>
public class MainMenu : MonoBehaviour
{
    /// <summary>
    /// Empieza una partida. Lo llama el botón "Jugar".
    /// </summary>
    public void PlayGame()
    {
        SceneLoader.LoadGame();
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
