// Descripción: booster que está en marcha: qué efecto es, quién lo recogió y cuántos turnos le quedan.

/// <summary>
/// Un efecto en marcha durante la partida (clase C# pura). El BoosterEffect es un asset compartido
/// que no puede guardar estado, así que lo que cambia en cada partida se guarda aquí.
/// </summary>
public class ActiveBooster
{
    /// <summary>Efecto que se está aplicando.</summary>
    public BoosterEffect Effect { get; }

    /// <summary>Chapa que lo recogió, o null si el efecto es para todos.</summary>
    public Chapa Collector { get; }

    /// <summary>Turnos que le quedan.</summary>
    public int TurnsLeft { get; private set; }

    /// <summary>
    /// Crea un booster en marcha con su duración completa.
    /// </summary>
    /// <param name="effect">Efecto que se aplica.</param>
    /// <param name="collector">Chapa que lo recogió, o null si es para todos.</param>
    public ActiveBooster(BoosterEffect effect, Chapa collector)
    {
        Effect = effect;
        Collector = collector;
        TurnsLeft = effect.DurationTurns;
    }

    /// <summary>
    /// Descuenta un turno.
    /// </summary>
    /// <returns>True si el efecto se ha acabado.</returns>
    public bool ConsumeTurn()
    {
        TurnsLeft--;
        return TurnsLeft <= 0;
    }

    /// <summary>
    /// Vuelve a poner la duración completa (el efecto se ha repetido antes de acabarse).
    /// </summary>
    public void Renew()
    {
        TurnsLeft = Effect.DurationTurns;
    }
}
