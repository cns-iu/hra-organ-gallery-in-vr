using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public class FaceUser : MonoBehaviour
    {
        private TMP_Text text;

        private void Start()
        {
            text = GetComponentInChildren<TMP_Text>();
            text.text = $"Next order of magnitude:\n{SetTextFromLevel()}";
        }

        // Update is called once per frame
        void Update()
        {
            // text.transform.LookAt(Camera.main.transform);
            // text.transform.Rotate(0f, 180f, 0f);
        }

        string SetTextFromLevel() {
            return ElevatorLevelManager.Instance.LevelList.levels.Where(l => l.levelName == SceneManager.GetActiveScene().name).First().objectInSky;
        }
    }
}
