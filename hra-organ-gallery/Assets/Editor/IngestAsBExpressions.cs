using System.Globalization;
using System.IO;
using CsvHelper;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class IngestAsBExpressions : EditorWindow
    {
        private static string csvPath = "Assets/Resources/as_b_mean.csv";
        private static string saveLocation = "Assets/Resources";
        private static string assetName = "AsBMeanExpressions";

        private string[] headers = new string[0];

        [MenuItem("Tools/Mean B Expression by AS/Ingest Mean B Expression")]
        public static void ShowWindow()
        {
            GetWindow<IngestAsBExpressions>("Ingest Mean B Expression Values by AS");
        }

        private void OnGUI()
        {
            //instructions
            GUIStyle wordWrapStyle = new GUIStyle(EditorStyles.label);
            wordWrapStyle.wordWrap = true;
            EditorGUILayout.HelpBox("Select a CSV file with mean B expression values by anatomical structure. Expected columns: as_id, as_label, gene_id, gene_label, ensembl_id, mean_expr. The rows are stored in a SOAsBMeanExpressions asset.", MessageType.Info);

            GUILayout.Label("1. Select CSV", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            string newPath = EditorGUILayout.TextField("CSV Path", csvPath);
            if (GUILayout.Button("Browse", GUILayout.Width(70)))
            {
                string picked = EditorUtility.OpenFilePanel("Select CSV", string.IsNullOrEmpty(csvPath) ? Application.dataPath : Path.GetDirectoryName(csvPath), "csv");
                if (!string.IsNullOrEmpty(picked)) newPath = picked;
            }
            EditorGUILayout.EndHorizontal();

            if (newPath != csvPath)
            {
                csvPath = newPath;
                headers = new string[0];
            }

            bool fileExists = File.Exists(csvPath);
            if (!string.IsNullOrEmpty(csvPath) && !fileExists)
            {
                EditorGUILayout.HelpBox("File not found.", MessageType.Warning);
            }
            else if (fileExists && headers.Length == 0)
            {
                headers = ReadHeaders(csvPath);
            }

            if (headers.Length > 0)
            {
                EditorGUILayout.LabelField($"Columns ({headers.Length})", string.Join(", ", headers), wordWrapStyle);
            }

            GUILayout.Label("2. Save", EditorStyles.boldLabel);
            saveLocation = EditorGUILayout.TextField("Save to", saveLocation);
            assetName = EditorGUILayout.TextField("Asset Name", assetName);

            GUI.enabled = fileExists;
            if (GUILayout.Button("Transform to ScriptableObject"))
            {
                CreateAsset();
            }
            GUI.enabled = true;
        }

        private static string[] ReadHeaders(string path)
        {
            try
            {
                using (var reader = new StreamReader(path))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    if (!csv.Read()) return new string[0];
                    csv.ReadHeader();
                    return csv.HeaderRecord ?? new string[0];
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Could not read CSV header from {path}: {e.Message}");
                return new string[0];
            }
        }

        private static void CreateAsset()
        {
            if (!saveLocation.StartsWith("Assets"))
            {
                EditorUtility.DisplayDialog("Error", "Save location must be inside the project (start with \"Assets\").", "OK");
                return;
            }

            var so = CreateInstance<SOAsBMeanExpressions>();

            try
            {
                using (var reader = new StreamReader(csvPath))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    csv.Read();
                    csv.ReadHeader();

                    while (csv.Read())
                    {
                        so.rows.Add(new AsBMeanExpressionRow
                        {
                            asId = csv.GetField("as_id"),
                            asLabel = csv.GetField("as_label"),
                            geneId = csv.GetField("gene_id"),
                            geneLabel = csv.GetField("gene_label"),
                            ensemblId = csv.GetField("ensembl_id"),
                            meanExpression = csv.GetField<float>("mean_expr")
                        });
                    }
                }
            }
            catch (System.Exception e)
            {
                EditorUtility.DisplayDialog("Error", $"Could not read {csvPath}:\n{e.Message}", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder(saveLocation))
            {
                Directory.CreateDirectory(saveLocation);
                AssetDatabase.Refresh();
            }

            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{saveLocation.TrimEnd('/')}/{assetName}.asset");
            AssetDatabase.CreateAsset(so, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorGUIUtility.PingObject(so);

            Debug.Log($"Ingested {so.rows.Count} rows from {csvPath} into {assetPath}");
        }
    }
}
