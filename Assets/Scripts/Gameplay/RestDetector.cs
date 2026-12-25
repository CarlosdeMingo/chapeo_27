// Descripción: comprueba que todos los cuerpos físicos estén parados durante un tiempo mínimo.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Detector de reposo. Considera que todo está parado cuando ningún cuerpo registrado supera
/// el umbral de velocidad durante un tiempo mínimo seguido. Así se evita dar el turno en el
/// instante en que una chapa casi se detiene pero aún va a chocar.
/// </summary>
public class RestDetector : MonoBehaviour
{
    [Tooltip("Velocidad (unidades/s) por debajo de la cual un cuerpo se considera parado.")]
    [SerializeField] private float speedThreshold = 0.05f;
    [Tooltip("Segundos seguidos que todo tiene que estar parado.")]
    [SerializeField] private float requiredRestTime = 0.3f;

    private readonly List<Rigidbody2D> bodies = new List<Rigidbody2D>();
    private float restTimer;

    /// <summary>
    /// Añade un cuerpo a vigilar.
    /// </summary>
    /// <param name="body">Rigidbody2D de una chapa o de la pelota.</param>
    public void Register(Rigidbody2D body)
    {
        if (body != null && !bodies.Contains(body)) bodies.Add(body);
    }

    /// <summary>
    /// Deja de vigilar todos los cuerpos.
    /// </summary>
    public void Clear()
    {
        bodies.Clear();
        restTimer = 0f;
    }

    /// <summary>
    /// Reinicia la cuenta de tiempo en reposo (se llama justo al disparar).
    /// </summary>
    public void ResetTimer()
    {
        restTimer = 0f;
    }

    /// <summary>
    /// Comprueba el reposo. Debe llamarse en cada frame mientras se simula.
    /// </summary>
    /// <param name="deltaTime">Tiempo del frame (Time.deltaTime).</param>
    /// <returns>True si todo lleva parado al menos el tiempo requerido.</returns>
    public bool CheckRest(float deltaTime)
    {
        if (IsAnyBodyMoving())
        {
            restTimer = 0f;
            return false;
        }

        restTimer += deltaTime;
        return restTimer >= requiredRestTime;
    }

    /// <summary>
    /// Detiene en seco todos los cuerpos (tiempo máximo de simulación, gol o fin de partida).
    /// </summary>
    public void StopAll()
    {
        foreach (Rigidbody2D body in bodies)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }

    private bool IsAnyBodyMoving()
    {
        float sqrThreshold = speedThreshold * speedThreshold;
        foreach (Rigidbody2D body in bodies)
        {
            if (body.linearVelocity.sqrMagnitude > sqrThreshold) return true;
        }
        return false;
    }
}
