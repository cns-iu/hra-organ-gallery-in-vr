using UnityEngine;
using System.Collections;

public class ElevatorPingPong : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;
    public float duration = 3f;

    void Start()
    {
        transform.position = topPoint.position;
        StartCoroutine(MoveElevator());
    }

/// <summary>
/// This function transforms object (elevator) from point A to B based on duration parameter
/// </summary>
/// <returns>An IEnumerator</returns>
    IEnumerator MoveElevator()
    {
        float startTime = Time.time;
        while (true)
        {
            float t = Mathf.PingPong((Time.time - startTime) / duration, 1f);
            transform.position = Vector3.Lerp(topPoint.position, bottomPoint.position, t);
            yield return null;
        }
    }
}