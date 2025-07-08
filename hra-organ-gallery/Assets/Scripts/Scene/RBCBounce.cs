using UnityEngine;

public class RBCMotion : MonoBehaviour
{
    private Vector3 originalPosition;
    private Vector3 floatOffset;
    private float moveSpeed;
    private float floatAmplitude;
    private float floatFrequency;

    void Start()
    {
        originalPosition = transform.position;

        // 5x bigger random drifting offset
        floatOffset = new Vector3(
            Random.Range(-7.5f, 7.5f),  // was -1.5 to 1.5
            Random.Range(-2.5f, 2.5f),  // was -0.5 to 0.5
            Random.Range(-7.5f, 7.5f)
        );

        // 5x stronger bounce and slightly higher frequency
        moveSpeed = Random.Range(0.5f, 2.0f);
        floatAmplitude = Random.Range(1.5f, 3.0f);    // was 0.3 to 0.6
        floatFrequency = Random.Range(1.5f, 3.5f);    // was 1 to 2.5
    }

    void Update()
    {
        float time = Time.time * floatFrequency;

        float bounce = Mathf.Sin(time) * floatAmplitude;

        transform.position = originalPosition + floatOffset + new Vector3(0f, bounce, 0f);
    }
}