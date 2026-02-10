using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

/// <summary>
/// Builds AS_Name_ListEntry UI rows based on PlayerPrefs + cell summary data.
/// Uses "AS Label" as the unique identifier (mapped from CellSummaryDTO.Tool).
/// </summary>
public class ASListBuilder : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CellSummaryBridge cellSummaryBridge;

    [Header("Prefab")]
    [SerializeField] private GameObject asNameListEntryPrefab;

    private const string ORGAN_PREF_KEY = "Organ";
    private const string SEX_PREF_KEY   = "Sex";

    private void Start()
    {
        BuildList();
    }

    public void BuildList()
    {
        if (cellSummaryBridge == null)
        {
            Debug.LogError("CellSummaryBridge not assigned.");
            return;
        }

        if (asNameListEntryPrefab == null)
        {
            Debug.LogError("AS_Name_ListEntry prefab not assigned.");
            return;
        }

        string organ = PlayerPrefs.GetString(ORGAN_PREF_KEY, "heart");
        string sex   = PlayerPrefs.GetString(SEX_PREF_KEY, "Female");

        // --------------------------------------------------
        // 1. Filter summaries by Organ + Sex
        // --------------------------------------------------

        IEnumerable<CellSummaryDTO> filteredSummaries =
            cellSummaryBridge.GetCellSummaries()
                .Where(e =>
                    string.Equals(e.Organ, organ, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Sex,   sex,   StringComparison.OrdinalIgnoreCase));

        // --------------------------------------------------
        // 2. Collect unique AS Labels
        //    (AS Label is represented by CellSummaryDTO.Tool)
        // --------------------------------------------------

        List<string> uniqueAsLabels =
            filteredSummaries
                .Select(e => e.AsLabel?.Trim())   // AS Label
                .Where(label => !string.IsNullOrEmpty(label))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(label => label)
                .ToList();


        // --------------------------------------------------
        // 3. Clear existing children
        // --------------------------------------------------

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        // --------------------------------------------------
        // 4. Instantiate AS_Name_ListEntry rows
        // --------------------------------------------------

        foreach (string asLabel in uniqueAsLabels)
        {
            GameObject entry = Instantiate(asNameListEntryPrefab, transform);

            TMP_Text text = entry.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
            {
                text.text = asLabel;
            }
            else
            {
                Debug.LogWarning(
                    $"AS_Name_ListEntry prefab is missing a TMP_Text component. AS Label: {asLabel}"
                );
            }
        }
    }
}
