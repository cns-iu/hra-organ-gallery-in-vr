using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [
    CreateAssetMenu(
        fileName = "ElevatorTransitionParameters",
        menuName = "ScriptableObjects/ElevatorTransitionParameters",
        order = 2)
    ]
    public class SOElevatorTransitionParameters : ScriptableObject
    {
        public float duration = 30; // number of seconds the elevator ride takes
    }
}
