using System;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A Scriptable Object to capture a CSV file with mean B expression values by anatomical structure (AS)
    /// </summary>
    public class SOAsBMeanExpressions : ScriptableObject
    {
        public List<AsBMeanExpressionRow> rows = new List<AsBMeanExpressionRow>();

        [NonSerialized] private Dictionary<string, List<AsBMeanExpressionRow>> rowsByGene;
        [NonSerialized] private Dictionary<string, List<AsBMeanExpressionRow>> rowsByAs;

        /// <summary>
        /// Returns all rows (one per AS) for a gene, matched case-insensitively by gene label, gene ID, or Ensembl ID (with or without version suffix, e.g., "ENSG00000175899" or "ENSG00000175899.15"). Returns an empty list if there is no match.
        /// </summary>
        public IReadOnlyList<AsBMeanExpressionRow> GetExpressionsForGene(string gene)
        {
            if (string.IsNullOrWhiteSpace(gene)) return Array.Empty<AsBMeanExpressionRow>();
            BuildIndex();
            return rowsByGene.TryGetValue(gene.Trim(), out var result) ? (IReadOnlyList<AsBMeanExpressionRow>)result : Array.Empty<AsBMeanExpressionRow>();
        }

        /// <summary>
        /// Returns all rows (one per gene) for an AS ID (e.g., "FMA:14487"). Returns an empty list if there is no match.
        /// </summary>
        public IReadOnlyList<AsBMeanExpressionRow> GetExpressionsForAs(string asId)
        {
            if (string.IsNullOrWhiteSpace(asId)) return Array.Empty<AsBMeanExpressionRow>();
            BuildIndex();
            return rowsByAs.TryGetValue(asId.Trim(), out var result) ? (IReadOnlyList<AsBMeanExpressionRow>)result : Array.Empty<AsBMeanExpressionRow>();
        }

        /// <summary>
        /// Expands an AS CURIE from the CSV ("FMA:14487", "UBERON:0002015") into the IRI used by the HRA scene nodes' representation_of ("http://purl.org/sig/ont/fma/fma14487", "http://purl.obolibrary.org/obo/UBERON_0002015"). Other values are returned unchanged.
        /// </summary>
        public static string AsIdToIri(string asId)
        {
            if (string.IsNullOrEmpty(asId)) return asId;
            if (asId.StartsWith("FMA:", StringComparison.OrdinalIgnoreCase)) return "http://purl.org/sig/ont/fma/fma" + asId.Substring(4);
            if (asId.StartsWith("UBERON:", StringComparison.OrdinalIgnoreCase)) return "http://purl.obolibrary.org/obo/UBERON_" + asId.Substring(7);
            return asId;
        }

        private void BuildIndex()
        {
            if (rowsByGene != null) return;

            rowsByGene = new Dictionary<string, List<AsBMeanExpressionRow>>(StringComparer.OrdinalIgnoreCase);
            rowsByAs = new Dictionary<string, List<AsBMeanExpressionRow>>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                // A HashSet avoids adding the same row twice when, e.g., geneId and geneLabel are identical
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { row.geneLabel, row.geneId, row.ensemblId };
                if (!string.IsNullOrEmpty(row.ensemblId))
                {
                    int dot = row.ensemblId.IndexOf('.');
                    if (dot > 0) keys.Add(row.ensemblId.Substring(0, dot));
                }
                foreach (var key in keys) Add(rowsByGene, key, row);
                Add(rowsByAs, row.asId, row);
            }
        }

        private static void Add(Dictionary<string, List<AsBMeanExpressionRow>> index, string key, AsBMeanExpressionRow row)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (!index.TryGetValue(key, out var list)) index[key] = list = new List<AsBMeanExpressionRow>();
            list.Add(row);
        }

        private void OnValidate()
        {
            rowsByGene = null;
            rowsByAs = null;
        }
    }

    [Serializable]
    /// <summary>
    /// A helper class modeling a row in a CSV for mean B expression values by AS
    /// </summary>
    public class AsBMeanExpressionRow
    {
        public string asId, asLabel, geneId, geneLabel, ensemblId;
        public float meanExpression;
    }
}
