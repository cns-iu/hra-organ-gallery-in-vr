using System;
using UnityEngine;

public class UIEventRelay : MonoBehaviour
{
    public static UIEventRelay Instance { get; private set; }
    public static event Action<HRApopSceneConfig> OnSceneConfigChanged;
    [SerializeField] private AnnotationToolsUIController annotationToolsUIController;

    private void Awake() {

        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        if (annotationToolsUIController != null)
        {                                                          
            annotationToolsUIController.OnActiveToolToggled += OnActiveToolToggled;
        }

        ASVisibilityToggleController.OnControllerEnabled += Register;
        ASVisibilityToggleController.OnControllerDisabled += Unregister;
    }

    private void OnDisable()
    {
        if (annotationToolsUIController != null)
        {
            annotationToolsUIController.OnActiveToolToggled -= OnActiveToolToggled;
        }

        ASVisibilityToggleController.OnControllerEnabled -= Register;
        ASVisibilityToggleController.OnControllerDisabled -= Unregister;
    }

    private void Register(ASVisibilityToggleController c)
    {
        Debug.Log($"[Listener] Registered {c.name}");

        c.OnShowToggled += OnShow;
        c.OnHideToggled += OnHide;
        c.OnHighlightToggled += OnHighlight;
    }

    private void Unregister(ASVisibilityToggleController c)
    {
        c.OnShowToggled -= OnShow;
        c.OnHideToggled -= OnHide;
        c.OnHighlightToggled -= OnHighlight;
    }

    // ----------------------------
    // Logs
    // ----------------------------

    private void OnActiveToolToggled(AnnotationToggleEvent evt)
    {
        Debug.Log($"OnActiveToolToggled: {evt.Tool} {(evt.IsOn ? "on" : "off")}");
    }

    private void OnShow(string label, bool on)
    {
        Debug.Log($"OnShowChanged: {label} show {(on ? "on" : "off")}");
    }

    private void OnHide(string label, bool on)
    {
        OnSceneConfigChanged?.Invoke(new HRApopSceneConfig { name = label });
        Debug.Log($"OnHideChanged: {label} hide {(on ? "on" : "off")}");
    }

    private void OnHighlight(string label, bool on)
    {
        Debug.Log($"OnHighlightChanged: {label} highlight {(on ? "on" : "off")}");
    }
}

[Serializable]
public class HRApopSceneConfig
{
    //AS to highlight
    //AS to show
    public string name;

}
