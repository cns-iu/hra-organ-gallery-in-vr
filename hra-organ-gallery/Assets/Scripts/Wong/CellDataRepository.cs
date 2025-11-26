using UnityEngine;

namespace HRAOrganGallery
{
    public class CellDataRepository : MonoBehaviour
{
    public HeatmapData VolumeData;
    public HeatmapData MinIntensityData;
    public HeatmapData SphericityData;

    public HeatmapData XPositionData;
    public HeatmapData YPositionData;
    public HeatmapData ZPositionData;

    // Look up float value given cell id
    public float GetValue(HeatmapData data, int id)
    {
        if (data == null) return float.NaN;

        foreach (var row in data.rows)
            if (row.id == id)
                return row.value;

        return float.NaN;
    }
}
}
