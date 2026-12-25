// Descripción: interfaz para los estados de la partida que reaccionan a un gol.

/// <summary>
/// La implementan los estados en los que un gol cuenta (esperando el disparo, simulando y
/// cerrando el turno). El GameManager escucha siempre las porterías y pasa el gol al estado
/// actual solo si implementa esta interfaz: en el saque, la celebración o el final un gol se
/// ignora sin ningún if por estado.
/// </summary>
public interface IGoalListener
{
    /// <summary>
    /// Reacciona a un gol marcado mientras este estado está activo.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    void HandleGoal(TeamSide scorer);
}
