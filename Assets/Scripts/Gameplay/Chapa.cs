// Descripción: chapa de un equipo. Encapsula su Rigidbody2D y ofrece impulso, estado de movimiento y recolocación.

using UnityEngine;

/// <summary>
/// Chapa de un equipo. Envuelve el Rigidbody2D para que el resto del juego no toque la física directamente:
/// solo puede aplicarle un impulso, preguntar si se mueve y recolocarla.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Chapa : MonoBehaviour
{
    [Header("Team")]
    [SerializeField] private TeamSide side = TeamSide.Home;

    [Header("Movement")]
    [Tooltip("Por debajo de esta velocidad (unidades/s) se considera que la chapa está parada.")]
    [SerializeField] private float stopSpeed = 0.05f;

    [Header("Visuals")]
    [Tooltip("Objeto hijo que se enciende cuando la chapa está seleccionada.")]
    [SerializeField] private GameObject highlight;

    private Rigidbody2D rb;

    /// <summary>Equipo al que pertenece la chapa.</summary>
    public TeamSide Side => side;

    /// <summary>Cuerpo físico de la chapa (lo usará el RestDetector en la F3).</summary>
    public Rigidbody2D Body => rb;

    /// <summary>Indica si la chapa todavía se está moviendo.</summary>
    public bool IsMoving => rb.linearVelocity.sqrMagnitude > stopSpeed * stopSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        SetHighlight(false);
    }

    /// <summary>
    /// Aplica un impulso instantáneo a la chapa.
    /// </summary>
    /// <param name="impulse">Dirección y fuerza del impulso, en unidades de impulso de Unity.</param>
    public void ApplyImpulse(Vector2 impulse)
    {
        rb.AddForce(impulse, ForceMode2D.Impulse);
    }

    /// <summary>
    /// Detiene la chapa y la coloca en una posición (se usará tras cada gol).
    /// </summary>
    /// <param name="position">Posición del mundo donde colocar la chapa.</param>
    public void ResetTo(Vector2 position)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = position;
        transform.position = position; // keep Transform in sync this frame
    }

    /// <summary>
    /// Enciende o apaga el resaltado de selección.
    /// </summary>
    /// <param name="on">True para mostrar el resaltado.</param>
    public void SetHighlight(bool on)
    {
        if (highlight != null) highlight.SetActive(on);
    }
}