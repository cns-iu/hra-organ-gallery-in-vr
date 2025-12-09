using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using HRAOrganGallery;

public class CellTypeColorCSVImporter : EditorWindow
{
    private TextAsset csvFile;
    private string fileName = "ADD_NAME_HERE";
    private string savePath = "Assets/Resources/ColorSchemes/HRApop/";

    [MenuItem("Tools/Import Cell Type Color CSV")]
    public static void ShowWindow()
    {
        GetWindow<CellTypeColorCSVImporter>("Import Cell Colors");
    }

    private void OnGUI()
    {
        GUILayout.Label("CSV → ScriptableObject Importer", EditorStyles.boldLabel);

        csvFile = (TextAsset)EditorGUILayout.ObjectField("CSV File", csvFile, typeof(TextAsset), false);

        GUILayout.Space(10);
        fileName = EditorGUILayout.TextField("ADD_NAME_HERE", fileName);
        savePath = EditorGUILayout.TextField("Save To", savePath);

        GUILayout.Space(20);

        if (GUILayout.Button("Import CSV and Create SO", GUILayout.Height(30)))
        {
            if (csvFile == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a CSV file.", "OK");
                return;
            }

            ImportCSV();
        }
    }

    private void ImportCSV()
    {
        string[] lines = csvFile.text.Split('\n');

        List<CellTypeColorPair> list = new List<CellTypeColorPair>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split(',');

            if (parts.Length < 2)
            {
                Debug.LogWarning($"Invalid line in CSV: {line}");
                continue;
            }

            string cellType = parts[0].Trim();
            string hex = parts[1].Trim();

            if (!ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                Debug.LogWarning($"Could not parse color hex: {hex}");
                continue;
            }

            list.Add(new CellTypeColorPair(cellType, color));
        }

        // Create or overwrite the ScriptableObject
        SOCellTypeColorMap map = ScriptableObject.CreateInstance<SOCellTypeColorMap>();
        map.values = list;

        // Ensure folder exists
        string directory = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        AssetDatabase.CreateAsset(map, savePath + fileName + ".asset");
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Success", $"Imported {list.Count} entries into ScriptableObject.", "OK");
        EditorGUIUtility.PingObject(map);
    }
}
