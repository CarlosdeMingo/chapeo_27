// Descripción: cámara del menú principal: se balancea despacio alrededor del estadio.

using UnityEngine;

/// <summary>
/// Mueve la cámara del menú de lado a lado alrededor del centro del campo, para que el estadio
/// de fondo no se vea como una imagen fija. El "cielo" del juego es −Z (ARQUITECTURA §7).
/// </summary>
public class MenuCamera : MonoBehaviour
{
    [SerializeField] private Vector3 target = new Vector3(0f, 1.5f, 0f);
    [Tooltip("Distancia en horizontal desde el centro del campo.")]
    [SerializeField] private float distance = 16f;
    [Tooltip("Altura de la cámara sobre el césped.")]
    [SerializeField] private float height = 11f;
    [Tooltip("Grados que gira a cada lado.")]
    [SerializeField] private float swingAngle = 25f;
    [SerializeField] private float swingSpeed = 0.15f;

    private void LateUpdate()
    {
        ApplyPose(swingAngle * Mathf.Sin(Time.time * swingSpeed));
    }

    /// <summary>
    /// Coloca la cámara girada un ángulo alrededor del estadio. La herramienta del editor la usa con
    /// 0 grados para que la escena guardada ya se vea como al empezar.
    /// </summary>
    /// <param name="angleDegrees">Ángulo respecto a la vista frontal, en grados.</param>
    public void ApplyPose(float angleDegrees)
    {
        float angle = angleDegrees * Mathf.Deg2Rad;
        Vector3 position = target + new Vector3(Mathf.Sin(angle) * distance, -Mathf.Cos(angle) * distance, -height);

        transform.position = position;
        transform.rotation = Quaternion.LookRotation(target - position, Vector3.back); // screen-up = sky
    }
}
