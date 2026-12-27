// Descripción: patrón Factory. Hace aparecer boosters en sitios libres del campo cada cierto número de turnos.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Crea los boosters del campo (patrón Factory) y los retira al recogerlos, tras un gol o al final.
/// Escucha los turnos del GameManager (Observer) para saber cuándo toca. Al recoger uno, le pasa el
/// efecto al BoosterManager, que es quien lo aplica y controla su duración.
/// </summary>
public class PickupSpawner : MonoBehaviour
{
    private const int MaxAttempts = 20; // tries to find a free place before giving up

    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BoosterManager boosterManager;
    [SerializeField] private BoosterPickup pickupPrefab;

    [Header("What appears")]
    [Tooltip("Boosters posibles. Se elige uno al azar.")]
    [SerializeField] private List<BoosterEffect> availableBoosters = new List<BoosterEffect>();
    [Tooltip("Aparece uno cada este número de turnos (contando los de los dos equipos).")]
    [SerializeField, Min(1)] private int turnInterval = 3;
    [Tooltip("Máximo de boosters en el campo a la vez.")]
    [SerializeField, Min(1)] private int maxPickups = 2;

    [Header("Where")]
    [Tooltip("Zona donde aparecen: distancia máxima al centro en X y en Y.")]
    [SerializeField] private Vector2 areaHalfSize = new Vector2(6.5f, 3.8f);
    [Tooltip("Espacio libre que necesita alrededor (chapas, pelota y paredes).")]
    [SerializeField] private float freeRadius = 0.9f;
    [Tooltip("Distancia mínima entre dos boosters.")]
    [SerializeField] private float minPickupDistance = 3f;

    private readonly List<BoosterPickup> pickups = new List<BoosterPickup>();
    private int turnCount;

    private void OnEnable()
    {
        gameManager.OnTurnChanged += HandleTurnChanged;
        gameManager.OnGoalScored += HandleGoal;
        gameManager.OnMatchEnded += HandleMatchEnded;
    }

    private void OnDisable()
    {
        gameManager.OnTurnChanged -= HandleTurnChanged;
        gameManager.OnGoalScored -= HandleGoal;
        gameManager.OnMatchEnded -= HandleMatchEnded;
    }

    private void HandleTurnChanged(TeamSide side)
    {
        turnCount++;
        if (turnCount % turnInterval == 0 && pickups.Count < maxPickups) Spawn();
    }

    private void HandleGoal(TeamSide scorer)
    {
        ClearPickups(); // otherwise a chapa could collect one when it is placed for the kickoff
    }

    private void HandleMatchEnded(MatchResult result)
    {
        ClearPickups();
    }

    private void Spawn()
    {
        if (availableBoosters.Count == 0) return;
        if (!TryFindFreePosition(out Vector2 position)) return; // no room this time

        BoosterPickup pickup = Instantiate(pickupPrefab, position, Quaternion.identity, transform);
        pickup.Init(availableBoosters[Random.Range(0, availableBoosters.Count)]);
        pickup.OnCollected += HandleCollected;
        pickups.Add(pickup);
    }

    private bool TryFindFreePosition(out Vector2 position)
    {
        Physics2D.SyncTransforms(); // chapas may have just been moved by a kickoff

        for (int i = 0; i < MaxAttempts; i++)
        {
            position = new Vector2(
                Random.Range(-areaHalfSize.x, areaHalfSize.x),
                Random.Range(-areaHalfSize.y, areaHalfSize.y));

            if (Physics2D.OverlapCircle(position, freeRadius) == null && IsFarFromPickups(position)) return true;
        }
        position = Vector2.zero;
        return false;
    }

    /// <summary>Pickups are in the Ignore Raycast layer, so OverlapCircle does not see them.</summary>
    private bool IsFarFromPickups(Vector2 position)
    {
        foreach (BoosterPickup pickup in pickups)
        {
            if (Vector2.Distance(position, pickup.transform.position) < minPickupDistance) return false;
        }
        return true;
    }

    private void HandleCollected(BoosterPickup pickup, Chapa chapa)
    {
        boosterManager.ActivatePickup(pickup.Effect, chapa);
        pickups.Remove(pickup);
        Remove(pickup);
    }

    private void ClearPickups()
    {
        foreach (BoosterPickup pickup in pickups)
        {
            Remove(pickup);
        }
        pickups.Clear();
    }

    private void Remove(BoosterPickup pickup)
    {
        pickup.OnCollected -= HandleCollected;
        Destroy(pickup.gameObject);
    }
}
