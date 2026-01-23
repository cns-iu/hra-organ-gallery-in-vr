using UnityEngine;
using UnityEngine.UI;

public class ASVisibilityToggleController : MonoBehaviour
{
    [Header("Toggles")]
    [SerializeField] private Toggle showToggle;
    [SerializeField] private Toggle hideToggle;
    [SerializeField] private Toggle highlightToggle;

    private ASToggleVisual showVisual;
    private ASToggleVisual hideVisual;
    private ASToggleVisual highlightVisual;

    private void Awake()
    {
        showVisual = showToggle.GetComponent<ASToggleVisual>();
        hideVisual = hideToggle.GetComponent<ASToggleVisual>();
        highlightVisual = highlightToggle.GetComponent<ASToggleVisual>();

        showToggle.onValueChanged.AddListener(OnShowChanged);
        hideToggle.onValueChanged.AddListener(OnHideChanged);
        highlightToggle.onValueChanged.AddListener(OnHighlightChanged);

        // Default state
        ForceShow();
    }

    private void OnDestroy()
    {
        showToggle.onValueChanged.RemoveListener(OnShowChanged);
        hideToggle.onValueChanged.RemoveListener(OnHideChanged);
        highlightToggle.onValueChanged.RemoveListener(OnHighlightChanged);
    }

    /* =======================
       PUBLIC API
       ======================= */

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

    public void ForceHighlight(bool enabled)
    {
        if (!showToggle.isOn)
            return;

        highlightToggle.isOn = enabled;
        RefreshVisuals();
    }

    /* =======================
       INTERNAL LOGIC
       ======================= */

    private void OnShowChanged(bool isOn)
    {
        if (!isOn)
        {
            highlightToggle.isOn = false;
            highlightToggle.interactable = false;
        }
        else
        {
            highlightToggle.interactable = true;
        }

        RefreshVisuals();
    }

    private void OnHideChanged(bool isOn)
    {
        if (isOn)
            ForceHide();
    }

    private void OnHighlightChanged(bool isOn)
    {
        if (isOn && !showToggle.isOn)
        {
            highlightToggle.isOn = false;
        }

        RefreshVisuals();
    }

    private void RefreshVisuals()
    {
        showVisual?.UpdateVisual();
        hideVisual?.UpdateVisual();
        highlightVisual?.UpdateVisual();
    }
}
