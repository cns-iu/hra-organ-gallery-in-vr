using Assets.Scripts.Data;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

namespace HRAOrganGallery
{
    public class CellTypeDisplay : MonoBehaviour
    {
        public TMP_Text cellCounts;
        private readonly Dictionary<string, int> entityTypeCount = new Dictionary<string, int>();
        private readonly HashSet<GameObject> uniqueEntity = new HashSet<GameObject>();
        private CellLayerInteractor[] interactors;
        private readonly StringBuilder textBuilder = new StringBuilder();
        private const float UPDATE_INTERVAL = 0.3f;
        private float _timer;
        private CellLogger cellLogger;

        void Awake() => cellLogger = GetComponent<CellLogger>();

        void Start() => cellCounts = GetComponent<TMP_Text>();

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < UPDATE_INTERVAL) return;

            _timer = 0f;
            UpdateCellCounts();

            cellLogger.LogCells(uniqueEntity);            
        }



        // Implemented to prevent heavy load and lag
        private void UpdateCellCounts()
        {
            interactors = FindObjectsOfType<CellLayerInteractor>();
            uniqueEntity.Clear();
            entityTypeCount.Clear();
            textBuilder.Clear();

            // Cell gameObject collection from probingCylinder Selection/Hover
            foreach (var interactor in interactors)
            {
                if (interactor.SelectedCells == null) continue;

                foreach (var cell in interactor.SelectedCells)
                {
                    if (cell == null) continue;
                    uniqueEntity.Add(cell.gameObject);
                }
            }

            // Entity type collection
            foreach (var cell in uniqueEntity)
            {
                if (cell == null) continue;
                var cellData = cell.GetComponent<CellData>();
                if (cellData == null) continue;

                string cellTypeName = cellData.CellType;
                entityTypeCount.TryGetValue(cellTypeName, out int currentCount);
                entityTypeCount[cellTypeName] = currentCount + 1;
            }

            // Predefined key types
            string[] keyTypes = { "Cell Type", "Neighborhood", "Community", "Tissue Unit" };
            var uniqueCounts = new Dictionary<string, int>();
            foreach (var keyType in keyTypes)
            {
                uniqueCounts[keyType] = 0;
            }

            // Count how many unique keys contain each keyType
            foreach (var key in entityTypeCount.Keys)
            {
                foreach (var keyType in keyTypes)
                {
                    if (key.Contains(keyType))
                    {
                        uniqueCounts[keyType]++;
                        break;
                    }
                }
            }

            // Printing unique counts to Canvas
            textBuilder.Append("Unique Entity Type Counts");
            foreach (var item in uniqueCounts)
            {
                textBuilder.AppendLine().Append(item.Key).Append(": ").Append(item.Value);
            }

            cellCounts.text = textBuilder.ToString();
        }
    }
}
