// Descripción: estado de fin de turno. Descuenta el turno, decide si sigue la partida (o gol de oro) y quién juega.

/// <summary>
/// Fin de un turno sin gol. Las reglas están en MatchData.FinishTurn; este estado solo decide
/// a qué estado pasar con el resultado. Dura un frame, pero un gol puede entrar justo en ese
/// momento: en ese caso el turno ya está descontado.
/// </summary>
public class ResolveTurnState : IState, IGoalListener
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

    /// <summary>Termina el turno (modelo y boosters); el siguiente turno es del equipo contrario.</summary>
    public void Enter()
    {
        matchOver = gm.FinishTurn(gm.Data.CurrentTurn.Opposite());
    }

    /// <summary>Pasa al siguiente turno o al final de la partida.</summary>
    public void Tick()
    {
        if (matchOver) gm.ChangeState(new MatchEndState(gm));
        else gm.ChangeState(new AwaitingShotState(gm));
    }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }

    /// <summary>
    /// Gol justo al cerrar el turno: el turno ya se ha descontado en Enter.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    public void HandleGoal(TeamSide scorer)
    {
        gm.ChangeState(new GoalState(gm, scorer, true));
    }
}
