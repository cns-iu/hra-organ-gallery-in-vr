using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// A class to get R03 scene information from PlayerPrefs and then process it to determine what to show in the scene. Gets user input information form the UIEventRelay and then processes it to determine what to show in the scene. 
    /// </summary>
    public class VisualizationProcessor : MonoBehaviour
    {
        void OnEnable()
        {
            UIEventRelay.OnSceneConfigChanged += HandleSceneConfigChanged;
        }

        private void HandleSceneConfigChanged(HRApopSceneConfig config)
        {
            Debug.Log($"Received scene config: {config.name}");
        }
    }
}
