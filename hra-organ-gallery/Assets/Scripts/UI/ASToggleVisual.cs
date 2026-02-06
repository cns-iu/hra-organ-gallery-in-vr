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
    private bool initialized;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();

        // Fallback safety: auto-assign image if missing
        if (targetImage == null)
            targetImage = GetComponentInChildren<Image>(true);

        toggle.onValueChanged.AddListener(OnToggleValueChanged);
        initialized = true;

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
        if (!initialized || !toggle.interactable)
            return;

        isHovered = true;
        SetSprite(hoverSprite);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Debug.Log("exited focus");
        isHovered = false;
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        if (!initialized || targetImage == null)
            return;

        if (isHovered)
        {
            Debug.Log("hovered override");
            return;
        }    

        if (!toggle.interactable)
        {
            SetSprite(normalSprite);
            return;
        }

        SetSprite(toggle.isOn ? selectedSprite : normalSprite);
    }


    private void SetSprite(Sprite sprite)
    {
        if (sprite == null || currentSprite == sprite)
            return;

        currentSprite = sprite;
        targetImage.sprite = sprite;
    }
}
