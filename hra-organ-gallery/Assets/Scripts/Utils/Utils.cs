using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Assets.Scripts.Scene;
using Assets.Scripts.Data;
using HRAOrganGallery;
using HRAOrganGallery.Assets.Scripts.Scene;
using System.Linq;
using System;


namespace Assets.Scripts.Shared
{
    /// <summary>
    /// An enum to capture cell type annotation tools
    /// </summary>
    public enum CellTypeAnnotationTool
    {
        Azimuth,
        CellTypist,
        PopV
    }
    public static class Utils
    {
        /// <summary>
        /// A method to find leaves in a nested game object and append them all to a list
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="result"></param>
        public static void FindLeaves(Transform parent, List<Transform> result)
        {
            if (parent.childCount == 0)
            {
                result.Add(parent.gameObject.transform);
            }
            else
            {
                foreach (Transform child in parent)
                {
                    FindLeaves(child, result);
                }
            }
        }

        /// <summary>
        /// A method to return the Nth substring from a string given a delimiter
        /// </summary>
        /// <param name="str"></param>
        /// <param name="delimiter"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public static string ReturnNthSubstring(string str, char delimiter, int n)
        {
            if (str == null) return string.Empty;

            string[] substrings = str.Split(new[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);
            int index = (n >= 0) ? n : substrings.Length + n;

            if (index >= 0 && index < substrings.Length)
            {
                Debug.Log(substrings[index]);
                return substrings[index];
            }

            return string.Empty;
        }


        /// <summary>
        /// A method to get all children of a transform recursively
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="list"></param>
        public static void GetAllChildren(Transform parent, List<Transform> list)
        {
            foreach (Transform child in parent)
            {
                list.Add(child);
                GetAllChildren(child, list); // recurse
            }
        }

        /// <summary>
        /// A static method to reflect a transform matrix along the z-axis
        /// </summary>
        /// <returns>A reflected Matrix4v4</returns>
        public static Matrix4x4 ReflectZ()
        {
            var result = new Matrix4x4(
                new Vector4(1, 0, 0, 0),
                new Vector4(0, 1, 0, 0),
                new Vector4(0, 0, -1, 0),
                new Vector4(0, 0, 0, 1)
            );
            return result;
        }

        /// <summary>
        /// A method to assign a material to all leaf nodes of a parent transform
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="materialToAssign"></param>
        public static void AddMaterialToLeafNodes(Transform parent, Material materialToAssign)
        {
            List<Transform> flattened = new List<Transform>();
            GetAllChildren(parent, flattened);

            flattened.ForEach(t =>
            {
                if (t.TryGetComponent<MeshRenderer>(out MeshRenderer meshRenderer))
                {
                    meshRenderer.material = materialToAssign;
                }

            });
        }

        /// <summary>
        /// A method to set the opacity of an organ to a specific alpha value
        /// </summary>
        /// <param name="organ">The organ GameObject</param>
        /// <param name="alpha">The desiored alpha value</param>
        public static void SetOrganOpacity(GameObject organ, float alpha)
        {
            List<Transform> list = new List<Transform>();
            list = LeavesFinder.FindLeaves(organ.transform, list);

            foreach (var item in list)
            {
                Renderer renderer = item.GetComponent<MeshRenderer>();

                if (renderer == null) continue;
                Color updatedColor = renderer.material.color;
                updatedColor.a = alpha;
                renderer.material.color = updatedColor;

                Shader standard;
                //standard = Shader.Find("UniversalRenderPipeline/Lit");
                standard = Shader.Find("GLTFUtility/URP/Standard Transparent (Metallic)");
                renderer.material.shader = standard;
                MaterialExtensions.ToFadeMode(renderer.material);
            }


        }

        /// <summary>
        /// A class to read CSV files even when running on Android
        /// </summary>
        /// <param name="fileName">The name of the file to be read</param>
        /// <returns>A StreamReader</returns>
        public static StreamReader ReadTextFile(string fileName)
        {
            var asset = Resources.Load<TextAsset>(fileName);
            return new StreamReader(new MemoryStream(asset.bytes));
        }

        public static bool TryCast<T>(this object obj, out T result)
        {
            if (obj is T)
            {
                result = (T)obj;
                return true;
            }

            result = default;
            return false;
        }

        //A series of extension methods for strings (to print in console)
        public static string Bold(this string str) => "<b>" + str + "</b>";
        public static string Color(this string str, string clr) => string.Format("<color={0}>{1}</color>", clr, str);
        public static string Italic(this string str) => "<i>" + str + "</i>";
        public static string Size(this string str, int size) => string.Format("<size={0}>{1}</size>", size, str);

        /// <summary>
        /// Remaps a value from one range to another
        /// </summary>
        /// <param name="value">the value to remap</param>
        /// <param name="from1">min of range 1</param>
        /// <param name="to1">max of range 1</param>
        /// <param name="from2">min of range 2</param>
        /// <param name="to2">max of range 2</param>
        /// <returns>a remapped float</returns>
        public static float Remap(this float value, float from1, float to1, float from2, float to2, float defaultValue = 0f)
        {
            float range1 = to1 - from1;

            // handle division by zero
            if (Mathf.Abs(range1) < float.Epsilon)
            {
                return defaultValue; // return default value 
            }
            return (value - from1) / range1 * (to2 - from2) + from2;
        }

        /// <summary>
        /// A static function to mirror a game object
        /// </summary>
        /// <param name="go">Game object to mirror</param>
        /// <returns>An updated position</returns>
        public static Vector3 AdjustPosition(GameObject go)
        {
            Matrix4x4 reflected = Utils.ReflectX() * Matrix4x4.TRS(
                go.transform.position,
                go.transform.rotation,
                go.transform.localScale
                );

            return reflected.GetPosition();
        }

        /// <summary>
        /// A class to remove version prefixes from organ names
        /// </summary>
        /// <param name="name">A string for the reference organ name</param>
        /// <returns></returns>
        public static string CleanReferenceOrganName(string name)
        {
            if (name.Contains("V1."))
            {
                return name.Remove(name.IndexOf("V1."));
            }
            else
            {
                return name;
            }
        }

        /// <summary>
        /// A static function to mirror a transform matrix
        /// </summary>
        /// <returns>an updated Matrix4x4</returns>
        public static Matrix4x4 ReflectX()
        {
            var result = new Matrix4x4(
                new Vector4(-1, 0, 0, 0),
                new Vector4(0, 1, 0, 0),
                new Vector4(0, 0, 1, 0),
                new Vector4(0, 0, 0, 1)
            );
            return result;
        }

        public static Vector3 ComputeCentroid(List<Transform> list)
        {
            Vector3 total = Vector3.zero;
            for (int i = 0; i < list.Count; i++)
            {
                total += list[i].position;
            }
            Vector3 result = total / list.Count;
            return result;
        }
        /// <summary>
        /// Extension method to clamp float between min and max
        /// </summary>
        /// <param name="value">value to clamp</param>
        /// <param name="min">min</param>
        /// <param name="max">min</param>
        /// <returns>float</returns>
        public static float ClampFloat(this float value, float min, float max)
        {
            //return value > max ? max : (value < min ? min : value);
            if (value > max)
            {
                return max;
            }
            else if (value < min)
            {
                return min;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// A class that returns a style for showing descriptions in `EditorWindows`s
        /// </summary>
        /// <returns>A GUIStyle for descriptions in 1EditorWindows`s</returns>
        public static GUIStyle GetStyleForDescription()
        {

            // Define a custom GUIStyle for word wrapping
            GUIStyle descriptionStyle = new GUIStyle(
                //EditorStyles.label
                );
            descriptionStyle.wordWrap = true;
            return descriptionStyle;
        }

        /// <summary>
        /// Get cell type frequency as a Scritpable Object
        /// </summary>
        /// <param name="list">a SOCellPositionList</param>
        /// <returns>SODatasetCellTypeFrequency as SO</returns>
        public static SODatasetCellTypeFrequency
        GetCellTypeFrequency(SOCellPositionList list)
        {
            Dictionary<string, int> frequencyDictionary =
                new Dictionary<string, int>();

            //go through all cells and populate dict with kvps
            list
                .cells
                .ForEach(c =>
                {
                    if (frequencyDictionary.ContainsKey(c.label))
                    {
                        frequencyDictionary[c.label]++;
                    }
                    else
                    {
                        frequencyDictionary.Add(c.label, 1);
                    }
                });

            //create Scriptable Object
            SODatasetCellTypeFrequency frequencySO =
                ScriptableObject.CreateInstance<SODatasetCellTypeFrequency>();

            //populate Scriptable Object from dict
            foreach (var kvp in frequencyDictionary)
            {
                CellTypeFrequencyPair pair = new CellTypeFrequencyPair();
                pair.Init(kvp.Key, kvp.Value);

                frequencySO.pairs.Add(pair);
            }

            //sort list by cell frequency
            frequencySO.SortByCellFrequency();

            return frequencySO;
        }

        /// <summary>
        /// A method to convert a Matrix4x4 to a float array
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public static float[] MatrixToTransformArray(Matrix4x4 m)
        {
            float[] a = new float[16];
            int k = 0;

            // Unity's Matrix4x4 uses m[row, col]
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 4; col++)
                    a[k++] = m[row, col];

            return a;
        }

        /// <summary>
        /// A method to create tissue blocks and return them as a list
        /// </summary>
        /// <param name="nodeArray"></param>
        /// <param name="organ"></param>
        /// <param name="tissueBlockPrefab"></param>
        /// <param name="tissueBlocks"></param>
        /// <returns>A list of the newly created tissue blocks</returns>
        public static List<Transform> CreateTissueBlocks(NodeArray nodeArray, SONodeArrayFromAPI sceneAsset, Transform organ, GameObject tissueBlockPrefab)
        {
            List<Transform> createdBlocks = new List<Transform>();

            for (int i = 0; i < nodeArray.nodes.Length; i++)
            {
                Node current = nodeArray.nodes[i];
                if (!string.IsNullOrEmpty(current.tooltip)) continue; //guard clause to not create a tissue block for the reference organ

                Matrix4x4 reflected = ReflectZ() * MatrixExtensions.BuildMatrix(current.transformMatrix);
                GameObject block = GameObject.Instantiate(
                    tissueBlockPrefab,
                    reflected.GetPosition(),
                    reflected.rotation
           );

                block.transform.localScale = reflected.lossyScale * 2f;

                //apply transformMatrix from scene asset
                Matrix4x4 adjusted = ReflectZ() * MatrixExtensions.BuildMatrix(sceneAsset.nodes.ToList().Where(
                        n => n.entityId == current.entityId
                    ).First().transformMatrix);

                block.transform.SetPositionAndRotation(adjusted.GetPosition(), adjusted.rotation);
                createdBlocks.Add(block.transform);
                block.AddComponent<TissueBlockData>().Init(nodeArray.nodes[i], nodeArray.nodes[0].reference_organ); //add ref organ name also
                block.transform.parent = organ;
            }

            return createdBlocks;
        }

        /// <summary>
        /// A method to place an organ according to a node's transform matrix
        /// </summary>
        /// <param name="organ"></param>
        /// <param name="node"></param>
        public static void PlaceOrgan(GameObject organ, Node node) //-1, 1, -1 -> for scale
        {
            Matrix4x4 reflected = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(node.transformMatrix);
            organ.transform.position = reflected.GetPosition();
            organ.transform.rotation = new Quaternion(0f, 0f, 0f, 1f); //hard-coded to avoid bug when running natively on Quest 2
            organ.transform.localScale = new Vector3(
                reflected.lossyScale.x,
                reflected.lossyScale.y,
                -reflected.lossyScale.z
            );

        }
    }

#if UNITY_EDITOR
    public static class ScriptableObjectLoader
    {
        public static List<T> LoadAll<T>(string folderPath) where T : ScriptableObject
        {
            List<T> results = new();


            // Search for assets of type T inside the folder
            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folderPath });


            foreach (string guid in guids)
            {


                string path = AssetDatabase.GUIDToAssetPath(guid);

                T asset = AssetDatabase.LoadAssetAtPath<T>(path);

                if (asset != null)
                    results.Add(asset);
            }

            return results;
        }
    }
#endif
}