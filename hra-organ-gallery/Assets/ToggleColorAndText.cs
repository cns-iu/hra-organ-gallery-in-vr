using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToggleColorAndText : MonoBehaviour
{
    [Header("Text Objects")]
    [SerializeField] private GameObject activeText;     // "Return to Task"
    [SerializeField] private GameObject inactiveText;   // "Free Explore"

    [Header("Button Visual")]
    [SerializeField] private Image buttonImage;

    [Header("Colors")]
    [SerializeField] private Color inactiveColor;
    [SerializeField] private Color activeColor;

    private bool isActive;

    void Start()
    {
        isActive = false;

    }
    
    public void Toggle()
    {
        isActive = !isActive;

        // Swap text
        activeText.SetActive(isActive);
        inactiveText.SetActive(!isActive);

        // Change button color
        buttonImage.color = isActive ? activeColor : inactiveColor;
    }
}