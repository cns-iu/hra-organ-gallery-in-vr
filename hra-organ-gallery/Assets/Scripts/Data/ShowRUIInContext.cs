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
        [SerializeField] private SONodeArrayFromAPI hiResOrganAsset;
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

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // hi-res organ asset
            EditorGUILayout.BeginHorizontal();

            hiResOrganAsset = (SONodeArrayFromAPI)EditorGUILayout.ObjectField("Hi-Res Organ Asset", hiResOrganAsset, typeof(SONodeArrayFromAPI), false);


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
                // AddMaterialToOrgan();
                // // hiResOrganAsset = GetAssetsForPlacement();
                // // CreateExtractionSites(hiResOrganAsset);
                // SetUpTissueBlocksInPickedOrgan(_highResOrganNodeArray, organOriginal);
                // PlaceOrgan();
                // AddMaterialToTissueBlocks();


                FindCorrectNode();   
                AddMaterialToOrgan();             // 2. (optional)
                // MatchOrganCallerTransform();
                SetUpTissueBlocksInPickedOrgan(
                    _highResOrganNodeArray,
                    organOriginal
                );                                // 3. create tissue blocks (now correct)
                AddMaterialToTissueBlocks();
                                  // 1. move organ
            }
        }

        // private SONodeArrayFromAPI GetAssetsForPlacement()
        // {
        //     SONodeArrayFromAPI result;

        //     // hiResOrganAsset.nodes[0] = sceneAsset.nodes.Where(
        //     //     node =>
        //     //      extractionSiteIrisToShow.Contains(node.entityId)).First();

        //     result = ListHighResOrganNodeArrayAssets.Where(
        //  a =>
        //      {
        //          if (a == null || a.nodes == null || a.nodes.Length == 0)
        //          {
        //              Debug.LogWarning("SONodeArrayFromAPI or nodes list is null or empty.");
        //              return false;
        //          }

        //          string nodeOrgan = a.nodes[0].representation_of?.Trim().ToLower();
        //          string nodeSex = a.nodes[0].sex?.Trim().ToLower();
        //          string targetOrgan = _requestedOrgan?.Trim().ToLower();
        //          string targetSex = _requestedSex.ToString()?.Trim().ToLower();

        //          return nodeOrgan == targetOrgan && nodeSex == targetSex;
        //      }
        //  ).First();

        //     return result;
        // }

        private void SetUpTissueBlocksInPickedOrgan(NodeArray nodeArray, Transform organ)
        {

            NodeArray useNodes = new NodeArray();
            //clear TissueBlocks
            tissueBlocksList.Clear();

            //copy nodes from asset to NodeArray
            useNodes.nodes = hiResOrganAsset.nodes;

            //keep only the desired extraction sites
            useNodes.nodes = useNodes.nodes.Where(node =>
                extractionSiteIrisToShow.Contains(node.entityId)).ToArray();

            useNodes.nodes.ToList().ForEach(n =>
            {
                Debug.Log($"Node included for tissue block creation: {n.entityId}");
            });

            //create new tissue blocks and capture them in a list
            tissueBlocksList = Utils.CreateTissueBlocks(useNodes, sceneAsset, organ, tissueBlockPrefab);
        }

        private void FindCorrectNode()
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
            //place organ by transform matrix from Node
            PlaceOrgan(organOriginal.gameObject, node);
        }

        private void PlaceOrgan(GameObject organ, Node node) //-1, 1, -1 -> for scale
        {
            Matrix4x4 reflected = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(node.transformMatrix);
            organ.transform.position = reflected.GetPosition();
            organ.transform.rotation = new Quaternion(0f, 0f, 0f, 1f); //hard-coded to avoid bug when running natively on Quest 2
            organ.transform.localScale = new Vector3(
                reflected.lossyScale.x,
                reflected.lossyScale.y,
                -reflected.lossyScale.z
            );

            // organ.GetComponent<OrganData>().DefaultPosition = organ.transform.position;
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

        private void MatchOrganCallerTransform()
        {
            organOriginal.position = targetTransform.position;               // simulates _platform
            organOriginal.rotation = Quaternion.identity;                    // same as OrganCaller
            organOriginal.localScale = new Vector3(-1f, 1f, -1f);            // same mirror
        }


        private void CreateExtractionSites(SONodeArrayFromAPI hiResAsset)
        {
            List<Node> matchingNodes = new List<Node>();

            matchingNodes = hiResAsset.nodes.Where(node =>
                extractionSiteIrisToShow.Contains(node.entityId)).ToList();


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
