using System;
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
            UIEventRelay.OnUserUIInput += HandleSceneConfigChanged;
        }

        private void HandleSceneConfigChanged(Dictionary<string, bool> userInputProvided)
        {
            Debug.Log($"Received scene config: {string.Join(", ", userInputProvided)}");
            
            //mmake config

            //broadcast config
        }
    }
}

[Serializable]
public class HRApopSceneConfig
{
    //AS to highlight
    //AS to show
    public string name;

}