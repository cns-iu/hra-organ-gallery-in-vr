using HRAOrganGallery;
using System.Collections.Generic;
using UnityEngine;

// Data structure to hold GameObject info
public class CellEntry
{
    public GameObject gameObject;
    public float x;
    public float y;
    public string cellType;
}

// Data structure for grouped entries by x,y
public class CellGroup
{
    // Key: cell type, Value: GameObject at this x,y of that type
    public Dictionary<string, GameObject> cellTypeObjects = new Dictionary<string, GameObject>();
    public float x;
    public float y;
}

public class CellLogger : MonoBehaviour
{
    // List to store all entries
    public List<CellEntry> allEntries = new List<CellEntry>();

    // Dictionary to group by (x, y), rounded to 2 decimals
    public Dictionary<(float, float), CellGroup> groupedByXY = new Dictionary<(float, float), CellGroup>();

    // Predefined cell types
    private readonly string[] keyTypes = { "Cell Type", "Neighborhood", "Community", "Tissue Unit" };

    // Accepts the readonly HashSet from CellTypeDisplay
    public void LogCells(IReadOnlyCollection<GameObject> uniqueEntity)
    {
        allEntries.Clear();
        groupedByXY.Clear();
        //Debug.Log("LogCells called. uniqueEntity count: " + uniqueEntity.Count);

        foreach (var obj in uniqueEntity)
        {
            if (obj == null) continue;
            var cellData = obj.GetComponent<CellData>();
            if (cellData == null) continue;

            Vector3 pos = obj.transform.position;
            float x = Mathf.Round(pos.x * 100f) / 100f;
            float y = Mathf.Round(pos.y * 100f) / 100f;
            string cellType = cellData.CellType;

            // Log into allEntries
            allEntries.Add(new CellEntry
            {
                gameObject = obj,
                x = x,
                y = y,
                cellType = cellType
            });

            // Group by (x, y)
            var key = (x, y);
            if (!groupedByXY.TryGetValue(key, out var group))
            {
                group = new CellGroup { x = x, y = y };
                groupedByXY[key] = group;
            }

            // Only add if this cellType is one of the keyTypes and not already present
            foreach (var type in keyTypes)
            {
                if (cellType.Contains(type) && !group.cellTypeObjects.ContainsKey(type))
                {
                    //Debug.Log($"Logging: {obj.name} at ({x}, {y}) type: {cellType}", obj);
                    group.cellTypeObjects[type] = obj;
                    break;
                }
            }
        }
    }
}
