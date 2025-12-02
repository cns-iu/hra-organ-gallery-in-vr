using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Shared;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class ShowRuiInContext : EditorWindow
    {
        [Header("Scene Settings")]
        [SerializeField] private SONodeArrayFromAPI sceneAsset;
        [SerializeField] private string pathToSceneAsset = "Assets/ScriptableObjects/Scene/sceneAsset.asset";

        [Header("Organ Settings")]
        [SerializeField] private Transform organOriginal;
        [SerializeField] private Transform targetTransform;
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Material tissueBlockMaterial;
        [SerializeField] private SONodeArrayFromAPI organNodeArrayAsset;
        [SerializeField] private string pathToGhostMaterial = "Assets/Materials/Organs/mat_OrganGhost.mat";
        [SerializeField] private string pathToTissueBlockMaterial = "Assets/Materials/Organs/mat_TissueBlockLowerLevels.mat";


        [Header("Tissue Block Settings")]
        [SerializeField] private List<string> extractionSiteIrisToShow = new();
        [SerializeField] private string newIri = "";
        [SerializeField] private GameObject tissueBlockPrefab;
        // Example path inside your project
        [SerializeField] private string pathToTissueBlockPrefab = "Assets/Prefabs/pre_TissueBlock.prefab";
        [SerializeField] private List<Transform> tissueBlocksList = new List<Transform>();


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

            // scene asset
            EditorGUILayout.BeginHorizontal();
            CreateAssetLoadButton("Load Scene Asset", ref sceneAsset, pathToSceneAsset);

            // tissue block prefab
            EditorGUILayout.EndHorizontal();

            GUILayout.Label("3. Set up organ", EditorStyles.boldLabel);

            organOriginal = (Transform)EditorGUILayout.ObjectField("Original Transform for Organ", organOriginal, typeof(Transform), true);
            targetTransform = (Transform)EditorGUILayout.ObjectField("Target Transform for Organ", targetTransform, typeof(Transform), true);

            // ghost material
            EditorGUILayout.BeginHorizontal();
            CreateAssetLoadButton("Load Material", ref ghostMaterial, pathToGhostMaterial);

            // tissue block prefab
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            GUILayout.Label("4. Set up extraction site(s)", EditorStyles.boldLabel);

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

            GUILayout.Label("5. Finalize", EditorStyles.boldLabel);


            if (GUILayout.Button("Fetch organ and add extraction sites"))
            {
                AddMaterialToOrgan();
                CreateExtractionSites();
                PlaceOrgan();
                AddMaterialToTissueBlocks();
            }
        }

        private void PlaceOrgan()
		{
            organOriginal.transform.position = targetTransform.position;
        }

        private void AddMaterialToTissueBlocks()
        {
            tissueBlocksList.ForEach(t =>
            {
                if (t.TryGetComponent<MeshRenderer>(out MeshRenderer meshRenderer))
                {
                    meshRenderer.material = tissueBlockMaterial;
                }

            });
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

        private void CreateExtractionSites()
        {
            List<SONodeArrayFromAPI> assets = ScriptableObjectLoader.LoadAll<SONodeArrayFromAPI>("Assets/ScriptableObjects/Scene");
            List<Node> matchingNodes = new List<Node>();

            foreach (var asset in assets)
            {

                matchingNodes = asset.nodes.Where(node =>
                    extractionSiteIrisToShow.Contains(node.entityId)).ToList();

            }
            if (matchingNodes.Count > 0)
            {
                matchingNodes.ForEach(node =>
                {
                    tissueBlocksList =
                    Utils.CreateTissueBlocks(
                        new NodeArray { nodes = new Node[] { node } },
                        sceneAsset,
                        organOriginal,
                        tissueBlockPrefab
                        );
                    // Matrix4x4 nodeMatrix = MatrixExtensions.BuildMatrix(node.transformMatrix);
                    // Vector3 position = Utils.ReflectZ().MultiplyPoint3x4(nodeMatrix.GetPosition());
                    // GameObject tissueBlock = PrefabUtility.InstantiatePrefab(tissueBlockPrefab) as GameObject;
                    // tissueBlock.transform.position = position;
                    // tissueBlock.transform.SetParent(targetTransform);
                    // tissueBlocksList.Add(tissueBlock.transform);

                    Debug.Log($"Created tissue block with entity ID: {node.entityId}.");
                });

            }
            else
            {

            }

        }

        private void CreateAssetLoadButton<T>(string label, ref T field, string assetPath) where T : UnityEngine.Object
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
