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
