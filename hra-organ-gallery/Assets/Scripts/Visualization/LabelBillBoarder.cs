using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace HRAOrganGallery
{
    public class LabelBillBoarder : MonoBehaviour
    {
        // Distance threshold to show/hide the label
        public float hideDistance = 0.45f;

        void Update()
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0);

            var xzCameraPos = new Vector3(Camera.main.transform.position.x, 0f, Camera.main.transform.position.z);
            var xzUserPos = new Vector3(transform.position.x, 0f, transform.position.z);

            float Dist = Vector3.Distance(xzCameraPos, xzUserPos);

            bool shouldShow = Dist > hideDistance;

            // Turn off Text Mesh Pro Component if too close
            var tmp = GetComponent<TextMeshProUGUI>();
            if (tmp.enabled != shouldShow)
            {
                tmp.enabled = shouldShow;
            }
        }
    }
}
