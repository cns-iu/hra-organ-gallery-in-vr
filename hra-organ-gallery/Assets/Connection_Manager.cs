using UnityEngine;

public class HeartConnections : MonoBehaviour
{
    [Header("Heart Anchors")]
    [SerializeField] private Transform livingAnchor;
    [SerializeField] private Transform carcassAnchor;


    [Header("Label")]
    [SerializeField] private string labelText = "Cardiac Chamber";
    [SerializeField] private float labelOffset = 0.02f;
    [SerializeField] private float labelSize = 0.1f;

    private LineRenderer lineRenderer;
    private TextMesh labelMesh;

    void Awake()
    {
    // ----- Line Renderer -----
    lineRenderer = GetComponent<LineRenderer>();
    lineRenderer.positionCount = 2;
    lineRenderer.startWidth = .02f;
    lineRenderer.endWidth = .02f;
                                   
    // ----- Label -----
    GameObject labelObj = new GameObject("Label");
    labelObj.transform.SetParent(transform);

    labelMesh = labelObj.AddComponent<TextMesh>();
    labelMesh.text = labelText;
    labelMesh.fontSize = 64;
    labelMesh.color = new Color32(0x20, 0x1E, 0x3D, 0xFF);
    labelMesh.characterSize = labelSize;
    labelMesh.anchor = TextAnchor.MiddleCenter;
    }

    void LateUpdate()
    {
        if (!livingAnchor || !carcassAnchor)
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

        labelMesh.transform.position = midpoint + lineUp * labelOffset;

        // Face the camera
        if (Camera.main != null)
        {
            labelMesh.transform.rotation =
                Quaternion.LookRotation(
                    labelMesh.transform.position - Camera.main.transform.position
                );
        }
    }
}
