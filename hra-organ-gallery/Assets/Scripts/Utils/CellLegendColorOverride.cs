using UnityEngine;
using System.Linq;

namespace HRAOrganGallery
{
    [RequireComponent(typeof(CellLegend))]
    public class CellLegendColorOverride : MonoBehaviour
    {
        [SerializeField] private SOCellTypeColorMap _cellTypeColorMap;

        private void Awake()
        {
            var legend = GetComponent<CellLegend>();

            if (legend == null || legend.mapping == null)
                return;

            if (_cellTypeColorMap == null || _cellTypeColorMap.values == null)
                return;

            foreach (var pair in legend.mapping.pairs)
            {
                var match = _cellTypeColorMap.values
                    .FirstOrDefault(v => v.cellType == pair.cellType);

                if (match != null)
                {
                    pair.color = match.color;
                }
            }
        }
    }
}