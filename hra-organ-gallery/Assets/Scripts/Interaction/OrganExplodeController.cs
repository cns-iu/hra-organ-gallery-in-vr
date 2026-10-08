using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HRAOrganGallery
{
    /// <summary>
    /// Drives the explode value of every OrganExploder in the scene.
    /// Adapted from the earlier OverallExplodingManager. 
    public class OrganExplodeController : MonoBehaviour
    {
        public static event Action<float> OnExplodeValueChanged;

        [Header("Organs")]
        [Tooltip("Leave empty to find all OrganExploders in the scene on Start")]
        [SerializeField] private List<OrganExploder> _organExploders = new List<OrganExploder>();

        [Header("Input")]
        [SerializeField] private InputActionReference _explodeButton;
        [SerializeField] private InputActionReference _collapseButton;

        [Header("Rate")]
        [Tooltip("Explode value change per second while a button is held")]
        [SerializeField] private float _rate = .5f;
        [SerializeField] private float input = 0f;

        private void OnEnable()
        {
            _explodeButton.action.performed += ComputeInput;
            _collapseButton.action.performed += ComputeInput;
        }

        private void OnDisable()
        {
            _explodeButton.action.performed -= ComputeInput;
            _collapseButton.action.performed -= ComputeInput;
        }

        private void Update()
        {
            ApplyDelta(input * _rate * Time.deltaTime);
        }

        private void ComputeInput(InputAction.CallbackContext ctx)
        {
            input = (ctx.action.name == "ExplodeOrgan" ? 1f : 0f) - (ctx.action.name == "CollapseOrgan" ? 1f : 0f);
            if (input == 0f) return;

        }

        private void ApplyDelta(float delta)
        {
            foreach (OrganExploder exploder in _organExploders)
            {
                if (exploder == null || !exploder.CanBeExploded) continue;

                exploder.ExplodeValue += delta;
                OnExplodeValueChanged?.Invoke(exploder.ExplodeValue);
            }
        }
    }
}
