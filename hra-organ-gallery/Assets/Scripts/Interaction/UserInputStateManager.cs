using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System;
using System.Linq;
using Unity.VisualScripting;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to handle user input states, i.e., movement vs. tissue block explode interaction
    /// </summary>
    public class UserInputStateManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
            OnStateChanged = null;
        }

        public static UserInputStateManager Instance { get; private set; }
        public static event Action<UserInputState> OnStateChanged;

        [field: SerializeField] public UserInputState State { get; set; } = UserInputState.Movement;

        [Header("Input State Buttons")]
        [SerializeField] private List<InputStateButton> inputStateButtons = new List<InputStateButton>();

        private void Start()
        {
            inputStateButtons.ForEach(i =>
            {
                i.GetComponentInChildren<XRBaseInteractable>().selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                {
                    i.OnSelect();
                    OnStateChanged.Invoke(State);
                }
                );
            });


            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

    }
}
