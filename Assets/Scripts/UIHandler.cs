using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIHandler : MonoBehaviour
{
    public TextMeshProUGUI playerName;
    public TextMeshProUGUI welcomeDisplayText;


    public void ReadInputString(string input)
    {
        welcomeDisplayText.text = "Welcome: " + input;
        playerName.text = input;
    }

    public void StartButton()
    {
        if (!string.IsNullOrEmpty(playerName.text.Trim()))
        {
            Debug.Log("Playyer: "+ playerName.text);
            SceneManager.LoadScene(1);
            DataManager.Instance.playerName = playerName.text;
            Debug.Log("datamanager instance: "+ DataManager.Instance.playerName);
        } else
        {
            Debug.Log("check bool: "+ string.IsNullOrEmpty(playerName.text.Trim()));
        }
    }
}
