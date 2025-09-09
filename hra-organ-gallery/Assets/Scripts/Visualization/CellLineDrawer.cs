using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CellLogger))]
public class CellLineDrawer : MonoBehaviour
{
    public CellLogger cellLogger;
    public Material lineMaterial;
    private const float UPDATE_INTERVAL = 1f;
    private float _timer;

    private readonly string[] keyTypes = { "Cell Type", "Neighborhood", "Community", "Tissue Unit" };

    // Pool of line renderers for reuse
    private readonly List<LineRenderer> linePool = new List<LineRenderer>();
    private int activeLineCount = 0;

    private void Awake()
    {
        cellLogger = GetComponent<CellLogger>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < UPDATE_INTERVAL) return;
        _timer = 0f;
        UpdateCellLines();
    }

    private void UpdateCellLines()
    {
        activeLineCount = 0;

        foreach (var group in cellLogger.groupedByXY.Values)
        {
            // Collect GameObjects for each cell type at this (x, y)
            List<GameObject> points = new List<GameObject>();
            foreach (var type in keyTypes)
            {
                if (group.cellTypeObjects.TryGetValue(type, out var obj))
                    points.Add(obj);
            }

            // Only draw if at least two types present
            if (points.Count >= 2)
            {
                LineRenderer lineRenderer = GetLineRendererFromPool();
                lineRenderer.positionCount = points.Count;
                for (int i = 0; i < points.Count; i++)
                    lineRenderer.SetPosition(i, points[i].transform.position);

                lineRenderer.enabled = true;
                activeLineCount++;
            }
        }

        // Disable unused lines in the pool
        for (int i = activeLineCount; i < linePool.Count; i++)
        {
            linePool[i].enabled = false;
        }
    }

    private LineRenderer GetLineRendererFromPool()
    {
        if (activeLineCount < linePool.Count)
        {
            return linePool[activeLineCount];
        }
        else
        {
            GameObject lineObj = new GameObject("CellTypeLine");
            lineObj.transform.SetParent(transform, false);
            var lineRenderer = lineObj.AddComponent<LineRenderer>();
            lineRenderer.material = lineMaterial;
            lineRenderer.widthMultiplier = 0.0003f;
            lineRenderer.startColor = Color.white;
            lineRenderer.endColor = Color.white;
            lineRenderer.useWorldSpace = true;
            linePool.Add(lineRenderer);
            return lineRenderer;
        }
    }
}
