// Descripción: estado de espera del disparo. Pide un disparo al IShotProvider del equipo activo y lleva la cuenta atrás.

using UnityEngine;

/// <summary>
/// Turno de un equipo. No sabe si dispara una persona o la IA (patrón Strategy): solo pide un
/// disparo y espera el ShotCommand. Si se agota el tiempo, el equipo pierde el turno.
/// Las cosas del disparo anterior pueden seguir moviéndose; si la pelota entra en una portería
/// ahora, el gol cuenta, y el turno que se estaba esperando no se gasta.
/// </summary>
public class AwaitingShotState : IState, IGoalListener
{
    private readonly GameManager gm;
    private IShotProvider provider;
    private float timeLeft;

    /// <summary>
    /// Crea el estado de espera del disparo.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    public AwaitingShotState(GameManager gm)
    {
        this.gm = gm;
    }

    /// <summary>Empieza la cuenta atrás y pide el disparo.</summary>
    public void Enter()
    {
        TeamSide side = gm.Data.CurrentTurn;
        timeLeft = gm.Settings.TurnTimeLimit;
        gm.Data.TurnTimeLeft = timeLeft;
        gm.NotifyTurnChanged(side);

        string goldenGoal = gm.Data.IsGoldenGoal ? " [GOL DE ORO]" : "";
        Debug.Log($"Turno de {side}{goldenGoal}: le quedan {gm.Data.GetTurnsLeft(side)} turnos.");

        provider = gm.GetShotProvider(side);
        provider.BeginTurn(gm.Spawner.GetTeam(side), OnShotReady);
    }

    /// <summary>Descuenta el tiempo del turno.</summary>
    public void Tick()
    {
        timeLeft -= Time.deltaTime;
        gm.Data.TurnTimeLeft = Mathf.Max(0f, timeLeft);

        if (timeLeft <= 0f)
        {
            Debug.Log($"Se ha agotado el tiempo de {gm.Data.CurrentTurn}: pierde el turno.");
            gm.ChangeState(new ResolveTurnState(gm));
        }
    }

    /// <summary>Deja de escuchar al proveedor (por si se salió por tiempo).</summary>
    public void Exit()
    {
        provider.CancelTurn();
    }

    /// <summary>
    /// Gol de una pelota que seguía rodando: el turno anterior ya se descontó y el que se espera
    /// todavía no se ha jugado, así que no se gasta ninguno.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    public void HandleGoal(TeamSide scorer)
    {
        gm.ChangeState(new GoalState(gm, scorer, true));
    }

    private void OnShotReady(ShotCommand shot)
    {
        gm.ChangeState(new SimulatingState(gm, shot));
    }
}
