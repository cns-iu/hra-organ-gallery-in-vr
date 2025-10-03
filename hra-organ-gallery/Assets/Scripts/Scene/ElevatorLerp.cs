using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using HRAOrganGallery;

public class ElevatorPingPong : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;
    public float duration = 3f;
    [SerializeField] private SOLevelIndex levelIndex;

    private ParticleSystem particles;

    void Start()
    {
        particles = GetComponentInChildren<ParticleSystem>();

        int previousPower = PlayerPrefs.GetInt("CurrentPower", 0);
        int currentPower = levelIndex.power;
        bool movingDown = currentPower < previousPower;

        if (movingDown)
        {
            transform.position = topPoint.position;
            if (particles != null)
            {
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                particles.transform.localRotation = Quaternion.Euler(270, 0, 0);
                particles.transform.localPosition = new Vector3(0, -6.36f, 0);
                particles.Play();
            }
        }
        else
        {
            transform.position = bottomPoint.position;
            if (particles != null)
            {
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                particles.transform.localRotation = Quaternion.Euler(90, 0, 0);
                particles.transform.localPosition = new Vector3(0, 6.36f, 0);
                particles.Play();
            }
        }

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

        SceneManager.LoadSceneAsync(levelIndex.levelName);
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