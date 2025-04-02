using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class LoadSceneSingle : SceneManagementUtils
    {

        [SerializeField]
        private SOLevelIndex _levelIndex;

        private void Awake()
        {
            GetComponentInChildren<XRGrabInteractable>()
                .selectEntered
                .AddListener((SelectEnterEventArgs args) =>
                {
                    StartCoroutine(LoadSceneAsync(_levelIndex.levelName));
                });
        }

        IEnumerator LoadSceneAsync(string levelName)
        {

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_levelIndex.levelName);

            // Wait until the asynchronous scene fully loads
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
        }
    }
}
