using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to reset the grab cylinder
    /// </summary>
    public class AfterInteractResetOrgan : KeyboardButtonBase
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnOrganResetClicked = null;
        }

        public static event Action OnOrganResetClicked;


        [field: SerializeField] public Material PressedMaterial { get; set; }
        [field: SerializeField] public Material ReadyMaterial { get; set; }

        private float lightTime = 2f;

        private bool canBeUsed = true;

        protected override void Awake()
        {
            base.Awake();
            Renderer = GetComponentInChildren<Renderer>();
            UserInputStateManager.OnStateChanged += (newState) => { canBeUsed = newState == UserInputState.Movement; };

            interactable.selectEntered.AddListener(
                (SelectEnterEventArgs args) =>
                {
                    if (canBeUsed)
                    {
                        OnOrganResetClicked?.Invoke();
                        StartCoroutine(LightUp());
                    }

                }
                );
        }

        private IEnumerator LightUp()
        {
            float elapsedTime = 0f;

            Renderer.material = PressedMaterial;
            while (elapsedTime < lightTime)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            Renderer.material = ReadyMaterial;
        }

        public void IsCollidingWithPriority(bool isColliding)
        {

        }
    }
}
