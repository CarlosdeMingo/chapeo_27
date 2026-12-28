// Descripción: interfaz de los boosters: mensaje grande al activarse uno y lista de los que están en marcha.

using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Interfaz de los boosters (patrón Observer): se suscribe al BoosterManager y solo pinta.
/// Va aparte del HUD del videomarcador para que cada clase tenga una sola responsabilidad.
/// </summary>
public class BoosterHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoosterManager boosterManager;
    [Tooltip("Para saber el nombre del equipo que ha recogido un booster.")]
    [SerializeField] private GameManager gameManager;

    [Header("Message")]
    [SerializeField] private GameObject messageRoot;
    [SerializeField] private TMP_Text messageText;
    [Tooltip("Segundos que se ve el mensaje.")]
    [SerializeField] private float messageTime = 1.8f;

    [Header("Active boosters")]
    [SerializeField] private TMP_Text activeText;

    private float messageTimer;

    private void Awake()
    {
        messageRoot.SetActive(false);
        activeText.text = "";
    }

    private void OnEnable()
    {
        boosterManager.OnBoosterActivated += HandleActivated;
        boosterManager.OnBoostersUpdated += RefreshActive;
    }

    private void OnDisable()
    {
        boosterManager.OnBoosterActivated -= HandleActivated;
        boosterManager.OnBoostersUpdated -= RefreshActive;
    }

    private void Update()
    {
        if (messageTimer <= 0f) return;

        messageTimer -= Time.deltaTime;
        float elapsed = messageTime - messageTimer;
        float pop = 1f + 0.35f * Mathf.Exp(-elapsed * 8f); // appears big and settles quickly
        messageRoot.transform.localScale = Vector3.one * pop;

        if (messageTimer <= 0f) messageRoot.SetActive(false);
    }

    private void HandleActivated(ActiveBooster booster)
    {
        messageText.text = WithTeamName(Localization.Translate(booster.Effect.Message), booster);
        messageText.color = booster.Effect.Color;
        messageTimer = messageTime;
        messageRoot.SetActive(true);
    }

    private void RefreshActive()
    {
        StringBuilder lines = new StringBuilder();
        foreach (ActiveBooster booster in boosterManager.ActiveBoosters)
        {
            // Rich text: each line in the colour of its booster
            string hexColor = ColorUtility.ToHtmlStringRGB(booster.Effect.Color);
            string turns = booster.TurnsLeft == 1 ? Localization.Translate("1 turno") : Localization.Format("{0} turnos", booster.TurnsLeft);
            string label = WithTeamName(Localization.Translate(booster.Effect.DisplayName), booster);
            lines.AppendLine($"<color=#{hexColor}>{label}</color>  ·  {turns}");
        }
        activeText.text = lines.ToString();
    }

    /// <summary>Adds the team that collected the booster; the ones for everybody have no team.</summary>
    private string WithTeamName(string text, ActiveBooster booster)
    {
        if (booster.Collector == null) return text;
        return $"{text} {gameManager.Spawner.GetTeamData(booster.Collector.Side).TeamName}";
    }
}
