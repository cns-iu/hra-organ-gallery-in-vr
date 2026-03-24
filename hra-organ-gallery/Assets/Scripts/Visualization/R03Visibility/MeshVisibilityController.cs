using UnityEngine;

/// <summary>
/// Controls visibility of a 3D Renderer.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class MeshVisibilityController : VisibilityController
{
    [Tooltip("Renderer to toggle. If empty, uses Renderer on this GameObject.")]
    public Renderer TargetRenderer;

    void Awake()
    {
        if (TargetRenderer == null)
            TargetRenderer = GetComponent<Renderer>();
    }

    protected override void ApplyVisibilityInternal(bool visible)
    {
        if (TargetRenderer == null) return;

        if (TargetRenderer.enabled != visible)
            TargetRenderer.enabled = visible;
    }
}
