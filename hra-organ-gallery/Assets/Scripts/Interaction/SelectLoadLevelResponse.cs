using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public class SelectLoadLevelResponse : MonoBehaviour, ISelect
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnLoadSceneStart = null;
        }

        public static event Action<bool> OnLoadSceneStart;
        [SerializeField] private SOLevelIndex _levelIndex;

        public void OnSelectEnter()
        {
            StartCoroutine(LoadScene(_levelIndex.levelName));
            Debug.Log(gameObject.name + " clicked");
        }

        public void OnSelectExit()
        {
            //nothing should happen
        }

        public IEnumerator LoadScene(string sceneName)
        {
            yield return null;

            //invoke event START
            OnLoadSceneStart?.Invoke(true);

            //Begin to load the scene we specify
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            //Don't let the Scene activate until you allow it to
            asyncOperation.allowSceneActivation = false;

            //When the load is still in progress, output the Text and progress bar
            while (!asyncOperation.isDone)
            {
                //Output the current progress
                // Debug.Log("Loading progress: " + (asyncOperation.progress * 100) + "%");
                //m_Text.text = "Loading progress: " + (asyncOperation.progress * 100) + "%";

                // Check if the load has finished
                if (asyncOperation.progress >= 0.90f)
                {
                    //Activate the Scene
                    asyncOperation.allowSceneActivation = true;
                }

                yield return null;

                //invoke event END
                OnLoadSceneStart?.Invoke(false);
            }
        }

        
    }
}
