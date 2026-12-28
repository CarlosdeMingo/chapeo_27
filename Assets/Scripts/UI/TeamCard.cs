// Descripción: tarjeta de un equipo en la pantalla de selección: escudo, nombre, color y barras de estadísticas.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Vista de un equipo en la pantalla de selección. Solo pinta lo que le dan: no sabe qué equipos
/// hay ni cuál se puede elegir. Hay dos en la pantalla, una por jugador, con el mismo código.
/// </summary>
public class TeamCard : MonoBehaviour
{
    private const float BackgroundAlpha = 0.22f; // same soft colour as the scoreboard

    [Header("Identity")]
    [SerializeField] private TMP_Text ownerText;
    [SerializeField] private Image background;
    [SerializeField] private Image crest;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image colorBar;

    [Header("Stat bars")]
    [Tooltip("Parte rellena de cada barra. Su ancho cambia moviendo su ancla derecha.")]
    [SerializeField] private RectTransform massFill;
    [SerializeField] private RectTransform powerFill;
    [SerializeField] private RectTransform speedFill;

    /// <summary>
    /// Pone quién juega con este equipo.
    /// </summary>
    /// <param name="owner">Texto de arriba de la tarjeta (jugador 1, tú, IA...).</param>
    public void SetOwner(string owner)
    {
        ownerText.text = owner;
    }

    /// <summary>
    /// Muestra un equipo en la tarjeta.
    /// </summary>
    /// <param name="team">Equipo que se muestra.</param>
    /// <param name="mass">Relleno de la barra de peso, de 0 a 1.</param>
    /// <param name="power">Relleno de la barra de potencia, de 0 a 1.</param>
    /// <param name="speed">Relleno de la barra de velocidad, de 0 a 1.</param>
    public void Show(TeamData team, float mass, float power, float speed)
    {
        Color color = team.PrimaryColor;

        crest.sprite = team.Crest;
        nameText.text = team.TeamName;
        nameText.color = color;
        colorBar.color = color;
        background.color = new Color(color.r, color.g, color.b, BackgroundAlpha);

        SetFill(massFill, mass);
        SetFill(powerFill, power);
        SetFill(speedFill, speed);
    }

    private static void SetFill(RectTransform fill, float amount)
    {
        // The right anchor is a fraction of the bar: 0 = empty, 1 = full
        fill.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
    }
}
