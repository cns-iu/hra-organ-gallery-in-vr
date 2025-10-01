using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Pus the scale icon into place
    /// </summary>
    public class PickScaleIcon : MonoBehaviour
    {
        [SerializeField] private Transform scaleIcon;
        [SerializeField] private Transform scaleIconPlaceholder;

        private void Awake()
        {
            if (scaleIcon != null && scaleIconPlaceholder != null)
            {
                scaleIcon.parent = scaleIconPlaceholder.parent;
                scaleIcon.position = scaleIconPlaceholder.position;
                scaleIcon.rotation = scaleIconPlaceholder.rotation;
                scaleIcon.localScale = scaleIconPlaceholder.localScale;
            }

        }
    }
}
