using System;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class HeatmapController : MonoBehaviour
    {
        [Header("Scene References")]
        [Tooltip("Parent that contains all cell meshes named like cell_000, cell_001, ...")]
        public Transform cellRig;

        [Tooltip("Prefix for cell object names (e.g., 'cell_').")]
        public string cellNamePrefix = "cell_";

        [Header("Cell Name Format")]
        [Tooltip("Number of digits for zero-padding (e.g., 3 -> 000, 001, ...).")]
        public int idDigits = 3;

        [Tooltip("If true, IDs are formatted as zero-padded (e.g., cell_007). If false, uses plain (e.g., cell_7).")]
        public bool useZeroPadding = true;

        [Header("Visuals")]
        [Tooltip("Gradient used to color cells based on normalized value (min..max).")]
        public Gradient colorRamp;

        [Tooltip("Color to use for cells with no data (e.g., cell_unidentified…).")]
        public Color missingColor = new Color(0.6f, 0.6f, 0.6f, 1f);

        [Header("Material Properties")]
        [Range(0f, 1f)]
        [Tooltip("Metallic value for heatmap cells (0 = non-metallic, 1 = fully metallic)")]
        public float metallicValue = 0f;

        [Range(0f, 1f)]
        [Tooltip("Smoothness value for heatmap cells (0 = completely rough, 1 = mirror smooth)")]
        public float smoothnessValue = 0.5f;

        [Tooltip("Emission intensity multiplier (0 = no glow, higher = brighter glow)")]
        public float emissionIntensity = 0f;

        [Tooltip("Apply material properties to missing cells as well")]
        public bool applyPropertiesToMissing = true;

        [Header("Shader Property Names")]
        [Tooltip("Primary color property for URP/HDRP Lit shaders.")]
        [SerializeField] private string baseColorProp = "_BaseColor";

        [Tooltip("Fallback color property for Standard shader.")]
        [SerializeField] private string colorProp = "_Color";

        [Tooltip("Metallic property name")]
        [SerializeField] private string metallicProp = "_Metallic";

        [Tooltip("Smoothness property name")]
        [SerializeField] private string smoothnessProp = "_Smoothness";

        [Tooltip("Emission color property name")]
        [SerializeField] private string emissionProp = "_EmissionColor";

        // --- Data model ---
        [Serializable]
        public struct Row
        {
            public int id;      // cell id number (will be formatted to name)
            public float value; // value to map to color
        }

        [Header("Mock Data: Volume")]
        public List<Row> volume = new List<Row>
        {
            new Row{ id=0, value=7.05093f },
            new Row{ id=1, value=368.39f },
            new Row{ id=2, value=352.203f },
            new Row{ id=3, value=548.423f },
            new Row{ id=4, value=688.064f },
            new Row{ id=5, value=14.8726f },
            new Row{ id=6, value=889.529f },
            new Row{ id=7, value=43.5066f },
            new Row{ id=8, value=475.199f },
            new Row{ id=9, value=349.272f },
            new Row{ id=10, value=340.608f },
            new Row{ id=11, value=0.359324f },
            new Row{ id=12, value=263.528f },
            new Row{ id=13, value=502.98f },
            new Row{ id=14, value=516.798f },
            new Row{ id=15, value=3.74877f },
            new Row{ id=16, value=1.30533f },
            new Row{ id=17, value=628.491f },
            new Row{ id=18, value=204.895f },
            new Row{ id=19, value=130.773f },
            new Row{ id=20, value=27.3482f },
            new Row{ id=21, value=168.697f },
            new Row{ id=22, value=788.187f },
            new Row{ id=23, value=6.66107f },
            new Row{ id=24, value=589.245f },
            new Row{ id=25, value=627.672f },
            new Row{ id=26, value=322.309f },
            new Row{ id=27, value=2827.7f },
            new Row{ id=28, value=1499.92f },
            new Row{ id=29, value=1473.91f },
            new Row{ id=30, value=1713.07f },
            new Row{ id=31, value=542.18f },
            new Row{ id=32, value=673.483f },
            new Row{ id=33, value=4.34643f },
            new Row{ id=34, value=514.718f },
            new Row{ id=35, value=25.9156f },
            new Row{ id=36, value=2767.58f },
            new Row{ id=37, value=319.173f },
            new Row{ id=38, value=220.784f },
            new Row{ id=39, value=809.775f },
            new Row{ id=40, value=861.017f },
            new Row{ id=41, value=227.705f },
            new Row{ id=42, value=5.36712f },
            new Row{ id=43, value=48.4437f },
            new Row{ id=44, value=171.858f },
            new Row{ id=45, value=522.691f },
            new Row{ id=46, value=0.272522f },
            new Row{ id=47, value=267.214f },
            new Row{ id=48, value=811.522f },
            new Row{ id=49, value=171.059f },
            new Row{ id=50, value=567.171f },
            new Row{ id=51, value=178.228f },
            new Row{ id=52, value=433.609f },
            new Row{ id=53, value=283.034f },
            new Row{ id=54, value=114.779f },
            new Row{ id=55, value=1481.91f },
            new Row{ id=56, value=398.676f },
            new Row{ id=57, value=493.738f },
            new Row{ id=58, value=414.552f },
            new Row{ id=59, value=961.726f },
            new Row{ id=60, value=55.5562f },
            new Row{ id=61, value=625.763f },
            new Row{ id=62, value=1171.92f },
            new Row{ id=63, value=1138.62f },
            new Row{ id=64, value=502.698f },
            new Row{ id=65, value=989.829f },
            new Row{ id=66, value=328.361f },
            new Row{ id=67, value=499.927f },
            new Row{ id=68, value=992.826f },
            new Row{ id=69, value=413.431f },
            new Row{ id=70, value=583.53f },
            new Row{ id=71, value=14.0547f },
            new Row{ id=72, value=875.703f },
            new Row{ id=73, value=1070.46f },
            new Row{ id=74, value=1025.52f },
            new Row{ id=75, value=341.189f },
            new Row{ id=76, value=460.803f },
            new Row{ id=77, value=203.932f },
            new Row{ id=78, value=0.0315887f },
            new Row{ id=79, value=624.732f },
            new Row{ id=80, value=0.00365167f },
            new Row{ id=81, value=322.797f },
            new Row{ id=82, value=808.324f },
            new Row{ id=83, value=793.295f },
            new Row{ id=84, value=341.291f },
            new Row{ id=85, value=5094.55f },
            new Row{ id=86, value=441.756f },
            new Row{ id=87, value=91.7399f },
            new Row{ id=88, value=0.124234f },
            new Row{ id=89, value=202.768f },
            new Row{ id=90, value=360.58f },
            new Row{ id=91, value=297.685f },
            new Row{ id=92, value=1.06032f },
            new Row{ id=93, value=810.562f },
            new Row{ id=94, value=70.1035f },
            new Row{ id=95, value=1101.82f },
            new Row{ id=96, value=233.495f },
            new Row{ id=97, value=452.22f },
            new Row{ id=98, value=17.2503f },
            new Row{ id=99, value=118.943f },
            new Row{ id=100, value=907.338f },
            new Row{ id=101, value=6377.3f },
            new Row{ id=102, value=1848.21f },
            new Row{ id=103, value=834.151f },
            new Row{ id=104, value=31.1489f },
            new Row{ id=105, value=1089.75f },
            new Row{ id=106, value=287.219f },
            new Row{ id=107, value=488.421f },
            new Row{ id=108, value=95.5445f },
            new Row{ id=109, value=338.728f },
            new Row{ id=110, value=815.776f },
            new Row{ id=111, value=1581.85f },
            new Row{ id=112, value=530.036f },
            new Row{ id=113, value=1072.52f },
            new Row{ id=114, value=1604.31f },
            new Row{ id=115, value=2.88505f },
            new Row{ id=116, value=856.915f },
            new Row{ id=117, value=73.8115f },
            new Row{ id=118, value=95.4388f },
            new Row{ id=119, value=4726.48f },
            new Row{ id=120, value=671.798f },
            new Row{ id=121, value=1002.15f },
            new Row{ id=122, value=20.7884f },
            new Row{ id=123, value=816.671f },
            new Row{ id=124, value=36.4779f },
            new Row{ id=125, value=1495.6f },
            new Row{ id=126, value=501.519f },
            new Row{ id=127, value=365.795f },
            new Row{ id=128, value=0.0948136f },
            new Row{ id=129, value=30.0224f },
            new Row{ id=130, value=1276.8f },
            new Row{ id=131, value=869.18f },
            new Row{ id=132, value=17.6787f },
            new Row{ id=133, value=720.001f },
            new Row{ id=134, value=213.702f },
            new Row{ id=135, value=535.764f },
            new Row{ id=136, value=2924.72f },
            new Row{ id=137, value=2450.85f },
            new Row{ id=138, value=660.577f },
            new Row{ id=139, value=510.243f },
            new Row{ id=140, value=2906.34f },
            new Row{ id=141, value=752.713f },
            new Row{ id=142, value=264.575f },
            new Row{ id=143, value=14.1983f },
            new Row{ id=144, value=1905.86f },
            new Row{ id=145, value=373.038f },
            new Row{ id=146, value=6.89897f },
            new Row{ id=147, value=745.401f },
            new Row{ id=148, value=0.00589608f },
            new Row{ id=149, value=347.841f },
            new Row{ id=150, value=489.161f },
            new Row{ id=151, value=74.9429f },
            new Row{ id=152, value=2104.67f },
            new Row{ id=153, value=2039.59f },
            new Row{ id=154, value=5534.67f },
            new Row{ id=155, value=1055.48f },
            new Row{ id=156, value=44106.3f },
            new Row{ id=157, value=544.93f },
            new Row{ id=158, value=3287.64f },
            new Row{ id=159, value=200.385f },
            new Row{ id=160, value=716.262f },
            new Row{ id=161, value=580.358f },
            new Row{ id=162, value=2173.89f },
            new Row{ id=163, value=2459.82f },
            new Row{ id=164, value=730.648f },
            new Row{ id=165, value=703.281f },
            new Row{ id=166, value=252.51f },
            new Row{ id=167, value=910.708f },
            new Row{ id=168, value=750.305f },
            new Row{ id=169, value=0.025263f },
            new Row{ id=170, value=743.945f },
            new Row{ id=171, value=3630.79f },
            new Row{ id=172, value=1056.33f },
            new Row{ id=173, value=1439.47f },
            new Row{ id=174, value=546.115f },
            new Row{ id=175, value=135.802f },
            new Row{ id=176, value=3.04425f },
            new Row{ id=177, value=986.094f },
            new Row{ id=178, value=2189.45f },
            new Row{ id=179, value=205.505f },
            new Row{ id=180, value=22.96f },
            new Row{ id=181, value=182.184f },
            new Row{ id=182, value=1331.33f },
            new Row{ id=183, value=446.561f },
            new Row{ id=184, value=4450.41f },
            new Row{ id=185, value=131.054f },
            new Row{ id=186, value=579.988f },
            new Row{ id=187, value=1972.02f },
            new Row{ id=188, value=30.8016f },
            new Row{ id=189, value=1131.92f },
        };

        [Header("Mock Data: Distance From Origin")]
        public List<Row> distance = new List<Row>
        {
            new Row{ id=0, value=38328.1f },
            new Row{ id=1, value=38301.3f },
            new Row{ id=2, value=38270.5f },
            new Row{ id=3, value=38286f },
            new Row{ id=4, value=38347.8f },
            new Row{ id=5, value=38316.3f },
            new Row{ id=6, value=38293.4f },
            new Row{ id=7, value=38329.3f },
            new Row{ id=8, value=38275.9f },
            new Row{ id=9, value=38255.2f },
            new Row{ id=10, value=38275.4f },
            new Row{ id=11, value=38290.2f },
            new Row{ id=12, value=38277f },
            new Row{ id=13, value=38275.1f },
            new Row{ id=14, value=38268.9f },
            new Row{ id=15, value=38283.7f },
            new Row{ id=16, value=38278.1f },
            new Row{ id=17, value=38276.8f },
            new Row{ id=18, value=38262.4f },
            new Row{ id=19, value=38254.1f },
            new Row{ id=20, value=38269.6f },
            new Row{ id=21, value=38267.7f },
            new Row{ id=22, value=38261.2f },
            new Row{ id=23, value=38355.3f },
            new Row{ id=24, value=38365.7f },
            new Row{ id=25, value=38341.5f },
            new Row{ id=26, value=38283.9f },
            new Row{ id=27, value=38264.7f },
            new Row{ id=28, value=38287.8f },
            new Row{ id=29, value=38294.4f },
            new Row{ id=30, value=38376.7f },
            new Row{ id=31, value=38279.5f },
            new Row{ id=32, value=38348.5f },
            new Row{ id=33, value=38348.8f },
            new Row{ id=34, value=38295.9f },
            new Row{ id=35, value=38249.9f },
            new Row{ id=36, value=38308.6f },
            new Row{ id=37, value=38290.8f },
            new Row{ id=38, value=38272.3f },
            new Row{ id=39, value=38285.4f },
            new Row{ id=40, value=38349.6f },
            new Row{ id=41, value=38327.9f },
            new Row{ id=42, value=38253.3f },
            new Row{ id=43, value=38267.6f },
            new Row{ id=44, value=38327f },
            new Row{ id=45, value=38267.4f },
            new Row{ id=46, value=38264.9f },
            new Row{ id=47, value=38356f },
            new Row{ id=48, value=38382.3f },
            new Row{ id=49, value=38249.4f },
            new Row{ id=50, value=38274f },
            new Row{ id=51, value=38366.4f },
            new Row{ id=52, value=38295.8f },
            new Row{ id=53, value=38275.3f },
            new Row{ id=54, value=38358.2f },
            new Row{ id=55, value=38280.5f },
            new Row{ id=56, value=38367.3f },
            new Row{ id=57, value=38305.2f },
            new Row{ id=58, value=38362.1f },
            new Row{ id=59, value=38275.3f },
            new Row{ id=60, value=38268.2f },
            new Row{ id=61, value=38270.8f },
            new Row{ id=62, value=38293.5f },
            new Row{ id=63, value=38381.7f },
            new Row{ id=64, value=38285.8f },
            new Row{ id=65, value=38329.4f },
            new Row{ id=66, value=38324.4f },
            new Row{ id=67, value=38304.3f },
            new Row{ id=68, value=38272.9f },
            new Row{ id=69, value=38257.6f },
            new Row{ id=70, value=38381.9f },
            new Row{ id=71, value=38332.8f },
            new Row{ id=72, value=38303.4f },
            new Row{ id=73, value=38295.9f },
            new Row{ id=74, value=38360.1f },
            new Row{ id=75, value=38312.5f },
            new Row{ id=76, value=38314.4f },
            new Row{ id=77, value=38260.5f },
            new Row{ id=78, value=38246.5f },
            new Row{ id=79, value=38281.9f },
            new Row{ id=80, value=38444f },
            new Row{ id=81, value=38246.5f },
            new Row{ id=82, value=38382.8f },
            new Row{ id=83, value=38288.7f },
            new Row{ id=84, value=38266.8f },
            new Row{ id=85, value=38339.4f },
            new Row{ id=86, value=38314.9f },
            new Row{ id=87, value=38293.4f },
            new Row{ id=88, value=38335.5f },
            new Row{ id=89, value=38370.8f },
            new Row{ id=90, value=38305.9f },
            new Row{ id=91, value=38278.7f },
            new Row{ id=92, value=38241.4f },
            new Row{ id=93, value=38368.9f },
            new Row{ id=94, value=38314.5f },
            new Row{ id=95, value=38345.1f },
            new Row{ id=96, value=38399.3f },
            new Row{ id=97, value=38409.6f },
            new Row{ id=98, value=38281.2f },
            new Row{ id=99, value=38256.5f },
            new Row{ id=100, value=38363.8f },
            new Row{ id=101, value=38274f },
            new Row{ id=102, value=38388.7f },
            new Row{ id=103, value=38329.4f },
            new Row{ id=104, value=38276.2f },
            new Row{ id=105, value=38429f },
            new Row{ id=106, value=38390.1f },
            new Row{ id=107, value=38438f },
            new Row{ id=108, value=38250.3f },
            new Row{ id=109, value=38341f },
            new Row{ id=110, value=38292.7f },
            new Row{ id=111, value=38284.2f },
            new Row{ id=112, value=38293.9f },
            new Row{ id=113, value=38264f },
            new Row{ id=114, value=38424.6f },
            new Row{ id=115, value=38336.3f },
            new Row{ id=116, value=38265.7f },
            new Row{ id=117, value=38420.6f },
            new Row{ id=118, value=38290.5f },
            new Row{ id=119, value=38324f },
            new Row{ id=120, value=38336.8f },
            new Row{ id=121, value=38315.2f },
            new Row{ id=122, value=38323.2f },
            new Row{ id=123, value=38261.7f },
            new Row{ id=124, value=38304.1f },
            new Row{ id=125, value=38322.2f },
            new Row{ id=126, value=38347.4f },
            new Row{ id=127, value=38420.5f },
            new Row{ id=128, value=38372.3f },
            new Row{ id=129, value=38320.7f },
            new Row{ id=130, value=38265.8f },
            new Row{ id=131, value=38307.4f },
            new Row{ id=132, value=38374.7f },
            new Row{ id=133, value=38328.9f },
            new Row{ id=134, value=38358.7f },
            new Row{ id=135, value=38371.6f },
            new Row{ id=136, value=38281.9f },
            new Row{ id=137, value=38404.6f },
            new Row{ id=138, value=38443.7f },
            new Row{ id=139, value=38308.3f },
            new Row{ id=140, value=38418.7f },
            new Row{ id=141, value=38326.1f },
            new Row{ id=142, value=38387.8f },
            new Row{ id=143, value=38352.4f },
            new Row{ id=144, value=38388.1f },
            new Row{ id=145, value=38414.6f },
            new Row{ id=146, value=38326.6f },
            new Row{ id=147, value=38290.8f },
            new Row{ id=148, value=38302.6f },
            new Row{ id=149, value=38311.1f },
            new Row{ id=150, value=38301.3f },
            new Row{ id=151, value=38268.3f },
            new Row{ id=152, value=38303.1f },
            new Row{ id=153, value=38398.1f },
            new Row{ id=154, value=38364.3f },
            new Row{ id=155, value=38381.3f },
            new Row{ id=156, value=38358.5f },
            new Row{ id=157, value=38435.1f },
            new Row{ id=158, value=38337.8f },
            new Row{ id=159, value=38413.2f },
            new Row{ id=160, value=38322.9f },
            new Row{ id=161, value=38385.8f },
            new Row{ id=162, value=38347.6f },
            new Row{ id=163, value=38401.9f },
            new Row{ id=164, value=38428.8f },
            new Row{ id=165, value=38309.8f },
            new Row{ id=166, value=38356.6f },
            new Row{ id=167, value=38355.5f },
            new Row{ id=168, value=38367.8f },
            new Row{ id=169, value=38374.6f },
            new Row{ id=170, value=38437.5f },
            new Row{ id=171, value=38363.7f },
            new Row{ id=172, value=38319.6f },
            new Row{ id=173, value=38301.8f },
            new Row{ id=174, value=38310.8f },
            new Row{ id=175, value=38431.2f },
            new Row{ id=176, value=38425.3f },
            new Row{ id=177, value=38426.1f },
            new Row{ id=178, value=38411.4f },
            new Row{ id=179, value=38407.7f },
            new Row{ id=180, value=38425.8f },
            new Row{ id=181, value=38438.8f },
            new Row{ id=182, value=38384.7f },
            new Row{ id=183, value=38376.6f },
            new Row{ id=184, value=38408.3f },
            new Row{ id=185, value=38399.7f },
            new Row{ id=186, value=38359.9f },
            new Row{ id=187, value=38381.2f },
            new Row{ id=188, value=38403.4f },
            new Row{ id=189, value=38358.2f },
        };

        // Cache: exact (normalized) name -> renderer
        private readonly Dictionary<string, Renderer> cellByName = new();
        private MaterialPropertyBlock mpb;

        private void Awake()
        {
            mpb = new MaterialPropertyBlock();
            CacheCells();

            // Start with original materials visible (no overrides)
            ClearHeatmap();
        }

        // ===== UI Handlers (wire these in Toggle OnValueChanged(bool)) =====
        public void OnVolumeToggle(bool isOn)
        {
            if (isOn) ApplyHeatmap(volume);
            else ClearHeatmap();
        }

        public void OnDistanceToggle(bool isOn)
        {
            if (isOn) ApplyHeatmap(distance);
            else ClearHeatmap();
        }

        // ================= Core Heatmap Logic =================

        public void ApplyHeatmap(List<Row> data)
        {
            if (data == null || data.Count == 0)
            {
                Debug.LogWarning("HeatmapController: No data provided to ApplyHeatmap.");
                return;
            }

            // Compute min/max
            float min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < data.Count; i++)
            {
                float v = data[i].value;
                if (v < min) min = v;
                if (v > max) max = v;
            }
            float range = Mathf.Max(1e-6f, max - min);

            // Mark all cells as "missing" first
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
                    mpb.SetColor(emissionProp, Color.black); // No emission for missing cells
                }
                
                rend.SetPropertyBlock(mpb);
            }

            // Then color only those with data
            int colored = 0, missing = 0;

            for (int i = 0; i < data.Count; i++)
            {
                string want = MakeCellName(data[i].id); // e.g., "cell_007"
                if (!cellByName.TryGetValue(Normalize(want), out var rend))
                {
                    // Optional fallback: unpadded
                    string alt = $"{cellNamePrefix}{data[i].id}";
                    if (!cellByName.TryGetValue(Normalize(alt), out rend))
                    {
                        missing++;
                        continue;
                    }
                }

                float t = Mathf.Clamp01((data[i].value - min) / range);
                Color c = colorRamp != null ? colorRamp.Evaluate(t) : Color.Lerp(Color.blue, Color.red, t);

                rend.GetPropertyBlock(mpb);
                
                // Set colors
                mpb.SetColor(baseColorProp, c); // URP/HDRP Lit
                mpb.SetColor(colorProp, c);     // Standard fallback
                
                // Set material properties
                mpb.SetFloat(metallicProp, metallicValue);
                mpb.SetFloat(smoothnessProp, smoothnessValue);
                
                // Set emission if intensity > 0
                if (emissionIntensity > 0)
                {
                    Color emissionColor = c * emissionIntensity;
                    mpb.SetColor(emissionProp, emissionColor);
                }
                else
                {
                    mpb.SetColor(emissionProp, Color.black);
                }
                
                rend.SetPropertyBlock(mpb);
                colored++;
            }

            if (missing > 0)
                Debug.LogWarning($"HeatmapController: Colored {colored} objects; {missing} IDs not found (expecting like '{cellNamePrefix}{0.ToString($"D{idDigits}")}').");
        }

        public void ClearHeatmap()
        {
            if (cellByName.Count == 0)
            {
                Debug.LogWarning("HeatmapController: No cached cell renderers to clear.");
                return;
            }

            foreach (var rend in cellByName.Values)
            {
                if (rend == null) continue;
                // Passing null clears the MaterialPropertyBlock override
                rend.SetPropertyBlock(null);
            }
        }

        // ================= Helpers =================

        private void CacheCells()
        {
            cellByName.Clear();

            if (cellRig == null)
            {
                Debug.LogError("HeatmapController: 'cellRig' is not assigned.");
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

            if (cellByName.Count == 0)
                Debug.LogWarning("HeatmapController: No renderers named like 'cell_###' were found under 'cellRig'.");
        }

        private string MakeCellName(int id)
        {
            if (useZeroPadding)
                return $"{cellNamePrefix}{id.ToString($"D{idDigits}")}";
            else
                return $"{cellNamePrefix}{id}";
        }

        // Strip common editor suffixes like " (1)", "(Clone)", etc.
        private static string Normalize(string name)
        {
            int cut = name.IndexOfAny(new[] { ' ', '(' });
            return (cut >= 0 ? name[..cut] : name);
        }
    }
}