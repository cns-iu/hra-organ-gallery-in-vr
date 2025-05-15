using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class InputStateButton : KeyboardButtonBase
    {
        public static event Action<List<string>> OnClick;

        [Header("State")]
        [SerializeField] private UserInputState _state;

        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }
        [field: SerializeField] public Material DisabledMaterial { get; set; }

        protected override void Awake()
        {
            base.Awake();
            ReadyMaterial = Renderer.material;

            //subscribe to state change event for delecting
            UserInputStateManager.OnStateChanged += OnDeselect;
        }

        public void OnSelect()
        {
            Renderer.material = PressedMaterial;
            UserInputStateManager.Instance.State = _state;
        }

        public void OnDeselect(UserInputState state)
        {
            if (_state != state) { Renderer.material = ReadyMaterial; }
        }
    }
}
