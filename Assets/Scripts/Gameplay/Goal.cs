// Descripción: portería. Trigger que detecta la pelota y avisa con un evento de qué equipo ha marcado.

using System;
using UnityEngine;

/// <summary>
/// Portería de un equipo. Cuando la pelota entra en su trigger lanza OnGoalScored con el equipo
/// que ha marcado (patrón Observer): la portería no sabe quién la escucha.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class Goal : MonoBehaviour
{
    [Tooltip("Equipo que defiende esta portería. Home = izquierda, Away = derecha.")]
    [SerializeField] private TeamSide defendingSide = TeamSide.Home;

    /// <summary>Se lanza al marcar. El parámetro es el equipo que ha marcado el gol.</summary>
    public event Action<TeamSide> OnGoalScored;

    /// <summary>Equipo que defiende esta portería.</summary>
    public TeamSide DefendingSide => defendingSide;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true; // a goal must never block the ball
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Ball _)) return; // chapas can enter the goal: not a goal

        TeamSide scorer = defendingSide == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
        OnGoalScored?.Invoke(scorer);
    }
}