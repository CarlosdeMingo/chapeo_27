// Descripción: disparo de la IA: espera a que la pelota se calme, elige un tiro y lo ejecuta con algo de error.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Implementación de IShotProvider para la IA (patrón Strategy): la partida la usa igual que al jugador
/// humano, sin saber quién dispara. Aquí están los tiempos y los fallos; qué tiro hacer lo decide AIShotPlanner.
/// </summary>
public class AIShotProvider : MonoBehaviour, IShotProvider
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [Tooltip("Nivel que se usa si no se ha elegido ninguno en el menú.")]
    [SerializeField] private AIDifficulty defaultDifficulty;

    [Header("Shot")]
    [Tooltip("Impulso máximo. Debe ser el mismo que el Max Force del HumanShotProvider.")]
    [SerializeField] private float maxForce = 15f;

    [Header("Timing")]
    [Tooltip("La IA espera a que la pelota vaya más despacio que esto (unidades/s) para apuntar bien.")]
    [SerializeField] private float calmBallSpeed = 0.5f;
    [Tooltip("Segundos máximos que espera a la pelota (menos que el límite del turno).")]
    [SerializeField] private float maxWaitTime = 5f;
    [Tooltip("Segundos que se resalta la chapa elegida antes de disparar.")]
    [SerializeField] private float highlightTime = 0.6f;

    private AIShotPlanner planner;
    private Chapa selected;

    private void Awake()
    {
        planner = new AIShotPlanner(gameManager, maxForce);
    }

    /// <summary>
    /// Empieza el turno de la IA.
    /// </summary>
    /// <param name="team">Chapas que puede disparar.</param>
    /// <param name="onShotReady">Se llama una vez con el disparo elegido.</param>
    public void BeginTurn(List<Chapa> team, Action<ShotCommand> onShotReady)
    {
        StartCoroutine(PlayTurn(team, onShotReady));
    }

    /// <summary>
    /// Cancela el turno: deja de pensar y quita el resaltado.
    /// </summary>
    public void CancelTurn()
    {
        StopAllCoroutines();
        ClearSelection();
    }

    private IEnumerator PlayTurn(List<Chapa> team, Action<ShotCommand> onShotReady)
    {
        AIDifficulty difficulty = MatchConfig.Difficulty != null ? MatchConfig.Difficulty : defaultDifficulty;
        yield return new WaitForSeconds(difficulty.ThinkTime);

        // The turn starts while things still move: aiming at a rolling ball would miss
        float waited = 0f;
        Rigidbody2D ball = gameManager.Spawner.Ball.Body;
        while (ball.linearVelocity.magnitude > calmBallSpeed && waited < maxWaitTime)
        {
            waited += Time.deltaTime;
            yield return null;
        }

        ShotCommand shot = planner.PlanShot(team);

        // Show the chosen chapa, so the player can follow what the AI does
        selected = shot.Chapa;
        selected.SetHighlight(true);
        yield return new WaitForSeconds(highlightTime);
        ClearSelection();

        onShotReady?.Invoke(AddError(shot, difficulty));
    }

    /// <summary>Same shot with a random error in the direction and the force.</summary>
    private ShotCommand AddError(ShotCommand shot, AIDifficulty difficulty)
    {
        float angle = UnityEngine.Random.Range(-difficulty.AimErrorDegrees, difficulty.AimErrorDegrees);
        float power = 1f + UnityEngine.Random.Range(-difficulty.PowerError, difficulty.PowerError);

        Vector2 impulse = Quaternion.Euler(0f, 0f, angle) * shot.Impulse * power;
        return new ShotCommand(shot.Chapa, Vector2.ClampMagnitude(impulse, maxForce));
    }

    private void ClearSelection()
    {
        if (selected != null) selected.SetHighlight(false);
        selected = null;
    }
}
