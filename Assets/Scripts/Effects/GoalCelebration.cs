// Descripción: celebración de los personajes tras un gol: los que marcan saltan y giran, los que encajan se encogen.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Celebración de gol (patrón Observer): escucha OnGoalScored y anima solo el modelo 3D de cada chapa
/// (su hijo Model3D), nunca el cuerpo físico, así que no afecta a la partida. Dura menos que la
/// celebración del GoalState, de modo que todo vuelve a su sitio antes del saque.
/// </summary>
public class GoalCelebration : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TeamSpawner spawner;

    [Header("Celebration")]
    [Tooltip("Segundos que dura la animación (menos que la celebración del GoalState).")]
    [SerializeField] private float duration = 1.35f;
    [Tooltip("Altura de los saltos de los que marcan.")]
    [SerializeField] private float jumpHeight = 0.45f;
    [Tooltip("Saltos por segundo.")]
    [SerializeField] private float jumpsPerSecond = 2.8f;
    [Tooltip("Altura a la que se encogen los que encajan (1 = nada).")]
    [SerializeField] private float sadHeight = 0.72f;

    private const string ModelName = "Model3D";

    /// <summary>Original pose of a model, to put it back when the animation ends.</summary>
    private struct Pose
    {
        public Transform Model;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
    }

    private readonly List<Pose> winners = new List<Pose>();
    private readonly List<Pose> losers = new List<Pose>();

    private void OnEnable()
    {
        gameManager.OnGoalScored += HandleGoal;
    }

    private void OnDisable()
    {
        gameManager.OnGoalScored -= HandleGoal;
        StopAllCoroutines();
        RestoreAll();
    }

    private void HandleGoal(TeamSide scorer)
    {
        StopAllCoroutines();
        RestoreAll();
        CollectPoses(spawner.GetTeam(scorer), winners);
        CollectPoses(spawner.GetTeam(scorer.Opposite()), losers);
        StartCoroutine(Celebrate());
    }

    private IEnumerator Celebrate()
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float envelope = Mathf.Sin(Mathf.Clamp01(time / duration) * Mathf.PI); // smooth start and end

            for (int i = 0; i < winners.Count; i++)
            {
                Pose pose = winners[i];
                float phase = i * 0.37f; // each player jumps at a slightly different moment
                float hop = Mathf.Abs(Mathf.Sin((time * jumpsPerSecond + phase) * Mathf.PI)) * jumpHeight * envelope;
                pose.Model.position = pose.Position + Vector3.back * hop; // up is -Z
                float spin = 360f * Mathf.SmoothStep(0f, 1f, time / duration);
                pose.Model.rotation = Quaternion.AngleAxis(spin, Vector3.back) * pose.Rotation;
            }

            for (int i = 0; i < losers.Count; i++)
            {
                Pose pose = losers[i];
                float squash = Mathf.Lerp(1f, sadHeight, envelope);
                pose.Model.localScale = new Vector3(pose.Scale.x, pose.Scale.y * squash, pose.Scale.z); // local Y is the model's height
                float wobble = Mathf.Sin(time * 9f + i) * 8f * envelope; // shaking the head
                pose.Model.rotation = Quaternion.AngleAxis(wobble, Vector3.back) * pose.Rotation;
            }

            yield return null;
        }
        RestoreAll();
    }

    private static void CollectPoses(List<Chapa> team, List<Pose> poses)
    {
        poses.Clear();
        foreach (Chapa chapa in team)
        {
            Transform model = chapa.transform.Find(ModelName);
            if (model == null) continue;
            poses.Add(new Pose { Model = model, Position = model.position, Rotation = model.rotation, Scale = model.localScale });
        }
    }

    private void RestoreAll()
    {
        Restore(winners);
        Restore(losers);
    }

    private static void Restore(List<Pose> poses)
    {
        foreach (Pose pose in poses)
        {
            if (pose.Model == null) continue;
            pose.Model.position = pose.Position;
            pose.Model.rotation = pose.Rotation;
            pose.Model.localScale = pose.Scale;
        }
        poses.Clear();
    }
}
