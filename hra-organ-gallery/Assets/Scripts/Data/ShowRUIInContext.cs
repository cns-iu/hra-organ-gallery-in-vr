using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Shared;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class ShowRuiInContext : EditorWindow
    {
        [Header("Organ Settings")]
        [SerializeField] private Transform organOriginal;
        [SerializeField] private Transform targetTransform;
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Material tissueBlockMaterial;
        [SerializeField] private SONodeArrayFromAPI organNodeArrayAsset;
        [SerializeField] private string pathToGhostMaterial = "Assets/Materials/Organs/mat_OrganGhost.mat";
        [SerializeField] private string pathToTissueBlockMaterial = "Assets/Materials/Organs/mat_OrganGhost.mat";


        [Header("Tissue Block Settings")]
        [SerializeField] private List<string> extractionSiteIrisToShow = new();
        [SerializeField] private string newIri = "";
        [SerializeField] private GameObject tissueBlockPrefab;
        // Example path inside your project
        [SerializeField] private string pathToTissueBlockPrefab = "Assets/Prefabs/pre_TissueBlock.prefab";


        [MenuItem("Tools/7. Add RUI in Context")]
        public static void ShowWindow()
        {
            GetWindow<ShowRuiInContext>("RUI in Context");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("This tool allows you to place an organ in the scene with a ghost material and add extraction sites based on their IRIs. Configure the organ settings, tissue block prefab, and extraction site IRIs below.");
            EditorGUILayout.Space();
            GUILayout.Label("1. Set up asset paths", EditorStyles.boldLabel);
            pathToGhostMaterial = EditorGUILayout.TextField("Path to Ghost Material", pathToGhostMaterial);
            pathToTissueBlockPrefab = EditorGUILayout.TextField("Path to Tissue Block Prefab    ", pathToTissueBlockPrefab);
            pathToTissueBlockMaterial = EditorGUILayout.TextField("Path to Tissue Block Material", pathToTissueBlockMaterial);

            EditorGUILayout.Space();

            GUILayout.Label("2. Set up organ", EditorStyles.boldLabel);

            organOriginal = (Transform)EditorGUILayout.ObjectField("Original Transform for Organ", organOriginal, typeof(Transform), true);
            targetTransform = (Transform)EditorGUILayout.ObjectField("Target Transform for Organ", targetTransform, typeof(Transform), true);

            // ghost material
            EditorGUILayout.BeginHorizontal();
            CreateAssetLoadButton("Load Material", ref ghostMaterial, pathToGhostMaterial);

            // tissue block prefab
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            GUILayout.Label("3. Set up extraction site(s)", EditorStyles.boldLabel);

            // Draw each string with a remove button
            for (int i = 0; i < extractionSiteIrisToShow.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();

                extractionSiteIrisToShow[i] =
                    EditorGUILayout.TextField(extractionSiteIrisToShow[i]);

                if (GUILayout.Button("X", GUILayout.Width(20)))
                {
                    extractionSiteIrisToShow.RemoveAt(i);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();

            // Add field
            EditorGUILayout.BeginHorizontal();
            newIri = EditorGUILayout.TextField(newIri);
            if (GUILayout.Button("Add", GUILayout.Width(50)))
            {
                if (!string.IsNullOrEmpty(newIri))
                {
                    extractionSiteIrisToShow.Add(newIri);
                    newIri = "";
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // tissue block prefab
            EditorGUILayout.BeginHorizontal();

            // Loads the tissue block prefab automatically
            CreateAssetLoadButton("Load Tissue Block Prefab", ref tissueBlockPrefab, pathToTissueBlockPrefab);

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // tissue block material
            EditorGUILayout.BeginHorizontal();

            CreateAssetLoadButton("Load Material", ref tissueBlockMaterial, pathToTissueBlockMaterial);

            // tissue block prefab
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            GUILayout.Label("4. Finalize", EditorStyles.boldLabel);


            if (GUILayout.Button("Fetch organ and add extraction sites"))
            {
                AddMaterialToOrgan();
                CreateExtractionSites();
            }
        }

        private void AddMaterialToOrgan()
        {
            List<Transform> flattened = new List<Transform>();
            Utils.GetAllChildren(organOriginal, flattened);

            flattened.ForEach(t =>
            {
                if (t.TryGetComponent<MeshRenderer>(out MeshRenderer meshRenderer))
                {
                    meshRenderer.material = ghostMaterial;
                }

            });


        }

        // private void

        private void CreateExtractionSites()
        {
            List<SONodeArrayFromAPI> assets = ScriptableObjectLoader.LoadAll<SONodeArrayFromAPI>("Assets/ScriptableObjects/Scene");

            foreach (var asset in assets)
            {
                // Check if ANY node's entityId exists in extractionSiteIrisToShow
                bool match = asset.nodes.Any(node =>
                    extractionSiteIrisToShow.Contains(node.entityId));

                if (match)
                {
                    Debug.Log($"Match found in asset: {asset.name}");
                }
            }

        }

        // private void CreateMaterialLoadButton(string label, ref Material materialField, string assetPath)
        // {
        //     EditorGUILayout.BeginHorizontal();
        //     materialField = (Material)EditorGUILayout.ObjectField(label, materialField, typeof(Material), false);

        //     if (GUILayout.Button("Load Material"))
        //     {
        //         materialField = AssetDatabase.LoadAssetAtPath<Material>(assetPath);

        //         if (materialField != null)
        //             Debug.Log("Loaded material: " + materialField.name);
        //         else
        //             Debug.LogWarning("Could not find material at: " + assetPath);
        //     }

        //     EditorGUILayout.EndHorizontal();
        // }

        private void CreateAssetLoadButton<T>(string label, ref T field, string assetPath)
    where T : UnityEngine.Object
        {
            EditorGUILayout.BeginHorizontal();

            // Draw object field for any Unity object type
            field = (T)EditorGUILayout.ObjectField(label, field, typeof(T), false);

            if (GUILayout.Button("Load"))
            {
                field = AssetDatabase.LoadAssetAtPath<T>(assetPath);

                if (field != null)
                    Debug.Log($"Loaded {typeof(T).Name}: {field.name}");
                else
                    Debug.LogWarning($"Could not find {typeof(T).Name} at: {assetPath}");
            }

            EditorGUILayout.EndHorizontal();
        }

    }
}
