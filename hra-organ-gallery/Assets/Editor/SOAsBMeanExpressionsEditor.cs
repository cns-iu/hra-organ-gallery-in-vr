using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Lightweight inspector for SOAsBMeanExpressions. The default inspector builds a SerializedProperty
    /// for every field of every row (~150k rows), which freezes the editor. This one shows a summary and
    /// a filtered, paged, read-only view of the rows instead.
    /// </summary>
    [CustomEditor(typeof(SOAsBMeanExpressions))]
    public class SOAsBMeanExpressionsEditor : Editor
    {
        private const int PageSize = 50;

        private string filter = "";
        private int page;
        private List<AsBMeanExpressionRow> filtered;
        private int asCount = -1, geneCount = -1;

        private SOAsBMeanExpressions Data => (SOAsBMeanExpressions)target;

        private void OnEnable()
        {
            filtered = null;
            asCount = geneCount = -1;
        }

        public override void OnInspectorGUI()
        {
            var rows = Data.rows;

            if (asCount < 0)
            {
                var asIds = new HashSet<string>();
                var genes = new HashSet<string>();
                foreach (var row in rows)
                {
                    asIds.Add(row.asId);
                    genes.Add(row.geneId);
                }
                asCount = asIds.Count;
                geneCount = genes.Count;
            }

            EditorGUILayout.LabelField("Rows", rows.Count.ToString());
            EditorGUILayout.LabelField("Anatomical structures", asCount.ToString());
            EditorGUILayout.LabelField("Genes", geneCount.ToString());
            EditorGUILayout.Space();

            EditorGUI.BeginChangeCheck();
            filter = EditorGUILayout.TextField("Filter (AS or gene)", filter);
            if (EditorGUI.EndChangeCheck() || filtered == null)
            {
                filtered = string.IsNullOrWhiteSpace(filter) ? rows : rows.FindAll(Matches);
                page = 0;
            }

            int pageCount = Mathf.Max(1, Mathf.CeilToInt(filtered.Count / (float)PageSize));
            page = Mathf.Clamp(page, 0, pageCount - 1);

            EditorGUILayout.BeginHorizontal();
            GUI.enabled = page > 0;
            if (GUILayout.Button("<", GUILayout.Width(30))) page--;
            GUI.enabled = true;
            GUILayout.Label($"Page {page + 1} / {pageCount}  ({filtered.Count} rows)", EditorStyles.centeredGreyMiniLabel);
            GUI.enabled = page < pageCount - 1;
            if (GUILayout.Button(">", GUILayout.Width(30))) page++;
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();

            int end = Mathf.Min(filtered.Count, (page + 1) * PageSize);
            for (int i = page * PageSize; i < end; i++)
            {
                var row = filtered[i];
                EditorGUILayout.LabelField($"{row.asLabel} ({row.asId})", $"{row.geneLabel}  {row.ensemblId}  {row.meanExpression:0.###}");
            }
        }

        private bool Matches(AsBMeanExpressionRow row)
        {
            return Contains(row.asId) || Contains(row.asLabel) || Contains(row.geneId) || Contains(row.geneLabel) || Contains(row.ensemblId);
        }

        private bool Contains(string value)
        {
            return value != null && value.IndexOf(filter, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
