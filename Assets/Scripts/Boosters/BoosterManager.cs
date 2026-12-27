// Descripción: gestiona los boosters de la partida: cuándo empiezan, cuánto duran y cuándo se deshacen.

using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla los boosters en marcha. Cada cierto número de rondas activa un efecto para los dos equipos
/// (el hielo), y también activa los que recogen las chapas. No sabe qué hace cada efecto: solo llama a Apply al empezar y a Revert al acabar.
/// Avisa con eventos para que la interfaz y los efectos visuales reaccionen (Observer).
/// </summary>
public class BoosterManager : MonoBehaviour
{
    private const int TurnsPerRound = 2; // one turn per team

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Special round")]
    [Tooltip("Efecto que se activa para los dos equipos cada cierto número de rondas.")]
    [SerializeField] private BoosterEffect roundEffect;
    [Tooltip("Rondas entre un efecto y el siguiente. Una ronda es un turno de cada equipo.")]
    [SerializeField, Min(1)] private int roundInterval = 3;

    private readonly List<ActiveBooster> activeBoosters = new List<ActiveBooster>();
    private int turnsPlayed;

    /// <summary>Boosters en marcha (solo lectura).</summary>
    public IReadOnlyList<ActiveBooster> ActiveBoosters => activeBoosters;

    /// <summary>Se lanza cuando empieza un booster.</summary>
    public event Action<ActiveBooster> OnBoosterActivated;

    /// <summary>Se lanza cuando un booster se acaba y ya se ha deshecho.</summary>
    public event Action<ActiveBooster> OnBoosterEnded;

    /// <summary>Se lanza cuando cambia la lista de boosters o los turnos que les quedan.</summary>
    public event Action OnBoostersUpdated;

    private void OnEnable()
    {
        gameManager.OnMatchEnded += HandleMatchEnded;
    }

    private void OnDisable()
    {
        gameManager.OnMatchEnded -= HandleMatchEnded;
    }

    /// <summary>
    /// Cuenta un turno terminado: descuenta la duración de los boosters y, si toca, empieza la ronda
    /// especial. Lo llama GameManager.FinishTurn.
    /// </summary>
    public void FinishTurn()
    {
        turnsPlayed++;

        // Backwards, because finished boosters are removed from the list
        for (int i = activeBoosters.Count - 1; i >= 0; i--)
        {
            if (activeBoosters[i].ConsumeTurn()) EndBooster(i);
        }

        // After the countdown, so the new effect does not lose its first turn
        bool isSpecialRound = turnsPlayed % (roundInterval * TurnsPerRound) == 0;
        if (isSpecialRound && roundEffect != null) Activate(roundEffect, null, false);

        OnBoostersUpdated?.Invoke();
    }

    /// <summary>
    /// Activa un booster recogido en el campo. Lo llama el PickupSpawner.
    /// </summary>
    /// <param name="effect">Booster recogido.</param>
    /// <param name="collector">Chapa que lo ha recogido.</param>
    public void ActivatePickup(BoosterEffect effect, Chapa collector)
    {
        Activate(effect, collector, true);
        OnBoostersUpdated?.Invoke();
    }

    /// <summary>
    /// Deshace todos los boosters en marcha.
    /// </summary>
    public void RevertAll()
    {
        for (int i = activeBoosters.Count - 1; i >= 0; i--)
        {
            EndBooster(i);
        }
        OnBoostersUpdated?.Invoke();
    }

    private void Activate(BoosterEffect effect, Chapa collector, bool startedMidTurn)
    {
        ActiveBooster booster = FindActive(effect, collector);
        if (booster != null)
        {
            booster.Renew(startedMidTurn); // same effect again: longer, not stronger
        }
        else
        {
            booster = new ActiveBooster(effect, collector, startedMidTurn);
            activeBoosters.Add(booster);
            effect.Apply(gameManager, collector);
        }
        OnBoosterActivated?.Invoke(booster);
    }

    private void EndBooster(int index)
    {
        ActiveBooster booster = activeBoosters[index];
        activeBoosters.RemoveAt(index);
        booster.Effect.Revert(gameManager, booster.Collector);
        OnBoosterEnded?.Invoke(booster);
    }

    private ActiveBooster FindActive(BoosterEffect effect, Chapa collector)
    {
        foreach (ActiveBooster booster in activeBoosters)
        {
            if (booster.Effect == effect && effect.HasSameTarget(booster.Collector, collector)) return booster;
        }
        return null;
    }

    private void HandleMatchEnded(MatchResult result)
    {
        RevertAll();
    }
}
