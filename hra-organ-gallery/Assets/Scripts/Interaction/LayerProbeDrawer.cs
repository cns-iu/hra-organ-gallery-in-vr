using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to draw a ProbingCylinder on a raycast hit
    /// </summary
    public class LayerProbeDrawer : MonoBehaviour
    {
        public static LayerProbeDrawer Instance;



        [Header("Probing Cylinder")]
        [SerializeField] private GameObject prefabProbingCylinder;
        

        private XRRayInteractor interactor;
        private GameObject instanceProbingCylinder;

        private void Awake()
        {
            // get reference to interactor
            interactor = GetComponentInParent<XRRayInteractor>();

            //instantiate ProbingCylinder
            instanceProbingCylinder = GameObject.Instantiate(prefabProbingCylinder, this.transform);

            //singleton instance
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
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
