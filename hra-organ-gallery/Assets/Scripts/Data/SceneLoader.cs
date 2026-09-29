using Assets.Scripts.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;
using Assets.Scripts.Scene;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to load a scene from the HRA API
    /// </summary>
    public class SceneLoader : MonoBehaviour, IApiResponseHandler<NodeArray>
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        public static SceneLoader Instance { get; private set; }
        [field: SerializeField] public NodeArray T { get; set; }

        [field: SerializeField] public string Url { get; set; }

        private void Awake()
        {
            Url = SceneConfiguration.Instance.BuildUrl();

            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        /// <summary>
        /// Shares node array data received with singleton instance of SceneConfiguration (for live queries at start-up)
        /// </summary>
        /// <returns>NodeArray</returns>
        public async Task<NodeArray> ShareData()
        {
            await GetNodes();
            return T;
        }

        /// <summary>
        /// Shares node array data received with user-provided URL
        /// </summary>
        /// <returns>NodeArray</returns>
        public async Task<NodeArray> ShareData(string url)
        {
            await GetNodes(url);
            return T;
        }

        /// <summary>
        /// Makes API call with URL from singleton instance of SceneConfiguration (for live queries at start-up)
        /// </summary>
        /// <returns>NodeArray</returns>
        public async Task GetNodes()
        {
            WebLoader httpClient = new WebLoader();

            string response = await httpClient.Get(Url);
            Deserialize(response);
        }

        /// <summary>
        /// Makes API call with user-provided URL
        /// </summary>
        /// <returns>NodeArray</returns>
        public async Task GetNodes(string userProvidedUrl)
        {
            WebLoader httpClient = new WebLoader();

            string response = await httpClient.Get(userProvidedUrl);
            Deserialize(response);
        }

        public void Deserialize(string rawWebResponse)
        {
            var result = rawWebResponse
             .Replace("@id", "jsonLdId")
               .Replace("@type", "jsonLdType")
               .Replace("\"object\":", "\"glbObject\":");

            T = JsonUtility.FromJson<NodeArray>(
                "{ \"nodes\":" +
                result
                + "}"
                );
        }
    }

    [Serializable]
    public class NodeArray
    {
        [SerializeField] public Node[] nodes;
    }

    [Serializable]
    public class Node
    {
        public string jsonLdId;
        public string jsonLdType;
        public string entityId;

        public string[] ccf_annotations;
        public string representation_of;
        public string reference_organ;
        public bool unpickable;
        public bool wireframe;
        public bool _lighting;
        public string scenegraph;
        public string scenegraphNode;
        public bool zoomBasedOpacity;
        public bool zoomToOnLoad;
        public int[] color;
        public float opacity;
        public float[] transformMatrix;
        public string name;
        public string tooltip;
        public float priority;

        public int rui_rank;
        public GLBObject glbObject; //for reference organs
        public string sex; //for reference organs
    }

    [Serializable]
    public class GLBObject
    {
        public string id;
        public string file;
    }
}
