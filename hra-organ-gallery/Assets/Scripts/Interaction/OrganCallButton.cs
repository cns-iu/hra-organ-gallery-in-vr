using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to describe an organ call button on the keyboard
    /// </summary>
    /// 
    public class OrganCallButton : KeyboardButtonBase
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnClick = null;
        }

        public static event  Action<List<string>> OnClick;
        [field: SerializeField] public List<string> Feature { get; set; }

        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }

        [field: SerializeField] public Material DisabledMaterial { get; set; }
        
        [SerializeField] private List<OrganCallButton> others;


        protected override void Awake()
        {
            base.Awake();
            OrganCallButton.OnClick += (iris) => { TurnOff(iris); };
            ReadyMaterial = Renderer.material;
        }

        protected void Start()
        {
            HandleXrInteraction();
        }

        public void HandleXrInteraction()
        {
            //subscribe to select event
            interactable.selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                {
                    ChangeColor(PressedMaterial);
                    OnClick?.Invoke(Feature);
                }
                );
        }

        public void TurnOff(List<string> iris)
        {
            if (iris != Feature) ChangeColor(ReadyMaterial);
        }

        private void ChangeColor(Material mat)
        {
            Renderer.material = mat;
        }

    }
}
