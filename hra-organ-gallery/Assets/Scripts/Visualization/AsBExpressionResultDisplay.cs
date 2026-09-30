using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Lists the AS of the picked organ with their mean B expression for the queried gene, highest first. Subscribes to OrganGeneQuery.OnResult, so it shows the same rows as AsBExpressionVisualizer; with the same colorValues asset, each label gets the color of its mesh.
    /// </summary>
    public class AsBExpressionResultDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text displayText;

        [Tooltip("Optional: colors each label like AsBExpressionVisualizer colors its mesh")]
        [SerializeField] private SOColorValues colorValues;
        [SerializeField] private string defaultMessage = "Type in a Gene";

        void OnEnable()
        {
            if (OrganGeneQuery.Instance == null)
            {
                Debug.LogError($"{nameof(AsBExpressionResultDisplay)}: no {nameof(OrganGeneQuery)} in the scene", this);
                return;
            }
            OrganGeneQuery.Instance.OnResult += UpdateDisplay;
            OrganGeneQuery.Instance.OnReset += ClearDisplay;
            // Catch up if a result was raised before this component was enabled
            if (OrganGeneQuery.Instance.CurrentResult != null) UpdateDisplay(OrganGeneQuery.Instance.CurrentResult);
        }

        void OnDisable()
        {
            // Instance may already be destroyed during scene teardown
            if (OrganGeneQuery.Instance != null)
            {
                OrganGeneQuery.Instance.OnResult -= UpdateDisplay;
                OrganGeneQuery.Instance.OnReset -= ClearDisplay;
            }
        }

        private void Awake()
        {
            ClearDisplay();
        }

        private void ClearDisplay() => displayText.text = defaultMessage;

        private void UpdateDisplay(OrganGeneQueryResult result)
        {
            if (result.Organ == null)
            {
                displayText.text = $"Gene '{result.Gene}': pick an organ to see its AS B expressions";
                return;
            }
            if (result.Rows.Count == 0)
            {
                displayText.text = $"No AS B expressions found for gene '{result.Gene}' in {result.Organ.Tooltip} ({result.TotalRowCount} across all organs)";
                return;
            }

            bool useColors = colorValues != null && colorValues.values.Count > 0;
            var text = new StringBuilder($"<b>{result.Gene}</b> in {result.Organ.Tooltip} ({result.Rows.Count} AS)\n");
            foreach (var row in result.Rows.OrderByDescending(r => r.meanExpression))
            {
                string line = $"{row.asLabel}: {row.meanExpression:0.###}";
                if (useColors)
                {
                    string hex = ColorUtility.ToHtmlStringRGB(colorValues.Evaluate(result.Normalize(row.meanExpression)));
                    line = $"<color=#{hex}>{line}</color>";
                }
                text.AppendLine(line);
            }
            displayText.text = text.ToString();
        }
    }
}
