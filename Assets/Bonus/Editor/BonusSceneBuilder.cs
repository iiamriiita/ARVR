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
        Build("B_f_AssetStoreProp", Scene_f);
        Build("B_gh_ColorOnSelect", Scene_gh);
        Build("B_il_Environment", Scene_il);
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

    // f) Empty scene with a table: drop an Asset Store prop on it, select it, Bonus > Make Selected Grabbable
    static void Scene_f()
    {
        Table();
        Label("f) Asset Store prop", new Vector3(0, 1.35f, 1.2f));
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

    // i + l) Empty scene: import a free environment (kitchen / office) from the Asset Store here
    static void Scene_il()
    {
        Label("i + l) Environment", new Vector3(0, 1.75f, 2f));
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
