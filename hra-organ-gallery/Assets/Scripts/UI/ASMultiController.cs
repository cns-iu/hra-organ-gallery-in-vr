using UnityEngine;

public class ASMultiController : MonoBehaviour
{
    public void ShowAll()
    {
        var controllers =
            FindObjectsOfType<ASVisibilityToggleController>(true);

        foreach (var controller in controllers)
        {
            controller.ForceShow();
        }
    }

    public void HideAll()
    {
        var controllers =
            FindObjectsOfType<ASVisibilityToggleController>(true);

        foreach (var controller in controllers)
        {
            controller.ForceHide();
        }
    }
}
