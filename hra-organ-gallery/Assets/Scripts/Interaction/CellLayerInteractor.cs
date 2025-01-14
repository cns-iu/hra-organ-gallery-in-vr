using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to handle collisions with cells on a layer
    /// </summary>
    public class CellLayerInteractor : MonoBehaviour
    {
        public static CellLayerInteractor Instance;
        public static event Action<List<Collider>> OnCellLayerCollisionChange;

        [field: SerializeField] public List<Collider> SelectedCells { get; set; }

        private void Awake() {
            //singleton instance
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        //add selected cells on collision
        private void OnTriggerEnter(Collider other)
        {
            SelectedCells.Add(other);
        }

        private void OnTriggerExit(Collider other)
        {
            SelectedCells.Remove(other);
        }
    }
}
