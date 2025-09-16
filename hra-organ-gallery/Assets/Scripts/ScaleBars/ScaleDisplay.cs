using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public enum ScaleType { Global, Local}
    public class ScaleDisplay : MonoBehaviour
    {
        [SerializeField] private ScaleType scaleType;
        private List<TMP_Text> _texts = new List<TMP_Text>();

        private void Start()
        {
            _texts = GetComponentsInChildren<TMP_Text>().ToList();

            Scene activeScene = SceneManager.GetActiveScene();

            // Get the name of the active scene
            string sceneName = activeScene.name;

            //initialize variable to hold text for scale
            string scale = "SCALE";

            //initialize variable to hold name of object in clube
            string objectShown = "";

            //Get the label from the level index

            SOLevelIndex index = ElevatorLevelManager
                    .Instance
                    .LevelList
                    .levels
                    .Where(l => l.levelName == sceneName)
                    .First();

            switch (scaleType)
            {
                case ScaleType.Global:
                    scale = index.scaleGlobal;
                    objectShown = index.objectInCube;

                    break;

                case ScaleType.Local:
                    scale = index.scaleLocalMeasure;
                    objectShown = index.objectInSmallerCube;
                    break;

                default:
                    break;
            }
            

            //set all texts
            _texts
                .ForEach(t =>
                {
                    t.text = scale + "\n" + objectShown;
                });
        }
    }
}
