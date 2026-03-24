using UnityEngine;
using R3;
using HRAOrganGallery; // for HRApopSceneConfig + VisualizationProcessor

/// <summary>
/// Base class for anything that reacts to visibility changes from HRApopSceneConfig.
/// Put this on a GameObject and assign a stable Key.
/// </summary>
[DisallowMultipleComponent]
public abstract class VisibilityController : MonoBehaviour
{
    [Tooltip("Stable key used to match config entries. If empty, GameObject name is used.")]
    public string Key;

    protected bool? lastAppliedVisibility;

    protected virtual void Start()
    {
        var processor = VisualizationProcessor.Instance;
        if (processor == null)
        {
            Debug.LogError("VisibilityController: No VisualizationProcessor instance found.", this);
            return;
        }

        var effectiveKey = !string.IsNullOrEmpty(Key) ? Key : gameObject.name;

        processor.SceneConfigStream
            .Select(cfg => ExtractVisibility(cfg, effectiveKey))
            .Where(v => v.HasValue)
            .Select(v => v.Value)
            .DistinctUntilChanged()
            .Subscribe(Apply)
            .AddTo(this);
    }

    /// <summary>
    /// Extract visibility value for this key from config.
    /// Returns null if key not found.
    /// </summary>
    bool? ExtractVisibility(HRApopSceneConfig cfg, string key)
    {
        if (cfg == null || cfg.meshes == null)
            return null;

        foreach (var mesh in cfg.meshes)
        {
            if (mesh == null) continue;

            var meshKey =
                !string.IsNullOrEmpty(mesh.Key)
                    ? mesh.Key
                    : (mesh.renderer != null ? mesh.renderer.gameObject.name : null);

            if (meshKey == key)
                return mesh.visible;
        }

        return null;
    }

    void Apply(bool visible)
    {
        if (lastAppliedVisibility.HasValue &&
            lastAppliedVisibility.Value == visible)
            return;

        lastAppliedVisibility = visible;
        ApplyVisibilityInternal(visible);
    }

    protected abstract void ApplyVisibilityInternal(bool visible);
}
