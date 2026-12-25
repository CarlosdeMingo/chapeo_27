// Descripción: estado de simulación. Ejecuta el disparo y espera a que todo se pare; escucha los goles mientras tanto.

using UnityEngine;

/// <summary>
/// Simulación tras un disparo. Ejecuta el ShotCommand (patrón Command) y espera a que el
/// RestDetector diga que todo está parado, con un tiempo máximo de seguridad. Solo aquí se
/// escuchan las porterías, así que un gol fuera de la simulación se ignora sin ningún if.
/// </summary>
public class SimulatingState : IState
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

    /// <summary>Se suscribe a las porterías y ejecuta el disparo.</summary>
    public void Enter()
    {
        elapsed = 0f;
        gm.RestDetector.ResetTimer();
        gm.HomeGoal.OnGoalScored += OnGoal;
        gm.AwayGoal.OnGoalScored += OnGoal;
        shot.Execute();
    }

    /// <summary>Espera al reposo o al tiempo máximo.</summary>
    public void Tick()
    {
        elapsed += Time.deltaTime;

        if (gm.RestDetector.CheckRest(Time.deltaTime))
        {
            gm.ChangeState(new ResolveTurnState(gm));
        }
        else if (elapsed >= gm.Settings.MaxSimulationTime)
        {
            gm.RestDetector.StopAll(); // safety: never wait forever
            gm.ChangeState(new ResolveTurnState(gm));
        }
    }

    /// <summary>Se desuscribe de las porterías.</summary>
    public void Exit()
    {
        gm.HomeGoal.OnGoalScored -= OnGoal;
        gm.AwayGoal.OnGoalScored -= OnGoal;
    }

    private void OnGoal(TeamSide scorer)
    {
        gm.ChangeState(new GoalState(gm, scorer));
    }
}
