using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [
        CreateAssetMenu(
            fileName = "ElevatorLevel",
            menuName = "ScriptableObjects/ElevatorLevel",
            order = 1)
    ]
    public class SOLevelIndex : ScriptableObject
    {
        public int power;

        public string levelName;

        public string scaleGlobal;

        public string scaleLocalMeasure;

        public string objectInSky;

        public string objectInCube;

        public string objectInSmallerCube;

    }
}
