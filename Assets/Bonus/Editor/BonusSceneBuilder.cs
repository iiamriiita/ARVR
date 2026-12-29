#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

// Assignment 03 bonus features.
// Menu: Bonus > Build All Bonus Scenes
// Every scene is a copy of Assets/Scenes/01_basicNavigation.unity (XR Origin, teleport floor, anchors),
// saved to Assets/BonusScenes/. The original scenes are never modified.
public static class BonusSceneBuilder
{
    const string BaseScene = "Assets/Scenes/01_basicNavigation.unity";
    const string SceneFolder = "Assets/BonusScenes";
    const string MatFolder = "Assets/Bonus/Materials";

    const float CubeSize = 0.15f;
    const float TableTop = 0.8f;
    static readonly Vector3 TablePos = new Vector3(0f, TableTop / 2f, 1.0f);

    // XRBaseInteractable.MovementType
    const int VelocityTracking = 0, Kinematic = 1, Instantaneous = 2;

    [MenuItem("Bonus/Build All Bonus Scenes")]
    public static void BuildAll()
    {
        if (!File.Exists(BaseScene))
        {
            EditorUtility.DisplayDialog("Bonus", "Base scene not found:\n" + BaseScene, "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = EditorSceneManager.GetActiveScene().path;

        EnsureFolder("Assets", "BonusScenes");
        EnsureFolder("Assets", "Bonus");
        EnsureFolder("Assets/Bonus", "Materials");

        Build("B_a_HeavyAndUnderwater", Scene_a);
        Build("B_b_SuperheroThrow", Scene_b);
        Build("B_c_Space", Scene_c);
        Build("B_d_TwoHandScale", Scene_d);
        Build("B_e_Sphere", Scene_e);
        ConvertKitchenMaterialsToURP();
        Build("B_f_AssetStoreProp", Scene_f);
        Build("B_gh_ColorOnSelect", Scene_gh);
        Build("B_il_Kitchen", Scene_il);
        Build("B_j_SixCubes", Scene_j);
        Build("B_k_Lighting", Scene_k);
        Build("B_m_RubiksCube", Scene_m);

        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
        EditorUtility.DisplayDialog("Bonus", "Bonus scenes created in " + SceneFolder, "OK");
    }

    // ---------- scenes ----------

    // a) Velocity Tracking: very heavy + underwater
    static void Scene_a()
    {
        Table();
        Label("a) Heavy  /  Underwater", new Vector3(0, 1.35f, 1.2f));

        var heavy = GrabCube("Heavy Cube", new Vector3(-0.3f, Top(), 1.0f), Mat("Heavy_Brown", new Color(0.45f, 0.28f, 0.15f)));
        Grab(heavy, VelocityTracking, g =>
        {
            Set(g, "m_VelocityScale", 0.08f);
            Set(g, "m_AngularVelocityScale", 0.08f);
            Set(g, "m_VelocityDamping", 1f);
            Set(g, "m_AngularVelocityDamping", 1f);
            Set(g, "m_ThrowOnDetach", true);
            Set(g, "m_ThrowVelocityScale", 0.2f);
            Set(g, "m_ThrowAngularVelocityScale", 0.2f);
        });
        var rbH = heavy.GetComponent<Rigidbody>();
        rbH.mass = 80f;
        rbH.linearDamping = 1f;
        rbH.angularDamping = 2f;

        var water = GrabCube("Underwater Cube", new Vector3(0.3f, Top(), 1.0f), Mat("Underwater_Blue", new Color(0.15f, 0.45f, 0.8f)));
        Grab(water, VelocityTracking, g =>
        {
            Set(g, "m_VelocityScale", 0.15f);
            Set(g, "m_AngularVelocityScale", 0.15f);
            Set(g, "m_ThrowOnDetach", true);
            Set(g, "m_ThrowVelocityScale", 0.4f);
        });
        var rbW = water.GetComponent<Rigidbody>();
        rbW.linearDamping = 6f;
        rbW.angularDamping = 6f;
        water.AddComponent<Buoyancy>();
    }

    // b) Kinematic + superhero throw
    static void Scene_b()
    {
        Table();
        Label("b) Superhero throw", new Vector3(0, 1.35f, 1.2f));
        var c = GrabCube("Superhero Cube", new Vector3(0, Top(), 1.0f), Mat("Super_Red", new Color(0.85f, 0.15f, 0.15f)));
        Grab(c, Kinematic, g =>
        {
            Set(g, "m_ThrowOnDetach", true);
            Set(g, "m_ThrowVelocityScale", 12f);
            Set(g, "m_ThrowAngularVelocityScale", 4f);
            Set(g, "m_ForceGravityOnDetach", false);
        });
    }

    // c) Space: no gravity, no damping, collide in the air
    static void Scene_c()
    {
        Label("c) Space", new Vector3(0, 1.75f, 1.4f));
        string pmPath = MatFolder + "/SpaceBounce.physicMaterial";
        var bounce = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(pmPath);
        if (bounce == null)
        {
            bounce = new PhysicsMaterial("SpaceBounce") { bounciness = 0.6f, dynamicFriction = 0.1f, staticFriction = 0.1f };
            AssetDatabase.CreateAsset(bounce, pmPath);
        }
        Color[] cols = { new Color(0.6f, 0.4f, 0.9f), new Color(0.95f, 0.75f, 0.2f) };
        for (int i = 0; i < 2; i++)
        {
            var c = GrabCube("Space Cube " + (i + 1), new Vector3(i == 0 ? -0.35f : 0.35f, 1.3f, 1.2f),
                             Mat("Space_" + (i + 1), cols[i]));
            c.GetComponent<Collider>().sharedMaterial = bounce;
            Grab(c, VelocityTracking, g =>
            {
                Set(g, "m_ThrowOnDetach", true);
                Set(g, "m_ForceGravityOnDetach", false);
            });
            var rb = c.GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
        }
    }

    // d) Scalable with both controllers
    static void Scene_d()
    {
        Table();
        Label("d) Two-hand scale", new Vector3(0, 1.35f, 1.2f));
        var c = GrabCube("Scalable Cube", new Vector3(0, TableTop + 0.15f, 1.0f), Mat("Scale_Teal", new Color(0.1f, 0.65f, 0.6f)), 0.3f);
        Grab(c, Instantaneous, g => Set(g, "m_SelectMode", 1)); // 1 = Multiple
        var t = c.AddComponent<XRGeneralGrabTransformer>();
        var so = new SerializedObject(t);
        Set(so, "m_AllowTwoHandedScaling", true);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // e) Unity Sphere as XR Grab Interactable
    static void Scene_e()
    {
        Table();
        Label("e) Sphere", new Vector3(0, 1.35f, 1.2f));
        var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        s.name = "Grab Sphere";
        s.transform.position = new Vector3(0, TableTop + 0.1f, 1.0f);
        s.transform.localScale = Vector3.one * 0.2f;
        s.GetComponent<Renderer>().sharedMaterial = Mat("Sphere_Pink", new Color(0.95f, 0.45f, 0.65f));
        PrepRigidbody(s);
        Grab(s, VelocityTracking, null);
    }

    // f) Asset Store prop (Kitchen Set by GeniusCrate Games) as XR Grab Interactable
    static void Scene_f()
    {
        Table();
        Label("f) Asset Store prop", new Vector3(0, 1.35f, 1.2f));
        var props = TakeProps(new[] { "water_can" });
        if (props.Length > 0) PlaceRow(props, new Vector3(0, TableTop, 1.0f), Vector3.right);
    }

    // g + h) material changes on select / deselect (self, and self + nearby object)
    static void Scene_gh()
    {
        Table();
        Label("g) self          h) self + neighbour", new Vector3(0, 1.35f, 1.2f));
        var grey = Mat("Select_Grey", new Color(0.6f, 0.6f, 0.6f));
        var green = Mat("Select_Green", new Color(0.2f, 0.75f, 0.3f));
        var red = Mat("Select_Red", new Color(0.85f, 0.2f, 0.2f));

        var g = GrabCube("g Cube", new Vector3(-0.4f, Top(), 1.0f), grey);
        Grab(g, Instantaneous, null);
        WireColor(g, new[] { g.GetComponent<Renderer>() }, grey, green, red);

        var h = GrabCube("h Cube", new Vector3(0.25f, Top(), 1.0f), grey);
        Grab(h, Instantaneous, null);
        var neighbour = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        neighbour.name = "h Neighbour (changes with h Cube)";
        neighbour.transform.position = new Vector3(0.5f, TableTop + 0.15f, 1.0f);
        neighbour.transform.localScale = new Vector3(0.12f, 0.15f, 0.12f);
        neighbour.GetComponent<Renderer>().sharedMaterial = grey;
        WireColor(h, new[] { h.GetComponent<Renderer>(), neighbour.GetComponent<Renderer>() }, grey, green, red);
    }

    // i + l) Kitchen environment from the Asset Store + 5 props to set the dining table
    static void Scene_il()
    {
        Label("i + l) Kitchen: set the table", new Vector3(0, 2.1f, 2.6f));

        // floor + three walls so it reads as an interior
        var wall = Mat("Kitchen_Wall", new Color(0.92f, 0.89f, 0.82f));
        Block("Floor (visual)", new Vector3(0, 0.005f, 1.5f), new Vector3(6f, 0.01f, 6f), Mat("Kitchen_Floor", new Color(0.55f, 0.42f, 0.3f)), false);
        Block("Back Wall", new Vector3(0, 1.4f, 4.5f), new Vector3(6f, 2.8f, 0.1f), wall, true);
        Block("Left Wall", new Vector3(-3f, 1.4f, 1.5f), new Vector3(0.1f, 2.8f, 6f), wall, true);
        Block("Right Wall", new Vector3(3f, 1.4f, 1.5f), new Vector3(0.1f, 2.8f, 6f), wall, true);

        // kitchen counters + fridge along the back wall
        string[] row = { "Refrigerator", "Kitchen_Set01", "Kitchen_Set02", "Kitchen_Set03" };
        var pieces = new System.Collections.Generic.List<GameObject>();
        foreach (var n in row) { var go = Furniture(n); if (go != null) pieces.Add(go); }
        float total = 0f;
        foreach (var go in pieces) total += BoundsOf(go).size.x;
        float x = -total / 2f;
        foreach (var go in pieces)
        {
            var b = BoundsOf(go);
            MoveBottomTo(go, new Vector3(x + b.size.x / 2f, 0f, 4.45f - b.size.z / 2f));
            x += b.size.x;
        }

        // dining table with chairs in the middle: the target for bonus l
        var table = Furniture("Dining_Table");
        if (table != null) MoveBottomTo(table, new Vector3(0f, 0f, 1.8f));

        // side shelf on the left with the 5 props to pick up
        Block("Side Shelf (start)", new Vector3(-2.1f, 0.4f, 1.2f), new Vector3(0.6f, 0.8f, 1.8f), Mat("Table_Dark", new Color(0.2f, 0.2f, 0.22f)), true);
        var props = TakeProps(new[] { "plate", "bowl", "cup", "tea_jar", "spoon_stand" });
        if (props.Length > 0) PlaceRow(props, new Vector3(-2.1f, 0.8f, 1.2f), Vector3.forward);
    }

    // j) Six coloured cubes on the right, target area on the left
    static void Scene_j()
    {
        Label("j) Throw, catch, move right -> left", new Vector3(0, 1.75f, 1.6f));
        Color[] cols =
        {
            new Color(0.9f, 0.2f, 0.2f), new Color(0.95f, 0.55f, 0.1f), new Color(0.95f, 0.85f, 0.2f),
            new Color(0.25f, 0.75f, 0.3f), new Color(0.2f, 0.45f, 0.9f), new Color(0.6f, 0.3f, 0.85f)
        };
        for (int i = 0; i < 6; i++)
        {
            var c = GrabCube("Cube " + (i + 1), new Vector3(1.0f, CubeSize / 2f + 0.01f, 0.4f + i * 0.25f), Mat("Six_" + (i + 1), cols[i]));
            Grab(c, Instantaneous, g => Set(g, "m_ThrowOnDetach", true));
        }
        var target = GameObject.CreatePrimitive(PrimitiveType.Cube);
        target.name = "Target Area (left)";
        target.transform.position = new Vector3(-1.0f, 0.005f, 1.0f);
        target.transform.localScale = new Vector3(0.6f, 0.01f, 1.6f);
        target.GetComponent<Renderer>().sharedMaterial = Mat("Target_White", new Color(0.95f, 0.95f, 0.95f));
    }

    // k) At least four coloured lights
    static void Scene_k()
    {
        var dir = GameObject.Find("Directional Light");
        if (dir != null && dir.TryGetComponent<Light>(out var dl)) dl.intensity = 0.15f;

        Table();
        Label("k) Four coloured lights", new Vector3(0, 1.35f, 1.2f));
        var white = Mat("Light_White", new Color(0.9f, 0.9f, 0.9f));
        for (int i = 0; i < 3; i++)
            GrabCube("Light Cube " + (i + 1), new Vector3(-0.4f + i * 0.4f, Top(), 1.0f), white);

        AddLight("Red Light", new Color(1f, 0.25f, 0.25f), new Vector3(-2f, 2f, 1.5f));
        AddLight("Blue Light", new Color(0.25f, 0.45f, 1f), new Vector3(2f, 2f, 1.5f));
        AddLight("Green Light", new Color(0.3f, 1f, 0.45f), new Vector3(0f, 2.2f, 3.5f));
        AddLight("Amber Light", new Color(1f, 0.7f, 0.2f), new Vector3(0f, 2f, -1.5f));
    }

    // m) 3x3x3 Rubik's cube made of 27 coloured grab interactables
    static void Scene_m()
    {
        Label("m) Rubik's Cube", new Vector3(0, 1.55f, 1.2f));
        var ped = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ped.name = "Pedestal";
        ped.transform.position = new Vector3(0, 0.4f, 1.0f);
        ped.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f);
        ped.GetComponent<Renderer>().sharedMaterial = Mat("Table_Dark", new Color(0.2f, 0.2f, 0.22f));

        Color[] cols =
        {
            Color.white, new Color(0.95f, 0.85f, 0.1f), new Color(0.9f, 0.15f, 0.15f),
            new Color(0.95f, 0.5f, 0.1f), new Color(0.15f, 0.4f, 0.9f), new Color(0.15f, 0.7f, 0.3f)
        };
        const float s = 0.12f;
        int n = 0;
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
                for (int z = 0; z < 3; z++)
                {
                    var pos = new Vector3((x - 1) * s, 0.8f + s / 2f + y * (s + 0.001f), 1.0f + (z - 1) * s);
                    int ci = (x + y * 2 + z * 4) % cols.Length;
                    var c = GrabCube("Rubik " + (++n), pos, Mat("Rubik_" + ci, cols[ci]), s);
                    Grab(c, Instantaneous, null);
                    c.GetComponent<Rigidbody>().linearDamping = 1f;
                }
    }

    // ---------- helpers ----------

    static void Build(string name, System.Action fill)
    {
        string path = SceneFolder + "/" + name + ".unity";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CopyAsset(BaseScene, path);
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        fill();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static float Top() => TableTop + CubeSize / 2f + 0.01f;

    static void Table()
    {
        var t = GameObject.CreatePrimitive(PrimitiveType.Cube);
        t.name = "Table";
        t.transform.position = TablePos;
        t.transform.localScale = new Vector3(1.4f, TableTop, 0.6f);
        t.GetComponent<Renderer>().sharedMaterial = Mat("Table_Dark", new Color(0.2f, 0.2f, 0.22f));
    }

    static GameObject GrabCube(string name, Vector3 pos, Material mat, float size = CubeSize)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = name;
        c.transform.position = pos;
        c.transform.localScale = Vector3.one * size;
        c.GetComponent<Renderer>().sharedMaterial = mat;
        PrepRigidbody(c);
        return c;
    }

    static void PrepRigidbody(GameObject go)
    {
        var rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    static XRGrabInteractable Grab(GameObject go, int movementType, System.Action<SerializedObject> extra)
    {
        var grab = go.GetComponent<XRGrabInteractable>();
        if (grab == null) grab = go.AddComponent<XRGrabInteractable>();
        var so = new SerializedObject(grab);
        Set(so, "m_MovementType", movementType);
        extra?.Invoke(so);
        so.ApplyModifiedPropertiesWithoutUndo();
        return grab;
    }

    static void WireColor(GameObject go, Renderer[] targets, Material def, Material sel, Material desel)
    {
        var grab = go.GetComponent<XRGrabInteractable>();
        var cos = go.AddComponent<ColorOnSelect>();
        cos.targets = targets;
        cos.defaultMaterial = def;
        cos.selectedMaterial = sel;
        cos.deselectedMaterial = desel;
        // Shows up in Inspector > XR Grab Interactable > Interactable Events
        UnityEventTools.AddVoidPersistentListener(grab.selectEntered, cos.OnSelected);
        UnityEventTools.AddVoidPersistentListener(grab.selectExited, cos.OnDeselected);
        EditorUtility.SetDirty(grab);
    }

    static void AddLight(string name, Color color, Vector3 pos)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = 7f;
        l.intensity = 4f;
        l.shadows = LightShadows.Soft;
    }

    static void Label(string text, Vector3 pos)
    {
        var go = new GameObject("Label");
        go.transform.position = pos;
        var tm = go.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        tm.text = text;
        tm.fontSize = 64;
        tm.characterSize = 0.02f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        if (font != null) go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
    }

    static Material Mat(string name, Color color)
    {
        string path = MatFolder + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        m.color = color;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.2f);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.4f);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static void Set(SerializedObject so, string prop, float v) { var p = Find(so, prop); if (p != null) p.floatValue = v; }
    static void Set(SerializedObject so, string prop, bool v) { var p = Find(so, prop); if (p != null) p.boolValue = v; }
    static void Set(SerializedObject so, string prop, int v) { var p = Find(so, prop); if (p != null) p.intValue = v; }

    static SerializedProperty Find(SerializedObject so, string prop)
    {
        var p = so.FindProperty(prop);
        if (p == null) Debug.LogWarning($"[Bonus] Property {prop} not found on {so.targetObject.GetType().Name}");
        return p;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }


    // ---------- kitchen asset helpers (GeniusCrate Games Kitchen Set) ----------

    const string KitchenPrefabs = "Assets/GeniusCrate_Games/Kitchen_Set/Prefab/Kitchen_Dining_Set/";
    const string KitchenMaterials = "Assets/GeniusCrate_Games/Kitchen_Set/Material";

    static GameObject Furniture(string prefabName)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(KitchenPrefabs + prefabName + ".prefab");
        if (prefab == null) { Debug.LogWarning("[Bonus] Kitchen prefab not found: " + prefabName); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.name = prefabName;
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            if (mf.GetComponent<Collider>() == null) mf.gameObject.AddComponent<MeshCollider>();
        return go;
    }

    // Takes single objects (e.g. "plate", "cup") out of Kitchen_Set_props and makes them grabbable.
    static GameObject[] TakeProps(string[] names)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(KitchenPrefabs + "Kitchen_Set_props.prefab");
        if (src == null) { Debug.LogWarning("[Bonus] Kitchen_Set_props.prefab not found"); return new GameObject[0]; }
        var container = (GameObject)PrefabUtility.InstantiatePrefab(src);
        PrefabUtility.UnpackPrefabInstance(container, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        var result = new System.Collections.Generic.List<GameObject>();
        foreach (var n in names)
        {
            var t = FindDeep(container.transform, n);
            if (t == null) { Debug.LogWarning("[Bonus] Prop not found: " + n); continue; }
            t.SetParent(null, true);
            MakeGrabbable(t.gameObject);
            result.Add(t.gameObject);
        }
        Object.DestroyImmediate(container);
        return result.ToArray();
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    static void PlaceRow(GameObject[] items, Vector3 centerOnSurface, Vector3 dir)
    {
        const float gap = 0.08f;
        float total = 0f;
        foreach (var go in items) total += Vector3.Dot(BoundsOf(go).size, Abs(dir)) + gap;
        float d = -total / 2f;
        foreach (var go in items)
        {
            float w = Vector3.Dot(BoundsOf(go).size, Abs(dir));
            MoveBottomTo(go, centerOnSurface + dir * (d + w / 2f) + Vector3.up * 0.005f);
            d += w + gap;
        }
    }

    static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    static Bounds BoundsOf(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        var b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b;
    }

    static void MoveBottomTo(GameObject go, Vector3 bottomCenter)
    {
        var b = BoundsOf(go);
        go.transform.position += bottomCenter - new Vector3(b.center.x, b.min.y, b.center.z);
    }

    static GameObject Block(string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static void MakeGrabbable(GameObject go)
    {
        if (go.GetComponentInChildren<Collider>() == null)
        {
            var mf = go.GetComponent<MeshFilter>();
            if (mf != null) go.AddComponent<MeshCollider>().convex = true;
            else
            {
                var bc = go.AddComponent<BoxCollider>();
                var b = BoundsOf(go);
                bc.center = go.transform.InverseTransformPoint(b.center);
                var ls = go.transform.lossyScale;
                bc.size = new Vector3(b.size.x / Mathf.Max(Mathf.Abs(ls.x), 1e-4f), b.size.y / Mathf.Max(Mathf.Abs(ls.y), 1e-4f), b.size.z / Mathf.Max(Mathf.Abs(ls.z), 1e-4f));
            }
        }
        PrepRigidbody(go);
        if (go.GetComponent<XRGrabInteractable>() == null) go.AddComponent<XRGrabInteractable>();
    }

    // The Kitchen Set ships with Built-in "Standard" materials, which render pink in URP.
    [MenuItem("Bonus/Convert Kitchen Materials to URP")]
    public static void ConvertKitchenMaterialsToURP()
    {
        var urp = Shader.Find("Universal Render Pipeline/Lit");
        if (urp == null) return;
        int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/GeniusCrate_Games" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null || m.shader == urp || !m.shader.name.StartsWith("Standard")) continue;
            var tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
            var col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            var bump = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
            var metal = m.HasProperty("_MetallicGlossMap") ? m.GetTexture("_MetallicGlossMap") : null;
            var occ = m.HasProperty("_OcclusionMap") ? m.GetTexture("_OcclusionMap") : null;
            float metallic = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0f;
            float smooth = m.HasProperty("_Glossiness") ? m.GetFloat("_Glossiness") : 0.5f;
            m.shader = urp;
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
            if (bump != null) { m.SetTexture("_BumpMap", bump); m.EnableKeyword("_NORMALMAP"); }
            if (metal != null) { m.SetTexture("_MetallicGlossMap", metal); m.EnableKeyword("_METALLICSPECGLOSSMAP"); }
            if (occ != null) { m.SetTexture("_OcclusionMap", occ); m.EnableKeyword("_OCCLUSIONMAP"); }
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smooth);
            EditorUtility.SetDirty(m);
            n++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[Bonus] Converted {n} kitchen material(s) to URP Lit.");
    }

    // ---------- for f, i, l ----------

    // Select one or more imported Asset Store objects in the Hierarchy, then run this.
    [MenuItem("Bonus/Make Selected Objects Grabbable")]
    public static void MakeSelectedGrabbable()
    {
        foreach (var go in Selection.gameObjects)
        {
            Undo.RegisterFullObjectHierarchyUndo(go, "Make Grabbable");
            if (go.GetComponentInChildren<Collider>() == null)
            {
                var mf = go.GetComponentInChildren<MeshFilter>();
                if (mf != null && mf.gameObject == go)
                {
                    var mc = Undo.AddComponent<MeshCollider>(go);
                    mc.convex = true;
                }
                else
                {
                    var bc = Undo.AddComponent<BoxCollider>(go);
                    var rends = go.GetComponentsInChildren<Renderer>();
                    if (rends.Length > 0)
                    {
                        var b = rends[0].bounds;
                        foreach (var r in rends) b.Encapsulate(r.bounds);
                        bc.center = go.transform.InverseTransformPoint(b.center);
                        var ls = go.transform.lossyScale;
                        bc.size = new Vector3(b.size.x / Mathf.Max(ls.x, 1e-4f), b.size.y / Mathf.Max(ls.y, 1e-4f), b.size.z / Mathf.Max(ls.z, 1e-4f));
                    }
                }
            }
            if (go.GetComponent<Rigidbody>() == null) Undo.AddComponent<Rigidbody>(go);
            PrepRigidbody(go);
            if (go.GetComponent<XRGrabInteractable>() == null) Undo.AddComponent<XRGrabInteractable>(go);
            EditorUtility.SetDirty(go);
        }
        Debug.Log($"[Bonus] Made {Selection.gameObjects.Length} object(s) grabbable.");
    }

    [MenuItem("Bonus/Make Selected Objects Grabbable", true)]
    static bool MakeSelectedGrabbableValidate() => Selection.gameObjects.Length > 0;
}
#endif
