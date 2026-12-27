// Descripción: enumerado que identifica a los dos equipos por el lado del campo que defienden, y método para obtener el contrario.

/// <summary>
/// Lado del campo (y por tanto equipo). Home defiende la portería izquierda y Away la derecha.
/// </summary>
public enum TeamSide
{
    Home, // defends the left goal
    Away  // defends the right goal
}

/// <summary>
/// Métodos de ayuda para TeamSide.
/// </summary>
public static class TeamSideExtensions
{
    /// <summary>
    /// Devuelve el equipo contrario.
    /// </summary>
    /// <param name="side">Equipo de partida.</param>
    /// <returns>Away si se recibe Home, y Home si se recibe Away.</returns>
    public static TeamSide Opposite(this TeamSide side)
    {
        return side == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
    }
}
