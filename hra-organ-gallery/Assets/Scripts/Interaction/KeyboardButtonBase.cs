using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System;

namespace HRAOrganGallery
{
    /// <summary>
    /// A base class for a button on the organ keyboard
    /// </summary>
    public class KeyboardButtonBase : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnCollideWithPriorityLayer = null;
        }

        public static event Action<bool> OnCollideWithPriorityLayer;
        [field: SerializeField] protected Renderer Renderer { get; set; }
        [SerializeField] protected XRBaseInteractable interactable;

        protected virtual void Awake()
        {
            Renderer = GetComponentInChildren<Renderer>();
            SetUpXRInteraction();
        }

        protected virtual void SetUpXRInteraction()
        {
            //get ref to simple interactable
            interactable = GetComponentInChildren<XRBaseInteractable>();

            //get collider
            interactable.colliders.Add(GetComponentInChildren<BoxCollider>());


            //subscribe to hover enter event
            interactable.hoverEntered.AddListener(
                (HoverEnterEventArgs args) => { OnCollideWithPriorityLayer?.Invoke(true); }
                );

            //subscribe to hover exit event
            interactable.hoverExited.AddListener(
                (HoverExitEventArgs args) => { OnCollideWithPriorityLayer?.Invoke(false); }
                );
        }
    }
}
