using UnityEngine;

namespace HRAOrganGallery
{
    public class ZoomController : MonoBehaviour
    {
        public Transform cellRig;
        public float minZoom = 1f;
        public float maxZoom = 2f;

        // Called directly by the UI event
        public void OnZoomValueChanged(float value)
        {
            float zoom = Mathf.Lerp(minZoom, maxZoom, value);
            cellRig.localScale = Vector3.one * zoom;
        }
    }

}
