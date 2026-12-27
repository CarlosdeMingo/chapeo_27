// Descripción: booster que está en marcha: qué efecto es, quién lo recogió y cuántos turnos le quedan.

/// <summary>
/// Un efecto en marcha durante la partida (clase C# pura). El BoosterEffect es un asset compartido
/// que no puede guardar estado, así que lo que cambia en cada partida se guarda aquí.
/// </summary>
public class ActiveBooster
{
    private bool skipCurrentTurn;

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
    /// <param name="startedMidTurn">True si empieza con un turno a medias, que no se descuenta.</param>
    public ActiveBooster(BoosterEffect effect, Chapa collector, bool startedMidTurn)
    {
        Effect = effect;
        Collector = collector;
        Renew(startedMidTurn);
    }

    /// <summary>
    /// Descuenta un turno, salvo el que ya estaba en juego cuando empezó el efecto.
    /// </summary>
    /// <returns>True si el efecto se ha acabado.</returns>
    public bool ConsumeTurn()
    {
        if (skipCurrentTurn)
        {
            skipCurrentTurn = false;
            return false;
        }
        TurnsLeft--;
        return TurnsLeft <= 0;
    }

    /// <summary>
    /// Vuelve a poner la duración completa (el efecto se ha repetido antes de acabarse).
    /// </summary>
    /// <param name="startedMidTurn">True si hay un turno a medias, que no se descuenta.</param>
    public void Renew(bool startedMidTurn)
    {
        skipCurrentTurn = startedMidTurn;
        TurnsLeft = Effect.DurationTurns;
    }
}
