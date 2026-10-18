
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LowPolyTerrainBlend : MonoBehaviour
{
    [Header("Boundary Points (same order on both edges)")]
    public Transform[] grassEdgePoints;
    public Transform[] sandEdgePoints;

    [Header("Colors")]
    public Color grassColor = new Color(0.45f, 0.59f, 0.35f);
    public Color sandColor = new Color(0.85f, 0.75f, 0.54f);

    [Header("Shape")]
    [Range(1, 20)]
    public int subdivisions = 6;

    [Range(0f, 0.15f)]
    public float colorVariation = 0.035f;

    [Header("Material")]
    public Material blendMaterial;

    [ContextMenu("Generate Blend Mesh")]
    public void GenerateBlendMesh()
    {
        if (grassEdgePoints == null ||
            sandEdgePoints == null ||
            grassEdgePoints.Length < 2 ||
            grassEdgePoints.Length != sandEdgePoints.Length)
        {
            Debug.LogError(
                "Both edge arrays must contain the same number " +
                "of at least 2 points.", this);
            return;
        }

        MeshFilter meshFilter = GetComponent<MeshFilter>();
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        mesh.name = "LowPoly Grass Sand Transition";
        mesh.indexFormat = IndexFormat.UInt32;

        List<Vector3> vertices = new List<Vector3>();
        List<Color> colors = new List<Color>();
        List<int> triangles = new List<int>();

        int triangleNumber = 0;

        // Walk along the boundary.
        for (int i = 0; i < grassEdgePoints.Length - 1; i++)
        {
            if (grassEdgePoints[i] == null ||
                grassEdgePoints[i + 1] == null ||
                sandEdgePoints[i] == null ||
                sandEdgePoints[i + 1] == null)
            {
                continue;
            }

            Vector3 g0 = transform.InverseTransformPoint(
                grassEdgePoints[i].position);
            Vector3 g1 = transform.InverseTransformPoint(
                grassEdgePoints[i + 1].position);
            Vector3 s0 = transform.InverseTransformPoint(
                sandEdgePoints[i].position);
            Vector3 s1 = transform.InverseTransformPoint(
                sandEdgePoints[i + 1].position);

            // Divide the strip into smaller bands.
            for (int j = 0; j < subdivisions; j++)
            {
                float t0 = (float)j / subdivisions;
                float t1 = (float)(j + 1) / subdivisions;

                Vector3 a = Vector3.Lerp(g0, s0, t0);
                Vector3 b = Vector3.Lerp(g1, s1, t0);
                Vector3 c = Vector3.Lerp(g0, s0, t1);
                Vector3 d = Vector3.Lerp(g1, s1, t1);

                // Two triangles per quad.
                AddTriangle(a, b, c, t0, t0, t1);
                AddTriangle(b, d, c, t0, t1, t1);
            }
        }

        void AddTriangle(
            Vector3 a, Vector3 b, Vector3 c,
            float ta, float tb, float tc)
        {
            // One color per triangle creates faceted patches.
            float t = (ta + tb + tc) / 3f;

            // Small deterministic variation between triangles.
            float noise = Mathf.Sin(
                (triangleNumber + 1) * 127.1f) *
                colorVariation;

            t = Mathf.Clamp01(t + noise);
            Color color = Color.Lerp(grassColor, sandColor, t);

            int start = vertices.Count;

            // Duplicate vertices so each triangle can have
            // its own flat color.
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);

            colors.Add(color);
            colors.Add(color);
            colors.Add(color);

            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);

            triangleNumber++;
        }

        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Mesh oldMesh = meshFilter.sharedMesh;
        meshFilter.sharedMesh = mesh;

        if (blendMaterial != null)
        {
            meshRenderer.sharedMaterial = blendMaterial;
        }

        meshRenderer.shadowCastingMode = ShadowCastingMode.On;
        meshRenderer.receiveShadows = true;

        Debug.Log(
            "Generated low-poly transition with " +
            triangleNumber + " triangles.", this);
    }
}
