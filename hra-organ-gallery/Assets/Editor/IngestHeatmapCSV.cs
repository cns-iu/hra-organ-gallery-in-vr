using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class IngestHeatmapCSV : EditorWindow
    {
        private TextAsset csvFile;
        private bool hasHeader = true;
        private string[] headers = new string[0];
        private int idColumnIndex = -1;
        private int valueColumnIndex = -1;
        private string saveAs = "HeatmapData";
        private string description = "Ingest any CSV by selecting which columns represent 'ID' and 'Value'.";

        [MenuItem("Tools/8. Visualize Heatmap Data/1. Ingest Heatmap CSV")]
        private static void ShowWindow()
        {
            var window = GetWindow<IngestHeatmapCSV>();
            window.titleContent = new GUIContent("Ingest Heatmap CSV");
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Import Heatmap CSV", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(description, EditorStyles.wordWrappedLabel);
            EditorGUILayout.Space();

            csvFile = (TextAsset)EditorGUILayout.ObjectField("CSV File", csvFile, typeof(TextAsset), false);
            hasHeader = EditorGUILayout.Toggle("First Row is Header", hasHeader);
            saveAs = EditorGUILayout.TextField("Save As", saveAs);

            if (csvFile != null && headers.Length == 0)
            {
                TryReadHeaders();
            }

            if (headers.Length > 0)
            {
                idColumnIndex = EditorGUILayout.Popup("ID Column", idColumnIndex, headers);
                valueColumnIndex = EditorGUILayout.Popup("Value Column", valueColumnIndex, headers);
            }

            EditorGUILayout.Space();

            GUI.enabled = csvFile != null && idColumnIndex >= 0 && valueColumnIndex >= 0;

            if (GUILayout.Button("Transform to ScriptableObject"))
            {
                ImportCsv();
            }

            GUI.enabled = true;
        }

        private void TryReadHeaders()
        {
            string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return;

            string[] firstLine = lines[0].Split(',');
            if (firstLine.Length > 0)
            {
                headers = firstLine;
                // try to auto-select ID column
                int idx = System.Array.FindIndex(headers, h => h.ToLower().Contains("id"));
                idColumnIndex = idx >= 0 ? idx : 0;
                valueColumnIndex = 0; // default to first column, you can override
            }
        }

        private void ImportCsv()
        {
            if (csvFile == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a CSV file.", "OK");
                return;
            }

            string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length <= (hasHeader ? 1 : 0))
            {
                EditorUtility.DisplayDialog("Error", "CSV file is empty or invalid.", "OK");
                return;
            }

            var dataAsset = ScriptableObject.CreateInstance<HeatmapData>();
            dataAsset.rows = new List<HeatmapData.Row>();

            int startLine = hasHeader ? 1 : 0;
            for (int i = startLine; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] cols = line.Split(',');

                if (cols.Length <= Mathf.Max(idColumnIndex, valueColumnIndex)) continue;

                string idStr = cols[idColumnIndex].Trim();
                string valueStr = cols[valueColumnIndex].Trim();

                if (int.TryParse(idStr, out int id) &&
                    float.TryParse(valueStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                {
                    dataAsset.rows.Add(new HeatmapData.Row { id = id, value = value });
                }
            }

            string savePath = EditorUtility.SaveFilePanelInProject(
                "Save HeatmapData Asset",
                saveAs,
                "asset",
                "Choose save location for the HeatmapData asset");

            if (string.IsNullOrEmpty(savePath))
                return;

            AssetDatabase.CreateAsset(dataAsset, savePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "Heatmap Importer",
                $"Imported {dataAsset.rows.Count} rows from {csvFile.name}.\nSaved as:\n{savePath}",
                "OK");
        }
    }
}
