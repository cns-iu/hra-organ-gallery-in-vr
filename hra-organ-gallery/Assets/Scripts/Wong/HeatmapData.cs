using System;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    [CreateAssetMenu(menuName = "HRA/Heatmap Data", fileName = "HeatmapData")]
    public class HeatmapData : ScriptableObject
    {
        [Serializable]
        public struct Row
        {
            public int id;
            public float value;
        }

        [Tooltip("Rows imported from CSV (id, value).")]
        public List<Row> rows = new List<Row>();
    }
}
