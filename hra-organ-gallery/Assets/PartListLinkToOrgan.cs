using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class InactiveLink : MonoBehaviour
    {
        [SerializeField] private GameObject targetObject; // The object to watch
        [SerializeField] private GameObject linkedObject; // The object to deactivate

        void Update()
        {
            if (targetObject != null && linkedObject != null)
            {
                // If target is inactive, also deactivate linked object
                if (!targetObject.activeSelf)
                {
                    linkedObject.SetActive(false);
                } 

                if (targetObject.activeSelf)
                {
                    linkedObject.SetActive(true);
                }
            }
        }
    }

}
