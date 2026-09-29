using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class that describes a simple button with hover and select
    /// </summary>
    public class SimpleButton : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnCollideWithPriorityLayer = null;
        }

        public static event Action<bool> OnCollideWithPriorityLayer;

        [SerializeField] private XRBaseInteractable _interactable;
        private IHover _keyboardHoverResponse;
        private List<ISelect> _keyboardSelectResponses = new List<ISelect>();

        private void Awake()
        {
            SetUpXRInteraction();

            _keyboardHoverResponse = GetComponentInChildren<IHover>();
            _keyboardSelectResponses = GetComponentsInParent<ISelect>().ToList(); //must be on parent to allow for specialization in nested prefabs
            _keyboardSelectResponses.AddRange(GetComponents<ISelect>().ToList());
        }

        private void SetUpXRInteraction()
        {
            _interactable = GetComponent<XRBaseInteractable>();

            //subscribe to hover enter event
            _interactable.hoverEntered.AddListener(
                (HoverEnterEventArgs args) =>
                {
                    _keyboardHoverResponse?.OnHoverEnter();
                    OnCollideWithPriorityLayer?.Invoke(true);
                }
                );

            //subscribe to hover exit event
            _interactable.hoverExited.AddListener(
                (HoverExitEventArgs args) =>
                {
                    _keyboardHoverResponse?.OnHoverExit();
                    OnCollideWithPriorityLayer?.Invoke(false);
                }
                );

            //subscribe to select enter event
            _interactable.selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                {
                    _keyboardSelectResponses?.ForEach(
                        r => r.OnSelectEnter()
                        );
                }
            );

            //subscribe to select exit event
            // _interactable.selectExited.AddListener(
            //     (SelectExitEventArgs args) =>
            //     {
            //         _keyboardSelectResponses?.ForEach(
            //             r => r.OnSelectExit()
            //             );
            //     }
            // );
        }
    }
}
