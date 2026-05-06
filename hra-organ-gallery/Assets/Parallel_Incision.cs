using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class Parallel_Incision : MonoBehaviour
    {
        public XRBaseInteractable incisionLeft;
        public XRBaseInteractable incisionRight;

        public GameObject objectToEnable;
        public GameObject objectToDisable;

        private void Awake()
        {
            incisionLeft.selectEntered.AddListener(OnBothSelected);
            incisionRight.selectEntered.AddListener(OnBothSelected);
        }

        private void OnBothSelected(SelectEnterEventArgs args)
        {
            if (incisionLeft.isSelected && incisionRight.isSelected)
            {
                objectToEnable.SetActive(true);
                objectToDisable.SetActive(false);
            }
        }
    }
}
