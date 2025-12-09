using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace HRAOrganGallery
{
    public class HeatmapController : MonoBehaviour
    {
        [Header("Scene References")]
        public Transform cellRig;

        [Header("Data Assets (in same order as dropdown)")]
        public List<HeatmapData> datasets;

        [Header("UI")]
        public TMP_Dropdown dropdown;   // assign in inspector
        public HeatmapLegend legend;    // optional

        [Header("Cell Name Settings")]
        public string cellNamePrefix = "cell_";
        public int idDigits = 3;
        public bool useZeroPadding = true;

        [Header("Heatmap Settings")]
        public Gradient colorRamp;
        public Color missingColor = Color.gray;
        public bool applyPropertiesToMissing = true;

        [Header("Material Properties")]
        public float metallicValue = 0f;
        public float smoothnessValue = 0.5f;
        public float emissionIntensity = 0f;

        [SerializeField] private string baseColorProp = "_BaseColor";
        [SerializeField] private string colorProp = "_Color";
        [SerializeField] private string metallicProp = "_Metallic";
        [SerializeField] private string smoothnessProp = "_Smoothness";
        [SerializeField] private string emissionProp = "_EmissionColor";

        // internal cache
        private readonly Dictionary<string, Renderer> cellByName = new();
        private MaterialPropertyBlock mpb;

        private void Awake()
        {
            mpb = new MaterialPropertyBlock();
            CacheCells();
            ClearHeatmap();

            if (dropdown != null)
                dropdown.onValueChanged.AddListener(OnDropdownChanged);
        }

        private void OnDropdownChanged(int index)
        {
            
            if (index <= 0)
            {
                // NONE selected
                ClearHeatmap();
                if (legend != null) legend.HideLegend();
                return;
            }

            if (index < datasets.Count && datasets[index] != null)
            {
                ApplyHeatmap(datasets[index]);
                if (legend != null) legend.ShowLegend();
            }
            else
            {
                Debug.LogWarning("HeatmapController: No dataset for dropdown index " + index);
                ClearHeatmap();
            }
        }


        public void ApplyHeatmap(HeatmapData dataAsset)
        {
            if (dataAsset == null || dataAsset.rows == null || dataAsset.rows.Count == 0)
            {
                Debug.LogWarning("HeatmapController: Data asset is empty or null.");
                return;
            }

            var data = dataAsset.rows;

            // Compute min/max
            float min = float.MaxValue, max = float.MinValue;
            foreach (var row in data)
            {
                float v = row.value;
                if (v < min) min = v;
                if (v > max) max = v;
            }
            float range = Mathf.Max(1e-6f, max - min);

            // Mark missing first
            foreach (var rend in cellByName.Values)
            {
                if (rend == null) continue;

                rend.GetPropertyBlock(mpb);
                mpb.SetColor(baseColorProp, missingColor);
                mpb.SetColor(colorProp, missingColor);

                if (applyPropertiesToMissing)
                {
                    mpb.SetFloat(metallicProp, metallicValue);
                    mpb.SetFloat(smoothnessProp, smoothnessValue);
                    mpb.SetColor(emissionProp, Color.black);
                }

                rend.SetPropertyBlock(mpb);
            }

            // Color actual data
            int colored = 0, missingCount = 0;

            foreach (var row in data)
            {
                string want = MakeCellName(row.id);
                if (!cellByName.TryGetValue(Normalize(want), out var rend))
                {
                    string alt = $"{cellNamePrefix}{row.id}";
                    if (!cellByName.TryGetValue(Normalize(alt), out rend))
                    {
                        missingCount++;
                        continue;
                    }
                }

                float t = Mathf.Clamp01((row.value - min) / range);
                Color c = colorRamp.Evaluate(t);

                rend.GetPropertyBlock(mpb);
                mpb.SetColor(baseColorProp, c);
                mpb.SetColor(colorProp, c);
                mpb.SetFloat(metallicProp, metallicValue);
                mpb.SetFloat(smoothnessProp, smoothnessValue);

                if (emissionIntensity > 0)
                    mpb.SetColor(emissionProp, c * emissionIntensity);
                else
                    mpb.SetColor(emissionProp, Color.black);

                rend.SetPropertyBlock(mpb);
                colored++;
            }

            if (missingCount > 0)
                Debug.LogWarning($"HeatmapController: Colored {colored} cells; {missingCount} missing.");
        }


        public void ClearHeatmap()
        {
            foreach (var rend in cellByName.Values)
            {
                if (rend == null) continue;
                rend.SetPropertyBlock(null);
            }
        }

        private void CacheCells()
        {
            cellByName.Clear();

            if (cellRig == null)
            {
                Debug.LogError("HeatmapController: 'cellRig' not assigned.");
                return;
            }

            foreach (var r in cellRig.GetComponentsInChildren<Renderer>(true))
            {
                var n = Normalize(r.gameObject.name);
                if (n.StartsWith(cellNamePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    if (!cellByName.ContainsKey(n))
                        cellByName[n] = r;
                }
            }
        }

        private string MakeCellName(int id)
        {
            return useZeroPadding
                ? $"{cellNamePrefix}{id.ToString($"D{idDigits}")}"
                : $"{cellNamePrefix}{id}";
        }

        private static string Normalize(string name)
        {
            int cut = name.IndexOfAny(new[] { ' ', '(' });
            return (cut >= 0 ? name[..cut] : name);
        }
    }
}
