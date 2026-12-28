// Descripción: sonido de la partida: escucha los eventos del juego y reproduce silbatos, golpes, público, boosters y sintonías.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sonido de la partida (patrón Observer): solo escucha eventos que ya existen (GameManager, Ball,
/// Chapa y BoosterManager) y nunca cambia el estado del juego, así que quitarlo no rompe nada.
/// Los sonidos y sus volúmenes salen de un SoundLibrary. En pausa (Time.timeScale = 0) para todo el audio.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BoosterManager boosterManager;
    [SerializeField] private Ball ball;

    [Header("Sounds")]
    [SerializeField] private SoundLibrary library;
    [Tooltip("Fuente para los efectos sueltos (PlayOneShot).")]
    [SerializeField] private AudioSource effectsSource;
    [Tooltip("Fuente del murmullo de fondo, en bucle.")]
    [SerializeField] private AudioSource ambienceSource;

    [Header("Hits")]
    [Tooltip("Por debajo de esta velocidad de choque no suena nada.")]
    [SerializeField] private float minHitSpeed = 0.6f;
    [Tooltip("A esta velocidad de choque el golpe suena al volumen máximo.")]
    [SerializeField] private float fullVolumeSpeed = 10f;
    [Tooltip("Tiempo mínimo entre dos golpes del mismo tipo, para que diez choques a la vez no saturen.")]
    [SerializeField] private float hitCooldown = 0.06f;
    [Tooltip("Impulso del disparo más fuerte (el mismo que Max Force de ShotInput).")]
    [SerializeField] private float maxShotForce = 15f;

    [Header("Match")]
    [Tooltip("El 'tic' suena en los últimos segundos del turno, a partir de este.")]
    [SerializeField] private int tickFromSecond = 5;
    [Tooltip("Espera entre el silbato final y la sintonía.")]
    [SerializeField] private float jingleDelay = 1.7f;

    private readonly List<Chapa> chapas = new List<Chapa>();
    private float lastShotTime = -1f;
    private float lastChapaHitTime = -1f;
    private float lastBallHitTime = -1f;
    private float lastWallHitTime = -1f;
    private bool kickoffPending = true;
    private bool goldenGoalAnnounced;
    private bool matchOver;
    private int lastSecond = int.MaxValue;

    private void Awake()
    {
        // Without its sounds the manager would throw inside the game's events and stop the other listeners
        if (library == null || effectsSource == null || ambienceSource == null)
        {
            Debug.LogWarning("[AudioManager] Faltan el SoundLibrary o las fuentes de audio: ejecuta Chapas › Montar sonido (F8).");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        gameManager.OnTurnChanged += HandleTurnChanged;
        gameManager.OnGoalScored += HandleGoal;
        gameManager.OnMatchEnded += HandleMatchEnded;
        ball.OnHit += HandleBallHit;
        if (boosterManager != null) boosterManager.OnBoosterActivated += HandleBoosterActivated;
    }

    private void OnDisable()
    {
        gameManager.OnTurnChanged -= HandleTurnChanged;
        gameManager.OnGoalScored -= HandleGoal;
        gameManager.OnMatchEnded -= HandleMatchEnded;
        ball.OnHit -= HandleBallHit;
        if (boosterManager != null) boosterManager.OnBoosterActivated -= HandleBoosterActivated;

        foreach (Chapa chapa in chapas)
        {
            if (chapa == null) continue;
            chapa.OnShot -= HandleShot;
            chapa.OnChapaHit -= HandleChapaHit;
        }
        chapas.Clear();
        AudioListener.pause = false; // never leave the next scene muted
    }

    private IEnumerator Start()
    {
        ambienceSource.clip = library.CrowdAmbience;
        ambienceSource.loop = true;
        ambienceSource.volume = library.AmbienceVolume;
        if (ambienceSource.clip != null) ambienceSource.Play();

        yield return null; // the chapas are created in GameManager.Start: wait one frame for them
        SubscribeToTeam(TeamSide.Home);
        SubscribeToTeam(TeamSide.Away);
    }

    private void Update()
    {
        // Pausing the game (Time.timeScale = 0) also pauses the sound; UISounds ignores it on purpose
        bool paused = Time.timeScale == 0f;
        if (AudioListener.pause != paused) AudioListener.pause = paused;

        UpdateTimerTick();
    }

    private void SubscribeToTeam(TeamSide side)
    {
        foreach (Chapa chapa in gameManager.Spawner.GetTeam(side))
        {
            chapa.OnShot += HandleShot;
            chapa.OnChapaHit += HandleChapaHit;
            chapas.Add(chapa);
        }
    }

    private void UpdateTimerTick()
    {
        if (matchOver || gameManager.Data == null) return;

        int second = Mathf.CeilToInt(gameManager.Data.TurnTimeLeft);
        if (second == lastSecond) return;

        // Only when the countdown goes down into the last seconds (not when a new turn resets it)
        if (second < lastSecond && second >= 1 && second <= tickFromSecond) PlayEffect(library.TimerTick);
        lastSecond = second;
    }

    private void HandleTurnChanged(TeamSide side)
    {
        lastSecond = int.MaxValue;

        if (kickoffPending)
        {
            PlayEffect(library.KickoffWhistle); // first kickoff and every kickoff after a goal
            kickoffPending = false;
        }
        if (gameManager.Data.IsGoldenGoal && !goldenGoalAnnounced)
        {
            PlayEffect(library.GoldenGoal);
            goldenGoalAnnounced = true;
        }
    }

    private void HandleGoal(TeamSide scorer)
    {
        PlayEffect(library.GoalCheer);
        kickoffPending = true;
    }

    private void HandleMatchEnded(MatchResult result)
    {
        matchOver = true;
        PlayEffect(library.FinalWhistle);
        StartCoroutine(PlayAfter(jingleDelay, GetJingle(result)));
    }

    private AudioClip GetJingle(MatchResult result)
    {
        if (result == MatchResult.Draw) return library.Draw;

        TeamSide winner = result == MatchResult.HomeWins ? TeamSide.Home : TeamSide.Away;
        // Against the AI the player loses if the AI wins; with two players there is always a winner to celebrate
        return MatchConfig.IsAI(winner) ? library.Defeat : library.Victory;
    }

    private IEnumerator PlayAfter(float delay, AudioClip clip)
    {
        yield return new WaitForSecondsRealtime(delay);
        PlayEffect(clip);
    }

    private void HandleBoosterActivated(ActiveBooster booster)
    {
        PlayEffect(booster.Effect.Sound); // each booster asset brings its own sound
    }

    private void HandleShot(float force)
    {
        float volume = Mathf.Lerp(0.35f, 1f, force / maxShotForce);
        PlayHit(library.Shots, volume, ref lastShotTime);
    }

    private void HandleChapaHit(float speed)
    {
        if (speed >= minHitSpeed) PlayHit(library.ChapaHits, speed / fullVolumeSpeed, ref lastChapaHitTime);
    }

    private void HandleBallHit(float speed, bool hitChapa)
    {
        if (speed < minHitSpeed) return;
        if (hitChapa) PlayHit(library.BallHits, speed / fullVolumeSpeed, ref lastBallHitTime);
        else PlayHit(library.WallHits, speed / fullVolumeSpeed, ref lastWallHitTime);
    }

    private void PlayHit(AudioClip[] clips, float strength, ref float lastTime)
    {
        if (Time.time - lastTime < hitCooldown) return;
        lastTime = Time.time;

        AudioClip clip = SoundLibrary.PickRandom(clips);
        if (clip != null) effectsSource.PlayOneShot(clip, Mathf.Clamp01(strength) * library.HitsVolume);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null) effectsSource.PlayOneShot(clip, library.EffectsVolume);
    }
}
