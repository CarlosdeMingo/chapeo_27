// Descripción: animación y sonido de los botones: crecen y se iluminan al pasar el ratón y se hunden al pulsarlos.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Efecto de botón con las interfaces de eventos de la UI (IPointerEnterHandler, etc.): el EventSystem
/// avisa cuando el ratón entra, sale o pulsa, y el botón anima su escala y su color. Usa el tiempo
/// sin escalar para que funcione también con el juego en pausa (Time.timeScale = 0).
/// </summary>
[RequireComponent(typeof(Image))]
public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressedScale = 0.94f;
    [Tooltip("Cuánto se aclara el color al pasar el ratón (0 = nada, 1 = blanco).")]
    [SerializeField] private float hoverBrighten = 0.18f;
    [Tooltip("Velocidad de la animación.")]
    [SerializeField] private float speed = 14f;
    [Tooltip("Sonidos de la interfaz de la escena (opcional). Lo asigna Chapas › Montar sonido (F8).")]
    [SerializeField] private UISounds sounds;

    private Image image;
    private Color baseColor;
    private bool isHovered;
    private bool isPressed;

    private void Awake()
    {
        image = GetComponent<Image>();
        baseColor = image.color;
    }

    private void OnDisable()
    {
        // A hidden panel must come back with its buttons at rest
        isHovered = false;
        isPressed = false;
        transform.localScale = Vector3.one;
        if (image != null) image.color = baseColor;
    }

    private void Update()
    {
        float targetScale = isPressed ? pressedScale : (isHovered ? hoverScale : 1f);
        Color targetColor = isHovered ? Color.Lerp(baseColor, Color.white, hoverBrighten) : baseColor;

        float t = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime); // smooth and frame-rate independent
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, t);
        image.color = Color.Lerp(image.color, targetColor, t);
    }

    /// <summary>
    /// Cambia el color de reposo del botón (por ejemplo, el botón del idioma elegido).
    /// </summary>
    /// <param name="color">Nuevo color de reposo.</param>
    public void SetBaseColor(Color color)
    {
        baseColor = color;
        if (image == null) image = GetComponent<Image>();
        image.color = isHovered ? Color.Lerp(baseColor, Color.white, hoverBrighten) : baseColor;
    }

    /// <summary>El ratón entra en el botón.</summary>
    /// <param name="eventData">Datos del evento.</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        if (sounds != null) sounds.PlayHover();
    }

    /// <summary>El ratón sale del botón.</summary>
    /// <param name="eventData">Datos del evento.</param>
    public void OnPointerExit(PointerEventData eventData) { isHovered = false; isPressed = false; }

    /// <summary>Se pulsa el botón.</summary>
    /// <param name="eventData">Datos del evento.</param>
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        if (sounds != null) sounds.PlayClick();
    }

    /// <summary>Se suelta el botón.</summary>
    /// <param name="eventData">Datos del evento.</param>
    public void OnPointerUp(PointerEventData eventData) { isPressed = false; }
}
