using System.Collections.Generic;
using Assets.Scripts.Data;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Visualizes mean B expression values of a gene across the anatomical structures of the picked organ. Subscribes to OrganGeneQuery.OnResult; Show(result) can also be called directly.
    /// </summary>
    public class AsBExpressionVisualizer : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private SORuiReferenceData ruiReferenceData;

        [Header("Color")]
        [SerializeField] private SOColorValues colorValues;
        [SerializeField] private Material materialUnlit;

        // AS IRI -> renderers of the organ's meshes; depends only on the organ, so it is rebuilt only when the organ changes
        private OrganData mappedOrgan;
        private Dictionary<string, List<MeshRenderer>> renderersByAsIri;

        // Materials of the renderers before this visualizer swapped in materialUnlit
        private readonly Dictionary<MeshRenderer, Material[]> originalMaterials = new Dictionary<MeshRenderer, Material[]>();
        private MaterialPropertyBlock propertyBlock;

        void OnEnable()
        {
            if (OrganGeneQuery.Instance == null)
            {
                Debug.LogError($"{nameof(AsBExpressionVisualizer)}: no {nameof(OrganGeneQuery)} in the scene", this);
                return;
            }
            OrganGeneQuery.Instance.OnResult += Show;
        }

        void OnDisable()
        {
            // Instance may already be destroyed during scene teardown
            if (OrganGeneQuery.Instance != null) OrganGeneQuery.Instance.OnResult -= Show;
            RestoreOriginalMaterials();
        }

        public void Show(OrganGeneQueryResult result)
        {
            // Undo the previous gene/organ first, also when this result has nothing to color
            RestoreOriginalMaterials();

            if (colorValues == null || colorValues.values.Count == 0)
            {
                Debug.LogError($"{nameof(AsBExpressionVisualizer)}: assign an {nameof(SOColorValues)} asset with at least one color", this);
                return;
            }
            if (materialUnlit == null)
            {
                Debug.LogError($"{nameof(AsBExpressionVisualizer)}: assign {nameof(materialUnlit)}", this);
                return;
            }
            if (result.Organ == null)
            {
                Debug.Log($"Gene '{result.Gene}':  pick an organ to see its AS B expressions");
                return;
            }
            if (result.Rows.Count == 0)
            {
                Debug.Log($"No AS B expressions found for gene '{result.Gene}' in {result.Organ.Tooltip} ({result.TotalRowCount} across all organs)");
                return;
            }

            var renderers = GetRenderersByAsIri(result.Organ);

            // Range of the gene's mean expression across the AS in this organ
            float minMeanExpression = float.MaxValue, maxMeanExpression = float.MinValue;
            foreach (var row in result.Rows)
            {
                minMeanExpression = Mathf.Min(minMeanExpression, row.meanExpression);
                maxMeanExpression = Mathf.Max(maxMeanExpression, row.meanExpression);
            }

            int coloredCount = 0;
            foreach (var row in result.Rows)
            {
                // The CSV uses CURIEs (FMA:..., UBERON:...), the scene nodes use IRIs
                if (!renderers.TryGetValue(SOAsBMeanExpressions.AsIdToIri(row.asId), out var asRenderers))
                {
                    Debug.Log($"No mesh found for {row.asLabel} ({row.asId})");
                    continue;
                }
                foreach (var renderer in asRenderers) AdjustMaterialByMeanExpression(renderer, row.meanExpression, minMeanExpression, maxMeanExpression);
                coloredCount++;
            }

            Debug.Log($"Gene '{result.Gene}' in {result.Organ.Tooltip}: colored {coloredCount} of {result.Rows.Count} AS");
        }

        private Dictionary<string, List<MeshRenderer>> GetRenderersByAsIri(OrganData organ)
        {
            if (organ != mappedOrgan)
            {
                renderersByAsIri = FindRenderersByAsIri(organ);
                mappedOrgan = organ;
            }
            return renderersByAsIri;
        }

        /// <summary>
        /// Matches the organ's mesh GameObjects by name to the fragment of the RUI scene nodes' @id (e.g., "VH_M_kidney_capsule_R" in ".../kidney-male-right/v1.3#VH_M_kidney_capsule_R") and groups the renderers by the node's AS IRI (representation_of).
        /// </summary>
        private Dictionary<string, List<MeshRenderer>> FindRenderersByAsIri(OrganData organ)
        {
            var asIriByNodeName = new Dictionary<string, string>();
            foreach (var node in ruiReferenceData.GetNodesForReferenceOrgan(organ.ReferenceOrgan))
            {
                int hash = node.jsonLdId.LastIndexOf('#');
                if (hash >= 0 && !string.IsNullOrEmpty(node.representation_of))
                {
                    asIriByNodeName[node.jsonLdId.Substring(hash + 1)] = node.representation_of;
                }
            }

            var result = new Dictionary<string, List<MeshRenderer>>();
            foreach (var renderer in organ.GetComponentsInChildren<MeshRenderer>(true))
            {
                // Skip tissue blocks: SceneUtils.CreateTissueBlocks parents them to the organ and adds TissueBlockData
                if (renderer.GetComponentInParent<TissueBlockData>(true) != null) continue;
                if (!asIriByNodeName.TryGetValue(renderer.name, out string asIri)) continue;

                if (!result.TryGetValue(asIri, out var list)) result[asIri] = list = new List<MeshRenderer>();
                list.Add(renderer);
            }
            return result;
        }

        private void AdjustMaterialByMeanExpression(MeshRenderer renderer, float meanExpression, float minMeanExpression, float maxMeanExpression)
        {
            // 0 at the organ's min, 1 at its max; InverseLerp returns 0 if min == max (e.g., only one AS)
            float normalized = Mathf.InverseLerp(minMeanExpression, maxMeanExpression, meanExpression);

            // Remember the original materials before the first swap so RestoreOriginalMaterials can undo it
            if (!originalMaterials.ContainsKey(renderer))
            {
                originalMaterials[renderer] = renderer.sharedMaterials;
                var unlit = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < unlit.Length; i++) unlit[i] = materialUnlit;
                renderer.sharedMaterials = unlit;
            }

            Color color = EvaluateColorScale(normalized);
            // Keep the organ's transparency (set by Utils.SetOrganOpacity); only has an effect if materialUnlit is Transparent
            Material original = originalMaterials[renderer].Length > 0 ? originalMaterials[renderer][0] : null;
            color.a = original != null && original.HasProperty("_Color") ? original.color.a : 1f;

            // A property block colors each renderer without creating a copy of the shared materialUnlit
            propertyBlock ??= new MaterialPropertyBlock();
            propertyBlock.SetColor(ColorPropertyId, color);
            renderer.SetPropertyBlock(propertyBlock);
        }

        // URP Unlit uses _BaseColor, Built-in/GLTFUtility shaders _Color
        private int ColorPropertyId => Shader.PropertyToID(materialUnlit.HasProperty("_BaseColor") ? "_BaseColor" : "_Color");

        /// <summary>
        /// Maps 0..1 onto the colors in colorValues: 0 is the first color, 1 the last, values in between blend the two neighboring colors
        /// </summary>
        private Color EvaluateColorScale(float normalized)
        {
            var colors = colorValues.values;
            if (colors.Count == 1) return colors[0].color;

            float scaled = normalized * (colors.Count - 1);
            int i = Mathf.Min((int)scaled, colors.Count - 2);
            return Color.Lerp(colors[i].color, colors[i + 1].color, scaled - i);
        }

        /// <summary>
        /// Gives all renderers changed by this visualizer their original materials back
        /// </summary>
        private void RestoreOriginalMaterials()
        {
            foreach (var pair in originalMaterials)
            {
                // Renderers of organs destroyed since (e.g., by a scene change) are Unity-null
                if (pair.Key == null) continue;
                pair.Key.sharedMaterials = pair.Value;
                pair.Key.SetPropertyBlock(null);
            }
            originalMaterials.Clear();
        }
    }
}
