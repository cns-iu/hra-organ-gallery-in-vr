using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public enum ButtonState
{
    Locked, Ready, Pressed
}

namespace HRAOrganGallery
{
    public class SetButtonColor : MonoBehaviour
    {
        [Header("State")]
        public ButtonState state = ButtonState.Locked;

        [Header("Materials")]
        [SerializeField] private Material locked;
        [SerializeField] private Material ready;
        [SerializeField] private Material pressed;

        private MeshRenderer meshRenderer;


        private void OnValidate()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            SetButtonMaterial(state);
        }

        public void SetButtonMaterial(ButtonState newState)
        {
            switch (newState)
            {
                case ButtonState.Locked:
                    meshRenderer.material = locked;
                    break;

                case ButtonState.Ready:
                    meshRenderer.material = ready;
                    break;

                case ButtonState.Pressed:
                    meshRenderer.material = pressed;
                    break;

                default:
                    break;
            }
        }
    }
}
