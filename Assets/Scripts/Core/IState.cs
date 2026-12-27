// Descripción: patrón State. Contrato común de todos los estados de la partida.

/// <summary>
/// Estado de la máquina de estados (patrón State). Cada estado de la partida es una clase
/// que implementa estos tres métodos.
/// </summary>
public interface IState
{
    /// <summary>Se llama una vez al entrar en el estado.</summary>
    void Enter();

    /// <summary>Se llama en cada frame mientras el estado está activo.</summary>
    void Tick();

    /// <summary>Se llama una vez al salir del estado. Aquí se limpia lo que hizo Enter.</summary>
    void Exit();
}
