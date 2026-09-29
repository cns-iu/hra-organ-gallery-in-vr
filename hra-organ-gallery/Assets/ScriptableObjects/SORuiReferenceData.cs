using System;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A Scriptable Object to capture organIRILookup and simpleSceneNodeLookup from the HRA API's /v1/rui-reference-data.
    /// The API returns both as dictionaries, which Unity cannot serialize, so they are stored as lists.
    /// </summary>
    [
    CreateAssetMenu(
        fileName = "RuiReferenceData",
        menuName = "ScriptableObjects/RuiReferenceData",
        order = 1)
    ]
    public class SORuiReferenceData : ScriptableObject
    {
        public string sourceUrl;
        public string fetchDate;
        public List<OrganIriLookupEntry> organIriLookup = new List<OrganIriLookupEntry>();
        public List<RuiSceneNode> simpleSceneNodes = new List<RuiSceneNode>();

        [NonSerialized] private Dictionary<string, RuiSceneNode> nodesById;

        /// <summary>
        /// Returns the reference organ IRI for an organ label (e.g., "kidney"), sex ("Female"/"Male"), and side ("Left"/"Right", or "" for organs without laterality). Returns null if there is no match.
        /// </summary>
        public string GetOrganIri(string organ, string sex, string side = "")
        {
            return organIriLookup.Find(e => e.key == $"{organ}|{sex}|{side}")?.organIri;
        }

        /// <summary>
        /// Returns the scene node with the given @id, or null if there is none.
        /// </summary>
        public RuiSceneNode GetNode(string id)
        {
            if (nodesById == null)
            {
                nodesById = new Dictionary<string, RuiSceneNode>();
                foreach (var node in simpleSceneNodes) nodesById[node.jsonLdId] = node;
            }
            return nodesById.TryGetValue(id, out RuiSceneNode result) ? result : null;
        }

        /// <summary>
        /// Returns all scene nodes (the organ and its anatomical structures) that belong to the given reference organ IRI.
        /// </summary>
        public List<RuiSceneNode> GetNodesForReferenceOrgan(string referenceOrganIri)
        {
            return simpleSceneNodes.FindAll(n => n.reference_organ == referenceOrganIri);
        }

        private void OnValidate()
        {
            nodesById = null;
        }
    }

    [Serializable]
    /// <summary>
    /// A helper class modeling an entry in organIRILookup, e.g., "kidney|Female|Left" -> reference organ IRI
    /// </summary>
    public class OrganIriLookupEntry
    {
        public string key, organ, sex, side, organIri;
    }

    [Serializable]
    /// <summary>
    /// A helper class modeling an entry in simpleSceneNodeLookup (a SpatialSceneNode)
    /// </summary>
    public class RuiSceneNode
    {
        public string jsonLdId, jsonLdType;
        public string representation_of, reference_organ;
        public float[] transformMatrix;
        public string tooltip;
        public bool unpickable;
        public string lighting;
        public bool zoomBasedOpacity;
        public int[] color;
        public string geometry;
    }
}
