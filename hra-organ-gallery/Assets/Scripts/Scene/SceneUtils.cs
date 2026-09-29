using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Data;
using HRAOrganGallery;
using UnityEngine;

namespace Assets.Scripts.Shared
{
    /// <summary>
    /// Scene placement helpers that depend on HRA API data types (Node, NodeArray, SONodeArrayFromAPI).
    /// Kept out of <see cref="Utils"/> so that Utils has no dependency on Data or ScriptableObjects.
    /// </summary>
    public static class SceneUtils
    {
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

                Matrix4x4 reflected = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(current.transformMatrix);
                GameObject block = GameObject.Instantiate(
                    tissueBlockPrefab,
                    reflected.GetPosition(),
                    reflected.rotation
           );

                block.transform.localScale = reflected.lossyScale * 2f;

                //apply transformMatrix from scene asset
                Matrix4x4 adjusted = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(sceneAsset.nodes.ToList().Where(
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
}
