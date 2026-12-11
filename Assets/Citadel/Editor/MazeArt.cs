using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

internal sealed class MazeArt
{
    public readonly bool orbital;
    public Material Ground, Grout, WallFace, Trim, Shadow, Accent, Bright, Patrol, Gate, Spike, Black, Detail, Model, Pale;
    private readonly Mesh[] profiles = new Mesh[3];

    public MazeArt(bool orbital)
    {
        this.orbital = orbital;
        Ground = Surface("Walkway", orbital ? 0x344561 : 0xdcb980, 0.14f, 0f);
        Grout = Surface("Foundation", orbital ? 0x101929 : 0x8a5949, 0.12f, 0f);
        WallFace = Surface("Wall face", orbital ? 0x30466d : 0xb46746, orbital ? 0.48f : 0.08f, 0f);
        Trim = Surface("Wall cap", orbital ? 0x7590bc : 0xe1a675, 0.28f, 0f);
        Shadow = Surface("Wall base", orbital ? 0x172742 : 0x754137, 0.18f, 0f);
        Accent = Surface("Safe marker", orbital ? 0x31d1ce : 0x34836a, 0.29f, orbital ? 0.75f : 0f);
        Bright = Surface("Beacon core", orbital ? 0xa2ffe8 : 0xdbf2a7, 0.37f, 0.48f);
        Patrol = Surface("Patrol", orbital ? 0xfb7891 : 0x856449, 0.34f, orbital ? 0.59f : 0.07f);
        Gate = Surface("Barrier", orbital ? 0xbc86ff : 0x6f466f, 0.36f, orbital ? 0.76f : 0.17f);
        Spike = Surface("Spike teeth", orbital ? 0xffce68 : 0xb15135, 0.38f, orbital ? 0.53f : 0.05f);
        Black = Surface("Recesses", orbital ? 0x11192a : 0x46372a, 0.14f);
        Detail = Surface("Inlay", orbital ? 0x4c6487 : 0x9a7250, 0.2f);
        Model = Surface("Courier enamel", orbital ? 0xf0a34c : 0x138e82, 0.43f, orbital ? 0.28f : 0f);
        Pale = Surface("Courier shell", orbital ? 0xeff4ff : 0xffe0a3, 0.16f, orbital ? 0.08f : 0f);
        profiles[0] = Profile("Hexagon", 6, 0, 1f, 1f);
        profiles[1] = Profile("Tapered octagon", 8, 22.5f, 0.9f, 0.72f);
        profiles[2] = Profile("Pyramid", 4, 45, 1f, 0.03f);
    }

    private static Material Surface(string name, int rgb, float smoothness, float glow = 0f)
    {
        string file = $"Assets/Citadel/Materials/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(file);
        if (!mat)
        {
            mat = new Material(Shader.Find("Standard")) { name = name };
            AssetDatabase.CreateAsset(mat, file);
        }
        mat.color = ColorOf(rgb);
        mat.SetFloat("_Glossiness", smoothness);
        if (glow > 0f)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", ColorOf(rgb).linear * glow);
        }
        mat.mainTexture = null;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Mesh Profile(string name, int count, float angle, float bottom, float top)
    {
        string path = $"Assets/Citadel/Materials/{name}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh) return mesh;
        var vertices = new System.Collections.Generic.List<Vector3>();
        var triangles = new System.Collections.Generic.List<int>();
        var uv = new System.Collections.Generic.List<Vector2>();
        for (int i = 0; i < count; i++)
        {
            float a = (angle + i * 360f / count) * Mathf.Deg2Rad;
            float b = (angle + (i + 1) * 360f / count) * Mathf.Deg2Rad;
            var near = new Vector3(Mathf.Cos(a) * 0.5f, 0, Mathf.Sin(a) * 0.5f);
            var far = new Vector3(Mathf.Cos(b) * 0.5f, 0, Mathf.Sin(b) * 0.5f);
            Quad(near * bottom + Vector3.down * .5f, near * top + Vector3.up * .5f,
                far * top + Vector3.up * .5f, far * bottom + Vector3.down * .5f);
            Triangle(Vector3.up * .5f, far * top + Vector3.up * .5f, near * top + Vector3.up * .5f);
            Triangle(Vector3.down * .5f, near * bottom + Vector3.down * .5f, far * bottom + Vector3.down * .5f);
        }
        mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;

        void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            int index = vertices.Count;
            vertices.AddRange(new[] { a, b, c });
            uv.AddRange(new[] { new Vector2(.5f, 0), Vector2.up, Vector2.one });
            triangles.AddRange(new[] { index, index + 1, index + 2 });
        }
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Triangle(a, b, c);
            Triangle(a, c, d);
        }
    }

    public static Color ColorOf(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Transform Node(string name, Transform parent, Vector3 position)
    {
        Transform node = new GameObject(name).transform;
        node.SetParent(parent, false);
        node.localPosition = position;
        return node;
    }

    public static GameObject Primitive(Transform root, string name, PrimitiveType type,
        Vector3 position, Vector3 size, Material mat, float yaw = 0f, bool collision = false)
    {
        GameObject piece = GameObject.CreatePrimitive(type);
        piece.name = name;
        piece.transform.SetParent(root, false);
        piece.transform.localPosition = position;
        piece.transform.localScale = size;
        piece.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        if (!collision) Object.DestroyImmediate(piece.GetComponent<Collider>());
        piece.GetComponent<Renderer>().sharedMaterial = mat;
        return piece;
    }

    public static GameObject Box(Transform root, string name, Vector3 position, Vector3 size,
        Material mat, float yaw = 0, bool collision = false) =>
        Primitive(root, name, PrimitiveType.Cube, position, size, mat, yaw, collision);

    public GameObject Shape(Transform root, string name, int profile, Vector3 position, Vector3 size,
        Material mat, float yaw = 0f)
    {
        Transform t = Node(name, root, position);
        t.localScale = size;
        t.localRotation = Quaternion.Euler(0, yaw, 0);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh = profiles[profile];
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return t.gameObject;
    }
}


