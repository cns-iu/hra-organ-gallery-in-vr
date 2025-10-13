using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class ToggleElevatorScenes : MonoBehaviour
    {



        public static ToggleElevatorScenes Instance;
        
        // private bool showElevatorTransitionScene = true;
        [field: SerializeField] public bool ShowElevatorTransitionScene { get; private set; } = true;

        [Header("Materials")]
        [SerializeField] Material ready;
        [SerializeField] Material pressed;




        private void Awake()
        {

            // Copy field into property
            // showElevatorTransitionScene = ShowElevatorTransitionScene;

            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;

            MeshRenderer renderer = GetComponentInChildren<MeshRenderer>();
            GetComponentInChildren<XRBaseInteractable>().selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                                {
                                    // Toggle the property
                                    ShowElevatorTransitionScene = !ShowElevatorTransitionScene;

                                    // Update material based on the *property* (not the old field
                                    renderer.material = ShowElevatorTransitionScene ? pressed : ready;
                                }
            );
        }


    }


}
