// Descripción: guarda los equipos elegidos en el menú para que lleguen a la escena de la partida.

using UnityEngine;

/// <summary>
/// Configuración de la próxima partida. Es estática porque los objetos del menú se destruyen al
/// cargar la escena Game, pero los campos estáticos se conservan. Así "Jugar otra vez" repite equipos.
/// </summary>
public static class MatchConfig
{
    /// <summary>Equipo que juega como Home (null si no se ha elegido).</summary>
    public static TeamData HomeTeam { get; private set; }

    /// <summary>Equipo que juega como Away (null si no se ha elegido).</summary>
    public static TeamData AwayTeam { get; private set; }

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
    }
}
