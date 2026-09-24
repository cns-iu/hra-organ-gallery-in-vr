using System;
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
        [SerializeField] private NodeArray _highResOrganNodeArray;

        [Header("Organ Settings")]
        [SerializeField] private Transform organOriginal;
        [SerializeField] private Transform targetTransform;
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Material tissueBlockMaterial;
        [SerializeField] private SONodeArrayFromAPI organNodeArrayAsset;
        [SerializeField] private string pathToGhostMaterial = "Assets/Materials/Organs/mat_OrganGhost.mat";
        [SerializeField] private string pathToTissueBlockMaterial = "Assets/Materials/Organs/mat_TissueBlockLowerLevels.mat";


        [Header("Tissue Block Settings")]
        [SerializeField] private List<string> extractionSiteIrisToShow = new(); //example https://entity.api.hubmapconsortium.org/entities/b8ee0a5027728fe5f5c70478e3d5aa95"
        [SerializeField] private string newIri = "";
        [SerializeField] private GameObject tissueBlockPrefab;
        // Example path inside your project
        [SerializeField] private string pathToTissueBlockPrefab = "Assets/Prefabs/pre_TissueBlock.prefab";
        [SerializeField] private List<Transform> tissueBlocksList = new List<Transform>();


        [MenuItem("Tools/Add RUI in Context")]
        public static void ShowWindow()
        {
            GetWindow<ShowRuiInContext>("RUI in Context");
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("This tool allows you to place an organ in the scene with a ghost material and add extraction sites based on their IRIs. Configure the organ settings, tissue block prefab, and extraction site IRIs below.", MessageType.Info);
            EditorGUILayout.Space();
            GUILayout.Label("1. Set up asset paths", EditorStyles.boldLabel);
            pathToGhostMaterial = EditorGUILayout.TextField("Path to Ghost Material", pathToGhostMaterial);
            pathToTissueBlockPrefab = EditorGUILayout.TextField("Path to Tissue Block Prefab    ", pathToTissueBlockPrefab);
            pathToTissueBlockMaterial = EditorGUILayout.TextField("Path to Tissue Block Material", pathToTissueBlockMaterial);

            EditorGUILayout.Space();

            // scene asset
            EditorGUILayout.BeginHorizontal();
            CreateAssetLoadButton("Load Scene Asset", ref sceneAsset, pathToSceneAsset);

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // hi-res organ asset
            EditorGUILayout.BeginHorizontal();


            // tissue block prefab
            EditorGUILayout.EndHorizontal();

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

            GUILayout.Label("4. Run", EditorStyles.boldLabel);


            if (GUILayout.Button("Fetch organ and add extraction sites"))
            {
                SceneUtils.PlaceOrgan(organOriginal.gameObject, FindCorrectNode());

                Utils.AddMaterialToLeafNodes(organOriginal, ghostMaterial);

                SetUpTissueBlocksInPickedOrgan(
                    _highResOrganNodeArray,
                    organOriginal
                );

                AddMaterialToTissueBlocks();

                SetParent();
            }
        }

        private void SetParent()
        {
            organOriginal.SetPositionAndRotation(targetTransform.position, targetTransform.rotation); // parent to platform
            organOriginal.parent = targetTransform;
        }

        private void SetUpTissueBlocksInPickedOrgan(NodeArray nodeArray, Transform organ)
        {
            if (tissueBlocksList == null)
                tissueBlocksList = new List<Transform>();

            for (int i = 0; i < tissueBlocksList.Count; i++)
            {
                Transform t = tissueBlocksList[i];
                if (t != null)
                {
                    if (t.gameObject != null)
                        GameObject.DestroyImmediate(t.gameObject);
                }
            }
            tissueBlocksList.Clear();



            NodeArray useNodes = new NodeArray();

            //copy nodes from asset to NodeArray
            //keep only the desired extraction sites
            useNodes.nodes = sceneAsset.nodes.Where(node =>
                extractionSiteIrisToShow.Contains(node.entityId)).ToArray();

            useNodes.nodes.ToList().ForEach(n =>
            {
                Debug.Log($"Node included for tissue block creation: {n.entityId}");
            });

            //create new tissue blocks and capture them in a list
            tissueBlocksList = SceneUtils.CreateTissueBlocks(useNodes, sceneAsset, organ, tissueBlockPrefab);
        }

        private Node FindCorrectNode()
        {
            Node node = new Node();

            try
            {
                node = sceneAsset.nodes
                .First(
                //catches case when using low-LOD models
                n =>
                {
                    return n.scenegraph.Split("/")[n.scenegraph.Split("/").Length - 1].Replace(".glb", string.Empty).ToLower() == organOriginal.name.ToLower();
                }
                );

                // current.AddComponent<OrganData>().Init(node);
            }
            catch (Exception)
            {
                Debug.Log($"could not find data for {organOriginal}");
            }
            Debug.Log($"Found node for {node.scenegraphNode}.");

            return node;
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
