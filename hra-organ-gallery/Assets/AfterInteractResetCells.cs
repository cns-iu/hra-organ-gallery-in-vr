using System;
using UnityEngine;
using UnityEngine.UI;

namespace HRAOrganGallery
{
    public class AfterInteractResetCells : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnOrganResetClicked = null;
        }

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
