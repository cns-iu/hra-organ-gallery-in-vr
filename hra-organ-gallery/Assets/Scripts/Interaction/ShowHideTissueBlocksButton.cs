using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class ShowHideTissueBlocksButton : KeyboardButtonBase
    {
        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }
        [field: SerializeField] public Material DisabledMaterial { get; set; }

        [SerializeField] private bool hide = false;

        protected override void Awake()
        {
            base.Awake();

            //subscribe 
            ShowHideTissueBlocksManager.OnTissueBlockVisbilityChanged += OnClick;
        }

        private void OnDisable()
        {
            ShowHideTissueBlocksManager.OnTissueBlockVisbilityChanged -= OnClick;
        }

        public void OnClick(bool show)
        {
            hide = show;
            // Debug.Log(show);
            // Debug.Log(Renderer);
            Renderer.material = hide ? PressedMaterial : ReadyMaterial;
        }
    }
}
