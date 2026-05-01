using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class FinalDirection : MonoBehaviour
    {
        public Transform notebook;
        public Transform xrCamera;

        public Vector3 offset = new Vector3(0.25f, 0.15f, 0f);

        void LateUpdate()
        {
            // Position next to notebook (not blocking it)
            transform.position = notebook.position + 
                                xrCamera.right * offset.x + 
                                xrCamera.up * offset.y;

            // Face the user
            transform.LookAt(xrCamera);
            transform.Rotate(90, 90, -90);
        }
    }
}
