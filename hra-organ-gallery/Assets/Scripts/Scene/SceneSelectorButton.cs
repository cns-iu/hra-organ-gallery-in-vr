using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSelectorButton : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();

        if (SceneManager.GetActiveScene().name == sceneToLoad)
        {
            button.interactable = false; // Disable this button if it's for the current scene
        }
        else
        {
            button.onClick.AddListener(() => SceneManager.LoadScene(sceneToLoad));
        }
    }
}
