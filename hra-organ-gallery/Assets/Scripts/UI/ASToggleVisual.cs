using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ASToggleVisual : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Target")]
    [SerializeField] private Image targetImage;

    [Header("Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private Sprite selectedSprite;

    private Toggle toggle;
    private bool isHovered;
    private Sprite currentSprite;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnToggleValueChanged);
        UpdateVisual();
    }

    private void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
    }

    private void OnToggleValueChanged(bool _)
    {
        UpdateVisual();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!toggle.interactable)
            return;

        isHovered = true;
        SetSprite(hoverSprite);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        if (!toggle.interactable)
        {
            SetSprite(normalSprite);
            return;
        }

        if (isHovered)
        {
            SetSprite(hoverSprite);
            return;
        }

        SetSprite(toggle.isOn ? selectedSprite : normalSprite);
    }

    private void SetSprite(Sprite sprite)
    {
        if (currentSprite == sprite)
            return;

        currentSprite = sprite;
        targetImage.sprite = sprite;
    }
}
