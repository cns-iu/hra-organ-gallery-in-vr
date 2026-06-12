using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [CreateAssetMenu(fileName = "NewTask", menuName = "Tasks")]
    public class TaskSO : ScriptableObject
    {
        [SerializeField] private string taskText;

    }
}
