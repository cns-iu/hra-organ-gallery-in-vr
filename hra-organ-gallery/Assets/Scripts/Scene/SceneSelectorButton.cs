using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSelectorButton : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private int targetLevelIndex; // 0=10^0, 1=10^-2, 2=10^-3, etc.

    private Button button;

    void Start()
    {

        button = GetComponent<Button>();
        if (SceneManager.GetActiveScene().name == sceneToLoad)
        {
            button.interactable = false;
        }
        else
        {
            button.onClick.AddListener(LoadSceneWithDirection);
        }
    }

    void LoadSceneWithDirection()
    {
        int currentLevelIndex = PlayerPrefs.GetInt("CurrentLevel", 0);
        bool movingDown = targetLevelIndex > currentLevelIndex;

        Debug.Log("BUTTON: From level " + currentLevelIndex + " to " + targetLevelIndex);
        Debug.Log("BUTTON: movingDown = " + movingDown);

        // Only set MovingDown, let the elevator scene set CurrentLevel
        PlayerPrefs.SetInt("MovingDown", movingDown ? 1 : 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneToLoad);
    }
}



//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//public class SceneSelectorButton : MonoBehaviour
//{
//    [SerializeField] private string sceneToLoad;
//    private Button button;

//    void Start()
//    {
//        button = GetComponent<Button>();

//        if (SceneManager.GetActiveScene().name == sceneToLoad)
//        {
//            button.interactable = false; // Disable this button if it's for the current scene
//        }
//        else
//        {
//            button.onClick.AddListener(() => SceneManager.LoadScene(sceneToLoad));
//        }
//    }
//}
