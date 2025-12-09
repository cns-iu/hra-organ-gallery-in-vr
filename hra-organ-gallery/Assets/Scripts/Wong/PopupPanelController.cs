using UnityEngine;
using TMPro;

namespace HRAOrganGallery
{
    public class PopupPanelController : MonoBehaviour
    {
        [Header("Panel Root")]
        public GameObject panelObject;   // Monitor > Canvas > Panel

        [Header("Value Text References")]
        public TMP_Text positionValue;       // Text_PositionValue
        public TMP_Text minIntensityValue;   // Text_MinIntensityValue
        public TMP_Text volumeValue;         // Text_VolumeValue
        public TMP_Text sphericityValue;     // Text_SphericityValue

        private CellDataRepository dataRepo;
        private const string NoCellText = "No Cell Selected";

        private void Awake()
        {
            dataRepo = FindAnyObjectByType<CellDataRepository>();

            ResetTextsToNone();
        }

        // ---------- Public API ----------

        public void Show(int cellId)
        {
            if (dataRepo == null)
            {
                Debug.LogWarning("[PopupPanelController] No CellDataRepository in scene.");
                return;
            }

            // Look up values for this id
            float px  = dataRepo.GetValue(dataRepo.XPositionData, cellId);
            float py  = dataRepo.GetValue(dataRepo.YPositionData, cellId);
            float pz  = dataRepo.GetValue(dataRepo.ZPositionData, cellId);

            float vol = dataRepo.GetValue(dataRepo.VolumeData,       cellId);
            float min = dataRepo.GetValue(dataRepo.MinIntensityData, cellId);
            float sph = dataRepo.GetValue(dataRepo.SphericityData,   cellId);

            // Position
            if (positionValue != null)
            {
                if (float.IsNaN(px) || float.IsNaN(py) || float.IsNaN(pz))
                    positionValue.text = NoCellText;
                else
                    positionValue.text = $"({px:F2}, {py:F2}, {pz:F2})";
            }

            // Other stats
            if (volumeValue != null)
                volumeValue.text = float.IsNaN(vol) ? NoCellText : vol.ToString("F2");

            if (minIntensityValue != null)
                minIntensityValue.text = float.IsNaN(min) ? NoCellText : min.ToString("F2");

            if (sphericityValue != null)
                sphericityValue.text = float.IsNaN(sph) ? NoCellText : sph.ToString("F2");
        }

        public void Hide()
        {
            ResetTextsToNone();
        }

        // ---------- Helpers ----------

        private void ResetTextsToNone()
        {
            if (positionValue     != null) positionValue.text     = NoCellText;
            if (minIntensityValue != null) minIntensityValue.text = NoCellText;
            if (volumeValue       != null) volumeValue.text       = NoCellText;
            if (sphericityValue   != null) sphericityValue.text   = NoCellText;
        }
    }
}
