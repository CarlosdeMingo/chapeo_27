// Descripción: herramienta de editor que aplica el arte 3D (pack Football Essentials 3D): estadio, porterías,
//              pelota, chapas, cámara en perspectiva y luz. No toca la lógica: los modelos son solo decoración
//              encima de la física 2D (plano z = 0, el "cielo" es -Z).

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Aplica el arte 3D desde el menú Chapas › Aplicar arte 3D. Se puede ejecutar varias veces:
/// cada vez sustituye los modelos anteriores. Rigidbody2D, colliders 2D y scripts del juego no se tocan.
/// </summary>
public static class ArtSetup3D
{
    private const string PackRoot = "Assets/ThirdParty/Lightning Poly/Football Essentials 3D/";
    private const string ScenePath = "Assets/Scenes/Game.unity";
    private const string ChapaPrefabPath = "Assets/Prefabs/Chapa.prefab";
    private const string BallPrefabPath = "Assets/Prefabs/Ball.prefab";
    private const string UrpAssetPath = "Assets/Settings/UniversalRP.asset";
    private const string UniversalRendererPath = "Assets/Settings/UniversalRenderer.asset";

    private const string ModelChildName = "Model3D";
    private const string StadiumName = "Stadium3D";
    private const string Goals3DName = "Goals3D";
    private const string Flags3DName = "Flags3D";

    private static readonly Vector2 GrassSize = new Vector2(21f, 10f); // inside of the frame = inside of the 2D walls
    private const float GoalMouthX = 9f;           // front of the goal box (2D colliders)
    private const float GoalBackX = 10.5f;         // back of the goal box = end wall
    private const float GoalWidth = 3.6f;          // mouth of 3 plus the posts
    private const float ChapaBodyDiameter = 0.6f;  // the 0.8 team-coloured disc stays visible as a ring
    private const float BallDiameter = 0.5f;       // same as the ball's CircleCollider2D
    private const float FieldSurfaceZ = 0.05f;     // just under the sprites (z = 0)

    // Camera: in perspective, from the south side of the pitch, looking down at about 53 degrees
    private static readonly Vector3 CameraPosition = new Vector3(0f, -13.5f, -17.5f);
    private static readonly Vector3 CameraTarget = new Vector3(0f, 0.5f, 0f);
    private const float CameraFieldOfView = 42f;

    // Stadium lights (pack coordinates, before stretching): the Demo Scene puts them on the pitch corners,
    // right on top of the corner flags, so they stand on the far side of the frame, closer to the middle
    private static readonly Vector3 StadiumLightPackPosition = new Vector3(1.75f, 0.069f, 1.5f);

    // Field (z = 0) to sky (-Z): the pack is Y-up, so its pieces are rotated -90 degrees around X
    private static readonly Quaternion PackToField = Quaternion.Euler(-90f, 0f, 0f);

    /// <summary>
    /// Ejecuta todos los pasos: materiales, renderizador, prefabs y escena.
    /// </summary>
    [MenuItem("Chapas/Aplicar arte 3D")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[ArtSetup3D] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        ConvertMaterialsToUrp();
        int rendererIndex = EnsureUniversalRenderer();

        // Chapas stand up facing the camera (south); their body no longer spins so the face stays visible
        SetupPrefab(ChapaPrefabPath, PackRoot + "Prefabs/Demo_Capsule.prefab", "Capsule", ChapaBodyDiameter, Vector3.down, false, true, false);
        SetupPrefab(BallPrefabPath, PackRoot + "Source File/Ball.fbx", null, BallDiameter, Vector3.right, true, false, true);

        EditorSceneManager.OpenScene(ScenePath);
        SetupCamera(rendererIndex);
        SetupLight();
        float stadiumScale = SetupStadium(out Bounds lineBounds);
        AlignWallsToFrame();
        SetupGoals();
        SetupFlags(stadiumScale, lineBounds);
        HideFlatSprites("Walls");
        HideFlatSprites("Goals");

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("[ArtSetup3D] Arte 3D aplicado: estadio, porterías, pelota, chapas y cámara.");
    }

    // ---------- Materials ----------

    private static void ConvertMaterialsToUrp()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        ConvertMaterial(PackRoot + "Material/Colors.mat", lit, false);
        ConvertMaterial(PackRoot + "Material/ColorsEmm.mat", lit, true);
    }

    private static void ConvertMaterial(string path, Shader lit, bool emissive)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null || lit == null || material.shader == lit) return;

        // Read the Built-in Standard values before switching the shader
        Texture mainTex = material.HasProperty("_MainTex") ? material.GetTexture("_MainTex") : null;
        Color color = material.HasProperty("_Color") ? material.GetColor("_Color") : Color.white;
        Color emissionColor = material.HasProperty("_EmissionColor") ? material.GetColor("_EmissionColor") : Color.white;
        Texture emissionMap = material.HasProperty("_EmissionMap") ? material.GetTexture("_EmissionMap") : null;

        material.shader = lit;
        material.SetTexture("_BaseMap", mainTex);
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.2f);

        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emissionColor);
            material.SetTexture("_EmissionMap", emissionMap != null ? emissionMap : mainTex);
        }
        EditorUtility.SetDirty(material);
    }

    // ---------- Renderer ----------

    /// <summary>The 2D Renderer cannot light 3D meshes, so the game camera uses a Universal Renderer.</summary>
    private static int EnsureUniversalRenderer()
    {
        UniversalRenderPipelineAsset urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
        UniversalRendererData data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(UniversalRendererPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(data, UniversalRendererPath);
        }

        SerializedObject so = new SerializedObject(urp);
        so.FindProperty("m_MSAA").intValue = 4; // 4x MSAA: the 2D template turns it off
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(urp);
        SerializedProperty list = so.FindProperty("m_RendererDataList");
        for (int i = 0; i < list.arraySize; i++)
        {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == data) return i;
        }

        int index = list.arraySize;
        list.arraySize++;
        list.GetArrayElementAtIndex(index).objectReferenceValue = data;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(urp);
        return index;
    }

    // ---------- Prefabs ----------

    private static void SetupPrefab(string prefabPath, string modelPath, string measureChild, float diameter,
                                    Vector3 faceDirection, bool hideSprite, bool freezeRotation, bool uniformRootScale)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            if (uniformRootScale)
            {
                // A 2D object is usually scaled (s, s, 1): its 3D child would be stretched in height.
                // Z does not affect the 2D collider, so make it equal to X.
                Vector3 s = root.transform.localScale;
                root.transform.localScale = new Vector3(s.x, s.y, s.x);
            }

            Transform old = root.transform.Find(ModelChildName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject model = InstantiateClean(modelPath, root.transform, ModelChildName);
            if (model == null) return;

            // Model "up" points to the sky (-Z) and its front looks along faceDirection
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.LookRotation(faceDirection, Vector3.back);
            model.transform.localScale = Vector3.one;

            Transform measure = measureChild != null ? FindDeep(model.transform, measureChild) : null;
            Bounds footprint = measure != null ? GetMeshBounds(measure.gameObject, false) : GetMeshBounds(model, true);
            float size = Mathf.Max(footprint.size.x, footprint.size.y);
            model.transform.localScale = Vector3.one * (diameter / size);

            // Centre on the physics body and stand the model on the field plane (z = 0)
            footprint = measure != null ? GetMeshBounds(measure.gameObject, false) : GetMeshBounds(model, true);
            Bounds all = GetMeshBounds(model, true);
            Vector3 rootPos = root.transform.position;
            model.transform.position += new Vector3(rootPos.x - footprint.center.x, rootPos.y - footprint.center.y, rootPos.z - all.max.z);

            SpriteRenderer sprite = root.GetComponent<SpriteRenderer>();
            if (sprite != null && hideSprite) sprite.enabled = false;

            Rigidbody2D body = root.GetComponent<Rigidbody2D>();
            if (body != null && freezeRotation) body.constraints = RigidbodyConstraints2D.FreezeRotation;

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------- Scene ----------

    private static void SetupCamera(int rendererIndex)
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogError("[ArtSetup3D] No hay ninguna cámara con la etiqueta MainCamera."); return; }

        cam.orthographic = false;
        cam.fieldOfView = CameraFieldOfView;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 200f;
        cam.transform.position = CameraPosition;
        cam.transform.rotation = Quaternion.LookRotation(CameraTarget - CameraPosition, Vector3.back); // screen-up = sky
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.42f, 0.72f, 0.93f); // sky blue

        UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
        data.SetRenderer(rendererIndex);
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; // smooth 3D edges
        data.antialiasingQuality = AntialiasingQuality.High;
        EditorUtility.SetDirty(data);
        EditorUtility.SetDirty(cam);
    }

    private static void SetupLight()
    {
        GameObject sun = GameObject.Find("Sun");
        if (sun == null) sun = new GameObject("Sun");

        Light light = sun.GetComponent<Light>();
        if (light == null) light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.5f;
        // Light comes from behind the camera (south-west) so the faces are lit and shadows fall north
        sun.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, 0.55f, 0.78f), Vector3.back);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.7f);
    }

    /// <summary>Builds the pack's stadium (Demo Scene layout) and stretches it so the grass inside the frame is 21 x 10.</summary>
    private static float SetupStadium(out Bounds lineBounds)
    {
        DestroyIfExists("Field3D"); // older version of this tool
        DestroyIfExists(StadiumName);

        GameObject root = new GameObject(StadiumName);

        // Positions taken from the pack's Demo Scene (Y-up, X = length, Z = width, the stand on +Z)
        AddPiece(root.transform, "Ground", Vector3.zero, Quaternion.Euler(0f, 180f, 0f));
        AddPiece(root.transform, "In_Frame", Vector3.zero, Quaternion.identity);
        AddPiece(root.transform, "Out_Frame", Vector3.zero, Quaternion.identity);
        AddPiece(root.transform, "Tribune", new Vector3(0f, 0.109f, 1.533f), Quaternion.identity);
        AddPiece(root.transform, "Scoreboard", new Vector3(0.005f, 0.828f, 1.752f), Quaternion.identity);
        GameObject leftLight = AddPiece(root.transform, "Stadium_Light", Vector3.zero, Quaternion.identity);
        GameObject rightLight = AddPiece(root.transform, "Stadium_Light", Vector3.zero, Quaternion.identity);
        PlaceStadiumLights(leftLight, rightLight);

        root.transform.SetPositionAndRotation(Vector3.zero, PackToField);
        root.transform.localScale = Vector3.one;

        Transform ground = FindDeep(root.transform, "Ground");
        Bounds grass = ground != null ? GetMeshBounds(ground.gameObject, true) : GetMeshBounds(root, true);
        float sx = GrassSize.x / grass.size.x;
        float sy = GrassSize.y / grass.size.y;
        float sHeight = (sx + sy) * 0.5f;
        root.transform.localScale = new Vector3(sx, sHeight, sy); // local Z is world Y after the rotation

        // Centre the grass on (0, 0) just under the sprites
        grass = ground != null ? GetMeshBounds(ground.gameObject, true) : GetMeshBounds(root, true);
        root.transform.position += new Vector3(-grass.center.x, -grass.center.y, FieldSurfaceZ - grass.min.z);

        Transform lines = FindDeep(root.transform, "Lines");
        lineBounds = lines != null ? GetMeshBounds(lines.gameObject, true) : grass;

        // Keep the old green sprite as a backdrop behind everything
        GameObject oldField = GameObject.Find("Field");
        if (oldField != null)
        {
            Vector3 p = oldField.transform.position;
            oldField.transform.position = new Vector3(p.x, p.y, 2f);
        }
        return sHeight;
    }

    /// <summary>
    /// Moves the 2D walls (physics) onto the inside of the pack's frame: the end walls go behind the goals
    /// (x = ±10.75) and the side walls are lengthened. The goal boxes and their triggers do not move.
    /// </summary>
    private static void AlignWallsToFrame()
    {
        SetWall("WallTop", new Vector2(0f, 5.25f), new Vector2(22f, 0.5f));
        SetWall("WallBottom", new Vector2(0f, -5.25f), new Vector2(22f, 0.5f));
        SetWall("WallLeftUp", new Vector2(-10.75f, 3.5f), new Vector2(0.5f, 4f));
        SetWall("WallLeftDown", new Vector2(-10.75f, -3.5f), new Vector2(0.5f, 4f));
        SetWall("WallRightUp", new Vector2(10.75f, 3.5f), new Vector2(0.5f, 4f));
        SetWall("WallRightDown", new Vector2(10.75f, -3.5f), new Vector2(0.5f, 4f));
    }

    private static void SetWall(string name, Vector2 position, Vector2 scale)
    {
        GameObject wall = GameObject.Find(name);
        if (wall == null) { Debug.LogWarning($"[ArtSetup3D] No se encuentra la pared {name}"); return; }
        wall.transform.position = new Vector3(position.x, position.y, 0f);
        wall.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        EditorUtility.SetDirty(wall.transform);
    }

    /// <summary>
    /// Solo recoloca los dos focos del estadio (menú Chapas › Recolocar focos), sin rehacer el resto del arte.
    /// </summary>
    [MenuItem("Chapas/Recolocar focos")]
    public static void RepositionStadiumLights()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[ArtSetup3D] Sal del modo Play antes de ejecutar esta herramienta.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(ScenePath);

        GameObject stadium = GameObject.Find(StadiumName);
        if (stadium == null) { Debug.LogError("[ArtSetup3D] No hay estadio. Ejecuta antes Aplicar arte 3D."); return; }

        GameObject left = null, right = null;
        foreach (Transform child in stadium.transform)
        {
            if (child.name != "Stadium_Light") continue;
            if (child.localPosition.x < 0f) left = child.gameObject; // keep each light on its side
            else right = child.gameObject;
        }
        PlaceStadiumLights(left, right);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[ArtSetup3D] Focos recolocados detrás de las esquinas del campo.");
    }

    /// <summary>Left light at -X, right light at +X (mirrored copy), both behind the frame.</summary>
    private static void PlaceStadiumLights(GameObject left, GameObject right)
    {
        Vector3 p = StadiumLightPackPosition;
        if (left != null)
        {
            left.transform.localPosition = new Vector3(-p.x, p.y, p.z);
            left.transform.localScale = Vector3.one;
        }
        if (right != null)
        {
            right.transform.localPosition = new Vector3(p.x, p.y, p.z);
            right.transform.localScale = new Vector3(-1f, 1f, 1f); // mirrored copy
        }
    }

    /// <summary>Places the orange goals exactly on our 2D goal boxes (mouth at ±9, back at ±10.5).</summary>
    private static void SetupGoals()
    {
        DestroyIfExists(Goals3DName);
        GameObject goals = new GameObject(Goals3DName);

        // Rotations taken from the pack's Demo Scene: left goal at -X, right goal at +X
        PlaceGoal(goals.transform, "Goal3D_Left", new Quaternion(0f, 0.7071068f, 0.7071068f, 0f), -1);
        PlaceGoal(goals.transform, "Goal3D_Right", new Quaternion(0.7071068f, 0f, 0f, -0.7071068f), 1);
    }

    private static void PlaceGoal(Transform parent, string name, Quaternion packRotation, int side)
    {
        GameObject goal = InstantiateClean(PackRoot + "Prefabs/Goal.prefab", parent, name);
        if (goal == null) return;

        goal.transform.SetPositionAndRotation(Vector3.zero, PackToField * packRotation);
        goal.transform.localScale = Vector3.one;

        // Width from the posts (uniform), then the depth along X to fill the goal box
        Bounds b = GetMeshBounds(goal, true);
        float uniform = GoalWidth / b.size.y;
        goal.transform.localScale = Vector3.one * uniform;
        b = GetMeshBounds(goal, true);
        ScaleAlongWorld(goal.transform, new Vector3((GoalBackX - GoalMouthX) / b.size.x, 1f, 1f));

        // Back against the end wall, centred vertically, standing on the field
        b = GetMeshBounds(goal, true);
        float backX = side < 0 ? b.min.x : b.max.x;
        goal.transform.position += new Vector3(side * GoalBackX - backX, -b.center.y, -b.max.z);
    }

    private static void SetupFlags(float scale, Bounds lineBounds)
    {
        DestroyIfExists(Flags3DName);
        GameObject flags = new GameObject(Flags3DName);
        Vector2 min = lineBounds.min, max = lineBounds.max; // corners of the pitch lines
        Vector2[] corners = { new Vector2(min.x, min.y), new Vector2(min.x, max.y), new Vector2(max.x, min.y), new Vector2(max.x, max.y) };

        for (int i = 0; i < corners.Length; i++)
        {
            GameObject flag = InstantiateClean(PackRoot + "Prefabs/Flag.prefab", flags.transform, $"Flag3D_{i}");
            if (flag == null) return;
            flag.transform.SetPositionAndRotation(new Vector3(corners[i].x, corners[i].y, 0f), PackToField * Quaternion.Euler(0f, 180f, 0f));
            flag.transform.localScale = Vector3.one * scale;
            Bounds b = GetMeshBounds(flag, true);
            flag.transform.position += new Vector3(0f, 0f, -b.max.z); // stand on the field
        }
    }

    /// <summary>The old white walls and goal boxes keep their colliders (physics) but are no longer drawn.</summary>
    private static void HideFlatSprites(string parentName)
    {
        GameObject parent = GameObject.Find(parentName);
        if (parent == null) return;
        foreach (SpriteRenderer sprite in parent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sprite.enabled = false;
            EditorUtility.SetDirty(sprite);
        }
    }

    // ---------- Helpers ----------

    private static GameObject AddPiece(Transform parent, string prefabName, Vector3 localPosition, Quaternion localRotation)
    {
        GameObject piece = InstantiateClean(PackRoot + "Prefabs/" + prefabName + ".prefab", parent, prefabName);
        if (piece == null) return null;
        piece.transform.localPosition = localPosition;
        piece.transform.localRotation = localRotation;
        return piece;
    }

    /// <summary>Multiplies a transform's size along the world axes (its rotation must be a multiple of 90 degrees).</summary>
    private static void ScaleAlongWorld(Transform t, Vector3 worldFactors)
    {
        Vector3 scale = t.localScale;
        for (int k = 0; k < 3; k++)
        {
            Vector3 axis = new Vector3(k == 0 ? 1 : 0, k == 1 ? 1 : 0, k == 2 ? 1 : 0);
            Vector3 world = t.rotation * axis;
            float ax = Mathf.Abs(world.x), ay = Mathf.Abs(world.y), az = Mathf.Abs(world.z);
            float factor = ax >= ay && ax >= az ? worldFactors.x : (ay >= az ? worldFactors.y : worldFactors.z);
            scale[k] *= factor;
        }
        t.localScale = scale;
    }

    private static void DestroyIfExists(string name)
    {
        GameObject old = GameObject.Find(name);
        if (old != null) Object.DestroyImmediate(old);
    }

    /// <summary>Instantiates a pack prefab/model, unpacks it and strips its 3D physics and demo scripts.</summary>
    private static GameObject InstantiateClean(string assetPath, Transform parent, string newName)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (source == null) { Debug.LogError($"[ArtSetup3D] No se encuentra {assetPath}"); return null; }

        GameObject instance = parent != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(source, parent)
            : (GameObject)PrefabUtility.InstantiatePrefab(source);
        PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        instance.name = newName;

        foreach (MonoBehaviour script in instance.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(script);
        foreach (Collider collider in instance.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
        foreach (Rigidbody body in instance.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(body);
        return instance;
    }

    private static Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name && child != parent) return child;
        }
        return null;
    }

    /// <summary>World-space bounds of the visible meshes (works inside prefab contents, unlike Renderer.bounds).</summary>
    private static Bounds GetMeshBounds(GameObject go, bool includeChildren)
    {
        MeshFilter[] filters = includeChildren ? go.GetComponentsInChildren<MeshFilter>() : go.GetComponents<MeshFilter>();
        Bounds result = new Bounds();
        bool hasAny = false;

        foreach (MeshFilter filter in filters)
        {
            MeshRenderer meshRenderer = filter.GetComponent<MeshRenderer>();
            if (filter.sharedMesh == null || meshRenderer == null || !meshRenderer.enabled || !filter.gameObject.activeInHierarchy) continue;

            Bounds local = filter.sharedMesh.bounds;
            Matrix4x4 toWorld = filter.transform.localToWorldMatrix;
            for (int i = 0; i < 8; i++)
            {
                Vector3 sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
                Vector3 corner = toWorld.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, sign));
                if (!hasAny) { result = new Bounds(corner, Vector3.zero); hasAny = true; }
                else result.Encapsulate(corner);
            }
        }
        return result;
    }
}
