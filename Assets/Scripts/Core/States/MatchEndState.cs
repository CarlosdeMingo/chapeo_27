// Descripción: estado de fin de partida. Para todo y anuncia el resultado (el panel final llega en la F4).

using UnityEngine;

/// <summary>
/// Fin de la partida. Detiene los cuerpos, calcula el resultado y lanza OnMatchEnded.
/// En la F4 el EndPanel escuchará ese evento para mostrar victoria, derrota o empate.
/// </summary>
public class MatchEndState : IState
{
    private readonly GameManager gm;

    /// <summary>
    /// Crea el estado de fin de partida.
    /// </summary>
    /// <param name="gm">Contexto de la partida.</param>
    public MatchEndState(GameManager gm)
    {
        this.gm = gm;
    }

    /// <summary>Para todo y anuncia el resultado.</summary>
    public void Enter()
    {
        gm.RestDetector.StopAll();
        MatchResult result = gm.Data.GetResult();
        Debug.Log($"Fin de la partida: {result}. Home {gm.Data.HomeScore} - {gm.Data.AwayScore} Away");
        gm.NotifyMatchEnded(result);
    }

    /// <summary>La partida está terminada: no hace nada.</summary>
    public void Tick() { }

    /// <summary>No hay nada que limpiar.</summary>
    public void Exit() { }
}
