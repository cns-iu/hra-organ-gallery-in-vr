using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to draw a ProbingCylinder on a raycast hit
    /// </summary
    public class LayerProbeDrawer : MonoBehaviour
    {
        [Header("Probing Cylinder")]
        [SerializeField] private GameObject prefabProbingCylinder;
        private XRRayInteractor interactor;
        private GameObject instanceProbingCylinder;

        private void Awake()
        {
            // get reference to interactor
            interactor = GetComponentInParent<XRRayInteractor>();

            //instantiate ProbingCylinder
            instanceProbingCylinder = GameObject.Instantiate(prefabProbingCylinder);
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
