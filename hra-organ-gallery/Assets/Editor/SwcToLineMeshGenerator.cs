using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Globalization;

public class SwcToLineMeshGenerator : EditorWindow
{
    private TextAsset swcFile;

    // Filtering (start at 0, tune later)
    private float minRadius = 0.0f;
    private float minDistance = 0.0f;

    // Kidney FINAL size in Unity (after 0.03 scale applied)
    private Vector3 kidneyTargetSize = new Vector3(0.2349f, 0.1866f, 0.354f);

    // Scaling mode
    private bool useAverageScale = false; // toggle for tighter fit

    [MenuItem("Tools/SWC → Line Mesh")]
    public static void ShowWindow()
    {
        GetWindow<SwcToLineMeshGenerator>("SWC Converter");
    }

    void OnGUI()
    {
        GUILayout.Label("SWC → Line Mesh Generator (Auto Scale + Centered)", EditorStyles.boldLabel);

        swcFile = (TextAsset)EditorGUILayout.ObjectField(
            "SWC File",
            swcFile,
            typeof(TextAsset),
            false
        );

        GUILayout.Space(5);

        minRadius = EditorGUILayout.FloatField("Min Radius", minRadius);
        minDistance = EditorGUILayout.FloatField("Min Distance", minDistance);

        GUILayout.Space(5);

        kidneyTargetSize = EditorGUILayout.Vector3Field("Kidney Target Size (meters)", kidneyTargetSize);
        useAverageScale = EditorGUILayout.Toggle("Use Average Scale (tighter fit)", useAverageScale);

        GUILayout.Space(10);

        if (GUILayout.Button("Generate Mesh"))
        {
            GenerateMesh();
        }
    }

    class Node
    {
        public int id;
        public int parentId;
        public Vector3 position;
        public float radius;
    }

    void GenerateMesh()
    {
        if (swcFile == null)
        {
            Debug.LogError("Assign an SWC file first.");
            return;
        }

        var nodes = new Dictionary<int, Node>();
        var lines = swcFile.text.Split('\n');

        Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        int skippedLines = 0;

        // --- Parse SWC ---
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            var parts = line.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 7)
            {
                skippedLines++;
                continue;
            }

            try
            {
                int id = int.Parse(parts[0]);

                float x = float.Parse(parts[2], CultureInfo.InvariantCulture);
                float y = float.Parse(parts[3], CultureInfo.InvariantCulture);
                float z = float.Parse(parts[4], CultureInfo.InvariantCulture);
                float radius = float.Parse(parts[5], CultureInfo.InvariantCulture);

                int parent = int.Parse(parts[6]);

                Vector3 rawPos = new Vector3(x, y, z);

                // Track bounds
                min = Vector3.Min(min, rawPos);
                max = Vector3.Max(max, rawPos);

                if (radius < minRadius)
                    continue;

                nodes[id] = new Node
                {
                    id = id,
                    parentId = parent,
                    position = rawPos,
                    radius = radius
                };
            }
            catch
            {
                skippedLines++;
                continue;
            }
        }

        Debug.Log($"Parsed nodes: {nodes.Count}");
        Debug.Log($"Skipped lines: {skippedLines}");

        if (nodes.Count == 0)
        {
            Debug.LogError("No valid SWC nodes parsed.");
            return;
        }

        // --- Compute bounds & scale ---
        Vector3 swcSize = max - min;
        Vector3 center = (min + max) * 0.5f;

        Debug.Log($"SWC bounds size: {swcSize}");

        float scaleX = kidneyTargetSize.x / swcSize.x;
        float scaleY = kidneyTargetSize.y / swcSize.y;
        float scaleZ = kidneyTargetSize.z / swcSize.z;

        float scaleFactor;

        if (useAverageScale)
        {
            scaleFactor = (scaleX + scaleY + scaleZ) / 3f;
        }
        else
        {
            scaleFactor = Mathf.Min(scaleX, Mathf.Min(scaleY, scaleZ));
        }

        Debug.Log($"Scale factor: {scaleFactor}");

        // --- Build mesh ---
        List<Vector3> vertices = new List<Vector3>();
        List<int> indices = new List<int>();

        int index = 0;
        int skippedConnections = 0;

        foreach (var node in nodes.Values)
        {
            if (node.parentId == -1 || !nodes.ContainsKey(node.parentId))
            {
                skippedConnections++;
                continue;
            }

            var parent = nodes[node.parentId];

            Vector3 p0 = (parent.position - center) * scaleFactor;
            Vector3 p1 = (node.position - center) * scaleFactor;

            if (Vector3.Distance(p0, p1) < minDistance)
            {
                skippedConnections++;
                continue;
            }

            vertices.Add(p0);
            vertices.Add(p1);

            indices.Add(index++);
            indices.Add(index++);
        }

        Debug.Log($"Vertices: {vertices.Count}");
        Debug.Log($"Line segments: {vertices.Count / 2}");
        Debug.Log($"Skipped connections: {skippedConnections}");

        if (vertices.Count == 0)
        {
            Debug.LogError("Mesh generation produced 0 vertices.");
            return;
        }

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        mesh.SetVertices(vertices);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();

        string path = EditorUtility.SaveFilePanelInProject(
            "Save Line Mesh",
            "SWC_LineMesh",
            "asset",
            "Choose location"
        );

        if (!string.IsNullOrEmpty(path))
        {
            AssetDatabase.CreateAsset(mesh, path);
            AssetDatabase.SaveAssets();
            Debug.Log("Mesh saved at: " + path);
        }
    }
}