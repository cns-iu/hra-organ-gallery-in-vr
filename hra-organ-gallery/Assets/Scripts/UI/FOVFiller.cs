using UnityEngine;
using UnityEngine.UI;

public class FOVFiller : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform imageRectTransform;
    [SerializeField] private float distanceFromCamera = 2f;

    void Start()
    {
        SetupCanvasForFullFOV();
        canvas = GetComponent<Canvas>();
    }

    void SetupCanvasForFullFOV()
    {
        // Ensure canvas is in world space
        canvas.renderMode = RenderMode.WorldSpace;

        // Position the canvas in front of the camera
        Transform cameraTransform = Camera.main.transform;
        canvas.transform.position = cameraTransform.position + cameraTransform.forward * distanceFromCamera;
        canvas.transform.rotation = cameraTransform.rotation;

        // Calculate the size needed to fill FOV
        float fov = Camera.main.fieldOfView;
        float aspect = Camera.main.aspect;

        // Convert FOV to radians and calculate height
        float fovRadians = fov * Mathf.Deg2Rad;
        float height = 2.0f * distanceFromCamera * Mathf.Tan(fovRadians / 2.0f);
        float width = height * aspect;

        // Apply size to the image
        imageRectTransform.sizeDelta = new Vector2(width, height);
    }

    // Optional: Keep canvas aligned with camera if needed
    void Update()
    {
        Transform cameraTransform = Camera.main.transform;
        canvas.transform.position = cameraTransform.position + cameraTransform.forward * distanceFromCamera;
        canvas.transform.rotation = cameraTransform.rotation;
    }
}