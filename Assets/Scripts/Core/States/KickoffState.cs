// Descripción: estado de saque. Coloca chapas y pelota en la formación y da el turno al equipo que saca.

using UnityEngine;

/// <summary>
/// Saque (inicial o tras un gol). El equipo que saca ya está decidido en MatchData.CurrentTurn;
/// este estado solo recoloca todo y pasa a esperar el disparo en el frame siguiente.
/// </summary>
public class KickoffState : IState
{
    private readonly GameManager gm;

    /// <summary>
    /// Crea el estado de saque.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    public KickoffState(GameManager gm)
    {
        this.gm = gm;
    }

    /// <summary>Recoloca la formación.</summary>
    public void Enter()
    {
        gm.Spawner.ResetFormation();
        Debug.Log($"Saque de {gm.Data.CurrentTurn}. Home {gm.Data.HomeScore} - {gm.Data.AwayScore} Away");
    }

    /// <summary>Un frame después (ya recolocado) pasa a esperar el disparo.</summary>
    public void Tick()
    {
        gm.ChangeState(new AwaitingShotState(gm));
    }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }
}
