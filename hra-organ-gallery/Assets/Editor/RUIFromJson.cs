using UnityEditor;
using UnityEngine;
using System;
using UnityEngine.Networking;
using System.Text;
using System.Threading.Tasks;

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

        // Debug.Log($"Original Position from JSON: {positionOriginal}");

        // cube.position = positionOriginal;
        cube.localScale = new Vector3(data.x_dimension, data.y_dimension, data.z_dimension) * conversationFactor;
        Debug.Log($"Cube New Position: {cube.position}");


        // Debug.Log($"Organ New Position: {organOriginal.position}");

        CallPlacement();
    }

    async void CallPlacement()
    {
        string response = await SpatialPlacementAPI.PostRuiLocation("heart","https://purl.humanatlas.io/graph/hra-ccf-body#VHBothSexes");
        Debug.Log("API response:\n" + response);

        ApiSpatialPlacementResponse placement =
            ApiSpatialPlacementResponse.FromJson(response);

        Debug.Log("Context: " + placement.context);
        Debug.Log("ID: " + placement.id);
        Debug.Log("Type: " + placement.type);

        Debug.Log("Translation (mm): " +
            placement.x_translation + ", " +
            placement.y_translation + ", " +
            placement.z_translation);

    }
}

public static class SpatialPlacementAPI
{
    private const string ENDPOINT = "https://apps.humanatlas.io/api/v1/get-spatial-placement";

    public static async Task<string> PostRuiLocation(string jsonPathInResources,
        string targetIri = "https://purl.humanatlas.io/graph/hra-ccf-body#VHBothSexes")
    {
        TextAsset file = Resources.Load<TextAsset>(jsonPathInResources);
        if (file == null)
        {
            Debug.LogError("Cannot find Resources/" + jsonPathInResources);
            return null;
        }

        string ruiJson = file.text;

        // Build correct JSON wrapper
        string bodyJson =
            "{"
            + "\"target_iri\":\"" + targetIri + "\","
            + "\"rui_location\":" + ruiJson
            + "}";

        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJson);

        // --- CRITICAL FIXES ---
        UnityWebRequest req = new UnityWebRequest(ENDPOINT);
        req.method = UnityWebRequest.kHttpVerbPOST;       // MUST explicitly set POST
        req.uploadHandler = new UploadHandlerRaw(bodyRaw); // MUST be assigned to enable POST
        req.downloadHandler = new DownloadHandlerBuffer(); // Capture response

        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("Accept", "application/json");

        var async = req.SendWebRequest();
        while (!async.isDone)
            await Task.Yield();

        // If request reaches server, req.result should not be "MethodNotAllowed"
        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("POST Error: " + req.error);
            Debug.LogError("Response: " + req.downloadHandler.text);
            return null;
        }

        return req.downloadHandler.text;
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

[Serializable]
public class ApiSpatialPlacementResponse
{
    // Because JsonUtility does not allow @ in variable names,
    // we map them manually via helper fields and post-processing.

    public string context;   // maps "@context"
    public string id;        // maps "@id"
    public string type;      // maps "@type"

    public string source;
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

    // Convert raw JSON before feeding into JsonUtility
    public static ApiSpatialPlacementResponse FromJson(string json)
    {
        // Replace problematic @ keys with valid C# identifiers
        json = json.Replace("\"@context\"", "\"context\"")
                   .Replace("\"@id\"", "\"id\"")
                   .Replace("\"@type\"", "\"type\"");

        return JsonUtility.FromJson<ApiSpatialPlacementResponse>(json);
    }
}
