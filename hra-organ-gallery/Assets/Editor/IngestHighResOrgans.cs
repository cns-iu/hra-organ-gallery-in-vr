using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A EditorWindow to load all high res organs scene from the HRA API and store it as a ScriptableObject
    /// </summary>
    public class IngestHighResOrgans : EditorWindow
    {
        //fill in the API endpoint
        private static string endpoint = "";
        private static string saveLocation = "Assets/ScriptableObjects";
        private static string fileName = "refOrganSceneAsset";

        public static void ShowWindow()
        {
            GetWindow
            <IngestHighResOrgans>("Ingest High Res Organ Scene from HRA API as Scriptable Object");
        }

        private void OnGUI()
        {
            GUILayout.Label("Get RefOrgan Scene from HRA API", EditorStyles.boldLabel);

            

            //need list of all uberon IDs
            // endpoint = EditorGUILayout.TextField("API Endpoint", loader.BuildUrl());
            saveLocation = EditorGUILayout.TextField("Save to", saveLocation);
            fileName = EditorGUILayout.TextField("Save to", fileName);

            if (GUILayout.Button("Call API"))
            {
                CallAPI();
            }
        }

        private async void CallAPI()
        {
            //need to call many times
            HighResOrganLoader loader = new HighResOrganLoader();
            NodeArray nodeArray = await loader.ShareData(endpoint);
            // Debug.Log($"called API and saved to {saveLocation}, length: {nodeArray.nodes.Length}");

            SaveToScriptableObject(nodeArray);
        }

        private void SaveToScriptableObject(NodeArray nodeArrayFromWeb)
        {
            //crate new ScriptableObject
            SONodeArrayFromAPI asset = ScriptableObject.CreateInstance<SONodeArrayFromAPI>();

            //create List to hold nodes temporarily
            List<Node> nodesAsList = new List<Node>();

            //lop through NodeArrayFromWeb and initialize Nodes from it
            for (int i = 0; i < nodeArrayFromWeb.nodes.Length; i++)
            {
                Node current = nodeArrayFromWeb.nodes[i];
                nodesAsList.Add(current);
            }

            //assign List to nodes array
            asset.nodes = nodesAsList.ToArray();

            // create and save asset            
            AssetDatabase.CreateAsset(asset, $"{saveLocation}/{fileName}.asset");
            AssetDatabase.SaveAssets();
        }
    }
}
