// Descripción: estado de fin de turno. Descuenta el turno, decide si sigue la partida (o gol de oro) y quién juega.

/// <summary>
/// Fin de un turno sin gol. Las reglas están en MatchData.FinishTurn; este estado solo decide
/// a qué estado pasar con el resultado.
/// </summary>
public class ResolveTurnState : IState
{
    private readonly GameManager gm;
    private bool matchOver;

    /// <summary>
    /// Crea el estado de fin de turno.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    public ResolveTurnState(GameManager gm)
    {
        this.gm = gm;
    }

    /// <summary>Termina el turno en el modelo; el siguiente turno es del equipo contrario.</summary>
    public void Enter()
    {
        matchOver = gm.Data.FinishTurn(gm.Data.CurrentTurn.Opposite());
    }

    /// <summary>Pasa al siguiente turno o al final de la partida.</summary>
    public void Tick()
    {
        if (matchOver) gm.ChangeState(new MatchEndState(gm));
        else gm.ChangeState(new AwaitingShotState(gm));
    }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }
}
