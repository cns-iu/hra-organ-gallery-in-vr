using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [Serializable]
    public class SOConfocalDataset : ScriptableObject
    {
        [SerializeField] public List<RowConfocal> rows = new List<RowConfocal>();
    }
}
