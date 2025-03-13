using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public enum ButtonState
{
    Locked, Ready, Pressed
}

namespace HRAOrganGallery
{
    public class SetButtonState : MonoBehaviour
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public ButtonState State
        {
            get
            {
                return state;
            }
            set
            {
                if (state != value)
                {
                    state = value;
                    OnPropertyChanged(nameof(state));
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        [Header("State")]
        [SerializeField] private ButtonState state = ButtonState.Locked;

        [Header("Materials")]
        [SerializeField] private Material locked;
        [SerializeField] private Material ready;
        [SerializeField] private Material pressed;

        private MeshRenderer meshRenderer;

        private void Awake()
        {
            PropertyChanged += (sender, args) =>
                   {
                       UpdateState();
                   };
        }

        private void UpdateState()
        {
            SetButtonMaterial(state);
        }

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
