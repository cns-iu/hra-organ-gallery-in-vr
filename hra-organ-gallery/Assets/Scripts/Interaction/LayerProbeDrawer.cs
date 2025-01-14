using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to draw a ProbingCylinder on a raycast hit
    /// </summary
    public class LayerProbeDrawer : MonoBehaviour
    {
        public static LayerProbeDrawer Instance;

        [Header("Controls")]
        [SerializeField] private InputActionReference adjustSize;
        [SerializeField] private float rate;

        [Header("Probing Cylinder")]
        [SerializeField] private GameObject prefabProbingCylinder;
        [SerializeField] private float minSize;
        [SerializeField] private float maxSize;
        [SerializeField] private float defaultRadius;

        private XRRayInteractor interactor;
        private GameObject instanceProbingCylinder;

        private void OnEnable()
        {
            adjustSize.action.performed += HandleAdjustRadius;
        }

        private void OnDestroy()
        {
            adjustSize.action.performed -= HandleAdjustRadius;
        }

        private void Awake()
        {
            // get reference to interactor
            interactor = GetComponentInParent<XRRayInteractor>();

            //instantiate ProbingCylinder
            instanceProbingCylinder = GameObject.Instantiate(prefabProbingCylinder, this.transform);

            //set default size
            defaultRadius = instanceProbingCylinder.transform.localScale.x;

            //singleton instance
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        void HandleAdjustRadius(InputAction.CallbackContext ctx)
        {
            float inputValue = rate * ctx.action.ReadValue<Vector2>().y;
            Transform transform = instanceProbingCylinder.transform;

            transform.localScale += new Vector3(inputValue, 0, inputValue);
            if (transform.localScale.x > maxSize)
            {
                transform.localScale = new Vector3(maxSize, transform.localScale.y, maxSize);
            }
            else if (transform.localScale.x < minSize)
            {
                transform.localScale = new Vector3(minSize, transform.localScale.y, minSize);
            }

            // Vector3 localScale = instanceProbingCylinder.transform.localScale;


            // localScale += new Vector3(inputValue, inputValue, inputValue);


            // localScale.x = Mathf.Clamp(transform.localScale.x, minSize, maxSize);
            // localScale.z = Mathf.Clamp(transform.localScale.z, minSize, maxSize);


            // instanceProbingCylinder.transform.localScale = localScale;
            // transform.localScale += new Vector3(inputValue, transform.localScale.y, inputValue);


            // if (transform.localScale.x > maxSize)
            // {
            //     transform.localScale = new Vector3(maxSize, transform.localScale.y, maxSize);
            // }
            // else if (transform.localScale.y < minSize)
            // {
            //     transform.localScale = new Vector3(_min, _min, _min);
            // }
        }

        void Update()
        {
            if (interactor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
            {
                // instanceProbingCylinder.transform.position = hit.point;

                Transform plane = hit.collider.gameObject.transform;

                // Get the plane's up direction (normal)
                Vector3 planeNormal = plane.transform.up;

                // Align the instanceProbingCylinder's up (Y-axis) with the plane's normal
                instanceProbingCylinder.transform.rotation = Quaternion.FromToRotation(Vector3.up, planeNormal);

                // Position the instanceProbingCylinder on the plane
                float cylinderHeight = instanceProbingCylinder.transform.localScale.y; // Assuming the height is along the Y-axis
                instanceProbingCylinder.transform.position = hit.point - planeNormal * (cylinderHeight);
            }
        }
    }
}
