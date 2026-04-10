using System;
using System.Linq;
using R3;
using UnityEngine;
using HRAOrganGallery;

/// <summary>
/// Controls visibility of a 3D Renderer based on the latest HRApopSceneConfig.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class MeshVisibilityController : VisibilityController
{
    [Tooltip("Optional config key. If empty, uses the Renderer GameObject name.")]
    [SerializeField] private string configKey;

    [Tooltip("Renderer to toggle. If empty, uses Renderer on this GameObject.")]
    [SerializeField] public Renderer TargetRenderer;

    IDisposable _subscription;

    void Awake()
    {
        if (TargetRenderer == null)
            TargetRenderer = GetComponent<Renderer>();

        if (string.IsNullOrWhiteSpace(configKey) && TargetRenderer != null)
            configKey = TargetRenderer.gameObject.name;
    }

    void OnEnable()
    {
        var processor = VisualizationProcessor.Instance;
        if (processor == null)
        {
            Debug.LogWarning($"{nameof(MeshVisibilityController)}: VisualizationProcessor.Instance is null.", this);
            return;
        }

        _subscription = processor.SceneConfigStream.Subscribe(ApplyConfig);
    }
    void OnDisable()
    {
        _subscription?.Dispose();
        _subscription = null;
    }

    void ApplyConfig(HRApopSceneConfig cfg)
    {
        if (cfg == null || TargetRenderer == null)
            return;

        var state = cfg.meshes.FirstOrDefault(m =>
            m != null &&
            (
                (!string.IsNullOrEmpty(m.Key) && m.Key == configKey) ||
                (m.renderer != null && m.renderer == TargetRenderer)
            ));

        if (state == null)
            return;

        ApplyVisibilityInternal(state.visible);
    }

    protected override void ApplyVisibilityInternal(bool visible)
    {
        if (TargetRenderer == null) return;

        if (TargetRenderer.enabled != visible)
            TargetRenderer.enabled = visible;
    }
}