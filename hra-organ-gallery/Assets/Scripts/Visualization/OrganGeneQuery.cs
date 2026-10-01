using Assets.Scripts.Data;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// Combines the gene from GeneQueryInput with the organ from OrganCaller and raises OnResult with the AS B expression rows whose AS is in that organ. Raised again whenever the gene or the organ changes, so all consumers (visualizer, results display) see the same filtered rows.
    /// </summary>
    // After GeneQueryInput (-100), before default-order subscribers
    [DefaultExecutionOrder(-90)]
    public class OrganGeneQuery : MonoBehaviour
    {
        public static OrganGeneQuery Instance { get; private set; }
        [SerializeField] private XRGrabInteractable resetGrabInteractable;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        [Header("Data")]
        [SerializeField] private SOAsBMeanExpressions asBMeanExpressions;
        [SerializeField] private SORuiReferenceData ruiReferenceData;

        /// <summary>
        /// Raised when a gene is submitted or an organ is picked while a gene is set
        /// </summary>
        public event Action<OrganGeneQueryResult> OnResult;

        /// <summary>
        /// Raised by ResetAll; consumers undo whatever they show for the last result
        /// </summary>
        public event Action OnReset;

        /// <summary>
        /// The last result, or null if no gene has been submitted yet
        /// </summary>
        public OrganGeneQueryResult CurrentResult { get; private set; }

        private string currentGene;
        private OrganData currentOrgan;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void OnEnable()
        {
            resetGrabInteractable.selectEntered.AddListener(ResetAll);
            OrganCaller.OnOrganPicked += HandleOrganPicked;
            if (GeneQueryInput.Instance == null)
            {
                Debug.LogError($"{nameof(OrganGeneQuery)}: no {nameof(GeneQueryInput)} in the scene", this);
                return;
            }
            GeneQueryInput.Instance.OnGeneQuery += HandleGeneQuery;
        }

        void OnDisable()
        {
            resetGrabInteractable.selectEntered.RemoveListener(ResetAll);
            OrganCaller.OnOrganPicked -= HandleOrganPicked;
            // Instance may already be destroyed during scene teardown
            if (GeneQueryInput.Instance != null) GeneQueryInput.Instance.OnGeneQuery -= HandleGeneQuery;
        }

        private void HandleGeneQuery(string gene)
        {
            currentGene = gene;
            Query();
        }

        private void HandleOrganPicked(OrganData organ)
        {
            currentOrgan = organ;
            if (currentGene != null) Query();
        }

        /// <summary>
        /// Clears the gene and the last result and raises OnReset. Wire this to a reset button's OnClick. The picked organ is kept, so the next gene is shown in it right away.
        /// </summary>
        public void ResetAll(SelectEnterEventArgs args)
        {
            currentGene = null;
            CurrentResult = null;
            OnReset?.Invoke();
        }

        private void Query()
        {
            var allRows = asBMeanExpressions.GetExpressionsForGene(currentGene);
            var rowsInOrgan = new List<AsBMeanExpressionRow>();

            // No organ picked yet: raise an empty result so consumers can prompt for one
            if (currentOrgan != null)
            {
                var asIris = ruiReferenceData.GetAnatomicalStructureIris(currentOrgan.ReferenceOrgan);
                foreach (var row in allRows)
                {
                    if (asIris.Contains(SOAsBMeanExpressions.AsIdToIri(row.asId))) rowsInOrgan.Add(row);
                }
            }

            CurrentResult = new OrganGeneQueryResult(currentGene, currentOrgan, rowsInOrgan, allRows.Count);
            OnResult?.Invoke(CurrentResult);
        }
    }

    /// <summary>
    /// The AS B expression rows for a gene, filtered to the AS in an organ
    /// </summary>
    public class OrganGeneQueryResult
    {
        /// <summary>The submitted gene label or Ensembl ID</summary>
        public string Gene { get; }

        /// <summary>The picked organ, or null if none has been picked yet</summary>
        public OrganData Organ { get; }

        /// <summary>One row per AS in the organ that has an expression value for the gene</summary>
        public IReadOnlyList<AsBMeanExpressionRow> Rows { get; }

        /// <summary>Number of rows for the gene across all organs (to tell "unknown gene" from "not in this organ")</summary>
        public int TotalRowCount { get; }

        /// <summary>Range of meanExpression across Rows (both 0 if Rows is empty)</summary>
        public float MinMeanExpression { get; }
        public float MaxMeanExpression { get; }

        public OrganGeneQueryResult(string gene, OrganData organ, IReadOnlyList<AsBMeanExpressionRow> rows, int totalRowCount)
        {
            Gene = gene;
            Organ = organ;
            Rows = rows;
            TotalRowCount = totalRowCount;

            if (rows.Count == 0) return;
            MinMeanExpression = float.MaxValue;
            MaxMeanExpression = float.MinValue;
            foreach (var row in rows)
            {
                MinMeanExpression = Mathf.Min(MinMeanExpression, row.meanExpression);
                MaxMeanExpression = Mathf.Max(MaxMeanExpression, row.meanExpression);
            }
        }

        /// <summary>
        /// 0 at the organ's min, 1 at its max; 0 if min == max (e.g., only one AS)
        /// </summary>
        public float Normalize(float meanExpression) => Mathf.InverseLerp(MinMeanExpression, MaxMeanExpression, meanExpression);
    }
}
