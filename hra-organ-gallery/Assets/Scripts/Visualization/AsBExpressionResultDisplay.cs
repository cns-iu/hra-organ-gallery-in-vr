using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace HRAOrganGallery
{
    public class AsBExpressionResultDisplay : MonoBehaviour
    {
        [SerializeField] private SOAsBMeanExpressions asBMeanExpressions;
        [SerializeField] private TMP_Text displayText;

        void OnEnable()
        {
            GeneQueryInput.Instance.OnGeneQuery += UpdateDisplay;
        }

        void OnDisable()
        {
            GeneQueryInput.Instance.OnGeneQuery -= UpdateDisplay;
        }

        private void UpdateDisplay(string gene)
        {
            var rows = asBMeanExpressions.GetExpressionsForGene(gene);
            if (rows.Count == 0)
            {
                Debug.Log($"No AS B expressions found for gene '{gene}'");
                return;
            }

            // TODO: find the AS nodes via ruiReferenceData and color/scale them by meanExpression
            Debug.Log($"Found {rows.Count} AS for gene '{gene}'");
            displayText.text = String.Empty;
            foreach (var row in rows)
            {

                displayText.text += row.asLabel + ", ";
            }
        }
    }
}
