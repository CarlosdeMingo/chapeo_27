// Descripción: estado de gol. Suma el gol, avisa a quien escuche y, tras la celebración, saca el que ha encajado.

using UnityEngine;

/// <summary>
/// Gol. Suma el gol en MatchData y lanza el evento de gol del GameManager. Si era gol de oro,
/// la partida termina; si no, tras la celebración saca el equipo que ha encajado.
/// Como la pelota puede entrar después de que haya pasado el turno, el estado que detecta el gol
/// indica si el turno del que disparó ya se había descontado.
/// </summary>
public class GoalState : IState
{
    private readonly GameManager gm;
    private readonly TeamSide scorer;
    private readonly bool turnAlreadyUsed;
    private float celebrationTimer;
    private bool matchOver;

    /// <summary>
    /// Crea el estado de gol.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="scorer">Equipo que ha marcado.</param>
    /// <param name="turnAlreadyUsed">True si el turno ya se había descontado antes del gol.</param>
    public GoalState(GameManager gm, TeamSide scorer, bool turnAlreadyUsed)
    {
        this.gm = gm;
        this.scorer = scorer;
        this.turnAlreadyUsed = turnAlreadyUsed;
    }

    /// <summary>Para todo, suma el gol y, si hace falta, termina el turno del que ha disparado.</summary>
    public void Enter()
    {
        gm.RestDetector.StopAll();

        bool wasGoldenGoal = gm.Data.IsGoldenGoal;
        gm.Data.AddGoal(scorer);
        Debug.Log($"¡Gol de {scorer}! Home {gm.Data.HomeScore} - {gm.Data.AwayScore} Away");
        gm.NotifyGoal(scorer);

        // The team that conceded kicks off next
        if (turnAlreadyUsed)
        {
            matchOver = wasGoldenGoal || !gm.Data.HasTurnsLeft();
            gm.Data.GiveTurnTo(scorer.Opposite());
        }
        else
        {
            matchOver = wasGoldenGoal || gm.Data.FinishTurn(scorer.Opposite());
        }
        celebrationTimer = gm.Settings.GoalCelebrationTime;
    }

    /// <summary>Espera la celebración y pasa al saque o al final.</summary>
    public void Tick()
    {
        celebrationTimer -= Time.deltaTime;
        if (celebrationTimer > 0f) return;

        if (matchOver) gm.ChangeState(new MatchEndState(gm));
        else gm.ChangeState(new KickoffState(gm));
    }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }
}
