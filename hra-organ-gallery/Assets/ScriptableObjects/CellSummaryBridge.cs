using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Runtime adapter between SOHraApiAsCellSummaries and UI-safe Data Transfer Objects.
/// This is the ONLY place that knows the internal data layout.
/// </summary>
public class CellSummaryBridge : MonoBehaviour
{
    [SerializeField]
    private SOHraApiAsCellSummaries summariesAsset;

    /// <summary>
    /// Returns all cell summaries in a normalized, UI-safe format.
    /// </summary>
    public IEnumerable<CellSummaryDTO> GetCellSummaries()
    {
        if (summariesAsset == null)
            yield break;

        foreach (var entry in summariesAsset.rows)
        {
            yield return new CellSummaryDTO(
                entry.organ,   
                entry.sex,     
                entry.tool     
            );
        }
    }
}
