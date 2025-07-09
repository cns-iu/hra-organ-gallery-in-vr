using UnityEngine;

public class RBCMotion : MonoBehaviour
{
    private Vector3 originalPosition;
    private Vector3 floatOffset;
    private float bounceTimer;

    [Header("Drift Settings")]
    [SerializeField] private float driftRangeXZ = 7.5f;
    [SerializeField] private float driftRangeY = 2.5f;

    [Header("Bounce Settings")]
    [SerializeField] private float bounceDistance = 2.0f;  // Vertical bounce height
    [SerializeField] private float bounceCycleDuration = 2.0f; // Time for one up/down cycle (seconds)

    void Start()
    {
        originalPosition = transform.position;

        // Set random drift direction
        floatOffset = new Vector3(
            Random.Range(-driftRangeXZ, driftRangeXZ),
            Random.Range(-driftRangeY, driftRangeY),
            Random.Range(-driftRangeXZ, driftRangeXZ)
        );

        bounceTimer = Random.Range(0f, Mathf.PI * 2); // Random phase offset
    }

    void Update()
    {
        bounceTimer += Time.deltaTime * (2 * Mathf.PI / bounceCycleDuration); // Full sine wave per duration

        float bounce = Mathf.Sin(bounceTimer) * bounceDistance;

        transform.position = originalPosition + floatOffset + new Vector3(0f, bounce, 0f);
    }
}