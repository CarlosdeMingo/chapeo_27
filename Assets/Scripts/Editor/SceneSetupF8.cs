// Descripción: herramienta de editor que monta los efectos de la partida de la F8 en la escena Game:
//              la cámara dinámica (más cerca, sigue la pelota y tiembla) y la celebración de los goles.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Menú Chapas › Montar efectos de partida (F8). Añade MatchCamera a la cámara y un objeto Effects con
/// GoalCelebration, y les asigna las referencias. Se puede repetir: sustituye lo anterior.
/// </summary>
public static class SceneSetupF8
{
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string EffectsName = "Effects";

    /// <summary>
    /// Monta la cámara dinámica y la celebración de gol en la escena Game.
    /// </summary>
    [MenuItem("Chapas/Montar efectos de partida (F8)")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF8] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        TeamSpawner spawner = Object.FindAnyObjectByType<TeamSpawner>();
        Ball ball = Object.FindAnyObjectByType<Ball>();
        Camera cam = Camera.main;
        if (gm == null || spawner == null || ball == null || cam == null)
        {
            Debug.LogError("[SceneSetupF8] Faltan GameManager, TeamSpawner, Ball o la cámara en Game. Ejecuta antes Montar escena F3.");
            return;
        }

        // Dynamic camera
        // Always a fresh component, so changes to its default framing in the script are applied
        MatchCamera oldCamera = cam.GetComponent<MatchCamera>();
        if (oldCamera != null) Object.DestroyImmediate(oldCamera);
        MatchCamera matchCamera = cam.gameObject.AddComponent<MatchCamera>();
        SerializedObject camSo = new SerializedObject(matchCamera);
        camSo.FindProperty("gameManager").objectReferenceValue = gm;
        camSo.FindProperty("ball").objectReferenceValue = ball;
        camSo.ApplyModifiedProperties();
        matchCamera.SnapToStart(); // the scene is saved with the new, closer framing
        EditorUtility.SetDirty(cam.transform);

        // Goal celebration
        GameObject old = GameObject.Find(EffectsName);
        if (old != null) Object.DestroyImmediate(old);
        GameObject effects = new GameObject(EffectsName);
        GoalCelebration celebration = effects.AddComponent<GoalCelebration>();
        SerializedObject celebrationSo = new SerializedObject(celebration);
        celebrationSo.FindProperty("gameManager").objectReferenceValue = gm;
        celebrationSo.FindProperty("spawner").objectReferenceValue = spawner;
        celebrationSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF8] Efectos de partida montados: cámara dinámica y celebración de gol.");
    }
}
