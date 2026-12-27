// Descripción: ScriptableObject con la formación inicial de un equipo (posiciones de sus chapas).

using UnityEngine;

/// <summary>
/// Formación de un equipo. Las posiciones se definen para el equipo Home (mitad izquierda);
/// el equipo Away usa las mismas en espejo, así los dos equipos son simétricos.
/// </summary>
[CreateAssetMenu(fileName = "Formation", menuName = "Chapas/Formation Data")]
public class FormationData : ScriptableObject
{
    [Tooltip("Posiciones del equipo Home (x negativa). Away usa las mismas con la x cambiada de signo.")]
    [SerializeField] private Vector2[] homePositions =
    {
        new Vector2(-8.2f, 0f),    // goalkeeper, just in front of the goal mouth (x = -9)
        new Vector2(-6f, 2.5f),
        new Vector2(-6f, -2.5f),
        new Vector2(-3f, 1.5f),
        new Vector2(-3f, -1.5f)
    };

    /// <summary>Número de chapas de la formación.</summary>
    public int Count => homePositions.Length;

    /// <summary>
    /// Devuelve la posición de una chapa de la formación para un equipo.
    /// </summary>
    /// <param name="index">Índice de la chapa (de 0 a Count - 1).</param>
    /// <param name="side">Equipo: Home usa la posición tal cual y Away en espejo.</param>
    /// <returns>Posición del mundo de esa chapa al sacar.</returns>
    public Vector2 GetPosition(int index, TeamSide side)
    {
        Vector2 position = homePositions[index];
        return side == TeamSide.Home ? position : new Vector2(-position.x, position.y); // mirror for Away
    }
}
