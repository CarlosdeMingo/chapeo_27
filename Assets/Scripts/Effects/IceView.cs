// Descripción: efecto visual del hielo: una capa azulada que aparece y desaparece poco a poco sobre el césped.

using UnityEngine;

/// <summary>
/// Aspecto de la pista helada (patrón Observer): escucha al BoosterManager y solo cambia la transparencia
/// de una capa sobre el césped. La física del hielo está en IceBooster; quitar esto no rompe nada.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class IceView : MonoBehaviour
{
    [SerializeField] private BoosterManager boosterManager;
    [Tooltip("Color del hielo. Su transparencia es la que tiene cuando está del todo visible.")]
    [SerializeField] private Color iceColor = new Color(0.72f, 0.92f, 1f, 0.6f);
    [Tooltip("Segundos que tarda en aparecer o desaparecer.")]
    [SerializeField] private float fadeTime = 0.8f;

    private SpriteRenderer sprite;
    private bool isFrozen;
    private float visibility; // 0 = grass, 1 = full ice

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        UpdateColor();
    }

    private void OnEnable()
    {
        boosterManager.OnBoosterActivated += HandleActivated;
        boosterManager.OnBoosterEnded += HandleEnded;
    }

    private void OnDisable()
    {
        boosterManager.OnBoosterActivated -= HandleActivated;
        boosterManager.OnBoosterEnded -= HandleEnded;
    }

    private void Update()
    {
        float target = isFrozen ? 1f : 0f;
        if (visibility == target) return;

        visibility = Mathf.MoveTowards(visibility, target, Time.deltaTime / fadeTime);
        UpdateColor();
    }

    private void HandleActivated(ActiveBooster booster)
    {
        if (booster.Effect is IceBooster) isFrozen = true; // the other boosters do not change the field
    }

    private void HandleEnded(ActiveBooster booster)
    {
        if (booster.Effect is IceBooster) isFrozen = false;
    }

    private void UpdateColor()
    {
        sprite.color = new Color(iceColor.r, iceColor.g, iceColor.b, iceColor.a * visibility);
    }
}
