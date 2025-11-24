using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    [RequireComponent(typeof(CellId))]
    [RequireComponent(typeof(XRBaseInteractable))]
    public class CellHoverHandler : MonoBehaviour
    {
        public int cellId;
        private PopupPanelController popup;
        private XRBaseInteractable interactable;

        private void Awake()
        {
            // Parse numeric ID
            var idComp = GetComponent<CellId>();
            string rawId = idComp.Id; // e.g. "cell_023"
            string digits = new string(rawId.Where(char.IsDigit).ToArray());

            if (!int.TryParse(digits, out cellId))
            {
                Debug.LogError($"CellHoverHandler: Could not parse numeric id from '{rawId}'.");
            }

            popup = FindObjectOfType<PopupPanelController>();
            if (popup == null)
            {
                Debug.LogError("CellHoverHandler: No PopupPanelController found in scene.");
                return;
            }

            // XR events
            interactable = GetComponent<XRBaseInteractable>();
            interactable.hoverEntered.AddListener(OnHoverEnter);
            interactable.hoverExited.AddListener(OnHoverExit);
        }

        private void OnDestroy()
        {
            if (interactable != null)
            {
                interactable.hoverEntered.RemoveListener(OnHoverEnter);
                interactable.hoverExited.RemoveListener(OnHoverExit);
            }
        }

        private void OnHoverEnter(HoverEnterEventArgs args)
        {
            popup.Show(cellId);
        }

        private void OnHoverExit(HoverExitEventArgs args)
        {
            popup.Hide();
        }
    }
}
