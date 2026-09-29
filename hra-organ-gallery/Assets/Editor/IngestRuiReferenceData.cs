using System;
using System.IO;
using System.Linq;
using Assets.Scripts.Data;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A EditorWindow to load organIRILookup and simpleSceneNodeLookup from the HRA API's /v1/rui-reference-data and store them as a ScriptableObject
    /// </summary>
    public class IngestRuiReferenceData : EditorWindow
    {
        private static string endpoint = "https://apps.humanatlas.io/api/v1/rui-reference-data";
        private static string saveLocation = "Assets/ScriptableObjects/Scene";
        private static string fileName = "RuiReferenceData";

        private bool isFetching;

        [MenuItem("Tools/Mean B Expression by AS/ Fetch RUI Reference Data from HRA API")]
        public static void ShowWindow()
        {
            GetWindow<IngestRuiReferenceData>("Ingest RUI Reference Data from HRA API");
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("Fetches /v1/rui-reference-data from the HRA API and stores organIRILookup and simpleSceneNodeLookup in a SORuiReferenceData asset. The other sections of the response are ignored.", MessageType.Info);

            endpoint = EditorGUILayout.TextField("API Endpoint", endpoint);
            saveLocation = EditorGUILayout.TextField("Save to", saveLocation);
            fileName = EditorGUILayout.TextField("File name", fileName);

            GUI.enabled = !isFetching;
            if (GUILayout.Button(isFetching ? "Fetching..." : "Fetch"))
            {
                Fetch();
            }
            GUI.enabled = true;
        }

        private async void Fetch()
        {
            if (!saveLocation.StartsWith("Assets"))
            {
                EditorUtility.DisplayDialog("Error", "Save location must be inside the project (start with \"Assets\").", "OK");
                return;
            }

            isFetching = true;
            Repaint();

            try
            {
                string response = await new WebLoader().Get(endpoint);
                if (string.IsNullOrEmpty(response))
                {
                    EditorUtility.DisplayDialog("Error", $"No response from {endpoint}. See the Console for details.", "OK");
                    return;
                }

                SORuiReferenceData asset = Parse(response);
                asset.sourceUrl = endpoint;
                asset.fetchDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                Save(asset);
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog("Error", $"Could not process the response from {endpoint}:\n{e.Message}", "OK");
            }
            finally
            {
                isFetching = false;
                Repaint();
            }
        }

        private static SORuiReferenceData Parse(string json)
        {
            JObject root = JObject.Parse(json);
            var asset = CreateInstance<SORuiReferenceData>();

            foreach (JProperty entry in ((JObject)root["organIRILookup"]).Properties())
            {
                //keys look like "kidney|Female|Left" or "heart|Male|"
                string[] parts = entry.Name.Split('|');
                asset.organIriLookup.Add(new OrganIriLookupEntry
                {
                    key = entry.Name,
                    organ = parts.ElementAtOrDefault(0) ?? "",
                    sex = parts.ElementAtOrDefault(1) ?? "",
                    side = parts.ElementAtOrDefault(2) ?? "",
                    organIri = (string)entry.Value
                });
            }

            foreach (JProperty entry in ((JObject)root["simpleSceneNodeLookup"]).Properties())
            {
                JObject node = (JObject)entry.Value;
                asset.simpleSceneNodes.Add(new RuiSceneNode
                {
                    jsonLdId = (string)node["@id"] ?? entry.Name,
                    jsonLdType = (string)node["@type"],
                    representation_of = (string)node["representation_of"],
                    reference_organ = (string)node["reference_organ"],
                    transformMatrix = node["transformMatrix"]?.ToObject<float[]>(),
                    tooltip = (string)node["tooltip"],
                    unpickable = (bool?)node["unpickable"] ?? false,
                    lighting = (string)node["_lighting"],
                    zoomBasedOpacity = (bool?)node["zoomBasedOpacity"] ?? false,
                    color = node["color"]?.ToObject<int[]>(),
                    geometry = (string)node["geometry"]
                });
            }

            return asset;
        }

        private static void Save(SORuiReferenceData asset)
        {
            if (!AssetDatabase.IsValidFolder(saveLocation))
            {
                Directory.CreateDirectory(saveLocation);
                AssetDatabase.Refresh();
            }

            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{saveLocation.TrimEnd('/')}/{fileName}.asset");
            AssetDatabase.CreateAsset(asset, assetPath);
            AssetDatabase.SaveAssets();
            EditorGUIUtility.PingObject(asset);

            Debug.Log($"Saved {asset.organIriLookup.Count} organ IRIs and {asset.simpleSceneNodes.Count} scene nodes from {asset.sourceUrl} to {assetPath}");
        }
    }
}
