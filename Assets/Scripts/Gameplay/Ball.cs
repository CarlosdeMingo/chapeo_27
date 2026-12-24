// Descripción: la pelota. Solo se mueve por colisiones; expone si se mueve y cómo recolocarla.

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

    private Rigidbody2D rb;

    /// <summary>Cuerpo físico de la pelota (lo usará el RestDetector en la F3).</summary>
    public Rigidbody2D Body => rb;

    /// <summary>Indica si la pelota todavía se está moviendo.</summary>
    public bool IsMoving => rb.linearVelocity.sqrMagnitude > stopSpeed * stopSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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