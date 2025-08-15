using HRAOrganGallery;
using System.Collections.Generic;
using UnityEngine;

public class GraphDataGen : MonoBehaviour
{
    private CellLogger cellLogger;

    private readonly string[] keyTypes = { "Cell Type", "Neighborhood", "Community", "Tissue Unit" };

    public Dictionary<string, int> cellTypeCount = new();
    public Dictionary<string, int> neighborhoodCount = new();
    public Dictionary<string, int> communityCount = new();
    public Dictionary<string, int> tissueUnitCount = new();

    public Dictionary<(string, string), int> cellTypeNeighborhoodCount = new();
    public Dictionary<(string, string), int> neighborhoodCommunityCount = new();
    public Dictionary<(string, string), int> communityTissueUnitCount = new();

    private void Awake()
    {
        var g = GameObject.Find("cellCounts"); // find gameobject with CellLogger.cs script
        //Debug.Log(g);
        cellLogger = g.GetComponent<CellLogger>();
        //Debug.Log(cellLogger);

        if (cellLogger == null)
        {
            Debug.LogError("CellLogger component not found on this GameObject.");
        }
    }

    private void Update()
    {
        if (cellLogger != null && cellLogger.groupedByXY.Count > 0)
        {
            GenerateGraphData();
        }
    }

    public void GenerateGraphData()
    {
        cellTypeCount.Clear();
        neighborhoodCount.Clear();
        communityCount.Clear();
        tissueUnitCount.Clear();
        cellTypeNeighborhoodCount.Clear();
        neighborhoodCommunityCount.Clear();
        communityTissueUnitCount.Clear();

        foreach (var group in cellLogger.groupedByXY.Values)
        {
            string cellType = null, neighborhood = null, community = null, tissueUnit = null;

            // Obtaining values from gameobjects
            if (group.cellTypeObjects.TryGetValue("Cell Type", out var cellObj))
                cellType = cellObj.GetComponent<CellData>()?.CellType;
            if (group.cellTypeObjects.TryGetValue("Neighborhood", out var nObj))
                neighborhood = nObj.GetComponent<CellData>()?.CellType;
            if (group.cellTypeObjects.TryGetValue("Community", out var cObj))
                community = cObj.GetComponent<CellData>()?.CellType;
            if (group.cellTypeObjects.TryGetValue("Tissue Unit", out var tObj))
                tissueUnit = tObj.GetComponent<CellData>()?.CellType;

            // Creating dictionaries with unique entity names and respective counts
            if (!string.IsNullOrEmpty(cellType))
                cellTypeCount[cellType] = cellTypeCount.GetValueOrDefault(cellType, 0) + 1;
            if (!string.IsNullOrEmpty(neighborhood))
                neighborhoodCount[neighborhood] = neighborhoodCount.GetValueOrDefault(neighborhood, 0) + 1;
            if (!string.IsNullOrEmpty(community))
                communityCount[community] = communityCount.GetValueOrDefault(community, 0) + 1;
            if (!string.IsNullOrEmpty(tissueUnit))
                tissueUnitCount[tissueUnit] = tissueUnitCount.GetValueOrDefault(tissueUnit, 0) + 1;

            // Creating dictionaries with unique relationships between adjacent keytypes and keeping count of those relationships
            if (!string.IsNullOrEmpty(cellType) && !string.IsNullOrEmpty(neighborhood))
                cellTypeNeighborhoodCount[(cellType, neighborhood)] = cellTypeNeighborhoodCount.GetValueOrDefault((cellType, neighborhood), 0) + 1;
            if (!string.IsNullOrEmpty(neighborhood) && !string.IsNullOrEmpty(community))
                neighborhoodCommunityCount[(neighborhood, community)] = neighborhoodCommunityCount.GetValueOrDefault((neighborhood, community), 0) + 1;
            if (!string.IsNullOrEmpty(community) && !string.IsNullOrEmpty(tissueUnit))
                communityTissueUnitCount[(community, tissueUnit)] = communityTissueUnitCount.GetValueOrDefault((community, tissueUnit), 0) + 1;
        }
    }
}
