using UnityEngine;

public class ProximityChild
{
    public Transform Transform { get; private set; }
    public bool IsVisible { get; private set; }

    private MeshRenderer[] renderers;

    public ProximityChild(Transform t, MeshRenderer[] renderers)
    {
        this.Transform = t;
        this.renderers = renderers;
        this.IsVisible = false;
    }

    public void SetVisible(bool state)
    {
        if (IsVisible == state) return;

        foreach (var r in renderers)
            r.enabled = state;

        IsVisible = state;
    }
}
