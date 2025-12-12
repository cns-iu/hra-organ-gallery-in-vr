using System.Collections.Generic;
using System.IO;
using System.Net;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using Assets.Scripts.Shared;
using System.Linq;

/// <summary>
/// A class to make a call to the HRA 3D Cell Generation API with a cell summary
/// </summary>
public class Generate3DCells : EditorWindow
{
    private SOHraApiAsCellSummaries _summaries;

    private CellTypeAnnotationTool
        _cellTypeAnnotationTool = CellTypeAnnotationTool.Azimuth;

    private string
        _apiUrl = "https://apps.humanatlas.io/api/v1/mesh-3d-cell-population";

    private string _sex = "Female";

    // private string _organ = "Left kidney";

    private string _response = "";

    private string
        _file =
            "https://cdn.humanatlas.io/digital-objects/ref-organ/heart-female/v1.3/assets/3d-vh-f-heart.glb";

    private string _fileSubpath = "VH_F_interventricular_septum";

    private int _maxCells = 6000;

    private string _saveFolder = "Assets/Resources";

    private string _saveFileNameBase = $"3d_cell_positions";

    private string
        description =
            "Use this window to (1) take a ScriptableObject with the AS-CT HRApop (serialized from downloaded CSV)" +
            ", (2) adjust parameters (tool, sex, organ, AS), then (3) call the hra-3d-cell-generation-api to" +
            "get 3D cells positions. These are then saved to the SAVE FOLDER and the SAVE FILE NAME.";

    private Dictionary<string, string>
        _lookup =
            new Dictionary<string, string>()
            {
                //kidney
                {
                    "https://cdn.humanatlas.io/digital-objects/ref-organ/kidney-male-left/v1.3/assets/3d-vh-m-kidney-l.glb",
                    "Left kidney"
                },
                { "VH_M_outer_cortex_of_kidney_L", "outer cortex of kidney" },
                { "VH_M_renal_pyramid_L_a", "renal pyramid" },
                { "VH_M_renal_papilla_L_a", "renal papilla"},

                //heart
                { "https://cdn.humanatlas.io/digital-objects/ref-organ/heart-female/v1.3/assets/3d-vh-f-heart.glb", "heart"},
                {"VH_F_interventricular_septum","interventricular septum" },
                {"VH_F_left_cardiac_atrium", "left cardiac atrium" },
                { "VH_F_right_cardiac_atrium", "right cardiac atrium" },
                { "VH_F_left_ventricle", "heart left ventricle" },
                { "VH_F_right_ventricle", "heart right ventricle" },
                { "VH_F_papillary_muscle_of_heart_posmed","Posteromedial head of posterior papillary muscle of left ventricle"}
            };

    [
        MenuItem(
            "Tools/Call HRA 3D Cell Generation API")
    ]
    public static void ShowWindow()
    {
        GetWindow<Generate3DCells>("Call 3D Cell Generation API");
    }

    private void OnGUI()
    {
        // Display the description with word wrapping
        EditorGUILayout.HelpBox(description, MessageType.Info);

        GUILayout.Label("URL", EditorStyles.boldLabel);
        _apiUrl = EditorGUILayout.TextField("API URL", _apiUrl);

        GUILayout.Label("Input", EditorStyles.boldLabel);

        // Display the ScriptableObject field
        _summaries =
            (SOHraApiAsCellSummaries)
            EditorGUILayout
                .ObjectField("Cell Summary",
                _summaries,
                typeof(SOHraApiAsCellSummaries),
                false);

        GUILayout.Label("Filters", EditorStyles.boldLabel);
        _cellTypeAnnotationTool =
            (CellTypeAnnotationTool)
            EditorGUILayout
                .EnumPopup("Cell Type Annotation Tool",
                CellTypeAnnotationTool.Azimuth);
        _sex = EditorGUILayout.TextField("Sex (must be upper case)", _sex);

        GUILayout.Label("Parameters", EditorStyles.boldLabel);
        _file = EditorGUILayout.TextField("File Name", _file);
        _fileSubpath = EditorGUILayout.TextField("File Node", _fileSubpath);

        //not super elegant and safe yet --needs fix
        _maxCells =
            int
                .Parse(EditorGUILayout
                    .TextField("Max. Number of Cells", _maxCells.ToString()));

        if (GUILayout.Button("Call API"))
        {
            CallApi(_summaries);
        }

        GUILayout.Label("Response", EditorStyles.boldLabel);
        // _response = EditorGUILayout.TextField("", _response);
        // EditorGUILayout.HelpBox(_response, MessageType.None);

        // Get first 5 lines
        string preview = string.Join('\n', _response.Split('\n').ToList().Take(5));

        // Draw HelpBox
        EditorGUILayout.HelpBox(preview, MessageType.Info);

        GUILayout.Label("Save Data", EditorStyles.boldLabel);
        _saveFolder = EditorGUILayout.TextField("Save to Folder", _saveFolder);
        _saveFileNameBase = EditorGUILayout.TextField("File Name Base", _saveFileNameBase);

        if (GUILayout.Button("Save to CSV"))
        {
            SaveToCsv(_response);
        }
    }

    private void SaveToCsv(string response)
    {
        string savePath = $"{_saveFolder}/{_saveFileNameBase}_{_sex}_{Path.GetFileNameWithoutExtension(_file)}_{_fileSubpath}_{_cellTypeAnnotationTool}.csv";
        File.WriteAllText(savePath, response);
        AssetDatabase.Refresh();
        Debug
            .Log("CSV downloaded and saved to: " + savePath);
    }

    private void CallApi(SOHraApiAsCellSummaries summary)
    {
        //get distribution from Scriptable Object from HRA API
        Dictionary<string, float> distribution = GetDistribution(summary);

        //formulate the request with the distribution and user input: file, file subpath (scene node for anatomical structure), and max. number of cells
        string json =
            FormulateRequest(_file, _fileSubpath, _maxCells, distribution);

        Debug.Log(json);

        // make the POST request
        using (WebClient client = new WebClient())
        {
            try
            {
                UnityWebRequest request = new UnityWebRequest(_apiUrl, "POST");
                client.Headers.Add("User-Agent", "UnityEditor");
                client.Headers[HttpRequestHeader.ContentType] =
                    "application/json";
                _response = client.UploadString(_apiUrl, "POST", json);
            }
            catch (WebException webEx)
            {
                var response = (HttpWebResponse)webEx.Response;
                if (response != null)
                {
                    Debug.LogError("HTTP Status Code: " + response.StatusCode);
                    using (
                        var reader =
                            new StreamReader(response.GetResponseStream())
                    )
                    {
                        Debug.LogError("Response: " + reader.ReadToEnd());
                    }
                }
                else
                {
                    Debug.LogError("Failed to download CSV: " + webEx.Message);
                }
            }
            catch (IOException ioEx)
            {
                Debug.LogError("Failed to save CSV: " + ioEx.Message);
            }
        }
    }

    private string FormulateRequest(
        string file,
        string fileSubpath,
        int maxNodes,
        Dictionary<string, float> distribution
    )
    {
        foreach (var key in distribution)
        {
            // Debug.Log (key.GetType());
        }

        // Create the JSON object
        var postData =
            new
            {
                file = file,
                file_subpath = fileSubpath,
                num_nodes = maxNodes,
                node_distribution = distribution
            };

        string json = JsonConvert.SerializeObject(postData);

        return json;
    }

    private Dictionary<string, float>
    GetDistribution(SOHraApiAsCellSummaries summary)
    {
        Dictionary<string, float> result = new Dictionary<string, float>();
        _summaries
            .rows
            .ForEach(r =>
            {
                bool matchesSex = r.sex == _sex;
                bool matchesTool =
                    r.tool.ToLower() ==
                    _cellTypeAnnotationTool.ToString().ToLower();
                bool matchesOrgan = r.organ == _lookup[_file];
                bool matchesAnatomicalStructure =
                    r.asLabel == _lookup[_fileSubpath];

                if (
                    matchesSex &&
                    matchesTool &&
                    matchesOrgan &&
                    matchesAnatomicalStructure
                )
                {
                    result.Add(r.cellLabel, r.cellPercentage);
                }
            });
        Debug.Log(result.Count + " cell types found for the given filters.");
        return result;
    }
}
