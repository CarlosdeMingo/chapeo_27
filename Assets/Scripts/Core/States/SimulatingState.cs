// Descripción: estado de simulación. Ejecuta el disparo y, en cuanto todo se para o pasa un tiempo corto, da paso al siguiente turno.

using UnityEngine;

/// <summary>
/// Simulación tras un disparo. Ejecuta el ShotCommand (patrón Command) y pasa a cerrar el turno
/// cuando el RestDetector dice que todo está parado o cuando pasa el tiempo de relevo
/// (MatchSettings.TurnHandoverTime), lo que ocurra antes. Las cosas pueden seguir moviéndose
/// durante el turno siguiente, para que el juego sea más dinámico.
/// Si entra un gol aquí, cuenta como el turno del que acaba de disparar.
/// </summary>
public class SimulatingState : IState, IGoalListener
{
    private readonly GameManager gm;
    private readonly ShotCommand shot;
    private float elapsed;

    /// <summary>
    /// Crea el estado de simulación.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    /// <param name="shot">Disparo que se va a ejecutar.</param>
    public SimulatingState(GameManager gm, ShotCommand shot)
    {
        this.gm = gm;
        this.shot = shot;
    }

    /// <summary>Ejecuta el disparo, con el turbo de su equipo si lo tiene.</summary>
    public void Enter()
    {
        elapsed = 0f;
        gm.RestDetector.ResetTimer();
        shot.Execute(gm.Data.GetPowerMultiplier(shot.Chapa.Side));
    }

    /// <summary>Espera al reposo o al tiempo de relevo, sin parar nada.</summary>
    public void Tick()
    {
        elapsed += Time.deltaTime;

        bool allStopped = gm.RestDetector.CheckRest(Time.deltaTime);
        if (allStopped || elapsed >= gm.Settings.TurnHandoverTime)
        {
            gm.ChangeState(new ResolveTurnState(gm));
        }
    }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }

    /// <summary>
    /// Gol durante la simulación: el turno del que ha disparado todavía no se ha descontado.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    public void HandleGoal(TeamSide scorer)
    {
        gm.ChangeState(new GoalState(gm, scorer, false));
    }
}
