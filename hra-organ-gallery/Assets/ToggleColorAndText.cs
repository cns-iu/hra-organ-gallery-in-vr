using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToggleColorAndText : MonoBehaviour
{
    [SerializeField] private Image buttonImage;

    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    private bool isActive = false;

    public void Toggle()
    {
        isActive = !isActive;

        buttonImage.sprite = isActive ? activeSprite : inactiveSprite;
    }
}