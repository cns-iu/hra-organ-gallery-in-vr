using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Data;

/// <summary>
/// Test script for HRApopPNGLoader.
/// Sets PlayerPrefs, programmatically controls tool checkboxes, and logs which images are being fetched.
/// </summary>
public class HRApopPNGLoaderTest : MonoBehaviour
{
    [Header("Test Configuration")]
    [SerializeField] private float initialDelay = 1f;
    [SerializeField] private float uncheckDelay = 3f;
    
    [Header("Tool Checkboxes (Auto-populated or manually assign)")]
    [SerializeField] private List<Toggle> testToolCheckboxes = new List<Toggle>();

    private HRApopPNGLoader pngLoader;
    private HRApopSceneDataManager dataManager;
    private List<string> allTools = new List<string> { "azimuth", "celltypist" };
    private bool hasInitialized = false;

    private void Awake()
    {
        // Set PlayerPrefs for testing
        // Note: Using the keys that HRApopSceneDataManager expects
        // organ_id is directly the UBERON ID (e.g., "UBERON_0000948"), not the full URL
        PlayerPrefs.SetString("organ_id", "UBERON_0000948");
        PlayerPrefs.SetString("organ", "heart"); // HRApopSceneDataManager uses "organ" key
        PlayerPrefs.SetString("reference_organ", "3d-vh-f"); // HRApopSceneDataManager uses "reference_organ" key
        
        Debug.Log("=== HRApopPNGLoaderTest: PlayerPrefs Set ===");
        Debug.Log($"organ_id: {PlayerPrefs.GetString("organ_id")}");
        Debug.Log($"organ: {PlayerPrefs.GetString("organ")}");
        Debug.Log($"reference_organ: {PlayerPrefs.GetString("reference_organ")}");
    }

    private void Start()
    {
        // Wait a frame for other components to initialize
        StartCoroutine(InitializeTest());
    }

    private IEnumerator InitializeTest()
    {
        // Wait for initial delay
        yield return new WaitForSeconds(initialDelay);

        // Get references
        dataManager = HRApopSceneDataManager.Instance;
        pngLoader = HRApopPNGLoader.Instance;

        if (dataManager == null)
        {
            Debug.LogError("HRApopPNGLoaderTest: HRApopSceneDataManager.Instance is null!");
            yield break;
        }

        if (pngLoader == null)
        {
            Debug.LogError("HRApopPNGLoaderTest: HRApopPNGLoader.Instance is null!");
            yield break;
        }

        // Subscribe to PNG loaded events
        HRApopPNGLoader.OnPNGsLoaded += OnPNGsLoaded;

        // Wait for data manager to initialize
        yield return new WaitForSeconds(0.5f);

        // Debug all unique data calculated by HRApopSceneDataManager
        DebugUniqueData();

        // Find tool checkboxes if not assigned
        if (testToolCheckboxes.Count == 0)
        {
            FindToolCheckboxes();
        }

        // Test 1: Check all tools initially
        Debug.Log("\n=== TEST 1: Checking ALL annotation tools ===");
        CheckAllTools();

        // Wait before unchecking
        yield return new WaitForSeconds(uncheckDelay);

        // Test 2: Uncheck one tool
        Debug.Log("\n=== TEST 2: Unchecking 'celltypist' tool ===");
        UncheckTool("celltypist");
    }

    /// <summary>
    /// Debugs all unique data calculated by HRApopSceneDataManager.
    /// </summary>
    private void DebugUniqueData()
    {
        if (dataManager == null)
        {
            Debug.LogWarning("HRApopPNGLoaderTest: Cannot debug unique data - dataManager is null!");
            return;
        }

        Debug.Log("\n=== HRApopSceneDataManager: Unique Data ===");
        
        // Current filter values
        Debug.Log($"Current Filter Values:");
        Debug.Log($"  - Organ ID: {dataManager.CurrentOrganId}");
        Debug.Log($"  - Organ Name: {dataManager.CurrentOrganName}");
        Debug.Log($"  - Sex: {dataManager.CurrentSex}");
        Debug.Log($"  - Reference Organ: {dataManager.CurrentReferenceOrgan}");
        Debug.Log($"  - Sex Letter: {dataManager.CurrentSexLetter}");

        // Unique AS Labels (datatypes)
        Debug.Log($"\nUnique AS Labels (Datatypes): {dataManager.UniqueASLabels.Count}");
        if (dataManager.UniqueASLabels.Count > 0)
        {
            for (int i = 0; i < dataManager.UniqueASLabels.Count; i++)
            {
                Debug.Log($"  [{i + 1}] {dataManager.UniqueASLabels[i]}");
            }
        }
        else
        {
            Debug.LogWarning("  No unique AS Labels found!");
        }

        // Unique Tools
        Debug.Log($"\nUnique Tools: {dataManager.UniqueTools.Count}");
        if (dataManager.UniqueTools.Count > 0)
        {
            for (int i = 0; i < dataManager.UniqueTools.Count; i++)
            {
                Debug.Log($"  [{i + 1}] {dataManager.UniqueTools[i]}");
            }
        }
        else
        {
            Debug.LogWarning("  No unique Tools found!");
        }

        Debug.Log("=== End Unique Data ===\n");
    }

    /// <summary>
    /// Finds tool checkboxes in the scene if not manually assigned.
    /// </summary>
    private void FindToolCheckboxes()
    {
        // Try to find checkboxes by name or tag
        Toggle[] allToggles = FindObjectsOfType<Toggle>();
        
        foreach (Toggle toggle in allToggles)
        {
            string toggleName = toggle.name.ToLower();
            if (toggleName.Contains("azimuth") || toggleName.Contains("celltypist") || toggleName.Contains("tool"))
            {
                if (!testToolCheckboxes.Contains(toggle))
                {
                    testToolCheckboxes.Add(toggle);
                    Debug.Log($"HRApopPNGLoaderTest: Found tool checkbox: {toggle.name}");
                }
            }
        }

        // If still no checkboxes found, try to get them from PNG loader's mappings
        if (testToolCheckboxes.Count == 0 && pngLoader != null)
        {
            // Use reflection or create checkboxes programmatically
            Debug.LogWarning("HRApopPNGLoaderTest: No tool checkboxes found. Creating test checkboxes programmatically.");
            CreateTestCheckboxes();
        }
    }

    /// <summary>
    /// Creates test checkboxes programmatically if none are found.
    /// </summary>
    private void CreateTestCheckboxes()
    {
        GameObject checkboxParent = new GameObject("TestToolCheckboxes");
        checkboxParent.transform.SetParent(transform);

        foreach (string tool in allTools)
        {
            GameObject checkboxObj = new GameObject($"Toggle_{tool}");
            checkboxObj.transform.SetParent(checkboxParent.transform);
            
            Toggle toggle = checkboxObj.AddComponent<Toggle>();
            toggle.isOn = false; // Start unchecked
            
            testToolCheckboxes.Add(toggle);
            Debug.Log($"HRApopPNGLoaderTest: Created test checkbox for tool: {tool}");
        }
    }

    /// <summary>
    /// Checks all annotation tools programmatically.
    /// </summary>
    private void CheckAllTools()
    {
        Debug.Log("HRApopPNGLoaderTest: Checking all tools...");
        
        foreach (string tool in allTools)
        {
            SetToolCheckbox(tool, true);
        }

        // Also manually trigger PNG loading if checkboxes aren't connected
        if (testToolCheckboxes.Count == 0 || !AreCheckboxesConnected())
        {
            Debug.Log("HRApopPNGLoaderTest: Checkboxes not connected to PNG loader. Manually triggering load.");
            pngLoader.SetSelectedTools(allTools);
        }
    }

    /// <summary>
    /// Unchecks a specific tool.
    /// </summary>
    private void UncheckTool(string tool)
    {
        SetToolCheckbox(tool, false);
        
        // Manually update selected tools if checkboxes aren't connected
        if (testToolCheckboxes.Count == 0 || !AreCheckboxesConnected())
        {
            List<string> remainingTools = new List<string>(allTools);
            remainingTools.Remove(tool);
            Debug.Log($"HRApopPNGLoaderTest: Manually updating selected tools. Remaining: {string.Join(", ", remainingTools)}");
            pngLoader.SetSelectedTools(remainingTools);
        }
    }

    /// <summary>
    /// Sets a tool checkbox programmatically.
    /// </summary>
    private void SetToolCheckbox(string tool, bool isOn)
    {
        Toggle checkbox = FindCheckboxForTool(tool);
        if (checkbox != null)
        {
            checkbox.isOn = isOn;
            Debug.Log($"HRApopPNGLoaderTest: Set {tool} checkbox to {(isOn ? "ON" : "OFF")}");
        }
        else
        {
            Debug.LogWarning($"HRApopPNGLoaderTest: Could not find checkbox for tool: {tool}");
        }
    }

    /// <summary>
    /// Finds checkbox for a specific tool.
    /// </summary>
    private Toggle FindCheckboxForTool(string tool)
    {
        foreach (Toggle toggle in testToolCheckboxes)
        {
            if (toggle == null) continue;
            
            string toggleName = toggle.name.ToLower();
            if (toggleName.Contains(tool.ToLower()))
            {
                return toggle;
            }
        }
        return null;
    }

    /// <summary>
    /// Checks if checkboxes are properly connected to the PNG loader.
    /// </summary>
    private bool AreCheckboxesConnected()
    {
        // Check if any checkbox has listeners (indicating they're connected)
        foreach (Toggle toggle in testToolCheckboxes)
        {
            if (toggle != null && toggle.onValueChanged.GetPersistentEventCount() > 0)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Called when PNGs are loaded.
    /// </summary>
    private void OnPNGsLoaded(Dictionary<string, Texture2D> textures, List<string> tools)
    {
        Debug.Log("\n=== PNGs LOADED EVENT ===");
        Debug.Log($"Number of tools selected: {tools.Count}");
        Debug.Log($"Tools: {string.Join(", ", tools)}");
        Debug.Log($"Number of textures loaded: {textures.Count}");

        foreach (var kvp in textures)
        {
            string tool = kvp.Key;
            Texture2D texture = kvp.Value;
            
            if (texture != null)
            {
                Debug.Log($"  ✓ Tool '{tool}': Image loaded successfully");
                Debug.Log($"    - Texture size: {texture.width}x{texture.height}");
                Debug.Log($"    - Texture name: {texture.name}");
                
                // Build expected filename for verification
                string expectedFilename = BuildExpectedFilename(tool);
                Debug.Log($"    - Expected filename: {expectedFilename}");
            }
            else
            {
                Debug.LogWarning($"  ✗ Tool '{tool}': Image failed to load (texture is null)");
            }
        }

        // Check for missing tools
        foreach (string tool in tools)
        {
            if (!textures.ContainsKey(tool))
            {
                Debug.LogWarning($"  ✗ Tool '{tool}': Selected but no texture loaded");
            }
        }

        Debug.Log("=== END PNGs LOADED EVENT ===\n");
    }

    /// <summary>
    /// Builds the expected filename for a tool based on current scene data.
    /// </summary>
    private string BuildExpectedFilename(string tool)
    {
        if (dataManager == null)
            return "N/A (dataManager is null)";

        string referenceOrgan = dataManager.CurrentReferenceOrgan;
        string uberonId = dataManager.CurrentOrganId; // Already in format like "UBERON_0000948"
        string organName = dataManager.CurrentOrganName?.ToLower();

        if (string.IsNullOrEmpty(referenceOrgan) || string.IsNullOrEmpty(uberonId) || string.IsNullOrEmpty(organName))
        {
            return "N/A (missing scene data)";
        }

        return $"{referenceOrgan}--{uberonId}--{organName}--{tool}";
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        HRApopPNGLoader.OnPNGsLoaded -= OnPNGsLoaded;
    }

    // Optional: Add GUI button for manual testing in editor
    private void OnGUI()
    {
        if (!Application.isPlaying) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("HRApopPNGLoader Test", GUI.skin.box);
        
        if (GUILayout.Button("Check All Tools"))
        {
            CheckAllTools();
        }
        
        if (GUILayout.Button("Uncheck Celltypist"))
        {
            UncheckTool("celltypist");
        }
        
        if (GUILayout.Button("Uncheck Azimuth"))
        {
            UncheckTool("azimuth");
        }

        if (dataManager != null)
        {
            GUILayout.Space(10);
            GUILayout.Label($"Organ: {dataManager.CurrentOrganName}");
            GUILayout.Label($"UBERON ID: {dataManager.CurrentOrganId}");
            GUILayout.Label($"Reference Organ: {dataManager.CurrentReferenceOrgan}");
        }

        GUILayout.EndArea();
    }
}

