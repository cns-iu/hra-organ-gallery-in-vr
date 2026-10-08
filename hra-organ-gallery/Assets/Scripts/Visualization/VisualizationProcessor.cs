// VisualizationProcessor.cs
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using R3; // R3 Reactive primitives

namespace HRAOrganGallery
{
    /// <summary>
    /// Receives UI input events and publishes an R3 ReactiveProperty stream of the current HRApopSceneConfig.
    /// Now includes a simple Unity-style singleton accessor (Instance).
    /// </summary>
    public class VisualizationProcessor : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        // --- Singleton ---
        public static VisualizationProcessor Instance { get; private set; }

        [Header("Scene mesh wiring (assign in Inspector)")]
        [SerializeField]
        List<HRApopSceneConfig.MeshState> sceneMeshTemplates = new List<HRApopSceneConfig.MeshState>();

        // Backing reactive state that holds the latest config and notifies subscribers.
        readonly ReactiveProperty<HRApopSceneConfig> _sceneConfig =
            new ReactiveProperty<HRApopSceneConfig>(new HRApopSceneConfig());

        // Expose the actual ReactiveProperty (subscribers can Subscribe() on it).
        public ReactiveProperty<HRApopSceneConfig> SceneConfigStream => _sceneConfig;

        public HRApopSceneConfig CurrentConfig => _sceneConfig.Value;

        void Awake()
        {
            // Simple singleton pattern — keep the first instance and destroy duplicates.
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[VisualizationProcessor] Duplicate instance detected — destroying the new one.", this);
                Destroy(this);
                return;
            }

            Instance = this;
        }

        void OnEnable()
        {
            UIEventRelay.OnUserUIInput += HandleSceneConfigChanged;
        }

        void OnDisable()
        {
            UIEventRelay.OnUserUIInput -= HandleSceneConfigChanged;
        }

        private void HandleSceneConfigChanged(Dictionary<string, bool> userInputProvided)
        {
            Debug.Log(string.Join(", ", userInputProvided.Select(kv => $"{kv.Key}:{kv.Value}")));
            var cfg = BuildConfig(userInputProvided);
            _sceneConfig.Value = cfg;
        }

        HRApopSceneConfig BuildConfig(Dictionary<string, bool> userInput)
        {
            var cfg = new HRApopSceneConfig();

            if (sceneMeshTemplates == null || sceneMeshTemplates.Count == 0)
                return cfg;

            foreach (var tmpl in sceneMeshTemplates)
            {
                if (tmpl == null) continue;

                var copy = new HRApopSceneConfig.MeshState
                {
                    Key = tmpl.Key,
                    renderer = tmpl.renderer,
                    visible = tmpl.visible,
                    enableOutline = tmpl.enableOutline,
                    outlineTarget = tmpl.outlineTarget
                };

                var lookupKey = !string.IsNullOrEmpty(copy.Key) ? copy.Key
                                : (copy.renderer != null ? copy.renderer.gameObject.name : null);

                if (!string.IsNullOrEmpty(lookupKey) && userInput != null)
                {
                    if (userInput.TryGetValue(lookupKey, out var visible))
                    {
                        copy.visible = visible;
                    }

                    var outlineKey = $"Outline:{lookupKey}";
                    if (userInput.TryGetValue(outlineKey, out var outlineOn))
                    {
                        copy.enableOutline = outlineOn;
                    }
                }

                cfg.meshes.Add(copy);
            }

            if (sceneMeshTemplates != null)
            {
                foreach (var tmpl in sceneMeshTemplates)
                {
                    if (tmpl?.outlineTarget != null && !cfg.additionalOutlineTargets.Contains(tmpl.outlineTarget.transform))
                    {
                        cfg.additionalOutlineTargets.Add(tmpl.outlineTarget.transform);
                    }
                }
            }

            return cfg;
        }

        void OnDestroy()
        {
            // clear singleton reference and dispose the ReactiveProperty
            if (Instance == this) Instance = null;
            _sceneConfig.Dispose();
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (sceneMeshTemplates == null) return;
            var keys = new HashSet<string>();
            foreach (var m in sceneMeshTemplates)
            {
                if (m == null) continue;
                var k = !string.IsNullOrEmpty(m.Key) ? m.Key : (m.renderer != null ? m.renderer.gameObject.name : null);
                if (string.IsNullOrEmpty(k)) continue;
                if (!keys.Add(k))
                {
                    Debug.LogWarning($"VisualizationProcessor: Duplicate template key detected: {k}", this);
                }
            }
        }
#endif
    }
}


[Serializable]
public class HRApopSceneConfig
{
    [Serializable]
    public class MeshState
    {
        [Tooltip("Optional custom mapping key used to match UI toggles. If empty, renderer.gameObject.name is used.")]
        public string Key;                // Optional explicit mapping key

        [Tooltip("Mesh renderer to control")]
        public Renderer renderer;        // Mesh renderer to control

        [Tooltip("Show / hide mesh (true = visible)")]
        public bool visible = true;      // Show / hide mesh

        [Tooltip("Whether outline should be active")]
        public bool enableOutline = false; // Whether outline should be active

        [Tooltip("Optional: where to activate outline (defaults to renderer.gameObject)")]
        public GameObject outlineTarget; // Optional: where to activate outline
    }

    // All mesh visibility + outline instructions
    public List<MeshState> meshes = new List<MeshState>();

    // Optional: additional transforms where outlines should be activated
    public List<Transform> additionalOutlineTargets = new List<Transform>();
}
