using UnityEditor;
using UnityEngine;
using System;

// -----------------------------------------------------
// Editor Window
// -----------------------------------------------------

public class RUIFromJson : EditorWindow
{
    private TextAsset jsonFile;
    private string status = "Waiting for JSON file...";
    private GameObject tissueBlockPrefab;
    [SerializeField] private Transform organOriginal;

    [SerializeField] private string pathToTissueBlockPrefab = "Assets/Prefabs/pre_TissueBlock.prefab";

    private SpatialEntity loadedData;
    private Transform cube;
    private float conversationFactor = 0.001f; // from mm (RUI JSON) to m (Unity)

    [MenuItem("Tools/RUI From JSON")]
    public static void ShowWindow()
    {
        GetWindow<RUIFromJson>("RUIFromJson");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space();

        jsonFile = (TextAsset)EditorGUILayout.ObjectField("JSON File", jsonFile, typeof(TextAsset), false);

        EditorGUILayout.Space();

        pathToTissueBlockPrefab = EditorGUILayout.TextField("Path to Tissue Block Prefab    ", pathToTissueBlockPrefab);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Tissue Block Prefab:", tissueBlockPrefab != null ? tissueBlockPrefab.name : "None");
        if (GUILayout.Button("Load Tissue Block Prefab", GUILayout.Height(25)))
        {
            tissueBlockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(pathToTissueBlockPrefab);
            if (tissueBlockPrefab == null)
            {
                status = "Failed to load Tissue Block Prefab.";
            }
            else
            {
                status = $"Loaded Tissue Block Prefab: {tissueBlockPrefab.name}";
            }
        }

        cube = (Transform)EditorGUILayout.ObjectField("Cube Transform", cube, typeof(Transform), true);

        EditorGUILayout.Space();

        GUI.enabled = jsonFile != null;
        if (GUILayout.Button("Load & Parse JSON", GUILayout.Height(30)))
        {
            LoadAndParseJSON();
        }
        GUI.enabled = true;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Status:", status);
    }

    // -----------------------------------------------------
    // JSON Load + Manual Mapping of @keys
    // -----------------------------------------------------

    private void LoadAndParseJSON()
    {
        if (jsonFile == null)
        {
            status = "No file selected.";
            return;
        }

        try
        {
            string raw = jsonFile.text;

            // Replace @context, @id, @type for Unity-friendly fields
            string processed = raw
                .Replace("\"@context\"", "\"context\"")
                .Replace("\"@id\"", "\"id\"")
                .Replace("\"@type\"", "\"type\"");

            loadedData = JsonUtility.FromJson<SpatialEntity>(processed);

            if (loadedData == null)
            {
                status = "Failed to parse JSON.";
                return;
            }

            status = $"Loaded and parsed JSON ({jsonFile.name})";

            HandleLoadedData(loadedData);
        }
        catch (Exception ex)
        {
            status = "Error: " + ex.Message;
        }
    }

    // -----------------------------------------------------
    // Callback after successful parse
    // -----------------------------------------------------

    private void HandleLoadedData(SpatialEntity data)
    {
        Debug.Log("✔ JSON Parsed Successfully!");
        Debug.Log(JsonUtility.ToJson(data, true));

        Vector3 positionOriginal = new Vector3(data.placement.x_translation, data.placement.y_translation, data.placement.z_translation) * conversationFactor;
        Debug.Log($"Original Position from JSON: {positionOriginal}");

        cube.position = positionOriginal;
        cube.localScale = new Vector3(data.x_dimension, data.y_dimension, data.z_dimension) * conversationFactor;
        Debug.Log($"Cube New Position: {cube.position}");

        
        Debug.Log($"Organ New Position: {organOriginal.position}");
    }
}

// -----------------------------------------------------
// Data Classes (Serializable for Unity JsonUtility)
// -----------------------------------------------------

[Serializable]
public class SpatialEntity
{
    public string context;      // maps @context
    public string id;           // maps @id
    public string type;         // maps @type

    public string creator;
    public string creator_first_name;
    public string creator_last_name;
    public string creator_email;
    public string creator_orcid;
    public string creation_date;

    public string[] ccf_annotations;

    public float x_dimension;
    public float y_dimension;
    public float z_dimension;
    public string dimension_units;

    public string publication_doi;

    public SpatialPlacement placement;
}

[Serializable]
public class SpatialPlacement
{
    public string context;  // maps @context
    public string id;       // maps @id
    public string type;     // maps @type

    public string target;
    public string placement_date;

    public float x_scaling;
    public float y_scaling;
    public float z_scaling;
    public string scaling_units;

    public float x_rotation;
    public float y_rotation;
    public float z_rotation;
    public string rotation_order;
    public string rotation_units;

    public float x_translation;
    public float y_translation;
    public float z_translation;
    public string translation_units;
}