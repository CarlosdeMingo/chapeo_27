// Descripción: sonidos de los botones de una escena (pasar el ratón y pulsar). Suenan también en pausa.

using UnityEngine;

/// <summary>
/// Reproduce los sonidos de la interfaz. Hay uno por escena y los botones lo reciben por el Inspector
/// (ButtonHoverEffect). Su AudioSource ignora la pausa del audio, para que los botones del menú de
/// pausa también suenen.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class UISounds : MonoBehaviour
{
    [SerializeField] private SoundLibrary library;
    [Tooltip("Tiempo mínimo entre dos sonidos de 'pasar el ratón', para que no se amontonen al mover el ratón rápido.")]
    [SerializeField] private float hoverCooldown = 0.06f;

    private AudioSource source;
    private float lastHoverTime = -1f;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.ignoreListenerPause = true; // the pause menu buttons must still be heard
    }

    /// <summary>Suena al pasar el ratón por un botón.</summary>
    public void PlayHover()
    {
        if (library == null || Time.unscaledTime - lastHoverTime < hoverCooldown) return;
        lastHoverTime = Time.unscaledTime;
        Play(library.ButtonHover);
    }

    /// <summary>Suena al pulsar un botón.</summary>
    public void PlayClick()
    {
        if (library == null) return;
        Play(library.ButtonClick);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, library.InterfaceVolume);
    }
}
