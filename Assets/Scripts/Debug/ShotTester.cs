// Descripción: script TEMPORAL de la F1. Hace de "turno" para probar el disparo hasta que exista la StateMachine (F3).

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Prueba del disparo: pide un disparo al HumanShotProvider, lo ejecuta y, cuando todo se para,
/// pide otro. En la F3 lo sustituirán AwaitingShotState y SimulatingState, y este script se borrará.
/// </summary>
public class ShotTester : MonoBehaviour
{
    [SerializeField] private HumanShotProvider shotProvider;
    [SerializeField] private List<Chapa> chapas = new List<Chapa>();

    [Tooltip("Tiempo mínimo tras disparar antes de comprobar si todo está parado.")]
    [SerializeField] private float minWaitAfterShot = 0.2f;

    private bool waitingForRest;
    private float shotTime;

    private void Start()
    {
        StartTurn();
    }

    private void Update()
    {
        if (!waitingForRest) return;

        // The impulse is applied in the next physics step, so wait a little before checking
        bool minTimePassed = Time.time - shotTime > minWaitAfterShot;
        if (minTimePassed && !AnyChapaMoving())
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

    private bool AnyChapaMoving()
    {
        foreach (Chapa chapa in chapas)
        {
            if (chapa.IsMoving) return true;
        }
        return false;
    }
}