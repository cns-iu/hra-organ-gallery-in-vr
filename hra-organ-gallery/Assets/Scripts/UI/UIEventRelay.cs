using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class UIEventRelay : MonoBehaviour
{
    public static UIEventRelay Instance { get; private set; }
    public static event Action<Dictionary<string, bool>> OnUserUIInput;
    [SerializeField] private AnnotationToolsUIController annotationToolsUIController;

    private void Awake()
    {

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

    private void OnShow(string label, bool isOn)
    {
        Debug.Log($"OnShowChanged: {label} show {(isOn ? "on" : "off")}");
    }

    private void OnHide(string label, bool isOn)
    {
        OnUserUIInput?.Invoke(new Dictionary<string, bool> { { label, isOn } });
        Debug.Log($"OnHideChanged: {label} hide {(isOn ? "on" : "off")}");
    }

    private void OnHighlight(string label, bool isOn)
    {
        OnUserUIInput?.Invoke(new Dictionary<string, bool> { { label, isOn } });
        Debug.Log($"OnHighlightChanged: {label} highlight {(isOn ? "on" : "off")}");
    }
}

