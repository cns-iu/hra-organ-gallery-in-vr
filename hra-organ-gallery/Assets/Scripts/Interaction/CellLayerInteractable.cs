using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using System.Linq;

namespace HRAOrganGallery
{
    public class CellLayerInteractable : MonoBehaviour
    {
        private bool isSelected = false;
        private Vector3 _defaultScale;


        private void OnTriggerEnter(Collider other) {
            transform.localScale = _defaultScale * 3f;
        }

        private void OnTriggerExit(Collider other) {
            transform.localScale = _defaultScale;
        }

        private void Start()
        {
            _defaultScale = transform.localScale;
        }
    }
}
