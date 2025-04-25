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


    public class OrganCallButton : KeyboardButtonBase, IKeyboardButton<List<string>, List<string>>
    {
        public static event Action<List<string>> OnClick;
        [field: SerializeField] public List<string> Feature { get; set; }

        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }

        [field: SerializeField] public Material DisabledMaterial { get; set; }

        [field: SerializeField] public Renderer Renderer { get; set; }
        
        [SerializeField] private List<OrganCallButton> others;


        protected override void Awake()
        {
            base.Awake();
            OrganCallButton.OnClick += (iris) => { TurnOff(iris); };
            Renderer = GetComponentInChildren<Renderer>();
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
