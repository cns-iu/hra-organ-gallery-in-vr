using UnityEngine;
using TMPro;

public class HeaderLabelHandler : MonoBehaviour
{
    private void Start()
    {
        string organ = PlayerPrefs.GetString("Organ", "heart");
        string sex = PlayerPrefs.GetString("Sex", "Female");

        organ = Capitalize(organ);
        sex = Capitalize(sex);

        TMP_Text tmp = GetComponentInChildren<TMP_Text>();

        if (tmp != null)
        {
            tmp.text = $"{organ}, {sex}";
        }
        else
        {
            Debug.LogWarning("No TMP_Text found in children.");
        }
    }

    private string Capitalize(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        // Debug.Log(char.ToUpper(value[0]) + value.Substring(1).ToLower());
        return char.ToUpper(value[0]) + value.Substring(1).ToLower();
    }
}
