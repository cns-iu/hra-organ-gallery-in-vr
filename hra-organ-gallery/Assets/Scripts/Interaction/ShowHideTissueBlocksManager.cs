using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class ShowHideTissueBlocksManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnTissueBlockVisbilityChanged = null;
        }

        public static event Action<bool> OnTissueBlockVisbilityChanged;
        [SerializeField] private bool areTissueBlocksHidden = false;
        private XRBaseInteractable button;


        private void Awake()
        {
            button = GetComponentInChildren<XRBaseInteractable>();
            button.selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                                {
                                    areTissueBlocksHidden = !areTissueBlocksHidden;
                                    OnTissueBlockVisbilityChanged?.Invoke(areTissueBlocksHidden);
                                }
            );

            // Reset when new organ is selected
            OrganCaller.OnOrganPicked += (organData) =>
            {
                areTissueBlocksHidden = false;
                OnTissueBlockVisbilityChanged?.Invoke(areTissueBlocksHidden);
            };
        }
    }
}
