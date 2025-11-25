using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Shared;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class ShowRuiInContext : EditorWindow
    {
        [SerializeField] private Transform organOriginal;
        [SerializeField] private Transform targetTransform;
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private List<string> extractionSiteIrisToShow = new();
        [SerializeField] private string newIri = "";
        [SerializeField] private SONodeArrayFromAPI organNodeArrayAsset;


        [MenuItem("Tools/7. Add RUI in Context")]
        public static void ShowWindow()
        {
            GetWindow<ShowRuiInContext>("Show one or more extraction sites in reference organ");
        }

        private void OnGUI()
        {

            GUILayout.Label("Place Organ", EditorStyles.boldLabel);

            organOriginal = (Transform)EditorGUILayout.ObjectField("Original Transform for Organ", organOriginal, typeof(Transform), true);
            targetTransform = (Transform)EditorGUILayout.ObjectField("Target Transform for Organ", targetTransform, typeof(Transform), true);

            EditorGUILayout.Space();

            GUILayout.Label("Select Materials", EditorStyles.boldLabel);

            ghostMaterial = (Material)EditorGUILayout.ObjectField("Material", ghostMaterial, typeof(Material), false);



            EditorGUILayout.Space();
            GUILayout.Label("Extraction Site(s)");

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

            if (GUILayout.Button("Fetch organ and add extraction site"))
            {
                AddMaterialToOrgan();
                CreateExtractionSites();
            }
        }

        private void AddMaterialToOrgan()
        {
            List<Transform> leaves = new List<Transform>();
            Utils.FindLeaves(organOriginal, leaves);

            leaves.ForEach(l =>
            {
                if (l.TryGetComponent<MeshRenderer>(out MeshRenderer meshRenderer))
                {
                    meshRenderer.material = ghostMaterial;
                }

            });
        }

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
    }
}
