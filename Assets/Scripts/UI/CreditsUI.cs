// Descripción: pantalla de créditos del menú principal, con enlaces a las páginas del arte 3D y de los escudos.

using UnityEngine;

/// <summary>
/// Pantalla de créditos. Se abre desde el menú principal y se cierra con "Volver".
/// Los textos están en la escena; aquí solo está lo que hacen los botones.
/// </summary>
public class CreditsUI : MonoBehaviour
{
    [Tooltip("Objeto hijo con toda la pantalla; empieza oculto.")]
    [SerializeField] private GameObject panelRoot;
    [Tooltip("Página del pack de arte 3D.")]
    [SerializeField] private string artUrl = "https://lightning-poly.itch.io/football-essentials-3d";
    [Tooltip("Página del pack de escudos.")]
    [SerializeField] private string badgesUrl = "https://mikobrzu.itch.io/team-badges-original-pixel-art";

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Muestra los créditos. Lo llama el botón "Créditos".
    /// </summary>
    public void Open()
    {
        panelRoot.SetActive(true);
    }

    /// <summary>
    /// Vuelve al menú principal. Lo llama el botón "Volver".
    /// </summary>
    public void Close()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Abre la página del arte 3D en el navegador. Lo llama el botón con la dirección.
    /// </summary>
    public void OpenArtPage()
    {
        Application.OpenURL(artUrl);
    }

    /// <summary>
    /// Abre la página del pack de escudos en el navegador. Lo llama el botón con la dirección.
    /// </summary>
    public void OpenBadgesPage()
    {
        Application.OpenURL(badgesUrl);
    }
}
