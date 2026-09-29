using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Visualizes mean B expression values of a gene across anatomical structures. Subscribes to GeneQueryInput.OnGeneQuery; Show(gene) can also be called directly.
    /// </summary>
    public class AsBExpressionVisualizer : MonoBehaviour
    {

        [Header("Data")]
        [SerializeField] private SOAsBMeanExpressions asBMeanExpressions;
        [SerializeField] private SORuiReferenceData ruiReferenceData;

        void OnEnable()
        {
            if (GeneQueryInput.Instance == null)
            {
                Debug.LogError($"{nameof(AsBExpressionVisualizer)}: no {nameof(GeneQueryInput)} in the scene", this);
                return;
            }
            GeneQueryInput.Instance.OnGeneQuery += Show;
        }

        void OnDisable()
        {
            // Instance may already be destroyed during scene teardown
            if (GeneQueryInput.Instance != null) GeneQueryInput.Instance.OnGeneQuery -= Show;
        }

        public void Show(string gene)
        {
            var rows = asBMeanExpressions.GetExpressionsForGene(gene);
            if (rows.Count == 0)
            {
                Debug.Log($"No AS B expressions found for gene '{gene}'");
                return;
            }

            // TODO: find the AS nodes via ruiReferenceData and color/scale them by meanExpression
            Debug.Log($"Found {rows.Count} AS for gene '{gene}'");
            foreach (var row in rows)
            {
                Debug.Log($"{row.asLabel} ({row.asId}): {row.meanExpression}");
            }
        }
    }
}
