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
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        public static LayerProbeDrawer Instance;
        [field: SerializeField] public bool IsCylinderActive { get; set; } = false;
        [field: SerializeField] public List<Transform> cylinderList { get; set; } = new List<Transform>();

        [Header("Controls")]
        [SerializeField] private InputActionReference adjustSize;
        [SerializeField] private float rate;

        [Header("Probing Cylinder")]
        public GameObject currentProbingCylinder;
        [SerializeField] private GameObject prefabProbingCylinder;
        [SerializeField] private float minSize;
        [SerializeField] private float maxSize;
        [SerializeField] private float defaultRadius;

        private XRRayInteractor interactor;

        private void OnEnable()
        {
            adjustSize.action.performed += HandleAdjustRadius;
        }

        private void OnDestroy()
        {
            adjustSize.action.performed -= HandleAdjustRadius;
        }

        private void CreateNewCylinder()
        {
            //instantiate ProbingCylinder
            currentProbingCylinder = GameObject.Instantiate(prefabProbingCylinder, this.transform);

            //set default size
            defaultRadius = currentProbingCylinder.transform.localScale.x;
        }

        private void Awake()
        {
            // get reference to interactor
            interactor = GetComponentInParent<XRRayInteractor>();

            CreateNewCylinder();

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
            Transform transform = currentProbingCylinder.transform;

            transform.localScale += new Vector3(inputValue, 0, inputValue);
            if (transform.localScale.x > maxSize)
            {
                transform.localScale = new Vector3(maxSize, transform.localScale.y, maxSize);
            }
            else if (transform.localScale.x < minSize)
            {
                transform.localScale = new Vector3(minSize, transform.localScale.y, minSize);
            }
        }

        void Update()
        {
            if (interactor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
            {
                //guard clause to check if right tag
                if (hit.collider.gameObject.tag != "CellLayer") return;

                //make new cylinder if none exist
                if (currentProbingCylinder == null)
                {
                    CreateNewCylinder();
                }

                IsCylinderActive = true;
                Transform plane = hit.collider.gameObject.transform;

                // Get the plane's up direction (normal)
                Vector3 planeNormal = plane.transform.up;

                // Align the instanceProbingCylinder's up (Y-axis) with the plane's normal
                currentProbingCylinder.transform.rotation = Quaternion.FromToRotation(Vector3.up, planeNormal);

                // Position the instanceProbingCylinder on the plane
                float cylinderHeight = currentProbingCylinder.transform.localScale.y; // Assuming the height is along the Y-axis
                currentProbingCylinder.transform.position = hit.point - planeNormal * (cylinderHeight);
            }
            else
            {
                Destroy(currentProbingCylinder);
                IsCylinderActive = false;
            }
        }
    }
}
