using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    private TextMeshProUGUI levelText;

    void Start()
    {
        levelText = GetComponent<TextMeshProUGUI>();

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "Level1")
        {
            levelText.text = "Level 1";
        }
        else if (sceneName == "Level2")
        {
            levelText.text = "Level 2";
        }
        else
        {
            levelText.text = sceneName;
        }
    }
}