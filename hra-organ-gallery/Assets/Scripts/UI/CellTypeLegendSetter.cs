using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HRAOrganGallery; 

public class CellTypeLegendSetter : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject cellTypeListItemPrefab;

    [Header("Resources")]
    [SerializeField] private string resourcesBasePath = "ColorSchemes/HRApop";

    private void Awake()
    {
        string organ = PlayerPrefs.GetString("organ", "heart");

        // if (!PlayerPrefs.HasKey("organ"))
        //     Debug.LogWarning("Organ not set in PlayerPrefs, defaulting to heart");
        
        string sex = PlayerPrefs.GetString("sex", "female");

        // if (!PlayerPrefs.HasKey("sex"))
        //     Debug.LogWarning("Sex not set in PlayerPrefs, defaulting to female");

        LoadAndPopulateLegend(organ, sex);
    }

    private void LoadAndPopulateLegend(string organ, string sex)
    {
        //Using Azimuth for now, because color schemes are the consistent across all annotation tools for each organ + sex combination
        string assetName = $"{organ}_{sex}_azimuth"; 
        string fullPath = $"{resourcesBasePath}/{assetName}";

        SOCellTypeColorMap colorMap =
            Resources.Load<SOCellTypeColorMap>(fullPath);

        if (colorMap == null)
        {
            Debug.LogError($"SOCellTypeColorMap not found at Resources/{fullPath}");
            return;
        }

        ClearContent();
        PopulateContent(colorMap);
    }

    private void ClearContent()
    {
        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            Destroy(contentParent.GetChild(i).gameObject);
        }
    }

    private void PopulateContent(SOCellTypeColorMap colorMap)
    {
        foreach (var pair in colorMap.values)
        {
            GameObject item =
                Instantiate(cellTypeListItemPrefab, contentParent);

            // Set cell type text
            TMP_Text text =
                item.GetComponentInChildren<TMP_Text>(true);

            if (text != null)
                text.text = pair.cellType; 

            // Set legend color
            SpriteRenderer sr = item.GetComponentInChildren<SpriteRenderer>(true);

            if (sr != null)
                sr.color = pair.color;
        }
    }
}
