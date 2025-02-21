using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

namespace HRAOrganGallery
{
    public class CellLayerInteractable : MonoBehaviour, ISizeChanger
    {
        private Vector3 _defaultScale;
        private bool isColliding = false;
        private bool isLocked = false;

        private void OnEnable()
        {
            LayerProbeSetter.OnCylinderSet += Lock;
            LayerProbeCleaner.OnCylinderCleaned += Decrease;
            LayerProbeCleaner.OnCylinderCleaned += () => { isLocked = false; };
        }

        private void OnDestroy()
        {
            LayerProbeSetter.OnCylinderSet -= Lock;
            LayerProbeCleaner.OnCylinderCleaned -= Decrease;
        }

        void Lock()
        {
            isLocked = isColliding;
        }

        void Lock(bool lockedStill)
        {
            isLocked = lockedStill;
        }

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
            if (isLocked) return;
            isColliding = true;
            Increase();
        }

        private void OnTriggerExit(Collider other)
        {
            if (isLocked) return;
            isColliding = false;
            Decrease();
        }

        private void Start()
        {
            SetDefault();
        }
    }
}
