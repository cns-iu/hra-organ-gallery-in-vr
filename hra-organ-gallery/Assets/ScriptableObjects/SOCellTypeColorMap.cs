using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [CreateAssetMenu(
        fileName = "CellTypeColorMap",
        menuName = "HRA/Cell Type Color Map")]
    public class SOCellTypeColorMap : ScriptableObject
    {
        [SerializeField] public List<CellTypeColorPair> values = new List<CellTypeColorPair>();
    }
}
