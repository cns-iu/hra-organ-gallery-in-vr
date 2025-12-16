using UnityEditor;
using UnityEngine;
using System;
using UnityEngine.Networking;
using System.Text;
using System.Threading.Tasks;
using Assets.Scripts.Shared;
using HRAOrganGallery;
using System.Linq;

// -----------------------------------------------------
// Editor Window
// -----------------------------------------------------

public class RUIFromJson : EditorWindow
{
    private TextAsset jsonFile;
    [SerializeField] private SONodeArrayFromAPI sceneAsset;
    private string status = "Waiting for JSON file...";
    private GameObject tissueBlockPrefab;
    [SerializeField] private Transform organOriginal;

    [SerializeField] private string pathToTissueBlockPrefab = "Assets/Prefabs/pre_TissueBlock.prefab";

    private SpatialEntity loadedData;
    private Transform cube;
    private float conversionFactor = 0.001f; // from mm (RUI JSON) to m (Unity)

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
        pathToTissueBlockPrefab = EditorGUILayout.TextField("Path to Tissue Block Prefab", pathToTissueBlockPrefab);

        EditorGUILayout.Space();

        sceneAsset = (SONodeArrayFromAPI)EditorGUILayout.ObjectField("Scene Asset", sceneAsset, typeof(SONodeArrayFromAPI), false);

        EditorGUILayout.Space();

        organOriginal = (Transform)EditorGUILayout.ObjectField("Organ Original", organOriginal, typeof(Transform), true);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Tissue Block Prefab:", tissueBlockPrefab != null ? tissueBlockPrefab.name : "None");
        if (GUILayout.Button("Load Tissue Block Prefab", GUILayout.Height(25)))
        {
            tissueBlockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(pathToTissueBlockPrefab);
            status = tissueBlockPrefab ? $"Loaded Tissue Block Prefab: {tissueBlockPrefab.name}" : "Failed to load Tissue Block Prefab.";
        }

        cube = (Transform)EditorGUILayout.ObjectField("Cube Transform", cube, typeof(Transform), true);

        EditorGUILayout.Space();

        GUI.enabled = jsonFile != null;
        if (GUILayout.Button("Load & Parse JSON", GUILayout.Height(30)))
        {
            LoadAndParseJSON();
            Utils.PlaceOrgan(organOriginal.gameObject, FindCorrectNode());
        }

        GUI.enabled = true;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Status:", status);


    }

    // -----------------------------------------------------
    // JSON Load + Mapping
    // -----------------------------------------------------

    private Node FindCorrectNode()
    {
        Node node = new Node();

        try
        {
            node = sceneAsset.nodes.ToList().First(
            //catches case when using low-LOD models
            n =>
            {
                return n.scenegraph.Split("/")[n.scenegraph.Split("/").Length - 1].Replace(".glb", string.Empty).ToLower() == organOriginal.name.ToLower();
            }
            );

            // current.AddComponent<OrganData>().Init(node);
        }
        catch (Exception)
        {
            Debug.Log($"could not find data for {organOriginal}");
        }
        Debug.Log($"Found node for {node.scenegraphNode}.");

        return node;
    }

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
    // After JSON parsed
    // -----------------------------------------------------

    private void HandleLoadedData(SpatialEntity data)
    {
        Debug.Log("✔ JSON Parsed Successfully!");
        Debug.Log(JsonUtility.ToJson(data, true));

        // Set cube scale from RUI dimensions (mm → meters)
        if (cube != null)
        {
            cube.localScale = new Vector3(data.x_dimension, data.y_dimension, data.z_dimension) * conversionFactor;
            Debug.Log($"Cube scaled to: {cube.localScale}");
        }

        CallPlacement(data);
    }

    // -----------------------------------------------------
    // API call + place tissue block
    // -----------------------------------------------------

    async void CallPlacement(SpatialEntity data)
    {
        string response = await SpatialPlacementAPI.PostRuiLocation("heart");
        if (response == null)
        {
            Debug.LogError("API did not return a valid response.");
            return;
        }

        Debug.Log("API response:\n" + response);

        ApiSpatialPlacementResponse placement = ApiSpatialPlacementResponse.FromJson(response);

        Debug.Log("Translation Meters: " + placement.TranslationMeters);
        Debug.Log("Rotation Quaternion: " + placement.RotationQuaternion);

        // Apply transform to cube
        GameObject block = GameObject.Instantiate(
                   tissueBlockPrefab,
                   Vector3.zero,
                   Quaternion.identity
                   );

        block.transform.localScale = new Vector3(data.x_dimension, data.y_dimension, data.z_dimension) * conversionFactor;

        Matrix4x4 matrix = Matrix4x4.TRS(
                placement.TranslationMeters,
                placement.RotationQuaternion,
                block.transform.localScale
                );

        //apply transformMatrix from scene asset
        Matrix4x4 adjusted = Utils.ReflectZ() * matrix;
        // block.transform.localScale = adjusted.lossyScale * 2f;
        // Matrix4x4 reflected = ReflectZ() * MatrixExtensions.BuildMatrix(current.transformMatrix);

        block.transform.SetPositionAndRotation(adjusted.GetPosition(), adjusted.rotation);
        block.transform.localScale = adjusted.lossyScale;
        // createdBlocks.Add(block.transform);
        // block.AddComponent<TissueBlockData>().Init(nodeArray.nodes[i], nodeArray.nodes[0].reference_organ); //add ref organ name also
        // block.transform.parent = organ;


        // if (cube != null)
        // {
        //     cube.localPosition = placement.TranslationMeters;
        //     cube.localRotation = placement.RotationQuaternion;

        //     Debug.Log("✔ Applied API placement to cube");
        // }
    }
}

// -----------------------------------------------------
// API POST CALL
// -----------------------------------------------------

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

        string bodyJson =
            "{"
            + "\"target_iri\":\"" + targetIri + "\","
            + "\"rui_location\":" + ruiJson
            + "}";

        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJson);

        UnityWebRequest req = new UnityWebRequest(ENDPOINT);
        req.method = UnityWebRequest.kHttpVerbPOST;
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.chunkedTransfer = false; // CRITICAL for AWS CloudFront

        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("Accept", "application/json");

        var async = req.SendWebRequest();
        while (!async.isDone)
            await Task.Yield();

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
// Data Classes (SpatialEntity)
// -----------------------------------------------------



[Serializable]
public class SpatialEntity
{
    public string context;
    public string id;
    public string type;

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
    public string context;
    public string id;
    public string type;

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

// -----------------------------------------------------
// API SpatialPlacementResponse (with meters conversion)
// -----------------------------------------------------

[Serializable]
public class ApiSpatialPlacementResponse
{
    public string context;
    public string id;
    public string type;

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

    public float x_translation; // mm
    public float y_translation; // mm
    public float z_translation; // mm
    public string translation_units;

    private const float MM_TO_M = 1f / 1000f;

    // Convert mm → meters
    public Vector3 TranslationMeters =>
        new Vector3(x_translation * MM_TO_M,
                    y_translation * MM_TO_M,
                    z_translation * MM_TO_M);

    public Quaternion RotationQuaternion
    {
        get
        {
            float rx = x_rotation;
            float ry = y_rotation;
            float rz = z_rotation;

            // Quaternion qx = Quaternion.AngleAxis(rx, Vector3.right);
            // Quaternion qy = Quaternion.AngleAxis(ry, Vector3.up);
            // Quaternion qz = Quaternion.AngleAxis(rz, Vector3.forward);

            // // CCF "XYZ" intrinsic rotation → q = qz * qy * qx
            // return qx * qy * qz;

            return Quaternion.Euler(rx, ry, rz);
        }
    }

    // Load JSON and fix @keys
    public static ApiSpatialPlacementResponse FromJson(string json)
    {
        json = json.Replace("\"@context\"", "\"context\"")
                   .Replace("\"@id\"", "\"id\"")
                   .Replace("\"@type\"", "\"type\"");
        return JsonUtility.FromJson<ApiSpatialPlacementResponse>(json);
    }
}
