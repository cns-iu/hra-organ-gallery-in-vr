using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class LayerProbeCleaner : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnCylinderCleaned = null;
        }

        public static event Action OnCylinderCleaned;
        [SerializeField] private XRGrabInteractable interactable;

        private void Awake()
        {
            interactable.selectEntered.AddListener((SelectEnterEventArgs args) =>
            {
                LayerProbeDrawer.Instance.cylinderList.ForEach(
                    c => { Destroy(c.gameObject); });

                LayerProbeDrawer.Instance.cylinderList.Clear();
                OnCylinderCleaned?.Invoke();
                GameObject.Find("GraphCanvas").GetComponent<GraphVisualizer>().ClearGraph();
            });
        }
    }
}
