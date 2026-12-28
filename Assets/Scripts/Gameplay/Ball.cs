// Descripción: la pelota. Solo se mueve por colisiones; expone si se mueve, cómo recolocarla y avisa de sus choques.

using System;
using UnityEngine;

/// <summary>
/// Pelota del partido. No recibe disparos: solo se mueve cuando la golpean las chapas.
/// Encapsula su Rigidbody2D igual que la Chapa.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    [Tooltip("Por debajo de esta velocidad (unidades/s) se considera que la pelota está parada.")]
    [SerializeField] private float stopSpeed = 0.05f;
    [Tooltip("A partir de esta velocidad de choque se avisa de un golpe fuerte (para efectos como el temblor de cámara).")]
    [SerializeField] private float hardHitSpeed = 8f;

    private Rigidbody2D rb;

    /// <summary>Cuerpo físico de la pelota (lo usará el RestDetector en la F3).</summary>
    public Rigidbody2D Body => rb;

    /// <summary>Indica si la pelota todavía se está moviendo.</summary>
    public bool IsMoving => rb.linearVelocity.sqrMagnitude > stopSpeed * stopSpeed;

    /// <summary>Se lanza cuando la pelota choca fuerte. El parámetro es la velocidad del choque.</summary>
    public event Action<float> OnHardHit;

    /// <summary>Se lanza en cada choque de la pelota (para el sonido). Recibe la velocidad del choque y si ha sido contra una chapa.</summary>
    public event Action<float, bool> OnHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        bool hitChapa = collision.collider.GetComponent<Chapa>() != null; // otherwise a wall or a goal
        OnHit?.Invoke(speed, hitChapa);
        if (speed >= hardHitSpeed) OnHardHit?.Invoke(speed);
    }

    /// <summary>
    /// Detiene la pelota y la coloca en una posición (saque inicial y tras cada gol).
    /// </summary>
    /// <param name="position">Posición del mundo donde colocar la pelota.</param>
    public void ResetTo(Vector2 position)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = position;
        transform.position = position; // keep Transform in sync this frame
    }
}