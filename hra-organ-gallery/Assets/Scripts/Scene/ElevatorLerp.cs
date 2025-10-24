using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using HRAOrganGallery;

public class ElevatorLerp : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;
    public SOElevatorTransitionParameters parameters;
    private float duration = 3f;
    private string targetScene;
    [SerializeField] private SOLevelIndex levelIndex;

    private ParticleSystem particles;

    private void Awake() {
        targetScene = PlayerPrefs.GetString("TargetScene");

        duration = parameters.duration;
    }

    void Start()
    {
        particles = GetComponentInChildren<ParticleSystem>();

        int previousPower = PlayerPrefs.GetInt("CurrentPower", 0);
        int currentPower = levelIndex.power;
        bool movingDown = currentPower < previousPower;

        // Set elevator start position
        transform.position = movingDown ? topPoint.position : bottomPoint.position;

        // Configure and play particles if present
        if (particles != null)
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            float angle = movingDown ? 270f : 90f;
            float yOffset = movingDown ? -6.36f : 6.36f;

            particles.transform.localRotation = Quaternion.Euler(angle, 0, 0);
            particles.transform.localPosition = new Vector3(0, yOffset, 0);
            particles.Play();
        }

        // Save current power and start elevator movement
        PlayerPrefs.SetInt("CurrentPower", currentPower);
        PlayerPrefs.Save();

        StartCoroutine(MoveElevatorAndLoadDestination(movingDown));
    }


    IEnumerator MoveElevatorAndLoadDestination(bool moveDown)
    {
        Transform startPoint = moveDown ? topPoint : bottomPoint;
        Transform endPoint = moveDown ? bottomPoint : topPoint;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            yield return null;
        }

        transform.position = endPoint.position;

        SceneManager.LoadSceneAsync(targetScene);
    }
}












//ORIGINAL SCRIPT
//using UnityEngine;
//using System.Collections;

//public class ElevatorPingPong : MonoBehaviour
//{
//    public Transform topPoint;
//    public Transform bottomPoint;
//    public float duration = 3f;

//    void Start()
//    {
//        transform.position = topPoint.position;
//        StartCoroutine(MoveElevator());
//    }

///// <summary>
///// This function transforms object (elevator) from point A to B based on duration parameter
///// </summary>
///// <returns>An IEnumerator</returns>
//    IEnumerator MoveElevator()
//    {
//        float startTime = Time.time;
//        while (true)
//        {
//            float t = Mathf.PingPong((Time.time - startTime) / duration, 1f);
//            transform.position = Vector3.Lerp(topPoint.position, bottomPoint.position, t);
//            yield return null;
//        }
//    }
//}