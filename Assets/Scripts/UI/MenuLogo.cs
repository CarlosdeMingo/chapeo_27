// Descripción: animación suave del logo del menú en el videomarcador: la chapa del "27" se balancea y el borde brilla.

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Da vida al logo del menú sin cambiar su diseño: balancea la chapa con el número y hace "respirar"
/// el brillo del borde de la pantalla.
/// </summary>
public class MenuLogo : MonoBehaviour
{
    [SerializeField] private RectTransform cap;
    [SerializeField] private Image glow;
    [SerializeField] private float capSwingDegrees = 6f;
    [SerializeField] private float capSwingSpeed = 1.6f;
    [SerializeField] private float glowPulseSpeed = 1.2f;

    private float capBaseAngle;
    private Color glowBaseColor;

    private void Start()
    {
        capBaseAngle = cap.localEulerAngles.z;
        glowBaseColor = glow.color;
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        cap.localRotation = Quaternion.Euler(0f, 0f, capBaseAngle + Mathf.Sin(t * capSwingSpeed) * capSwingDegrees);
        cap.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(t * capSwingSpeed * 2f));

        float pulse = 0.65f + 0.35f * (0.5f + 0.5f * Mathf.Sin(t * glowPulseSpeed));
        glow.color = new Color(glowBaseColor.r, glowBaseColor.g, glowBaseColor.b, glowBaseColor.a * pulse);
    }
}
