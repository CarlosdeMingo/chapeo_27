// Descripción: chapa de un equipo. Encapsula su Rigidbody2D y ofrece configuración, impulso, estado de movimiento y recolocación.

using System;
using UnityEngine;

/// <summary>
/// Chapa de un equipo. Envuelve el Rigidbody2D para que el resto del juego no toque la física directamente:
/// solo puede configurarla con su equipo, aplicarle un impulso, preguntar si se mueve y recolocarla.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Chapa : MonoBehaviour
{
    // Path inside the prefab, by name, so it still works if the 3D model is replaced
    private const string DecorationsPath = "Model3D/Capsule/Decorations";
    private const string DefaultAccessory = "King"; // the one enabled in the prefab

    [Header("Team")]
    [SerializeField] private TeamSide side = TeamSide.Home;

    [Header("Movement")]
    [Tooltip("Por debajo de esta velocidad (unidades/s) se considera que la chapa está parada.")]
    [SerializeField] private float stopSpeed = 0.05f;

    [Header("Visuals")]
    [Tooltip("Objeto hijo que se enciende cuando la chapa está seleccionada.")]
    [SerializeField] private GameObject highlight;

    private Rigidbody2D rb;
    private float powerMultiplier = 1f;

    /// <summary>Equipo al que pertenece la chapa.</summary>
    public TeamSide Side => side;

    /// <summary>Cuerpo físico de la chapa (lo usa el RestDetector).</summary>
    public Rigidbody2D Body => rb;

    /// <summary>Potencia de su equipo (la IA la necesita para calcular la fuerza).</summary>
    public float PowerMultiplier => powerMultiplier;

    /// <summary>Indica si la chapa todavía se está moviendo.</summary>
    public bool IsMoving => rb.linearVelocity.sqrMagnitude > stopSpeed * stopSpeed;

    /// <summary>Se lanza al disparar la chapa (para el sonido). Recibe la fuerza del impulso.</summary>
    public event Action<float> OnShot;

    /// <summary>Se lanza cuando choca con otra chapa (para el sonido). Recibe la velocidad del choque; lo avisan las dos chapas.</summary>
    public event Action<float> OnChapaHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        SetHighlight(false);
    }

    /// <summary>
    /// Configura la chapa con los datos de su equipo: lado, estadísticas y aspecto.
    /// La llama el TeamSpawner justo después de crearla.
    /// </summary>
    /// <param name="data">Datos del equipo.</param>
    /// <param name="side">Lado del campo en el que juega.</param>
    public void Init(TeamData data, TeamSide side)
    {
        this.side = side;

        // Stats: only this instance changes, never the asset
        rb.mass = data.Mass;
        powerMultiplier = data.PowerMultiplier;

        // Look: the root sprite is the coloured ring
        GetComponent<SpriteRenderer>().color = data.PrimaryColor;
        SetAccessory(data.Accessory);
    }

    /// <summary>
    /// Aplica un impulso instantáneo a la chapa, multiplicado por la potencia de su equipo.
    /// </summary>
    /// <param name="impulse">Dirección y fuerza del impulso, en unidades de impulso de Unity.</param>
    public void ApplyImpulse(Vector2 impulse)
    {
        rb.AddForce(impulse * powerMultiplier, ForceMode2D.Impulse);
        OnShot?.Invoke(impulse.magnitude);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Both chapas report the same hit; the AudioManager's cooldown makes it sound only once
        if (collision.collider.GetComponent<Chapa>() != null)
        {
            OnChapaHit?.Invoke(collision.relativeVelocity.magnitude);
        }
    }

    /// <summary>
    /// Detiene la chapa y la coloca en una posición (se usa en cada saque).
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
    /// Cambia el tamaño y la masa de la chapa (booster de chapa gigante).
    /// </summary>
    /// <param name="sizeFactor">Por cuánto se multiplica el tamaño.</param>
    /// <param name="massFactor">Por cuánto se multiplica la masa.</param>
    public void MultiplySize(float sizeFactor, float massFactor)
    {
        transform.localScale *= sizeFactor; // scales the collider, the ring and the 3D model together
        rb.mass *= massFactor;
    }

    /// <summary>
    /// Enciende o apaga el resaltado de selección.
    /// </summary>
    /// <param name="on">True para mostrar el resaltado.</param>
    public void SetHighlight(bool on)
    {
        if (highlight != null) highlight.SetActive(on);
    }

    private void SetAccessory(string accessoryName)
    {
        Transform decorations = transform.Find(DecorationsPath);
        Transform accessory = decorations != null ? decorations.Find(accessoryName) : null;
        if (accessory == null)
        {
            Debug.LogWarning($"No existe el accesorio '{accessoryName}' en {DecorationsPath}. Se deja el del prefab.");
            return;
        }

        // Swap the default one for the team's (order matters if both are the same)
        Transform current = decorations.Find(DefaultAccessory);
        if (current != null) current.gameObject.SetActive(false);
        accessory.gameObject.SetActive(true);
    }
}
