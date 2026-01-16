using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ImageToggleButton : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Image Reference")]
    public Image targetImage;

    [Header("Button State Images")]
    public Sprite unselectedSprite;
    public Sprite selectedSprite;
    public Sprite highlightedSprite;

    [Header("Initial State")]
    public bool startSelected = false;
    // Show selected by default initially

    private bool isSelected;
    private bool isHovered;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

        // Disable Unity Button visual control
        button.transition = Selectable.Transition.None;

        isSelected = startSelected;
    }

    private void Start()
    {
        ApplyBaseState();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isSelected = !isSelected;
        ApplyBaseState();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        ApplyHoverState();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        ApplyBaseState();
    }

    private void ApplyHoverState()
    {
        if (highlightedSprite != null)
        {
            targetImage.sprite = highlightedSprite;
        }
    }

    private void ApplyBaseState()
    {
        targetImage.sprite = isSelected
            ? selectedSprite
            : unselectedSprite;
    }

    public bool IsSelected => isSelected;
}
