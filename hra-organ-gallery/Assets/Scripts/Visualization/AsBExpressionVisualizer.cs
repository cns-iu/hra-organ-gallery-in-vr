using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Visualizes mean B expression values of a gene across the anatomical structures of the picked organ. Subscribes to OrganGeneQuery.OnResult; Show(result) can also be called directly.
    /// </summary>
    public class AsBExpressionVisualizer : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private SORuiReferenceData ruiReferenceData;

        void OnEnable()
        {
            if (OrganGeneQuery.Instance == null)
            {
                Debug.LogError($"{nameof(AsBExpressionVisualizer)}: no {nameof(OrganGeneQuery)} in the scene", this);
                return;
            }
            OrganGeneQuery.Instance.OnResult += Show;
        }

        void OnDisable()
        {
            // Instance may already be destroyed during scene teardown
            if (OrganGeneQuery.Instance != null) OrganGeneQuery.Instance.OnResult -= Show;
        }

        public void Show(OrganGeneQueryResult result)
        {
            if (result.Organ == null)
            {
                Debug.Log($"Gene '{result.Gene}': pick an organ to see its AS B expressions");
                return;
            }
            if (result.Rows.Count == 0)
            {
                Debug.Log($"No AS B expressions found for gene '{result.Gene}' in {result.Organ.Tooltip} ({result.TotalRowCount} across all organs)");
                return;
            }

            // TODO: find the AS nodes via ruiReferenceData and color/scale them by meanExpression
            Debug.Log($"Found {result.Rows.Count} AS for gene '{result.Gene}' in {result.Organ.Tooltip}");
            foreach (var row in result.Rows)
            {
                Debug.Log($"{row.asLabel} ({row.asId}): {row.meanExpression}");
            }
        }
    }
}
