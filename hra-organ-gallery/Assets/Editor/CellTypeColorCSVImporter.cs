using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace HRAOrganGallery
{
    /// <summary>
    /// Simple tool to convert TXT files to ScriptableObjects.
    /// Handles both single files and batch folder processing.
    /// </summary>
    public class CellTypeColorImporter : EditorWindow
    {
        private string inputPath = "Assets/Resources/ColorSchemesTXT/HRApop";
        private string savePath = "Assets/Resources/ColorSchemesProcessed/HRApop";

        [MenuItem("Tools/Import Cell Type Colors")]
        public static void ShowWindow()
        {
            GetWindow<CellTypeColorImporter>("Import Cell Colors");
        }

        private void OnGUI()
        {
            GUILayout.Label("Cell Type Color Importer", EditorStyles.boldLabel);

            GUILayout.Space(10);

            EditorGUILayout.LabelField("Path to TXT File/Folder:");
            inputPath = EditorGUILayout.TextField(inputPath);

            GUILayout.Space(5);

            EditorGUILayout.LabelField("Save To:");
            savePath = EditorGUILayout.TextField(savePath);

            GUILayout.Space(20);

            if (GUILayout.Button("Convert to ScriptableObject", GUILayout.Height(40)))
            {
                Convert();
            }
        }

        private void Convert()
        {
            if (string.IsNullOrEmpty(inputPath))
            {
                Debug.LogError("Please enter a path.");
                return;
            }

            // Ensure output directory exists
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
                AssetDatabase.Refresh();
            }

            // Check if it's a file or folder
            if (File.Exists(inputPath) && inputPath.EndsWith(".txt"))
            {
                ProcessTxtFile(inputPath);
            }
            else if (Directory.Exists(inputPath))
            {
                string[] txtFiles = Directory.GetFiles(inputPath, "*.txt");
                foreach (string file in txtFiles)
                {
                    ProcessTxtFile(file);
                }
            }
            else
            {
                Debug.LogError("Invalid path. Must be a .txt file or folder containing .txt files.");
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Conversion complete!");
        }

        private void ProcessTxtFile(string txtFilePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(txtFilePath);
            string[] parts = fileName.Split('_');

            if (parts.Length < 2)
            {
                Debug.LogWarning($"Skipping {fileName} - invalid format. Expected: organ_sex.txt");
                return;
            }

            // Extract sex (last part) and organ name
            string sex = parts[parts.Length - 1];
            List<string> organParts = new List<string>();
            for (int i = 0; i < parts.Length - 1; i++)
            {
                organParts.Add(parts[i]);
            }
            string organName = string.Join("_", organParts);

            string soName = $"{organName}_{sex}";
            string outputPath = Path.Combine(savePath, soName + ".asset");

            // Parse TXT file
            string[] lines = File.ReadAllLines(txtFilePath);
            List<CellTypeColorPair> cellTypeColorMappings = new List<CellTypeColorPair>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("CellType"))
                    continue;

                int lastCommaIndex = line.LastIndexOf(',');
                if (lastCommaIndex == -1)
                    continue;

                string cellType = line.Substring(0, lastCommaIndex).Trim();
                string hexColor = line.Substring(lastCommaIndex + 1).Trim();

                if (ColorUtility.TryParseHtmlString(hexColor, out Color color))
                {
                    cellTypeColorMappings.Add(new CellTypeColorPair(cellType, color));
                }
            }

            if (cellTypeColorMappings.Count == 0)
            {
                Debug.LogWarning($"No valid data in {fileName}");
                return;
            }

            // Create or update ScriptableObject
            SOCellTypeColorMap colorScheme = AssetDatabase.LoadAssetAtPath<SOCellTypeColorMap>(outputPath);

            if (colorScheme == null)
            {
                colorScheme = ScriptableObject.CreateInstance<SOCellTypeColorMap>();
                AssetDatabase.CreateAsset(colorScheme, outputPath);
            }

            colorScheme.values = cellTypeColorMappings;
            EditorUtility.SetDirty(colorScheme);
        }
    }
}
