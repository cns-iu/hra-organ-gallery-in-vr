using UnityEngine;

public class AlwaysLookAtUser : MonoBehaviour
{
    private Transform cameraTransform;

    void Start()
    {
        // Find the main camera in the scene
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("No main camera found. Please tag your camera as 'MainCamera'.");
        }
    }

    void LateUpdate()
    {
        if (cameraTransform != null)
        {
            // Make this object look at the camera
            transform.LookAt(cameraTransform);

            // Optional: keep only Y-axis rotation (good for billboards)
            // Vector3 targetPosition = new Vector3(cameraTransform.position.x, transform.position.y, cameraTransform.position.z);
            // transform.LookAt(targetPosition);
        }
    }
}
