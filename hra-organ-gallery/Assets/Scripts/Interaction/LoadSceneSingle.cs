using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class LoadSceneSingle : SceneManagementUtils
    {

        [SerializeField] private SOLevelIndex _levelIndex;
        [SerializeField] private string loadNext;
        private bool showElevatorTransitionScene = true;

        private void Awake()
        {
            StartCoroutine(InitAfterFrame());
        }

        private IEnumerator InitAfterFrame()
        {
            yield return null; // wait one frame to let other Awake()s run

            if (ElevatorLevelManager.Instance == null)
            {
                Debug.LogError("ElevatorLevelManager not found!");
                yield break;
            }

            GetComponentInChildren<XRGrabInteractable>()
                .selectEntered
                .AddListener((SelectEnterEventArgs args) =>
                {
                    HandleUserClick();
                });
        }

        private void HandleUserClick()
        {
            showElevatorTransitionScene = ToggleElevatorScenes.Instance.ShowElevatorTransitionScene;
            if (_levelIndex != null)
            {
                loadNext = DecideNextScene(showElevatorTransitionScene);

                if (showElevatorTransitionScene)
                {
                    PlayerPrefs.SetInt("CurrentPower", ElevatorLevelManager.Instance.LevelList.levels.Where(l => SceneManager.GetActiveScene().name == l.levelName).FirstOrDefault().power);
                    PlayerPrefs.SetString("TargetScene", _levelIndex.levelName);

                    string targetScene = PlayerPrefs.GetString("TargetScene");
                }
            }

            StartCoroutine(LoadSceneAsync(loadNext));
        }

        private string DecideNextScene(bool show)
        {
            return showElevatorTransitionScene
                    ? $"LoadingScreen-10_{_levelIndex.power}"
                    : _levelIndex.levelName;
        }

        IEnumerator LoadSceneAsync(string levelName)
        {

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(levelName);

            // Wait until the asynchronous scene fully loads
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
        }
    }
}
