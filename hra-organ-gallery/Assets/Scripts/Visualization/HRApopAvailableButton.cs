using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class HRApopAvailableButton : KeyboardButtonBase
    {
        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }

        [field: SerializeField] public Material DisabledMaterial { get; set; }

        protected override void Awake()
        {
            base.Awake();
            interactable.enabled = false;
            VisualizationManager.OnHRApopExistsForPickedOrgan += HandleHRApopStatusForPickedOrgan;
        }

        private void OnDestroy()
        {
            VisualizationManager.OnHRApopExistsForPickedOrgan -= HandleHRApopStatusForPickedOrgan;
        }

        private void Start()
        {
            HandleXrInteraction();
        }

        private void HandleHRApopStatusForPickedOrgan(bool exists)
        {
            ChangeColor(exists ? ReadyMaterial : DisabledMaterial);

            interactable.enabled = exists;
            Debug.Log("lol");
        }

        public void HandleXrInteraction()
        {
            //subscribe to select event
            interactable.selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                {
                    ChangeColor(PressedMaterial);
                    // player prefs are set in VisualizationManager
                    //loading the new scene is handled by the LoadSceneSingle component on the same game object. The interactable can only be clicked through the checks performed here.
                    Debug.Log(PlayerPrefs.GetString("organ_id"));
                    Debug.Log(PlayerPrefs.GetString("organ_label"));
                    Debug.Log(PlayerPrefs.GetString("reference_organ"));
                    Debug.Log(PlayerPrefs.GetString("organ_label"));
                }
                );
        }

        private void ChangeColor(Material mat)
        {
            Renderer.material = mat;
        }
    }
}
