using UnityEngine;

public class HeartConnection : MonoBehaviour
{
    [Header("Heart Anchors")]
    [SerializeField] private Transform livingAnchor;
    [SerializeField] private Transform carcassAnchor;
    [SerializeField] private Canvas labelCanvas;   // ← Replaced TMP with Canvas

    [Header("Label")]
    [SerializeField] private float labelOffset = 0.1f;

    private LineRenderer lineRenderer;

    void Awake()
    {
        // ----- Line Renderer -----
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = .02f;
        lineRenderer.endWidth = .02f;

    }

    void LateUpdate()
    {
        if (!livingAnchor || !carcassAnchor || !labelCanvas)
            return;

        labelCanvas.gameObject.SetActive(lineRenderer.enabled);

        if (!lineRenderer.enabled)
            return;

        Vector3 a = livingAnchor.position;
        Vector3 b = carcassAnchor.position;

        // Update line
        lineRenderer.SetPosition(0, a);
        lineRenderer.SetPosition(1, b);

        // ----- Label positioning -----
        Vector3 midpoint = (a + b) * 0.5f;
        Vector3 lineDir = (b - a).normalized;

        Vector3 cameraForward = Camera.main != null
            ? Camera.main.transform.forward
            : Vector3.forward;

        // Perpendicular direction that hugs the line and faces camera
        Vector3 lineUp = Vector3.Cross(lineDir, cameraForward).normalized;

        labelCanvas.transform.position = midpoint + lineUp * labelOffset;

        // Face the camera
        if (Camera.main != null)
        {
            labelCanvas.transform.rotation =
                Quaternion.LookRotation(
                    labelCanvas.transform.position - Camera.main.transform.position
                );
        }
    }
}