using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using System.Linq;

namespace HRAOrganGallery
{
    public class CellLayerInteractable : MonoBehaviour, ISizeChanger
    {
        private Vector3 _defaultScale;

        public void Decrease()
        {
            transform.localScale = _defaultScale;
        }

        public void Increase()
        {
            transform.localScale = _defaultScale * 3f;
        }

        public void SetDefault()
        {
            _defaultScale = transform.localScale;
        }

        private void OnTriggerEnter(Collider other)
        {
            Increase();
        }

        private void OnTriggerExit(Collider other)
        {
            Decrease();
        }

        private void Start()
        {
            SetDefault();
        }
    }
}
