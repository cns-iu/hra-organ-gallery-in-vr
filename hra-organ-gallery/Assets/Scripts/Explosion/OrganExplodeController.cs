using System;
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
        [SerializeField] private OrganExploder[] _organExploders;

        [Header("Input")]
        [SerializeField] private InputAction _explodeButton = new InputAction("Explode", InputActionType.Button, "<XRController>{RightHand}/secondaryButton");
        [SerializeField] private InputAction _collapseButton = new InputAction("Collapse", InputActionType.Button, "<XRController>{RightHand}/primaryButton");

        [Header("Rate")]
        [Tooltip("Explode value change per second while a button is held")]
        [SerializeField] private float _rate = .5f;

        private void Start()
        {
            if (_organExploders == null || _organExploders.Length == 0)
            {
                _organExploders = FindObjectsOfType<OrganExploder>();
            }
        }

        private void OnEnable()
        {
            _explodeButton.Enable();
            _collapseButton.Enable();
        }

        private void OnDisable()
        {
            _explodeButton.Disable();
            _collapseButton.Disable();
        }

        private void Update()
        {
            float input = (_explodeButton.IsPressed() ? 1f : 0f) - (_collapseButton.IsPressed() ? 1f : 0f);
            if (input == 0f) return;

            ApplyDelta(input * _rate * Time.deltaTime);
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
