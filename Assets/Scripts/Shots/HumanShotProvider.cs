// Descripción: disparo del jugador humano con el ratón (Input System nuevo): seleccionar, arrastrar y soltar como un tirachinas.

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Implementación humana de IShotProvider. Durante el turno permite hacer clic en una chapa propia,
/// arrastrar para apuntar (dirección contraria al arrastre) y soltar para crear un ShotCommand.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class HumanShotProvider : MonoBehaviour, IShotProvider
{
    [Header("References")]
    [Tooltip("Cámara para convertir la posición del ratón a coordenadas del mundo. Si se deja vacía, usa Camera.main.")]
    [SerializeField] private Camera cam;

    [Header("Shot settings")]
    [Tooltip("Distancia de arrastre (unidades del mundo) que da la fuerza máxima.")]
    [SerializeField] private float maxDragDistance = 3f;
    [Tooltip("Arrastres más cortos que esto se consideran un clic sin disparo.")]
    [SerializeField] private float minDragDistance = 0.2f;
    [Tooltip("Impulso que recibe la chapa con el arrastre máximo.")]
    [SerializeField] private float maxForce = 15f;

    [Header("Aim line")]
    [Tooltip("Color de la línea con poca fuerza.")]
    [SerializeField] private Color weakColor = new Color(0.35f, 1f, 0.45f);
    [Tooltip("Color de la línea a media fuerza.")]
    [SerializeField] private Color mediumColor = new Color(1f, 0.85f, 0.2f);
    [Tooltip("Color de la línea con la fuerza máxima.")]
    [SerializeField] private Color strongColor = new Color(1f, 0.25f, 0.2f);
    [Tooltip("Grosor de la línea con poca fuerza y con la máxima, multiplicando el grosor del LineRenderer.")]
    [SerializeField] private Vector2 widthRange = new Vector2(0.7f, 1.6f);

    private LineRenderer aimLine;
    private List<Chapa> team;
    private Action<ShotCommand> onShotReady;
    private Chapa selected;
    private bool isActive;
    private float baseWidth;

    private void Awake()
    {
        aimLine = GetComponent<LineRenderer>();
        aimLine.positionCount = 2;
        aimLine.enabled = false;
        baseWidth = aimLine.widthMultiplier;

        if (cam == null) cam = Camera.main;
    }

    /// <summary>
    /// Empieza el turno del jugador humano.
    /// </summary>
    /// <param name="team">Chapas que el jugador puede seleccionar.</param>
    /// <param name="onShotReady">Se llama una vez cuando el jugador suelta un disparo válido.</param>
    public void BeginTurn(List<Chapa> team, Action<ShotCommand> onShotReady)
    {
        this.team = team;
        this.onShotReady = onShotReady;
        isActive = true;
    }

    /// <summary>
    /// Cancela el turno: quita la selección y deja de leer el ratón.
    /// </summary>
    public void CancelTurn()
    {
        ClearSelection();
        isActive = false;
        onShotReady = null;
    }

    private void Update()
    {
        if (!isActive) return;
        if (Time.timeScale == 0f) return; // paused: the clicks are for the pause menu

        Mouse mouse = Mouse.current;
        if (mouse == null) return; // no mouse connected

        Vector2 mouseWorld = GetMouseWorldPosition(mouse);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            TrySelect(mouseWorld);
        }
        else if (selected != null && mouse.leftButton.isPressed)
        {
            UpdateAimLine(GetPullVector(mouseWorld));
        }
        else if (selected != null && mouse.leftButton.wasReleasedThisFrame)
        {
            Release(mouseWorld);
        }
    }

    private void TrySelect(Vector2 mouseWorld)
    {
        Collider2D hit = Physics2D.OverlapPoint(mouseWorld);
        if (hit == null) return;

        Chapa chapa = hit.GetComponent<Chapa>();
        if (chapa == null || !team.Contains(chapa)) return; // only own chapas

        selected = chapa;
        selected.SetHighlight(true);
        aimLine.enabled = true;
        UpdateAimLine(Vector2.zero);
    }

    private void Release(Vector2 mouseWorld)
    {
        Vector2 pull = GetPullVector(mouseWorld);

        if (pull.magnitude < minDragDistance)
        {
            ClearSelection(); // too short: just a click, no shot
            return;
        }

        Vector2 impulse = pull / maxDragDistance * maxForce;
        ShotCommand shot = new ShotCommand(selected, impulse);

        // Copy the callback before clearing: the receiver may call BeginTurn again right away
        Action<ShotCommand> callback = onShotReady;
        ClearSelection();
        isActive = false;
        onShotReady = null;

        callback?.Invoke(shot);
    }

    /// <summary>Slingshot: from the mouse towards the chapa, clamped to the max distance.</summary>
    private Vector2 GetPullVector(Vector2 mouseWorld)
    {
        Vector2 pull = (Vector2)selected.transform.position - mouseWorld;
        return Vector2.ClampMagnitude(pull, maxDragDistance);
    }

    private void UpdateAimLine(Vector2 pull)
    {
        Vector2 start = selected.transform.position;
        aimLine.SetPosition(0, start);
        aimLine.SetPosition(1, start + pull); // shows where the chapa will go

        // The line shows the power: green and thin when weak, red and thick at full power
        float power = pull.magnitude / maxDragDistance;
        Color color = power < 0.5f
            ? Color.Lerp(weakColor, mediumColor, power * 2f)
            : Color.Lerp(mediumColor, strongColor, (power - 0.5f) * 2f);
        aimLine.startColor = new Color(color.r, color.g, color.b, 0.95f);
        aimLine.endColor = new Color(color.r, color.g, color.b, 0.45f);
        aimLine.widthMultiplier = baseWidth * Mathf.Lerp(widthRange.x, widthRange.y, power);
    }

    private void ClearSelection()
    {
        if (selected != null) selected.SetHighlight(false);
        selected = null;
        aimLine.enabled = false;
    }

    private Vector2 GetMouseWorldPosition(Mouse mouse)
    {
        Vector2 screenPos = mouse.position.ReadValue();

        // The camera may be tilted and in perspective: cast a ray from the mouse onto the z = 0 plane,
        // where the 2D physics lives. This also works with an orthographic top-down camera.
        Ray ray = cam.ScreenPointToRay(screenPos);
        Plane fieldPlane = new Plane(Vector3.forward, Vector3.zero);
        if (fieldPlane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }
        return cam.ScreenToWorldPoint(screenPos); // fallback: the ray is parallel to the field
    }
}