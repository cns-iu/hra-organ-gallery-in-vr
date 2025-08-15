using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Handles collisions with cells on a layer and maintains selected cells
    /// </summary>
    public class CellLayerInteractor : MonoBehaviour
    {
        public event Action<List<Collider>> OnCellLayerCollisionChange;
        [field: SerializeField] public List<Collider> SelectedCells { get; set; }

        private void Awake()
        {
            // Initialize list if not set in inspector
            if (SelectedCells == null) SelectedCells = new List<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            SelectedCells.Add(other);
            OnCellLayerCollisionChange?.Invoke(SelectedCells);
        }

        private void OnTriggerExit(Collider other)
        {
            SelectedCells.Remove(other);
            OnCellLayerCollisionChange?.Invoke(SelectedCells);
        }
    }
}
