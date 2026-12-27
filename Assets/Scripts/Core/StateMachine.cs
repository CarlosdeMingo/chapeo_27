// Descripción: patrón State. Máquina de estados genérica: guarda el estado actual y gestiona los cambios.

/// <summary>
/// Máquina de estados genérica. No sabe nada de fútbol: solo garantiza que al cambiar de estado
/// se llama a Exit del anterior y a Enter del nuevo, y que el estado actual recibe Tick cada frame.
/// </summary>
public class StateMachine
{
    /// <summary>Estado activo (null antes del primer cambio).</summary>
    public IState CurrentState { get; private set; }

    /// <summary>
    /// Sale del estado actual y entra en uno nuevo.
    /// </summary>
    /// <param name="newState">Estado al que se pasa.</param>
    public void ChangeState(IState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    /// <summary>
    /// Actualiza el estado actual. Debe llamarse desde un Update.
    /// </summary>
    public void Tick()
    {
        CurrentState?.Tick();
    }
}
