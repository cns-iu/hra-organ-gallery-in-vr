using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class LoadingDotAnimation : MonoBehaviour
    {
        [SerializeField] private float duration = 1f;
        [SerializeField] private Vector3 startPosition;
        [SerializeField] private Vector3 endPosition;
        [SerializeField] private float distance = 75f;
        [SerializeField] private int order = 0;

        private void Awake()
        {
            startPosition = GetComponent<RectTransform>().position;
            endPosition = startPosition + new Vector3(0, distance, 0);

            float delay = 0f;

            switch (order)
            {
                case 0:
                    delay = 0f;
                    break;
                case 1:
                    delay = .75f;
                    break;
                case 2:
                    delay = 1.5f;
                    break;
                default:
                    break;
            }

            StartCoroutine(Delay(delay));

        }

        private IEnumerator Delay(float delay)
        {
            yield return new WaitForSeconds(delay);
            StartCoroutine(Bounce(true));
        }

        private IEnumerator Bounce(bool goesUp)
        {


            float elapsed = 0f;

            while (elapsed < duration)
            {
                GetComponent<RectTransform>().position = Vector3.Lerp(
                    goesUp ? startPosition : endPosition,
                    goesUp ? endPosition : startPosition,
                    elapsed / duration
                    );

                elapsed += Time.deltaTime;
                yield return null;
            }

        }
    }
}
