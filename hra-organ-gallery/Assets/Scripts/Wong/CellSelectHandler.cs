using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    [RequireComponent(typeof(CellId))]
    [RequireComponent(typeof(XRGrabInteractable))]
    public class CellSelectHandler : MonoBehaviour
    {
        public int cellId;

        private PopupPanelController popup;
        private XRGrabInteractable grab;

        private bool hasInitialized = false;

        private void Awake()
        {
            // --- 1) Get numeric id from CellId (e.g. "cell_023" -> 23) ---
            var idComp = GetComponent<CellId>();
            string rawId = idComp.Id;
            string digits = new string(rawId.Where(char.IsDigit).ToArray());

            if (!int.TryParse(digits, out cellId))
            {
                Debug.LogError($"CellSelectHandler: Could not parse numeric id from '{rawId}'.");
            }

            // --- 2) Find popup once ---
            popup = FindAnyObjectByType<PopupPanelController>();
            if (popup == null)
            {
                Debug.LogError("CellSelectHandler: No PopupPanelController found in scene.");
                return;
            }

            // --- 3) Subscribe to selection events on this cell ---
            grab = GetComponent<XRGrabInteractable>();
            grab.selectEntered.AddListener(OnSelectEntered);
            grab.selectExited.AddListener(OnSelectExited);
        }

        private void OnDestroy()
        {
            if (grab != null)
            {
                grab.selectEntered.RemoveListener(OnSelectEntered);
                grab.selectExited.RemoveListener(OnSelectExited);
            }
        }

        // Called when you grab the cell with a controller
        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (!hasInitialized)
            {
                hasInitialized = true;
                return;
            }
            if (popup != null)
                popup.Show(cellId);
        }

        // Called when you release the cell (dropped or placed back in socket)
        private void OnSelectExited(SelectExitEventArgs args)
        {   
            if (args.interactorObject is XRSocketInteractor)
            {
                popup.Hide();
            }
        }
    }
}
