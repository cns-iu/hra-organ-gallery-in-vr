using UnityEngine;

public class AlwaysLookAtUser : MonoBehaviour
{
    private Transform cameraTransform;
    [SerializeField] private bool onlyRotateAroundY = false;
    [SerializeField] private float yOffset = 0;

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
            // Optional: keep only Y-axis rotation (good for billboards++)
            if (onlyRotateAroundY)
            {
                Vector3 targetPosition = new Vector3(cameraTransform.position.x, transform.position.y, cameraTransform.position.z);
                transform.LookAt(targetPosition);
                transform.rotation *= Quaternion.Euler(0f, yOffset, 0f);
            }
            else
            {
                // Make this object look at the camera
                transform.LookAt(cameraTransform);
            }
            
        }
    }
}
