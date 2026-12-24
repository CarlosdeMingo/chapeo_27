// Descripción: patrón Command. Representa un disparo (qué chapa y con qué impulso) como un objeto.

using UnityEngine;

/// <summary>
/// Disparo empaquetado como objeto (patrón Command). Lo crean tanto el jugador humano como la IA,
/// y quien lo recibe solo tiene que llamar a Execute().
/// </summary>
public class ShotCommand
{
    /// <summary>Chapa que se dispara.</summary>
    public Chapa Chapa { get; }

    /// <summary>Impulso base del disparo (antes de multiplicadores como el Turbo).</summary>
    public Vector2 Impulse { get; }

    /// <summary>
    /// Crea un disparo.
    /// </summary>
    /// <param name="chapa">Chapa que se va a disparar.</param>
    /// <param name="impulse">Impulso base que recibirá la chapa.</param>
    public ShotCommand(Chapa chapa, Vector2 impulse)
    {
        Chapa = chapa;
        Impulse = impulse;
    }

    /// <summary>
    /// Ejecuta el disparo aplicando el impulso a la chapa.
    /// </summary>
    /// <param name="powerMultiplier">Multiplicador de potencia (1 = normal; lo usará el booster Turbo).</param>
    public void Execute(float powerMultiplier = 1f)
    {
        Chapa.ApplyImpulse(Impulse * powerMultiplier);
    }
}