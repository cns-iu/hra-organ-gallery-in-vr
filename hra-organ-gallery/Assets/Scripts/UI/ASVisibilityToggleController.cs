using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ASVisibilityToggleController : MonoBehaviour
{
    // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        OnControllerEnabled = null;
        OnControllerDisabled = null;
    }

    [Header("Toggles")]
    [SerializeField] private Toggle showToggle;
    [SerializeField] private Toggle hideToggle;
    [SerializeField] private Toggle highlightToggle;

    /* =====================================================
       Static registration (for dynamic prefab instances)
       ===================================================== */

    public static event Action<ASVisibilityToggleController> OnControllerEnabled;
    public static event Action<ASVisibilityToggleController> OnControllerDisabled;

    /* =====================================================
       Domain events (carry AS label + state)
       ===================================================== */

    public event Action<string, bool> OnShowToggled;
    public event Action<string, bool> OnHideToggled;
    public event Action<string, bool> OnHighlightToggled;

    // -----------------------------------------------------

    private ASToggleVisual showVisual;
    private ASToggleVisual hideVisual;
    private ASToggleVisual highlightVisual;

    // -----------------------------------------------------
    // Unity lifecycle
    // -----------------------------------------------------

    private void Awake()
    {
        showVisual      = showToggle.GetComponent<ASToggleVisual>();
        hideVisual      = hideToggle.GetComponent<ASToggleVisual>();
        highlightVisual = highlightToggle.GetComponent<ASToggleVisual>();

        showToggle.onValueChanged.AddListener(HandleShowToggled);
        hideToggle.onValueChanged.AddListener(HandleHideToggled);
        highlightToggle.onValueChanged.AddListener(HandleHighlightToggled);
    }

    private void OnEnable()
    {
        OnControllerEnabled?.Invoke(this);
    }

    private void OnDisable()
    {
        OnControllerDisabled?.Invoke(this);
    }

    private void Start()
    {
        // Default state
        ForceShow();
    }

    private void OnDestroy()
    {
        showToggle.onValueChanged.RemoveListener(HandleShowToggled);
        hideToggle.onValueChanged.RemoveListener(HandleHideToggled);
        highlightToggle.onValueChanged.RemoveListener(HandleHighlightToggled);
    }

    /* =====================================================
       Public batch API (used by ASMultiController)
       ===================================================== */

    public void ForceShow()
    {
        hideToggle.isOn = false;
        showToggle.isOn = true;

        highlightToggle.isOn = false;
        highlightToggle.interactable = true;

        RefreshVisuals();
    }

    public void ForceHide()
    {
        showToggle.isOn = false;
        hideToggle.isOn = true;

        highlightToggle.isOn = false;
        highlightToggle.interactable = false;

        RefreshVisuals();
    }

    /* =====================================================
       Toggle handlers (single source of truth)
       ===================================================== */

    private void HandleShowToggled(bool isOn)
    {
        // ---- State enforcement ----
        if (!isOn)
        {
            highlightToggle.isOn = false;
            highlightToggle.interactable = false;
        }
        else
        {
            highlightToggle.interactable = true;
        }

        // ---- Domain event ----
        OnShowToggled?.Invoke(GetAsLabel(), isOn);

        RefreshVisuals();
    }

    private void HandleHideToggled(bool isOn)
    {
        if (isOn)
        {
            showToggle.isOn = false;
            highlightToggle.isOn = false;
            highlightToggle.interactable = false;
        }

        OnHideToggled?.Invoke(GetAsLabel(), isOn);

        RefreshVisuals();
    }

    private void HandleHighlightToggled(bool isOn)
    {
        if (isOn && !showToggle.isOn)
        {
            highlightToggle.isOn = false;
            return;
        }

        OnHighlightToggled?.Invoke(GetAsLabel(), isOn);

        RefreshVisuals();
    }

    /* =====================================================
       Utilities
       ===================================================== */

    private void RefreshVisuals()
    {
        showVisual?.UpdateVisual();
        hideVisual?.UpdateVisual();
        highlightVisual?.UpdateVisual();
    }

    /// <summary>
    /// Lazily resolves the AS label from the parent TMP text.
    /// This ensures we always get the runtime-instantiated value,
    /// not the prefab placeholder.
    /// </summary>
    private string GetAsLabel()
    {
        TMP_Text label = GetComponentInParent<TMP_Text>(true);
        return label != null ? label.text : "<NO LABEL>";
    }
}
