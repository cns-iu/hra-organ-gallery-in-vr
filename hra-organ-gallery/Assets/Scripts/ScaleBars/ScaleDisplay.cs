using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public enum ScaleType { Global, Local }

    /// <summary>
    /// Sets text components to display scale and icon
    /// </summary>
    public class ScaleDisplay : MonoBehaviour
    {
        [SerializeField] private ScaleType scaleType;
        [SerializeField] private TMP_Text scaleLabel;
        [SerializeField] private TMP_Text iconLabel;

        private void Start()
        {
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

            scaleLabel.text = scale;

            if(iconLabel)
                iconLabel.text = objectShown;

        }
    }
}
