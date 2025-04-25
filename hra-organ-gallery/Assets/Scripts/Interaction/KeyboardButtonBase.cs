using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System;

namespace HRAOrganGallery
{
    public class KeyboardButtonBase : MonoBehaviour
    {
        public static event Action<bool> OnCollideWithPriorityLayer;
        [SerializeField] protected XRBaseInteractable interactable;

        protected virtual void Awake()
        {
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
