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

        private void Awake()
        {
            dataRepo = FindAnyObjectByType<CellDataRepository>();

            if (panelObject == null)
            {
                // try auto-find a child named "Panel"
                var panel = transform.Find("Panel");
                if (panel != null) panelObject = panel.gameObject;
            }

            if (dataRepo == null)
                Debug.LogError("[PopupPanelController] No CellDataRepository found in scene.");

            if (panelObject == null)
                Debug.LogError("[PopupPanelController] panelObject is NOT assigned!");

            Hide();   // start hidden
        }

        public void Show(int cellId)
        {
            if (dataRepo == null || panelObject == null)
                return;

            Debug.Log($"PopupPanelController.Show({cellId})");

            // Look up values
            float px = dataRepo.GetValue(dataRepo.XPositionData, cellId);
            float py = dataRepo.GetValue(dataRepo.YPositionData, cellId);
            float pz = dataRepo.GetValue(dataRepo.ZPositionData, cellId);

            float vol   = dataRepo.GetValue(dataRepo.VolumeData,       cellId);
            float minI  = dataRepo.GetValue(dataRepo.MinIntensityData, cellId);
            float sph   = dataRepo.GetValue(dataRepo.SphericityData,   cellId);

            // Write to UI (null-checks so it’s flexible)
            if (positionValue     != null) positionValue.text     = $"({px:F2}, {py:F2}, {pz:F2})";
            if (volumeValue       != null) volumeValue.text       = vol.ToString("F2");
            if (minIntensityValue != null) minIntensityValue.text = minI.ToString("F2");
            if (sphericityValue   != null) sphericityValue.text   = sph.ToString("F2");

            panelObject.SetActive(true);
        }

        public void Hide()
        {
            if (panelObject != null)
                panelObject.SetActive(false);
        }
    }
}
