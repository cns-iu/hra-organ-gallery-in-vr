using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HRAOrganGallery
{
    /// <summary>
    /// Drives the explode value of every OrganExploder in the scene from a single input.
    /// Adapted from the earlier OverallExplodingManager. The input binding is not final, so any Vector2
    /// (thumbstick) or float action can be assigned; up/down arrow keys work as a fallback for editor testing.
    /// </summary>
    public class OrganExplodeController : MonoBehaviour
    {
        public static event Action<float> OnExplodeValueChanged;

        [Header("Organs")]
        [Tooltip("Leave empty to find all OrganExploders in the scene on Start")]
        [SerializeField] private OrganExploder[] _organExploders;

        [Header("Input")]
        [Tooltip("Vector2 (thumbstick, uses y) or float action. Optional.")]
        [SerializeField] private InputActionReference _explodeAction;
        [SerializeField] private bool _useKeyboardFallback = true;
        [SerializeField] private float _deadzone = .15f;

        [Header("Rate")]
        [Tooltip("Explode value change per second at full input")]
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
            if (_explodeAction != null) _explodeAction.action.Enable();
        }

        private void Update()
        {
            float input = ReadInput();
            if (Mathf.Abs(input) < _deadzone) return;

            ApplyDelta(input * _rate * Time.deltaTime);
        }

        private float ReadInput()
        {
            float input = 0f;

            if (_explodeAction != null)
            {
                InputAction action = _explodeAction.action;
                input = action.expectedControlType == "Vector2"
                    ? action.ReadValue<Vector2>().y
                    : action.ReadValue<float>();
            }

            if (_useKeyboardFallback && Keyboard.current != null && Mathf.Approximately(input, 0f))
            {
                if (Keyboard.current.upArrowKey.isPressed) input += 1f;
                if (Keyboard.current.downArrowKey.isPressed) input -= 1f;
            }

            return input;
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
