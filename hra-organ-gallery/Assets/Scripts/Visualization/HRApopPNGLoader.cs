using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Data
{
    /// <summary>
    /// Loads PNG images from Resources/r03-png folder based on selected annotation tools.
    /// Handles multiselect tool checkboxes and loads corresponding PNGs.
    /// </summary>
    public class HRApopPNGLoader : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
            OnPNGsLoaded = null;
        }

        public static HRApopPNGLoader Instance;

        /// <summary>
        /// Event fired when PNGs are loaded or updated.
        /// Parameters: Dictionary of tool -> Texture2D, List of selected tools
        /// </summary>
        public static event Action<Dictionary<string, Texture2D>, List<string>> OnPNGsLoaded;

        [Header("Tool Checkboxes")]
        [SerializeField] private List<Toggle> toolCheckboxes = new List<Toggle>();
        
        [Header("Tool Mapping")]
        [SerializeField] private List<ToolCheckboxMapping> toolMappings = new List<ToolCheckboxMapping>();

        [Header("Resources Path")]
        [SerializeField] private string resourcesPath = "r03-png";

        // Cache of loaded textures
        private Dictionary<string, Texture2D> loadedTextures = new Dictionary<string, Texture2D>();
        
        // Currently selected tools
        private List<string> selectedTools = new List<string>();

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            // Subscribe to tool checkbox changes
            SubscribeToToolCheckboxes();
            
            // Subscribe to scene data initialization to load PNGs when data is ready
            HRApopSceneDataManager.OnSceneDataInitialized += OnSceneDataInitialized;
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            UnsubscribeFromToolCheckboxes();
            HRApopSceneDataManager.OnSceneDataInitialized -= OnSceneDataInitialized;
            
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Subscribes to all tool checkbox value changes.
        /// </summary>
        private void SubscribeToToolCheckboxes()
        {
            foreach (var mapping in toolMappings)
            {
                if (mapping.checkbox != null)
                {
                    mapping.checkbox.onValueChanged.AddListener((bool isOn) => OnToolCheckboxChanged(mapping.toolName, isOn));
                }
            }

            // Also handle direct checkbox list if provided
            foreach (var checkbox in toolCheckboxes)
            {
                if (checkbox != null)
                {
                    // Try to get tool name from checkbox name or component
                    string toolName = GetToolNameFromCheckbox(checkbox);
                    if (!string.IsNullOrEmpty(toolName))
                    {
                        checkbox.onValueChanged.AddListener((bool isOn) => OnToolCheckboxChanged(toolName, isOn));
                    }
                }
            }
        }

        /// <summary>
        /// Unsubscribes from all tool checkbox value changes.
        /// </summary>
        private void UnsubscribeFromToolCheckboxes()
        {
            foreach (var mapping in toolMappings)
            {
                if (mapping.checkbox != null)
                {
                    mapping.checkbox.onValueChanged.RemoveAllListeners();
                }
            }

            foreach (var checkbox in toolCheckboxes)
            {
                if (checkbox != null)
                {
                    checkbox.onValueChanged.RemoveAllListeners();
                }
            }
        }

        /// <summary>
        /// Gets tool name from checkbox. Tries checkbox name first, then looks for ToolCheckboxMapping.
        /// </summary>
        private string GetToolNameFromCheckbox(Toggle checkbox)
        {
            // Check if checkbox is in mappings
            var mapping = toolMappings.FirstOrDefault(m => m.checkbox == checkbox);
            if (mapping != null)
            {
                return mapping.toolName;
            }

            // Try to extract from checkbox name (e.g., "AzimuthToggle" -> "azimuth")
            string checkboxName = checkbox.name.ToLower();
            if (checkboxName.Contains("azimuth"))
                return "azimuth";
            if (checkboxName.Contains("celltypist"))
                return "celltypist";

            return "";
        }

        /// <summary>
        /// Called when a tool checkbox value changes.
        /// </summary>
        private void OnToolCheckboxChanged(string toolName, bool isOn)
        {
            if (isOn)
            {
                if (!selectedTools.Contains(toolName))
                {
                    selectedTools.Add(toolName);
                }
            }
            else
            {
                selectedTools.Remove(toolName);
            }

            // Reload PNGs for all selected tools
            LoadPNGsForSelectedTools();
        }

        /// <summary>
        /// Called when scene data is initialized. Loads PNGs for currently selected tools.
        /// </summary>
        private void OnSceneDataInitialized(string organId, string organName, string sex)
        {
            // Load PNGs for currently selected tools
            LoadPNGsForSelectedTools();
        }

        /// <summary>
        /// Loads PNGs for all currently selected tools.
        /// </summary>
        public void LoadPNGsForSelectedTools()
        {
            if (HRApopSceneDataManager.Instance == null)
            {
                Debug.LogWarning("HRApopPNGLoader: HRApopSceneDataManager.Instance is null. Cannot load PNGs.");
                return;
            }

            // Clear previous loaded textures for unselected tools
            var toolsToRemove = loadedTextures.Keys.Where(tool => !selectedTools.Contains(tool)).ToList();
            foreach (var tool in toolsToRemove)
            {
                if (loadedTextures[tool] != null)
                {
                    Destroy(loadedTextures[tool]);
                }
                loadedTextures.Remove(tool);
            }

            // Load PNGs for selected tools
            Dictionary<string, Texture2D> newTextures = new Dictionary<string, Texture2D>();
            
            Debug.Log("\n=== HRApopPNGLoader: Loading PNGs for selected tools ===");
            Debug.Log($"Number of selected tools: {selectedTools.Count}");
            Debug.Log($"Selected tools: {string.Join(", ", selectedTools)}");
            
            foreach (string tool in selectedTools)
            {
                // Build filename and print path (for testing)
                string filename = BuildPNGFilename(tool);
                if (!string.IsNullOrEmpty(filename))
                {
                    string resourcePath = $"{resourcesPath}/{filename}";
                    Debug.Log($"\nTool: {tool}");
                    Debug.Log($"  Filename: {filename}");
                    Debug.Log($"  Full Resources Path: {resourcePath}");
                    Debug.Log($"  Would load from: Resources/{resourcePath}");
                }
                else
                {
                    Debug.LogWarning($"\nTool: {tool} - Could not build filename!");
                }

                // COMMENTED OUT FOR TESTING - Actual texture loading
                /*
                Texture2D texture = LoadPNGForTool(tool);
                if (texture != null)
                {
                    newTextures[tool] = texture;
                    loadedTextures[tool] = texture;
                }
                */
            }

            Debug.Log("=== End PNG loading info ===\n");

            // Fire event with loaded textures (empty for now during testing)
            // COMMENTED OUT FOR TESTING
            /*
            if (newTextures.Count > 0)
            {
                OnPNGsLoaded?.Invoke(newTextures, new List<string>(selectedTools));
            }
             */
        }

        /// <summary>
        /// Loads PNG for a specific tool.
        /// </summary>
        private Texture2D LoadPNGForTool(string tool)
        {
            if (HRApopSceneDataManager.Instance == null)
            {
                Debug.LogWarning("HRApopPNGLoader: HRApopSceneDataManager.Instance is null.");
                return null;
            }

            // Build filename
            string filename = BuildPNGFilename(tool);
            if (string.IsNullOrEmpty(filename))
            {
                Debug.LogWarning($"HRApopPNGLoader: Could not build filename for tool: {tool}");
                return null;
            }

            // Build full resources path (without extension)
            string resourcePath = $"{resourcesPath}/{filename}";

            // Load texture from Resources
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            
            if (texture == null)
            {
                Debug.LogWarning($"HRApopPNGLoader: Could not load PNG from Resources path: {resourcePath}");
                return null;
            }

            Debug.Log($"HRApopPNGLoader: Successfully loaded PNG: {resourcePath}");
            return texture;
        }

        /// <summary>
        /// Builds PNG filename based on current scene data and tool.
        /// Format: {reference_organ}--{UBERON_ID}--{organ_name}--{tool}
        /// Example: 3d-vh-f--UBERON_0000948--heart--azimuth
        /// </summary>
        private string BuildPNGFilename(string tool)
        {
            var manager = HRApopSceneDataManager.Instance;
            if (manager == null)
                return "";

            // Use reference_organ directly (e.g., "3d-vh-f")
            string referenceOrgan = manager.CurrentReferenceOrgan;
            if (string.IsNullOrEmpty(referenceOrgan))
            {
                Debug.LogWarning("HRApopPNGLoader: Reference organ is empty.");
                return "";
            }

            // Get UBERON ID directly (already in format like "UBERON_0000948")
            string uberonId = manager.CurrentOrganId;
            if (string.IsNullOrEmpty(uberonId))
            {
                Debug.LogWarning("HRApopPNGLoader: Organ ID (UBERON ID) is empty.");
                return "";
            }

            // Get organ name (lowercase for filename)
            string organName = manager.CurrentOrganName?.ToLower();
            if (string.IsNullOrEmpty(organName))
            {
                Debug.LogWarning("HRApopPNGLoader: Organ name is empty.");
                return "";
            }

            // Build filename: {reference_organ}--{UBERON_ID}--{organ_name}--{tool}
            string filename = $"{referenceOrgan}--{uberonId}--{organName}--{tool}";
            
            return filename;
        }

        /// <summary>
        /// Gets all currently loaded textures.
        /// </summary>
        public Dictionary<string, Texture2D> GetLoadedTextures()
        {
            return new Dictionary<string, Texture2D>(loadedTextures);
        }

        /// <summary>
        /// Gets currently selected tools.
        /// </summary>
        public List<string> GetSelectedTools()
        {
            return new List<string>(selectedTools);
        }

        /// <summary>
        /// Manually set selected tools and load PNGs.
        /// </summary>
        public void SetSelectedTools(List<string> tools)
        {
            selectedTools = new List<string>(tools);
            LoadPNGsForSelectedTools();
        }
    }

    /// <summary>
    /// Helper class to map checkboxes to tool names.
    /// </summary>
    [Serializable]
    public class ToolCheckboxMapping
    {
        public string toolName;
        public Toggle checkbox;
    }
}

