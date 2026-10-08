using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Data
{
    /// <summary>
    /// Manages scene data initialization for HRApop visualizer.
    /// Filters AsCellSummaries based on PlayerPrefs values (organ_id, organ name, sex)
    /// and provides unique lists of asLabels, tools, and cellLabels.
    /// </summary>
    public class HRApopSceneDataManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
            OnSceneDataInitialized = null;
        }

        public static HRApopSceneDataManager Instance;

        /// <summary>
        /// Event fired when scene data is initialized or updated.
        /// Parameters: organId, organName, sex
        /// </summary>
        public static event Action<string, string, string> OnSceneDataInitialized;

        [Header("Data Source")]
        [SerializeField] private SOHraApiAsCellSummaries asCellSummaries;

        [Header("PlayerPrefs Keys")]
        [SerializeField] private string organIdKey = "organ_id";
        [SerializeField] private string organNameKey = "organ";
        [SerializeField] private string referenceOrganKey = "reference_organ";

        [Header("Filtered Data")]
        [SerializeField] private List<CellSummaryRow> filteredRows = new List<CellSummaryRow>();

        // Public properties for unique lists
        public List<string> UniqueASLabels { get; private set; } = new List<string>();
        public List<string> UniqueTools { get; private set; } = new List<string>();
        public List<string> UniqueCellLabels { get; private set; } = new List<string>();

        // Current filter values
        public string CurrentOrganId { get; private set; }
        public string CurrentOrganName { get; private set; }
        public string CurrentSex { get; private set; }
        public string CurrentReferenceOrgan { get; private set; }
        public string CurrentSexLetter { get; private set; } // "m" or "f"

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Validate ScriptableObject reference
            if (asCellSummaries == null)
            {
                Debug.LogError("HRApopSceneDataManager: SOHraApiAsCellSummaries reference is not set in Inspector!");
            }
        }

        private void Start()
        {
            // Initialize data on scene load
            InitializeSceneData();
        }

        /// <summary>
        /// Initializes scene data by reading PlayerPrefs and filtering the ScriptableObject.
        /// </summary>
        public void InitializeSceneData()
        {
            // Read PlayerPrefs
            string organId = PlayerPrefs.GetString(organIdKey, "");
            string organName = PlayerPrefs.GetString(organNameKey, "");
            string referenceOrgan = PlayerPrefs.GetString(referenceOrganKey, "");
            
            // Try to get sex from reference organ string (e.g., "3d-vh-f" -> "f" -> "Female")
            string sex = "";
            if (!string.IsNullOrEmpty(referenceOrgan))
            {
                sex = ExtractSexFromReferenceOrgan(referenceOrgan);
            }

            if (string.IsNullOrEmpty(organId) || string.IsNullOrEmpty(organName) || string.IsNullOrEmpty(sex))
            {
                Debug.LogWarning($"HRApopSceneDataManager: Missing PlayerPrefs values. " +
                    $"organ_id: '{organId}', organ: '{organName}', sex: '{sex}', reference_organ: '{referenceOrgan}'. " +
                    "Scene data will not be initialized.");
                return;
            }

            // Filter and update data
            FilterAndUpdateData(organId, organName, sex, referenceOrgan);
        }

        /// <summary>
        /// Extracts sex from reference organ string format (e.g., "3d-vh-f" -> "Female", "3d-vh-m" -> "Male").
        /// </summary>
        /// <param name="referenceOrgan">Reference organ string like "3d-vh-f" or "3d-vh-m"</param>
        /// <returns>Sex string ("Female" or "Male") or empty string if not found</returns>
        public string ExtractSexFromReferenceOrgan(string referenceOrgan)
        {
            if (string.IsNullOrEmpty(referenceOrgan))
                return "";

            // Extract sex letter from format like "3d-vh-f" or "3d-vh-m"
            // Pattern: "3d-vh-{sex_letter}" where sex_letter is "f" or "m"
            string lowerRef = referenceOrgan.ToLower();
            
            if (lowerRef.Contains("-f") || lowerRef.EndsWith("f"))
            {
                CurrentSexLetter = "f";
                return "Female";
            }
            else if (lowerRef.Contains("-m") || lowerRef.EndsWith("m"))
            {
                CurrentSexLetter = "m";
                return "Male";
            }

            Debug.LogWarning($"HRApopSceneDataManager: Could not extract sex from reference organ: '{referenceOrgan}'");
            return "";
        }

        /// <summary>
        /// Filters data based on organ_id, organ name, and sex, then updates unique lists.
        /// Can be called manually or via event subscription.
        /// </summary>
        public void FilterAndUpdateData(string organId, string organName, string sex, string referenceOrgan = "")
        {
            if (asCellSummaries == null || asCellSummaries.rows == null)
            {
                Debug.LogError("HRApopSceneDataManager: asCellSummaries or rows is null!");
                return;
            }

            // Store current filter values
            CurrentOrganId = organId;
            CurrentOrganName = organName;
            CurrentSex = sex;
            CurrentReferenceOrgan = referenceOrgan;
            
            // Extract sex letter if reference organ is provided
            if (!string.IsNullOrEmpty(referenceOrgan))
            {
                ExtractSexFromReferenceOrgan(referenceOrgan);
            }

            // Filter rows: match organ_id (exact), organ (case-insensitive), sex (case-insensitive)
            filteredRows = asCellSummaries.rows
                .Where(row =>
                    !string.IsNullOrEmpty(row.organ_id) &&
                    !string.IsNullOrEmpty(row.organ) &&
                    !string.IsNullOrEmpty(row.sex) &&
                    ExtractUberonId(row.organ_id) == organId &&
                    string.Equals(row.organ, organName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(row.sex, sex, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (filteredRows.Count == 0)
            {
                Debug.LogWarning($"HRApopSceneDataManager: No matching rows found for " +
                    $"organ_id='{organId}', organ='{organName}', sex='{sex}'");
                
                // Clear unique lists
                UniqueASLabels.Clear();
                UniqueTools.Clear();
                UniqueCellLabels.Clear();
                return;
            }

            // Extract unique values
            ExtractUniqueLists();

            Debug.Log($"HRApopSceneDataManager: Filtered {filteredRows.Count} rows. " +
                $"Unique ASLabels: {UniqueASLabels.Count}, Tools: {UniqueTools.Count}, CellLabels: {UniqueCellLabels.Count}");

            // Fire event
            OnSceneDataInitialized?.Invoke(organId, organName, sex);
        }

        /// <summary>
        /// Extracts unique lists from filtered rows.
        /// </summary>
        private void ExtractUniqueLists()
        {
            // Get unique asLabels (datatypes)
            UniqueASLabels = filteredRows
                .Where(row => !string.IsNullOrEmpty(row.asLabel))
                .Select(row => row.asLabel)
                .Distinct()
                .OrderBy(label => label)
                .ToList();

            // Get unique tools
            UniqueTools = filteredRows
                .Where(row => !string.IsNullOrEmpty(row.tool))
                .Select(row => row.tool)
                .Distinct()
                .OrderBy(tool => tool)
                .ToList();

            // Get unique cellLabels
            UniqueCellLabels = filteredRows
                .Where(row => !string.IsNullOrEmpty(row.cellLabel))
                .Select(row => row.cellLabel)
                .Distinct()
                .OrderBy(label => label)
                .ToList();
        }

        /// <summary>
        /// Gets all filtered rows. Useful for additional processing.
        /// </summary>
        public List<CellSummaryRow> GetFilteredRows()
        {
            return new List<CellSummaryRow>(filteredRows);
        }

        /// <summary>
        /// Gets filtered rows for a specific tool.
        /// </summary>
        public List<CellSummaryRow> GetFilteredRowsForTool(string tool)
        {
            return filteredRows
                .Where(row => string.Equals(row.tool, tool, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Gets filtered rows for a specific asLabel (datatype).
        /// </summary>
        public List<CellSummaryRow> GetFilteredRowsForASLabel(string asLabel)
        {
            return filteredRows
                .Where(row => string.Equals(row.asLabel, asLabel, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Extracts UBERON ID from full organ_id URL.
        /// Example: "http://purl.obolibrary.org/obo/UBERON_0000948" -> "UBERON_0000948"
        /// </summary>
        public string ExtractUberonId(string organId)
        {
            if (string.IsNullOrEmpty(organId))
                return "";

            int lastSlash = organId.LastIndexOf('/');
            return lastSlash >= 0 ? organId.Substring(lastSlash + 1) : organId;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}

