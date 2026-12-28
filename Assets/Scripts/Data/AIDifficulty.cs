// Descripción: ScriptableObject con un nivel de dificultad de la IA: cuánto falla y cuánto tarda.

using UnityEngine;

/// <summary>
/// Nivel de dificultad como asset (diseño orientado a datos). Todos los niveles piensan igual: lo que
/// cambia es la puntería, así que añadir o ajustar un nivel no toca código.
/// </summary>
[CreateAssetMenu(fileName = "AI_New", menuName = "Chapas/AI Difficulty")]
public class AIDifficulty : ScriptableObject
{
    [SerializeField] private string displayName = "MEDIO";
    [Tooltip("Error máximo al apuntar, en grados a cada lado.")]
    [SerializeField, Range(0f, 30f)] private float aimErrorDegrees = 5f;
    [Tooltip("Error máximo de fuerza (0.1 = hasta un 10 % más o menos).")]
    [SerializeField, Range(0f, 0.5f)] private float powerError = 0.12f;
    [Tooltip("Segundos que tarda en empezar a decidir.")]
    [SerializeField, Range(0f, 5f)] private float thinkTime = 1f;

    /// <summary>Nombre del nivel.</summary>
    public string DisplayName => displayName;

    /// <summary>Error máximo al apuntar, en grados.</summary>
    public float AimErrorDegrees => aimErrorDegrees;

    /// <summary>Error máximo de fuerza, de 0 a 1.</summary>
    public float PowerError => powerError;

    /// <summary>Segundos antes de decidir.</summary>
    public float ThinkTime => thinkTime;
}
