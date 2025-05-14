using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Scene;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A EditorWindow to load a scene from the HRA API and store it as a ScriptableObject
    /// </summary>
    public class IngestScene : EditorWindow
    {
        //fill in the API endpoint
        private static string endpoint = "";
        private static string saveLocation = "Assets/ScriptableObjects";

        /// <summary>
        /// A static method that is called when the corresponding menu emtry is selected
        /// </summary>
        [MenuItem("Tools/6. Update Scene/1. Call HRA API")]
        public static void ShowWindow()
        {
            GetWindow
            <IngestScene>("Ingest Scene from HRA API as Scriptable Object");
        }

        private void OnGUI()
        {
            GUILayout.Label("Get Scene from HRA API", EditorStyles.boldLabel);

            // Display the description with word wrapping
            // EditorGUILayout.LabelField(description, Utils.GetStyleForDescription());

            SceneConfiguration config = new SceneConfiguration();
            endpoint = config.BuildUrl();

            endpoint = EditorGUILayout.TextField("API Endpoint", endpoint);
            saveLocation = EditorGUILayout.TextField("Save to", saveLocation);

            if (GUILayout.Button("Call API"))
            {
                CallAPI();
            }
        }

        private async void CallAPI()
        {
            SceneLoader sceneLoader = new SceneLoader();
            NodeArray nodeArray = await sceneLoader.ShareData(endpoint);
            // Debug.Log($"called API and saved to {saveLocation}, length: {nodeArray.nodes.Length}");

            SaveToScriptableObject(nodeArray);
        }

        private void SaveToScriptableObject(NodeArray nodeArrayFromWeb)
        {
            //crate new ScriptableObject
            SOSceneFromAPI asset = ScriptableObject.CreateInstance<SOSceneFromAPI>();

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
            AssetDatabase.CreateAsset(asset, $"{saveLocation}/Scene.asset");
            AssetDatabase.SaveAssets();
        }
    }
}
