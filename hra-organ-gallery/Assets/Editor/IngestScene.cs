using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Scene;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A EditorWindow to load a scene from the HRA API and store it as a ScriptableObject
    /// </summary>
    public class IngestScene : EditorWindow
    {
        [Header("General")]
        private static string saveLocation = "Assets/ScriptableObjects";

        [Header("HRA API/scene")]
        private static string endpointApiScene = "";
        private static string fileNameScene = "sceneAsset";
        private static SONodeArrayFromAPI sceneAsset;

        [Header("HRA API/organIris")]

        [Header("HRA API/refOrganScene")]
        private static string endpointApiRefOrgan = "";
        private static string fileNameRefOrgan = "refOrganSceneAsset";
        private static SONodeArrayFromAPI refOrganAsset;


        /// <summary>
        /// A static method that is called when the corresponding menu emtry is selected
        /// </summary>
        [MenuItem("Tools/6. Update Scene/Call HRA API")]
        public static void ShowWindow()
        {
            GetWindow<IngestScene>("Ingest Scene and RefOrgan Scene from HRA API as Scriptable Objects");
        }

        private void OnGUI()
        {
            GUILayout.Label("General", EditorStyles.boldLabel);
            saveLocation = EditorGUILayout.TextField("Save to", saveLocation);

            GUILayout.Label("1. Get Scene from HRA API", EditorStyles.boldLabel);

            SceneConfiguration config = new SceneConfiguration();
            endpointApiScene = config.BuildUrl();

            endpointApiScene = EditorGUILayout.TextField("Scene API Endpoint", endpointApiScene);
            
            fileNameScene = EditorGUILayout.TextField("File name", fileNameScene);
            sceneAsset = (SONodeArrayFromAPI)EditorGUILayout.ObjectField("Local scene asset", sceneAsset, typeof(ScriptableObject), false);

            if (GUILayout.Button("Call API"))
            {
                CallAPI();
            }

            GUILayout.Label("2. Get updated listing of all organ IRIs from HRA API", EditorStyles.boldLabel);

            if (GUILayout.Button("Call API"))
            {
                CallAPI();
            }

            GUILayout.Label("3. Get RefOrgan Scene from HRA API", EditorStyles.boldLabel);

            fileNameRefOrgan = EditorGUILayout.TextField("File name ref organ", fileNameRefOrgan);
            refOrganAsset = (SONodeArrayFromAPI)EditorGUILayout.ObjectField("Local refOrganScene asset", refOrganAsset, typeof(ScriptableObject), false);

            if (GUILayout.Button("Call API"))
            {
                CallAPI();
            }
        }

        private async void CallAPI()
        {
            SceneLoader sceneLoader = new SceneLoader();
            NodeArray nodeArray = await sceneLoader.ShareData(endpointApiScene);
            SaveToScriptableObject(nodeArray);
        }

        private void SaveToScriptableObject(NodeArray nodeArrayFromWeb)
        {
            //create new ScriptableObject
            sceneAsset = ScriptableObject.CreateInstance<SONodeArrayFromAPI>();

            //create List to hold nodes temporarily
            List<Node> nodesAsList = new List<Node>();

            //lop through NodeArrayFromWeb and initialize Nodes from it
            for (int i = 0; i < nodeArrayFromWeb.nodes.Length; i++)
            {
                Node current = nodeArrayFromWeb.nodes[i];
                nodesAsList.Add(current);
            }

            //assign List to nodes array
            sceneAsset.nodes = nodesAsList.ToArray();

            // create and save asset            
            AssetDatabase.CreateAsset(sceneAsset, $"{saveLocation}/{fileNameScene}.asset");
            AssetDatabase.SaveAssets();
        }
    }
}
