using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class LayerProbeSetter : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnCylinderSet = null;
        }

        public static event Action OnCylinderSet;

        [SerializeField] private XRRayInteractor interactor;

        private void Awake()
        {
            //get interactor
            interactor = GetComponentInParent<XRRayInteractor>();

            //subscribe to select event
            interactor.selectEntered.AddListener((SelectEnterEventArgs args) =>
            {
                LayerProbeDrawer drawer = LayerProbeDrawer.Instance;
                if (drawer.IsCylinderActive)
                {
                    drawer.cylinderList.Add(drawer.currentProbingCylinder.transform);
                    drawer.currentProbingCylinder.transform.parent = null;
                    drawer.currentProbingCylinder = null;
                    OnCylinderSet?.Invoke();
                    GameObject.Find("GraphCanvas").GetComponent<GraphVisualizer>().DrawGraph();
                }
            });
        }
    }
}
