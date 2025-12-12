using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class MoveToAdjustedParent : MonoBehaviour
    {
        [SerializeField] private Visualizer3D visualizer3d;

        private void Awake() {
            if (visualizer3d != null)
            {
                transform.position = visualizer3d.adjustedParentPosition.position;
            }
            else
            {
                Debug.LogError($"Visualizer3D component not found in parent hierarchy of {gameObject.name}.");
            }
        }
    }
}
