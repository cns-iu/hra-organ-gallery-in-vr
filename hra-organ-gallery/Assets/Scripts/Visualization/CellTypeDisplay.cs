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
        private readonly Dictionary<string, int> cellTypeCount = new Dictionary<string, int>();
        private readonly HashSet<GameObject> uniqueCells = new HashSet<GameObject>();
        private CellLayerInteractor[] interactors;
        private readonly StringBuilder textBuilder = new StringBuilder();
        private const float UPDATE_INTERVAL = 0.3f;
        private float _timer;

        void Start() => cellCounts = GetComponent<TMP_Text>();

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < UPDATE_INTERVAL) return;

            _timer = 0f;
            UpdateCellCounts();
        }

        private void UpdateCellCounts()
        {
            // Cache interactors once per update
            interactors = FindObjectsOfType<CellLayerInteractor>();

            // Reset collections
            uniqueCells.Clear();
            cellTypeCount.Clear();
            textBuilder.Clear();

            // Collect unique cells
            foreach (var interactor in interactors)
            {
                if (interactor.SelectedCells == null) continue;

                foreach (var cell in interactor.SelectedCells)
                {
                    if (cell == null) continue;
                    uniqueCells.Add(cell.gameObject);
                }
            }

            // Count cell types
            foreach (var cell in uniqueCells)
            {
                if (cell == null) continue;

                var cellData = cell.GetComponent<CellData>();
                if (cellData == null) continue;

                string cellTypeName = cellData.CellType;
                cellTypeCount[cellTypeName] = cellTypeCount.ContainsKey(cellTypeName)
                    ? cellTypeCount[cellTypeName] + 1
                    : 1;
            }

            // Build display text
            textBuilder.AppendLine("Cell Type Counts:");
            foreach (var item in cellTypeCount)
            {
                textBuilder.AppendLine($"{item.Key}: {item.Value}");
            }

            cellCounts.text = textBuilder.ToString();
        }
    }
}
