using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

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
        private CellId cellId;

        private Coroutine resetRoutine;

        private void Awake()
        {
            defaultPosition = transform.position;
            defaultRotation = transform.rotation;
            defaultScale = transform.localScale;
            cellId = GetComponent<CellId>();
        }

        private void OnEnable()
        {
            AfterInteractResetCells.OnOrganResetClicked += HandleReset;
        }

        private void OnDisable()
        {
            AfterInteractResetCells.OnOrganResetClicked -= HandleReset;
        }

        /// <summary>
        /// Finds the matching socket for this cell by CellId.
        /// Returns the socket's transform if found, null otherwise.
        /// </summary>
        private Transform FindMatchingSocket()
        {
            if (cellId == null || string.IsNullOrEmpty(cellId.Id))
                return null;

            // Find all socket interactors in the scene
            XRSocketInteractor[] allSockets = FindObjectsByType<XRSocketInteractor>(FindObjectsSortMode.None);
            
            foreach (var socket in allSockets)
            {
                var socketCellId = socket.GetComponent<CellId>();
                if (socketCellId != null && socketCellId.Id == cellId.Id)
                {
                    return socket.transform;
                }
            }

            return null;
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

            // Find the matching socket to get the current target position (accounts for parent scale)
            Transform socketTransform = FindMatchingSocket();
            Vector3 targetPosition = socketTransform != null ? socketTransform.position : defaultPosition;
            Quaternion targetRotation = socketTransform != null ? socketTransform.rotation : defaultRotation;
            Vector3 targetScale = defaultScale;

            float elapsed = 0f;

            while (elapsed < resetTime)
            {
                float t = elapsed / resetTime;

                transform.position = Vector3.Lerp(startPosition, targetPosition, t);
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPosition;
            transform.rotation = targetRotation;
            transform.localScale = targetScale;
        }
    }
}
