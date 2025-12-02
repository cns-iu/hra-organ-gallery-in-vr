using System.Collections;
using UnityEngine;

namespace HRAOrganGallery
{
    public class OnResetCells : MonoBehaviour
    {
        [Header("Reset Settings")]
        [Tooltip("Time in seconds to smoothly move the cell back.")]
        public float resetTime = 1.5f;

        private Vector3 defaultPosition;
        private Quaternion defaultRotation;
        private Vector3 defaultScale;

        private Coroutine resetRoutine;

        private void Awake()
        {
            defaultPosition = transform.position;
            defaultRotation = transform.rotation;
            defaultScale = transform.localScale;
        }

        private void OnEnable()
        {
            AfterInteractResetCells.OnOrganResetClicked += HandleReset;
        }

        private void OnDisable()
        {
            AfterInteractResetCells.OnOrganResetClicked -= HandleReset;
        }


        private void HandleReset()
        {
            if (resetRoutine != null)
                StopCoroutine(resetRoutine);

            resetRoutine = StartCoroutine(SmoothReset());
        }

        private IEnumerator SmoothReset()
        {
            Vector3 startPosition = transform.position;
            Quaternion startRotation = transform.rotation;
            Vector3 startScale = transform.localScale;

            float elapsed = 0f;

            while (elapsed < resetTime)
            {
                float t = elapsed / resetTime;

                transform.position = Vector3.Lerp(startPosition, defaultPosition, t);
                transform.rotation = Quaternion.Slerp(startRotation, defaultRotation, t);
                transform.localScale = Vector3.Lerp(startScale, defaultScale, t);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = defaultPosition;
            transform.rotation = defaultRotation;
            transform.localScale = defaultScale;
        }
    }
}
