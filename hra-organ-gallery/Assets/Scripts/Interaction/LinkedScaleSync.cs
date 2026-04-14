using UnityEngine;

public class LinkedScaleSync : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] linkedObjects;

    [Header("Settings")]
    [SerializeField] private bool useUniformScaleOnly = true;
    [SerializeField] private float tolerance = 0.0001f;

    private Vector3[] lastScales;
    private bool isUpdating = false;

    private void Start()
    {
        if (linkedObjects == null || linkedObjects.Length < 2)
        {
            Debug.LogError("LinkedScaleSync: Assign at least two transforms.");
            enabled = false;
            return;
        }

        lastScales = new Vector3[linkedObjects.Length];

        for (int i = 0; i < linkedObjects.Length; i++)
        {
            if (linkedObjects[i] == null)
            {
                Debug.LogError($"LinkedScaleSync: Linked object at index {i} is null.");
                enabled = false;
                return;
            }

            lastScales[i] = linkedObjects[i].localScale;
        }
    }

    private void LateUpdate()
    {
        if (isUpdating)
            return;

        int sourceIndex = -1;

        for (int i = 0; i < linkedObjects.Length; i++)
        {
            if (!Approximately(linkedObjects[i].localScale, lastScales[i]))
            {
                sourceIndex = i;
                break;
            }
        }

        if (sourceIndex == -1)
            return;

        ApplyScaleToOthers(sourceIndex);
    }

    private void ApplyScaleToOthers(int sourceIndex)
    {
        isUpdating = true;

        Transform source = linkedObjects[sourceIndex];
        Vector3 currentSourceScale = source.localScale;
        Vector3 previousSourceScale = lastScales[sourceIndex];

        Vector3 ratio;

        if (useUniformScaleOnly)
        {
            float factor = currentSourceScale.x / previousSourceScale.x;
            ratio = Vector3.one * factor;
        }
        else
        {
            ratio = new Vector3(
                currentSourceScale.x / previousSourceScale.x,
                currentSourceScale.y / previousSourceScale.y,
                currentSourceScale.z / previousSourceScale.z
            );
        }

        for (int i = 0; i < linkedObjects.Length; i++)
        {
            if (i == sourceIndex)
                continue;

            linkedObjects[i].localScale = Vector3.Scale(linkedObjects[i].localScale, ratio);
        }

        for (int i = 0; i < linkedObjects.Length; i++)
        {
            lastScales[i] = linkedObjects[i].localScale;
        }

        isUpdating = false;
    }

    private bool Approximately(Vector3 a, Vector3 b)
    {
        return Vector3.SqrMagnitude(a - b) < tolerance * tolerance;
    }

    public void RefreshCache()
    {
        if (linkedObjects == null || linkedObjects.Length == 0)
            return;

        if (lastScales == null || lastScales.Length != linkedObjects.Length)
            lastScales = new Vector3[linkedObjects.Length];

        for (int i = 0; i < linkedObjects.Length; i++)
        {
            if (linkedObjects[i] != null)
                lastScales[i] = linkedObjects[i].localScale;
        }
    }
}