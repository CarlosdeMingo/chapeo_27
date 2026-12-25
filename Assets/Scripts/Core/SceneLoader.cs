// Descripción: carga de escenas del juego en un solo sitio (menú, partida, reiniciar), siempre con el tiempo en marcha.

using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Punto único para cambiar de escena. Así los nombres de escena no se repiten por el código y
/// nunca se carga una escena con el juego en pausa (Time.timeScale = 0), que es un error típico
/// al reiniciar (ARQUITECTURA §8).
/// </summary>
public static class SceneLoader
{
    /// <summary>Nombre de la escena del menú principal (debe estar en la build).</summary>
    public const string MainMenuScene = "MainMenu";

    /// <summary>Nombre de la escena de la partida (debe estar en la build).</summary>
    public const string GameScene = "Game";

    /// <summary>
    /// Carga el menú principal.
    /// </summary>
    public static void LoadMainMenu()
    {
        Load(MainMenuScene);
    }

    /// <summary>
    /// Empieza una partida nueva.
    /// </summary>
    public static void LoadGame()
    {
        Load(GameScene);
    }

    /// <summary>
    /// Vuelve a cargar la escena actual (jugar otra vez / reiniciar).
    /// </summary>
    public static void ReloadCurrent()
    {
        Load(SceneManager.GetActiveScene().name);
    }

    private static void Load(string sceneName)
    {
        Time.timeScale = 1f; // never load a scene while paused
        SceneManager.LoadScene(sceneName);
    }
}
