// Descripción: pantalla de elección de modo del menú: contra la IA (con su dificultad) o dos jugadores.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pantalla de modo de juego. Guarda la elección en MatchConfig y abre la selección de equipos encima,
/// así que al volver de ella se regresa aquí.
/// </summary>
public class ModeSelectUI : MonoBehaviour
{
    [Tooltip("Objeto hijo con toda la pantalla; empieza oculto.")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TeamSelectUI teamSelect;
    [Tooltip("Niveles de la IA, en el mismo orden que los botones.")]
    [SerializeField] private List<AIDifficulty> difficulties = new List<AIDifficulty>();

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Muestra la pantalla. La llama el menú principal.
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
    /// Elige jugar contra la IA. Lo llaman los botones de dificultad.
    /// </summary>
    /// <param name="difficultyIndex">Posición del nivel en la lista.</param>
    public void ChooseVsAI(int difficultyIndex)
    {
        MatchConfig.SetMode(GameMode.VsAI, difficulties[difficultyIndex]);
        teamSelect.Open();
    }

    /// <summary>
    /// Elige dos jugadores en el mismo ordenador. Lo llama su botón.
    /// </summary>
    public void ChooseTwoPlayers()
    {
        MatchConfig.SetMode(GameMode.TwoPlayers, null);
        teamSelect.Open();
    }
}
