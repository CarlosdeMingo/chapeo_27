// Descripción: efecto visual del terremoto: hace temblar la cámara durante un momento.

using UnityEngine;

/// <summary>
/// Aspecto del terremoto (patrón Observer): escucha al BoosterManager y pide a la cámara que tiemble.
/// El empujón está en EarthquakeBooster; quitar esto no rompe nada.
/// </summary>
public class EarthquakeView : MonoBehaviour
{
    [SerializeField] private BoosterManager boosterManager;
    [SerializeField] private MatchCamera matchCamera;
    [Tooltip("Segundos de temblor al máximo. Después se va apagando solo.")]
    [SerializeField] private float shakeTime = 0.8f;

    private float shakeTimer;

    private void OnEnable()
    {
        boosterManager.OnBoosterActivated += HandleActivated;
    }

    private void OnDisable()
    {
        boosterManager.OnBoosterActivated -= HandleActivated;
    }

    private void Update()
    {
        if (shakeTimer <= 0f) return;

        shakeTimer -= Time.deltaTime;
        matchCamera.Shake(1f); // the camera fades the shake every frame, so keep it at the maximum
    }

    private void HandleActivated(ActiveBooster booster)
    {
        if (booster.Effect is EarthquakeBooster) shakeTimer = shakeTime;
    }
}
