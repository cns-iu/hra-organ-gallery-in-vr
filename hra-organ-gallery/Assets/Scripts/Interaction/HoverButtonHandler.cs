using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class HoverButtonHandler : MonoBehaviour
    {
        XRGrabInteractable interactable;

        private void Awake()
        {
            interactable = GetComponent<XRGrabInteractable>();

            interactable.hoverEntered.AddListener(
                (HoverEnterEventArgs args) =>
                {
                    GetComponent<OutlineHoverResponse>().OnHoverEnter();
                }
            );

            interactable.hoverExited.AddListener(
                (HoverExitEventArgs args) =>
                {
                    GetComponent<OutlineHoverResponse>().OnHoverExit();
                }
            );
        }
    }
}
