using System;
using System.Collections.Generic;
using UnityEngine;

public class UIEventRelay : MonoBehaviour
{
    // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
        OnUserUIInput = null;
    }

    public static UIEventRelay Instance { get; private set; }
    public static event Action<Dictionary<string, bool>> OnUserUIInput;
    [SerializeField] private AnnotationToolsUIController annotationToolsUIController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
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
        Debug.Log($"ActiveTool: {evt.Tool} {(evt.IsOn ? "on" : "off")}");
    }

    private void OnShow(string label, bool isOn)
    {
        // Debug.Log($"Show: {label} {(isOn ? "on" : "off")}");
    }

    private void OnHide(string label, bool isOn) => PublishInput(label, isOn, "Hide");

    private void OnHighlight(string label, bool isOn) => PublishInput(label, isOn, "Highlight");

    private void PublishInput(string label, bool isOn, string kind)
    {
        OnUserUIInput?.Invoke(new Dictionary<string, bool> { { label, isOn } });
        // Debug.Log($"{kind}: {label} {(isOn ? "on" : "off")}");
    }
}

