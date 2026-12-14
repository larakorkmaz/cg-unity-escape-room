using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralPedestal : MonoBehaviour
{
    [Range(8, 64)] public int segments = 32;
    public float radius = 0.36f;
    public float height = 1f;

    Mesh cylinder;

    void Awake()
    {
        cylinder = CreateCylinder();
        GetComponent<MeshFilter>().sharedMesh = cylinder;
    }

    public Mesh CreateCylinder()
    {
        // Each angle has two wall vertices and two separate cap vertices.
        int bottomCenter = 4 * (segments + 1);
        int topCenter = bottomCenter + 1;
        int vertexCount = topCenter + 1;
        Vector3[] vertices = new Vector3[vertexCount];
        Vector3[] normals = new Vector3[vertexCount];
        Vector2[] uv = new Vector2[vertexCount];
        int[] triangles = new int[segments * 12];

        vertices[bottomCenter] = Vector3.zero;
        vertices[topCenter] = Vector3.up * height;
        normals[bottomCenter] = Vector3.down;
        normals[topCenter] = Vector3.up;
        uv[bottomCenter] = uv[topCenter] = new Vector2(0.5f, 0.5f);

        // Repeat the first angle at the seam so U can reach 1.
        for (int i = 0; i <= segments; i++)
        {
            float u = (float)i / segments;
            float angle = 2f * Mathf.PI * u;
            Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            int v = i * 4;

            vertices[v] = radius * outward;
            vertices[v + 1] = vertices[v] + Vector3.up * height;
            normals[v] = normals[v + 1] = outward;
            uv[v] = new Vector2(u, 0f);
            uv[v + 1] = new Vector2(u, 1f);

            // Flat caps need vertical normals and circular UVs.
            vertices[v + 2] = vertices[v];
            vertices[v + 3] = vertices[v + 1];
            normals[v + 2] = Vector3.down;
            normals[v + 3] = Vector3.up;
            Vector2 capUV = new Vector2(outward.x + 1f, outward.z + 1f) * 0.5f;
            uv[v + 2] = uv[v + 3] = capUV;
        }

        int index = 0;
        for (int i = 0; i < segments; i++)
        {
            int v = i * 4;
            int next = v + 4;

            // Two triangles make one wall panel.
            triangles[index++] = v;
            triangles[index++] = v + 1;
            triangles[index++] = next;
            triangles[index++] = next;
            triangles[index++] = v + 1;
            triangles[index++] = next + 1;

            // One triangle per cap, with opposite winding.
            triangles[index++] = bottomCenter;
            triangles[index++] = v + 2;
            triangles[index++] = next + 2;
            triangles[index++] = topCenter;
            triangles[index++] = next + 3;
            triangles[index++] = v + 3;
        }

        Mesh mesh = new Mesh();
        mesh.name = "Pedestal cylinder";
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.triangles = triangles;
        return mesh;
    }

    void OnDestroy()
    {
        Destroy(cylinder);
    }
}
