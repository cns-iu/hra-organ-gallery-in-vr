using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using UnityEngine;
using Assets.Scripts.Shared;
using HRAOrganGallery;

/// <summary>
/// A class to visualize an asset of type SOCellPositionList in 3D as a point cloud
/// </summary>
public class Visualizer3D : VisualizerBase
{
    [Header("Cells and Data")]
    [SerializeField]
    protected SOCellPositionList _fullCellList; //SO with list of all cells

    [SerializeField]
    protected GameObject _preDot; //prefab for cells/dots

    [Header("Scaling (cont'd)")]
    [SerializeField] protected bool scalePosition = true;
    [SerializeField] protected Vector3 _maxVectorOriginal;

    [Header("Colors (cont'd)")]
    [SerializeField] protected float opacity = 1f;

    private void Awake()
    {
        PrepareScaling();

        BuildVisualization();
    }

    private Color AssignColorToCell(Cell cell)
    {
        //create new var to hold assigned color
        Color color;

        if (_colorSchemeCellByRank != null)
        {
            // Look up rank
            int rank = cellTypeFrequency.pairs.FindIndex(p => p.type == cell.label);

            color = (rank >= 0 && rank < _colorSchemeCellByRank.values.Count)
                ? _colorSchemeCellByRank.values[rank].color
                : Color.red;
        }
        else if (_colorSchemeCellByType != null)
        {
            // Look up by type
            var match = _colorSchemeCellByType.values
                .FirstOrDefault(v => v.cellType == cell.label);

            if (match != null)
            {
                color = match.color;
            }
            else
            {
                // fallback to "Other"
                var fallback = _colorSchemeCellByType.values
                    .FirstOrDefault(v => v.cellType == "Other");

                color = fallback != null ? fallback.color : Color.white;
            }
        }
        else
        {
            color = Color.white; // default
        }


        return color;

    }

    public override void PrepareScaling()
    {
        //get max 2D bounding
        _maxVectorOriginal = GetMaxDimensions(_fullCellList);

        //set width, height, depth
        _scalingFactor = _maxDesiredWidth / _maxVectorOriginal.x;
    }

    /// <summary>
    /// Build the 3D visualization of cells by going through each cell in the list, instantiating a prefab,
    /// assigning color based on color scheme, scaling position if desired, and parenting to parent transform
    /// </summary>
    public override void BuildVisualization()
    {
        //instantiale cells for each entry in the cell list
        _fullCellList
            .cells
            .ForEach(cell =>
            {
                GameObject cellObj = MakeCell(cell);

                //handle color depending on what type of color map is supplied (rank/frequency vs. cell type)
                Color color = AssignColorToCell(cell);

                //assign color
                if (cellObj.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
                {
                    // spriteRenderer.color = color;
                    spriteRenderer.color =
                        new Color(
                            color.r,
                            color.g,
                            color.b,
                            opacity
                        );
                }
                else if (cellObj.TryGetComponent<MeshRenderer>(out MeshRenderer meshRenderer))
                {
                    meshRenderer.material.color = new Color(
                            color.r,
                            color.g,
                            color.b,
                            opacity
                        );

                }

                //scale position if TRUE
                if (scalePosition)
                {
                    cellObj.transform.position = ScalePosition(cellObj.transform.position);
                }

                //and parent it to the parent transform, then move the parent
                cellObj.transform.parent = _parent;
            });

        _parent.transform.position = _adjustedParentPosition.position;
    }

    /// <summary>
    /// Get the max x, y, z from all cells in the list
    /// </summary>
    /// <param name="list">A list of type SOCellPositionList</param>
    /// <returns>A max point in a 2D bounding box</returns>
    private Vector3 GetMaxDimensions(SOCellPositionList list)
    {
        Vector3 result = new Vector3();
        result.x = list.cells.Max(cell => cell.position.x);
        result.y = list.cells.Max(cell => cell.position.y);
        result.z = list.cells.Max(cell => cell.position.z);
        return result;
    }

    private Vector3 ScalePosition(Vector3 originalPosition)
    {
        Vector3 result = new Vector3();

        result.x =
            originalPosition
                .x
                .Remap(0,
                _maxVectorOriginal.x,
                0,
                _maxVectorOriginal.x * _scalingFactor);
        result.y =
            originalPosition
                .y
                .Remap(0,
                _maxVectorOriginal.y,
                0,
                _maxVectorOriginal.y * _scalingFactor);

        result.z =
            originalPosition
                .z
                .Remap(0,
                _maxVectorOriginal.z,
                0,
                _maxVectorOriginal.z * _scalingFactor);

        return result;
    }

    private GameObject MakeCell(Cell cell)
    {
        GameObject cellObj =
            Instantiate(_preDot, cell.position, Quaternion.identity);

        //add CellData component to hold data, assign values to properties
        cellObj.AddComponent<CellData>();

        //set label from list entry
        cellObj.GetComponent<CellData>().CellType = cell.label;

        //set color from color scheme
        cellObj.GetComponent<CellData>().Color = Color.yellow;

        //add self increase
        cellObj.AddComponent<OnConditionIncreaseSeIf>().Init(cell.label);

        //cellObj.GetComponent<Renderer>().material.color = AssignColor(cell.cellLabel);
        return cellObj;
    }
}
