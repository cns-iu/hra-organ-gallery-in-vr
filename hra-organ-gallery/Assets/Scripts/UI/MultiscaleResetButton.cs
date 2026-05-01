using System.Collections;
using UnityEngine;

public class MultiscaleResetButton : MonoBehaviour
{
    [Header("Principal Object")]
    [SerializeField] private Transform principalObject;

    [Header("Linked Scale Sync")]
    [SerializeField] private LinkedScaleSync linkedScaleSync;

    [Header("Optional: also reset these transforms' scales")]
    [SerializeField] private Transform[] resetScaleTargets;

    private Vector3 principalStartPosition;
    private Quaternion principalStartRotation;
    private Vector3 principalStartScale;

    private Vector3[] targetStartScales;
    private bool hasCapturedInitialState;

    private void Start()
    {
        StartCoroutine(CaptureInitialStateAfterStart());
    }

    private IEnumerator CaptureInitialStateAfterStart()
    {
        yield return null; // waits until all Start() calls have run

        if (principalObject == null)
        {
            Debug.LogError("MultiscaleResetButton: Principal object is not assigned.");
            enabled = false;
            yield break;
        }

        principalStartPosition = principalObject.position;
        principalStartRotation = principalObject.rotation;
        principalStartScale = principalObject.localScale;

        if (resetScaleTargets != null && resetScaleTargets.Length > 0)
        {
            targetStartScales = new Vector3[resetScaleTargets.Length];

            for (int i = 0; i < resetScaleTargets.Length; i++)
            {
                if (resetScaleTargets[i] == null)
                {
                    Debug.LogError($"MultiscaleResetButton: resetScaleTargets[{i}] is null.");
                    enabled = false;
                    yield break;
                }

                targetStartScales[i] = resetScaleTargets[i].localScale;
            }
        }

        hasCapturedInitialState = true;

        if (linkedScaleSync != null)
            linkedScaleSync.RefreshCache();
    }

    public void ResetSceneState()
    {
        if (!hasCapturedInitialState)
            return;

        principalObject.position = principalStartPosition;
        principalObject.rotation = principalStartRotation;
        principalObject.localScale = principalStartScale;

        if (resetScaleTargets != null && targetStartScales != null)
        {
            for (int i = 0; i < resetScaleTargets.Length; i++)
            {
                if (resetScaleTargets[i] != null)
                    resetScaleTargets[i].localScale = targetStartScales[i];
            }
        }

        if (linkedScaleSync != null)
            linkedScaleSync.RefreshCache();
    }
}