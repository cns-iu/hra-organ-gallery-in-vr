using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Data;
using Assets.Scripts.Shared;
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
        }

        public void Show(OrganGeneQueryResult result)
        {
            if (result.Organ == null)
            {
                Debug.Log($"Gene '{result.Gene}': pick an organ to see its AS B expressions");
                return;
            }
            if (result.Rows.Count == 0)
            {
                Debug.Log($"No AS B expressions found for gene '{result.Gene}' in {result.Organ.Tooltip} ({result.TotalRowCount} across all organs)");
                return;
            }

            // TODO: find the AS nodes via ruiReferenceData and color/scale them by meanExpression
            Debug.Log($"Found {result.Rows.Count} AS for gene '{result.Gene}' in {result.Organ.Tooltip}");
            foreach (var row in result.Rows)
            {
                Debug.Log($"{row.asLabel} ({row.asId}): {row.meanExpression}");

            }

            FindGameObjectByAs(result.Organ, result);
        }

        private void FindGameObjectByAs(OrganData organData, OrganGeneQueryResult result)
        {
            Transform organRoot = organData.transform;
            foreach (var renderer in organRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                // Skip tissue blocks: SceneUtils.CreateTissueBlocks parents them to the organ and adds TissueBlockData
                if (renderer.GetComponentInParent<TissueBlockData>(true) != null) continue;

                var fragments = ruiReferenceData.GetNodesForReferenceOrgan(organData.ReferenceOrgan)
  .Select(n => n.jsonLdId.Split('#').Last());
                Debug.Log($"RUI fragments:\n{string.Join("\n", fragments)}");

                var names = organData.GetComponentsInChildren<MeshRenderer>(true).Select(r => r.name);
                Debug.Log($"Renderer names:\n{string.Join("\n", names)}");

                // match renderer.gameObject.name against the RUI node fragment and get AS ID (Uberon or FMA)
                try
                {
                    RuiSceneNode node = ruiReferenceData.GetNodesForReferenceOrgan(organData.ReferenceOrgan).First(n => n.jsonLdId.Split("#").Last() == renderer.name);
                    Debug.Log($"Found {node.jsonLdId} for {renderer.name} with AS ID {node.representation_of} for which {result.Gene} ");

                    try
                    {
                        float expression = result.Rows.First(r => r.asId == node.representation_of.IriToCurie()).meanExpression;

                        AdjustMaterialByMeanExpression(renderer, expression);
                        Debug.Log($"Mean expr: {expression}");
                    }
                    catch (System.Exception)
                    {
                        Debug.Log($"did not find expr for {node.representation_of}");
                        continue;
                    }

                    //has 
                }
                catch (System.Exception)
                {
                    Debug.Log($"No match found for {renderer.name}");
                    continue;
                }


            }


        }

        private void AdjustMaterialByMeanExpression(MeshRenderer renderer, float meanExpression)
        {
            Debug.Log($"Now adjusting {renderer.name} to {meanExpression}");
        }
    }
}
