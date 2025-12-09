using System;
using UnityEngine;
using UnityEngine.UI;

namespace HRAOrganGallery
{
    public class AfterInteractResetCells : MonoBehaviour
    {
        public static event Action OnOrganResetClicked;

        [SerializeField] private Button resetButton;

        private void Awake()
        {
            if (resetButton == null)
                resetButton = GetComponent<Button>();

            resetButton.onClick.AddListener(TriggerReset);
        }

        private void TriggerReset()
        {
            Debug.Log("[Reset] Reset button clicked — resetting all cells.");
            OnOrganResetClicked?.Invoke();
        }
    }
}
