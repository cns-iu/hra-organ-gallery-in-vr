using UnityEngine;
using System.Collections;

public class ArrowPingPong : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;
    public float duration = 3f;

    float startTime;
    Quaternion upRotation;
    Quaternion downRotation;

    void Start()
    {
        startTime = Time.time;
        upRotation   = transform.rotation;
        // flip 180° around Z (in-plane)
        downRotation = upRotation * Quaternion.Euler(0f, 0f, 180f);
        StartCoroutine(MoveArrow());
    }

    IEnumerator MoveArrow()
    {
        while (true)
        {
            float raw        = (Time.time - startTime) / duration;
            float t          = Mathf.PingPong(raw, 1f);
            bool descending  = Mathf.Repeat(raw, 2f) < 1f;

            // move
            transform.position = Vector3.Lerp(topPoint.position, bottomPoint.position, t);
            // rotate: flipped when descending, original when ascending
            transform.rotation = descending ? downRotation : upRotation;

            yield return null;
        }
    }
}