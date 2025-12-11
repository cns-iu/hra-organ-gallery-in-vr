using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Shared;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    public class AssignMaterialToLeafNodes : EditorWindow
    {
        [Header("Organ Settings")]
        [SerializeField] private Transform parent;
        [SerializeField] private Material materialToAssign;

        [MenuItem("Tools/Assign Material to Leaf Nodes")]
        public static void ShowWindow()
        {
            GetWindow<AssignMaterialToLeafNodes>("Assign Material to Leaf Nodes");
        }
        private void OnGUI()
        {
            GUILayout.Label("Assign Material to Leaf Nodes", EditorStyles.boldLabel);

            parent = (Transform)EditorGUILayout.ObjectField("Parent Transform", parent, typeof(Transform), true);
            materialToAssign = (Material)EditorGUILayout.ObjectField("Material to Assign", materialToAssign, typeof(Material), false);

            if (GUILayout.Button("Assign Material"))
            {
                if (parent == null || materialToAssign == null)
                {
                    EditorUtility.DisplayDialog("Error", "Please assign both Parent Transform and Material.", "OK");
                    return;
                }

                Utils.AddMaterialToLeafNodes(parent, materialToAssign);
                EditorUtility.DisplayDialog("Success", "Material assigned to all leaf nodes.", "OK");
            }
        }
    }
}

