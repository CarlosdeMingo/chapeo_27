// Descripción: script TEMPORAL (F1–F2). Hace de "partida" para probar disparo, goles y recolocación hasta la StateMachine (F3).

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Prueba del juego: pide un disparo, lo ejecuta, espera a que todo se pare y pide otro.
/// Además escucha las porterías, cuenta los goles en la consola y recoloca chapas y pelota.
/// En la F3 lo sustituyen la StateMachine, MatchData y TeamSpawner, y este script se borrará.
/// </summary>
public class ShotTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HumanShotProvider shotProvider;
    [SerializeField] private List<Chapa> chapas = new List<Chapa>();
    [SerializeField] private Ball ball;
    [SerializeField] private Goal leftGoal;
    [SerializeField] private Goal rightGoal;

    [Header("Timing")]
    [Tooltip("Tiempo mínimo tras disparar antes de comprobar si todo está parado.")]
    [SerializeField] private float minWaitAfterShot = 0.2f;

    private readonly List<Vector2> chapaStartPositions = new List<Vector2>();
    private Vector2 ballStartPosition;

    private bool waitingForRest;
    private float shotTime;
    private int homeScore;
    private int awayScore;

    private void OnEnable()
    {
        leftGoal.OnGoalScored += HandleGoal;
        rightGoal.OnGoalScored += HandleGoal;
    }

    private void OnDisable()
    {
        leftGoal.OnGoalScored -= HandleGoal;
        rightGoal.OnGoalScored -= HandleGoal;
    }

    private void Start()
    {
        SaveStartPositions();
        StartTurn();
    }

    private void Update()
    {
        if (!waitingForRest) return;

        // The impulse is applied in the next physics step, so wait a little before checking
        bool minTimePassed = Time.time - shotTime > minWaitAfterShot;
        if (minTimePassed && !AnythingMoving())
        {
            waitingForRest = false;
            StartTurn();
        }
    }

    private void StartTurn()
    {
        shotProvider.BeginTurn(chapas, OnShotReady);
    }

    private void OnShotReady(ShotCommand shot)
    {
        shot.Execute();
        shotTime = Time.time;
        waitingForRest = true;
    }

    private void HandleGoal(TeamSide scorer)
    {
        if (scorer == TeamSide.Home) homeScore++;
        else awayScore++;

        Debug.Log($"¡Gol de {scorer}! Home {homeScore} - {awayScore} Away");
        ResetPositions();
    }

    private void SaveStartPositions()
    {
        chapaStartPositions.Clear();
        foreach (Chapa chapa in chapas)
        {
            chapaStartPositions.Add(chapa.transform.position);
        }
        ballStartPosition = ball.transform.position;
    }

    private void ResetPositions()
    {
        for (int i = 0; i < chapas.Count; i++)
        {
            chapas[i].ResetTo(chapaStartPositions[i]);
        }
        ball.ResetTo(ballStartPosition);
    }

    private bool AnythingMoving()
    {
        if (ball.IsMoving) return true;

        foreach (Chapa chapa in chapas)
        {
            if (chapa.IsMoving) return true;
        }
        return false;
    }
}