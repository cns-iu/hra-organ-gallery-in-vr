using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    [RequireComponent(typeof(LineRenderer))]
    public class CellTetherLine : MonoBehaviour
    {
        private LineRenderer line;
        private XRGrabInteractable grab;
        private Transform socketTransform;
        private bool hasSocket;
        private bool isAttached;
        private bool isInSocket;

        [Header("Line Settings")]
        public Color lineColor = Color.white;
        public float lineWidth = 0.006f;
        public float hideDistanceThreshold = 0.002f;

        public void Initialize(Transform socket)
        {
            socketTransform = socket;
            hasSocket = socket != null;
        }

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            grab = GetComponent<XRGrabInteractable>();

            if (line == null)
                line = gameObject.AddComponent<LineRenderer>();

            // basic look
            line.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            line.startColor = lineColor;
            line.endColor = lineColor;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.positionCount = 2;
            line.enabled = false;
        }

        private void OnEnable()
        {
            if (grab != null)
            {
                grab.selectEntered.AddListener(OnGrabbed);
                grab.selectExited.AddListener(OnReleased);
            }
        }

        private void OnDisable()
        {
            if (grab != null)
            {
                grab.selectEntered.RemoveListener(OnGrabbed);
                grab.selectExited.RemoveListener(OnReleased);
            }
        }

        private void Update()
        {
            if (!hasSocket) return;

            // Update both endpoints continuously
            line.SetPosition(0, socketTransform.position);
            line.SetPosition(1, transform.position);

            if (!isInSocket)
                line.enabled = true; // keep showing line
            else
                line.enabled = false; // hidden when back inside
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            if (!hasSocket) return;

            isAttached = true;
            isInSocket = false;
            line.enabled = true;
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            // keep line visible after release if not back in socket
            isAttached = false;
            if (!isInSocket)
                line.enabled = true;
        }

        // Called by CellLockedSocketInteractor when reinserted
        public void SetInSocket(bool value)
        {
            isInSocket = value;
            line.enabled = !value;
        }
    }
}
