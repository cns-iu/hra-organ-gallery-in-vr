using UnityEngine;

public class CenteredVisualizer3D : Visualizer3D
{
    private void Start()
    {
        RecenterCells();
    }

    private void RecenterCells()
    {
        if (_parent == null || _parent.childCount == 0)
            return;

        Vector3 centroid = Vector3.zero;

        for (int i = 0; i < _parent.childCount; i++)
        {
            centroid += _parent.GetChild(i).localPosition;
        }

        centroid /= _parent.childCount;

        for (int i = 0; i < _parent.childCount; i++)
        {
            Transform child = _parent.GetChild(i);
            child.localPosition -= centroid;
        }
    }
}