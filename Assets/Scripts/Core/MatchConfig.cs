// Descripción: guarda el modo y los equipos elegidos en el menú para que lleguen a la escena de la partida.

using UnityEngine;

/// <summary>
/// Configuración de la próxima partida. Es estática porque los objetos del menú se destruyen al
/// cargar la escena Game, pero los campos estáticos se conservan. Así "Jugar otra vez" repite modo y equipos.
/// </summary>
public static class MatchConfig
{
    /// <summary>Equipo que juega como Home (null si no se ha elegido).</summary>
    public static TeamData HomeTeam { get; private set; }

    /// <summary>Equipo que juega como Away (null si no se ha elegido).</summary>
    public static TeamData AwayTeam { get; private set; }

    /// <summary>Modo de juego. Por defecto, dos jugadores.</summary>
    public static GameMode Mode { get; private set; }

    /// <summary>Nivel de la IA (null en el modo de dos jugadores).</summary>
    public static AIDifficulty Difficulty { get; private set; }

    /// <summary>
    /// Guarda el modo de la próxima partida.
    /// </summary>
    /// <param name="mode">Modo elegido.</param>
    /// <param name="difficulty">Nivel de la IA, o null si no juega.</param>
    public static void SetMode(GameMode mode, AIDifficulty difficulty)
    {
        Mode = mode;
        Difficulty = difficulty;
    }

    /// <summary>
    /// Indica si un equipo lo controla la IA. Siempre juega como Away.
    /// </summary>
    /// <param name="side">Equipo consultado.</param>
    /// <returns>True si lo controla la IA.</returns>
    public static bool IsAI(TeamSide side)
    {
        return Mode == GameMode.VsAI && side == TeamSide.Away;
    }

    /// <summary>
    /// Guarda los equipos de la próxima partida si la elección es válida.
    /// </summary>
    /// <param name="home">Equipo Home.</param>
    /// <param name="away">Equipo Away.</param>
    /// <returns>True si se han guardado; false si falta alguno o son el mismo.</returns>
    public static bool TrySetTeams(TeamData home, TeamData away)
    {
        if (home == null || away == null || home == away) return false;

        HomeTeam = home;
        AwayTeam = away;
        return true;
    }

    /// <summary>
    /// Borra la elección al arrancar el juego. En el editor, los campos estáticos pueden
    /// conservar los valores de la vez anterior que se dio a Play.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        HomeTeam = null;
        AwayTeam = null;
        SetMode(GameMode.TwoPlayers, null);
    }
}
