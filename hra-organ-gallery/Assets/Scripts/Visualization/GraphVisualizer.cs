using Assets.Scripts.Data;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Assets.Scripts.Shared;
using UnityEngine.UI;

public class GraphVisualizer : MonoBehaviour
{
    private GraphDataGen graphDataGen;
    private CellLogger cellLogger;

    [Header("Node Display Settings")]
    public GameObject nodePrefab; 
    public GameObject edgePrefab;
    public Material lineMaterial;
    public float xSpacing = 1f;
    public float ySpacing = .1f;
    public float nodeScale = 1.0f;
    public float lineWidth = 0.0005f;
    float minEntityCount = 0f;
    float maxEntityCount = 100f;
    float minLineCount = 0f;
    float maxLineCount = 15f;
    float minLineThickness = 0f;
    float maxLineThickness = 25f;

    private Dictionary<string, GameObject> cellTypeNodes = new();
    private Dictionary<string, GameObject> neighborhoodNodes = new();
    private Dictionary<string, GameObject> communityNodes = new();
    private Dictionary<string, GameObject> tissueUnitNodes = new();

    private List<GameObject> relationshipLabels = new();
    private List<GameObject> edgeLabels = new();
    private List<LineRenderer> lines = new();
    [SerializeField] private GameObject[] entityLabels;

    // Code for dynamic update
    //private const float UPDATE_INTERVAL = 1f;
    //private float _timer;

    private void Awake()
    {
        graphDataGen = GetComponent<GraphDataGen>();
        if (graphDataGen == null)
            Debug.LogError("GraphDataGen component not found on this GameObject.");

        var g = GameObject.Find("cellCounts");
        cellLogger = g.GetComponent<CellLogger>();

        entityLabels = GameObject.FindGameObjectsWithTag("EntityLabel");

        ClearGraph();
    }

    // Code for dynamic update
    //private void Update()
    //{
    //    _timer += Time.deltaTime;
    //    if (_timer < UPDATE_INTERVAL) return;
    //    _timer = 0f;
    //    UpdateCellCounts();
    //}

    //private void UpdateCellCounts()
    //{
    //    DrawGraph();
    //}

    public void ClearGraph()
    {
        foreach (var node in cellTypeNodes.Values) Destroy(node);
        foreach (var node in neighborhoodNodes.Values) Destroy(node);
        foreach (var node in communityNodes.Values) Destroy(node);
        foreach (var node in tissueUnitNodes.Values) Destroy(node);
        foreach (var label in relationshipLabels) Destroy(label);
        foreach (var label in edgeLabels) Destroy(label);
        foreach (var lr in lines) Destroy(lr.gameObject);
        foreach (var item in entityLabels) item.SetActive(false);

        cellTypeNodes.Clear();
        neighborhoodNodes.Clear();
        communityNodes.Clear();
        tissueUnitNodes.Clear();
        relationshipLabels.Clear();
        edgeLabels.Clear();
        lines.Clear();

        // Exit early if no data exists in any section
        if (cellLogger != null && cellLogger.groupedByXY.Count == 0)
        {
            foreach (var node in cellTypeNodes.Values) Destroy(node);
            foreach (var node in neighborhoodNodes.Values) Destroy(node);
            foreach (var node in communityNodes.Values) Destroy(node);
            foreach (var node in tissueUnitNodes.Values) Destroy(node);
            foreach (var label in relationshipLabels) Destroy(label);
            foreach (var label in edgeLabels) Destroy(label);
            foreach (var lr in lines) Destroy(lr.gameObject);
            foreach (var item in entityLabels) item.SetActive(false);
            return;
        }
    }

    public void DrawGraph()
    {
        // Always clean up previous nodes/lines
        ClearGraph();

        foreach (var item in entityLabels) item.SetActive(true);

        // 1. Find the maximum count among all columns
        int maxCount = Mathf.Max(
            graphDataGen.cellTypeCount.Count,
            graphDataGen.neighborhoodCount.Count,
            graphDataGen.communityCount.Count,
            graphDataGen.tissueUnitCount.Count
        );

        // 2. Create nodes for each section
        CreateNodes(graphDataGen.cellTypeCount, 0, cellTypeNodes, maxCount);
        CreateNodes(graphDataGen.neighborhoodCount, 1, neighborhoodNodes, maxCount);
        CreateNodes(graphDataGen.communityCount, 2, communityNodes, maxCount);
        CreateNodes(graphDataGen.tissueUnitCount, 3, tissueUnitNodes, maxCount);

        // 3. Draw edges with labels for relationship counts
        DrawEdges(graphDataGen.cellTypeNeighborhoodCount, cellTypeNodes, neighborhoodNodes);
        DrawEdges(graphDataGen.neighborhoodCommunityCount, neighborhoodNodes, communityNodes);
        DrawEdges(graphDataGen.communityTissueUnitCount, communityNodes, tissueUnitNodes);
    }

    private void CreateNodes(Dictionary<string, int> countDict, int sectionIndex, Dictionary<string, GameObject> nodeDict, int maxCount)
    {
        int count = countDict.Count;
        int idx = 0;

        // Center offset: amount to shift all nodes down so that the column is vertically centered
        float offset = ((maxCount - count) * ySpacing) / 2f;

        foreach (var kvp in countDict)
        {
            string cleanName = CleanEntityName(kvp.Key);
            string label = $"{cleanName} ({kvp.Value})";
            var val = kvp.Value;

            Vector3 parentPos = transform.position;
            
            // x-z plane
            Vector3 pos = parentPos + new Vector3(sectionIndex * xSpacing, 0, -idx * ySpacing - offset);

            //old position along x-y plane
            //Vector3 pos = parentPos + new Vector3(sectionIndex * xSpacing, -idx * ySpacing - offset, 0);

            GameObject node = Instantiate(nodePrefab, pos, transform.rotation, transform);
            node.transform.localScale = Vector3.one * nodeScale;
            
            // Set label
            var text = node.GetComponentInChildren<TMP_Text>();
            if (text != null)
                text.text = label;

            // Adjusting text bg to fit
            RectTransform rt = node.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0.015f * text.text.Length + 0.05f, rt.sizeDelta.y);

            var rawImage = node.GetComponent<RawImage>();

            // Compute node color
            float value = (float)val;
            float t = value.Remap(minEntityCount, maxEntityCount, 0f, 1f);
            Color nodeColor = Color.Lerp(Color.gray, Color.red, t);
            if (rawImage != null)
                rawImage.color = nodeColor;

            nodeDict[kvp.Key] = node;
            idx++;
        }
    }

    private void DrawEdges(Dictionary<(string, string), int> relationDict, Dictionary<string, GameObject> fromNodes, Dictionary<string, GameObject> toNodes)
    {
        foreach (var kvp in relationDict)
        {
            string fromKey = kvp.Key.Item1;
            string toKey = kvp.Key.Item2;
            int relCount = kvp.Value;
           
            if (!fromNodes.ContainsKey(fromKey) || !toNodes.ContainsKey(toKey))
                continue;

            // Setting up line renderer endpoints
            Vector3 start = fromNodes[fromKey].transform.position;
            Vector3 end = toNodes[toKey].transform.position;
            start.y -= 0.005f;
            end.y -= 0.005f;
            
            // Create line
            GameObject lineObj = new GameObject("Edge");
            var lr = lineObj.AddComponent<LineRenderer>();
            lr.material = lineMaterial;
            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
            lr.useWorldSpace = true;
            lineObj.transform.SetParent(transform, false);
            lineObj.transform.rotation = transform.rotation;
            lines.Add(lr);

            // Adding color to line
            float value = (float)relCount;
            float t = value.Remap(minLineCount, maxLineCount, 0f, 1.25f);
            float w = value.Remap(minLineCount, maxLineCount, 0.0005f, 0.0009f);
            Color lineColor = Color.Lerp(Color.white, Color.red, t);
            lr.material.color = lineColor;
            lr.startWidth = lr.endWidth = w;

            // Create weight label
            Vector3 direction = (end - start).normalized;
            Vector3 labelPos = start + direction * 0.35f;
            float l = value.Remap(minLineThickness, maxLineThickness, 0.0005f, 0.001f);
            labelPos.y += l;
            GameObject labelObj = Instantiate(edgePrefab, labelPos, transform.rotation, transform);
            var text = labelObj.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.text = relCount.ToString();
            }
            edgeLabels.Add(labelObj);
        }
    }

    private string CleanEntityName(string name)
    {
        string[] suffixes = { "_Cell Type", "_Neighborhood", "_Community", "_Tissue Unit" };
        foreach (var s in suffixes)
        {
            if (name.EndsWith(s))
                return name.Substring(0, name.Length - s.Length);
        }
        return name;
    }
}
