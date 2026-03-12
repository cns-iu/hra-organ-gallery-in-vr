using UnityEngine;

public class LinkedScaleSync : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform objectA;
    [SerializeField] private Transform objectB;

    [Header("Settings")]
    [SerializeField] private bool useUniformScaleOnly = true;
    [SerializeField] private float tolerance = 0.0001f;

    private Vector3 lastScaleA;
    private Vector3 lastScaleB;

    private bool isUpdating = false;

    private void Start()
    {
        if (objectA == null || objectB == null)
        {
            Debug.LogError("LinkedScaleSync: Assign both object references.");
            enabled = false;
            return;
        }

        lastScaleA = objectA.localScale;
        lastScaleB = objectB.localScale;
    }

    private void LateUpdate()
    {
        if (isUpdating)
            return;

        // Detect scale change on A
        if (!Approx(objectA.localScale, lastScaleA))
        {
            ApplyScaleRatio(objectA, objectB, ref lastScaleA, ref lastScaleB);
        }
        // Detect scale change on B
        else if (!Approx(objectB.localScale, lastScaleB))
        {
            ApplyScaleRatio(objectB, objectA, ref lastScaleB, ref lastScaleA);
        }
    }

    private void ApplyScaleRatio(Transform source, Transform target, ref Vector3 lastSourceScale, ref Vector3 lastTargetScale)
    {
        isUpdating = true;

        Vector3 newSourceScale = source.localScale;
        Vector3 ratio;

        if (useUniformScaleOnly)
        {
            float sourceFactor = newSourceScale.x / lastSourceScale.x;
            ratio = Vector3.one * sourceFactor;
        }
        else
        {
            ratio = new Vector3(
                newSourceScale.x / lastSourceScale.x,
                newSourceScale.y / lastSourceScale.y,
                newSourceScale.z / lastSourceScale.z
            );
        }

        target.localScale = Vector3.Scale(target.localScale, ratio);

        lastSourceScale = newSourceScale;
        lastTargetScale = target.localScale;

        isUpdating = false;
    }

    private bool Approx(Vector3 a, Vector3 b)
    {
        return Vector3.SqrMagnitude(a - b) < tolerance * tolerance;
    }
}