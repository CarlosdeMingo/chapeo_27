// Asignatura: Programación — Proyecto final (juego de chapas)
// Descripción: herramienta de editor que monta en la escena Game los objetos de la F2
//              (pelota, triggers de gol, tres chapas de prueba y referencias del ShotTester).

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta la escena de pruebas de la F2 desde el menú Chapas › Montar escena F2. Es repetible:
/// reutiliza lo que ya existe y solo crea lo que falta. Se podrá borrar cuando llegue la F3.
/// </summary>
public static class SceneSetupF2
{
    private const string ScenePath = "Assets/Scenes/Game.unity";
    private const string ChapaPrefabPath = "Assets/Prefabs/Chapa.prefab";
    private const string BallPrefabPath = "Assets/Prefabs/Ball.prefab";

    private static readonly Vector2[] ChapaPositions = { new Vector2(-4f, 0f), new Vector2(-6f, 2f), new Vector2(-6f, -2f) };

    /// <summary>
    /// Crea o recoloca pelota, porterías y chapas, y asigna las referencias del ShotTester.
    /// </summary>
    [MenuItem("Chapas/Montar escena F2")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[SceneSetupF2] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(ScenePath);

        Ball ball = EnsureBall();
        Transform goalsParent = GameObject.Find("Goals") != null ? GameObject.Find("Goals").transform : null;
        Goal leftGoal = EnsureGoal("GoalTriggerLeft", new Vector2(-10.25f, 0f), TeamSide.Home, goalsParent);
        Goal rightGoal = EnsureGoal("GoalTriggerRight", new Vector2(10.25f, 0f), TeamSide.Away, goalsParent);
        List<Chapa> chapas = EnsureChapas();
        AssignShotTester(ball, leftGoal, rightGoal, chapas);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SceneSetupF2] Escena F2 montada: pelota, porterías, 3 chapas y ShotTester.");
    }

    private static Ball EnsureBall()
    {
        Ball ball = Object.FindFirstObjectByType<Ball>();
        if (ball == null)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BallPrefabPath);
            ball = ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<Ball>();
        }
        ball.transform.position = Vector3.zero;
        return ball;
    }

    private static Goal EnsureGoal(string name, Vector2 position, TeamSide defendingSide, Transform parent)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.layer = LayerMask.NameToLayer("Ignore Raycast"); // the mouse picking must not hit the trigger

        Goal goal = go.GetComponent<Goal>();
        if (goal == null) goal = go.AddComponent<Goal>(); // RequireComponent adds the BoxCollider2D

        BoxCollider2D box = go.GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.5f, 3f);
        box.offset = Vector2.zero;

        SerializedObject so = new SerializedObject(goal);
        so.FindProperty("defendingSide").enumValueIndex = (int)defendingSide;
        so.ApplyModifiedProperties();
        return goal;
    }

    private static List<Chapa> EnsureChapas()
    {
        List<Chapa> chapas = new List<Chapa>(Object.FindObjectsByType<Chapa>(FindObjectsSortMode.None));
        chapas.Sort((a, b) => string.CompareOrdinal(a.name, b.name));

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ChapaPrefabPath);
        while (chapas.Count < ChapaPositions.Length)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = $"Chapa ({chapas.Count})";
            chapas.Add(go.GetComponent<Chapa>());
        }

        for (int i = 0; i < chapas.Count; i++)
        {
            Vector2 p = i < ChapaPositions.Length ? ChapaPositions[i] : new Vector2(-2f, 2f * (i - 2));
            chapas[i].transform.position = p;
        }
        return chapas;
    }

    private static void AssignShotTester(Ball ball, Goal leftGoal, Goal rightGoal, List<Chapa> chapas)
    {
        ShotTester tester = Object.FindFirstObjectByType<ShotTester>();
        if (tester == null) { Debug.LogError("[SceneSetupF2] No hay ningún ShotTester en la escena."); return; }

        SerializedObject so = new SerializedObject(tester);
        if (so.FindProperty("shotProvider").objectReferenceValue == null)
        {
            so.FindProperty("shotProvider").objectReferenceValue = Object.FindFirstObjectByType<HumanShotProvider>();
        }
        so.FindProperty("ball").objectReferenceValue = ball;
        so.FindProperty("leftGoal").objectReferenceValue = leftGoal;
        so.FindProperty("rightGoal").objectReferenceValue = rightGoal;

        SerializedProperty list = so.FindProperty("chapas");
        list.arraySize = chapas.Count;
        for (int i = 0; i < chapas.Count; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = chapas[i];
        }
        so.ApplyModifiedProperties();
    }
}
