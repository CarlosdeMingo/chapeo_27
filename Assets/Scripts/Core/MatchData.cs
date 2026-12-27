// Descripción: modelo de la partida (clase C# pura): marcador, turnos, gol de oro y reglas de fin de turno.

/// <summary>
/// Estado de la partida separado de la vista (no es MonoBehaviour). Guarda marcador, turnos
/// y gol de oro, y contiene las reglas de qué pasa al terminar un turno. Los estados solo le
/// piden cosas; la UI solo la lee.
/// </summary>
public class MatchData
{
    private readonly int goldenGoalTurns;
    private int homeTurnsLeft;
    private int awayTurnsLeft;
    private float homePower = 1f;
    private float awayPower = 1f;

    /// <summary>Goles del equipo Home.</summary>
    public int HomeScore { get; private set; }

    /// <summary>Goles del equipo Away.</summary>
    public int AwayScore { get; private set; }

    /// <summary>Equipo que tiene el turno.</summary>
    public TeamSide CurrentTurn { get; private set; }

    /// <summary>Indica si se está jugando el gol de oro.</summary>
    public bool IsGoldenGoal { get; private set; }

    /// <summary>Segundos que le quedan al turno actual (lo escribe AwaitingShotState y lo leerá el HUD).</summary>
    public float TurnTimeLeft { get; set; }

    /// <summary>Indica si el marcador está empatado.</summary>
    public bool IsDraw => HomeScore == AwayScore;

    /// <summary>
    /// Crea una partida nueva con el marcador a cero.
    /// </summary>
    /// <param name="turnsPerTeam">Turnos de cada equipo en la parte normal.</param>
    /// <param name="goldenGoalTurns">Turnos de cada equipo en el gol de oro.</param>
    /// <param name="firstTurn">Equipo que hace el saque inicial.</param>
    public MatchData(int turnsPerTeam, int goldenGoalTurns, TeamSide firstTurn)
    {
        homeTurnsLeft = turnsPerTeam;
        awayTurnsLeft = turnsPerTeam;
        this.goldenGoalTurns = goldenGoalTurns;
        CurrentTurn = firstTurn;
    }

    /// <summary>
    /// Devuelve los turnos que le quedan a un equipo.
    /// </summary>
    /// <param name="side">Equipo consultado.</param>
    /// <returns>Número de turnos restantes.</returns>
    public int GetTurnsLeft(TeamSide side)
    {
        return side == TeamSide.Home ? homeTurnsLeft : awayTurnsLeft;
    }

    /// <summary>
    /// Devuelve el multiplicador temporal de fuerza de un equipo (1 = sin turbo).
    /// </summary>
    /// <param name="side">Equipo consultado.</param>
    /// <returns>Multiplicador de sus disparos.</returns>
    public float GetPowerMultiplier(TeamSide side)
    {
        return side == TeamSide.Home ? homePower : awayPower;
    }

    /// <summary>
    /// Multiplica la fuerza de los disparos de un equipo (booster turbo).
    /// </summary>
    /// <param name="side">Equipo que cambia.</param>
    /// <param name="factor">Por cuánto se multiplica; para deshacerlo, el inverso.</param>
    public void MultiplyPower(TeamSide side, float factor)
    {
        if (side == TeamSide.Home) homePower *= factor;
        else awayPower *= factor;
    }

    /// <summary>
    /// Suma un gol al equipo que ha marcado.
    /// </summary>
    /// <param name="scorer">Equipo que ha marcado.</param>
    public void AddGoal(TeamSide scorer)
    {
        if (scorer == TeamSide.Home) HomeScore++;
        else AwayScore++;
    }

    /// <summary>
    /// Termina el turno actual: lo descuenta, comprueba si acaba la partida (o empieza el gol de oro)
    /// y da el turno al equipo indicado si le quedan turnos.
    /// </summary>
    /// <param name="preferredNext">Equipo que debería jugar después (el contrario, o el que ha encajado).</param>
    /// <returns>True si la partida ha terminado.</returns>
    public bool FinishTurn(TeamSide preferredNext)
    {
        ConsumeTurn(CurrentTurn);

        if (!HasTurnsLeft())
        {
            if (!IsDraw || IsGoldenGoal) return true; // someone won, or golden goal used up
            StartGoldenGoal();
        }

        GiveTurnTo(preferredNext);
        return false;
    }

    /// <summary>
    /// Da el siguiente turno a un equipo sin gastar ningún turno. Se usa cuando entra un gol
    /// después de que el turno del que disparó ya se haya descontado (la pelota seguía rodando).
    /// Si ese equipo no tiene turnos, juega el otro.
    /// </summary>
    /// <param name="preferredNext">Equipo que debería jugar (normalmente el que ha encajado).</param>
    public void GiveTurnTo(TeamSide preferredNext)
    {
        CurrentTurn = GetTurnsLeft(preferredNext) > 0 ? preferredNext : preferredNext.Opposite();
    }

    /// <summary>
    /// Calcula el resultado según el marcador actual.
    /// </summary>
    /// <returns>Quién gana, o empate.</returns>
    public MatchResult GetResult()
    {
        if (HomeScore > AwayScore) return MatchResult.HomeWins;
        if (AwayScore > HomeScore) return MatchResult.AwayWins;
        return MatchResult.Draw;
    }

    /// <summary>
    /// Indica si a algún equipo le quedan turnos (en la parte normal o en el gol de oro).
    /// </summary>
    /// <returns>True si la partida puede seguir.</returns>
    public bool HasTurnsLeft()
    {
        return homeTurnsLeft > 0 || awayTurnsLeft > 0;
    }

    private void ConsumeTurn(TeamSide side)
    {
        if (side == TeamSide.Home && homeTurnsLeft > 0) homeTurnsLeft--;
        else if (side == TeamSide.Away && awayTurnsLeft > 0) awayTurnsLeft--;
    }

    private void StartGoldenGoal()
    {
        IsGoldenGoal = true;
        homeTurnsLeft = goldenGoalTurns;
        awayTurnsLeft = goldenGoalTurns;
    }
}
