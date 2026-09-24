using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class that handles the elevator transition scene button
    /// </summary>
    public class ToggleElevatorScenes : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        public static ToggleElevatorScenes Instance;

        // private bool showElevatorTransitionScene = true;
        [field: SerializeField] public bool ShowElevatorTransitionScene { get; private set; } = true;
        private MeshRenderer meshRenderer;

        [Header("Materials")]
        [SerializeField] Material ready;
        [SerializeField] Material pressed;


        private void Awake()
        {
            // Get reference
            meshRenderer = GetComponentInChildren<MeshRenderer>();

            // Get scene index
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // Execute only if this is NOT the first scene
            if (currentSceneIndex != 0)
            {
                ShowElevatorTransitionScene = PlayerPrefs.GetInt("ShowElevatorTransitionScene") == 1;
                Debug.Log($"Received from PlayerPrefs: {ShowElevatorTransitionScene}");
                UpdateButtonForState(ShowElevatorTransitionScene);
            }

            // Singleton implementation
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;

            //  SUbscribe to select event
            GetComponentInChildren<XRBaseInteractable>().selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                                {
                                    // Toggle the property
                                    ShowElevatorTransitionScene = !ShowElevatorTransitionScene;

                                    UpdateButtonForState(ShowElevatorTransitionScene);

                                    // Update PlayerPrefs
                                    PlayerPrefs.SetInt("ShowElevatorTransitionScene", ShowElevatorTransitionScene ? 1 : 0);
                                    Debug.Log($"Set in PlayerPrefs: {PlayerPrefs.GetInt("ShowElevatorTransitionScene")}");
                                }
            );
        }

        private void UpdateButtonForState(bool isOn)
        {
            // Update material based on the *property* (not the old field
            meshRenderer.material = isOn ? pressed : ready;
        }
    }
}
