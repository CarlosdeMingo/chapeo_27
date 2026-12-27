// Descripción: cámara de la partida: más cerca del campo, sigue la pelota con suavidad y tiembla en los goles y golpes fuertes.

using UnityEngine;

/// <summary>
/// Cámara dinámica (patrón Observer): se suscribe al gol del GameManager y a los golpes fuertes de la
/// pelota para temblar, sin que la lógica del juego sepa que existe. Cada frame mira a un punto que se
/// desplaza un poco hacia la pelota, limitado para que el campo no se salga de la pantalla.
/// El temblor usa ruido Perlin con un "trauma" que se va gastando: varios golpes seguidos se suman.
/// </summary>
public class MatchCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Ball ball;

    [Header("Framing")]
    [Tooltip("Centro del campo al que mira la cámara cuando la pelota está en el centro.")]
    [SerializeField] private Vector3 fieldCenter = new Vector3(0f, 1.1f, 0f);
    [Tooltip("Posición de la cámara respecto al punto al que mira (el cielo es -Z).")]
    [SerializeField] private Vector3 offset = new Vector3(0f, -12.3f, -15.3f);
    [Tooltip("Cuánto se acerca el encuadre a la pelota (0 = fijo, 1 = la sigue del todo).")]
    [SerializeField] private float followAmount = 0.3f;
    [Tooltip("Desplazamiento máximo del encuadre respecto al centro, en X e Y.")]
    [SerializeField] private Vector2 maxFollow = new Vector2(1.8f, 0.6f);
    [Tooltip("Segundos que tarda el encuadre en alcanzar a la pelota (más = más suave).")]
    [SerializeField] private float smoothTime = 0.7f;

    [Header("Shake")]
    [Tooltip("Desplazamiento máximo del temblor, en unidades del mundo.")]
    [SerializeField] private float maxShakeOffset = 0.35f;
    [Tooltip("Velocidad del ruido del temblor.")]
    [SerializeField] private float shakeFrequency = 22f;
    [Tooltip("Trauma que se pierde por segundo (más = el temblor dura menos).")]
    [SerializeField] private float traumaDecay = 1.6f;
    [Tooltip("Trauma de un gol (0..1).")]
    [SerializeField] private float goalTrauma = 0.9f;
    [Tooltip("Velocidad de choque de la pelota a la que el temblor es máximo.")]
    [SerializeField] private float strongHitSpeed = 18f;

    private Vector3 focus;
    private Vector3 focusVelocity;
    private float trauma;

    private void OnEnable()
    {
        gameManager.OnGoalScored += HandleGoal;
        ball.OnHardHit += HandleHardHit;
    }

    private void OnDisable()
    {
        gameManager.OnGoalScored -= HandleGoal;
        ball.OnHardHit -= HandleHardHit;
    }

    private void Start()
    {
        SnapToStart();
    }

    /// <summary>
    /// Coloca la cámara en su encuadre inicial, sin seguimiento ni temblor. La herramienta del editor
    /// la usa para que la escena guardada ya se vea como al empezar la partida.
    /// </summary>
    public void SnapToStart()
    {
        focus = fieldCenter;
        focusVelocity = Vector3.zero;
        trauma = 0f;
        ApplyPose(Vector3.zero);
    }

    private void LateUpdate()
    {
        // Frame: a point between the centre and the ball, clamped so the pitch stays on screen
        Vector3 ballOffset = (ball.transform.position - fieldCenter) * followAmount;
        ballOffset.x = Mathf.Clamp(ballOffset.x, -maxFollow.x, maxFollow.x);
        ballOffset.y = Mathf.Clamp(ballOffset.y, -maxFollow.y, maxFollow.y);
        ballOffset.z = 0f;
        focus = Vector3.SmoothDamp(focus, fieldCenter + ballOffset, ref focusVelocity, smoothTime);

        trauma = Mathf.Max(0f, trauma - traumaDecay * Time.deltaTime);
        ApplyPose(GetShakeOffset());
    }

    /// <summary>
    /// Hace temblar la cámara. Varios temblores seguidos se suman (hasta el máximo).
    /// </summary>
    /// <param name="amount">Intensidad entre 0 (nada) y 1 (máximo).</param>
    public void Shake(float amount)
    {
        trauma = Mathf.Clamp01(trauma + amount);
    }

    private void ApplyPose(Vector3 shake)
    {
        transform.position = focus + offset + shake;
        transform.rotation = Quaternion.LookRotation(-offset, Vector3.back); // screen-up = sky
    }

    private Vector3 GetShakeOffset()
    {
        if (trauma <= 0f) return Vector3.zero;

        float strength = trauma * trauma * maxShakeOffset; // squared: small hits barely move it
        float t = Time.time * shakeFrequency;
        float x = Mathf.PerlinNoise(t, 0.3f) * 2f - 1f;
        float y = Mathf.PerlinNoise(0.7f, t) * 2f - 1f;
        return (transform.right * x + transform.up * y) * strength;
    }

    private void HandleGoal(TeamSide scorer)
    {
        Shake(goalTrauma);
    }

    private void HandleHardHit(float speed)
    {
        Shake(0.45f * Mathf.Clamp01(speed / strongHitSpeed));
    }
}
