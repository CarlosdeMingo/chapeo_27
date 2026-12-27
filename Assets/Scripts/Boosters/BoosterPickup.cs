// Descripción: booster que aparece en el campo y se recoge cuando lo toca una chapa.

using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Objeto del campo que contiene un booster. Es un trigger: no frena ni desvía nada. Cuando lo toca una
/// chapa avisa con un evento; no sabe qué hace el booster ni quién lo aplica.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class BoosterPickup : MonoBehaviour
{
    [Header("Visuals")]
    [Tooltip("Hijo con los gráficos. Se anima solo él, para no cambiar el tamaño del trigger.")]
    [SerializeField] private Transform visual;
    [SerializeField] private SpriteRenderer disc;
    [SerializeField] private TMP_Text symbolText;

    [Header("Animation")]
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.1f;

    private bool isCollected;

    /// <summary>Booster que contiene.</summary>
    public BoosterEffect Effect { get; private set; }

    /// <summary>Se lanza cuando una chapa lo recoge.</summary>
    public event Action<BoosterPickup, Chapa> OnCollected;

    /// <summary>
    /// Pone el booster que contiene y su aspecto. Lo llama el PickupSpawner al crearlo.
    /// </summary>
    /// <param name="effect">Booster que se llevará quien lo toque.</param>
    public void Init(BoosterEffect effect)
    {
        Effect = effect;
        disc.color = effect.Color;
        symbolText.text = effect.Symbol;
    }

    private void Update()
    {
        float scale = 1f + pulseAmount * Mathf.Sin(Time.time * pulseSpeed);
        visual.localScale = new Vector3(scale, scale, 1f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return; // two chapas may touch it in the same physics step

        Chapa chapa = other.GetComponent<Chapa>();
        if (chapa == null) return; // the ball does not collect boosters

        isCollected = true;
        OnCollected?.Invoke(this, chapa);
    }
}
